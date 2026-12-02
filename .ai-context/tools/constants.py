"""tMemory constants: protocol identity, file names, limits and patterns. Leaf module; imports only `re`."""
import re


VERSION = "3.2.0.0"  # one number for build, CLI, runtime and protocol; every bump changes all of them
TOOL_VERSION = VERSION
PROTOCOL_SIGNATURE = "tMemory protocol_version: " + VERSION
PROTOCOL_MARKER = re.compile(r"(?m)^tMemory protocol_version: ([0-9]+(?:\.[0-9]+)*)\s*$")
TRACKED = ("PROTOCOL.md", "STATE.json", "CURRENT_HANDOVER.md", "DECISIONS.md", "WORK_LOG.md", "OPEN_PROBLEMS.md")
CHECKPOINT = "CHECKPOINT.json"
SNAPSHOT = "MEMORY_SNAPSHOT.md"
RULES_BEGIN, RULES_END = b"<!-- tMemory shared-rules BEGIN -->", b"<!-- tMemory shared-rules END -->"
STATE_STATUSES = {"IN_PROGRESS", "PASS", "PARTIAL", "FAILED", "BLOCKED", "REVIEW", "NOT_CHECKED", "OPEN", "RESOLVED", "PASS_WITH_EVIDENCE_LIMITATION"}
EVENT_ID = re.compile(r"^[A-Za-z0-9][A-Za-z0-9_.:-]{3,100}$")
MARKER = re.compile(r"\[event:([A-Za-z0-9_.:-]+)\]")
TERMINAL_EVENT = re.compile(r" \[event:([A-Za-z0-9_.:-]+)\]\s*$")
SEARCH_TEXT_CAP = 700
TRACKED_MAX, ROOT_FILES_MAX, TRIM_FRACTION = 100, 10, 0.30
LAYOUT_FILE = "LAYOUT.json"
SYSTEM_ROOT_ENTRIES = (".ai-context", ".git", ".gitignore", ".gitattributes", ".claude", ".codex")
AI_ARTIFACT_HINT = re.compile(r"backup|bak|temp|tmp|stage|normaliz|archive|proposal|evidence|handover|report|verif|package|migrat|recover|scratch|docs?|memory|snapshot|cache|build|output|review|draft|patch|install|log|params|readback|problems|inspect|query|find", re.I)
AI_NOTE_SUFFIXES = (".json", ".txt", ".md")
LOCK_WAIT_SECONDS, ACTIVE_FILE_LINES_MAX = 30, 140
HANDOVER_LINES_MAX, HANDOVER_LINES_TARGET = 50, 30
SNAPSHOT_BYTES_MAX, HANDOVER_BYTES_MAX = 8000, 24000
SCOPE_TAG = re.compile(r"^! @([a-z0-9][a-z0-9_-]{0,31})\s+")
INDEX_KEY_CHARS = 36
TRACKED_ARTIFACT_PREFIX = ".ai-context/artifacts/"
LOG_ENTRIES_MAX, PROBLEM_ENTRIES_MAX = ACTIVE_FILE_LINES_MAX - 1, 200
CONFLICT_NAMES = ("conflicted copy", "conflicting copy", "conflicted", "sync-conflict", "sync conflict", "synology conflict", "conflict copy")
BOOT_BEGIN = "<!-- tMemory bootstrap BEGIN -->"
BOOT_END = "<!-- tMemory bootstrap END -->"
LEGACY_BOOT_BEGIN = "<!-- tMemory 1.3 bootstrap BEGIN -->"
LEGACY_BOOT_END = "<!-- tMemory 1.3 bootstrap END -->"
BOOT_SIG = "tMemory " + VERSION + ";"
CANONICAL_INTERNAL = ".tmemory"
ACTOR_ID = re.compile(r"[a-z0-9][a-z0-9._-]{0,39}")
DEFAULT_ROOT_FILES = ("AGENTS.md", "CLAUDE.md")
ROOT_FILE_NAME = re.compile(r"[A-Za-z0-9][A-Za-z0-9._-]{0,63}")
LEGACY_INTERNAL = ".tMemory"
BOOT_TEXT = f"""{BOOT_BEGIN}
## Shared project memory (tMemory {VERSION}; any AI client)
Before any project work: read `.ai-context/PROTOCOL.md`; rules live there, none copied here.
{BOOT_END}
"""
BACKUP_EXT, LEGACY_BACKUP_EXT = ".bk", ".bak"
NO_BACKUP = ()
DONE_MARK = "DONE"
PROPOSAL_KEYS = ("event_id", "updated_by", "work_log_entry", "handover_text", "state_patch", "open_problems_text")
NO_EVIDENCE = re.compile(r"\bev:\s*(none|n/a|na|-|tbd)?\s*(\||$)", re.I)
CLOCK_DRIFT_MINUTES = 30
ENTRY_TIME = re.compile(r"^- (\d{4})-(\d{2})-(\d{2})(?: (\d{2}):(\d{2})(Z|[+-]\d{2}(?::?\d{2})?)?)?")
DECISION_LINE = re.compile(r"^!\s+(?:@[a-z0-9][a-z0-9_-]{0,31}\s+)?DECISION\s+(\d{4}-\d{2}-\d{2})\s+([A-Za-z0-9_.-]+):(.*)$")
DECISION_QUOTE = re.compile(r'\|\s*user:\s*"[^"]{3,}"')
