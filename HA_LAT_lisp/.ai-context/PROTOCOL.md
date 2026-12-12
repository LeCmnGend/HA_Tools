# tMemory project protocol v3.3.0.0
## Shared evidence routing for all clients (2026-12-12)
- RCB, RCC, RCS, LAT and DSG clients must search and reuse shared DSG legacy evidence at `.ai-context/evidence-by-project/shared-legacy-dsg-20261205/` before creating evidence. Start with `SHARED-EVIDENCE-INDEX.md`; its candidate index is incomplete, so also search the full parent evidence inventory and existing evidence directories. Do not assume an absent index entry means evidence is absent.
- Organize reusable shared evidence by original KCS source file or component, not by consuming app. Each app references the shared record; do not create app-specific duplicate captures or payload copies. Preserve different observations, capture context and provenance as separate records when necessary.
- Group matching filenames as candidates even if source identity is uncertain; mark the group `UNVERIFIED_NAME_ONLY`. Keep each differing SHA-256 payload, source path, version if known, and provenance. A name or grouping alone does not establish original source identity, behavior or version.
- Consolidate physical copies only after verifying byte identity by SHA-256, retaining a canonical readable payload and updating active links or an explicit alias mapping. Preserve differing bytes and append-only history. Before any new capture, search shared evidence and dictionaries for matching artifact, operation, environment and coverage.
- Migration is in progress: existing evidence remains at historical and canonical paths. Do not treat the shared lookup as proof that all evidence has been migrated or that every link is current. Consult `.ai-context/STATE.json` and the latest work log for status.

## Shared assumption routing for all clients (2026-12-12)
- Apply the shared evidence organization and reuse rules to assumptions across the complete assumption inventory as well. Organize by original KCS source file or component, not by the consuming app. DSG-related assumptions shared by RCB, RCC, RCS, LAT and DSG use the canonical `utilities/kcs-dicts/dsg.md` under the shared scripts root; app-specific memories link to the shared entry.
- Before creating an assumption, search the canonical shared dictionary and existing assumption indexes for the same claim, scope, artifact, conditions and provenance. Reuse or update the existing entry rather than creating app-specific copies. Preserve substantive differences, revision and reuse counts, evidence links and provenance.
- Group same-topic or same-source assumption candidates even when their identity or source component is uncertain, and explicitly mark the relationship and unresolved attribution unverified. Do not merge distinct claims as identical merely because names or topics match. Preserve every unique claim and uncertainty; do not promote an assumption to a verified fact without supporting evidence.
- Existing assumption classification, deduplication, cross-references and migration are unfinished until the complete inventory is reconciled. Do not infer completeness from a candidate index or this rule. Follow `.ai-context/DICTIONARY-RULES.md` for dictionary changes and retain append-only decision history.

## Mandatory assumption preservation and bounded-connection rule (2026-12-12)
- An assumption that has supporting evidence remains an `ASSUMPTION` with its evidence, provenance, scope and limitation recorded; evidence does not silently promote it to a verified fact.
- When evidence is missing but a route must be connected, use only a bounded inference permitted by the active user request. Mark the connection explicitly as `ASSUMPTION` in both the source and the canonical dictionary, including the inference basis, artifact identity, provenance, scope and limitation. Never present the inferred route as recovered original behavior.
- Do not delete, weaken, or silently rewrite an assumption/evidence note because an implementation now works, a candidate looks plausible, or a client cannot find the evidence. Delete or correct a note only when stronger, identity-matched, reliable evidence supersedes it; preserve the prior note and record the correction/revision append-only.
- Every client must apply this rule to source, shared dictionaries, tMemory and handover reports. A client inheriting an assumption must preserve its marker and provenance until the stronger-evidence gate is satisfied.

## Progressive-correction / “đúng dần” rule (2026-12-12)
- Assumptions are processed by progressive correction: keep a working bounded fallback and its `ASSUMPTION`/provenance marker in place while gathering stronger evidence. Improve the implementation in small, traceable revisions as evidence arrives.
- Never remove an assumption first and leave a broken, empty, or disconnected code path. Replace it atomically with an evidence-backed implementation or a stronger bounded assumption, then update the dictionary and append the supersession record.
- A successful build, a plausible result, or a client preference is not by itself stronger evidence. The old assumption remains part of the chain until an identity-matched artifact or direct user evidence justifies supersession.

## Immediate assumption-correction checkpoint (2026-12-12)
- When an assumption is discovered to be wrong, conflicting, or materially weaker than newly found evidence, correct it immediately in the same working session: update the source marker/route, the canonical dictionary row, and tMemory/handover provenance before continuing.
- Record the old claim as `SUPERSEDED` or `CORRECTED`, link the new assumption/evidence and its identity/hash, and state the impact/scope. Do not wait for the whole goal to finish; an unfinished goal or session compaction must not resurrect the disproven assumption.
- If the correction cannot yet be implemented safely, keep the old working fallback in place, mark the conflict `OPEN`, and record the new evidence and required next step immediately. Never silently revert or discard the correction.

