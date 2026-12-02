"""tMemory transactions operations; explicit imports, no shared namespace."""
from __future__ import annotations

from pathlib import Path
import argparse
import datetime as dt
import os
import re
import sys
import uuid
from constants import (
    BACKUP_EXT, CANONICAL_INTERNAL, CHECKPOINT, CLOCK_DRIFT_MINUTES, CONFLICT_NAMES,
    DECISION_LINE, DECISION_QUOTE, DONE_MARK, ENTRY_TIME, EVENT_ID, HANDOVER_LINES_MAX,
    HANDOVER_LINES_TARGET, LEGACY_INTERNAL, MARKER, NO_BACKUP, NO_EVIDENCE, SNAPSHOT,
    STATE_STATUSES, TRACKED,
)
from integrity import (
    check_status, checkpoint_bytes, manifest, protocol_compatible, snapshot_bytes,
    state_validate, unscoped, validate_project,
)
from privacy import (
    HIGH, LOW, PROPOSAL_KEYS, has_non_english, scan_proposal,
)
from retention import (
    persist_trim,
)
from rules import (
    auto_sync_rules,
)
from storage import (
    atomic, before_image, configured_root_files, detect_conflicts, digest, drop_backups, emit,
    exclusive_commit_lock, fail, hash_of, internal_dirs, internal_path, jbytes, load_json,
    history_sources, mempath, read_bytes, read_utf8, safe_path, tree_fingerprint, unfinished, utc_now,
    valid_actor,
)

def validate_proposal(p):
    if not isinstance(p, dict):
        fail("PROPOSAL", "Proposal must be a JSON object")
    if set(p) - set(PROPOSAL_KEYS):
        # name and value of the unknown key may themselves be sensitive: never echoed
        fail("PROPOSAL_UNKNOWN_KEY", "Unsupported top-level proposal key (name withheld); allowed keys: " + ", ".join(PROPOSAL_KEYS))
    eid = p.get("event_id")
    if not isinstance(eid, str) or not EVENT_ID.fullmatch(eid):
        fail("PROPOSAL", "event_id must be a stable 4..101 char identifier")
    if not valid_actor(p.get("updated_by")):
        fail("PROPOSAL", "updated_by must be an actor id: [a-z0-9][a-z0-9._-]{0,39} (e.g. claude, codex, muse)")
    entry = p.get("work_log_entry")
    if not isinstance(entry, str) or not entry.startswith("- ") or "\n" in entry or len(entry) > 5000:
        fail("PROPOSAL", "work_log_entry must be one non-empty compact '- ' line")
    if "[event:" in entry:
        fail("PROPOSAL", "Event marker added by script; do not put one in entry")
    if not isinstance(p.get("handover_text"), str) or not p["handover_text"].strip():
        fail("PROPOSAL", "handover_text must contain full approved handover")
    if not isinstance(p.get("state_patch"), dict):
        fail("PROPOSAL", "state_patch must be an object")
    permitted = {"active_task", "status", "last_completed_item", "next_step", "open_problem_count"}
    if set(p["state_patch"]) - permitted:
        fail("PROPOSAL", "Reserved/unsupported state_patch keys")
    if "status" in p["state_patch"] and p["state_patch"]["status"] not in STATE_STATUSES:
        fail("PROPOSAL", "Invalid status in patch")
    if "open_problems_text" in p and not isinstance(p["open_problems_text"], str):
        fail("PROPOSAL", "open_problems_text must be text")
    return p


def already_applied(root, event_id):
    return any(event_id in MARKER.findall(text) for _, text in history_sources(root, "WORK_LOG.md"))


def logged_entry(root, event_id):
    """Work-log line already stored for event_id (without its marker), or None."""
    tag = " [event:" + event_id + "]"
    for _, text in history_sources(root, "WORK_LOG.md"):
        for line in text.splitlines():
            if line.rstrip().endswith(tag):
                return line.rstrip()[:-len(tag)].rstrip()
    return None


