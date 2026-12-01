# LAT five tool flows

Assembly SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

Five button handlers (06001630-06001634) use lock document, SetFocusToDwgView and SendStringToExecute. The string indices were calculated using the prior same-build guard snapshot; the target string decoder was called in Windows Sandbox. The observed strings were latxoatext, latdoiberongb, latdoichieudailadd, latdoigocanfa and KCS_ThongKeLanhTo. See output-lat-tools-strings-02/session.txt. This demonstrates the sampled string values, not all possible guard states.

The corresponding handlers dispatch commands with suffix 1 in HA_LAT. Their command methods remain pending and do not implement the original CAD operations.

Protected bodies of five handlers, five command methods and related helper methods were extracted to output-lat-five-tools-20261201. Static metadata identifies selection helper, XData reading and writing, transaction commit, object erase, editing and statistics producer calls. Branch order, valid CAD entities, complete XData schema, filtering, transaction failures, statistics export and all five end-to-end operations remain unverified. No equivalence claim is made.


## CTK Lisp dispatch, 2026-12-01

The extracted DSG 060015CD body calls 06002AF7 (clsCTK.File_Thong_Ke_Export) at IL_04D6. At IL_04FE through IL_059D it builds five strings and calls AutoCAD Document.SendStringToExecute through proxy 04008459. Using the same-build guard snapshot in the shared dictionary, the three decoder indices are 28876, 3210 and 14268. The isolated decoder probe output-lat-ctk-dispatch-retry-20261201/session.txt returned respectively `Import_CTK `, `,` and a space; the other two strings are the selected point X and Y. This supports a command string `Import_CTK <X>,<Y> ` under that snapshot. Exact branch reachability and CAD end-to-end execution remain unverified. The first probe failed due to an incomplete type namespace and is retained in output-lat-ctk-dispatch-20261201. The shared dictionary already records direct CTK call sites.
