# LAT default settings investigation

Assembly SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

- The original menu handler is frmMain.mnuDEF_DefaultValue_Click (0600162F). Extracted IL contains calls to both configuration-list parsers, constructs vConfig, accesses both lists, and calls WORK_LOG_INFO.Save. Approximate guard-dependent paths are in 0600162F.config-walk.txt; they are not observed runtime behavior.
- vConfig XAML binds ListH (ID, L, H, Fi) and ListB (ID, B, SL). The add and remove buttons call molView.AddDgvHRow, RemoveDgvHRow, AddDgvBRow and RemoveDgvBRow in their extracted bodies.
- Add methods read fields from existing rows before constructing new rows; conditions and edge cases require further resolution.
- The installation contains Config/KCS LAT/Work_Log_v2.txt. Association of individual serialized fields, cancellation and persisted state need verification before implementation.
- Main window and settings are not implemented or connected in HA_LAT yet. No build performed.

## Serialization evidence

A Windows Sandbox instance probe invoked WORK_LOG_INFO.Get_to_String (06001583) with synthetic instance fields. The result is output-lat-serializer-probe/instance-result.txt; progress.txt shows constructor and method completion. Metadata field order identifies synthetic FIELD12 as Config_Limit_B_for_SecType_BarNum and FIELD13 as Config_Limit_L_for_H_BarFi. Both appear at positions 12 and 13 in the 19-field dollar-separated serializer output. This result is for the recorded binary and synthetic sample only.

The installed LAT Work_Log_v2.txt also has 19 fields. Position 12 contains 0#1^150#2^250#3^400#4; position 13 contains 0#70#8^1200#140#10^2000#210#12. The latter corresponds to the supplied screenshot rows. Separators and the full parsing semantics still require direct decoding; boundary lookup, empty rows, cancellation and save failure behavior remain unverified.

The metadata-based field dictionary is in kcs-denoise/DENOISECALLS.md, LAT settings field dictionary. Sandbox cleanup verified after the probe. No source implementation or build was performed.


## Editing restrictions

Recovered vConfig.DGV_BeginningEdit (060015E2) calls row GetIndex, column get_DisplayIndex and set_Cancel. The same-build guard snapshot and isolated decoder results in output-lat-default-edit-names-retry2-20261201 identify dgvH and dgvB. The guarded paths cancel editing of dgvH first row at display column 1, and dgvB first row. The source now connects these restrictions; save and delete remain disabled pending branch resolution. No build or CAD test.


## Delete and completion continuation

In the extracted 060015E0 body, btnOK_Click sets Window.DialogResult to true. The calling handler 0600162F contains the save operation; its ordering and branching remain subject to verification. The deletion lambdas 060015C0 and 060015C2 test row ID greater than one, and 060015C1 and 060015C3 return row ID for sorting. The removal helper also enumerates DataGrid.SelectedItems. Those facts alone do not establish the entire delete sequence or persistence semantics. No source change or build in this continuation.


## Single-row deletion source integration

Extracted 060015B7 and 060015B8 filter selected rows to IDs above 1, order by ID, remove selected entries, update later row IDs and adjust selection. The source now connects the one-selected-row case for both grids. Multiple selected rows remain unimplemented pending proof of the original gap branch. Completion and persistence remain disabled. The changes have not been built or tested in CAD.
