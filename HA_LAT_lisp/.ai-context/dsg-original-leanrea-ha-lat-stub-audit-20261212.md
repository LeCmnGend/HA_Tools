# DSG original LeanREA audit for HA_LAT — 2026-12-12

## Artifact identity

- Input: `C:\Ketcausoft\DSG\kcs dsg.dll`
- Analysis copy: `C:\Users\Administrator\AppData\Local\Temp\leanrea-dsg-ha-lat-20261212\kcs dsg.dll`
- SHA-256 of original and analysis copy: `712912670DA35926048D2F4246398F44DD9C94B0D802B309147B27D6419086B6`
- Tool: `ilspycmd 11.2.0.10050`, invoked on the hash-verified copy with `-m <token> -il`.
- This is static IL evidence; it is not runtime execution evidence.

## Direct IL observations

| Token | Resolved member | Direct body | Status |
|---|---|---|---|
| `0x0600158B` | `STR_ELEMENT_INFO.WGet_Label(int32 STT)` | `nop; nop; ldnull; ret` (code size 4) | `STUB-ONLY`, label formula OPEN |
| `0x060015A0` | `STR_CONFIG_BAR.WGet_Quantity_by_L(int32 L, int32 Lcover, bool isLower)` | `nop; nop; ldc.i4.0; ret` (code size 4) | `STUB-ONLY`, quantity formula OPEN |
| `0x06001627` | `frmMain.Add_Handle()` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`, original event body OPEN |
| `0x060015E1` | `vConfig.vConfig_Loaded(object, RoutedEventArgs)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`, original load semantics OPEN |
| `0x060015E3` | `vConfig.dgvH_PreviewKeyDown(object, KeyEventArgs)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`, original key semantics OPEN |
| `0x060015E4` | `vConfig.dgvB_PreviewKeyDown(object, KeyEventArgs)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`, original key semantics OPEN |
| `0x0600162D` | `frmMain.mnuHELP_HTU_Click(object, RoutedEventArgs)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`, exact help filename/route OPEN |
| `0x0600162E` | `frmMain.mnuHELP_About_Click(object, RoutedEventArgs)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`, exact About fields/route OPEN |

| `0x06001557` | `molFunc.Return_Element_List(ArrayList)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`; prior equality/grouping trace is bounded call-plan evidence only |
| `0x0600153F` | `molDraw.Draw_Lanh_To(Point3d, Point3d, int32, int32, int32, int32)` | `nop; nop; nop; ret` (code size 4) | `STUB-ONLY`; endpoint transform remains bounded call-plan/geometry-trace evidence |

`0x0600155D` (`molFunc.Return_Thong_Ke_List`) is also directly observed as a 4-byte `nop; nop; nop; ret` stub in this same artifact. Existing call-plan observations therefore remain route evidence, not a recovered body.

The same artifact's type surface exposes `KCS_LAT.vmGeneralInfo.ListEditor` as an observable collection of `KCS_LAT.clsVar.cSTR_EditorElement`; that element has `Label`, `BarInfo` and `Quantity` properties. This establishes the data surface only. It does not establish how `WGet_Label` populates it, how rows are grouped, or how quantity is calculated.

## Consequence for HA_LAT

No current assumption is superseded by this audit. The result strengthens the existing same-artifact stub boundary. Keep the source fallbacks and `ASSUMPTION/OPEN` provenance; do not promote inferred label, quantity, event, Help/About or vConfig behavior to original parity. A future stronger identity-matched artifact or runtime capture can supersede each row independently.

## Help artifact port status (2026-12-12)

The evidence-backed original document `C:\Ketcausoft\DSG\HTU_KSS.pdf` (SHA-256 `05D7F4904D80CAF0564BE1221A898D47E4465067B84AF2F375427485DE775596`) is not copied into the HA_LAT project or HA_TOOLS deployment tree. `LatMainWindow.cs` only adds it as a bounded installed-path candidate after searching for a unique LAT/HTU PDF beside the application. This is a source-connected Help route, not a packaged-document port; packaging remains OPEN under the source-only/no-deploy scope.

### Correction — asset copied and output inclusion added (2026-12-12)

Per the user’s explicit instruction, the byte-identical PDF is now present at `D:\HA_TOOLS\HA_LAT_lisp\HTU_KSS.pdf` and `D:\hackaton-kcs\HA_LAT_lisp\HA_LAT_lisp\HTU_KSS.pdf`, both with SHA-256 `05D7F4904D80CAF0564BE1221A898D47E4465067B84AF2F375427485DE775596`. `HA_LAT.csproj` now includes `HTU_KSS.pdf` with `CopyToOutputDirectory=PreserveNewest`, so a future authorized build carries it beside the executable. No build or deploy was run; the earlier non-packaged status is superseded for source/asset presence, while runtime Help opening remains untested.

The existing HA_TOOLS net48 output tree also now contains `D:\HA_TOOLS\HA_LAT_lisp\bin\Release\net48\HTU_KSS.pdf` with the same SHA-256, placing the document beside the current deployed assembly without rebuilding it.

## CTK row-symbol correction (2026-12-12)

Source audit found that `LatOriginalCtkBridge` passed `A_Symbol=2` for every emitted row. The source-backed HA_CTK contract assigns `A_Symbol=1` in `CtkStatistics.Add_TK_CK` for component rows and `A_Symbol=2` in rebar adders. The bridge now preserves that distinction by row kind. This is a source-backed contract correction; CTK runtime rendering remains untested.

## Same-artifact BAML/XAML surface recovered

Using the canonical shared `export_baml.py` tool and the same hash-pinned copy, static BAML export recovered the exact HA_LAT surfaces:

- `mainwindow_a36cea6bebc44a.xaml` SHA-256 `160363E547FD58BE35E7313C1519A22919DE32AE40DEF360EF2124A13E5AB678`: original `KCS_LAT.frmMain`, 320x780, resource/theme set, control labels, tool buttons, and the three legacy draw-mode radios.
- `view/vconfig.xaml` SHA-256 `E70476173267AF6147EEE61EE902935DE25B0B45FF4CE2C615FFEFF8EA1BC233`: original `KCS_LAT.vConfig`, two editable TwoWay DataGrids; STT is read-only; exact headers, widths, tab structure and styling.
- `view/veditor.xaml` SHA-256 `B791A399CA10A344F79FABAD422DE5A9D5F7EBCCA0B07FDD26050F22C156DC0B`: original editor list surface and its read-only label/quantity display columns.
- `view/veditorex_lanhto.xaml` SHA-256 `E4DE4B2E4D322389371DDF6A2AC256AC6ABDE99DA7234962AFCE5033AB4FF3D9`: original edit surface dimensions, controls and theme resources.

The current HA_LAT XAML already matches these structural/style surfaces after the intentional user-choice removal of block/line radios and the required `UserControl` host conversion. BAML proves layout/control metadata only; it does not recover event bodies or label/quantity formulas.

## Bounded validation correction

After the static audit, `LatDefaultsWindow.cs` was corrected so the H/B add-row handlers fail closed when their corresponding table is empty instead of calling `Last()` and throwing. This is a source robustness correction, not a claim about recovered DSG behavior. The corrected source is `HA_LAT_lisp/LatDefaultsWindow.cs`, SHA-256 `573C9C534C5A72256B3AAB00345D878C84761357F26613B0F74B91AE8B87176E`; original add-handler semantics remain OPEN.

## Separate DSG variants — explicitly out of scope

Hash-distinct installation files `kcs dsg enjicad.dll` (SHA-256 `1F5F49FBA56F1F5976FE8004929D125ED3FFCBE8210F77648F71253F705EDFFC`) and `kcs dsg zwcad.dll` (SHA-256 `FBBE2909B472F26EEC2EB5B1B3E93CF06CBAB725746A4516808132CC0BAF3B29`) were briefly inspected, but the user choice explicitly excludes EnjiCAD/ZWCAD from HA_LAT. Their observations are retained only as out-of-scope provenance; they must not be used for HA_LAT code, assumptions, parity claims, or authoritative DSG conclusions.

## Palette host correction

The current port intentionally uses `LatMainWindow : UserControl` inside AutoCAD `PaletteSet`. `LatMainWindow.cs` was corrected so the original `DragMove()` call is guarded through `Window.GetWindow(this)`; a PaletteSet-hosted control no longer calls a WPF-Window-only API, while a standalone WPF owner can still drag. Source SHA-256 after correction: `5BE558B1729FE02825334A7F70EDA0CAE55B7AB3979B87D426412DC6CC7484EB`. This is a host/compile-safety correction, not recovered DSG event behavior.

## XData field-order provenance correction

Direct IL for same-hash `0x06001594` (`STR_ELEMENT_INFO.WGet_xData_String`) is `nop; nop; ldnull; ret`, and `0x06001595` (`WSet_Data_from_XDataString`) is `nop; nop; nop; ret`. They therefore do not establish the twelve-field XData order. `LatXData.cs` was corrected to describe that order as retained old-source/current-port schema evidence plus an explicit bounded assumption, without changing the connected serializer/parser route. Exact producer/consumer field order remains OPEN.

## Bounded Kichthuoc_LDam input semantics

The same-artifact main BAML tooltip explicitly states `+500` means plate length plus 500, `2000` means an absolute beam length, and `0` means plate length. `LatSteelRows.cs` now resolves these forms for CTK row lengths while preserving the raw value in XData. This is a bounded UI-text assumption because the original `WGet_LDam` body remains stub-only. Corrected source SHA-256: `222BDBBA64D54ECA95294560A774E893EA336851365CE3A75FD4A0522F45C6C2`.
