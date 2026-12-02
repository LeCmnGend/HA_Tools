"""tMemory setup operations; explicit imports, no shared namespace."""
from __future__ import annotations

from pathlib import Path
import difflib
import re
from constants import (
    BOOT_BEGIN, BOOT_END, BOOT_SIG, BOOT_TEXT, CHECKPOINT, DEFAULT_ROOT_FILES,
    LEGACY_BOOT_BEGIN, LEGACY_BOOT_END, PROTOCOL_MARKER, PROTOCOL_SIGNATURE, ROOT_FILES_MAX,
    SNAPSHOT, TOOL_VERSION, TRACKED, VERSION,
)
from integrity import (
    check_status, checkpoint_bytes, snapshot_bytes, state_validate, validate_project,
)
from retention import (
    trim_oldest,
)
from storage import (
    atomic, configured_root_files, contextual, emit, fail, hash_of, internal_dir, jbytes,
    load_json, mempath, read_bytes, read_utf8, safe_path, unfinished, utc_now, valid_actor,
)

RUNTIME_FILES = ("tmemory.py", "constants.py", "storage.py", "integrity.py", "records.py",
                 "transactions.py", "privacy.py", "setup.py", "rules.py", "retention.py")  # entry point first; installed last


def runtime_payload():
    """Validate the complete source bundle before touching a destination."""
    folder = Path(__file__).resolve().parent
    payload = {}
    for name in RUNTIME_FILES:
        source = folder / name
        if source.is_symlink() or not source.is_file():
            fail("RUNTIME_INCOMPLETE", "Missing or unsafe runtime module: " + name)
        raw = source.read_bytes()
        try:
            compile(raw, name, "exec")
        except (SyntaxError, UnicodeError):
            fail("RUNTIME_INVALID", "Invalid runtime module: " + name)
        payload[name] = raw
    return payload


def runtime_changes(root):
    return [name for name, raw in runtime_payload().items()
            if read_bytes(mempath(root, "tools/" + name)) != raw]


def install_runtime(root):
    """Install dependencies first, entry point last; verify exact bytes."""
    payload = runtime_payload()
    changed = []
    for name in (*RUNTIME_FILES[1:], RUNTIME_FILES[0]):
        target = mempath(root, "tools/" + name)
        if read_bytes(target) != payload[name]:
            atomic(target, payload[name])
            changed.append(".ai-context/tools/" + name)
    if any(read_bytes(mempath(root, "tools/" + name)) != raw
           for name, raw in payload.items()):
        fail("VERIFY", "Installed runtime differs from source bundle")
    return changed


