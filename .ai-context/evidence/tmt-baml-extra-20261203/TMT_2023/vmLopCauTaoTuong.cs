using System;
using CYJNnyMJ6nK08TNYbtw;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

public class vmLopCauTaoTuong : PropertyChangedBase
{
	public static vmLopCauTaoTuong DcLopCauTaoTuong;

	private ObservableRangeCollection<mol_SYS_Type.Material> _ListMaterial;

	private int _IndSelectedVatLieu;

	private string _ChieuDay;

	private bool _IsEnableChieuDay;

	private mol_SYS_Type.Material _VatLieu;

	internal static vmLopCauTaoTuong FY2WyQTeQBBaTRDIg9tr;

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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return listMaterial;
					case 1:
						listMaterial = _ListMaterial;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num2 = 0;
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
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 0:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B98A64 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c));
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num2 = 3;
						}
						continue;
					case 2:
						return;
					case 1:
						_ListMaterial = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num2 = 7;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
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
						if (num == 990)
						{
							break;
						}
						goto case 2;
					case 2:
						indSelectedVatLieu = _IndSelectedVatLieu;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						return indSelectedVatLieu;
					}
					break;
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
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD844F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5));
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num2 = 0;
						}
						continue;
					case 2:
						_IndSelectedVatLieu = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
						{
							num2 = 5;
						}
						continue;
					case 0:
						return;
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
			int num = 2;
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
					case 0:
					case 1:
						return chieuDay;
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
					chieuDay = _ChieuDay;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
					{
						num2 = 1;
					}
				}
			}
		}
		set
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
						_ChieuDay = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num2 = 7;
						}
						break;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F75999 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70));
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num2 = 0;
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
						goto IL_0025;
					case 1:
						isEnableChieuDay = _IsEnableChieuDay;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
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
					return isEnableChieuDay;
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
					case 2:
						_IsEnableChieuDay = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
						OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3A26F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public mol_SYS_Type.Material VatLieu
	{
		get
		{
			int num = 1;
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
					case 1:
						vatLieu = _VatLieu;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num2 = 0;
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
					return vatLieu;
				}
			}
		}
		set
		{
			int num = 2;
			int num6 = default;
			bool flag2 = default;
			bool flag3 = default;
			bool flag4 = default;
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
						case 0:
							return;
						case 1:
							goto end_IL_0010;
						case 3:
							try
							{
								bool flag = VatLieu != null;
								int num4 = 26;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
								{
									num4 = 18;
								}
								while (true)
								{
									int num5;
									switch (num4)
									{
									case 4:
										return;
									case 11:
										return;
									case 12:
										return;
									case 15:
										return;
									case 20:
										return;
									default:
										if (num6 != 29)
										{
											if (num6 != 1009)
											{
												return;
											}
											goto IL_00b2;
										}
										if (!flag2)
										{
											num4 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
											{
												num4 = 5;
											}
											continue;
										}
										goto case 19;
									case 7:
									case 10:
										IsEnableChieuDay = false;
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
										{
											num4 = 9;
										}
										continue;
									case 16:
										flag3 = XhgM08Twl7P2ljuAS8Dm.DwUTAOlWLtI(VatLieu.DonVi, XhgM08Twl7P2ljuAS8Dm.KiOTwWGhbxF);
										num4 = 2;
										continue;
									case 17:
										ChieuDay = "";
										num4 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
										{
											num4 = 4;
										}
										continue;
									case 14:
										ChieuDay = "";
										num5 = 4;
										goto IL_00ae;
									case 19:
										IsEnableChieuDay = true;
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
										{
											num4 = 20;
										}
										continue;
									case 8:
										if (!flag4)
										{
											num4 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
											{
												num4 = 13;
											}
											continue;
										}
										break;
									case 2:
										if (flag3)
										{
											num4 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
											{
												num4 = 19;
											}
											continue;
										}
										goto case 0;
									case 18:
										if (!flag)
										{
											num4 = 21;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
											{
												num4 = 4;
											}
											continue;
										}
										goto case 16;
									case 1:
										ChieuDay = "";
										num4 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
										{
											num4 = 11;
										}
										continue;
									case 9:
									case 21:
										IsEnableChieuDay = false;
										num4 = 17;
										continue;
									case 5:
									case 13:
										IsEnableChieuDay = false;
										num4 = 28;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
										{
											num4 = 14;
										}
										continue;
									case 0:
										flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(VatLieu.DonVi, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9ECFF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num4 = 8;
										continue;
									case 3:
										break;
									case 6:
										{
											flag2 = bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(VatLieu.DonVi, bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1) == 1.0;
											num5 = 29;
											goto IL_00ae;
										}
										IL_00ae:
										num6 = num5;
										goto IL_00b2;
										IL_00b2:
										num4 = num6;
										continue;
									}
									IsEnableChieuDay = true;
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
									{
										num4 = 12;
									}
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num7 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num7 = 1;
								}
								while (true)
								{
									switch (num7)
									{
									case 0:
										return;
									default:
										if (num8 != 989)
										{
											return;
										}
										num7 = num8;
										break;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
										{
											num7 = 0;
										}
										break;
									}
								}
							}
						case 2:
							_VatLieu = value;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 1;
							}
							continue;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							num3 = 3;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				OnPropertyChanged(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -927102156 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb));
				num = 10;
			}
		}
	}

	static vmLopCauTaoTuong()
	{
		int num = 1;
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
							goto case 2;
						}
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 2;
						continue;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						break;
					case 3:
						return;
					case 2:
						DcLopCauTaoTuong = new vmLopCauTaoTuong();
						num3 = 3;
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
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
			{
				num = 10;
			}
		}
	}

	public vmLopCauTaoTuong()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
		{
			num = 9;
		}
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 10)
				{
					if (num3 == 990)
					{
						goto IL_004e;
					}
					goto case 2;
				}
				_ChieuDay = HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(50, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp);
				num = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
				{
					num = 2;
				}
				break;
			case 0:
				return;
			case 2:
				_IsEnableChieuDay = true;
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
				{
					num = 0;
				}
				break;
			case 1:
				{
					_IndSelectedVatLieu = 0;
					int num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
					{
						num2 = 10;
					}
					num3 = num2;
					goto IL_004e;
				}
				IL_004e:
				num = num3;
				break;
			}
		}
	}

	internal static bool l9QpyCTeGZ7h3mVaYbPX()
	{
		return FY2WyQTeQBBaTRDIg9tr == null;
	}

	internal static vmLopCauTaoTuong zI4492TeJ6KX5r2ZP4rD()
	{
		return FY2WyQTeQBBaTRDIg9tr;
	}
}