def check_event_reuse(root, p):
    old = logged_entry(root, p["event_id"])
    if old is not None and old != p["work_log_entry"].rstrip():
        fail("EVENT_ID_CONFLICT", "event_id already applied with a different work_log_entry; use a new event_id (correction = new event)")


def entry_clock_drift(entry, now=None):
    """Minutes between the time claimed by a work_log_entry and the tool clock; None if the entry carries no parseable time."""
    m = ENTRY_TIME.match(entry)
    if not m:
        return None
    now = now or dt.datetime.now(dt.timezone.utc).astimezone()
    y, mo, d, hh, mm, tz = m.groups()
    try:
        if hh is None:
            claimed = dt.datetime(int(y), int(mo), int(d), tzinfo=now.tzinfo)
            return abs((claimed.date() - now.date()).days) * 1440.0
        if tz is None:
            tzinfo = now.tzinfo
        elif tz == "Z":
            tzinfo = dt.timezone.utc
        else:
            digits = tz[1:].replace(":", "")
            off = dt.timedelta(hours=int(digits[:2]), minutes=int(digits[2:4] or 0))
            tzinfo = dt.timezone(off if tz[0] == "+" else -off)
        claimed = dt.datetime(int(y), int(mo), int(d), int(hh), int(mm), tzinfo=tzinfo)
    except ValueError:
        return None
    return abs((claimed - now).total_seconds()) / 60.0


def decision_keys(handover):
    return {m.group(2) for m in (DECISION_LINE.match(l.strip()) for l in (handover or "").splitlines()) if m}


def decision_warnings(p, root=None):
    """User decisions need a verbatim quote and may not vanish silently; warnings only, the AI decides."""
    out = []
    if len(p["handover_text"].splitlines()) > HANDOVER_LINES_MAX:  # non-blocking: the writing AI trims in the same turn
        out.append("TRIM_REQUIRED: handover has %d lines > %d; trim now in this turn to about %d: delete finished items, re-write unfinished text as new lines, keep ! and DECISION lines verbatim" % (len(p["handover_text"].splitlines()), HANDOVER_LINES_MAX, HANDOVER_LINES_TARGET))
    for line in p["handover_text"].splitlines():
        if unscoped(line.strip()).startswith("! DECISION"):
            m = DECISION_LINE.match(line.strip())
            if not m or not DECISION_QUOTE.search(m.group(3)):
                out.append('malformed DECISION line (need `! DECISION <YYYY-MM-DD> <key>: <rule> | user: "<verbatim quote>" | why: <reason>`): ' + line.strip()[:60])
    if root is not None:
        old = set()  # DECISIONS.md is append-only: no DECISION key can be dropped
        lost = sorted(old - decision_keys(p["handover_text"]))
        if lost:
            out.append("DECISION key dropped from handover without a replacement line: " + ", ".join(lost) + "; only a new user quote may change or retire a decision")
    return out


def proposal_warnings(p, root=None):
    """Non-blocking review hints; the AI still decides meaning."""
    out = decision_warnings(p, root)
    entry = p["work_log_entry"]
    drift = entry_clock_drift(entry)
    if drift is not None and drift > CLOCK_DRIFT_MINUTES:
        out.append("work_log_entry time differs from tool_clock by %d min; log time is the writer's claim, tool_clock is authoritative" % round(drift))
    claims = p["state_patch"].get("status") in ("PASS", "PASS_WITH_EVIDENCE_LIMITATION", "RESOLVED") or re.search(r"\|\s*(PASS|DONE|RESOLVED)\s*\|", entry)
    if claims and ("ev:" not in entry or NO_EVIDENCE.search(entry)):
        out.append("PASS/DONE/RESOLVED claim without concrete `ev:` evidence path; verify independently before commit")
    if any(not t.isascii() for t in (entry, p["handover_text"], p.get("open_problems_text") or "")):
        out.append("non-ASCII text; md-style requires English memory text")
    return out


