using System.Collections.Generic;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class KCS_DefaultSelectLoadCombo
{
	private static List<string> list_combo;

	private static string file_name;

	private static string file_name_ttgh2;

	private static KCS_DefaultSelectLoadCombo HDpCTXwrIAmQIE0peb2d;

	static KCS_DefaultSelectLoadCombo()
	{
		int num = 5;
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
						num3 = 2;
						continue;
					case 1:
						return;
					case 2:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 3;
						continue;
					case 4:
						file_name = Helper_Func.Get_Config_Folder_v2(clsSYS_TYPE.ENUM_ConfigPath_Type.ByKcsGeneral, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDA8F50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27));
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						list_combo = new List<string>();
						num3 = 4;
						continue;
					case 0:
						file_name_ttgh2 = Helper_Func.Get_Config_Folder_v2(clsSYS_TYPE.ENUM_ConfigPath_Type.ByKcsGeneral, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A037BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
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

	public KCS_DefaultSelectLoadCombo()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
		{
			num = 0;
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

	public static void Save_List_All(List<string> xlist)
	{
		int num = 1;
		Helper_File.KCS_File_Object kCS_File_Object = default;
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
					case 2:
						kCS_File_Object.Add_Row_withJsonConvert(xlist);
						num3 = 3;
						continue;
					case 3:
						break;
					case 1:
						list_combo = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_name);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 5;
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
			kCS_File_Object.Save();
			num = 10;
		}
	}

	public static List<string> Get_List_All()
	{
		int num = 8;
		bool flag = default;
		Helper_File.KCS_File_Object kCS_File_Object = default;
		List<string> result = default;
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
							goto case 0;
						}
						flag = kCS_File_Object.xlist.Count == 0;
						num3 = 6;
						continue;
					case 2:
					case 3:
						result = list_combo;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 9:
						list_combo = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(kCS_File_Object.xlist[0]);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						goto case 5;
					case 5:
						list_combo = new List<string>();
						num3 = 3;
						continue;
					case 8:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_name);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
					case 4:
						return result;
					case 7:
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
			kCS_File_Object.Load();
			num = 16;
		}
	}

	public static void Save_List_TTGH2(List<string> xlist)
	{
		int num = 1;
		Helper_File.KCS_File_Object kCS_File_Object = default;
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
						if (num2 == 10)
						{
							kCS_File_Object.Save();
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto end_IL_0014;
					case 2:
						return;
					case 0:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_name_ttgh2);
						num3 = 3;
						continue;
					case 3:
						break;
					case 1:
						list_combo = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 7;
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
			while (num2 == 991);
			kCS_File_Object.Add_Row_withJsonConvert(xlist);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
			{
				num = 8;
			}
		}
	}

	public static List<string> Get_List_TTGH2()
	{
		int num = 2;
		List<string> result = default;
		bool flag = default;
		Helper_File.KCS_File_Object kCS_File_Object = default;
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
							goto case 0;
						}
						goto case 5;
					case 6:
						break;
					case 3:
					case 8:
						return result;
					case 5:
						result = list_combo;
						num3 = 8;
						continue;
					case 7:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 0;
					case 0:
						list_combo = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(kCS_File_Object.xlist[0]);
						num3 = 5;
						continue;
					case 1:
						kCS_File_Object.Load();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_name_ttgh2);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						flag = kCS_File_Object.xlist.Count == 0;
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
			list_combo = new List<string>();
			num = 15;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
			{
				num = 15;
			}
		}
	}

	internal static bool v2Ekc5wrhmW7ZpXU3lGs()
	{
		return HDpCTXwrIAmQIE0peb2d == null;
	}

	internal static KCS_DefaultSelectLoadCombo tGqpxTwr9J3AmHSgL2Uk()
	{
		return HDpCTXwrIAmQIE0peb2d;
	}
}