## Reconciliation and client inheritance (2026-12-11)
- Every client must read this parent protocol at project start and after compaction, then read and check the relevant subproject memory. Parent shared rules override conflicting stale local copies; direct user instructions and higher-priority constraints remain authoritative. Resolve paths relative to the file that states them.
- The required working modes are those listed in Required working modes below. The older bootstrap requirement retains `tdoit` when available; if unavailable, provide client-specific installation steps and offer installation, without blocking the requested work. Never install without explicit current-turn authority. It does not replace the four required working modes.
- Historical project-specific entries retained in parent logs or decisions are archival, not current global scope or authority for future project switches. The 2026-12-10 RCB active_scope entry is retained verbatim as source history; its project copy is in `HA_RCB lisp/.ai-context/`. Current scope follows the current user request and the relevant project memory.
- Preserve original user quotes verbatim. If tMemory blocks non-English decision text with LANGUAGE_BLOCKED, save the exact original quote as UTF-8 evidence under parent or project `.ai-context/`, then record a clearly labeled English translation with a link to that verbatim source; do not claim the translation is verbatim.
- Parent `STATE.json` counts parent-level open problems only. Project tasks and unresolved problem counts belong to project memory; a mismatch between STATE, handover and problems is unverified and must not be treated as resolved or counted by guesswork.
- The current shared source dictionaries are `utilities/kcs-dicts/`; older instructions below to write mappings into `DENOISECALLS.md` or assume a project-local compatibility symlink are superseded. `DENOISECALLS.md` is only an index; update the matching source dictionary and record that path.
- **Dictionary update gate for every client:** before creating any evidence or assumption, search the shared evidence lookup, source-path maps and `utilities/kcs-dicts/README.md` plus the matching source dictionary. Reuse the canonical payload/row when it exists; do not create an app-local copy. In the same work session, append the result to the source dictionary named by the original KCS file/component (DSG-related RCB/RCC/RCS/LAT entries go to `kcs-dicts/dsg.md`). Every new or corrected row must include stable key, artifact identity and SHA-256, source/component and scope, evidence path/tool, status (`VERIFIED`, `DERIVED`, `CANDIDATE`, `ASSUMPTION` or `OPEN`), provenance, and revision/reuse counts where applicable. Same-name or same-topic grouping without identity proof must be marked `UNVERIFIED_NAME_ONLY`; retain every differing hash and path. Update the relevant index/crosswalk/backlink in the same session and record the dictionary path plus checks in tMemory before handoff. A client that cannot update the canonical dictionary must leave the item unresolved and report the exact blocker; it must not write a parallel dictionary or loose evidence file.
- tMemory CLI and project-protocol compatibility refer to current protocol version 3.3.0.0; older explicit version references below are historical. Preserve old logs and user decisions and append corrections rather than silently rewriting them.

## Shared utilities routing (2026-12-11)
- Shared tool root: `D:/Dropbox/00.AI/Scripts output/scripts/utilities/`; discover and select tools using `.ai-context/SHARED-UTILITIES.md`, the shared index and task-specific manuals. Verify paths and capabilities before use.
- Working dictionaries are in `utilities/kcs-dicts/` under its `README.md`; `utilities/DENOISECALLS.md` is a navigation index. References to `dics/` or project-local compatibility links in older notes are historical, not current routing.
- The project protocol and applicable user decisions govern; shared-tool manuals may include historical or task-scoped instructions and do not establish current authorization or tool behavior.