def new_memory_lines(p, root):
    """Lines this write adds: the entry plus handover/problem lines not already on disk (history is not rescanned)."""
    out = [p["work_log_entry"]]
    for field, name in (("handover_text", "CURRENT_HANDOVER.md"), ("open_problems_text", "OPEN_PROBLEMS.md")):
        if field in p:
            old = {unscoped(l) for l in (read_utf8(mempath(root, name)) or "").splitlines()}
            out += [l for l in p[field].splitlines() if unscoped(l) not in old]  # a re-tagged legacy rule is not new text
    return out


def language_gate(p, root):
    """md-style: block new non-English letters before staging; nothing written."""
    bad = [i for i, line in enumerate(new_memory_lines(p, root), 1) if has_non_english(line)]
    if not bad:
        return None
    emit(status="BLOCKED", code="LANGUAGE_BLOCKED", findings=[{"new_line_index": i} for i in bad[:50]], total_findings=len(bad),
         error="md-style: new memory text must be English, quotes included. Translate and resubmit; nothing written.")
    return 2


def privacy_gate(p):
    """Emit a BLOCKED result and return 2 when the proposal must not be staged; None when clean."""
    found = scan_proposal(p)
    if not found:
        return None
    code = HIGH if any(f["_cls"] == HIGH for f in found) else LOW
    emit(status="BLOCKED", code=code, findings=[{k: v for k, v in f.items() if k != "_cls"} for f in found[:50]], total_findings=len(found),
         error="Proposal rejected before staging: nothing written; matched values withheld. Remove or rotate the item outside tMemory, replace machine-bound paths with <project-root>/..., then submit a clean proposal. Detection covers tested patterns only")
    return 2


def make_stage(root, p):
    token = uuid.uuid4().hex
    stage = {"token": token, "proposal": p, "base": {n: hash_of(mempath(root, n)) for n in TRACKED},
             "bootstrap_base": {n: hash_of(safe_path(root,n)) for n in configured_root_files(root)},
             "checkpoint_hash": hash_of(mempath(root, CHECKPOINT)),
             "observed_manifest": manifest(root), "created_at": utc_now()}
    return stage


def cmd_prepare(args, root):
    validate_project(root)
    protocol_compatible(root)
    auto_sync_rules(root)
    status, details = check_status(root)
    if status == "BLOCKED":
        fail("BLOCKED", f"Unsafe project state: {status} {details}")
    if status == "CHANGED":
        fail("STALE_CHECKPOINT", f"Snapshot/checkpoint stale: {details}; run snapshot --approved-by client after reviewing source data")
    p = validate_proposal(load_json(Path(args.proposal).expanduser().resolve()))
    blocked = privacy_gate(p)
    if blocked:
        return blocked
    blocked = language_gate(p, root)
    if blocked:
        return blocked
    if already_applied(root, p["event_id"]):
        check_event_reuse(root, p)
        emit(status="ALREADY_APPLIED", event_id=p["event_id"])
        return 0
    stage = make_stage(root, p)
    token = stage["token"]
    dest = internal_path(root, "pending/" + token + ".json", write=True)
    atomic(dest, jbytes(stage))
    emit(status="PREPARED", token=token, event_id=p["event_id"], actor=p["updated_by"],
         review={"log_entry": p["work_log_entry"], "state_patch": p["state_patch"],
                 "handover_sha256": digest(p["handover_text"].encode("utf-8")),
                 "open_problems_changed": "open_problems_text" in p},
         tool_clock=utc_now(),
         warning="Commit requires explicit --approved-by; this is client-declared approval, not cryptographic authentication",
         **({"review_warnings": warns + details} if (warns := proposal_warnings(p, root)) or details else {}))
    return 0


def cmd_commit(args, root):
    protocol_compatible(root)
    if not re.fullmatch(r"[a-f0-9]{32}", args.token):
        fail("TOKEN", "Invalid pending token")
    stagefile = internal_path(root, "pending/" + args.token + ".json", write=True)
    stage = load_json(stagefile)
    if not stage or stage.get("token") != args.token:
        prior = load_json(internal_path(root, "transactions/" + args.token + "/journal.json"))
        if (isinstance(prior, dict) and prior.get("status") == "COMMITTED"
                and isinstance(prior.get("event_id"), str)
                and already_applied(root, prior["event_id"])):
            emit(status="ALREADY_APPLIED", event_id=prior["event_id"])
            return 0
        fail("TOKEN", "Pending proposal not found")
    return commit_stage(args, root, stage, stagefile)


