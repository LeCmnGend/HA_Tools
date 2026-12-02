using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using kcs_common_wpf;
using oTVDVuDM29sPpDxnxfn;

namespace kcs_assistant;

[DesignerGenerated]
public partial class vSetting_Folder : Window, IComponentConnector
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border _borMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	[CompilerGenerated]
	private TextBlock _lblForm_Title;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lstFolderList")]
	[CompilerGenerated]
	private ListView _lstFolderList;

	internal static vSetting_Folder B6LvOBwmsnirFKs3NAGE;

	internal virtual Border borMain
	{
		[CompilerGenerated]
		get
		{
			return _borMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0021;
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_0035;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0035;
					IL_0035:
					_borMain = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return _lblForm_Title;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						_lblForm_Title = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual ListView lstFolderList
	{
		[CompilerGenerated]
		get
		{
			return _lstFolderList;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						_lstFolderList = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public vSetting_Folder()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 3;
		int num6 = default;
		List<string>.Enumerator enumerator = default;
		int num3 = default;
		bool flag = default;
		string current = default;
		int num5 = default;
		while (true)
		{
			switch (num)
			{
			default:
				switch (num6)
				{
				case 991:
					break;
				default:
					return;
				case 11:
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
					{
						num = 8;
					}
					goto end_IL_003e;
				}
				goto IL_003a;
			case 3:
				InitializeComponent();
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
				{
					num = 1;
				}
				break;
			case 2:
				return;
			case 1:
				MainViewModel.vmMain.folder_list.Clear();
				num6 = 11;
				goto IL_003a;
			case 0:
				{
					try
					{
						enumerator = wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.ToList().GetEnumerator();
						int num2 = 3;
						while (true)
						{
							switch (num2)
							{
							case 0:
								return;
							default:
								if (num3 != 12)
								{
									if (num3 == 992)
									{
										goto IL_0104;
									}
									goto case 1;
								}
								if (!flag)
								{
									num2 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
									{
										num2 = 0;
									}
									break;
								}
								goto case 2;
							case 1:
							case 3:
								flag = enumerator.MoveNext();
								num3 = 12;
								goto IL_0104;
							case 4:
								MainViewModel.vmMain.folder_list.Add(current);
								num2 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num2 = 9;
								}
								break;
							case 2:
								{
									current = enumerator.Current;
									num2 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
									{
										num2 = 4;
									}
									break;
								}
								IL_0104:
								num2 = num3;
								break;
							}
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num4 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num4 = 0;
						}
						while (true)
						{
							switch (num4)
							{
							default:
								if (num5 == 988)
								{
									num4 = num5;
									continue;
								}
								break;
							case 0:
								break;
							}
							break;
						}
					}
				}
				IL_003a:
				num = num6;
				break;
				end_IL_003e:
				break;
			}
		}
	}

	private void UYnDlf0YNT(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 1;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			do
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 == 9)
						{
							return;
						}
						goto end_IL_0014;
					case 2:
						break;
					case 1:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (!flag)
						{
							return;
						}
						num3 = 2;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			while (num2 == 990);
			LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
			{
				num = 6;
			}
		}
	}

	private void LFMDWEfG18(object P_0, RoutedEventArgs P_1)
	{
		int num = 10;
		string select_Path = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						MainViewModel.vmMain.folder_list.Add(select_Path);
						num3 = 6;
						continue;
					case 9:
						if (select_Path != null)
						{
							num3 = 5;
							continue;
						}
						num4 = 1;
						goto IL_01c2;
					case 0:
						wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.Add(select_Path);
						num = 18;
						break;
					case 1:
					case 3:
						flag2 = wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.Contains(select_Path);
						num = 7;
						break;
					case 7:
						if (flag2)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 0;
					case 8:
						kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B7F4C0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30));
						num3 = 4;
						continue;
					case 10:
						select_Path = kcs_common.clsFunc.Get_Select_Path();
						num3 = 9;
						continue;
					case 4:
						return;
					case 2:
						return;
					case 6:
						return;
					case 11:
						if (flag)
						{
							return;
						}
						num3 = 3;
						continue;
					case 5:
						{
							num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(select_Path, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
							goto IL_01c2;
						}
						IL_01c2:
						flag = (byte)num4 != 0;
						num3 = 11;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	private void XYYDPXUqcn(object P_0, RoutedEventArgs P_1)
	{
		int num = 5;
		bool flag2 = default;
		bool flag = default;
		object obj = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						if (!flag2)
						{
							num3 = 9;
							continue;
						}
						return;
					case 7:
						if (flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
							{
								num3 = 16;
							}
							continue;
						}
						break;
					case 8:
					case 9:
						MainViewModel.vmMain.folder_list.Remove(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
						num3 = 3;
						continue;
					case 5:
						obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(NPna23TVa6fa4F07KVtc.DwUTAOlWLtI(lstFolderList, NPna23TVa6fa4F07KVtc.TWuTVeiLlkm), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						return;
					case 1:
						return;
					case 6:
						return;
					case 4:
						flag = obj == null;
						num3 = 7;
						continue;
					case 3:
						wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.Remove(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
						num3 = 6;
						continue;
					case 2:
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag2 = kcs_common_wpf.clsFunc.WPF_MsgBox_Confirm(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6E5875 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106)) == kcs_common_wpf.clsFunc.ENUM_Dialog_Result.Cancel;
			num = 16;
		}
	}

	private void HJHDSJwVO1(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 2;
				case 0:
					return;
				case 2:
					wcXB00DeQr4uDFtl3JC.SYS_Program_Config.Save();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
					{
						num2 = 1;
					}
					break;
				case 1:
					OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
					{
						num2 = 5;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void ngnDz7OFfg(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0021;
				case 1:
					break;
				case 0:
					return;
				}
				goto IL_0034;
				IL_0021:
				if (num == 989)
				{
					break;
				}
				goto IL_0034;
				IL_0034:
				Helper_Func.Process_GoLink(wcXB00DeQr4uDFtl3JC.SYS_Link_Help);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
				{
					num2 = 3;
				}
			}
		}
	}

	static vSetting_Folder()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool SU12vNwmaNfkG0RpXS9f()
	{
		return B6LvOBwmsnirFKs3NAGE == null;
	}

	internal static vSetting_Folder fw9YCvwmef7m8JCWx64Y()
	{
		return B6LvOBwmsnirFKs3NAGE;
	}
}
