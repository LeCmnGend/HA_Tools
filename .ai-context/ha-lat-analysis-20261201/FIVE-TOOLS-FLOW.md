# LAT five tool flows

Assembly SHA-256: 712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6.

Five button handlers (06001630-06001634) use lock document, SetFocusToDwgView and SendStringToExecute. The string indices were calculated using the prior same-build guard snapshot; the target string decoder was called in Windows Sandbox. The observed strings were latxoatext, latdoiberongb, latdoichieudailadd, latdoigocanfa and KCS_ThongKeLanhTo. See output-lat-tools-strings-02/session.txt. This demonstrates the sampled string values, not all possible guard states.

The corresponding handlers dispatch commands with suffix 1 in HA_LAT. Their command methods remain pending and do not implement the original CAD operations.

Protected bodies of five handlers, five command methods and related helper methods were extracted to output-lat-five-tools-20261201. Static metadata identifies selection helper, XData reading and writing, transaction commit, object erase, editing and statistics producer calls. Branch order, valid CAD entities, complete XData schema, filtering, transaction failures, statistics export and all five end-to-end operations remain unverified. No equivalence claim is made.
