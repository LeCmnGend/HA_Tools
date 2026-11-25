# HA_CTK_desktop: config read/write flow, trace and rename map (2026-11-25)

Reference: `HA_CTK_lisp/HaCtkSettings.cs` reads `C:\HA_TOOL\HA_CONFIG\HA_Config.txt`
and extracts `{SYS_KEY:value}` tags with a regex, falling back to built-in defaults.

## Active path (desktop)

`frmMain.Loaded` (ctk_2024/frmMain.xaml.cs:889) calls `Helper_KCSConfig.File_Load_KCS_Config()`.
The file is `clsSYS_VAR.File_KCS_Config` = `C:\HA_TOOL\HA_CONFIG\HA_Config.txt`
(decoded from HA_Strings offset 28912, confirmed in startup.log).

Load:
1. `File_Load_KCS_Config`: reads one line (`ReadLine`), then calls `ApplyKcsConfigText`.
   If the file is missing or the parse throws, it calls `ApplyKcsConfigDefaults`.
2. `ApplyKcsConfigText`: parses the tag list (`GeneratedType_0016.tbSOiQLCXP`) and
   dispatches each group tag to an apply helper:
   - group 1 -> `ApplyDetailAndStatisticsTags`
   - group 2 -> `ApplyLayerSettingsTags`
   - group 3 -> `ApplyTextStyleTags`
   - group 4 -> `ApplyHatchPatternTags`
3. `ApplyKcsConfigDefaults`: sets all defaults, then calls `ApplyLayerDefaults`.

Save:
1. `File_Save_KCS_Config`: builds the text with `BuildKcsConfigText`, deletes the old
   file, and writes one line.
2. `BuildKcsConfigText`: builds the four groups with the matching `Build*Tags` helpers
   and serialises them with `GeneratedType_0016.sMGOEgtwQ7`.

## Rename map (ctk_2024/Helper_KCSConfig.cs only)

| Old | New | Role |
|---|---|---|
| pX28zlfEAB | BuildKcsConfigText | builds the whole file text |
| generatedMethod_0200 | ApplyKcsConfigText | parses the file text and dispatches groups |
| generatedMethod_0201 | ApplyKcsConfigDefaults | defaults for all settings |
| generatedMethod_0202 | ApplyLayerDefaults | default layer names |
| generatedMethod_0192 | BuildDetailAndStatisticsTags | group 1 save |
| generatedMethod_0193 | ApplyDetailAndStatisticsTags | group 1 load |
| generatedMethod_0195 | BuildLayerSettingsTags | group 2 save |
| generatedMethod_0194 | ApplyLayerSettingsTags | group 2 load |
| generatedMethod_0196 | BuildTextStyleTags | group 3 save |
| generatedMethod_0197 | ApplyTextStyleTags | group 3 load |
| generatedMethod_0198 | BuildHatchPatternTags | group 4 save |
| generatedMethod_0199 | ApplyHatchPatternTags | group 4 load |

No external file referenced any of these names (text search, excluding `obj/`).
Two public methods keep their names: `File_Save_KCS_Config`, `File_Load_KCS_Config`.

## Save and load tag sets match (checked; an earlier suspicion was wrong)

An earlier note said group 2 only loaded 4 of its ~43 layer tags. That came from a
truncated view of the file and is WRONG. Checked by script (2026-11-25):
- Group 2 (layers): 43 tags saved, 43 tags loaded, same offset and field for each.
  Each load `case` hash equals the FNV-1a hash of its tag string (0 mismatches).
- Group 1: 28 saved, 28 loaded. The only difference is the `Fi_Array` separator
  argument (`,`, offset 5788); its case hash matches tag 5738 (checked).
- Group 3 (text style) and group 4 (hatch pattern): 1 and 2 tags, sets match. Group 4
  nested `if` blocks are braced and correct.
- No logic change was needed or made.

## Duplicate copies: which are reachable (checked 2026-11-25)

The csproj is SDK-style. Only a few files are excluded, so every copy below compiles.
"Live" means a call path from the running app (startup or a form the user can open).

| Copy | Lines | Status | Why |
|---|---|---|---|
| `ctk_2024/Helper_KCSConfig.cs` | 848 | LIVE | `frmMain.Loaded` calls `File_Load_KCS_Config`. Renamed here. |
| `ctk_common/Helper_KCSConfig.cs` | 844 | DEAD | Only caller is `GeneratedType_0024.LZXyDRVslT`, reached from `clsFunc.ThongKe_CTK_net`, which has no callers. |
| `kcs_common/Helper_KCSConfig.cs` | 846 | DEAD | Only callers are static `clsSYS_TYPE.Render_Grid` and `Render_Unit_Dimention`, which have no callers. |
| `kcs_common_wpf/Helper_KCSConfig.cs` | 844 | DEAD | Callers are `ctrCanvas`, `ctrCanvas_v2` and `ctrRebarBlock`. None is instantiated anywhere. |
| `kcs_common/clsKCS_Config.cs` | 1517 | DEAD | Class name is not referenced outside its own file. |

Also checked:
- `ctk_common/clsSYS_TYPE.cs` `Load_Config` and `Save_Config` use another file
  (`GeneratedType_0027.ldwyoTEcrE`, UI settings). `Save_Config` is called from
  `frmQuickCal`. `Load_Config` is called only from the dead `Load_Config_Auto_Thongke`,
  and `vSetting` is created only from that dead function.

Decision needed: the four dead copies and `clsKCS_Config.cs` (about 4000 lines) could be
removed. They are not renamed, since renaming dead code gives no benefit.

## Build status

Renames not built. Protocol: a build runs only on the user's direct command.
