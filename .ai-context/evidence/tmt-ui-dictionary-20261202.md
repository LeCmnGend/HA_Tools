# TMT 2023 UI dictionary (static REA pass)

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
- Export options now use the original standard window shell; the green GroupBox and radio choices remain port-owned controls.

## Static limitations

REA reports partial metadata coverage for the shipped assembly. Static inspection did not execute the TMT process or validate runtime DPI/layout. Build and runtime screenshot comparison remain intentionally pending user authorization.
