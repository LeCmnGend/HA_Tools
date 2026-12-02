using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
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
public class vLopCauTaoTuong : Window, IComponentConnector
{
	private vmLopCauTaoTuong DcLopCauTaoTuong;

	private vmHieuChinhTuong DcHieuChinhTuong;

	public int CurrentFunction;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	[CompilerGenerated]
	private Button _btnOK;

	[AccessedThroughProperty("btnCancel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _btnCancel;

	private bool _contentLoaded;

	internal static vLopCauTaoTuong XUJd1vTMgxh51BkmZPV1;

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
					_btnOK = value;
					num2 = 1;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
					{
						num2 = 0;
					}
				}
			}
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
					_btnCancel = value;
					num2 = 0;
					if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	public vLopCauTaoTuong()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base..ctor();
		int num = 1;
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 10)
				{
					if (num3 != 990)
					{
						break;
					}
					goto IL_0039;
				}
				return;
			case 1:
				DcLopCauTaoTuong = vmLopCauTaoTuong.DcLopCauTaoTuong;
				num = 2;
				continue;
			case 0:
			{
				InitializeComponent();
				int num2 = 10;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
				{
					num2 = 3;
				}
				num3 = num2;
				goto IL_0039;
			}
			case 2:
				break;
				IL_0039:
				num = num3;
				continue;
			}
			DcHieuChinhTuong = vmHieuChinhTuong.DcHieuChinhTuong;
			num = 0;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
			{
				num = 5;
			}
		}
	}

	private void FmwwjQhPvb(object P_0, RoutedEventArgs P_1)
	{
		int num = 11;
		bool flag3 = default;
		mol_SYS_Type.VatLieuCauTaoTuong vatLieuCauTaoTuong = default;
		bool flag4 = default;
		bool flag = default;
		bool flag2 = default;
		int indSelectedVatLieu = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_0010:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 4:
						goto end_IL_0014;
					case 13:
						if (flag3)
						{
							num3 = 9;
							continue;
						}
						goto IL_00f2;
					case 8:
						flag3 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(vatLieuCauTaoTuong.VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 2.0;
						num3 = 13;
						continue;
					case 1:
					case 7:
						goto IL_00f2;
					case 9:
						vatLieuCauTaoTuong.VatLieu.DonVi = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1341642775 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54);
						num3 = 7;
						continue;
					case 2:
						DcLopCauTaoTuong.ChieuDay = vatLieuCauTaoTuong.ChieuDay;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 4;
						}
						continue;
					case 15:
						if (flag4)
						{
							num3 = 2;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto IL_00f2;
					case 14:
						vatLieuCauTaoTuong.VatLieu.DonVi = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B7D22 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						return;
					case 16:
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						goto IL_029b;
					case 0:
						flag2 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(vatLieuCauTaoTuong.VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 1.0;
						num3 = 3;
						continue;
					case 3:
						if (flag2)
						{
							num3 = 14;
							continue;
						}
						goto case 8;
					case 12:
						return;
					case 10:
						flag = CurrentFunction == 1;
						num3 = 16;
						continue;
					case 11:
						DcLopCauTaoTuong.ListMaterial = vmMaterialManager.DcMaterialMgr.ListMaterial;
						num3 = 10;
						continue;
					case 6:
						goto IL_029b;
					}
					switch (num2)
					{
					case 1004:
						break;
					default:
						return;
					case 23:
						vatLieuCauTaoTuong = DcHieuChinhTuong.ListVatLieuCauTao[indSelectedVatLieu];
						num3 = 4;
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				flag4 = XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(vatLieuCauTaoTuong.VatLieu.DonVi, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
				num = 15;
				break;
				IL_00f2:
				DcLopCauTaoTuong.VatLieu = vatLieuCauTaoTuong.VatLieu;
				num = 2;
				break;
				IL_029b:
				indSelectedVatLieu = DcHieuChinhTuong.IndSelectedVatLieu;
				num = 23;
				break;
			}
		}
	}

	private void iNjw5mQwxs(object P_0, KeyEventArgs P_1)
	{
		int num = 2;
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
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 0:
						return;
					case 1:
						if (!flag)
						{
							num3 = 8;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 3:
						break;
					case 2:
						flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 1;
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
			xaOwHZAcV6(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
			num = 0;
			if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
			{
				num = 10;
			}
		}
	}

	private void xaOwHZAcV6(object P_0, RoutedEventArgs P_1)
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
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 0;
				if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
				{
					num2 = 6;
				}
			}
		}
	}

	private void OxtwN5v31W(object P_0, RoutedEventArgs P_1)
	{
		int num = 15;
		mol_SYS_Type.VatLieuCauTaoTuong vatLieuCauTaoTuong = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		int indSelectedVatLieu = default;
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
						if (num2 != 30)
						{
							if (num2 == 1011)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						vatLieuCauTaoTuong.ChieuDay = DcLopCauTaoTuong.ChieuDay;
						num = 16;
						break;
					case 17:
						vatLieuCauTaoTuong.VatLieu = vmMaterialManager.DcMaterialMgr.ListMaterial[DcLopCauTaoTuong.IndSelectedVatLieu];
						num = 30;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num = 8;
						}
						break;
					case 0:
						return;
					case 7:
						return;
					case 11:
						return;
					case 18:
						return;
					case 13:
						flag3 = !XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(DcLopCauTaoTuong.ChieuDay, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
						num3 = 13;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						if (flag4)
						{
							num3 = 22;
							continue;
						}
						goto case 1;
					case 12:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137134E ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b));
						num3 = 25;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 18;
						}
						continue;
					case 1:
						DcHieuChinhTuong.ListVatLieuCauTao.Add(new mol_SYS_Type.VatLieuCauTaoTuong(vmMaterialManager.DcMaterialMgr.ListMaterial[DcLopCauTaoTuong.IndSelectedVatLieu], DcLopCauTaoTuong.ChieuDay));
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 11;
						}
						continue;
					case 20:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B3B95 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54));
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 30;
						}
						continue;
					case 2:
						if (!flag5)
						{
							num3 = 6;
							continue;
						}
						goto case 19;
					case 14:
						if (flag2)
						{
							num3 = 21;
							continue;
						}
						goto case 3;
					case 10:
						vatLieuCauTaoTuong = DcHieuChinhTuong.ListVatLieuCauTao[indSelectedVatLieu];
						num = 17;
						break;
					case 4:
						if (!flag3)
						{
							num3 = 8;
							continue;
						}
						goto case 20;
					case 15:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcLopCauTaoTuong.VatLieu.DonVi, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855A442 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 14;
						continue;
					case 22:
						DcHieuChinhTuong.ListVatLieuCauTao = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoTuong>();
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
					case 9:
						indSelectedVatLieu = DcHieuChinhTuong.IndSelectedVatLieu;
						num3 = 10;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 5;
						}
						continue;
					case 23:
						if (flag)
						{
							num3 = 0;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 13;
					case 3:
					case 8:
						flag5 = CurrentFunction == 0;
						num3 = 2;
						continue;
					case 21:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcLopCauTaoTuong.ChieuDay, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 23;
						continue;
					case 19:
						flag4 = DcHieuChinhTuong.ListVatLieuCauTao == null;
						num3 = 5;
						continue;
					case 16:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 7;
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

	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[DebuggerNonUserCode]
	public void InitializeComponent()
	{
		int num = 5;
		bool contentLoaded = default;
		Uri uri = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (contentLoaded)
						{
							num3 = 4;
							continue;
						}
						goto case 1;
					case 2:
						z25Cu8TTjBFxXJEuYfrF.DwUTAOlWLtI(this, uri, z25Cu8TTjBFxXJEuYfrF.ESLTT55XwxX);
						num3 = 3;
						continue;
					case 5:
						contentLoaded = _contentLoaded;
						num = 12;
						break;
					case 4:
						return;
					case 0:
						uri = new Uri(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870F3A2 ^ <Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), UriKind.Relative);
						num = 2;
						break;
					case 3:
						return;
					case 1:
						_contentLoaded = true;
						num3 = 0;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 1;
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

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 6;
		bool flag2 = default;
		bool flag = default;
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
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						return;
					case 0:
					case 16:
						flag2 = connectionId == 3;
						num3 = 12;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 2;
						}
						continue;
					case 13:
						return;
					case 6:
						flag = connectionId == 1;
						num3 = 5;
						continue;
					case 4:
						JemUE9To1ZIHaSSDVrkK.DwUTAOlWLtI((vLopCauTaoTuong)target, iNjw5mQwxs, JemUE9To1ZIHaSSDVrkK.m49ToZFvwXs);
						num3 = 9;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 3;
						}
						continue;
					case 14:
						btnCancel = (Button)target;
						num3 = 9;
						continue;
					case 8:
						return;
					case 1:
						if (!flag3)
						{
							num3 = 23;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 10;
					case 10:
						btnOK = (Button)target;
						num3 = 4;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num3 = 17;
						}
						continue;
					case 3:
						break;
					case 17:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnOK, OxtwN5v31W, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 8;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 19;
						}
						continue;
					case 11:
						flag3 = connectionId == 2;
						num3 = 1;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 0;
						}
						continue;
					case 9:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(btnCancel, xaOwHZAcV6, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 13;
						continue;
					case 7:
					case 12:
						_contentLoaded = true;
						num3 = 15;
						if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						if (!flag2)
						{
							num3 = 11;
							if (<Module>{58156833-f065-4a3e-b088-76dd2732e10a}.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 14;
					case 15:
						return;
					case 5:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto case 11;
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
			pSrECdTohW3RJXSkT3wF.DwUTAOlWLtI((vLopCauTaoTuong)target, FmwwjQhPvb, pSrECdTohW3RJXSkT3wF.erxTo9J3cLx);
			num = 24;
		}
	}

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static vLopCauTaoTuong()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool dlouGETMdSEhF0hc9Xou()
	{
		return XUJd1vTMgxh51BkmZPV1 == null;
	}

	internal static vLopCauTaoTuong QJtEKGTM85YvoTkVJ70s()
	{
		return XUJd1vTMgxh51BkmZPV1;
	}
}
