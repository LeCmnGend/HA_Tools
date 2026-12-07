# Open problems

- KSM transport is loopback TCP port KSG=20091 with line-oriented JSON. Framing values are delegate fields initialized by an obfuscated 1,700-byte routine; host expression, delimiter, and payload schema remain encrypted/obfuscated. Keep the KSM control disabled.
- Runtime/build acceptance is pending because the current user decision prohibits building HA TTHT without an explicit request.
- Excel COM availability and end-to-end workbook/PDF export remain unverified.
- No real `.tmt2023` fixture is available for save/open replay.
- REA Windows process capture is unavailable because the provider cannot verify native Windows PTY descendant cleanup; WSL is not authorized by project rules.
- Location UI runtime parity remains unverified: static evidence proves TTHT's conditional area selector and all-areas sentinel; DPI/layout still needs runtime evidence.
- Canonical Windows Sandbox launcher was used correctly for KSM, but produced no output and no WindowsSandbox VM; runtime KSM capture remains unresolved at the OS/feature layer.
- Windows feature-state verification is blocked by DISM error 740 because this session is not elevated.
- Static location parity is now closed for the recovered evidence: `KhuVucComboBox` splits the original district area list, preserves saved `KhuVuc`, and falls back to the all-areas sentinel. Runtime DPI/layout remains unverified.
- Static material persistence parity is now closed for the recovered evidence: shipped default rows are read-only in the editor, and `Material Custom.mat` receives only non-default rows. Runtime file replay remains unverified.

## Corrections 2026-12-06

- The earlier instruction to keep a disabled KSM control is superseded by the explicit user choice to remove KSM from HA TTHT; original protocol research remains historical.
- The earlier statement that TTHT displays only a fixed area TextBlock is superseded: TTHT has a conditional selector and all-areas text; exact QC grouping and runtime parity remain unverified.
- The earlier claim that static location parity is closed is superseded: original HuyenId is a selected index, not a district ID; district grouping and sort remain provisional.

## Corrections 2026-12-07

- QC evidence now proves district grouping: `Return_List_Quan_Huyen` filters by province, groups by the district-name field, and keeps the first row in source order. TTHT mapping is evidence-backed; runtime DPI/layout remains unverified.
- TMT source proves `HuyenId` is saved and restored as `SelectedIndex`; TTHT no longer applies an unproven district-ID fallback.
- TMT BAML connector evidence proves `mnuBtnThietLapHoatTai` opens `vLiveLoadManager`; TTHT keeps its group-load-case manager as a separate extension because no original group-manager entry binding was found.
- Current handover was stale: it claimed build/deploy and unresolved district/menu wiring. It now records source-only scope and the verified static routes above.
- STK evidence closed two source comments: net10 code-page registration is required before Windows-1258 resolution, and archived comparison matched catalog-text generation. Remaining STK `ASSUMPTION` markers stay open because their original behavior is still unverified.
- STK archive evidence also closes the catalog-dimension editability claim: standard `ShowSection` hides size rows, while HA keeps catalog sizes read-only. Display-count parity remains a separate runtime question.
- TTHT location fallback had no source evidence: removed synthetic Hanoi/Ba Đình rows when `QC022022 Default.txt` is missing; soil and seismic fallbacks remain because static TMT comparison recorded them.
- TTHT converted-load editor no longer selects the first catalog row when a saved name/source does not match; no original evidence justified that substitution.
- TTHT converted-load editor no longer maps missing/unknown `DangQuyDoi` to width; valid TMT codes 0/1/2 map explicitly, otherwise the user must choose before saving.
- TTHT converted-load editor no longer maps missing/unknown `NhomTaiTrong` to temporary; valid TMT codes 0/1 map explicitly, otherwise the user must choose before saving.
- TTHT no longer invents “Sàn chưa đặt tên” or “Tường chưa đặt tên” when source `Name` is absent; UI now shows empty source data.
- TTHT live-load editor no longer seeds unsupported reliability/long-term values `1`, `1.3`, or `0.35`; TMT's new live-load VM leaves numeric fields at CLR default `0`. Material reliability `1.1` remains because TMT source explicitly sets it.
- TTHT converted-load editor no longer seeds unsupported `GiaTriQuyDoi=2`; TMT's conversion VM has no numeric constructor default, and existing validation requires an explicit positive value.
- TTHT converted-load editor no longer infers a new row's load group from current project contents; TMT conversion VM bool fields default false, so both group and source choices now stay unselected until chosen.
- TTHT material manager new rows now use evidence-backed weight `2.5` and reliability `1.1`; TMT `vmHieuChinhVatLieu` initializes both values before editing.
- TTHT construction-layer editing no longer treats an unknown material unit as area; only source-backed volume/area units (including ASCII `m3`/`m2` spellings) are accepted.
- TTHT Excel export no longer treats an unknown material unit or converted-load kind as a known category; invalid source data now stops export with an explicit error.
- TTHT converted-load editor now selects first available source only for a new row, matching TMT `IndSelectedTaiTrong` CLR index 0; unmatched saved rows remain unselected.
- TTHT material catalog parser now rejects malformed ID/name rows instead of synthesizing `target.Count + 1`; this matches `ValidateCatalogFile` and live-load parser validation.
- TTHT QC location refresh no longer falls back from an unmatched saved area to the first district row; it preserves unknown area selection and shows unavailable values.
- TTHT QC area selector no longer auto-selects the first area; blank area uses a single unambiguous district row only, while multi-area or unmatched state shows unavailable values.
