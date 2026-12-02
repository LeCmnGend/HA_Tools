using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace TMT_2023;

[StandardModule]
public sealed class mol_SYS_Var
{
	public enum ENUM_CAPHAUQUACONGTRINH
	{
		C1,
		C2,
		C3_a,
		C3_b
	}

	public enum SoTang
	{
		KhongTinhDongDat,
		Tu4Den8,
		Tu9Den24,
		Tren24
	}

	public enum LoaiDat
	{
		A,
		B,
		C,
		D,
		E
	}

	public enum Category
	{
		A,
		B,
		C,
		D,
		E,
		F,
		G,
		H,
		I,
		L,
		K,
		All
	}

	public enum DangQuyDoi
	{
		BeRong,
		ChieuCao,
		DienTich
	}

	public enum NhomTaiTrong
	{
		ThuongXuyen,
		TamThoi
	}

	public enum LoaiTaiTrong
	{
		ThuongXuyen,
		TamThoiDaiHan,
		TamThoiNganHan,
		DacBiet
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__4_002D0
	{
		public string _0024VB_0024Local_xText;

		internal static _Closure_0024__4_002D0 LEbIO7TdbmjOVl6PxMWr;

		public _Closure_0024__4_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
			{
				num = 4;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				}
				if (num2 == 988)
				{
					num = num2;
					continue;
				}
				return;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(KeyValuePair<ENUM_CAPHAUQUACONGTRINH, string> kvp)
		{
			int num = 2;
			bool result = default;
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
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kvp.Value, _0024VB_0024Local_xText, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0099;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0099;
					IL_0099:
					return result;
				}
			}
		}

		static _Closure_0024__4_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool GSqImoTd2U8MKvg9lrJ1()
		{
			return LEbIO7TdbmjOVl6PxMWr == null;
		}

		internal static _Closure_0024__4_002D0 ia5vwCTdKmNvZYMyV9Af()
		{
			return LEbIO7TdbmjOVl6PxMWr;
		}
	}

	public static int[] ListIDQuanHuyenV55;

	private static readonly Dictionary<ENUM_CAPHAUQUACONGTRINH, string> EnumToTextMap_GAMMA;

	public const string SYS_TAI_THUONG_XUYEN_LABEL = "Thường xuyên";

	public const string SYS_TAI_TAM_THOI_DAI_HAN_LABEL = "Tạm thời dài hạn";

	public const string SYS_TAI_TAM_THOI_NGAN_HAN_LABEL = "Tạm thời ngắn hạn";

	public const string SYS_TAI_DAC_BIET_LABEL = "Đặc biệt";

	public const int SYS_Char_Number_For_1_Row_Khu_Vuc = 30;

	public const int SYS_Char_Number_For_1_Row_Phan_Loai = 15;

	public const int SYS_Char_Number_For_1_Row_Tai_Quy_Doi = 8;

	public const string SYS_Unit_01 = "kN/m³";

	public const string SYS_Unit_02 = "kN/m²";

	public const int SYS_ID_Unit_01 = 1;

	public const int SYS_ID_Unit_02 = 2;

	public const string SYS_SEPARATOR_01 = "$";

	public const string SYS_SEPARATOR_02 = " + ";

	public const string SYS_SEPARATOR_03 = "*";

	public static string SYS_Material_Default_Path;

	public static string SYS_Material_Custom_Path;

	public static string SYS_LiveLoad_Default_Path;

	public static string SYS_LiveLoad_Custom_Path;

	public static string SYS_Categories_Path;

	public static string SYS_Form_Export_File;

	public const string SYS_Default_Title = "TMT 2023 - Phần mềm tính toán tải trọng";

	public const string SYS_Filter_File_Name = "TMT 2023 files|*.tmt2023";

	public static bool SYS_ProjectIsSaved;

	public static bool SYS_ProjectIsHavePath;

	internal static mol_SYS_Var JWfcC9Te42eiDyHL3Jj1;

	public static string SYS_ConfigPath { get; set; }

	public static int SYS_Software_Version { get; set; }

	static mol_SYS_Var()
	{
		int num = 11;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num = 9;
						break;
					case 5:
						SYS_Software_Version = 0;
						num3 = 6;
						continue;
					case 9:
					{
						int[] array = new int[17];
						Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array, __ldtoken(_003CPrivateImplementationDetails_003E._6DC155516489434F467791A288965B46D1265B2D51C2B656B4A155C7589C7E93), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
						ListIDQuanHuyenV55 = array;
						num3 = 2;
						continue;
					}
					case 3:
						SYS_ConfigPath = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Helper_Func.Return_App_Path(), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B0201 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 5;
						continue;
					case 7:
						SYS_Categories_Path = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x391F6653 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 8;
						continue;
					case 10:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num = 19;
						break;
					case 1:
						SYS_Material_Default_Path = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x472079BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 4;
						continue;
					case 0:
						SYS_LiveLoad_Custom_Path = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B98CD0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 14;
						}
						continue;
					case 4:
						SYS_Material_Custom_Path = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1668305581 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 12;
						continue;
					case 12:
						SYS_LiveLoad_Default_Path = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1636A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 5;
						}
						continue;
					case 8:
						SYS_Form_Export_File = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870DE5C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8);
						num3 = 3;
						continue;
					case 6:
						return;
					case 11:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 10;
						continue;
					case 2:
						EnumToTextMap_GAMMA = new Dictionary<ENUM_CAPHAUQUACONGTRINH, string>
						{
							{
								ENUM_CAPHAUQUACONGTRINH.C1,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540A21D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566)
							},
							{
								ENUM_CAPHAUQUACONGTRINH.C2,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1895393920 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b)
							},
							{
								ENUM_CAPHAUQUACONGTRINH.C3_a,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B568B4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870)
							},
							{
								ENUM_CAPHAUQUACONGTRINH.C3_b,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B1F93 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54)
							}
						};
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 11;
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

	public static ENUM_CAPHAUQUACONGTRINH Return_GAMMA_ID_by_Text(string xText)
	{
		int num = 2;
		_Closure_0024__4_002D0 obj = default;
		KeyValuePair<ENUM_CAPHAUQUACONGTRINH, string> keyValuePair = default;
		ENUM_CAPHAUQUACONGTRINH key = default;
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
						if (num2 == 11)
						{
							obj._0024VB_0024Local_xText = xText;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto end_IL_0014;
					case 2:
						break;
					case 1:
						keyValuePair = EnumToTextMap_GAMMA.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 3;
						continue;
					case 3:
						key = keyValuePair.Key;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
					case 4:
						return key;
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
			while (num2 == 992);
			obj = new _Closure_0024__4_002D0();
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
			{
				num = 11;
			}
		}
	}

	public static string Return_GAMMA_Text_by_ID(ENUM_CAPHAUQUACONGTRINH xID)
	{
		int num = 6;
		string result = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						goto case 2;
					case 0:
					case 1:
						result = "";
						num3 = 4;
						continue;
					case 2:
					case 4:
						return result;
					case 6:
						flag = EnumToTextMap_GAMMA.ContainsKey(xID);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						break;
					case 5:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num3 = 10;
							}
							continue;
						}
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
			result = EnumToTextMap_GAMMA[xID];
			num = 13;
		}
	}

	internal static bool zRyGOdTe7PUIOGtWYrF9()
	{
		return JWfcC9Te42eiDyHL3Jj1 == null;
	}

	internal static mol_SYS_Var B0H4XDTeyEApkMHECqiw()
	{
		return JWfcC9Te42eiDyHL3Jj1;
	}
}
