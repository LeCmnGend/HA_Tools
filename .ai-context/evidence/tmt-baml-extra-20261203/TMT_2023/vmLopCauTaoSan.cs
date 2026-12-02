using System;
using CYJNnyMJ6nK08TNYbtw;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class vmLopCauTaoSan : PropertyChangedBase
{
	public static vmLopCauTaoSan DcLopCauTaoSan;

	private ObservableRangeCollection<mol_SYS_Type.Material> _ListMaterial;

	private int _IndSelectedVatLieu;

	private string _ChieuDay;

	private bool _IsEnableChieuDay;

	private mol_SYS_Type.Material _VatLieu;

	internal static vmLopCauTaoSan dAiOHSTeXTWJk4Z25jLo;

	public ObservableRangeCollection<mol_SYS_Type.Material> ListMaterial
	{
		get
		{
			int num = 1;
			ObservableRangeCollection<mol_SYS_Type.Material> listMaterial = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 0:
					case 2:
						return listMaterial;
					case 1:
						break;
					}
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					listMaterial = _ListMaterial;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
					{
						num2 = 6;
					}
				}
			}
		}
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
						goto IL_0025;
					case 1:
						_ListMaterial = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
						break;
					case 2:
						return;
					}
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE439B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808));
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	public int IndSelectedVatLieu
	{
		get
		{
			int num = 2;
			int indSelectedVatLieu = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 2:
						indSelectedVatLieu = _IndSelectedVatLieu;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0084;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0084;
					IL_0084:
					return indSelectedVatLieu;
				}
			}
		}
		set
		{
			int num = 2;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 0:
						return;
					case 2:
						_IndSelectedVatLieu = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num2 = 3;
						}
						continue;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26E1E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public string ChieuDay
	{
		get
		{
			int num = 1;
			string chieuDay = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 1:
						chieuDay = _ChieuDay;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0060;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0060;
					IL_0060:
					return chieuDay;
				}
			}
		}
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
						_ChieuDay = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num2 = 0;
						}
						continue;
					case 2:
						return;
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540ABC7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public bool IsEnableChieuDay
	{
		get
		{
			int num = 1;
			bool isEnableChieuDay = default;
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
						goto case 0;
					case 0:
					case 2:
						return isEnableChieuDay;
					case 1:
						isEnableChieuDay = _IsEnableChieuDay;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num2 = 4;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 1:
						_IsEnableChieuDay = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num2 = 0;
						}
						break;
					case 2:
						return;
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA752C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num2 = 7;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

	public mol_SYS_Type.Material VatLieu
	{
		get
		{
			int num = 2;
			mol_SYS_Type.Material vatLieu = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 0:
					case 1:
						return vatLieu;
					case 2:
						break;
					}
					goto IL_003b;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_003b;
					IL_003b:
					vatLieu = _VatLieu;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
					{
						num2 = 1;
					}
				}
			}
		}
		set
		{
			int num = 2;
			int num5 = default;
			bool flag4 = default;
			bool flag3 = default;
			bool flag2 = default;
			int num8 = default;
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
							switch (num2)
							{
							case 991:
								break;
							case 10:
								goto IL_0456;
							default:
								goto end_IL_0010;
							}
							break;
						case 0:
							try
							{
								bool flag = VatLieu != null;
								int num4 = 15;
								while (true)
								{
									int num6;
									switch (num4)
									{
									default:
										if (num5 != 29)
										{
											if (num5 == 1009)
											{
												goto IL_006f;
											}
											goto case 21;
										}
										return;
									case 9:
										if (flag4)
										{
											num4 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
											{
												num4 = 1;
											}
											break;
										}
										goto case 21;
									case 4:
									case 11:
										flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(VatLieu.DonVi, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46D853 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num6 = 9;
										goto IL_006b;
									case 2:
										IsEnableChieuDay = true;
										num6 = 29;
										goto IL_006b;
									case 15:
										if (!flag)
										{
											num4 = 13;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
											{
												num4 = 1;
											}
											break;
										}
										goto case 20;
									case 10:
										ChieuDay = "";
										num4 = 19;
										break;
									case 14:
										ChieuDay = "";
										num4 = 12;
										break;
									case 17:
										flag3 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 1.0;
										num4 = 5;
										break;
									case 18:
										IsEnableChieuDay = true;
										num4 = 13;
										break;
									case 21:
										IsEnableChieuDay = false;
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
										{
											num4 = 14;
										}
										break;
									case 0:
										return;
									case 13:
										return;
									case 3:
									case 7:
										IsEnableChieuDay = false;
										num4 = 6;
										break;
									case 20:
										flag2 = XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(VatLieu.DonVi, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
										num4 = 16;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
										{
											num4 = 14;
										}
										break;
									case 1:
									case 8:
										IsEnableChieuDay = false;
										num4 = 22;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
										{
											num4 = 10;
										}
										break;
									case 12:
										return;
									case 16:
										if (!flag2)
										{
											num4 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
											{
												num4 = 11;
											}
											break;
										}
										goto case 17;
									case 5:
										if (!flag3)
										{
											num4 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
											{
												num4 = 29;
											}
											break;
										}
										goto case 18;
									case 6:
										ChieuDay = "";
										num4 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
										{
											num4 = 0;
										}
										break;
									case 19:
										return;
										IL_006b:
										num5 = num6;
										goto IL_006f;
										IL_006f:
										num4 = num5;
										break;
									}
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
								{
									num7 = 4;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										return;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num7 = 1;
									}
								}
							}
						case 1:
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num3 = 4;
							}
							continue;
						case 3:
							return;
						case 2:
							goto end_IL_0010;
							IL_0456:
							OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6DC16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f));
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				_VatLieu = value;
				num = 10;
			}
		}
	}

	static vmLopCauTaoSan()
	{
		int num = 3;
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
							goto case 0;
						}
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						break;
					case 2:
						DcLopCauTaoSan = new vmLopCauTaoSan();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 1;
						}
						continue;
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
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
			{
				num = 9;
			}
		}
	}

	public vmLopCauTaoSan()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 2;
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
						goto IL_0039;
					}
					goto case 2;
				}
				return;
			case 2:
				_IndSelectedVatLieu = 0;
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
				{
					num = 0;
				}
				break;
			case 0:
				_ChieuDay = HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(50, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp);
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
				{
					num = 1;
				}
				break;
			case 1:
				{
					_IsEnableChieuDay = false;
					num2 = 10;
					goto IL_0039;
				}
				IL_0039:
				num = num2;
				break;
			}
		}
	}

	internal static bool BkXsjsTe6T8pQJ5CbRoD()
	{
		return dAiOHSTeXTWJk4Z25jLo == null;
	}

	internal static vmLopCauTaoSan AfQecATeO98gDv16m2N9()
	{
		return dAiOHSTeXTWJk4Z25jLo;
	}
}