def commit_stage(args, root, stage, stagefile=None, prechecked=False):
    p = validate_proposal(stage["proposal"])
    if args.approved_by != p["updated_by"]:
        fail("APPROVAL", "Approving client must match proposal updated_by")
    if not args.approval_reason.strip():
        fail("APPROVAL", "Nonempty approval reason required")
    if already_applied(root, p["event_id"]):
        check_event_reuse(root, p)
        emit(status="ALREADY_APPLIED", event_id=p["event_id"])
        return 0
    if not prechecked:  # cmd_record just ran check_status in this process; lock-time hash checks below still guard races
        status, details = check_status(root)
        if status in ("BLOCKED", "CHANGED"):
            fail("BLOCKED", f"Unsafe project state: {status} {details}")
    for n, hash_before in stage["base"].items():
        if hash_of(mempath(root,n)) != hash_before:
            fail("CONCURRENT_EDIT", f"Changed after prepare: {n}")
    for n, hash_before in stage["bootstrap_base"].items():
        if hash_of(safe_path(root,n)) != hash_before:
            fail("CONCURRENT_EDIT", f"Changed native instructions after prepare: {n}")
    if hash_of(mempath(root, CHECKPOINT)) != stage["checkpoint_hash"]:
        fail("CONCURRENT_EDIT", "Checkpoint changed after prepare")
    if manifest(root) != stage["observed_manifest"]:
        fail("CONCURRENT_EDIT", "Tracked model/evidence files changed after prepare")
    old_state = validate_project(root)
    updated_state = dict(old_state)
    updated_state.update(p["state_patch"])
    updated_state["updated_at"] = utc_now()
    updated_state["updated_by"] = p["updated_by"]
    state_validate(updated_state)
    old_log = read_utf8(mempath(root, "WORK_LOG.md")) or ""
    old_handover = read_utf8(mempath(root, "CURRENT_HANDOVER.md")) or ""
    handover_lines = p["handover_text"].splitlines()
    present = {unscoped(l) for l in handover_lines}
    # rule lines leave the handover for DECISIONS.md (append-only); old handover rules the new text dropped are carried over
    to_add = [l.strip() for l in handover_lines if l.startswith("! ")] + [l.strip() for l in old_handover.splitlines() if l.startswith("! ") and unscoped(l) not in present]
    clean_handover = "\n".join(l for l in handover_lines if not l.startswith("! "))
    decisions_old = read_utf8(mempath(root, "DECISIONS.md")) or "# Decisions\n"
    seen = {unscoped(l) for l in decisions_old.splitlines()}
    added = []
    for r in to_add:
        if unscoped(r) not in seen:
            seen.add(unscoped(r)); added.append(r)
    decisions_text = decisions_old.rstrip("\n") + "\n" + "".join(r + "\n" for r in added)
    entry = p["work_log_entry"].rstrip() + " [event:"+p["event_id"]+"]\n"
    full_log = (old_log.rstrip("\n") + "\n" if old_log.strip() else "") + entry
    active_log = full_log  # WORK_LOG is append-only; finished handover items move here, never trimmed
    planned = {
        "WORK_LOG.md": active_log.encode("utf-8"),
        "CURRENT_HANDOVER.md": (clean_handover.rstrip() + "\n").encode("utf-8"),
        "DECISIONS.md": decisions_text.encode("utf-8"),
        "DECISIONS.md": decisions_text.encode("utf-8"),
        "STATE.json": jbytes(updated_state),
    }
    if "open_problems_text" in p:
        planned["OPEN_PROBLEMS.md"] = (p["open_problems_text"].rstrip()+"\n").encode("utf-8")
    planned[SNAPSHOT] = snapshot_bytes(updated_state, clean_handover, decisions_text)
    planned[CHECKPOINT] = checkpoint_bytes(root, p["event_id"], planned)
    planned = {n: raw for n, raw in planned.items() if read_bytes(mempath(root, n)) != raw}
    with exclusive_commit_lock(root, args.token):
        for name, before in stage["base"].items():
            if hash_of(mempath(root, name)) != before:
                fail("CONCURRENT_EDIT", "Source changed before acquiring the commit lock")
        # Include ALL changes in a journal, with original backups and target hashes.
        txn = internal_path(root, "transactions/" + args.token, write=True)
        if txn.exists():
            fail("TOKEN", "Transaction already exists; inspect/recover before retry")
        txn.mkdir(parents=True, exist_ok=False)
        old_hashes = {}
        target_hashes = {}
        for n, b in planned.items():
            old = read_bytes(mempath(root, n))
            old_hashes[n] = digest(old) if old is not None else None
            target_hashes[n] = digest(b)
            if old is not None and n not in NO_BACKUP:
                atomic(txn / (n + BACKUP_EXT), old)
        journal = {"token": args.token, "event_id": p["event_id"], "status": "WRITING", "actor": args.approved_by,
                   "approval_reason": args.approval_reason, "before": old_hashes, "after": target_hashes,
                   "created_at": utc_now()}
        atomic(txn / "journal.json", jbytes(journal))
        # Preflight once more after preparing the recoverable journal.
        if manifest(root) != stage["observed_manifest"]:
            fail("CONCURRENT_EDIT", "Tracked file changed during commit; recover transaction")
        conflict_warnings = detect_conflicts(root)
        for n, h in old_hashes.items():
            if hash_of(mempath(root,n)) != h:
                fail("CONCURRENT_EDIT", "Source changed after backups; recover transaction")
        if args.simulate_crash_after == 0:
            fail("SIMULATED_CRASH", "Crash before first replacement; run recover")
        try:
            for i, (n, b) in enumerate(planned.items(), 1):
                atomic(mempath(root, n), b)
                if args.simulate_crash_after == i:
                    fail("SIMULATED_CRASH", "Simulated crash after " + n + "; run recover")
            for n, h in target_hashes.items():
                if hash_of(mempath(root,n)) != h:
                    fail("VERIFY", "Postwrite hash mismatch: " + n)
            journal["status"] = "COMMITTED"
            journal["finished_at"] = utc_now()
            atomic(txn / "journal.json", jbytes(journal))
            legacy = []
            unfinished(root, legacy)
            for folder in [txn] + legacy:  # plain write: a lost marker only costs one journal re-parse
                (folder / DONE_MARK).write_bytes(b"")
            drop_backups(txn)
            if stagefile is not None:
                stagefile.unlink(missing_ok=True)
            emit(status="COMMITTED", event_id=p["event_id"], modified=list(planned), checkpoint_sha256=target_hashes[CHECKPOINT],
                 **({"warnings": ["Ignored conflict-copy file; canonical non-conflict path was written: " + p for p in conflict_warnings]} if conflict_warnings else {}))
            return 0
        except Exception:
            # Keep journal intact for explicit recover. Never overwrite uncertain state.
            raise


