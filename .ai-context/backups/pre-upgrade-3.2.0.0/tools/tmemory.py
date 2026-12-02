#!/usr/bin/env python3
"""tMemory 3.0.0 - portable, stdlib-only, single-project memory CLI.

Environment: CPython >=3.9. No cloud/API/model dependencies.
All file writes are bounded to a validated project .ai-context directory.
Approval is a client declaration, not a cryptographic identity check.
"""
from __future__ import annotations

from contextlib import contextmanager

import argparse
import datetime as dt
import difflib
import fnmatch
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import sys
import tempfile
import time
import uuid

VERSION = "1.5.1"
TOOL_VERSION = "3.1.0.1"
PROTOCOL_SIGNATURE = "tMemory protocol_version: " + VERSION
PROTOCOL_MARKER = re.compile(r"(?m)^tMemory protocol_version: ([0-9]+(?:\.[0-9]+)*)\s*$")
TRACKED = ("PROTOCOL.md", "STATE.json", "CURRENT_HANDOVER.md", "DECISIONS.md", "WORK_LOG.md", "OPEN_PROBLEMS.md")
CHECKPOINT = "CHECKPOINT.json"
SNAPSHOT = "MEMORY_SNAPSHOT.md"
RULES_BEGIN, RULES_END = b"<!-- tMemory shared-rules BEGIN -->", b"<!-- tMemory shared-rules END -->"  # same block in every native root file
STATE_STATUSES = {"IN_PROGRESS", "PASS", "PARTIAL", "FAILED", "BLOCKED", "REVIEW", "NOT_CHECKED", "OPEN", "RESOLVED", "PASS_WITH_EVIDENCE_LIMITATION"}
EVENT_ID = re.compile(r"^[A-Za-z0-9][A-Za-z0-9_.:-]{3,100}$")
MARKER = re.compile(r"\[event:([A-Za-z0-9_.:-]+)\]")
TERMINAL_EVENT = re.compile(r" \[event:([A-Za-z0-9_.:-]+)\]\s*$")
SEARCH_TEXT_CAP = 700
TRACKED_MAX, ROOT_FILES_MAX, TRIM_FRACTION = 100, 10, 0.30  # warning thresholds; tracked configuration is never pruned
LAYOUT_FILE = "LAYOUT.json"  # user-approved list of user-created project-root entries; tMemory never moves them
SYSTEM_ROOT_ENTRIES = (".ai-context", ".git", ".gitignore", ".gitattributes", ".claude", ".codex")  # lowercase; client/VCS config
AI_ARTIFACT_HINT = re.compile(r"backup|bak|temp|tmp|stage|normaliz|archive|proposal|evidence|handover|report|verif|package|migrat|recover|scratch|docs?|memory|snapshot|cache|build|output|review|draft|patch|install|log|params|readback|problems|inspect|query|find", re.I)  # heuristic: suggests relocation, never decides
AI_NOTE_SUFFIXES = (".json", ".txt", ".md")  # root-level notes/params are AI output in practice; user files are models, archives, drawings
LOCK_WAIT_SECONDS, ACTIVE_FILE_LINES_MAX = 30, 140  # commit-lock wait before LOCKED; line cap for files clients read whole
HANDOVER_LINES_MAX, HANDOVER_LINES_TARGET = 50, 30  # CURRENT_HANDOVER.md: commit BLOCKED above 50 lines; trim to 30
SNAPSHOT_BYTES_MAX, HANDOVER_BYTES_MAX = 8000, 24000  # 3.0: byte caps; a line cap alone is defeated by long lines
SCOPE_TAG = re.compile(r"^! @([a-z0-9][a-z0-9_-]{0,31})\s+")  # `! @revit <rule>`; no tag = global (loaded by every session)
INDEX_KEY_CHARS = 36  # index key = exact leading substring of the rule, so `search "<key>"` finds it
TRACKED_ARTIFACT_PREFIX = ".ai-context/artifacts/"  # the only .ai-context area where tracked evidence may live




# Explicit file loading supports isolated Python without modifying sys.path.
import importlib.util as _module_util
_retention_spec = _module_util.spec_from_file_location("tmemory_retention", Path(__file__).with_name("retention.py"))
_retention = _module_util.module_from_spec(_retention_spec)
_retention_spec.loader.exec_module(_retention)
trim_oldest = _retention.trim_oldest
trim_entries = _retention.trim_entries
persist_trim = _retention.persist_trim

