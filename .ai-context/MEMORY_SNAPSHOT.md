# tMemory 1.5.1 derived snapshot
cache_only: true; byte_cap: 8000; rules may be index-only
authoritative: STATE.json; CURRENT_HANDOVER.md; DECISIONS.md; WORK_LOG.md; OPEN_PROBLEMS.md
active_task: ha-ctk-lisp-shared-context
status: PASS
next_step: none
updated_at: 2026-11-24T20:17:44+07:00
updated_by: codex
NOW: HA_CTK_lisp follows only the shared root project memory
DECISIONS: 2026-11-24 ha-ctk-lisp-shared-context -> no nested context
NEXT: clients must read root PROTOCOL.md before HA_CTK_lisp work
rules_full (global, 2 of 2):
! DECISION 2026-11-24 ha-tools-resource-root: All apps/AI clients editing HA Tools resource assets must use F:\HA TOOLS\Resources as the canonical source directory. | user: "F:\HA TOOLS\Resources" | why: user explicitly selected the shared resource edit location.
! DECISION 2026-11-24 ha-ctk-lisp-shared-context: HA_CTK_lisp uses only the shared project memory at F:\HA TOOLS\.ai-context; no nested context. | user: "ai-context" | why: user clarified HA_CTK_lisp depends on the project-wide context.