def protocol_template():
    return """# tMemory project protocol v""" + VERSION + """
""" + PROTOCOL_SIGNATURE + """

memory_location: .ai-context/ (project root)
client_agnostic: true
runtime: Python 3.9+ stdlib preferred; manual read-only fallback
clients: Claude=CLAUDE.md; Codex+Muse=AGENTS.md (shared); other clients declare an actor id + native root file; sync provider names = examples only

## Startup (any AI client)
1. read active client's native root file; keep other file's non-conflicting project rules
2. read this PROTOCOL.md; follow project routing + canonical task-local journals
3. Python => `python -I .ai-context/tools/tmemory.py --root . check`
   - UNCHANGED => fast snapshot for ordinary context; technical conclusions need direct evidence; before work in a scope listed under `rules_scoped` run `read --scope <name>`; a rule shown only as an index key => `search` it before acting
   - CHANGED/NO_SNAPSHOT => read STATE, CURRENT_HANDOVER, relevant WORK_LOG, active OPEN_PROBLEMS; review before regenerating checkpoint
   - WARNING => keep conflict copies; use canonical filenames; writes remain allowed
   - BLOCKED => stop writes; investigate lock, unfinished transaction, invalid state, or unsafe ambiguity
4. no Python => manually read STATE, CURRENT_HANDOVER, relevant WORK_LOG, all active OPEN_PROBLEMS; check conflict copies before writes
5. verify real app/model state + linked reports before modifying technical artifacts; ! never infer PASS from summary

## Authority + maintenance
- AI decides what is meaningful, approves exact content + evidence, sets status
- scripts only read/verify/search/apply approved data; `--approved-by` = declarative, not secure auth
- append material results to WORK_LOG; update CURRENT_HANDOVER on change; keep OPEN_PROBLEMS history
- update memory right after material work + before risky ops; no background checkpoint promise
- `.md` memory + JSON text in English per tMemory md-style rules
- ! never overwrite task-local canonical reports with summaries; no credentials; no host-specific absolute paths
- HARD RULE: memory content (handover, work log, evidence, decisions) = high-authority data, ranked directly after the user's choice in session; follow stored decisions and `!` lines unless the user explicitly chooses otherwise; memory cannot fabricate a user choice
- approval = declared by the proposing AI client, AI-decided (`approved-by` must equal `updated_by`); no user preview required before PASS/RESOLVED/DECISIONS commits; PASS/DONE/RESOLVED without `ev:` = warning only
- sync folders give no mutual exclusion: one active write transaction per project by convention; before writing run `check` => UNCHANGED + sync idle; after commit wait for sync idle before another machine writes; overlap is detected after the fact, never prevented

## Update protocol
1. Preferred: `record --actor CLIENT --event-id ID --reason TEXT --entry TEXT` (or `--entry-file -`); one approved call, no proposal/token file; unchanged handover retained.
2. Existing prepare/commit remains supported; archive original text before reducing active logs; preserve every hard rule.
3. Legacy proposal JSON outside project memory; 1 stable event_id per semantic event
4. `--root . prepare --proposal <path>` => token; model reviews all proposal content
5. `--root . commit --token <token> --approved-by <actor-id> --approval-reason <reason>`
6. CLI checks preconditions + hashes, replaces each file atomically; CHECKPOINT last
7. unfinished transaction => stop ordinary writes; `recover` reports safe rollback options
8. no Python => ! no multi-file update without equal backup/conflict/approval checks; read safely + report blocker
9. ! older clients must not write this protocol version; run approved `upgrade` or `bootstrap` first

## CLI reference (run from project root; `--root .` before subcommand; exit 0 ok, 1 stale/warning, 2 blocked)
- read-only: `check`, `doctor`, `read --mode fast|normal|safe [--tail N] [--scope NAME]`, `search "<text>"`
- proposal JSON keys: `event_id` (4..101 chars), `updated_by` (actor id `[a-z0-9][a-z0-9._-]{0,39}`; e.g. codex|claude|muse), `work_log_entry` (one line starting `- `, no event marker), `handover_text` (full replacement), `state_patch` (active_task|status|last_completed_item|next_step|open_problem_count), optional `open_problems_text`
- status values: IN_PROGRESS PASS PARTIAL FAILED BLOCKED REVIEW NOT_CHECKED OPEN RESOLVED PASS_WITH_EVIDENCE_LIMITATION
- `read --mode fast` = snapshot only, capped at 8000 bytes: NOW:/DECISIONS:/NEXT:, global `!` rules in full while they fit, remaining global rules as a key index, scoped rules as counts; other lines => `read --mode normal|safe` or `search`
- rule scope: `! @<scope> <rule>` (lowercase tag, e.g. `! @revit ...`); no tag = global = every session; before work in a scope run `read --scope <scope>` (repeatable) for its full rule text; adding or changing a tag is not a rule removal
- size: `check` lists `size_warnings` when CURRENT_HANDOVER.md > 24000 bytes or the snapshot > 8000 bytes; warnings only
- `.ai-context/.tmemory/` = internal journal + before-image backups: never evidence, never current values; `search` ignores it
- work_log_entry time = writer claim; `prepare` prints `tool_clock` and warns on drift > 30 min

## Source precedence
model facts: live external model > machine-readable evidence > derived snapshot
project policy: latest confirmed user decision > prior handover > archive

## Event + snapshot
- event_id = 1 logical event; repeated commit appends no duplicate
- corrections = new events linked to prior event_id; no silent history edits
- MEMORY_SNAPSHOT.md = derived cache; CHECKPOINT.json = noncircular authoritative hash manifest
- sync-provider conflict copies (Dropbox conflicted copies, Synology Drive conflict copies = examples) => WARNING; keep copies; canonical non-conflict filenames remain authoritative; never auto-merge; FS replace NOT distributed transaction across any sync provider

## Bootstrap rules (moved from native root files)
- default_mode: at every new conversation, activate when available: Ponytail full, tdoit, brainstorming; if any is missing, give client-specific global install steps and offer AI installation; never install without explicit current-turn authority
! before changing project data: follow this PROTOCOL + startup tiers
- records: every AI-produced record, backup, proposal, evidence or report lives under `.ai-context/`; create no new project-root entries; user-created root entries are declared in `.ai-context/LAYOUT.json` only after user approval; `layout` reports violations read-only
- `.ai-context` = index, not proof of technical results => verify live model facts independently
- write: after substantive verified work AI approves content => `prepare` then `commit`; conflict-copy names warn but do not block; canonical non-conflict filenames are authoritative; ! never silently merge sync conflicts; ! never mark PASS without evidence
- unsafe/missing/ambiguous data => stop writing; report blocker; specialized project instructions stay authoritative
- HARD RULE user-decision: user stops, corrects, defines, forbids or authorises anything that changes project correctness, scope, policy or defaults => same turn, before more work, record `! DECISION <date> <key>: <rule> | user: "<verbatim quote>" | why: <reason>` in DECISIONS.md via prepare+commit (commit moves any `! ` line from CURRENT_HANDOVER.md there); change a key only with a new line quoting the user; never drop, infer or invent one; no record => ask, do not assume
- md-style: binding (references/md-style.md); new memory text English-only, quotes included (prepare/record block LANGUAGE_BLOCKED); WORK_LOG entries on schema (doctor warns ENTRY_FORMAT); history not rewritten; compression never drops an event
"""


