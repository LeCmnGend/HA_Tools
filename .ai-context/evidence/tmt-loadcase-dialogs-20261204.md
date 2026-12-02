# TMT load-case dialog static evidence

Source: `tmt-baml-extra-20261203/TMT_2023/vChonLoaiTaiTrong.xaml`, `vChonLoaiTaiTrong.xaml.cs`, `vHieuChinhLoadCase.xaml`, `vHieuChinhLoadCase.xaml.cs`, `vHieuChinhGroupLoadCase.xaml`, `vHieuChinhGroupLoadCase.xaml.cs`, and matching view-model classes.

REA CLI evidence: `tmt-loadcase-members-20261204.json`, evidence id `ev_9eaa0f9509a51194474feb5cc63a7b6d3f821042b1a7c02649f187b00ecdb3e1`, selected exact types matched 3/3. The static view reports 62 methods, 387 call edges, and complete user-string coverage for the selected view types; the assembly metadata remains partial.

- `vChonLoaiTaiTrong`: 350 x 220, fixed single-border window. Three radio choices map to enum ids 0, 1, and 2: regular, temporary long-term, temporary short-term. `IDSelected` changes in the radio setters and is consumed when creating a load group.
- `vHieuChinhLoadCase`: 350 x 220, fixed single-border window. Fields are `Name`, `ListLoadType`/`IndSelectedLoadType`, and `HSDoTinCay`. New records append `LoadCase(Name, LoaiTaiTrong, HSDoTinCay)`; edit records update those three fields. Duplicate names are rejected.
- `vHieuChinhGroupLoadCase`: 350 x 380, fixed single-border window. It has `Name`, an all-load list, a selected-load list, and four transfer buttons. New records append `GroupLoadCase(Name, selected group enum, selected load cases)`; edit records replace the selected group name and load-case collection. Empty names, empty selection, and duplicate names are rejected.
- Group initialization excludes load cases already assigned to another group of the selected type, while retaining the current group selection during edit.
- Extracted `frmMain` invokes these dialogs through the original MVVM singletons and `CurrentFunction` values. TTHT has no corresponding entry point or compatible persisted load-case model in its current MainWindow flow. The dialogs are therefore resolved in the evidence map but remain intentionally unported UI surfaces.