def cmd_record(args, root):
    """One client call; no proposal file, pending token file, or handover echo."""
    validate_project(root)
    protocol_compatible(root)
    auto_sync_rules(root)
    status, details = check_status(root)
    if status in ("BLOCKED", "CHANGED"):
        fail("BLOCKED", f"Unsafe project state: {status} {details}")
    stage = make_stage(root, {})
    entry = args.entry
    if args.entry_file:
        entry = sys.stdin.read() if args.entry_file == "-" else Path(args.entry_file).read_text(encoding="utf-8-sig")
    handover = read_utf8(mempath(root, "CURRENT_HANDOVER.md")) or ""
    if args.handover_file:
        handover = Path(args.handover_file).read_text(encoding="utf-8-sig")
    if args.decision_file:
        decision = Path(args.decision_file).read_text(encoding="utf-8-sig").rstrip("\r\n")
        if not unscoped(decision).startswith("! DECISION ") or "\n" in decision:
            fail("DECISION", "Decision file must contain one complete verbatim DECISION line")
        if decision not in handover.splitlines():
            marker = "\nNEXT:"
            handover = handover.replace(marker, "\n" + decision + marker, 1) if marker in handover else handover.rstrip("\n") + "\n" + decision + "\n"
    fields = ("status", "active_task", "last_completed_item", "next_step", "open_problem_count")
    patch = {key: getattr(args, key) for key in fields if getattr(args, key) is not None}
    p = {"event_id": args.event_id, "updated_by": args.actor, "work_log_entry": entry.rstrip("\r\n"),
         "handover_text": handover, "state_patch": patch}
    if args.problems_file:
        p["open_problems_text"] = Path(args.problems_file).read_text(encoding="utf-8-sig")
    p = validate_proposal(p)
    blocked = privacy_gate(p)
    if blocked:
        return blocked
    blocked = language_gate(p, root)
    if blocked:
        return blocked
    if already_applied(root, p["event_id"]):
        check_event_reuse(root, p)
        emit(status="ALREADY_APPLIED", event_id=p["event_id"])
        return 0
    stage["proposal"] = p
    commit_args = argparse.Namespace(token=stage["token"], approved_by=args.actor,
                                     approval_reason=args.reason, simulate_crash_after=args.simulate_crash_after)
    return commit_stage(commit_args, root, stage, prechecked=True)


