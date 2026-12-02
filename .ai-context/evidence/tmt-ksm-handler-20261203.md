# TMT KSM handler static evidence

Source: `tmt-baml-extra-20261203/TMT_2023/frmMain.xaml.cs` and `O4KPwArFXmnNIXVwZN/WUIfqhiamfm7sHk9jF.cs`.

- The original `butSend_To_KSM` click is wired to an obfuscated handler.
- The handler builds two opaque strings, sets `TMT_To_KSM`, uses `bySingleString`, and calls `api.Send_Data` with target app `KSG`.
- Static enum values are present: `TMT_To_KSM = 102403` and `KSG = 20091`.
- Static builder evidence shows one payload serializes slab records from `vmMain.DcMain.ListSlab`, including slab labels, layer standard-load sums, and load ids 3 and 5; the second serializes wall records with brick-wall types and wall-layer data.
- Shared serializer evidence confirms the payload is a list of JSON strings joined by a supplied delimiter; the receiver splits the same delimiter back into strings. The actual delimiter constants passed by TMT remain obfuscated.
- The delimiter arguments are resolved through the obfuscated `DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe` string resolver; static source does not expose their values.
- Static follow-up traced that resolver to an encrypted embedded string table named `u08qPTTCFLebgNQwe2.QmnoxQwxiLWWgDxiWD`; the plaintext delimiter values remain unresolved. Shared de4dot guidance requires an audit VM, so no local deobfuscation or runtime execution was used.
- The string builders and the receiving protocol are not recoverable from current static evidence.
- REA CLI resolver capture `tmt-ksm-resolver-members-20261204.json` (evidence id `ev_2e83be932d2bec17496cc3bc0692d35bd3fe917f21c350a5be66cb0554d5fc18`) matched the resolver type exactly and reports complete user-string coverage, but no plaintext delimiter literals. The remaining values are produced from the encrypted embedded table.
- TTHT keeps the KSM button as a disabled visual placeholder. No protocol or payload is invented.
