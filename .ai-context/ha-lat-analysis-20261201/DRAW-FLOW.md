# LAT drawing flow evidence

DSG SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

Protected IL was extracted for the draw button, three commands, geometry and input functions. Decoded strings in output-lat-draw-dispatch-20261201/session.txt are KCS_VeLanhToEx, KCS_VeLanhToEx2, KCS_VeLanhToEx3. The known guard snapshot and static dispatch identify two points, block and line respectively; this is guard-dependent, not an observed end-to-end drawing.

060015CA has Get_Point, Get_Point_with_BasePoint and Draw_Lanh_To sites. 060015CB has Get_Selection_Block and Draw_Lanh_To sites. 060015CC has Get_Selection_Line and Draw_Lanh_To sites. Draw_Lanh_To references section classification, reinforcement values and Add_PLine_with_XData; these call sites alone do not establish full geometry, transaction or XData semantics.

Source now dispatches each mode to its suffix-1 alias. All three aliases still report pending. Get_Data, validation, settings transfer, geometry, XData and CAD runtime behavior remain open. No build.

2026-12-01 continuation: static trace of 06001638 maps the main-window fields to WORK_LOG_INFO. The two-point command 060015CA gets P1 and P2, then calls Draw_Lanh_To with Type_ID, B, L1 and T. Prompt values were decoded in output-lat-draw-two-points-prompts-24-2-20261201; helper 06003DD2 uses GetPoint with UseBasePoint. The geometry trace output-lat-draw-flow-20261201/0600153F.symbolic-coordinates-20261201.txt shows an axis with optional Lke extension. These are bounded observations, not an end-to-end CAD execution. The layer field 04001A89 is null immediately after protector initialization; 06003035 KCS_STYLE_DEFAULT sets it to KCS_LANH_TO in output-lat-default-layer-initialize-20261201. Customized active layer initialization remains unresolved. Source captures the window fields and two points, and computes candidate axis endpoints; it does not create CAD entities. No build.

The layer writer scan points to clsKCS_Config. Static trace 06003024 reads a first line from File_KCS_Config and calls KCS_Config_Set_from_String. Isolated field probe output-lat-config-file-field-20261201 resolved the file path; inspection of the current file found SYS_L_LANH_TO=KCS_LANH_TO. The application may use a previously loaded or customized configuration; live state was not inspected.