## Machine-local path resolution (2026-12-11)
- Resource directory mapping (user 2026-12-11): old machine `F:/HA TOOLS/Resources` corresponds to this machine `D:/HA_TOOLS/Resources`. Resolve old references using this mapping; verify individual files and identity before use. Preserve historical paths and original records; other F: locations remain unverified unless independently mapped.
- This checkout is identified by its project root; on this machine it is `D:/hackaton-kcs/`. Historical references to `F:/hackathon-kcs/` or `F:\hackathon-kcs\` refer to the old machine; for a project-relative lookup, use the equivalent path under the current checkout and verify it exists before use. The spelling changes from `hackathon-kcs` to `hackaton-kcs`.
- Preserve historical work-log and decision text, original user quotes, source paths and evidence provenance verbatim; record corrections or path mappings separately. A path mapping does not verify file identity, current task, availability or historical claims. Do not translate other F: locations without evidence of their current destination.
- For shared dictionaries, follow the current `kcs-dicts/` routing in this protocol; old `kcs-denoise/DENOISECALLS.md` paths and compatibility links are historical. Verify the active shared path before use.
- Historical task and handover states are not automatically current; use the active user request, scope-specific memory and live evidence.


## Required working modes (user instruction 2026-12-10)
- Before project work, and again after session compaction or client restart, each client must check that `brainstorming`, `caveman`, `context-mode`, and `ponytail` at `full` level are available and active for that client's environment. Read the applicable skill instructions and follow them within the user's requested scope; use context-mode tools for large outputs when available.
- Do not claim that a mode, plugin, or hook is active merely because its files exist. Check the actual client capabilities and report missing or failing components; apply the user's existing authorization for necessary installation or repair. When a client does not support a named skill or plugin, report that limitation and apply the corresponding working principles where possible.
- Preserve the user's direct instructions and higher-priority rules. This requirement does not itself authorize builds, deployment, extra confirmation requests, or stopping work early. An explicit later user instruction may change the active modes.

## Dictionary routing correction (2026-12-08)
- Search and update the source-specific dictionaries under `D:/Dropbox/00.AI/Scripts output/scripts/utilities/kcs-dicts/`; read its `README.md`. This supersedes older references below to `dics/`, project-local `kcs-denoise/`, or `DENOISECALLS.md` as the mandatory canonical dictionary or index.
- `utilities/DENOISECALLS.md` is a navigation guide, not the dictionary itself. It points to `kcs-dicts/README.md` and source-specific dictionaries; preserve source dictionaries and mapping provenance.
- Apply this correction to all subprojects; direct evidence and explicit user instructions retain precedence.

## Original UI evidence (user instruction 2026-12-07)
! Reconstruct user interfaces from the original application and verified original evidence. Do not invent or infer UI details unless the user explicitly permits inference. When original evidence is insufficient, identify the unresolved detail and obtain evidence rather than presenting a guess as original. Respect explicit user choices that intentionally differ from the original.

## Microsoft source-first workflow (user instruction 2026-12-07)
- ! Mandatory phase order: before deobfuscating application or third-party components, inventory Microsoft-owned code and dependencies in the actual target; find applicable Microsoft source and resolve the Microsoft portion first. Complete and verify that phase before starting later deobfuscation phases; if essential Microsoft evidence is unavailable, record the exact unresolved scope and blocker rather than claiming completion or silently proceeding. This order refines the leanrea-first tooling rule, not the original-target evidence priority.
- ! Original-target evidence is authoritative for target behavior: identify and verify the actual original binary, version, CIL/native code and, when needed, runtime behavior. Muse outputs, reports, reconstructions and retained source are untrusted leads; independently verify each claim against the original and applicable official upstream source. Never follow Muse wholesale or replace established original behavior with an unsupported inference.
- For every client and subproject: identify the target assembly, version, type and member; search shared evidence and official Microsoft source or documentation. Reuse Muse-saved Microsoft material only after checking upstream provenance, exact member and version; prefer the verified matching official source. Do not reconstruct framework code merely because the application calls it.
- Shared starting index: parent `.ai-context/evidence-by-project/HA_RCB/work/rcb-round-20261120-p14/source_M-denoised/ms-source/MS-SOURCE-INDEX.md`; search other shared evidence and dictionaries too. The index is not a complete inventory for other applications.
- Record upstream URL or existing evidence path, revision, source scope, target assembly identity and version. Match the requested member and overload; a matching filename, metadata reference, newer runtime source, or a third-party interop declaration alone does not prove original implementation or behavior. Mark mismatches and unverified semantics explicitly.
- Use official Microsoft documentation and matching installed or official interop assemblies for Office/COM APIs; distinguish declarations from the actual COM server. Continue application-specific deobfuscation, licensing exclusions and other user choices independently.


## Windows reverse-engineering tools and PATH (user instruction 2026-12-06)
- Each client on each machine should check whether Ghidra, Radare2, PEiD, Scylla, x64dbg, Frida and API Monitor are already available before installing them. The user authorizes installation of missing tools for authorized project work. Use official publishers or verifiable packages; preserve existing installations and PATH entries. Do not assume that installation on one machine applies to another.
- Install Ghidra from `https://github.com/NationalSecurityAgency/ghidra/releases`, verify the release archive's SHA-256 against the publisher's release metadata before extraction, and install a compatible JDK as specified by that release. Add the directory containing `ghidraRun.bat` to PATH. For CLI use also add its `support` subdirectory, containing `analyzeHeadless.bat`.
- Install the Windows Radare2 release from `https://github.com/radareorg/radare2/releases`, verify the release archive SHA-256 against the publisher's release metadata, extract it, and add its `bin` directory to PATH. Check `radare2.exe -v`.
- Install x64dbg with `winget install --id x64dbg.x64dbg --exact --silent --accept-package-agreements --accept-source-agreements --disable-interactivity`, or from `https://github.com/x64dbg/x64dbg/releases`. Add the actual installed `release/x64` directory to PATH; add `release/x32` when the 32-bit debugger is needed. Winget installation paths can vary by machine and version.
- Install Scylla from `https://github.com/NtQuery/Scylla/releases`; extract the release archive with an available RAR extractor and add the directory containing `Scylla_x64.exe` and `Scylla_x86.exe` to PATH. Verify archive provenance; publisher release v0.9.8 did not provide a release SHA-256 in the inspected metadata. x64dbg also bundles Scylla integration.
- Install Frida in a dedicated Python environment: `python -m venv "$env:LOCALAPPDATA\kcs-re-tools\frida"`, then `& "$env:LOCALAPPDATA\kcs-re-tools\frida\Scripts\python.exe" -m pip install frida-tools`. Add that environment's `Scripts` directory to PATH and check `frida.exe --version`.
- Install API Monitor from the publisher at `http://www.rohitab.com/download/api-monitor-v2r13-x86-x64.zip`. For this specific v2r13 archive, verify SHA-1 `78D59B136B24758304C399978E169F76F98849CD` against the existing Chocolatey package metadata before extraction; this legacy checksum detects mismatches but does not independently authenticate the publisher. Add the extracted directory containing `apimonitor-x64.exe` and `apimonitor-x86.exe` to PATH. Verify its executable signature when available.
- PEiD 0.95 is discontinued. A community archive exists at `https://github.com/wolfram77web/app-peid`, but the current machine's `PEiD.exe` is unsigned and its publisher provenance has not been independently verified. Do not describe this archive as publisher-authenticated; validate a trusted source or use an established alternative when provenance cannot be established. If installed, add the directory containing `PEiD.exe` to PATH and record source and hash.
- For each user account, append the actual tool directories to that user's PATH without overwriting or duplicating existing entries. Example PowerShell for an existing directory: `$p = [Environment]::GetEnvironmentVariable('Path','User'); $d = '<actual tool directory>'; if (-not (($p -split ';') | Where-Object { $_.TrimEnd('\') -ieq $d.TrimEnd('\') })) { [Environment]::SetEnvironmentVariable('Path', (($p -split ';' | Where-Object { $_ }) + $d) -join ';', 'User') }`. Repeat for each directory. Machine PATH requires an elevated process and directories accessible to all accounts; a user PATH only covers that account. Restart clients or refresh their environment after modification.
- Verify with `Get-Command ghidraRun.bat,analyzeHeadless.bat,radare2.exe,PEiD.exe,Scylla_x64.exe,x64dbg.exe,frida.exe,apimonitor-x64.exe`; report missing commands and separately distinguish executable presence, CLI checks and actual runtime verification. Do not disable security controls to install tools.