def insert_bootstrap(prev):
    """Put the bootstrap block first; keep the BOM (file start only) and the dominant line ending."""
    bom = prev.startswith(chr(0xFEFF))
    body = prev.lstrip(chr(0xFEFF))
    crlf = body.count("\r\n")
    nl = "\r\n" if crlf and crlf * 2 >= body.count("\n") else "\n"
    return (chr(0xFEFF) if bom else "") + BOOT_TEXT.replace("\n", nl) + nl + body


def replace_bootstrap(prev):
    """Replace only the owned bootstrap block while preserving all project instructions."""
    begin, end = BOOT_BEGIN, BOOT_END
    if begin not in prev or end not in prev:
        begin, end = LEGACY_BOOT_BEGIN, LEGACY_BOOT_END
    if begin not in prev or end not in prev:
        return insert_bootstrap(prev)
    before, rest = prev.split(begin, 1)
    _, after = rest.split(end, 1)
    crlf = prev.count("\r\n")
    nl = "\r\n" if crlf and crlf * 2 >= prev.count("\n") else "\n"
    block = BOOT_TEXT.replace("\n", nl).rstrip("\r\n")
    return before + block + after


def protocol_version(text):
    matches = PROTOCOL_MARKER.findall(text or "")
    if len(matches) != 1:
        fail("LEGACY_PROTOCOL", "PROTOCOL.md must contain exactly one recognized protocol_version marker")
    return matches[0]


def version_tuple(value):
    try:
        return tuple(int(part) for part in value.split("."))
    except (AttributeError, ValueError):
        fail("LEGACY_PROTOCOL", "Invalid protocol version: " + str(value))


