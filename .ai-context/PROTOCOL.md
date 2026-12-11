# tMemory project protocol v3.3.0.0
tMemory protocol_version: 3.3.0.0
memory_location: .ai-context/ (project root)
client_agnostic: true
runtime: Python 3.9+ stdlib preferred; manual read-only fallback
tmemory-cli: <tmemory-cli> = scripts/tmemory.py of the client's installed global tMemory skill; project holds no runtime copy; never a project path
clients: Claude=CLAUDE.md; Codex+Muse=AGENTS.md (shared); other clients declare an actor id + native root file; sync provider names = examples only

## General protocol precedence (user correction 2026-12-06)
! Before project work, also read `F:\hackathon-kcs\.ai-context\PROTOCOL.md`. Where this protocol conflicts with the general protocol, follow the general protocol, subject to newer explicit user instructions.
- Keep HA TOOLS-specific rules below when they do not conflict with the general protocol. Building still requires explicit authorization where the general protocol or an applicable decision requires it.

## Evidence and shared tools for this Git project
! Store new evidence produced for HA TOOLS under `F:\hackathon-kcs\.ai-context\`, organized by project and task, outside this Git repository. Record references and relevant provenance in the HA TOOLS project memory.
! Store shared tools under `D:\Dropbox\00.AI\Scripts output\scripts\utilities\`. Search and reuse the canonical tools and follow the general protocol's tool maintenance, validation, and documentation rules.
- Reuse matching existing evidence before creating more; preserve existing evidence and references. This routing does not authorize moving or deleting previously stored evidence.
- Project decisions, handovers, work logs, and other project-memory records remain in HA TOOLS `.ai-context/`; this section routes evidence and shared tools.
- Per-machine evidence folder: the home machine uses `F:\hackathon-kcs\.ai-context\`; the work machine (drive D) uses `D:\hackaton-kcs\.ai-context\` (see DECISION ha-eql-local-resources, 2026-12-07). Both folders hold the same layout: `evidence\` below the folder. Use only the folder of the drive the current machine has; never write to the other machine's path.
- Read order before creating evidence: look in `<local hackaton folder>\.ai-context\evidence\` for matching files, then reuse or extend them. Record the evidence file name and its folder in HA TOOLS memory (`WORK_LOG.md` or `DECISIONS.md`), not the full drive path.
- Evidence files are not part of this Git repository. `git pull` brings this rule, not the files; copy the evidence folder between machines separately.
- Evidence restored from commit `13e1211` (2295 TMT files) now lives only in `D:\hackaton-kcs\.ai-context\evidence\` on the work machine (DECISION ha-evidence-location-keep-current, 2026-12-09).

## Required working modes (user instruction 2026-12-10)
- Before project work, and again after session compaction or client restart, each client must check that `brainstorming`, `caveman`, `context-mode`, and `ponytail` at `full` level are available and active for that client's environment. Read the applicable skill instructions and follow them within the user's requested scope; use context-mode tools for large outputs when available.
- Do not claim that a mode, plugin, or hook is active merely because its files exist. Check the actual client capabilities and report missing or failing components; apply the user's existing authorization for necessary installation or repair. When a client does not support a named skill or plugin, report that limitation and apply the corresponding working principles where possible.
- Preserve the user's direct instructions and higher-priority rules. This requirement does not itself authorize builds, deployment, extra confirmation requests, or stopping work early. An explicit later user instruction may change the active modes.

## Resource editing (all clients)
! @resources All apps/AI clients editing, creating, exporting, or replacing HA Tools resource assets MUST use `F:\HA TOOLS\Resources` as the canonical source directory. Save resource changes there; do not use the legacy `F:\Resources` directory or another project-local resource folder. In Git, this is `<project-root>\Resources`. Applies to XAML forms, images, drawings, CUIX/MNR, configuration/templates, and other static assets; source code remains in its source project folder.

## HA_CTK_lisp context
! @ctk_lisp HA_CTK_lisp uses only the shared project memory at `F:\HA TOOLS\.ai-context`; do not create, read, or use a nested `HA_CTK_lisp\.ai-context`.

## Sub-app build output (all clients)
! A successful sub-app build and deployment are one operation: immediately overwrite-copy its deliverables to `C:\HA_TOOL\{app name}`; the copy replaces existing files. Failed builds are never deployed.
- confirmed targets: `HA_CTK_desktop` => `C:\HA_TOOL\HA_CTK` (user-confirmed 2026-11-24); `HA_CTK_lisp` => `C:\HA_TOOL\HA_CTK_lisp` (user-selected 2026-12-01); `HA_STK_lisp` => `C:\HA_TOOL\HA_STK_LISP` (user-confirmed 2026-11-26); `HA_CONFIG` => `C:\HA_TOOL\HA_CONFIG` (user-confirmed 2026-12-04)
- `HA_CONFIG.csproj` may still reference the legacy `F:\Resources`; successful HA_CONFIG builds deploy to `C:\HA_TOOL\HA_CONFIG` under this rule.

## Git commits with shared memory (all clients)
! Every git commit also includes all `.ai-context/` files, and each commit records the current state of the whole `.ai-context/` tree, not only the files that changed.
- applies to every file under `.ai-context/`; no file is left out of a commit
- a commit that changes only `.ai-context/` is still a commit of the current tree state

## Build commits and push (all clients)
! After every successful build, commit all pending changes and push the current branch to origin without asking. This is a standing instruction from the user.
- the commit follows the `.ai-context/` rule above
- a failed build is never committed or pushed; report it instead

## Startup (any AI client)
1. read active client's native root file; keep other file's non-conflicting project rules
2. read this PROTOCOL.md; follow project routing + canonical task-local journals
3. Python => `python -I <tmemory-cli> --root . check`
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
9. ! older clients must not write this 1.5.1 protocol; run approved `upgrade` or `bootstrap` first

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
- default_mode: at every new conversation, activate when available: tdoit, brainstorming; if any is missing, give client-specific global install steps and offer AI installation; never install without explicit current-turn authority
! before changing project data: follow this PROTOCOL + startup tiers
- records: every AI-produced record, backup, proposal, evidence or report lives under `.ai-context/`; create no new project-root entries; user-created root entries are declared in `.ai-context/LAYOUT.json` only after user approval; `layout` reports violations read-only
- `.ai-context` = index, not proof of technical results => verify live model facts independently
- write: after substantive verified work AI approves content => `prepare` then `commit`; conflict-copy names warn but do not block; canonical non-conflict filenames are authoritative; ! never silently merge sync conflicts; ! never mark PASS without evidence
- unsafe/missing/ambiguous data => stop writing; report blocker; specialized project instructions stay authoritative
- HARD RULE user-decision: user stops, corrects, defines, forbids or authorises anything that changes project correctness, scope, policy or defaults => same turn, before more work, record `! DECISION <date> <key>: <rule> | user: "<verbatim quote>" | why: <reason>` in DECISIONS.md via prepare+commit (commit moves any `! ` line from CURRENT_HANDOVER.md there); change a key only with a new line quoting the user; never drop, infer or invent one; no record => ask, do not assume
- md-style: binding (references/md-style.md); new memory text English-only except verbatim user quotes in decisions (prepare/record block LANGUAGE_BLOCKED); WORK_LOG entries on schema (doctor warns ENTRY_FORMAT); history not rewritten; compression never drops an event
