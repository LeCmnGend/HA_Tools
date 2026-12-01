# LAT help flow

Assembly SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

- The main window help menu uses connection IDs 6 and 7 in the recovered BAML. The C# declaring type contains mnuHELP_HTU_Click and mnuHELP_About_Click; event connector mapping remains to be verified.
- Extracted method 0600162D checks SYS_File_Help using a proxy mapped to File.Exists, then conditionally calls a proxy mapped to Process.Start. If the path is not found, the IL returns. The file path is composed from the application path and an encrypted string; the exact name is unresolved. A field read probe returned RESOLVE_EXCEPTION.
- Extracted method 0600162E includes license-info loading, Get_LisenceInfo and WPF_Show_About_Dialog calls. Event execution and dialog contents are not observed.
- The installed folders searched contain no positively identified LAT help PDF. A similarly named KSS PDF is not evidence of LAT documentation.
- No UI port or build was performed.
