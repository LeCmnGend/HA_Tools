# Decisions
! DECISION 2026-11-24 ha-tools-resource-root: All apps/AI clients editing HA Tools resource assets must use F:\HA TOOLS\Resources as the canonical source directory. | user: "F:\HA TOOLS\Resources" | why: user explicitly selected the shared resource edit location.
! DECISION 2026-11-24 ha-ctk-lisp-shared-context: HA_CTK_lisp uses only the shared project memory at F:\HA TOOLS\.ai-context; no nested context. | user: "ai-context" | why: user clarified HA_CTK_lisp depends on the project-wide context.