## User-choice classification (user clarification 2026-12-06)
- The user explicitly labels a behavior `user choice` when it is an intentional user choice. Do not classify observations of original behavior or agent inferences as user choices merely because the user describes or requests a correction. Preserve earlier explicit user choices and evidence provenance. Verbatim clarification: `.ai-context/user-choice-label-user-20261206.txt`.

## DSG-related dictionary consolidation (user instruction 2026-12-06)
- The canonical shared DSG-related working dictionary is `D:/Dropbox/00.AI/Scripts output/scripts/utilities/kcs-dicts/dsg.md`. Consolidated RCB, RCS, LAT and DSG-attributed proxy content belongs there; old topic headings are compatibility links. Preserve each record's actual artifact identity, hash, provenance and confidence: grouping does not establish that a separate executable came from the DSG DLL. Search all remaining candidate and mixed-source material before concluding coverage is complete.
- Shared DSG walker budgets: default 50,000 total unique nodes per branch. Extend to 100,000 only on useful evidence and up to 290,000 only on clear progress; use a checkpoint and treat unexplored paths as unknown. `--limit` is per invocation; `--total-limit` caps all checkpoint resumes.

 
## Dictionary index transition (user instruction 2026-12-04)
- `DENOISECALLS.md` is now the shared index, not the full dictionary. The shared `utilities/kcs-dicts/` directory contains source-specific working dictionaries and the update guide.
- This transition supersedes older instructions below that require adding mappings directly to `DENOISECALLS.md`. Search all of `kcs-dicts/`, add findings to the appropriate source file, retain confidence, artifact hash and evidence, and link cross-source findings.
- The project-local pre-index dictionary copy was removed by user decision on 2026-12-04. Classification and correction audits remain incomplete. Do not treat candidate ownership as verified.
tMemory protocol_version: 3.3.0.0
memory_location: .ai-context/ (project root)
client_agnostic: true
runtime: globally installed tMemory skill, Python 3.9+; no project-local runtime; manual read-only fallback
tmemory-cli: <tmemory-cli> = scripts/tmemory.py of the client's installed global tMemory skill; project holds no runtime copy; never a project path
clients: Claude=CLAUDE.md; Codex+Muse=AGENTS.md (shared); other clients declare an actor id + native root file; sync provider names = examples only
denoise tools: D:\Dropbox\00.AI\Scripts output\scripts\utilities; read before use

## Startup (any AI client)
1. read active client's native root file; keep other file's non-conflicting project rules
2. read this PROTOCOL.md; follow project routing + canonical task-local journals
3. Python => `python -I <global-tmemory-skill>/scripts/tmemory.py --root . check`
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
- ! Do not spawn, call, delegate to, or otherwise invoke another agent unless the user explicitly requests agent use in the current task.