LOG_ENTRIES_MAX, PROBLEM_ENTRIES_MAX = ACTIVE_FILE_LINES_MAX - 1, 200  # `- ` entries in WORK_LOG.md (+1 heading line = line cap) / OPEN_PROBLEMS.md






def history_sources(root, name):
    """Current text only; tMemory keeps no history/ archive."""
    yield name, read_utf8(mempath(root, name)) or ""


CONFLICT_NAMES = ("conflicted copy", "conflicting copy", "conflicted", "sync-conflict", "sync conflict", "synology conflict", "conflict copy")  # provider names are examples only; any sync provider (Dropbox, Synology Drive, Google Drive, OneDrive, iCloud, ...) may create these names
BOOT_BEGIN = "<!-- tMemory bootstrap BEGIN -->"
BOOT_END = "<!-- tMemory bootstrap END -->"
LEGACY_BOOT_BEGIN = "<!-- tMemory 1.3 bootstrap BEGIN -->"
LEGACY_BOOT_END = "<!-- tMemory 1.3 bootstrap END -->"
BOOT_SIG = "tMemory " + VERSION + ";"  # doctor flags sections lacking it
CANONICAL_INTERNAL = ".tmemory"
ACTOR_ID = re.compile(r"[a-z0-9][a-z0-9._-]{0,39}")  # legacy ids claude|codex|muse match; any client may declare its own id
DEFAULT_ROOT_FILES = ("AGENTS.md", "CLAUDE.md")
ROOT_FILE_NAME = re.compile(r"[A-Za-z0-9][A-Za-z0-9._-]{0,63}")  # bare filename in project root; no separators
LEGACY_INTERNAL = ".tMemory"
BOOT_TEXT = f"""{BOOT_BEGIN}
## Shared project memory (tMemory {VERSION}; any AI client)
Before any project work: read `.ai-context/PROTOCOL.md`; rules live there, none copied here.
{BOOT_END}
"""


























































BACKUP_EXT, LEGACY_BACKUP_EXT = ".bk", ".bak"  # .bak files are deleted by Dropbox; 2.4.0 writes .bk and still reads old .bak




NO_BACKUP = ()  # every file keeps a transient before-image in its transaction folder, dropped once the commit finishes; there is no history/ archive






DONE_MARK = "DONE"  # empty file written only after a verified COMMITTED journal; later scans skip the JSON parse






























# Shared project rules: the marked block must stay identical in every native root file.
























PROPOSAL_KEYS = ("event_id", "updated_by", "work_log_entry", "handover_text", "state_patch", "open_problems_text")










NO_EVIDENCE = re.compile(r"\bev:\s*(none|n/a|na|-|tbd)?\s*(\||$)", re.I)


CLOCK_DRIFT_MINUTES = 30
ENTRY_TIME = re.compile(r"^- (\d{4})-(\d{2})-(\d{2})(?: (\d{2}):(\d{2})(Z|[+-]\d{2}(?::?\d{2})?)?)?")




DECISION_LINE = re.compile(r"^!\s+(?:@[a-z0-9][a-z0-9_-]{0,31}\s+)?DECISION\s+(\d{4}-\d{2}-\d{2})\s+([A-Za-z0-9_.-]+):(.*)$")
DECISION_QUOTE = re.compile(r'\|\s*user:\s*"[^"]{3,}"')








# Load the adjacent privacy module explicitly; python -I omits the script directory.
import importlib.util
_privacy_spec = importlib.util.spec_from_file_location("tmemory_privacy", Path(__file__).with_name("privacy.py"))
_privacy = importlib.util.module_from_spec(_privacy_spec)
_privacy_spec.loader.exec_module(_privacy)
is_placeholder = _privacy.is_placeholder
scan_proposal = _privacy.scan_proposal
HIGH, LOW = _privacy.HIGH, _privacy.LOW
has_non_english = _privacy.has_non_english
entry_format_ok = _privacy.entry_format_ok









































# Explicit adjacent-file loading works with python -I and avoids circular imports.
def _assemble_modules():
    modules = []
    for name in ("storage", "integrity", "rules", "records", "transactions", "setup"):
        spec = _module_util.spec_from_file_location("tmemory_" + name, Path(__file__).with_name(name + ".py"))
        module = _module_util.module_from_spec(spec)
        module.__dict__.update({key: value for key, value in globals().items() if not key.startswith("__")})
        spec.loader.exec_module(module)
        modules.append(module)
        globals().update({key: value for key, value in vars(module).items()
                          if key.isupper() or (callable(value) and getattr(value, "__module__", None) == module.__name__)})
    for module in modules:
        module.__dict__.update({key: value for key, value in globals().items()
                                if key not in ("__name__", "__file__", "__spec__", "__loader__", "__package__")})
        module.__dict__["__file__"] = __file__

