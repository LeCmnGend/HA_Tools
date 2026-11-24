"""tMemory rules operations; dependencies supplied by CLI assembly."""
from __future__ import annotations

def layout_config(root):
    """User-declared root entries (exact names or fnmatch globs); no LAYOUT.json = none declared."""
    raw = load_json(mempath(root, LAYOUT_FILE))
    if raw is None:
        return []
    names = raw.get("user_managed") if isinstance(raw, dict) else None
    if not isinstance(names, list) or not all(isinstance(n, str) and n and "/" not in n and "\\" not in n for n in names):
        fail("LAYOUT_CONFIG", "LAYOUT.json needs user_managed: a list of root entry names or globs")
    return names


def layout_report(root):
    """Read-only audit of project-root entries against the record layout; moves nothing."""
    declared = [n.casefold() for n in layout_config(root)]
    native = {n.casefold() for n in configured_root_files(root)}
    issues = []
    for child in sorted(root.iterdir(), key=lambda p: p.name.casefold()):
        low = child.name.casefold()
        if low in SYSTEM_ROOT_ENTRIES or low in native or any(fnmatch.fnmatchcase(low, pat) for pat in declared):
            continue
        suspect = AI_ARTIFACT_HINT.search(child.name) is not None or child.name.lower().endswith(AI_NOTE_SUFFIXES)
        item = {"level": "WARNING", "code": "UNDECLARED_ROOT_ENTRY", "path": child.name,
                "kind": "dir" if child.is_dir() else "file", "suspect_ai_artifact": suspect}
        if suspect:
            item["suggested_target"] = ".ai-context/artifacts/" + child.name
        issues.append(item)
    return ("WARNING" if issues else "OK"), issues


