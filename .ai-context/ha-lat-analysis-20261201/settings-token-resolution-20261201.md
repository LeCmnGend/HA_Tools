# LAT settings metadata resolution

Assembly SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

Static metadata read using Python dnfile; names identify members, not execution.

- 2B0000EB First; 2B0000EC Last; 2B0000ED Where; 2B0000EE OrderBy; 2B0000EF ToList.
- 2B0000F0 Last; 2B0000F1 First; 2B0000F2 Where; 2B0000F3 OrderBy; 2B0000F4 ToList.
- 0A00050A and 0A00051C Remove; 0A00050E and 0A000517 get_Count; 0A000511 and 0A000515 IndexOf.
- 060015B9 and 060015BA static IL read the last row, add one to ID, copy the other fields, construct and add a row. Exact behavior depends on reaching these sites and normal execution.
- Deletion uses filtering, ordering, removal and ID updates. Predicate targets, selection conditions, all paths and exception behavior remain unresolved.
- Save and cancel behavior of the calling form are not established by the metadata.
