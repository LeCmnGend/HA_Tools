using System.Collections.Generic;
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
public partial class vHieuChinhLoadCase : Window, IComponentConnector
{
	private vmHieuChinhLoadCase DcHieuChinhLoadCase;

	public int CurrentFunction;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtName")]
	[CompilerGenerated]
	private TextBox _txtName;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnOK")]
	private Button _btnOK;

	[CompilerGenerated]
	[AccessedThroughProperty("btnCancel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button _btnCancel;

	internal static vHieuChinhLoadCase C8ZKJdTMrDcmUoY236lj;

	internal virtual TextBox txtName
	{
		[CompilerGenerated]
		get
		{
			return _txtName;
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
					case 0:
						return;
					case 1:
						_txtName = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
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
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public vHieuChinhLoadCase()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
		{
			num = 1;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 == 990)
				{
					num = num2;
					continue;
				}
				break;
			case 0:
				InitializeComponent();
				num = 2;
				continue;
			case 1:
				break;
			case 2:
				return;
			}
			DcHieuChinhLoadCase = vmHieuChinhLoadCase.DcHieuChinhLoadCase;
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
			{
				num = 0;
			}
		}
	}

	private void vylT46FtCJ(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		mol_SYS_Type.LoadCase loadCase = default;
		int indSelectedLoadCase = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						loadCase = vmMain.DcMain.ListLoadCase[indSelectedLoadCase];
						num = 6;
						break;
					case 2:
						flag = CurrentFunction == 1;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 14;
						}
						continue;
					case 4:
						indSelectedLoadCase = vmMain.DcMain.IndSelectedLoadCase;
						num = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
						{
							num = 2;
						}
						break;
					case 6:
						DcHieuChinhLoadCase.Name = loadCase.Name;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 7;
						}
						continue;
					case 3:
						return;
					case 5:
						return;
					case 0:
						DcHieuChinhLoadCase.HSDoTinCay = loadCase.HSDoTinCay;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						DcHieuChinhLoadCase.IndSelectedLoadType = (int)loadCase.Type;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						goto case 4;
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

	private void z4nT7PnTKw(object P_0, KeyEventArgs P_1)
	{
		int num = 3;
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
						if (num2 != 10)
						{
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 0;
					case 0:
						zmgTiXrHYA(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P_1);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						return;
					case 3:
						break;
					case 1:
						return;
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
			while (num2 == 991);
			flag = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape;
			num = 10;
		}
	}

	private void XmhTyyYRAM(object P_0, RoutedEventArgs P_1)
	{
		int num = 21;
		IEnumerator<mol_SYS_Type.LoadCase> enumerator = default;
		int num5 = default;
		bool flag4 = default;
		mol_SYS_Type.LoadCase current = default;
		bool flag5 = default;
		int num7 = default;
		mol_SYS_Type.LoadCase loadCase = default;
		bool flag3 = default;
		bool flag2 = default;
		int indSelectedLoadCase = default;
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
						if (num2 != 29)
						{
							if (num2 == 1010)
							{
								goto end_IL_0014;
							}
							goto case 16;
						}
						try
						{
							enumerator = vmMain.DcMain.ListLoadCase.GetEnumerator();
							int num4 = 7;
							while (true)
							{
								switch (num4)
								{
								case 5:
									return;
								default:
									if (num5 != 17)
									{
										if (num5 == 997)
										{
											goto IL_0305;
										}
										goto case 3;
									}
									flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(current.Name, DcHieuChinhLoadCase.Name, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
									{
										num4 = 8;
									}
									continue;
								case 9:
									if (!flag5)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 1;
								case 2:
									iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
									num4 = 5;
									continue;
								case 3:
								case 4:
								case 7:
									flag5 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 9;
									continue;
								case 6:
									BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79537653 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f));
									num4 = 2;
									continue;
								case 8:
									if (!flag4)
									{
										num4 = 3;
										continue;
									}
									goto case 6;
								case 1:
									current = enumerator.Current;
									num5 = 17;
									goto IL_0305;
								case 0:
									break;
									IL_0305:
									num4 = num5;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num6;
							if (enumerator == null)
							{
								num6 = 2;
								goto IL_04c1;
							}
							goto IL_04e5;
							IL_04e5:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
							{
								num6 = 1;
							}
							goto IL_04c1;
							IL_04c1:
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										goto IL_04bd;
									}
									break;
								case 0:
									break;
								case 2:
									goto end_IL_04c1;
								case 1:
									goto end_IL_04c1;
								}
								goto IL_04e5;
								IL_04bd:
								num6 = num7;
								continue;
								end_IL_04c1:
								break;
							}
						}
						goto case 4;
					case 10:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 2;
						continue;
					case 4:
					case 13:
						vmMain.DcMain.ListLoadCase.Add(new mol_SYS_Type.LoadCase(DcHieuChinhLoadCase.Name, (mol_SYS_Var.LoaiTaiTrong)DcHieuChinhLoadCase.IndSelectedLoadType, DcHieuChinhLoadCase.HSDoTinCay));
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 14;
						}
						continue;
					case 19:
						return;
					case 5:
						loadCase.Name = DcHieuChinhLoadCase.Name;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 1;
						}
						continue;
					case 21:
						flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcHieuChinhLoadCase.Name, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 20;
						continue;
					case 22:
						flag2 = vmMain.DcMain.ListLoadCase == null;
						num3 = 8;
						continue;
					case 17:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B13FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15));
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 6;
						}
						continue;
					case 20:
						if (!flag3)
						{
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 21;
							}
							continue;
						}
						goto case 17;
					case 0:
					case 11:
						num = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num = 7;
						}
						break;
					case 3:
						loadCase.HSDoTinCay = DcHieuChinhLoadCase.HSDoTinCay;
						num = 10;
						break;
					case 14:
						return;
					case 15:
						vmMain.DcMain.ListLoadCase = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.LoadCase>();
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 13;
						}
						continue;
					case 16:
						loadCase = vmMain.DcMain.ListLoadCase[indSelectedLoadCase];
						num3 = 5;
						continue;
					case 2:
						return;
					case 6:
						iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
						num3 = 19;
						continue;
					case 7:
					case 18:
						flag = CurrentFunction == 0;
						num3 = 12;
						continue;
					case 9:
						indSelectedLoadCase = vmMain.DcMain.IndSelectedLoadCase;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 16;
						}
						continue;
					case 8:
						if (!flag2)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 15;
					case 12:
						if (flag)
						{
							num3 = 22;
							continue;
						}
						goto case 9;
					case 1:
						loadCase.Type = (mol_SYS_Var.LoaiTaiTrong)DcHieuChinhLoadCase.IndSelectedLoadType;
						num = 3;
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
		}
	}

	private void zmgTiXrHYA(object P_0, RoutedEventArgs P_1)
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
				goto IL_0036;
				IL_0021:
				if (num == 989)
				{
					break;
				}
				goto IL_0036;
				IL_0036:
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
				{
					num2 = 4;
				}
			}
		}
	}

	static vHieuChinhLoadCase()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool uAe5KETMk8jjHrVQKfn8()
	{
		return C8ZKJdTMrDcmUoY236lj == null;
	}

	internal static vHieuChinhLoadCase gXhXFyTM3bkWrgci5Vqd()
	{
		return C8ZKJdTMrDcmUoY236lj;
	}
}
