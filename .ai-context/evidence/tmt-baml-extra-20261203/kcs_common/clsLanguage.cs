using System;
using System.Data;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsLanguage
{
	public const string SYS_SYMBOL_SEPARATOR_LANGUAGE = "^";

	public static DataTable Data_Language_Table;

	public const int SYS_ID_LANGUAGE_TIENG_VIET = 1;

	public const int SYS_ID_LANGUAGE_TIENG_ANH = 2;

	public const int SYS_ID_LANGUAGE_OTHER = 0;

	public static string SYS_File_Language;

	public static string SYS_LANGUAGE_COMMON_XAC_MINH;

	public static string SYS_LANGUAGE_COMMON_THONG_BAO;

	public static int SYS_Config_Language;

	internal static clsLanguage DNCr0KTQkbFwmDkPESKB;

	static clsLanguage()
	{
		int num = 2;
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
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 6;
						}
						continue;
					case 1:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 5;
						continue;
					case 3:
						SYS_LANGUAGE_COMMON_THONG_BAO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A049702 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb);
						num3 = 4;
						continue;
					case 4:
						return;
					case 0:
						SYS_LANGUAGE_COMMON_XAC_MINH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CC0C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						SYS_File_Language = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Helper_Func.Return_App_Path(), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0B25F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 6;
						}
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
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 12;
		}
	}

	public clsLanguage()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
		{
			num = 3;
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

	public static void Load_Language_Data()
	{
		int num = 2;
		bool flag2 = default;
		bool Open_Done = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						if (!flag2)
						{
							num3 = 7;
							continue;
						}
						return;
					case 7:
						return;
					case 4:
						break;
					case 3:
					case 8:
						Load_File_Language(ref Open_Done);
						num3 = 4;
						continue;
					case 0:
						return;
					case 5:
						return;
					case 10:
						return;
					case 9:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(SYS_File_Language, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 6;
						continue;
					case 1:
						Define_Data_Language_Table();
						num3 = 9;
						continue;
					case 2:
						hDl1bycVFn();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						if (flag)
						{
							return;
						}
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 16;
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
			flag2 = !Open_Done;
			num = 17;
		}
	}

	public static void Define_Data_Language_Table()
	{
		int num = 4;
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
							goto case 5;
						}
						EPicgjT77q9jxHqYEESn.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_Language_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2CCA6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), 1L, EPicgjT77q9jxHqYEESn.QScT7yTdRgu);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_Language_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E67072 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_Language_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5D338 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 2;
						continue;
					case 2:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_Language_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B38FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						Data_Language_Table = new DataTable(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04F5E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb));
						num3 = 3;
						continue;
					case 6:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_Language_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285567C0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 5;
						continue;
					case 1:
						return;
					case 0:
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
			knRg7XT7xgMB2bZ5pNSD.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_Language_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C4601 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), true, knRg7XT7xgMB2bZ5pNSD.iW8T74mBns8);
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
			{
				num = 3;
			}
		}
	}

	public static void Load_File_Language(ref bool Open_Done)
	{
		int num = 2;
		string sYS_File_Language = default;
		int num5 = default;
		bool flag2 = default;
		DataRow dataRow = default;
		bool flag = default;
		string text = default;
		string[] array = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					try
					{
						StreamReader streamReader = new StreamReader(sYS_File_Language, detectEncodingFromByteOrderMarks: true);
						int num3 = 14;
						while (true)
						{
							int num4;
							switch (num3)
							{
							default:
								if (num5 != 24)
								{
									if (num5 == 1004)
									{
										goto IL_005c;
									}
									goto case 3;
								}
								if (!flag2)
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
									{
										num3 = 12;
									}
									break;
								}
								goto case 2;
							case 14:
							{
								string text2 = "";
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num3 = 6;
								}
								break;
							}
							case 5:
								dataRow = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_Language_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
								num3 = 7;
								break;
							case 8:
								if (!flag)
								{
									num4 = 3;
									goto IL_0058;
								}
								goto case 9;
							case 15:
								eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_Language_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
								{
									num3 = 2;
								}
								break;
							case 2:
							case 12:
								flag = text == null;
								num3 = 8;
								break;
							case 1:
								flag2 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
								num4 = 24;
								goto IL_0058;
							case 9:
								Open_Done = true;
								num3 = 10;
								break;
							case 4:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1046876546 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), array[3], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
								{
									num3 = 15;
								}
								break;
							case 7:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B56B4A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), array[1], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 13;
								break;
							case 3:
							case 6:
								text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
								{
									num3 = 9;
								}
								break;
							case 0:
							case 11:
								array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { '^' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 5;
								break;
							case 10:
								lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
								num4 = 16;
								goto IL_0058;
							case 13:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A88A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), array[2], pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num3 = 4;
								}
								break;
							case 16:
								return;
								IL_005c:
								num3 = num5;
								break;
								IL_0058:
								num5 = num4;
								goto IL_005c;
							}
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num6 = 2;
						while (true)
						{
							int num7 = num6;
							while (true)
							{
								switch (num7)
								{
								default:
									goto IL_0387;
								case 2:
									Open_Done = false;
									num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
									{
										num7 = 8;
									}
									continue;
								case 0:
									break;
								case 1:
									return;
								}
								goto IL_03bd;
								IL_0387:
								if (num6 == 990)
								{
									break;
								}
								goto IL_03bd;
								IL_03bd:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
								{
									num7 = 1;
								}
							}
						}
					}
				case 0:
					return;
				case 2:
					sYS_File_Language = SYS_File_Language;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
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

	public static string Return_Language_by_Label(string tLabel)
	{
		int num = 12;
		DataRow[] array = default;
		string text = default;
		string result = default;
		bool flag = default;
		int sYS_Config_Language = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_Language_Table, FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132B989 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), tLabel, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E529F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC), IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 18;
						}
						continue;
					case 13:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB0E2C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 12;
						}
						continue;
					case 3:
					case 4:
						return result;
					case 0:
					case 5:
					case 6:
					case 14:
						result = text;
						num3 = 3;
						continue;
					case 1:
						if (flag)
						{
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 0;
					case 8:
						if (sYS_Config_Language != 1)
						{
							num3 = 2;
							continue;
						}
						goto case 7;
					case 7:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(array[0], DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0E3E2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 6;
						continue;
					case 10:
						flag = array.Length > 0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						sYS_Config_Language = SYS_Config_Language;
						num3 = 8;
						continue;
					case 12:
						break;
					case 2:
					case 11:
						if (sYS_Config_Language != 2)
						{
							num3 = 5;
							continue;
						}
						goto case 13;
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
			text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68885020 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
			{
				num = 21;
			}
		}
	}

	public static void Set_Object_Caption(object tObject, string tLabel)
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
					GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(tObject, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997EC61 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), new object[1] { Return_Language_by_Label(tLabel) }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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

	private static void hDl1bycVFn()
	{
		int num = 10;
		bool flag2 = default;
		string text3 = default;
		bool flag3 = default;
		string text = default;
		StreamReader streamReader = default;
		bool flag = default;
		string text2 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						return;
					case 14:
						SYS_Config_Language = 1;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 16;
						}
						continue;
					case 2:
					case 16:
						flag2 = text3 == null;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 13;
						}
						continue;
					case 8:
						if (!flag2)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num3 = 22;
							}
							continue;
						}
						goto case 3;
					case 13:
						flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(text, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 12;
						continue;
					case 3:
						lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
						num = 23;
						break;
					case 5:
					case 7:
						text3 = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
						num = 4;
						break;
					case 15:
						return;
					case 12:
						if (flag3)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 14;
					case 10:
						text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D87BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f);
						num3 = 9;
						continue;
					case 6:
						streamReader = new StreamReader(text, detectEncodingFromByteOrderMarks: true);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 12;
						}
						continue;
					case 1:
					case 11:
						SYS_Config_Language = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(text3, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 2;
						continue;
					case 9:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB5196 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
						if (flag)
						{
							goto case 2;
						}
						num = 11;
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

	public static void Save_Config_Language()
	{
		int num = 10;
		string text2 = default;
		string text = default;
		int num9 = default;
		int num11 = default;
		bool flag2 = default;
		StreamWriter streamWriter = default;
		bool flag = default;
		int num5 = default;
		int num7 = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						text2 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720FCB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 5;
						continue;
					case 0:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(text2, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num8 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num8 = 5;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 988)
									{
										num8 = num9;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num10 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
							{
								num10 = 4;
							}
							while (true)
							{
								switch (num10)
								{
								default:
									if (num11 == 989)
									{
										num10 = num11;
										break;
									}
									return;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num10 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
									{
										num10 = 1;
									}
									break;
								case 1:
									return;
								}
							}
						}
						goto case 1;
					case 7:
						return;
					case 6:
						if (flag2)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 4;
					case 3:
						y9dTqlTyQrRf2vO7QV8a.DwUTAOlWLtI(streamWriter, SYS_Config_Language, y9dTqlTyQrRf2vO7QV8a.Q2dTyG0ouQn);
						num3 = 2;
						continue;
					case 5:
						flag2 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(text, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
						num3 = 6;
						continue;
					case 9:
						if (flag)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 1:
						streamWriter = new StreamWriter(text2, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num = 3;
						break;
					case 4:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(text2, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 9;
						continue;
					case 8:
						try
						{
							c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(text, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
							{
								num4 = 1;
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
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
							{
								num6 = 2;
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
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num6 = 6;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
						goto case 4;
					case 2:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 14;
						}
						continue;
					case 10:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x2F4CEEB9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num = 17;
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

	internal static bool eEie0FTQ3Xg74HwqK1CS()
	{
		return DNCr0KTQkbFwmDkPESKB == null;
	}

	internal static clsLanguage yWETPdTQu3ZBmVy0kFPn()
	{
		return DNCr0KTQkbFwmDkPESKB;
	}
}
