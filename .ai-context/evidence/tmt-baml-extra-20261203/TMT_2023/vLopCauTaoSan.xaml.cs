using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;
using fry5tgvEWnUR6KCyP8;

namespace TMT_2023;

[DesignerGenerated]
public partial class vLopCauTaoSan : Window, IComponentConnector
{
	private vmLopCauTaoSan DcLopCauTaoSan;

	private vmHieuChinhSan DcHieuChinhSan;

	public int CurrentFunction;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	internal static vLopCauTaoSan Ol8UsVTMelnhPyqlocJ9;

	internal virtual Button btnOK
	{
		[CompilerGenerated]
		get
		{
			return _btnOK;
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
						_btnOK = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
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

	internal virtual Button btnCancel
	{
		[CompilerGenerated]
		get
		{
			return _btnCancel;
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
					_btnCancel = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
					{
						num2 = 4;
					}
				}
			}
		}
	}

	public vLopCauTaoSan()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
		{
			num = 8;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 10)
				{
					if (num2 == 990)
					{
						goto IL_004e;
					}
					goto case 2;
				}
				return;
			case 1:
				DcHieuChinhSan = vmHieuChinhSan.DcHieuChinhSan;
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
				{
					num = 6;
				}
				break;
			case 0:
				DcLopCauTaoSan = vmLopCauTaoSan.DcLopCauTaoSan;
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
				{
					num = 8;
				}
				break;
			case 2:
				{
					InitializeComponent();
					int num3 = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
					{
						num3 = 10;
					}
					num2 = num3;
					goto IL_004e;
				}
				IL_004e:
				num = num2;
				break;
			}
		}
	}

	private void u9KwwWplVx(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		mol_SYS_Type.VatLieuCauTaoSan vatLieuCauTaoSan = default;
		bool flag4 = default;
		bool flag2 = default;
		bool flag = default;
		int indSelectedVatLieu = default;
		bool flag3 = default;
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
						if (num2 != 24 && num2 == 1005)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 7:
						vatLieuCauTaoSan.VatLieu.DonVi = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A4B23 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513);
						num = 24;
						break;
					case 12:
						if (!flag4)
						{
							num3 = 16;
							continue;
						}
						goto case 6;
					case 9:
						vatLieuCauTaoSan.VatLieu.DonVi = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6A72C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num3 = 14;
						continue;
					case 16:
						return;
					case 15:
						if (flag2)
						{
							num3 = 7;
							continue;
						}
						goto case 4;
					case 5:
						if (!flag)
						{
							num3 = 4;
							continue;
						}
						goto case 17;
					case 4:
					case 14:
						DcLopCauTaoSan.VatLieu = vatLieuCauTaoSan.VatLieu;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 24;
						}
						continue;
					case 3:
						vatLieuCauTaoSan = DcHieuChinhSan.ListVatLieuCauTao[indSelectedVatLieu];
						num = 13;
						break;
					case 0:
						flag4 = CurrentFunction == 1;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 17;
						}
						continue;
					case 8:
						if (flag3)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 10;
					case 11:
						return;
					case 1:
						DcLopCauTaoSan.ListMaterial = vmMaterialManager.DcMaterialMgr.ListMaterial;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 16;
						}
						continue;
					case 2:
						DcLopCauTaoSan.ChieuDay = vatLieuCauTaoSan.ChieuDay;
						num3 = 11;
						continue;
					case 6:
						indSelectedVatLieu = DcHieuChinhSan.IndSelectedVatLieu;
						num3 = 3;
						continue;
					case 13:
						flag = XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(vatLieuCauTaoSan.VatLieu.DonVi, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
						num = 5;
						break;
					case 17:
						flag3 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(vatLieuCauTaoSan.VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 1.0;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 8;
						}
						continue;
					case 10:
						flag2 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(vatLieuCauTaoSan.VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 2.0;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 10;
						}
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

	private void CqZwonit1X(object P_0, RoutedEventArgs P_1)
	{
		int num = 5;
		bool flag3 = default;
		bool flag2 = default;
		bool flag4 = default;
		bool flag5 = default;
		int indSelectedVatLieu = default;
		mol_SYS_Type.VatLieuCauTaoSan vatLieuCauTaoSan = default;
		bool flag = default;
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
						if (num2 != 32)
						{
							if (num2 == 1013)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						goto case 11;
					case 2:
						return;
					case 19:
						return;
					case 23:
						return;
					case 25:
						return;
					case 4:
						if (!flag3)
						{
							num = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num = 32;
							}
							break;
						}
						goto case 1;
					case 14:
						if (!flag2)
						{
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
							{
								num3 = 18;
							}
							continue;
						}
						goto case 9;
					case 1:
						flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcLopCauTaoSan.ChieuDay, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 16;
						continue;
					case 21:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A2949 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513));
						num3 = 25;
						continue;
					case 18:
					case 22:
						flag2 = !XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(DcLopCauTaoSan.ChieuDay, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 26;
						}
						continue;
					case 3:
						if (!flag5)
						{
							num = 7;
							break;
						}
						goto case 6;
					case 12:
						indSelectedVatLieu = DcHieuChinhSan.IndSelectedVatLieu;
						num3 = 24;
						continue;
					case 24:
						vatLieuCauTaoSan = DcHieuChinhSan.ListVatLieuCauTao[indSelectedVatLieu];
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						DcHieuChinhSan.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoSan>();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 8;
						}
						continue;
					case 20:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num3 = 23;
						}
						continue;
					case 11:
					case 17:
						flag = CurrentFunction == 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 12;
						}
						continue;
					case 9:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA5878 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62));
						num3 = 2;
						continue;
					case 13:
						flag5 = DcHieuChinhSan.ListVatLieuCauTao == null;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 3;
						}
						continue;
					case 16:
						if (!flag4)
						{
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
							{
								num3 = 32;
							}
							continue;
						}
						goto case 21;
					case 5:
						flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcLopCauTaoSan.VatLieu.DonVi, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBCDB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 4;
						}
						continue;
					case 10:
						vatLieuCauTaoSan.VatLieu = vmMaterialManager.DcMaterialMgr.ListMaterial[DcLopCauTaoSan.IndSelectedVatLieu];
						num3 = 15;
						continue;
					case 7:
					case 8:
						DcHieuChinhSan.ListVatLieuCauTao.Add(new mol_SYS_Type.VatLieuCauTaoSan(vmMaterialManager.DcMaterialMgr.ListMaterial[DcLopCauTaoSan.IndSelectedVatLieu], DcLopCauTaoSan.ChieuDay));
						num3 = 19;
						continue;
					case 15:
						vatLieuCauTaoSan.ChieuDay = DcLopCauTaoSan.ChieuDay;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 24;
						}
						continue;
					case 0:
						if (flag)
						{
							num = 13;
							break;
						}
						goto case 12;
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

	private void Mg5wIlsPKT(object P_0, RoutedEventArgs P_1)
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
					I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
					num2 = 3;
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

	private void r3QwhWXU3X(object P_0, KeyEventArgs P_1)
	{
		int num = 3;
		bool flag = default;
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
						if (num2 != 10)
						{
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 3:
						goto end_IL_0010;
					case 1:
						break;
					case 0:
						return;
					case 2:
						return;
					}
					Mg5wIlsPKT(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
					num3 = 2;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
			num = 10;
		}
	}

	private void YrFw9PdAp2(object P_0, RoutedEventArgs P_1)
	{
	}

	static vLopCauTaoSan()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Xjx8dxTMMCvBClchLjTF()
	{
		return Ol8UsVTMelnhPyqlocJ9 == null;
	}

	internal static vLopCauTaoSan MEkHl3TMvG10kWA6n21p()
	{
		return Ol8UsVTMelnhPyqlocJ9;
	}
}
