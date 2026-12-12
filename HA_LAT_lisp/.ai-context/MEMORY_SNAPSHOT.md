# tMemory 3.3.0.0 derived snapshot
cache_only: true; byte_cap: 8000; rules may be index-only
authoritative: STATE.json; CURRENT_HANDOVER.md; DECISIONS.md; WORK_LOG.md; OPEN_PROBLEMS.md
active_task: Resolve HA_LAT drawing and CTK parity items
status: PARTIAL
next_step: Resolve exact-source gaps and retry CTK with a valid same-hash XData fixture
updated_at: 2026-12-12T20:04:15+07:00
updated_by: codex
NOW: Same-hash KCS_Round 06001579 outputs 0. The deployed HA_LAT net48 build created an AcDbPolyline whose HOANGVAN XData begins `1^0^150^220^400^0^150` and ends with five empty modification fields.
NOW: AutoCAD 2024 exposed the complete HA_LAT main control tree and the test entity/XData were read back through COM. The CTK statistics selection flow did not complete; original geometry, XData semantics, labels, quantities, L3, grouping, and full runtime parity remain OPEN or bounded assumptions.
NOW: The disposable unsaved Drawing1 test was discarded and AutoCAD was closed. Runtime report: parent evidence `evidence/HA_LAT/draw-round-runtime-20261212.md`.
NEXT: Resolve exact-source gaps for Draw/XData/CTK, locate a valid same-hash XData fixture if available, then repeat the statistics path and update the KCS dictionary only when source evidence changes.
rules_full (global, 5 of 5):
! DECISION 2026-12-12 retain-evidence-backed-assumptions: Do not remove or downgrade the user's assumptions when supporting evidence exists. Preserve the assumption, artifact identity, evidence path, scope and limitations; only correct or supersede it when contrary evidence or an artifact mismatch is established. | user: "sao lai loai asum cua tao di. da co eviden dau" | why: Preserve user-provided evidence-backed routes for bounded source completion and prevent later clients from deleting reusable assumptions merely because they are not fully verified behavior.
! DECISION 2026-12-03 ha-lat-no-original-dsg: HA_LAT must not connect to or depend on original DSG for operation. | user: "không nối vào dsg gốc, làm thế vớ vẩn, client kia làm sai rồi" | why: user rejects the original DSG bridge.
! DECISION 2026-12-03 ha-lat-runtime-capture: Runtime capture is authorized for bounded evidence collection only; do not add DSG dependency to production source. | user: "cho phép thực hiện đề xuất" | why: explicit approval of the prior controlled-capture proposal.
! DECISION 2026-12-03 ha-lat-common-tool-routing: LAT analysis must use the shared denoise/toolkit path defined by protocol before ad hoc alternatives. | user: "có tool chung rồi đấy, mày không đọc protocol à" | why: user requires protocol-compliant use of shared tooling.
! DECISION 2026-12-03 ha-lat-static-ui-first: HA_LAT UI reconstruction must use REA and shared static tools first, use sandbox only for unresolved UI, connect verified interface only, keep placeholders for unresolved logic, and do not build in this pass. | user: "tiếp tục dùng REA và tool chung + từ điển chung, ưu tiên dùng tool tĩnh, không xử lý được mới dùng sandbox rà hết các hộp thoại còn lại và winform XAML BAML của HA LAT theo gốc, nối tối đa vào gốc đi nối tối đa giao diện trước, phần nào còn nhiễu thì để place holder không bịa logic, chưa build, đừng dừng giữa chừng, có phát hiện gì mới thì cập nhật từ điển chung và tool chung để tái sử dụng" | why: explicit scope and evidence-order instruction.
