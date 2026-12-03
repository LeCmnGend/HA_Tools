# TMT 2023 UI evidence report (static REA pass)

Source artifact: `C:\Ketcausoft\TMT 2023\TMT_2023.exe`.

Source SHA-256: `590c937f0411cfbdeacdef470268be22a09cd4a5e09525f14e78352da03a23a5`.

Evidence: `tmt-rea-managed-20261202.json`, `tmt-rea-complete-20261203.json`, `tmt-rea-summary-20261203.json`, `tmt-types-20261202.txt`, `tmt-resources-20261202.txt`, `tmt-baml-20261202/`, `tmt-baml-extra-20261203/`, `tmt-ksm-handler-20261203.md`, `tmt-loadcase-dialogs-20261204.md`, and `tmt-loadcase-members-20261204.json`.

## Dialog mappings

| Original type | BAML resource | Observed shell | Port mapping |
| --- | --- | --- | --- |
| `TMT_2023.vMaterialManager` | `mvvm/view/vmaterialmanager.baml` | 700 x 500, icon toolbar, 60px row header, 300/120/80/110 columns | `EditMaterialCatalog` |
| `TMT_2023.vMaterialLibrary` | `mvvm/view/vmateriallibrary.baml` | 800 x 450, DataGrid, Add/Exit footer | `SelectCatalogRows<MaterialOption>` |
| `TMT_2023.vLiveLoadManager` | `mvvm/view/vliveloadmanager.baml` | 960 x 500, icon toolbar, filter row, DataGrid, OK footer | `CreateCatalogEditor<LiveLoadEditorRow>` |
| `TMT_2023.vLiveLoadLibrary` | `mvvm/view/vliveloadlibrary.baml` | 1100 x 500, DataGrid, Add/Exit footer | `SelectCatalogRows<LiveLoadRow>` |
| `TMT_2023.vHieuChinhSan` / `vHieuChinhTuong` | `mvvm/view/vhieuchinhsan.baml`, `vhieuchinhtuong.baml` | 900 x 400, icon toolbar; slab has six columns, wall has four columns | `ShowConstructionEditor(..., isWall)` |
| `TMT_2023.vHieuChinhVatLieu` | `mvvm/view/vhieuchinhvatlieu.baml` | 350 x 250, four material fields | `PromptMaterialEdit` |
| `TMT_2023.vHieuChinhLiveLoad` | `mvvm/view/vhieuchinhliveload.baml` | 400 x 350, category combo plus five live-load fields | `PromptLiveLoadEdit` |
| `TMT_2023.vHieuChinhTang` | `mvvm/view/vhieuchinhtang.baml` | 300 x 200, two fields | `PromptForStory` |
| `TMT_2023.vHieuChinhTaiQuyDoi` | `mvvm/view/vhieuchinhtaiquydoi.baml` | 500 x 250, radio groups and value | `ShowConvertedLoadEditor` |
| `TMT_2023.vSummay_WallLoad` | `mvvm/view/vsummay_wallload.baml` | borderless green shell, 26px title, auto-sized body, 80px footer | `WallLoadSummary_Click` |
| `TMT_2023.frmTuyChonXuatExcel` | `mvvm/view/frmtuychonxuatexcel.baml` | 280 x 260, standard window, green GroupBox, folder button, two radio options | `ShowExportOptions` / `CompactDialog` |
| `TMT_2023.vChonLoaiTaiTrong` | `mvvm/view/vchonloaitaitrong.baml` | 350 x 220, three radio options | static UI and enum-id flow resolved; not exposed by TTHT |
| `TMT_2023.vHieuChinhLoadCase` | `mvvm/view/vhieuchinhloadcase.baml` | 350 x 220, name, load-group combo, reliability | static fields, duplicate validation, and add/edit flow resolved; not exposed by TTHT |
| `TMT_2023.vHieuChinhGroupLoadCase` | `mvvm/view/vhieuchinhgrouploadcase.baml` | 350 x 380, name and dual-list load selection | static transfer, filtering, duplicate/empty validation, and add/edit flow resolved; not exposed by TTHT |

## Additional static findings

