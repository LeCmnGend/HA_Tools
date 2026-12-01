# HA_CTK

Independent AutoCAD .NET Framework 4.8 plugin. Load the generated numbered LSP; it loads the matching DLL in the same directory. If the files are moved, add their new directory to the AutoCAD support path.

The Lisp aliases call `HA_CTK_*` commands and use a `1` suffix. The statistics editor also exposes `TKM1` and `TKMM1` as native commands to preserve preselection. Several handlers remain incomplete; `tkx` is deferred. Static assets and the shared configuration template are maintained in the repo `Resources` folder (`..\Resources` from this project): picker bitmaps in `HA_CTK\RebarTypes`, style drawing in `HA_CTK\HA_STYLE.dwg`, optional shape images in `HA_CTK\RebarShapes`, and the shared config template `HA_CONFIG\HA_CONFIG.txt`. Builds embed the picker images, deploy the style drawing to `C:\HA_TOOL\HA_CONFIG`, and seed `HA_Config.txt` there only when it does not exist; runtime keeps using the shared deployed config on C:. Build outputs (DLL and LSP) go to `C:\HA_TOOL\HA_CTK_lisp`, separate from CTK desktop.

Build with `dotnet build HA_CTK_lisp.csproj` when authorized. AutoCAD behavior still requires verification.
