using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;
using fry5tgvEWnUR6KCyP8;

namespace TMT_2023;

[DesignerGenerated]
public partial class vHieuChinhVatLieu : Window, IComponentConnector
{
	private vmHieuChinhVatLieu DcHieuChinhVatLieu;

	private vmMaterialManager DcMaterialMgr;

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
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("btnCancel")]
	private Button _btnCancel;

	internal static vHieuChinhVatLieu rmbOQcTMDysxlQhyqH1C;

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
					_txtName = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
					{
						num2 = 0;
					}
				}
			}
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
					{
						num2 = 6;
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
						_btnCancel = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public vHieuChinhVatLieu()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
		{
			num = 6;
		}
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
					goto IL_004e;
				}
				InitializeComponent();
				num = 2;
				continue;
			case 1:
			{
				DcMaterialMgr = vmMaterialManager.DcMaterialMgr;
				int num2 = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
				{
					num2 = 10;
				}
				num3 = num2;
				goto IL_004e;
			}
			case 2:
				return;
			case 0:
				break;
				IL_004e:
				num = num3;
				continue;
			}
			DcHieuChinhVatLieu = vmHieuChinhVatLieu.DcHieuChinhVatLieu;
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
			{
				num = 4;
			}
		}
	}

	private void KZITUhEcay(object P_0, RoutedEventArgs P_1)
	{
		int num = 28;
		IEnumerator<mol_SYS_Type.Material> enumerator = default;
		int num5 = default;
		bool flag5 = default;
		bool flag6 = default;
		mol_SYS_Type.Material current = default;
		int num7 = default;
		mol_SYS_Type.Material material = default;
		bool flag4 = default;
		bool flag7 = default;
		bool flag2 = default;
		bool flag = default;
		bool flag3 = default;
		int indSelected = default;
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
						if (num2 != 38)
						{
							if (num2 == 1019)
							{
								goto end_IL_0014;
							}
						}
						else
						{
							try
							{
								enumerator = DcMaterialMgr.ListMaterial.GetEnumerator();
								int num4 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num4 = 17;
								}
								while (true)
								{
									switch (num4)
									{
									case 0:
										return;
									default:
										if (num5 != 17)
										{
											if (num5 == 997)
											{
												goto IL_04d9;
											}
											goto case 2;
										}
										goto case 1;
									case 6:
										if (!flag5)
										{
											num4 = 8;
											continue;
										}
										break;
									case 4:
										flag6 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(current.Name, DcHieuChinhVatLieu.Name, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num4 = 2;
										continue;
									case 3:
										iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
										{
											num4 = 1;
										}
										continue;
									case 9:
										BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDAF7F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5));
										num4 = 3;
										continue;
									case 2:
										if (!flag6)
										{
											num5 = 17;
											goto IL_04d9;
										}
										goto case 9;
									case 1:
									case 7:
										flag5 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 6;
										continue;
									case 5:
										break;
									case 8:
										goto end_IL_04dd;
										IL_04d9:
										num4 = num5;
										continue;
									}
									current = enumerator.Current;
									num4 = 4;
									continue;
									end_IL_04dd:
									break;
								}
							}
							finally
							{
								if (enumerator != null)
								{
									int num6 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
									{
										num6 = 1;
									}
									while (true)
									{
										switch (num6)
										{
										default:
											if (num7 == 989)
											{
												num6 = num7;
												continue;
											}
											break;
										case 1:
											break;
										case 0:
											goto end_IL_0680;
										}
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num6 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
										{
											num6 = 0;
										}
										continue;
										end_IL_0680:
										break;
									}
								}
							}
						}
						goto case 5;
					case 24:
						material.TrongLuong = DcHieuChinhVatLieu.TrongLuong;
						num3 = 17;
						continue;
					case 30:
						if (!flag4)
						{
							num3 = 14;
							continue;
						}
						goto case 1;
					case 15:
						iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(txtName, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num3 = 4;
						}
						continue;
					case 23:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21944033 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad));
						num3 = 4;
						continue;
					case 6:
						material.Name = DcHieuChinhVatLieu.Name;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 26;
						}
						continue;
					case 11:
					case 21:
						num = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num = 38;
						}
						break;
					case 4:
						return;
					case 18:
						return;
					case 22:
						return;
					case 26:
						return;
					case 3:
						if (flag7)
						{
							num3 = 2;
							continue;
						}
						goto case 10;
					case 1:
						flag2 = DcMaterialMgr.ListMaterial == null;
						num3 = 31;
						continue;
					case 31:
						if (!flag2)
						{
							num3 = 21;
							continue;
						}
						goto case 13;
					case 10:
						flag = DcHieuChinhVatLieu.HSDoTinCay < 0.0;
						num3 = 8;
						continue;
					case 27:
						if (flag3)
						{
							num = 20;
							break;
						}
						goto case 0;
					case 14:
					case 25:
						indSelected = DcMaterialMgr.IndSelected;
						num3 = 19;
						continue;
					case 20:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2D7F6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de));
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 32;
						}
						continue;
					case 19:
						material = DcMaterialMgr.ListMaterial[indSelected];
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 6;
						}
						continue;
					case 29:
						material.HSDoTinCay = DcHieuChinhVatLieu.HSDoTinCay;
						num3 = 7;
						continue;
					case 2:
						BqkURAMo8JWFFFqJQH.tW5XGBRZ9(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953711D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f));
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 14;
						}
						continue;
					case 12:
						flag4 = CurrentFunction == 0;
						num3 = 30;
						continue;
					case 28:
						flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(DcHieuChinhVatLieu.Name, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 27;
						}
						continue;
					case 7:
					case 16:
						I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 32;
						}
						continue;
					case 0:
						flag7 = DcHieuChinhVatLieu.TrongLuong < 0.0;
						num = 3;
						break;
					case 8:
						if (flag)
						{
							num3 = 23;
							continue;
						}
						goto case 12;
					case 13:
						DcMaterialMgr.ListMaterial = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Material>();
						num = 9;
						break;
					case 5:
					case 9:
						DcMaterialMgr.ListMaterial.Add(new mol_SYS_Type.Material(DcHieuChinhVatLieu.Name, DcHieuChinhVatLieu.TrongLuong, DcHieuChinhVatLieu.TenDonVi, DcHieuChinhVatLieu.HSDoTinCay));
						num3 = 16;
						continue;
					case 17:
						material.DonVi = DcHieuChinhVatLieu.TenDonVi;
						num = 29;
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

	private void SHsTLcEwdC(object P_0, RoutedEventArgs P_1)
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
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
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

	private void bNiTXT0W1n(object P_0, RoutedEventArgs P_1)
	{
		int num = 6;
		mol_SYS_Type.Material material = default;
		bool flag = default;
		int indSelected = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						return;
					case 3:
						DcHieuChinhVatLieu.Name = material.Name;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						DcHieuChinhVatLieu.TrongLuong = material.TrongLuong;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 7;
					case 7:
						indSelected = DcMaterialMgr.IndSelected;
						num3 = 8;
						continue;
					case 8:
						material = DcMaterialMgr.ListMaterial[indSelected];
						num3 = 3;
						continue;
					case 4:
						break;
					case 1:
						DcHieuChinhVatLieu.TenDonVi = material.DonVi;
						num3 = 4;
						continue;
					case 2:
						return;
					case 6:
						flag = CurrentFunction == 1;
						num3 = 5;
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
			DcHieuChinhVatLieu.HSDoTinCay = material.HSDoTinCay;
			num = 15;
		}
	}

	static vHieuChinhVatLieu()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Q1xUEQTMRxIFCXDqLHRE()
	{
		return rmbOQcTMDysxlQhyqH1C == null;
	}

	internal static vHieuChinhVatLieu MlaSrBTMY52o35bYvnl1()
	{
		return rmbOQcTMDysxlQhyqH1C;
	}
}
