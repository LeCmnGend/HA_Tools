"""tMemory records operations; explicit imports, no shared namespace."""
from __future__ import annotations

from constants import (
    SEARCH_TEXT_CAP, SNAPSHOT, TERMINAL_EVENT,
)
from integrity import (
    check_status, handover_rules, rule_scope, scope_counts, validate_project,
)
from storage import (
    emit, fail, history_sources, mempath, read_utf8,
)

def recent_lines(text, n):
    lines = [l for l in text.splitlines() if l.strip().startswith("-")]
    return "\n".join(lines[-n:])


def cmd_read(args, root):
    mode = args.mode
    status, details = check_status(root)
    if status == "BLOCKED":
        emit(status="BLOCKED", reason=status, details=details)
        return 2
    scoped = {}
    if args.scope:  # full text of the requested scopes, read live from the handover (never from the cache)
        rules = list(dict.fromkeys(handover_rules(read_utf8(mempath(root, "DECISIONS.md")) or "") + handover_rules(read_utf8(mempath(root, "CURRENT_HANDOVER.md")))))
        wanted = {s.lstrip("@").casefold() for s in args.scope}
        scoped = {"scoped_rules": [r for r in rules if rule_scope(r) in wanted], "known_scopes": scope_counts(rules)}
    if mode == "fast" and status == "UNCHANGED":
        emit(status="OK", mode="fast", source=SNAPSHOT, data=read_utf8(mempath(root, SNAPSHOT)), **scoped,
             caveat="Snapshot is a byte-capped cache: rules may be index-only; `read --scope NAME`, `search \"<key>\"` or `read --mode normal` give full text. Validate live model/evidence before technical conclusions")
        return 0
    st = validate_project(root)
    mode_used = "normal" if mode == "fast" else mode
    files = {"STATE.json": st, "CURRENT_HANDOVER.md": read_utf8(mempath(root, "CURRENT_HANDOVER.md")),
             "WORK_LOG.md (tail)": recent_lines(read_utf8(mempath(root, "WORK_LOG.md")) or "", args.tail),
             "OPEN_PROBLEMS.md": read_utf8(mempath(root, "OPEN_PROBLEMS.md"))}
    if mode_used == "safe":
        files["PROTOCOL.md"] = read_utf8(mempath(root, "PROTOCOL.md"))
    emit(status="OK", mode=mode_used, freshness=status, details=details, data=files, **scoped, caveat="Read is not evidence of live application state; safe write also requires independent evidence review")
    return 0


def cmd_search(args, root):
    status, details = check_status(root)
    if status == "BLOCKED":
        emit(status="BLOCKED", details=details)
        return 2
    query = args.query.casefold().strip()
    if len(query) < 2:
        fail("QUERY", "Search query too short")
    hits = []
    names = ("WORK_LOG.md", "OPEN_PROBLEMS.md", "CURRENT_HANDOVER.md")
    sources = [(fn, read_utf8(mempath(root, fn)) or "") for fn in names]
    sources.extend(source for fn in names for source in history_sources(root, fn) if source[0] != fn)
    seen = set()
    for fn, text in sources:
        for i, line in enumerate(text.splitlines(), 1):
            seen.add(line)
            if query in line.casefold():
                marker = TERMINAL_EVENT.search(line)
                hits.append({"file": ".ai-context/"+fn, "line": i, "text": line[:SEARCH_TEXT_CAP],
                             "event_id": marker.group(1) if marker else None, "truncated": len(line) > SEARCH_TEXT_CAP})
            if len(hits) >= args.limit:
                break
        if len(hits) >= args.limit:
            break
    emit(status="OK", results=hits, matched=len(hits), note="Exact substring matching only; no match does not prove absence of semantically similar information")
    return 0


