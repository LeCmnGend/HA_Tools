# Old-source closure manifest — 2026-12-12

Status: **NOT YET SAFE TO DELETE OLD TREE**

## Source closure

Old tree: `D:\HA_TOOLS\HA_LAT_lisp`  
Main source: `D:\hackaton-kcs\HA_LAT_lisp\HA_LAT_lisp`

All 8 non-generated old files have corresponding content in the main source:

- `HA_LAT.csproj`
- `HA_LAT.lsp`
- `LatCommands.cs`
- `LatDefaultsWindow.cs`
- `LatEndpointTrace.cs`
- `LatMainWindow.cs`
- `LatSteelRows.cs`
- `LatXData.cs`

The files differ in hash because the main source contains the later evidence-backed fixes, compatibility aliases, explicit assumptions, PaletteSet route, editable tables and CTK bridge. `LatEndpointTrace.cs` is byte-identical. The main source also has four additional implementation files: `LatEditorExWindow.cs`, `LatEditorListWindow.cs`, `LatMenuControl.cs`, and `LatOriginalCtkBridge.cs`.

## Assumption/evidence closure

The old-source assumptions were carried into `LegacyLatAssumptions` and the associated `LatXData` comments. The command/method audit found no old command or method missing from main. Detailed comparison is in [source-merge-deep-audit-20261212.md](source-merge-deep-audit-20261212.md).

## Remaining deletion gate

The old tree still contains generated artifacts that are not source code:

- `bin\Release\net48\HA_LAT.dll`, `.pdb`, `.lsp`
- `obj\Release\net48\` compiled WPF/BAML/resources and generated source
- NuGet/MSBuild caches and project asset files

These must first be classified as either (a) duplicated/recoverable build output, or (b) retained evidence with a recorded hash and provenance. Until that classification is written to the shared evidence/DSG record, do not delete `D:\HA_TOOLS\HA_LAT_lisp`.

The old net48 output is not byte-identical to the current main output, so it is retained as a distinct historical artifact until evidence indexing is complete:

- old `bin\Release\net48\HA_LAT.dll`: SHA-256 `5BB07B3DC11921EAB8BF2BA387ACC4186E15D2FFD674FA043D93963B29786D7E`
- old `bin\Release\net48\HA_LAT.pdb`: SHA-256 `650DA357F603AF0DAA96BD3B4C9CCD7FEE888AAFEBBA0DC3F60DC11EFA80D290`
- old `bin\Release\net48\HA_LAT.lsp`: SHA-256 `6EEC47AF2C86B43D6349D948195D844F925411B488AFFEDED9181B88A101A19D`
- current main net48 `HA_LAT.dll`: SHA-256 `7A81D282DAA8BB7F03F0259F4B8BCA3BD0901EAAC2146F20C92F01DB6E92CE6D`
- current main net48 `HA_LAT.pdb`: SHA-256 `AA3D828DAE6C7B69FB5C73DB8C971562BB60E8518DEEED7E7D435B76183979F3`

When this gate is closed, I will explicitly report: **OLD SOURCE SAFE TO DELETE**. Until then, the correct status is **not yet**.
