# LAT removal call-site metadata

Assembly SHA-256: `712912670da35926048d2f4246398f44dd9c94b0d802b309147b27d6419086b6`. Names and parent types are metadata facts, not execution proof. B7 uses cSTR_ConfigH; B8 uses cSTR_ConfigB. The invalid token at IL_0002 follows an unconditional entry branch.

## 060015B7

| Offset | Token | Resolution |
| --- | --- | --- |
| `IL_0002` | `517AF65A` | Invalid metadata token; skipped by entry branch |
| `IL_00CE` | `0A000507` | System.Collections.Generic.List::GetEnumerator |
| `IL_0143` | `0A000508` | System.Collections.Generic.List.Enumerator::MoveNext |
| `IL_017C` | `0A000509` | System.Collections.Generic.List.Enumerator::get_Current |
| `IL_01AE` | `0A00050A` | System.Collections.ObjectModel.Collection::Remove |
| `IL_01DA` | `0A000119` | System.IDisposable::Dispose |
| `IL_02E6` | `0A00050B` | System.Collections.Generic.List::Add |
| `IL_0428` | `0A00050C` | System.Collections.ObjectModel.Collection::GetEnumerator |
| `IL_054D` | `0A00050D` | System.Collections.Generic.IEnumerator::get_Current |
| `IL_064F` | `0A00050E` | System.Collections.Generic.List::get_Count |
| `IL_06C2` | `0A00050F` | System.Collections.Generic.List::.ctor |
| `IL_06E0` | `0A000510` | System.Collections.Generic.List::get_Item |
| `IL_06E5` | `0A000511` | System.Collections.ObjectModel.Collection::IndexOf |
| `IL_06FA` | `2B0000EB` | System.Linq.Enumerable::First |
| `IL_0727` | `0A00050E` | System.Collections.Generic.List::get_Count |
| `IL_076B` | `2B0000EC` | System.Linq.Enumerable::Last |
| `IL_0787` | `0A000510` | System.Collections.Generic.List::get_Item |
| `IL_0795` | `0A000510` | System.Collections.Generic.List::get_Item |
| `IL_07B1` | `0A00050E` | System.Collections.Generic.List::get_Count |
| `IL_0800` | `0A000512` | System.Func::.ctor |
| `IL_080B` | `2B0000ED` | System.Linq.Enumerable::Where |
| `IL_082F` | `0A000513` | System.Func::.ctor |
| `IL_083A` | `2B0000EE` | System.Linq.Enumerable::OrderBy |
| `IL_083F` | `2B0000EF` | System.Linq.Enumerable::ToList |

## 060015B8

| Offset | Token | Resolution |
| --- | --- | --- |
| `IL_0002` | `5B04D245` | Invalid metadata token; skipped by entry branch |
| `IL_00B2` | `0A000514` | System.Collections.Generic.List::get_Item |
| `IL_00B7` | `0A000515` | System.Collections.ObjectModel.Collection::IndexOf |
| `IL_0106` | `0A000516` | System.Collections.Generic.List::.ctor |
| `IL_012E` | `0A000517` | System.Collections.Generic.List::get_Count |
| `IL_01DD` | `0A000518` | System.Collections.Generic.List::Add |
| `IL_034F` | `2B0000F0` | System.Linq.Enumerable::Last |
| `IL_0367` | `0A000517` | System.Collections.Generic.List::get_Count |
| `IL_03ED` | `0A000517` | System.Collections.Generic.List::get_Count |
| `IL_0447` | `0A000519` | System.Collections.ObjectModel.Collection::GetEnumerator |
| `IL_04C5` | `0A00051A` | System.Collections.Generic.IEnumerator::get_Current |
| `IL_0671` | `0A00051B` | System.Collections.Generic.List::GetEnumerator |
| `IL_06E9` | `0A00051C` | System.Collections.ObjectModel.Collection::Remove |
| `IL_0710` | `0A00051D` | System.Collections.Generic.List.Enumerator::get_Current |
| `IL_0739` | `0A00051E` | System.Collections.Generic.List.Enumerator::MoveNext |
| `IL_077D` | `0A000119` | System.IDisposable::Dispose |
| `IL_0801` | `0A000514` | System.Collections.Generic.List::get_Item |
| `IL_080F` | `0A000514` | System.Collections.Generic.List::get_Item |
| `IL_0842` | `2B0000F1` | System.Linq.Enumerable::First |
| `IL_087E` | `0A00051F` | System.Func::.ctor |
| `IL_0889` | `2B0000F2` | System.Linq.Enumerable::Where |
| `IL_08AD` | `0A000520` | System.Func::.ctor |
| `IL_08B8` | `2B0000F3` | System.Linq.Enumerable::OrderBy |
| `IL_08BD` | `2B0000F4` | System.Linq.Enumerable::ToList |