def cmd_recover(args, root):
    txns = unfinished(root)
    if not txns:
        emit(status="OK", unfinished=[])
        return 0
    report = []
    for token in txns:
        txn = internal_path(root, "transactions/" + token)
        j = load_json(txn / "journal.json")
        if j is None:
            # Crash between transaction mkdir and journal write: journal precedes every replacement, so no tracked file changed.
            if not args.apply:
                report.append({"transaction": token, "status": "RECOVERABLE", "action": "no journal => nothing replaced; recover --apply --approved-by codex|claude|muse marks it abandoned"})
                continue
            if not valid_actor(args.approved_by):
                fail("APPROVAL", "--approved-by <actor-id> required to restore")
            atomic(txn / "journal.json", jbytes({"token": token, "status": "RECOVERED", "note": "abandoned before journal write", "before": {}, "after": {},
                                                 "recovered_by": args.approved_by, "finished_at": utc_now()}))
            report.append({"transaction": token, "status": "RECOVERED"})
            continue
        if not isinstance(j, dict) or "before" not in j or "after" not in j:
            report.append({"transaction": token, "status": "BLOCKED", "reason": "Invalid journal"})
            continue
        safety = []
        for name, oldhash in j["before"].items():
            h = hash_of(mempath(root,name))
            if h not in (oldhash, j["after"].get(name)):
                safety.append(name)
            elif (oldhash is not None and not (name in NO_BACKUP and h == oldhash)
                  and hash_of(before_image(root, txn, name, oldhash)) != oldhash):
                safety.append(name + " (backup)")
        if safety:
            report.append({"transaction": token, "status": "BLOCKED", "unsafe": safety})
            continue
        if not args.apply:
            report.append({"transaction": token, "status": "RECOVERABLE", "action": "recover --apply --approved-by codex|claude|muse"})
            continue
        if not valid_actor(args.approved_by):
            fail("APPROVAL", "--approved-by <actor-id> required to restore")
        # Roll back only when every tracked file is still either before/after version.
        for name, oldhash in j["before"].items():
            target = mempath(root,name)
            if oldhash is None:
                if target.exists():
                    target.unlink()
            elif name in NO_BACKUP and hash_of(target) == oldhash:
                continue  # never replaced; no before-image needed
            else:
                atomic(target, read_bytes(before_image(root, txn, name, oldhash)))
        j["status"] = "RECOVERED"
        j["recovered_by"] = args.approved_by
        j["finished_at"] = utc_now()
        atomic(txn / "journal.json", jbytes(j))
        drop_backups(txn)
        emit_status = "RECOVERED"
        report.append({"transaction": token, "status": emit_status})
    status = "BLOCKED" if any(r["status"] == "BLOCKED" for r in report) else "OK"
    emit(status=status, transactions=report)
    return 2 if status == "BLOCKED" else 0


