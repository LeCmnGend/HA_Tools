# Open problems

- completion-evidence: Full functional parity and 2026-12-03 runtime behavior NOT_CHECKED.
- machine-history: Later other-machine HA_LAT history not found in imported parent memory.
- deployment: Local build and deployed DLL hashes differ; deployment status on other machine unknown.
- dependencies: Current source calls original DSG and KCS configuration and style.
- project-assets: HA_CTK_lisp source is now located at `D:\HA_TOOLS\HA_CTK_lisp` and its net48 build is available; HA_LAT now prefers that source-backed DLL before packaged fallbacks. Original DSG-to-HA_CTK parity, host-runtime parity, and exact helper call-time state remain NOT_CHECKED.
- shared-dictionary-correction: Canonical `dsg.md` row `source:ha-lat-kcs-round-stub-correction-20261212` overstates that KCS_Round method output was verified; existing payload proves body inspection, not invocation. Parent `.ai-context/WORK_LOG.md` is missing (checkpoint expects SHA-256 `f5f6dd34b6c204ea40e74a0d1c307c5b0c233cb806f844431ee810234ab2d601`), parent tMemory read/doctor are BLOCKED, and Dropbox is indexing 94 files. Do not edit the shared row or parent evidence until a trusted identical work log is restored and sync is idle. | evidence: `D:\HA_TOOLS\HA_LAT_lisp\.ai-context\dsg-original-leanrea-ha-lat-stub-audit-20261212.md`; parent payload `evidence-by-kcs-component/shared-dsg-legacy-20261205/payloads/name-candidates/4c5c774ab5b0bc7ced0d3dd4e7312e855a139f777f3fcf017a87bd9aa0487e8e.md`; canonical dictionary `utilities/kcs-dicts/dsg.md` row 58061 | next: restore exact parent WORK_LOG, rerun parent tMemory check, wait for Dropbox idle, then append correction/backlinks.

## Corrections 2026-12-12

- Local deployment hash mismatch is corrected for the current machine: Release net48 rebuilt successfully and all six files in `C:/HA_TOOL/HA_LAT_lisp` match the build output. Other-machine deployment remains unknown.
- AutoCAD 2024 runtime check proved the deployed UI exposes the full accessibility control tree and the two-point route created one `AcDbPolyline`. Runtime XData was `1^0^150^220^400^0^150^^^^^`; this confirms current HA_LAT output only, not original KCS field semantics.
- The CTK statistics selection route was attempted but did not complete because AutoCAD stayed busy in the selection command. CTK runtime remains NOT_CHECKED; the temporary unsaved test drawing was discarded.
- Same-hash DSG stubs still leave Draw_Lanh_To, XData ordering, labels, helper quantities, L3, and grouping semantics unresolved or bounded by explicit assumptions. Do not promote the runtime test to original KCS parity.
