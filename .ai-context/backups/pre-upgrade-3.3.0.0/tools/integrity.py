"""tMemory integrity operations; explicit imports, no shared namespace."""
from __future__ import annotations

import datetime as dt
import hashlib
import json
from constants import (
    CHECKPOINT, DECISION_LINE, DEFAULT_ROOT_FILES, INDEX_KEY_CHARS, PROTOCOL_SIGNATURE,
    RULES_BEGIN, RULES_END, SCOPE_TAG, SNAPSHOT, SNAPSHOT_BYTES_MAX, STATE_STATUSES, TRACKED,
    TRACKED_ARTIFACT_PREFIX, TRACKED_MAX, VERSION,
)
from retention import (
    trim_oldest,
)
from storage import (
    configured_root_files, detect_conflicts, digest, fail, jbytes, load_json, lock_path,
    mempath, read_bytes, read_utf8, safe_path, unfinished, utc_now,
)

def tracked_artifacts(root):
    cfg = load_json(mempath(root, "TRACKED_FILES.json"))
    if cfg is None:
        return []
    if not isinstance(cfg, dict) or not isinstance(cfg.get("paths"), list):
        fail("TRACKED_CONFIG", "TRACKED_FILES.json must contain {paths:[...]} ")
    items = cfg["paths"]
    if any(not isinstance(x,str) or not x for x in items) or len(set(items)) != len(items):
        fail("TRACKED_CONFIG", "Invalid/duplicate tracked artifacts")
    items = trim_oldest(items, TRACKED_MAX)
    for rel in items:
        if (rel.startswith(".ai-context/") and not rel.startswith(TRACKED_ARTIFACT_PREFIX)) or rel in configured_root_files(root):
            fail("TRACKED_CONFIG", "Memory/native instruction files already tracked")
        safe_path(root,rel)
    return items


def file_digest_size(path):
    if not path.is_file():
        return None
    h = hashlib.sha256()
    size = 0
    with path.open("rb") as f:
        for block in iter(lambda: f.read(1024*1024), b""):
            size += len(block)
            h.update(block)
    return {"sha256":h.hexdigest(), "size":size}


def manifest(root, including_snapshot=True):
    tracked = list(TRACKED)
    if including_snapshot:
        tracked.append(SNAPSHOT)
    out = {}
    for name in tracked:
        p = mempath(root, name)
        raw = read_bytes(p)
        if raw is not None:
            raw = norm_bytes(raw)
            out[name] = {"sha256": digest(raw), "size": len(raw)}
    for name in configured_root_files(root):
        raw = read_bytes(safe_path(root, name))
        if raw is not None:
            raw = norm_bytes(raw)
            out[name] = {"sha256": digest(raw), "size": len(raw)}
    cfg_path = mempath(root,"TRACKED_FILES.json")
    raw_cfg = read_bytes(cfg_path)
    if raw_cfg is not None:
        raw_cfg = norm_bytes(raw_cfg)
        out["TRACKED_FILES.json"] = {"sha256": digest(raw_cfg), "size": len(raw_cfg)}
    for rel in tracked_artifacts(root):
        target = safe_path(root,rel)
        info = file_digest_size(target)
        if info is not None:
            out["artifact:"+rel] = info
    return out


def norm_bytes(raw: bytes):
    """Text-file view for drift detection: ignore a leading UTF-8 BOM and CRLF vs LF (editors/Windows tools rewrite these)."""
    if raw.startswith(b"\xef\xbb\xbf"):
        raw = raw[3:]
    return raw.replace(b"\r\n", b"\n")


def rule_scope(line):
    m = SCOPE_TAG.match(line)
    return m.group(1) if m else "global"


def unscoped(line):
    """Rule text without its scope tag: adding or changing a tag never counts as removing the rule."""
    return SCOPE_TAG.sub("! ", line, count=1)


def rule_key(line):
    """Searchable handle: the DECISION key, else the exact leading text of the rule."""
    m = DECISION_LINE.match(line)
    return m.group(2) if m else unscoped(line)[2:2 + INDEX_KEY_CHARS].strip()


def handover_rules(handover):
    return [l.strip() for l in (handover or "").splitlines() if l.strip().startswith("! ")]