def cmd_snapshot(args, root):
    validate_project(root)
    protocol_compatible(root)
    if not valid_actor(args.approved_by):
        fail("APPROVAL", "Explicit client review required")
    auto_sync_rules(root)
    trimmed = persist_trim(root)
    check, reasons = check_status(root)
    if check == "BLOCKED":
        fail("BLOCKED", f"Integrity gate failed: {check} {reasons}")
    state = load_json(mempath(root, "STATE.json"))
    handover = read_utf8(mempath(root, "CURRENT_HANDOVER.md")) or ""
    orig = {n: hash_of(mempath(root,n)) for n in TRACKED}
    snap = snapshot_bytes(state, handover, read_utf8(mempath(root, "DECISIONS.md")) or "")
    planned = {SNAPSHOT: snap}
    cp = checkpoint_bytes(root, "baseline-reviewed", planned)
    if orig != {n: hash_of(mempath(root,n)) for n in TRACKED}:
        fail("CONCURRENT_EDIT", "Source changed during snapshot generation")
    atomic(mempath(root,SNAPSHOT), snap)
    atomic(mempath(root,CHECKPOINT), cp)
    emit(status="BASELINE_CREATED", reviewer=args.approved_by, warning="Snapshot indexes current data, does not verify technical claims",
         **({"conflict_warnings": reasons} if check == "WARNING" else {}),
         **({"trimmed_oldest": trimmed} if trimmed else {}))
    return 0


def cmd_migrate_case(args, root):
    """One-time, hash-verified migration from legacy .tMemory to canonical .tmemory."""
    matches = internal_dirs(root)
    if not matches:
        emit(status="ALREADY_CANONICAL", internal_dir=CANONICAL_INTERNAL, note="No internal transaction directory exists")
        return 0
    source = matches[0]
    if source.name == CANONICAL_INTERNAL:
        emit(status="ALREADY_CANONICAL", internal_dir=CANONICAL_INTERNAL)
        return 0
    if source.name != LEGACY_INTERNAL:
        fail("MEMORY_DIR_CASE", f"Unexpected internal directory case: {source.name}")
    if (source / "commit.lock").exists():
        fail("LOCKED", "Legacy commit lock exists; verify no active writer")
    pending = unfinished(root)
    if pending:
        fail("UNFINISHED_TRANSACTION", "Recover legacy transactions before migration: " + ", ".join(pending))
    for cur, subdirs, filenames in os.walk(source, followlinks=False):
        for name in filenames:
            if any(token in name.casefold() for token in CONFLICT_NAMES):
                continue
    before_sha, file_count = tree_fingerprint(source)
    target = mempath(root, CANONICAL_INTERNAL)
    temp = mempath(root, ".tmemory-case-migration-" + uuid.uuid4().hex)
    try:
        os.replace(source, temp)
        os.replace(temp, target)
    except Exception:
        if temp.exists() and not source.exists():
            os.replace(temp, source)
        raise
    active = internal_dirs(root)
    if len(active) != 1 or active[0].name != CANONICAL_INTERNAL:
        fail("VERIFY", "Canonical internal directory was not established")
    after_sha, after_count = tree_fingerprint(active[0])
    if before_sha != after_sha or file_count != after_count:
        fail("VERIFY", "Internal memory hash changed during case migration")
    evidence = {
        "migration": "case-only internal directory",
        "from": LEGACY_INTERNAL,
        "to": CANONICAL_INTERNAL,
        "migrated_at": utc_now(),
        "approved_by": args.approved_by,
        "before_tree_sha256": before_sha,
        "after_tree_sha256": after_sha,
        "file_count": file_count,
    }
    evidence_path = mempath(root, "MIGRATION_CASE_1.4.2.3.json")
    if evidence_path.exists():
        fail("EVIDENCE_EXISTS", "Migration evidence file already exists")
    atomic(evidence_path, jbytes(evidence))
    emit(status="MIGRATED", evidence=".ai-context/MIGRATION_CASE_1.4.2.3.json", **evidence)
    return 0


