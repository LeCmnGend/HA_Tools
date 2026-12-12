# HA_LAT old→main deep source audit — 2026-12-12

## Scope

- Old source: `D:\HA_TOOLS\HA_LAT_lisp`
- Authoritative main source: `D:\hackaton-kcs\HA_LAT_lisp\HA_LAT_lisp`
- Audit is source-only. No build, deploy, or runtime test was performed.

## Results

- Old C# source files: 6.
- Main C# source files: 10.
- Old-only source files: 0.
- Main-only source files: `LatEditorExWindow.cs`, `LatEditorListWindow.cs`, `LatMenuControl.cs`, `LatOriginalCtkBridge.cs`.
- Old command attributes: all 9 remain present in main; the three legacy names are explicit compatibility aliases in `LatCommands.cs`.
- Old method-name inventory: 59 names; all are present in the main source inventory (main has 128 names after the current additions).
- The old `LatDefaultsWindow` edit-blocking behavior was intentionally not copied: the user explicitly required editable value tables, and the main source now commits/cancels grid edits.
- The old `LatSteelRows` and `LatXData` implementations were not copied over the newer main implementation; the main implementation contains more recovered routes and bounded handling.

## Assumptions/provenance carried forward

The old-source assumptions that were not textually present in main are now preserved in `LegacyLatAssumptions` in `LatSteelRows.cs`:

- `WGet_Label(index)` remains OPEN/ASSUMPTION and is represented by a bounded display label.
- Stirrup quantity remains OPEN/ASSUMPTION for `Config_Stirrup.WGet_Quantity_by_L(...)`.
- Canopy-main and canopy-sub quantities remain OPEN/ASSUMPTION for their respective `WGet_Quantity_by_L(...)` calls.
- Legacy `proxy 06012C92` is retained as an unresolved input-value assumption on the stirrup TypeId provenance.
- The old threshold-table interpretation for fields 11 and 12 and the runtime matrix boundary notes are retained in `LatXData.cs` and linked to the catalog.

The main source still labels assumptions at the point where they affect output. The catalog is provenance only and does not silently promote any assumption to evidence.

## Disposition of old literals/routes

The old “not implemented” message was replaced by the more precise bounded route message (`route chưa có evidence gốc`). The old path/literal variants are not functional omissions: Windows path matching is case-insensitive, and the current config reader has the canonical active candidates. Old success/failure messages are represented by the current XData/config routes and were not duplicated as dead UI text.

## Re-audit rule

If a stronger artifact becomes available, update the affected catalog entry and the output provenance together. Until then, preserve the `ASSUMPTION/OPEN` marker and do not delete it merely because the current fallback is executable.
