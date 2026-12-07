# Open problems

- KSM transport is loopback TCP port KSG=20091 with line-oriented JSON. Framing values are delegate fields initialized by an obfuscated 1,700-byte routine; host expression, delimiter, and payload schema remain encrypted/obfuscated. Keep the KSM control disabled.
- Runtime/build acceptance is pending because the current user decision prohibits building HA TTHT without an explicit request.
- Excel COM availability and end-to-end workbook/PDF export remain unverified.
- No real `.tmt2023` fixture is available for save/open replay.
- REA Windows process capture is unavailable because the provider cannot verify native Windows PTY descendant cleanup; WSL is not authorized by project rules.
- Location UI parity remains partial: TMT has a conditional `ListKhuVuc` selector, while TTHT displays only one text value; multiple-area semantics need source or runtime evidence.
- Canonical Windows Sandbox launcher was used correctly for KSM, but produced no output and no WindowsSandbox VM; runtime KSM capture remains unresolved at the OS/feature layer.
- Windows feature-state verification is blocked by DISM error 740 because this session is not elevated.
- Static location parity is now closed for the recovered evidence: `KhuVucComboBox` splits the original district area list, preserves saved `KhuVuc`, and falls back to the all-areas sentinel. Runtime DPI/layout remains unverified.
- Static material persistence parity is now closed for the recovered evidence: shipped default rows are read-only in the editor, and `Material Custom.mat` receives only non-default rows. Runtime file replay remains unverified.

## Corrections 2026-12-06

- The earlier instruction to keep a disabled KSM control is superseded by the explicit user choice to remove KSM from HA TTHT; original protocol research remains historical.
- The earlier statement that TTHT displays only a fixed area TextBlock is superseded: TTHT has a conditional selector and all-areas text; exact QC grouping and runtime parity remain unverified.
- The earlier claim that static location parity is closed is superseded: original HuyenId is a selected index, not a district ID; district grouping and sort remain provisional.