## Windows Sandbox runtime probes
- Sandbox error `0x800706ef` (2026-12-11): User supplied Gemini's suggestion to restart `vmcompute` with `net stop vmcompute` and `net start vmcompute` from an elevated shell. This is an unverified troubleshooting suggestion, not a proven fix or authorization to interrupt other workloads. Before considering it, inspect active virtualization workloads and service dependencies; preserve the rule below that WSL VMs must never be stopped, killed, or altered. Do not restart `vmcompute` if WSL or another protected workload may be affected. Diagnose and record evidence first.
- Error-code correction: Windows `FormatMessage` on this machine maps Win32 `0x6ef` (1775), the low word of `0x800706ef`, to a null RPC context handle. Gemini's suggested `RPC_S_UNKNOWN_AUTHN_TYPE` explanation is not established by that code; Windows maps unknown authentication type to `0x6cd` (1741). The underlying Sandbox cause remains unverified.
- Windows-only Sandbox probes use the canonical shared kcs-re-toolkit. When another client owns a running WindowsSandbox VM (the probe is refused with "already running"), wait and retry on a countdown: first wait 30 seconds, then 29, 28, ... down to 5 seconds (one step per retry). If the VM is still running after the 5-second wait, stop and report the blocker; do not force-close or kill another client's VM.
- After every probe, close the WindowsSandbox VM and `WindowsSandboxRemoteSession.exe`/`WindowsSandboxServer.exe`; verify `hcsdiag list` shows no `WindowsSandbox` entry and `tasklist` shows no related process before handoff.
- Never stop, kill, or alter a VM labeled `WSL`; WSL is outside this Windows-only probe lifecycle.
- Preserve probe outputs under the relevant `.ai-context/` folder before cleanup; record the cleanup result and any blocker in tMemory.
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
9. ! older clients must not write a protocol version they do not support; follow the current 3.3.0.0 compatibility and upgrade rules.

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
! User-provided operational values, examples, and rules take precedence over AI-client inference. Record their provenance and scope; distinguish the user's observations from explicit configuration choices. If original behavior observed directly conflicts with a user-provided claim, report the conflict with evidence and ask for clarification before treating the claim as verified original behavior.

## Force-result comparison tolerance
- Treat comparable force results as matching when their absolute difference is strictly less than 1 newton (0.001 kN). Compare equivalent quantities and units. This tolerance applies to force quantities only.
- Treat comparable angular results as matching when their absolute difference is strictly less than 0.01 degree. Compare equivalent angles and units; account for angular wraparound when relevant.
- Treat comparable length results as matching when their absolute difference is strictly less than 0.1 millimetre (0.0001 metre). Compare equivalent quantities and units.

## Event + snapshot
- event_id = 1 logical event; repeated commit appends no duplicate
- corrections = new events linked to prior event_id; no silent history edits
- MEMORY_SNAPSHOT.md = derived cache; CHECKPOINT.json = noncircular authoritative hash manifest
- sync-provider conflict copies (Dropbox conflicted copies, Synology Drive conflict copies = examples) => WARNING; keep copies; canonical non-conflict filenames remain authoritative; never auto-merge; FS replace NOT distributed transaction across any sync provider

## Bootstrap rules (moved from native root files)
- Historical default_mode: `tdoit` and `brainstorming`; see the current Required working modes and Reconciliation sections for current startup behavior and user authorization.
! before changing project data: follow this PROTOCOL + startup tiers
- records: every AI-produced record, backup, proposal, evidence or report lives under `.ai-context/`; create no new project-root entries; user-created root entries are declared in `.ai-context/LAYOUT.json` only after user approval; `layout` reports violations read-only
- `.ai-context` = index, not proof of technical results => verify live model facts independently
- write: after substantive verified work AI approves content => `prepare` then `commit`; conflict-copy names warn but do not block; canonical non-conflict filenames are authoritative; ! never silently merge sync conflicts; ! never mark PASS without evidence
- unsafe/missing/ambiguous data => stop writing; report blocker; specialized project instructions stay authoritative
- HARD RULE user-decision: user stops, corrects, defines, forbids or authorises anything that changes project correctness, scope, policy or defaults => same turn, before more work, record handover line `! DECISION <date> <key>: <rule> | user: "<verbatim quote>" | why: <reason>` via prepare+commit; change a key only with a new line quoting the user; never drop, infer or invent one; no record => ask, do not assume
- md-style: binding (references/md-style.md); new memory text English-only except verbatim user quotes in decisions (prepare/record block LANGUAGE_BLOCKED); WORK_LOG entries on schema (doctor warns ENTRY_FORMAT); history not rewritten; compression never drops an event

