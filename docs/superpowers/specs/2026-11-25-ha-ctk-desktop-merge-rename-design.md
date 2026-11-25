# HA_CTK desktop: remove orphan stubs, merge small files, rename obfuscated names (design)

Date: 2026-11-25
Project: `HA_CTK_desktop/` (branch `CCU12`)
Status: APPROVED 2026-11-25, then STOPPED after phase 1 (see Stop decision below).
Merge and delete phases are cancelled by the user. Renaming is optional and not started.

## Intent

The tree has many tiny generated `.cs` files and obfuscated names. The user wants
it fewer files and more professional names, without breaking any feature.

## Goals

- Delete the 984 orphan delegate stub files (user decision, 2026-11-25).
- Merge remaining small files into fewer files, only inside the same namespace.
- Rename obfuscated identifiers to names that describe what the code does, where
  that can be determined from the code itself.
- Build with 0 errors after each step, and deploy after each phase (user decision,
  2026-11-25).

## Non-goals

- No change to XAML handler names (`BtnClose_Click` and similar). XAML binds by name.
- No change to members reached dynamically (`DynamicMethod`, `Invoke`, reflection).
  Three files use these: `ji5qAtf3wRrWrpMtesq/tdBe8cf2Nr3CuPB5Lex.cs` and the
  `kcs_common_wpf` dispatcher helpers.
- No new features and no logic changes.
- No change to the lisp side (`HA_CTK_lisp/`).

## Anti-goal

Any rename that changes behavior, or that breaks a name reached by XAML, reflection or
the lisp side. A rename that makes code less clear is also a failure.

## Facts (survey, 2026-11-25)

- About 1257 `.cs` files. 984 are orphan delegate stubs, each one line:
  `internal delegate <type> <RandomName>(<params with P_N names>);`.
- The 984 stub names are not referenced in any other `.cs` file (verified).
  A text-wide check over all files is in progress (see Execution notes).
- About 272 other `.cs` files remain. Of those, 95 have 21 to 100 lines, 24 have 6 to 20
  lines, and 153 have more than 100 lines (before the stubs are removed).
- 128 top-level folders have random names. Most hold one generated file.
- 65 files declare `namespace GeneratedNamespace_*`. Live code (`frmMain` uses them).
- `P_N` parameter names appear about 8217 times in about 1073 files.
- 155 XAML event handler attributes, already with meaningful names.

## Approaches considered

Stub files (decided):
- **Delete the orphans** (chosen by user). Build verifies it, git keeps history.

Merging small files:
1. **Merge within the same namespace only.** Move types from small files into one
   file per folder, union the `using` directives, keep each namespace block intact.
   Chosen: it changes no namespace, so no name resolution changes.
2. Merge across namespaces into one file. Rejected: it changes name resolution.

Renaming:
- **R1. Delegates and small helpers only.** Low risk, low value after the stubs are gone.
- **R2. Parameters `P_N` in the files that remain hand-written** (the `ctk_*` and
  `kcs_common*` folders). Each name is derived from its use in the body and its type.
  Medium effort, low risk.
- **R3. Obfuscated method names in generated files.** Requires reading each body to
  decide a meaningful name, and keeping a mapping file (old name to new name). High
  effort, medium risk. Names that cannot be determined from the code are kept and
  listed for the user.

Recommendation: delete the stubs, merge within namespace, then R2, plus R3 only for
methods whose behavior is clear from the body. Anything unclear stays as it is and is
listed in the report.

## Design

### Phase 0: baseline
- Build the `CCU12` head (Release). Expect 0 errors. Record the file count.

### Phase 1: delete orphan stubs
- Confirm again that each stub is unreferenced in any text file.
- Remove the stubs in one commit. Build, deploy.

### Phase 2: merge small files within namespace
- Group remaining small files by folder and namespace.
- Merge a group into one file only if every file in it has the same namespace.
  Union the `using` lines. Keep the code unchanged.
- One merge group per commit. Build after each, deploy after each phase.

### Phase 3: rename (scope set by the user)
- R2 first: derive each `P_N` name from the body. Rename within one method at a time.
- R3 only if the user approves: rename methods with a mapping file committed
  alongside the code. Build after each batch. Confirm no XAML, reflection, or lisp
  reference to the renamed name.

### Phase 4: verification and deploy
- Fresh clone of the final state, Release build, 0 errors.
- Launch the deployed exe and check it stays responsive.
- Deploy each phase's build to `C:\HA_TOOL\HA_CTK` (overwrite copy).

## Safety rules
- One change per commit. Each phase ends with a passing build.
- Any name reached by XAML, reflection or lisp is not renamed.
- Unclear names are kept and listed, not guessed.

## Open items (for the user)

1. Renaming scope: R2 only, or R2 plus R3? (R3 is high effort and partly subjective.)
2. Approve this design, including merging within namespace only.

## Execution notes
- Text-wide reference check finished (2026-11-25): of the 984 stubs, 0 are referenced
  in any text file outside their own file. Phase 1 may proceed once the design is approved.
- After the 984 stubs are removed, 273 `.cs` files remain. Of those, 59 have 20 lines
  or fewer, and 128 are the single generated file in each random-named folder.

## Stop decision (2026-11-25)

- Phase 1 deleted the 984 stubs (`1ab1d83`). Startup failed in `ctk_2024.Application`
  static initialization: a metadata-token resolver
  (`NWJHUofTVclPeMHA6O2/AOEn85ozL7BrGktu5AT.cs`, 14 call sites in 2 files) looks up types
  by token. Deleting or merging types shifts the tokens of later types. Renames do not.
- The commit was reverted with `dd2d4e1` and the restored build launches.
- The user chose to stop the merge and delete work. The current code is kept.
- Renaming is not started. If it is started later, it must avoid the token resolver
  and XAML handler names, and a feature-by-feature test must come first.
- Earlier cleanup (8 empty files, 9 namespace copies, `clsFunc_NamePipes.cs`) also
  shifted tokens. It was verified by launch only, so a feature test is recommended.
