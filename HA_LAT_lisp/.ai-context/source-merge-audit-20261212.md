# HA_LAT source merge audit — 2026-12-12

Main source: `D:\hackaton-kcs\HA_LAT_lisp\HA_LAT_lisp`

Compared against the older tree: `D:\HA_TOOLS\HA_LAT_lisp`

## Result

- No old-only `.cs` files were found.
- Main-only files are `LatEditorExWindow.cs`, `LatEditorListWindow.cs`, `LatMenuControl.cs`, and `LatOriginalCtkBridge.cs`.
- The old tree's useful old-only command identities were `KCS_VeLanhTo1`, `KCS_ThongKeLanhTo1`, and `KCS_VeLanhToEx1`.
- Those three aliases were merged into the main `LatCommands.cs` and map to the current bounded `Draw`, `Schedule`, and `DrawEx` routes.
- The older implementations were not copied over newer source because they lack later evidence corrections, CTK bridge routing, editor surfaces, config guards, and current fail-closed behavior.

No build or deployment was performed for this merge.
