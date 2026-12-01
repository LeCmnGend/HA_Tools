# LAT element-type source investigation

Target SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

Original molSYS_VAR declares IDs: lintel 1, canopy 1 = 2, canopy 2 = 3, wall tie = 4. Show_Data 06001637 maps these IDs to radio controls; Set_Form 0600163A controls visibility and labels. The Set_Form static walk is approximate; 0600163A.type-walk.txt and 0600163A.il.txt preserve evidence.

The string probe in output-lat-type-strings3/session.txt returned three image paths and labels T (mm), Anfa (degree). The tool reported unresolved Sandbox state at exit because another VM was visible; hcsdiag and tasklist were later checked and showed no running WindowsSandbox or related processes. The extracted string values are recorded observations; no full form execution was observed.

Source creates a modeless placeholder main window, tracks IDs, and changes field visibility and images. Drawing, configuration and persistence are not implemented. No build or runtime UI test was performed.