- Original `frmMain` shell is 1000 x 680, resizable, centered, with four main tabs; TTHT root matches these dimensions and resize rules.
- Original temporary-load group title is `Danh sách tải trọng tạm thời`; TTHT label was corrected to match.
- Original `frmMain` menu labels and open-file toolbar asset were compared; TTHT now uses the Vietnamese labels and `folder-48.png` asset.
- Both original layer BAML shells use the title `Lớp cấu tạo sàn`, including the wall variant; the port preserves this source text.
- Original `frmMain` includes a 50px KSM button with no verified TTHT handler; TTHT now preserves it as a disabled visual placeholder.
- REA decompilation found the original KSM click handler: it builds two payload strings from slab and wall model records, joins JSON records with obfuscated delimiters, sets `TMT_To_KSM` (`102403`), `bySingleString`, and sends to `KSG` (`20091`) through `api.Send_Data`. Delimiter constants and full schema remain unresolved, so the button stays disabled rather than inventing a protocol.
- Static follow-up traced `XJfv7Mblqe(int)` to an embedded encrypted string table (`u08qPTTCFLebgNQwe2.QmnoxQwxiLWWgDxiWD`) and an obfuscated loader; the delimiter arguments remain unresolved. REA resolver capture `tmt-ksm-resolver-members-20261204.json` matched the type exactly and still exposes no plaintext delimiter literal. The shared de4dot notes require an audit VM, so no local deobfuscation or runtime execution was performed.
- The delimiter values are returned by the obfuscated `DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe` resolver; static source alone does not reveal them.
- The original template-folder menu now opens `Assets/Form`, matching its label and export flow.
- `vHieuChinhTuong` is 630 x 400 in the original BAML; the port now uses 630 x 400 for walls.
- `vLiveLoadManager` and `vLiveLoadLibrary` are resizable in the source BAML; the port preserves `CanResize` for those shells.

## Rules for reuse