_assemble_modules()

def main(argv=None):
    for name in ("cmd_record", "commit_stage"):
        globals()[name].__globals__.update({k: v for k, v in globals().items() if not k.startswith("__")})
    parser = argparse.ArgumentParser(description="Portable cross-client project memory %s (protocol %s)" % (TOOL_VERSION, VERSION))
    parser.add_argument("--version", action="version", version="tMemory tool %s protocol %s" % (TOOL_VERSION, VERSION))
    parser.add_argument("--root", default=".", help="Project root (not the .ai-context directory)")
    sub = parser.add_subparsers(dest="command", required=True)
    def sp(name):
        q = sub.add_parser(name)
        q.add_argument("--root", dest="sub_root", default=None, help="Same as global --root (accepted after the subcommand)")
        return q
    sp("check")
    sp("doctor")
    sp("layout")
    sp("sync-rules")
    rd = sp("read"); rd.add_argument("--mode", choices=("fast","normal","safe"), default="fast"); rd.add_argument("--tail", type=int, default=15)
    rd.add_argument("--scope", action="append", default=None, help="also return full text of `! @SCOPE` rules (repeatable)")
    sr = sp("search"); sr.add_argument("query"); sr.add_argument("--limit", type=int, default=20)
    pr = sp("prepare"); pr.add_argument("--proposal", required=True)
    wr = sp("record")
    wr.add_argument("--actor", required=True, type=actor_arg)
    wr.add_argument("--event-id", required=True)
    wr.add_argument("--reason", required=True)
    entry = wr.add_mutually_exclusive_group(required=True)
    entry.add_argument("--entry")
    entry.add_argument("--entry-file", help="UTF-8 Markdown entry; '-' reads stdin")
    wr.add_argument("--handover-file")
    wr.add_argument("--problems-file")
    wr.add_argument("--decision-file")
    for field in ("status", "active_task", "last_completed_item", "next_step", "open_problem_count"):
        wr.add_argument("--" + field.replace("_", "-"), type=int if field == "open_problem_count" else str)
    wr.add_argument("--simulate-crash-after", type=int, default=-1, help=argparse.SUPPRESS)
    cm = sp("commit"); cm.add_argument("--token", required=True); cm.add_argument("--approved-by", required=True, type=actor_arg, metavar="ACTOR_ID"); cm.add_argument("--approval-reason", required=True)
    cm.add_argument("--simulate-crash-after", type=int, default=-1, help=argparse.SUPPRESS)
    rc = sp("recover"); rc.add_argument("--apply", action="store_true"); rc.add_argument("--approved-by", type=actor_arg, metavar="ACTOR_ID")
    ss = sp("snapshot"); ss.add_argument("--approved-by", required=True, type=actor_arg, metavar="ACTOR_ID")
    bs = sp("bootstrap"); bs.add_argument("--approved-by", type=actor_arg, metavar="ACTOR_ID")
    bs.add_argument("--root-file", action="append", type=root_file_arg, default=None, help="extra native root file (repeatable; added to AGENTS.md + CLAUDE.md)")
    bs.add_argument("--preview", action="store_true", help="print planned changes and diffs; write nothing")
    up = sp("upgrade"); up.add_argument("--approved-by", required=True, type=actor_arg, metavar="ACTOR_ID")
    mc = sp("migrate-case"); mc.add_argument("--approved-by", required=True, type=actor_arg, metavar="ACTOR_ID")
    args = parser.parse_args(argv)
    for stream in (sys.stdout, sys.stderr):  # Windows consoles/pipes default to a legacy codepage; output is non-ASCII JSON
        try:
            stream.reconfigure(encoding="utf-8")
        except (AttributeError, ValueError, OSError):
            pass
    try:
        root = root_of(args.sub_root or args.root)
        return globals()["cmd_" + args.command.replace("-", "_")](args,root)
    except MemoryErrorT as e:
        emit(status="BLOCKED", code=e.code, error=e.message)
        return 2
    except (OSError, ValueError, TypeError, KeyError) as e:
        emit(status="BLOCKED", code="IO_OR_FORMAT", error=str(e))
        return 2


if __name__ == "__main__":
    sys.exit(main())
