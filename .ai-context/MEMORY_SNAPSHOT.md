# tMemory 1.5.1 derived snapshot
cache_only: true; byte_cap: 8000; rules may be index-only
authoritative: STATE.json; CURRENT_HANDOVER.md; DECISIONS.md; WORK_LOG.md; OPEN_PROBLEMS.md
active_task: ha-ctk-lisp-shared-context
status: PASS
next_step: none
updated_at: 2026-11-26T15:04:31+07:00
updated_by: claude
NOW: HA_CTK_lisp follows only the shared root project memory
DECISIONS: 2026-11-24 ha-ctk-lisp-shared-context -> no nested context
NEXT: clients must read root PROTOCOL.md before HA_CTK_lisp work
rules_full (global, 11 of 11):
! DECISION 2026-11-26 ha-stk-desktop-layout: HA STK desktop code lives at D:\HA_TOOLS\HA_STK_desktop (csproj and .cs files only); its resources live at D:\HA_TOOLS\Resources\HA_STK (Icon, Logo, Images, Data), and the csproj copies them to Assets beside the exe | user (English translation): "Copy the clean code to D:\HA_TOOLS\HA_STK_desktop; save and sort the images and resource files in D:\HA_TOOLS\Resources" | why: user chose separation of code and shared resources; HA_STK_desktop declared in LAYOUT.json user_managed on user approval "Yes, declare it"
! DECISION 2026-11-26 ha-config-cuix-deploy-target: HA.cuix for HA_CONFIG is copied (overwrite) to C:\HA_TOOL\HA_CONFIG\HA.cuix; the copy keeps the C: LSPFiles.cui list (C:\HA_TOOL\HA_CTK\HA_lisp.lsp, C:\HA_TOOL\HA_RCB lisp\HA_RCB_LISP.lsp, C:\HA_TOOL\HA_STK\HA_STK.lsp) | user: "Copy to C:" (translated from Vietnamese) | why: user confirmed the deploy target after the CUIX group was renamed from HA_CTK to HA
! DECISION 2026-11-25 ctk-desktop-cleanup-execute: HA_CTK_desktop cleanup runs phases 1 to 3 (phase 4 not performed) on CCU12, commit before each phase, deploy after each phase; only zero-reference code removed | user: "Do all 5 phases, commit before each phase" (translated from Vietnamese) | why: approved design, minimal deletions
! DECISION 2026-11-24 ha-tools-resource-root: All apps/AI clients editing HA Tools resource assets must use F:\HA TOOLS\Resources as the canonical source directory. | user: "F:\HA TOOLS\Resources" | why: user explicitly selected the shared resource edit location.
! DECISION 2026-11-24 ha-ctk-lisp-shared-context: HA_CTK_lisp uses only the shared project memory at F:\HA TOOLS\.ai-context; no nested context. | user: "ai-context" | why: user clarified HA_CTK_lisp depends on the project-wide context.
! DECISION 2026-11-24 ha-tools-layout-shared-rules: declare user-created root entries HA_CONFIG, HA_CTK_desktop, HA_CTK_lisp, README.md in LAYOUT.json and add tMemory shared-rules block to CLAUDE.md and AGENTS.md | user: "Yes, do it" (translated from Vietnamese) | why: doctor and layout reported 4 undeclared root entries and shared_rules UNMARKED
! DECISION 2026-11-24 sub-app-build-copy: after a successful sub-app build, overwrite-copy its deliverables to C:\HA_TOOL\{app name}; HA_CONFIG maps to C:\HA_TOOL\HA_CONFIG and HA_CTK_lisp to C:\HA_TOOL\HA_CTK per the HA_CTK_lisp README; HA_CTK_desktop target not yet confirmed | user: "After building the sub-apps, overwrite-copy them to C:\HA_TOOL\{app name}; if the protocol lacks this, write it in" (translated from Vietnamese) | why: no protocol rule covered copying build outputs to C:\HA_TOOL
! DECISION 2026-11-24 sub-app-build-copy-protocol: after a successful sub-app build, overwrite-copy its deliverables to C:\HA_TOOL\{app name}; HA_CTK_lisp maps to C:\HA_TOOL\HA_CTK; HA_CONFIG and HA_CTK_desktop have no confirmed target yet and are not copied; rule written into PROTOCOL.md | user: "Write it directly into the protocol" (translated from Vietnamese) | why: user asked to put the copy rule in the protocol itself
! DECISION 2026-11-24 ha-ctk-desktop-target: HA_CTK_desktop build output is copied (overwrite) to C:\HA_TOOL\HA_CTK, not C:\HA_TOOL\HA_CTK_desktop | user: "No, drop _desktop" (translated from Vietnamese) | why: user rejected the _desktop folder name and chose the existing HA_CTK folder as target
! DECISION 2026-11-24 ctk-desktop-embed-dlls: HA_CTK_desktop embeds its NuGet and lib DLLs into HA_CTK.exe via Costura.Fody; Acdbmgd, Acmgd and accoremgd stay external | user: "Use option 1" (translated from Vietnamese; option 1 = Costura.Fody) | why: reduce the number of DLLs beside HA_CTK.exe
! DECISION 2026-11-24 ctk-desktop-lib-in-repo: HA_CTK_desktop/lib holds the 9 referenced DLLs and is committed to the repo (CCU12) | user: "Accept the proposal to add lib to the repo" (translated from Vietnamese) | why: clean clone could not build without lib/