def do_doctor(root):
    issues = []
    for name in TRACKED:
        path = mempath(root, name)
        if not path.is_file():
            issues.append({"level": "BLOCKED", "code": "MISSING", "path": name})
        else:
            try:
                read_utf8(path)
            except MemoryErrorT as ex:
                issues.append({"level": "BLOCKED", "code": ex.code, "path": name})
    try:
        state = state_validate(load_json(mempath(root,"STATE.json")))
        for field in ("handover", "work_log", "open_problems"):
            ref = state.get(field)
            if isinstance(ref, str):
                candidate = safe_path(root, ref)
                if not candidate.is_file():
                    issues.append({"level":"WARNING", "code":"BROKEN_REFERENCE", "field":field, "path":ref})
        if PROTOCOL_SIGNATURE not in (read_utf8(mempath(root,"PROTOCOL.md")) or ""):
            issues.append({"level":"BLOCKED", "code":"LEGACY_PROTOCOL", "detail":"Review and migrate shared project protocol before writing"})
    except MemoryErrorT as ex:
        issues.append({"level": "BLOCKED", "code": ex.code, "detail": ex.message})
    for name in configured_root_files(root):
        path = safe_path(root, name)
        txt = read_utf8(path)
        if txt is None or BOOT_BEGIN not in txt or BOOT_END not in txt:
            if txt is not None and LEGACY_BOOT_BEGIN in txt and LEGACY_BOOT_END in txt:
                issues.append({"level": "WARNING", "code": "LEGACY_BOOTSTRAP", "path": name, "detail": "Run upgrade --approved-by codex|claude|muse"})
                continue
            issues.append({"level": "WARNING", "code": "BOOTSTRAP", "path": name})
        else:
            section = txt.split(BOOT_BEGIN, 1)[1].split(BOOT_END, 1)[0]
            if BOOT_SIG not in section:
                issues.append({"level": "WARNING", "code": "LEGACY_BOOTSTRAP", "path": name, "detail": "Bootstrap text predates protocol " + VERSION + "; review and replace only the marked section"})
    if not mempath(root, "tools/tmemory.py").is_file():
        issues.append({"level": "WARNING", "code": "SCRIPT_NOT_PORTABLE"})
    for name in ("CURRENT_HANDOVER.md", "MEMORY_SNAPSHOT.md", "WORK_LOG.md"):
        count = len((read_utf8(mempath(root, name)) or "").splitlines())
        cap = HANDOVER_LINES_MAX if name == "CURRENT_HANDOVER.md" else ACTIVE_FILE_LINES_MAX
        if count > cap:
            detail = (f"{count} lines > {cap}: delete finished items, keep unfinished as new lines, trim to {HANDOVER_LINES_TARGET}; never drop ! or DECISION lines"
                      if name == "CURRENT_HANDOVER.md" else f"{count} lines > {cap}: WORK_LOG is append-only; never drop DECISION lines")
            issues.append({"level": "WARNING", "code": "ACTIVE_FILE_OVER_LIMIT", "path": name, "detail": detail})
    for warning in size_warnings(root):
        issues.append({"level": "WARNING", "code": "ACTIVE_FILE_OVER_BYTES", "detail": warning})
    try:
        cfg = load_json(mempath(root, "TRACKED_FILES.json"))
        for key, limit in (("paths", TRACKED_MAX), ("native_root_files", ROOT_FILES_MAX)):
            if isinstance(cfg, dict) and isinstance(cfg.get(key), list) and len(cfg[key]) > limit:
                issues.append({"level":"WARNING", "code":"TRACKED_OVER_LIMIT", "path":key,
                               "detail":f"{len(cfg[key])} > {limit}: every entry retained; review configuration without dropping tracked files"})
        for rel in tracked_artifacts(root):
            if not safe_path(root,rel).is_file():
                issues.append({"level":"WARNING", "code":"TRACKED_MISSING", "path":rel})
    except MemoryErrorT as ex:
        issues.append({"level":"BLOCKED", "code":ex.code, "detail":ex.message})
    log = read_utf8(mempath(root, "WORK_LOG.md")) or ""
    events = MARKER.findall(log)
    dupes = sorted({e for e in events if events.count(e) > 1})
    if dupes:
        issues.append({"level": "BLOCKED", "code": "DUPLICATE_EVENT_IDS", "events": dupes})
    entries = [l for l in log.splitlines() if l.startswith("- ")]
    malformed = [l for l in entries if not entry_format_ok(l)]
    if malformed:
        issues.append({"level": "WARNING", "code": "ENTRY_FORMAT", "detail": f"{len(malformed)} of {len(entries)} WORK_LOG entries off md-style schema; kept as written, new writes are gated"})
    legacy = {}
    for name in ("CURRENT_HANDOVER.md", "MEMORY_SNAPSHOT.md", "WORK_LOG.md", "OPEN_PROBLEMS.md", "PROTOCOL.md"):
        n = sum(1 for l in (read_utf8(mempath(root, name)) or "").splitlines() if has_non_english(l))
        if n:
            legacy[name] = n
    if legacy:
        issues.append({"level": "WARNING", "code": "NON_ENGLISH_HISTORY", "details": legacy, "detail": "history kept as written; new text is gated"})
    try:
        issues.extend(layout_report(root)[1])
    except MemoryErrorT as ex:
        issues.append({"level": "BLOCKED", "code": ex.code, "detail": ex.message})
    check, details = check_status(root)
    if check == "BLOCKED":
        issues.append({"level": "BLOCKED", "code": check, "details": details})
    elif check != "UNCHANGED":
        issues.append({"level": "WARNING", "code": check, "details": details})
    status = "BLOCKED" if any(i["level"] == "BLOCKED" for i in issues) else "WARNING" if issues else "OK"
    return status, issues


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