## Project dictionaries (DSG/KCS token tables)
- ! USER DECISION 2026-12-05: Track each shared assumption's substantive revision count and documented reuse count, with stable identity, artifact, scope, baseline and dated evidence links. For comparable assumptions, prioritize more documented revisions, then more documented reuses; follow the canonical `kcs-dicts/README.md` counting rules. Preserve unknown or incomplete historical counts as `UNKNOWN` or `AT_LEAST n`. Explicit user decisions, evidence strength and contrary observations outrank counts; frequency alone never establishes original behavior. Applies to every client and subproject.
- ! USER DECISION 2026-12-05: Whenever REA or other evidence establishes any part of a previously provisional mapping or behavior, update the canonical shared dictionary immediately in the same work session. Promote only the specific statements supported by the evidence, correct or supersede stale assumptions and affected implementation, and retain unresolved guards or runtime behavior as OPEN or ASSUMPTION. Preserve provenance, artifact identity, confidence, and append-only correction history; do not leave a disproved or verified assumption as the current mapping. This applies to every client and subproject.
- ! USER DECISION 2026-12-06: For binary, APK, Electron/ASAR and minified-source investigations, use the `leanrea` skill and local CLI tools first. Use or request REA MCP only when the CLI static route fails or is insufficient, including cases requiring a suitable decompiler or dynamic instrumentation. Then consult applicable shared tools, dictionaries and existing evidence before bounded inference. Preserve evidence provenance, label assumptions and limitations, and reuse matching prior evidence. This supersedes the 2026-12-04 REA-first order; the verbatim user request is in `.ai-context/leanrea-cli-first-user-20261206.txt`.
- Historical decision 2026-12-04 (superseded in execution order by 2026-12-06): For each applicable reverse-engineering investigation, use REA first; then consult and run relevant shared tools and search the shared dictionaries and existing evidence; only then make bounded inferences. Reuse matching existing REA evidence rather than repeat identical analysis, and label assumptions and their limits. If REA or required evidence is unavailable, report the limitation; do not present inference as recovered original behavior. User: "phần nào cũng phải rea trước -> tool + từ điển chung -> sau cùng mới là suy luận chứ, mày áp suy luận luôn từ đầu thế??"
- Shared deobfuscation toolkit: `D:/Dropbox/00.AI/Scripts output/scripts/utilities/`; read `kcs-denoise-README.md` and applicable `RULES.md`, then reuse the relevant tools before creating alternatives.
- ! HARD RULE (user decisions 2026-12-01 and 2026-12-02): before any analysis step, search the shared library (`SCRIPT_INDEX.md`, `CATALOG.md`, `FILE_INVENTORY.csv`, the tool's `--help` and README) and run the existing tool that covers the task. Upgrade a canonical shared tool automatically when the task needs it (add a mode or option, or repair a defect): back up the file first, parse-check it, run its regression or mock tests, add a USAGE_LOG and CATALOG entry, update its README, and rebuild FILE_INVENTORY. Creating a new standalone script or tool, which is not an extension of a canonical tool, needs explicit user approval in the current turn. Ad-hoc scripts stay in the scratchpad for throwaway runs and never replace a tool that already covers the task. Split long or memory-heavy Sandbox work into small slices: one VM at a time, closed on completion.
- All clients must prioritize existing shared deobfuscation tools. When a shared tool is incorrect or lacks functionality needed for the current task, repair or extend the canonical shared tool, validate the change, and continue the original task instead of stopping at the tool defect. Follow the global script reuse and logging rules, preserve other clients' work, and do not claim success without evidence.
- Shared dictionary: `D:\Dropbox\00.AI\Scripts output\scripts\utilities\DENOISECALLS.md`. Before creating or editing any dictionary table, call-site index, or this file: read `.ai-context/DICTIONARY-RULES.md` and follow it (canonical file, one-copy rule, table format, static-only checks, verification commands). The former project-local path is not present on this machine; use the canonical index. Search by assembly identity and token before analysis.
- All clients must update the canonical shared mapping dictionary after each new relevant mapping discovery, in the same work session and before handoff. Record the assembly identity, evidence, and confidence; label unverified candidates explicitly. Follow DICTIONARY-RULES.md: keep runtime findings and extended reports in the designated evidence location, linking them from the dictionary when permitted; never promote an inference to a verified mapping.
- Tool input matters: the C# deflatteners do not directly process raw runtime IL. Preserve unresolved paths and distinguish metadata, runtime snapshots, and verified behavior.
- Appended report text stays under `.ai-context/kcs-denoise-split-20261117/`; never paste it back into the dictionary file.
- Dictionary changes are material: record them with `record` (file path + check results).

## Sub-project memory layout (HA tools)
- Parent `.ai-context` (project root) holds only: sub-project addresses, candidate new projects, and decisions that affect the HA tool as a whole. Parent `DECISIONS.md` keeps shared rules only.
- Parent `WORK_LOG.md` keeps its existing history (append-only). Do not add project-specific work there.
- Each sub-project folder has its own text-only `.ai-context/` (PROTOCOL.md copy, CURRENT_HANDOVER.md, DECISIONS.md, WORK_LOG.md, OPEN_PROBLEMS.md, STATE.json). It records only that project's work and local decisions.
- Run the global tMemory tool with `--root <sub-project folder>`. Do not create a project-local `tools/` folder in any sub-project.
- Put each decision in the folder it affects: HA-tool-wide rule in the parent; project-local rule in that sub-project.
- Add a new project: add its address to the parent handover list, create its text-only `.ai-context/`, then run `snapshot --approved-by <actor>` with the global tool.

## Shared UI control
! Plan the UX/UI work and the interaction sequence before taking control of the shared mouse. Minimize mouse occupancy so other clients can use it; execute the prepared actions promptly and release the mouse immediately after verification.
! Prepare and decide the interaction sequence before taking shared UI control. Keep UI interactions concise and bounded; verify the result, then promptly release control for other sessions. Do not hold shared UI control while analyzing or planning the next operation; reacquire only when ready.

## Focused CAD reviews
Before a CAD review, all clients read `.ai-context/CAD-REVIEW-FRAMEWORK.md`. Restrict queries to the requested category and components; avoid unnecessary whole-drawing scans. If the user requests all, cover all instances in that requested scope.

## Canonical shared dictionary consolidation (2026-12-03)
- Drawing recovery: connect available drawing paths using evidence and clearly marked provisional inference. Record each provisional route directly in the canonical dictionary with `ASSUMPTION`, its scope, risks, and verification needed. All clients should verify against DSG or CAD and correct evidenced deviations while preserving explicit user choices. Do not build without an explicit order.
- `D:\Dropbox\00.AI\Scripts output\scripts\utilities\DENOISECALLS.md` is the shared dictionary index; KCS source dictionaries are in utilities/kcs-dicts; the historical project compatibility symlink must not be assumed present.
- New verified mappings, guard folds, token meanings, proxy identities, geometry rules, UI findings, and cross-project denoise findings MUST be written first to the appropriate source dictionary under `utilities/kcs-dicts/`, with artifact, identity, evidence, and confidence.
- Project Markdown files may retain dated evidence, reports, decisions, and handover notes, but they MUST NOT act as parallel dictionaries. Any dictionary-like file MUST point to the canonical file and must not maintain a competing copy.
- Before using a mapping, read the canonical entry and preserve its evidence status. Names, stubs, guesses, and unresolved runtime observations MUST NOT be promoted to verified logic.
- Client handoffs MUST state whether the relevant `kcs-dicts/` source dictionary was updated and identify its path. Do not create new `DICTIONARY*.md`, `*_dictionary.md`, or equivalent parallel stores unless the user explicitly authorizes it in the current turn.
- Any material dictionary update must follow the existing `DICTIONARY-RULES.md` workflow and be recorded through the approved tMemory record path.

## HA Tool shared drawing inference workflow (2026-12-04)
- ! USER DECISION 2026-12-05: When evidence has not resolved an authorized drawing route, connect a bounded, clearly identified assumption using the available evidence instead of leaving a placeholder or pending route. When stronger evidence resolves or contradicts it, correct the implementation and append the corresponding shared-dictionary correction in the same session. Do not invent unavailable input data or claim verified original parity without verification. Original user wording: `.ai-context/inference-no-gaps-user-20261205.txt`; decision event `evidence-first-no-gaps-20261205`.
- Apply this workflow across HA Tool drawing projects. Keep component-specific formulas, values, choices, and examples in the relevant sub-project memory, not in this parent protocol.
- Recover and connect available drawing outputs incrementally. Reuse the canonical dictionary, shared tools, and applicable sibling-project evidence before repeating investigation. Prefer static evidence; use runtime or CAD observations when needed and available. Identify artifact version and do not equate build-local tokens across binaries.
- Prefer established facts and necessary deductions. Where the user has authorized provisional completion, make a bounded practical assumption to connect a missing drawing branch instead of leaving it disconnected solely because original behavior is unresolved. Preserve input provenance and do not represent an inference as verified original behavior. Do not fabricate unavailable input data or claim a complete or verified result without checks.
- Label each provisional implementation `ASSUMPTION` in source comments. State the intended behavior, evidence or rationale, scope and material limits so another client can locate and correct it. Record each reusable provisional route in the canonical shared dictionary with evidence, risk and the observations needed to validate it; record project-specific decisions and work in that sub-project's tMemory.
- User-supplied operational values and examples outrank client inference. Distinguish an observation of the original from an instruction to change behavior. Record its provenance and scope. If direct original evidence conflicts with a user observation, report the conflict; retain explicit user choices even where they intentionally differ from the original.
- Check drawing geometry, related dimensions, annotations, quantities and schedules together where the changed route affects them. Prefer a complete reviewable drawing pass when the user requests it, then compare with original CAD or DSG and correct disproved assumptions. Report any unimplemented or untested cases honestly, including material limits; do not promote tentative assumptions to verified facts.
- Do not build or deploy unless the user explicitly authorizes that action. The latest instruction governs the current scope and may supersede an earlier app-specific choice.

## Windows desktop EXE launch rule (user decision 2026-12-04)
- A desktop application is the published `.exe`, not a command prompt, PowerShell window, or Windows Terminal tab.
- For build, deploy, and preview handoff, launch the absolute-path `.exe` directly with a detached native Windows launcher. Do not use a terminal wrapper as the visible application.
- Verify the launched process and visible window title belong to the desktop executable before handoff. If a terminal window appears, close or hide it and correct the launcher before reporting success.
- Keep the published `.exe`, DLLs, runtime configuration, and required resource folders together in the deploy directory. Do not replace the EXE with a script or placeholder launcher.

## Evidence reuse and storage (user request 2026-12-04)
- Applies to all clients and subprojects. Before creating a capture, dump, cache, report, or binary copy, search the shared `kcs-dicts/` index and existing project evidence by artifact SHA-256, target token, operation, relevant parameters, and evidence type. Reuse an existing complete, matching record; do not rerun only to create a task-local copy.
- New reusable evidence for all subprojects is stored under the parent project `.ai-context/` (this machine: `D:/hackaton-kcs/.ai-context/`), organized by source and task. This overrides older directions to place new probe outputs in a subproject `.ai-context/`. Subproject memory retains only project-specific decisions, handovers and references to the parent evidence. Existing evidence is not automatically moved or deleted; reconcile references before any migration.
- Every subproject client must search the parent project `.ai-context/` (this machine: `D:/hackaton-kcs/.ai-context/`) and the shared `kcs-dicts/` index first for applicable evidence, including evidence created by other subprojects. Also check legacy subproject evidence when the parent does not yet contain it; a missing parent result does not establish absence. Match artifact identity, scope, execution context, and coverage before reuse.
- A match requires the same artifact identity, tool/provider version where relevant, input and initialization, environment, and coverage. Different guards, runtime state, execution, completeness, or conflicting observations are distinct evidence even if their names look alike. Never treat a cache, static capture, or inference as live runtime proof.
- Keep one canonical copy of identical evidence in the parent `.ai-context/`. Reference that copy from the shared dictionary, project memory, and reports; do not paste full records into multiple files. Record its path, digest, source artifact, operation, scope, status, and known limitations. Do not put evidence in `.tmemory/`.
- Run probes in a bounded scratch or dedicated work directory. Retain unique outputs needed to reproduce or assess findings; remove generated duplicates and disposable intermediate files after validating the canonical copy. Do not copy the target binary into each evidence folder for long-term storage; retain the artifact identity and use the established source or tool staging mechanism.
- Before deleting or consolidating a duplicate, confirm byte identity with SHA-256, retain a readable canonical copy, search current dictionary, reports, scripts and handovers for references, and update active references or leave an explicit canonical-path mapping. Do not silently rewrite append-only history. Honor an explicit user request that accepts broken references or data loss and record that limitation.
- A missing historical path is not evidence of absence or permission to recreate an identical full dump. Check the retained digest and canonical location; mark unresolved links honestly. Preserve any uniquely needed observation, differing capture metadata, provenance, and unsaved user data.
- Before handoff, summarize new evidence, canonical location, deduplication, and remaining unresolved links in the subproject memory. Avoid growing evidence directories with duplicated exports, full target binaries, repeated caches, or unbounded logs. Never use hard links for mutable outputs as a substitute for immutable evidence.

## Managed .NET static-first workflow (2026-12-06)
- For managed .NET targets, apply the existing leanrea-first policy and check available dnfile-backed shared tools early for assembly identity, metadata, tokens and method ownership. Inspect the relevant on-disk CIL body with an appropriate shared tool; metadata alone does not establish body contents.
- Reuse matching evidence first. If the relevant body is protected, stub-only or static analysis is insufficient, use the canonical shared Sandbox extractor or other authorized runtime method, and REA when its capabilities are needed. Preserve exact artifact identity, input, confidence and provenance; do not treat a stub or an incomplete runtime path as recovered logic. This refines the existing workflow and does not require Sandbox when static evidence answers the question.

## Execution and checks (user preference 2026-12-06)
- Prefer direct execution within the authorized scope instead of repeated dry runs. Use syntax and spelling checks as the default verification requested by the user, and correct issues as they are discovered. Preserve mandatory higher-priority safety constraints and report what was actually checked; do not claim runtime equivalence from syntax checks.

## Windows command-shell preference (user decision 2026-12-09)
- For every client and subproject on Windows, prefer dedicated tools, native APIs, Python, or application CLIs when suitable. When a shell is needed and both work, prefer `cmd.exe` over PowerShell; use PowerShell only when it is the sole suitable method.
- Do not create or run `.ps1` scripts by default. Keep unavoidable PowerShell commands short and bounded. This applies across clients and does not override an explicit user instruction for a particular task.
