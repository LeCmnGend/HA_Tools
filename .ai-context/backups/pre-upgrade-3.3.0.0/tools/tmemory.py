#!/usr/bin/env python3
"""tMemory 3.2.0.0 CLI entry point: stdlib-only, one command per call.

Adjacent modules are imported explicitly after this file's folder is put on sys.path,
so `python -I` works without a shared namespace. Approval is a client declaration, not an identity check.
"""
from __future__ import annotations

import argparse
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent))  # python -I omits the script directory

from constants import TOOL_VERSION, VERSION
from records import cmd_read, cmd_search
from rules import cmd_check, cmd_doctor, cmd_layout, cmd_sync_rules
from setup import cmd_bootstrap, cmd_upgrade
from storage import MemoryErrorT, actor_arg, emit, root_file_arg, root_of
from transactions import (cmd_commit, cmd_migrate_case, cmd_prepare, cmd_recover, cmd_record,
                          cmd_snapshot)

COMMANDS = {
    "bootstrap": cmd_bootstrap, "check": cmd_check, "commit": cmd_commit, "doctor": cmd_doctor,
    "layout": cmd_layout, "migrate-case": cmd_migrate_case, "prepare": cmd_prepare, "read": cmd_read,
    "recover": cmd_recover, "record": cmd_record, "search": cmd_search, "snapshot": cmd_snapshot,
    "sync-rules": cmd_sync_rules, "upgrade": cmd_upgrade,
}


def main(argv=None):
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
        return COMMANDS[args.command](args, root)
    except MemoryErrorT as e:
        emit(status="BLOCKED", code=e.code, error=e.message)
        return 2
    except (OSError, ValueError, TypeError, KeyError) as e:
        emit(status="BLOCKED", code="IO_OR_FORMAT", error=str(e))
        return 2


if __name__ == "__main__":
    sys.exit(main())