- Prefer the extracted BAML/XAML shell, original dimensions, icon assets, green palette, and `DataGrid.Small` geometry.
- Preserve existing port behavior when the original handler binding is unknown.
- Use a visible placeholder or leave the feature unmapped when static evidence does not establish behavior.
- Do not infer WinForms behavior from WPF BAML; the managed type inventory contains both WPF and WinForms support types.
- Resource inventory contains only generic `kcs_common.frmSelect_CheckList` and `frmSelect_Combo` WinForms shells; no TTHT-specific WinForms dialog was identified.
- The managed type inventory includes `frmTuyChonXuatExcel` and `frmMain` only; license WinForms resources belong to `kcs_lisence`, outside TTHT.
- WinForms selector resources expose only icon, OK, and Cancel images; no TTHT field layout or handler evidence is present.
- `vLopCauTaoSan` and `vLopCauTaoTuong` now map to the shared `PromptConstructionLayer` shell; the source title and dimensions are preserved, while unknown validation remains unchanged and thickness stays user-entered.
- The extracted TMT WPF inventory is complete at 18 windows plus `Application`; all 18 windows are mapped in this dictionary. The only remaining visible TTHT placeholder is the disabled KSM button.
- Remaining environment blockers are recorded in `ttht-blockers-20261205.md`: KSM protocol evidence and runtime acceptance are pending, while Excel COM availability is unverified. The net48 reference package is cached, so framework references are not a confirmed blocker.
- The location-table parser strips the source UTF-8 BOM; static replay now recognizes 63 provinces and 755 districts.
- District binding preserves source-file order and all 755 rows, including same-name rows with distinct IDs and area rules; this matches SaveData.HuyenId index semantics.
- Startup snapshot persistence preserves the legacy `C:\HA_TOOL\HA_CONFIG` root when present and falls back to an application-local `HA_CONFIG` directory when absent, removing the hard-coded-path portability failure without changing deployed C: behavior.
- Material catalogue loading now preserves the 23 shipped default rows and layers custom material rows with duplicate suppression; the shipped default file is not replaced.
- Export options now use the original standard window shell; the green GroupBox and radio choices remain port-owned controls.
- Converted-load Excel export now preserves identity text for slab-based rows by falling back from live-load-only LoadCase fields to the selected load name and group.
- REA static search of `ksm_common.dll` found no plaintext KSM transport names or command ids; only AES/anti-tamper/resource-loader strings are exposed. Keep the KSM toolbar control disabled until a trusted protocol capture or deobfuscated receiver contract exists.
- Static XAML/code linkage is closed: all named controls and declared MainWindow event handlers resolve to the code-behind, and the linked App/MainWindow XAML paths exist.
- Static save/open key audit is closed for the reconstructed project contract; unknown original SaveData options are retained instead of discarded.
- Original material-manager save flow writes the working catalogue to the custom path; TTHT leaves the default asset untouched and suppresses exact duplicates when reloading.
- Static asset audit confirms all referenced icons, catalogs, application icon, and Excel template exist; custom catalog files are optional runtime-created files.
- Static default-data audit confirms 63 provinces, 755 districts, 23 material rows, and 76 live-load rows match the parser column contracts; no malformed seed row found.
- Static workbook audit confirms the export template contains `Sheet1` with range `A1:K1300`, matching the code's worksheet and row bounds.
- REA static inspection confirms the local HandyControl reference exports both `TabControl` and `TabItem` used by MainWindow.xaml.
- Static NuGet audit confirms the net48 dependency graph and reference-assembly package are cached; missing-package status is no longer a blocker.
- HandyControl 3.4.0.0 statically declares `.NETFramework,Version=v4.8`, matching the TTHT project target.
- The Excel template's shared strings include the same TCVN 9386:2025 earthquake labels used by the exporter.
- Static sweep is closed for currently available artifacts; remaining items require runtime/build or a real `.tmt2023` fixture.
- KSM PE resources contain only version metadata; no hidden receiver schema is available for static recovery.
- `KSM Net CAD2013.dll` likewise contains only version metadata in PE resources; both dependencies are statically exhausted.
- Both KSM DLLs expose no native exports and only the CLR loader import, confirming there is no unmanaged transport surface for static recovery.
- Neither KSM DLL references standard .NET network or JSON transport assemblies; the receiver boundary is external/opaque.
- Recovered KCS API source resolves loopback TCP transport on `KSG=20091`: the application enum is the port, JSON is written line-wise, and the receiver deserializes each line before `Message_Come`; only the host expression, delimiter, and payload schema remain obfuscated.
- REA managed metadata confirms the KSM framing values are delegate fields initialized by the obfuscated `O08vH4QS8N` routine (639 instructions, 1,700-byte body); no plaintext delimiter/newline constant exists in metadata, so the KSM control remains disabled without controlled emulation or a trusted capture.
- Static TTHT source/XAML audit found no `NotImplemented`, TODO/FIXME, empty handler, or unresolved placeholder markers; the disabled KSM button is the only intentional placeholder.
- Static project-contract audit confirms explicit compile items, linked App/MainWindow XAML, matching `x:Class` code-behind, HandyControl hint path, icon, and asset glob all exist; no new build-contract blocker was found.
- Original TMT stores four seismic importance factors for C1/C2/C3-a/C3-b. Static PE FieldRVA decoding of field `09EEECD9F13E05C7F2C4C55525AC66B0E32BA250F49BB4D5A0443212746E19B6` at RVA `0xBDF020` yields little-endian doubles `0.8, 1.0, 1.2, 1.4`; TTHT now exposes and maps all four directly.
- Static OOXML inspection confirms `Load And Action Form.xlsx` is a valid ZIP with `Sheet1`, dimension `A1:K1300`, and all current TTHT write anchors (rows 40, 41, 515, 516, 895, 908, 1287, 1300); COM/PDF runtime remains unverified.
- Static PE byte/string scanning confirms TMT contains `TcpClient`, `StreamWriter`, `Message_Come`, and `IPAddress.Loopback`, but no plaintext `localhost`, `127.0.0.1`, CRLF, or LF delimiter; KSM host/delimiter remain runtime-or-emulation evidence gaps.
- Static XAML/code-behind scan found 21 named controls and 29 event bindings with no missing code-behind names or handlers after excluding `IsChecked`; the UI contract has no additional binding blocker.
- Static dependency-path check found HandyControl.dll (1,811,968 bytes), the System.Text.Json 8.0.5 NuGet cache, the application icon, and 26 asset-tree entries; no additional dependency-path blocker was found.
- Static deploy-path check confirms net48 has the System.Text.Json net462 asset, `C:\HA_TOOL\HA_CONFIG` grants Authenticated Users modify, HandyControl is readable, and the Excel template is present; no deployment-path blocker was found.
- Catalog parser audit found a first-line UTF-8 BOM gap in material/live-load readers and import validation; readers now strip BOM before field parsing, matching the existing location parser behavior.
- Catalog numeric parser audit found invariant-only input rejected Vietnamese comma decimals; parser now accepts current culture first, then invariant culture, while retaining finite-value validation.
- Static source comparison corrected a location parity gap: original TMT stores `HuyenId` as `SelectedIdHuyen`, not a row index; TTHT now saves/restores the district identifier.
- Static enum comparison corrected a seismic SaveData gap: original `ENUM_CAPHAUQUACONGTRINH` is zero-based and stored directly; TTHT now defaults, loads, and saves `IdHSTamQTDongDat` as 0..3 directly.
- Static default-state comparison corrected new-project defaults: original TMT starts with soil C (`IdLoaiDat=2`, `IsLoaiC=true`); TTHT now matches it and creates new data with the district ID.
- Missing `IdLoaiDat` fallback now also defaults to original soil C (`2`), avoiding an accidental D selection for older files without that key.
- Static vmMain constructor comparison corrected hidden new-project defaults: `IsTinhHSTamQTDongDatTheoTang=true`, `IdSoTang=1` (Tu4Den8), and `Is4Den8Tang=true`; TTHT now uses these defaults and missing-key fallbacks.
- Excel seismic export fallbacks now use the same original defaults when older data omits those hidden keys.
- Static SaveData coverage scan found all 22 original persistence fields represented in TTHT code; no unmapped field remains.
- Static JSON compatibility audit hardened integer, boolean, double, and string readers to fall back on both invalid-operation and format errors; malformed legacy value types no longer abort project load/export paths.
- REA static refresh of original `vMaterialManager` and `vHieuChinhVatLieu` confirms separate default/custom material paths and custom-path persistence; branch-level overwrite semantics remain metadata-partial, so TTHT preserves shipped defaults without inventing replacement rules.
- REA process-capture dry run against the Windows KCS Structural Modelling host was rejected by the provider because native Windows PTY descendant cleanup is unavailable; no sandbox execution or WSL fallback was performed.
- REA static host inspection confirms `KCS Structural Modelling.exe` references `ksm_common` but not `KSM Net CAD2013.dll`; KSM is therefore loaded across a host/plugin boundary, and the missing runtime frame cannot be inferred from the host metadata alone.
- Static first-render parity found XAML selected soil D while original `vmMain` defaults to soil C; `SoilTypeC` is now the initial selection and D has no forced selection.
- Static first-render audit found no additional mismatches in province/district, seismic class/factor, hidden defaults, or data-grid bindings after the soil-C correction.
- Static comparison found an unresolved location-UI gap: TMT exposes a conditional `ListKhuVuc` ComboBox and a separate “all areas” text state, while TTHT currently renders only a fixed `KhuVucValue` TextBlock. Multiple-area source semantics remain unproven, so no invented selector was added.
- The canonical shared `utilities/dsg-toolkit/sandbox_extract.py` was invoked with the hash-pinned KSM DLL and clCommand tokens. Windows Sandbox returned no output directory; `hcsdiag list` showed no WindowsSandbox VM, so no runtime evidence was accepted.
- Read-only Windows feature check reached DISM but returned error 740 (elevation required); Sandbox feature state cannot be verified without an elevated administrator shell.

## Static limitations

- 2026-12-07 | `ListKhuVuc` parity | Original `frmMain.xaml` binds a conditional area list and uses an all-areas text state when no list exists. QC source contains comma-separated area lists. TTHT now exposes `KhuVucComboBox`, splits the recovered list on commas, preserves saved `KhuVuc`, and writes the selected value back. | Static source/QC evidence; no build/runtime.
- 2026-12-07 | Material default protection | Static material-manager evidence shows separate shipped-default and custom paths. TTHT now treats exact shipped-default rows as read-only and excludes them from custom-file persistence; only user-created/custom rows are written. | Static source evidence; runtime replay unavailable.

REA reports partial metadata coverage for the shipped assembly. Static inspection did not execute the TMT process or validate runtime DPI/layout. Build and runtime screenshot comparison remain intentionally pending user authorization.