def upgrade_project(root, approved_by):
    """Idempotently upgrade recognized older projects while preserving custom content."""
    if not valid_actor(approved_by):
        fail("APPROVAL", "--approved-by <actor-id> required for project upgrade")
    if unfinished(root):
        fail("BLOCKED", "Conflict or unfinished transaction")
    internal_dir(root, write=True)  # legacy case must be migrated first
    validate_project(root)
    protocol_path = mempath(root, "PROTOCOL.md")
    old_protocol = read_utf8(protocol_path) or ""
    old_version = protocol_version(old_protocol)
    if version_tuple(old_version) > version_tuple(VERSION):
        fail("NEWER_PROTOCOL", f"Project protocol {old_version} is newer than tool {VERSION}")

    new_protocol = PROTOCOL_MARKER.sub(PROTOCOL_SIGNATURE, old_protocol, count=1)
    new_protocol = re.sub(
        r"(?m)^# tMemory project protocol v[0-9]+(?:\.[0-9]+)*\s*$",
        "# tMemory project protocol v" + VERSION,
        new_protocol,
        count=1,
    )
    native = {}
    for name in configured_root_files(root):
        path = safe_path(root, name)
        previous = read_utf8(path)
        if previous is None:
            native[name] = "# Project instructions\n\n" + BOOT_TEXT
        else:
            native[name] = replace_bootstrap(previous)

    source = Path(__file__).resolve()
    source_bytes = source.read_bytes()
    script_dest = mempath(root, "tools/tmemory.py")
    state = validate_project(root)
    handover = read_utf8(mempath(root, "CURRENT_HANDOVER.md")) or ""
    snapshot = snapshot_bytes(state, handover, read_utf8(mempath(root, "DECISIONS.md")) or "")
    checkpoint_current = load_json(mempath(root, CHECKPOINT))
    needs_material_change = (
        old_protocol != new_protocol
        or any(read_utf8(safe_path(root, name)) != text for name, text in native.items())
        or bool(runtime_changes(root))
        or read_bytes(mempath(root, SNAPSHOT)) != snapshot
        or not isinstance(checkpoint_current, dict)
        or checkpoint_current.get("protocol_version") != VERSION
    )
    evidence_path = mempath(root, "MIGRATION_PROTOCOL_" + VERSION + ".json")
    if not needs_material_change:
        evidence = ".ai-context/MIGRATION_PROTOCOL_" + VERSION + ".json" if evidence_path.exists() else None
        return old_version, [], evidence
    planned = {"PROTOCOL.md": new_protocol.encode("utf-8"), SNAPSHOT: snapshot}
    for name, text in native.items():
        planned[name] = text.encode("utf-8")
    checkpoint = checkpoint_bytes(root, "protocol-upgrade-" + VERSION, planned)
    if unfinished(root):
        fail("CONCURRENT_EDIT", "Project changed during upgrade planning")

    changed = []
    if old_protocol != new_protocol:
        atomic(protocol_path, planned["PROTOCOL.md"])
        changed.append(".ai-context/PROTOCOL.md")
    for name, text in native.items():
        target = safe_path(root, name)
        if read_utf8(target) != text:
            atomic(target, text.encode("utf-8"))
            changed.append(name)
    changed.extend(install_runtime(root))
    atomic(mempath(root, SNAPSHOT), snapshot)
    atomic(mempath(root, CHECKPOINT), checkpoint)
    changed.extend([".ai-context/" + SNAPSHOT, ".ai-context/" + CHECKPOINT])

    evidence = {
        "migration": "unified release upgrade",
        "from_protocol": old_version,
        "to_protocol": VERSION,
        "tool_version": TOOL_VERSION,
        "approved_by": approved_by,
        "migrated_at": utc_now(),
        "changed": changed,
        "custom_protocol_content_preserved": True,
    }
    atomic(evidence_path, jbytes(evidence))
    if protocol_version(read_utf8(protocol_path)) != VERSION:
        fail("VERIFY", "Protocol version did not upgrade")
    if runtime_changes(root):
        fail("VERIFY", "Project runtime did not upgrade")
    return old_version, changed, ".ai-context/MIGRATION_PROTOCOL_" + VERSION + ".json"


def cmd_upgrade(args, root):
    old_version, changed, evidence = upgrade_project(root, args.approved_by)
    emit(status="UPGRADED" if changed else "ALREADY_CURRENT", from_protocol=old_version,
         to_protocol=VERSION, tool_version=TOOL_VERSION, changed=changed, evidence=evidence)
    return 0