def scope_counts(rules):
    out = {}
    for line in rules:
        out[rule_scope(line)] = out.get(rule_scope(line), 0) + 1
    return out


def snapshot_bytes(state, handover, decisions=""):
    """Derived cache, at most SNAPSHOT_BYTES_MAX bytes. Global rules: full text while it fits, the rest as a
    searchable key index; scoped rules: counts only (`read --scope NAME` loads them). Nothing is dropped from
    CURRENT_HANDOVER.md; authoritative hashes live in CHECKPOINT.json."""
    details = [l.strip() for l in (handover or "").splitlines() if l.strip().startswith(("NOW:", "DECISIONS:", "NEXT:"))][:12]
    rules = list(dict.fromkeys(handover_rules(decisions) + handover_rules(handover)))  # DECISIONS.md is the rule home
    def short(s, maxlen):
        return str(s if s is not None else "none").replace("\n", " ")[:maxlen]
    def size(items):
        return sum(len(x.encode("utf-8")) + 1 for x in items)
    head = ["# tMemory " + VERSION + " derived snapshot", "cache_only: true; byte_cap: %d; rules may be index-only" % SNAPSHOT_BYTES_MAX,
            "authoritative: STATE.json; CURRENT_HANDOVER.md; DECISIONS.md; WORK_LOG.md; OPEN_PROBLEMS.md",
            "active_task: " + short(state.get("active_task"), 180),
            "status: " + short(state.get("status"), 60),
            "next_step: " + short(state.get("next_step"), 350),
            "updated_at: " + short(state.get("updated_at"), 80),
            "updated_by: " + short(state.get("updated_by"), 30)]
    preview = "\n".join(details)[:1450].rstrip()
    if preview:
        head.append(preview)
    counts = scope_counts(rules)
    scoped = ["rules_scoped (not shown; `read --scope NAME` before work in that scope): "
              + "; ".join("@%s %d" % (s, n) for s, n in sorted(counts.items()) if s != "global")] if any(s != "global" for s in counts) else []
    budget = SNAPSHOT_BYTES_MAX - size(head) - size(scoped) - 200  # 200 = the two label lines below
    globals_ = [r for r in rules if rule_scope(r) == "global"]
    plain = [r for r in globals_ if not DECISION_LINE.match(r)]  # standing hard rules first, file order
    decisions = sorted((r for r in globals_ if DECISION_LINE.match(r)), key=lambda r: DECISION_LINE.match(r).group(1), reverse=True)  # newest first
    keys = [rule_key(r) for r in plain + decisions]
    index_reserve = min(budget // 2, size(keys) + len(keys) + 60)  # every global rule stays findable before any gets full text
    full, indexed, used = [], [], 0
    for r in plain + decisions:
        cost = len(r.encode("utf-8")) + 1
        if used + cost <= budget - index_reserve:
            full.append(r)
            used += cost
        else:
            indexed.append(rule_key(r))
    out = list(head)
    if full:
        out.append("rules_full (global, %d of %d):" % (len(full), len(globals_)))
        out += full
    if indexed:
        room, shown = budget - used - 60, []  # 60 = "; +N more" tail and separators slack
        for k in indexed:
            room -= len(k.encode("utf-8")) + 2
            if room < 0:
                break
            shown.append(k)
        more = len(indexed) - len(shown)
        out.append("rules_index (global, key only, %d; `search \"<key>\"` or `read --mode normal` for text): " % len(indexed)
                   + "; ".join(shown) + ("; +%d more" % more if more else ""))
    return ("\n".join(out + scoped) + "\n").encode("utf-8")


def checkpoint_bytes(root, event_id, planned):
    tracked = manifest(root)
    for name, raw in planned.items():
        if name == CHECKPOINT:
            continue
        normalized = norm_bytes(raw)
        tracked[name] = {"sha256": digest(normalized), "size":len(normalized)}
    staged_state = planned.get("STATE.json")
    st = json.loads(staged_state) if staged_state is not None else load_json(mempath(root,"STATE.json"))
    return jbytes({"protocol_version": VERSION, "created_at": utc_now(),
                   "state_updated_at": st.get("updated_at"), "last_event_id": event_id, "manifest": tracked,
                   "shared_rules": shared_rules_record(root)})


def check_status(root):
    conflicts = detect_conflicts(root)
    conflict_details = ["Ignored conflict-copy file; canonical non-conflict path remains authoritative: " + p for p in conflicts]
    lock = lock_path(root)
    if lock.exists():
        return "BLOCKED", ["Commit lock exists; verify active process before clearing"] + conflict_details
    pending = unfinished(root)
    if pending:
        return "BLOCKED", ["Unfinished transactions: " + ", ".join(pending)] + conflict_details
    checkpoint = load_json(mempath(root, CHECKPOINT))
    snap = read_bytes(mempath(root, SNAPSHOT))
    if checkpoint is None or snap is None:
        return "NO_SNAPSHOT", ["Missing checkpoint or snapshot"] + conflict_details
    if not isinstance(checkpoint, dict) or not isinstance(checkpoint.get("manifest"), dict):
        return "BLOCKED", ["Invalid checkpoint structure"] + conflict_details
    old_ts = checkpoint.get("state_updated_at")
    if old_ts:
        state = load_json(mempath(root,"STATE.json"))
        if isinstance(state, dict) and state.get("updated_at"):
            try:
                now_ts = dt.datetime.fromisoformat(state["updated_at"])
                prev_ts = dt.datetime.fromisoformat(old_ts)
                if now_ts < prev_ts:
                    return "BLOCKED", ["STATE timestamp regressed since checkpoint"] + conflict_details
            except (ValueError, TypeError):
                return "BLOCKED", ["Invalid STATE/checkpoint timestamp"] + conflict_details
    old = checkpoint["manifest"]
    current = manifest(root)
    if old != current:
        changed = sorted(set(old).union(current) - {k for k in set(old)&set(current) if old[k] == current[k]})
        return "CHANGED", changed + conflict_details
    if conflicts:
        return "WARNING", conflict_details
    return "UNCHANGED", []


def state_validate(obj):
    if not isinstance(obj, dict):
        fail("INVALID_STATE", "STATE must be a JSON object")
    if not isinstance(obj.get("schema_version"), int) or isinstance(obj.get("schema_version"), bool) or obj["schema_version"] < 1:
        fail("INVALID_STATE", "Missing/incompatible schema_version")
    if not isinstance(obj.get("status"), str) or obj["status"] not in STATE_STATUSES:
        fail("INVALID_STATE", "Unexpected project status")
    for key in ("updated_at", "updated_by", "active_task", "next_step"):
        if key not in obj:
            fail("INVALID_STATE", "Missing state key: " + key)
    try:
        dt.datetime.fromisoformat(obj["updated_at"])
    except (TypeError, ValueError):
        fail("INVALID_STATE", "Invalid updated_at")
    return obj


def protocol_compatible(root):
    txt = read_utf8(mempath(root,"PROTOCOL.md")) or ""
    if PROTOCOL_SIGNATURE not in txt:
        fail("LEGACY_PROTOCOL", "Existing PROTOCOL.md lacks " + VERSION + " reviewed marker; migrate project rules before writing")


def validate_project(root):
    missing = [n for n in TRACKED if not mempath(root, n).is_file()]
    if missing:
        fail("MISSING_MEMORY", ", ".join(missing))
    return state_validate(load_json(mempath(root, "STATE.json")))


def shared_block(raw):
    """(before, block, after) of a root file; None unless exactly one marker pair is present."""
    raw = norm_bytes(raw)
    if raw.count(RULES_BEGIN) != 1 or raw.count(RULES_END) != 1:
        return None
    start, end = raw.index(RULES_BEGIN), raw.index(RULES_END) + len(RULES_END)
    if end <= start:
        return None
    return raw[:start], raw[start:end], raw[end:]
def shared_rules_read(root):
    """(before, block, after) per native root file, or None when any file lacks a usable marker pair."""
    out = {}
    for name in DEFAULT_ROOT_FILES:
        raw = read_bytes(safe_path(root, name))
        parts = shared_block(raw) if raw is not None else None
        if parts is None:
            return None
        out[name] = parts
    return out
def shared_rules_record(root):
    """Checkpoint field: digests of each root file's block and of its text outside the block."""
    parts = shared_rules_read(root)
    if parts is None:
        return None
    return {"block": {n: digest(p[1]) for n, p in parts.items()},
            "outside": {n: digest(p[0] + p[2]) for n, p in parts.items()}}