def shared_rules_plan(root):
    """(status, source, parts). DRIFT = one file's block changed since the checkpoint and no text outside any block changed."""
    parts = shared_rules_read(root)
    if parts is None:
        return "UNMARKED", None, None
    blocks = {n: digest(p[1]) for n, p in parts.items()}
    if len(set(blocks.values())) == 1:
        return "SYNCED", None, parts
    base = (load_json(mempath(root, CHECKPOINT)) or {}).get("shared_rules") or {}
    changed = [n for n in DEFAULT_ROOT_FILES if blocks[n] != (base.get("block") or {}).get(n)]
    if len(changed) != 1:
        return "CONFLICT", None, parts
    outside = {n: digest(p[0] + p[2]) for n, p in parts.items()}
    if outside != base.get("outside"):
        return "BLOCKED", changed[0], parts
    return "DRIFT", changed[0], parts


def auto_sync_rules(root):
    """Copy a block-only edit to the other root files and refresh the checkpoint in one locked step."""
    status, source, parts = shared_rules_plan(root)
    if status == "UNMARKED":
        raw_files = [read_bytes(safe_path(root, name)) or b"" for name in DEFAULT_ROOT_FILES]
        if all(RULES_BEGIN not in raw and RULES_END not in raw for raw in raw_files):
            return []
        fail("RULES_MARKERS", "Shared-rule markers missing or duplicated in " + ", ".join(DEFAULT_ROOT_FILES))
    if status == "CONFLICT":
        fail("RULES_CONFLICT", "Shared rules differ and more than one root file changed since checkpoint; resolve by hand")
    if status == "BLOCKED":
        fail("RULES_OUTSIDE", source + " changed outside the shared-rule block; review it, then run snapshot --approved-by <client>")
    if status != "DRIFT":
        return []
    stamp = re.sub(r"[^0-9A-Za-z]", "", utc_now())
    block = parts[source][1]
    propagated = []
    with exclusive_commit_lock(root, "shared-rules-" + stamp):
        for name in DEFAULT_ROOT_FILES:
            if name == source:
                continue
            raw = read_bytes(safe_path(root, name))
            before, _, after = parts[name]
            atomic(internal_path(root, "rules-backup/" + stamp + "-" + name, write=True), raw)
            out = before + block + after
            if b"\r\n" in raw:  # keep the file's own line endings; hashing is CRLF-insensitive
                out = out.replace(b"\n", b"\r\n")
            atomic(safe_path(root, name), out)
            propagated.append(name)
        atomic(mempath(root, CHECKPOINT), checkpoint_bytes(root, "shared-rules-" + stamp, {}))
    return propagated


def cmd_sync_rules(args, root):
    validate_project(root)
    protocol_compatible(root)
    propagated = auto_sync_rules(root)
    emit(status="PROPAGATED" if propagated else "SYNCED", propagated_to=propagated)
    return 0


def size_warnings(root):
    """Byte caps on the files a client reads whole; warnings only, nothing is trimmed."""
    out = []
    for name, cap, fix in (("CURRENT_HANDOVER.md", HANDOVER_BYTES_MAX, "tag rules `! @scope ...` and move finished items to WORK_LOG.md"),
                           (SNAPSHOT, SNAPSHOT_BYTES_MAX, "regenerate with snapshot --approved-by <client>")):
        raw = read_bytes(mempath(root, name))
        if raw is not None and len(raw) > cap:
            out.append(f"{name} {len(raw)} bytes > {cap}: {fix}")
    return out


def cmd_check(args, root):
    status, details = check_status(root)
    emit(status=status, details=details, shared_rules=shared_rules_plan(root)[0], size_warnings=size_warnings(root))
    return 2 if status == "BLOCKED" else 1 if status != "UNCHANGED" else 0


def cmd_doctor(args, root):
    status, issues = do_doctor(root)
    emit(status=status, issues=issues, tracked_files=len(TRACKED))
    return 2 if status == "BLOCKED" else 1 if status == "WARNING" else 0


def cmd_layout(args, root):
    status, issues = layout_report(root)
    emit(status=status, issues=issues, declared_user_managed=layout_config(root), read_only=True,
         notes="moves nothing; relocate suspect entries only with user approval; declare user-created entries in .ai-context/LAYOUT.json after user approval")
    return 1 if status == "WARNING" else 0