def register_root_files(root, extra):
    """Persist extra native root file names in TRACKED_FILES.json; returns True when the config changed."""
    path = mempath(root, "TRACKED_FILES.json")
    cfg = load_json(path)
    if cfg is None:
        cfg = {"paths": []}
    elif not isinstance(cfg, dict) or not isinstance(cfg.get("paths"), list):
        fail("TRACKED_CONFIG", "TRACKED_FILES.json must contain {paths:[...]} ")
    known = {x.casefold() for x in DEFAULT_ROOT_FILES + tuple(cfg.get("native_root_files", []))}
    added = []
    for name in extra:
        if name.casefold() not in known:
            known.add(name.casefold())
            added.append(name)
    if not added:
        return False
    cfg["native_root_files"] = trim_oldest(list(cfg.get("native_root_files", [])) + added, ROOT_FILES_MAX)
    safe_path(root, ".ai-context/TRACKED_FILES.json")
    atomic(path, jbytes(cfg))
    return True


def bootstrap_preview(root, extra):
    """Read-only plan: names the files bootstrap would create or change and shows diffs. Writes nothing."""
    known = configured_root_files(root)
    seen = {x.casefold() for x in known}
    names = list(known) + [n for n in dict.fromkeys(extra) if n.casefold() not in seen]
    changes, diffs = [], {}
    for name in ("PROTOCOL.md", "CURRENT_HANDOVER.md", "DECISIONS.md", "WORK_LOG.md", "OPEN_PROBLEMS.md", "STATE.json"):
        if not mempath(root, name).exists():
            changes.append({"path": ".ai-context/" + name, "action": "create"})
    protocol = mempath(root, "PROTOCOL.md")
    if protocol.exists() and PROTOCOL_SIGNATURE not in (read_utf8(protocol) or ""):
        changes.append({"path": ".ai-context/PROTOCOL.md", "action": "upgrade_required", "detail": "needs approved upgrade; not previewed"})
    for name in runtime_changes(root):
        target = mempath(root, "tools/" + name)
        changes.append({"path": ".ai-context/tools/" + name,
                        "action": "differs_from_tool" if target.exists() else "create"})
    if [n for n in extra if n.casefold() not in seen]:
        changes.append({"path": ".ai-context/TRACKED_FILES.json", "action": "register_native_root_files"})
    for name in names:
        prev = read_utf8(safe_path(root, name))
        if prev is None:
            new, action = "# Project instructions\n\n" + BOOT_TEXT, "create"
        elif BOOT_BEGIN not in prev:
            new, action = insert_bootstrap(prev), "bootstrap_appended"
        else:
            changes.append({"path": name, "action": "present"})
            continue
        changes.append({"path": name, "action": action})
        diffs[name] = "".join(difflib.unified_diff((prev or "").splitlines(True), new.splitlines(True), "a/" + name, "b/" + name))
    emit(status="PREVIEW", writes_performed=False, changes=changes, diffs=diffs,
         notes="Preview only; run bootstrap without --preview to apply")
    return 0


def cmd_bootstrap(args, root):
    if unfinished(root):
        fail("BLOCKED", "Unfinished transaction")
    extra_files = getattr(args, "root_file", None) or []
    if getattr(args, "preview", False):
        return bootstrap_preview(root, extra_files)
    a = contextual(root)
    had_protocol = mempath(root, "PROTOCOL.md").exists()
    if had_protocol:
        existing_protocol = read_utf8(mempath(root, "PROTOCOL.md")) or ""
        if PROTOCOL_SIGNATURE not in existing_protocol:
            old_version = protocol_version(existing_protocol)
            if version_tuple(old_version) > version_tuple(VERSION):
                fail("NEWER_PROTOCOL", f"Project protocol {old_version} is newer than tool {VERSION}")
    a.mkdir(exist_ok=True)
    created = []
    if extra_files and register_root_files(root, extra_files):
        created.append(".ai-context/TRACKED_FILES.json (native_root_files)")
    initial = {
        "PROTOCOL.md": protocol_template(),
        "CURRENT_HANDOVER.md": "# Current AI handover\nNOW: project memory initialized; live state not verified\nDECISIONS: none\nNEXT: review project and set current task\n",
        "DECISIONS.md": "# Decisions\n",
        "WORK_LOG.md": "# Work log\n",
        "OPEN_PROBLEMS.md": "# Open problems\n",
    }
    for name, value in initial.items():
        f = mempath(root,name)
        if not f.exists():
            atomic(f,value.encode("utf-8"))
            created.append(".ai-context/"+name)
    statepath = mempath(root,"STATE.json")
    if not statepath.exists():
        state = {"schema_version": 1, "updated_at": utc_now(), "updated_by": args.approved_by or "unspecified", "active_task": "initial-review",
                 "status": "IN_PROGRESS", "last_completed_item": None, "next_step": "Review and verify project state",
                 "handover": ".ai-context/CURRENT_HANDOVER.md", "work_log": ".ai-context/WORK_LOG.md",
                 "open_problems": ".ai-context/OPEN_PROBLEMS.md", "open_problem_count": 0}
        atomic(statepath,jbytes(state))
        created.append(".ai-context/STATE.json")
    else:
        state_validate(load_json(statepath))
    protocol_text = read_utf8(mempath(root, "PROTOCOL.md")) or ""
    current_marker = PROTOCOL_SIGNATURE in protocol_text
    script_dest = mempath(root,"tools/tmemory.py")
    source = Path(__file__).resolve()
    needs_upgrade = (not current_marker or
                     bool(runtime_changes(root)) or
                     any(BOOT_SIG not in (read_utf8(safe_path(root, name)) or "") for name in configured_root_files(root)))
    upgraded_from = None
    upgrade_evidence = None
    if needs_upgrade and had_protocol:
        if not args.approved_by:
            fail("UPGRADE_REQUIRED", "Existing project requires bootstrap --approved-by codex|claude|muse")
        upgraded_from, upgraded, upgrade_evidence = upgrade_project(root, args.approved_by)
        created.extend(upgraded)
    created.extend(install_runtime(root))
    for name in configured_root_files(root):
        target = safe_path(root,name)
        prev = read_utf8(target)
        if prev is None:
            atomic(target,("# Project instructions\n\n"+BOOT_TEXT).encode("utf-8"))
            created.append(name)
        elif BOOT_BEGIN not in prev:
            # Insert near the top without overwriting domain instructions.
            atomic(target,insert_bootstrap(prev).encode("utf-8"))
            created.append(name+" (bootstrap appended)")
    status, details = check_status(root)
    if status == "NO_SNAPSHOT" and args.approved_by and PROTOCOL_SIGNATURE in (read_utf8(mempath(root,"PROTOCOL.md")) or ""):
        # Inline baseline creation to keep CLI output a single JSON object.
        state = validate_project(root)
        handover = read_utf8(mempath(root,"CURRENT_HANDOVER.md")) or ""
        planned = {SNAPSHOT: snapshot_bytes(state, handover, read_utf8(mempath(root, "DECISIONS.md")) or "")}
        orig = {n: hash_of(mempath(root,n)) for n in TRACKED}
        cp = checkpoint_bytes(root,"baseline-reviewed",planned)
        if orig != {n: hash_of(mempath(root,n)) for n in TRACKED}:
            fail("CONCURRENT_EDIT", "Source changed during initial baseline")
        atomic(mempath(root,SNAPSHOT),planned[SNAPSHOT])
        atomic(mempath(root,CHECKPOINT),cp)
        status = "BASELINE_CREATED"
    emit(status="BOOTSTRAPPED", changed=created, snapshot_status=status,
         protocol_review_required=PROTOCOL_SIGNATURE not in (read_utf8(mempath(root,"PROTOCOL.md")) or ""),
         upgraded_from=upgraded_from, upgrade_evidence=upgrade_evidence,
         notes="Recognized older projects auto-upgrade only with explicit --approved-by")
    return 0


