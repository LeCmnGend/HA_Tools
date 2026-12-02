using System;
using System.Collections.Generic;
using CYJNnyMJ6nK08TNYbtw;
using PJEh1eZAvTkrDAHbA8Y;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class KCS_Layer_Config
{
	public enum ENUM_Layer_TypeID
	{
		Axis = 1,
		Axis_ARC = 2,
		Column = 11,
		Column_ARC = 12,
		Wall = 13,
		Wall_ARC = 14,
		Border = 21,
		Beam = 32,
		Pile = 41,
		LKT = 51,
		Door_ARC = 52
	}

	private static List<string> xlist_axis;

	private static List<string> xlist_axis_arc;

	private static List<string> xlist_column;

	private static List<string> xlist_column_arc;

	private static List<string> xlist_wall_arc;

	private static List<string> xlist_door_arc;

	private static List<string> xlist_border;

	private static List<string> xlist_beam;

	private static List<string> xlist_pile;

	private static List<string> xlist_lkt;

	private static string file_path;

	private static string SYS_Link_API_PullData_RCBc;

	internal static KCS_Layer_Config syLRM4TGEUPVqrAnuIGL;

	static KCS_Layer_Config()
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 3:
						break;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 1;
						continue;
					case 4:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						file_path = Helper_Func.Get_Config_Folder_v2(clsSYS_TYPE.ENUM_ConfigPath_Type.ByKcsGeneral, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EA36D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b));
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 2;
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
			SYS_Link_API_PullData_RCBc = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE26F5A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
			{
				num = 8;
			}
		}
	}

	public KCS_Layer_Config()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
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

	public static List<string> Get_Layer_Config_Axis()
	{
		int num = 3;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 3:
					Cyb1Q3kXRk();
					num2 = 2;
					break;
				case 0:
				case 1:
					return result;
				case 2:
					result = xlist_axis;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
					{
						num2 = 6;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void Set_Layer_Config_Axis(List<string> xlist)
	{
		int num = 1;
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
					case 0:
						xlist_axis = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						Cyb1Q3kXRk();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 4;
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
			while (num2 == 990);
			Save();
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
			{
				num = 9;
			}
		}
	}

	public static List<string> Get_Layer_Config_Axis_Arc()
	{
		int num = 3;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 3;
				case 0:
				case 1:
					return result;
				case 3:
					Cyb1Q3kXRk();
					num2 = 2;
					break;
				case 2:
					result = xlist_axis_arc;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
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

	public static void Set_Layer_Config_Axis_Arc(List<string> xlist)
	{
		int num = 1;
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
					case 1:
						goto end_IL_0014;
					case 2:
						return;
					case 0:
						goto IL_0093;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						xlist_axis_arc = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 9;
						}
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				Cyb1Q3kXRk();
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
				{
					num = 1;
				}
				break;
				IL_0093:
				Save();
				num = 2;
				break;
			}
		}
	}

	public static List<string> Get_Layer_Config_Border()
	{
		int num = 3;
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
						if (num2 == 991)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 1:
						return result;
					case 2:
						result = xlist_border;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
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
			Cyb1Q3kXRk();
			num = 2;
		}
	}

	public static void Set_Layer_Config_Border(List<string> xlist)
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
						if (num2 == 9)
						{
							xlist_border = xlist;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto IL_0033;
					case 2:
						goto end_IL_0010;
					case 0:
						break;
					case 1:
						return;
					}
					goto IL_007c;
					IL_0033:
					if (num2 == 990)
					{
						break;
					}
					goto IL_007c;
					IL_007c:
					Save();
					num3 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
					{
						num3 = 1;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			Cyb1Q3kXRk();
			num = 9;
		}
	}

	public static List<string> Get_Layer_Config_Column()
	{
		int num = 1;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0029;
				case 1:
					Cyb1Q3kXRk();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
					{
						num2 = 5;
					}
					continue;
				case 2:
				case 3:
					return result;
				case 0:
					break;
				}
				goto IL_0088;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_0088;
				IL_0088:
				result = xlist_column;
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public static void Set_Layer_Config_Column(List<string> xlist)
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
					case 2:
						Save();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						return;
					case 1:
						goto end_IL_0010;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						xlist_column = xlist;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 2;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			Cyb1Q3kXRk();
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
			{
				num = 9;
			}
		}
	}

	public static List<string> Get_Layer_Config_Column_ARC()
	{
		int num = 2;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0029;
				case 2:
					Cyb1Q3kXRk();
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					result = xlist_column_arc;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
					{
						num2 = 2;
					}
					continue;
				case 0:
				case 3:
					break;
				}
				goto IL_0088;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_0088;
				IL_0088:
				return result;
			}
		}
	}

	public static void Set_Layer_Config_Column_ARC(List<string> xlist)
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
					case 0:
						Save();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						goto end_IL_0010;
					case 1:
						return;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						xlist_column_arc = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 3;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			Cyb1Q3kXRk();
			num = 9;
		}
	}

	public static List<string> Get_Layer_Config_Wall_ARC()
	{
		int num = 2;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0029;
				case 2:
					Cyb1Q3kXRk();
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					result = xlist_wall_arc;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 3:
					break;
				}
				goto IL_00ac;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_00ac;
				IL_00ac:
				return result;
			}
		}
	}

	public static void Set_Layer_Config_Wall_ARC(List<string> xlist)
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
					case 1:
						return;
					case 0:
						Save();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						goto end_IL_0010;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						xlist_wall_arc = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 5;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			Cyb1Q3kXRk();
			num = 9;
		}
	}

	public static List<string> Get_Layer_Config_Beam()
	{
		int num = 2;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 1;
				case 1:
					result = xlist_beam;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
					{
						num2 = 3;
					}
					break;
				case 0:
				case 3:
					return result;
				case 2:
					Cyb1Q3kXRk();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
					{
						num2 = 1;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void Set_Layer_Config_Beam(List<string> xlist)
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
						switch (num2)
						{
						case 990:
							break;
						case 9:
							goto IL_0046;
						default:
							goto end_IL_0010;
						}
						break;
					case 1:
						Save();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						return;
					case 2:
						goto end_IL_0010;
						IL_0046:
						xlist_beam = xlist;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 0;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			Cyb1Q3kXRk();
			num = 9;
		}
	}

	public static List<string> Get_Layer_Config_Pile()
	{
		int num = 3;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0029;
				case 3:
					Cyb1Q3kXRk();
					num2 = 2;
					continue;
				case 2:
					result = xlist_pile;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0097;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_0097;
				IL_0097:
				return result;
			}
		}
	}

	public static void Set_Layer_Config_Pile(List<string> xlist)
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
						switch (num2)
						{
						case 990:
							goto end_IL_0014;
						case 9:
							return;
						}
						goto end_IL_0010;
					case 2:
						Cyb1Q3kXRk();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						xlist_pile = xlist;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						goto end_IL_0010;
						end_IL_0014:
						break;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			Save();
			num = 9;
		}
	}

	public static List<string> Get_Layer_Config_LKT()
	{
		int num = 2;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 2;
				case 2:
					Cyb1Q3kXRk();
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
					{
						num2 = 1;
					}
					break;
				case 0:
				case 3:
					return result;
				case 1:
					result = xlist_lkt;
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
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

	public static void Set_Layer_Config_LKT(List<string> xlist)
	{
		int num = 2;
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
					case 0:
						return;
					case 2:
						goto end_IL_0014;
					case 1:
						goto IL_0058;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						Save();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num3 = 0;
						}
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				Cyb1Q3kXRk();
				num = 1;
				break;
				IL_0058:
				xlist_lkt = xlist;
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
				{
					num = 0;
				}
				break;
			}
		}
	}

	public static List<string> Get_Layer_Config_DoorARC()
	{
		int num = 1;
		List<string> result = default;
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
					case 1:
						Cyb1Q3kXRk();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						goto end_IL_0010;
					case 2:
					case 3:
						return result;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			while (num2 == 991);
			result = xlist_door_arc;
			num = 3;
		}
	}

	public static void Set_Layer_Config_DoorARC(List<string> xlist)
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						Save();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 2:
						Cyb1Q3kXRk();
						num3 = 1;
						continue;
					case 0:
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
			xlist_door_arc = xlist;
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
			{
				num = 9;
			}
		}
	}

	public static bool Push_Data(List<string> layerList, ENUM_Layer_TypeID type_id)
	{
		int num = 2;
		string text2 = default;
		clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		bool result = default;
		string text = default;
		string data_value = default;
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
						if (num2 == 20)
						{
							text2 = clsFunc_Net.Http_Post_Command(SYS_Link_API_PullData_RCBc, kCS_DATA_Tag_Object);
							num3 = 7;
							continue;
						}
						goto IL_005f;
					case 0:
					case 11:
					case 13:
						return result;
					case 8:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B66B9E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), text);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 20;
						}
						continue;
					case 12:
						result = true;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						data_value = Helper_Func.md5(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, clsSYS_VAR.SYS_Protect_Key_v2, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 18;
						}
						continue;
					case 5:
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 12;
					case 7:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 5;
						continue;
					case 4:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object();
						num3 = 8;
						continue;
					case 9:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA5E5D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), type_id);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 16;
						}
						continue;
					case 2:
						text = o70rBr1zImCvTAKDW31.a5JZoZnH8m(layerList, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE94EE8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 10:
						goto end_IL_0010;
					case 3:
					case 6:
						break;
					}
					goto IL_0286;
					IL_005f:
					if (num2 == 1001)
					{
						break;
					}
					goto IL_0286;
					IL_0286:
					result = false;
					num3 = 13;
				}
				continue;
				end_IL_0010:
				break;
			}
			kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB223A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), data_value);
			num = 20;
		}
	}

	private static void Cyb1Q3kXRk()
	{
		int num = 10;
		List<string>.Enumerator enumerator = default;
		Helper_File.KCS_File_Object kCS_File_Object = default;
		int num7 = default;
		bool flag3 = default;
		uint num5 = default;
		string current = default;
		string text = default;
		bool flag2 = default;
		int num9 = default;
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
							goto case 5;
						}
						return;
					case 22:
						try
						{
							enumerator = kCS_File_Object.xlist.GetEnumerator();
							int num4 = 52;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num7 != 85)
									{
										if (num7 == 1065)
										{
											goto IL_00d2;
										}
										goto case 19;
									}
									goto case 0;
								case 56:
									if (!flag3)
									{
										num4 = 34;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
										{
											num4 = 2;
										}
										continue;
									}
									break;
								case 19:
								case 63:
									if (num5 != 1863199722)
									{
										num4 = 66;
										continue;
									}
									goto case 74;
								case 43:
									xlist_beam = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 68;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num4 = 51;
									}
									continue;
								case 8:
								case 61:
									num5 = _003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(text);
									num4 = 21;
									continue;
								case 67:
									xlist_column = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 55;
									continue;
								case 50:
									if (num5 != 1105666343)
									{
										num4 = 70;
										continue;
									}
									goto case 64;
								case 60:
									xlist_axis = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 11;
									continue;
								case 37:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E65598 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 7;
										continue;
									}
									goto case 60;
								case 53:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6911BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num6 = 45;
										goto IL_00ce;
									}
									goto case 51;
								case 51:
									xlist_axis_arc = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
									{
										num4 = 17;
									}
									continue;
								case 9:
								case 26:
									xlist_border = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 65;
									continue;
								case 30:
								case 31:
									if (num5 != 4241544246u)
									{
										num4 = 44;
										continue;
									}
									goto case 1;
								case 47:
									if (num5 != 3566641485u)
									{
										num4 = 46;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
										{
											num4 = 65;
										}
										continue;
									}
									goto case 17;
								case 1:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -51694863 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 62;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
									{
										num4 = 16;
									}
									continue;
								case 5:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA05FE5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 33;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
									{
										num4 = 18;
									}
									continue;
								case 40:
									text = kCS_File_Object.Get_TableName(current);
									num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
									{
										num4 = 58;
									}
									continue;
								case 4:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAD3B8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
										{
											num4 = 2;
										}
										continue;
									}
									goto case 0;
								case 6:
								case 23:
									xlist_lkt = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 49;
									continue;
								case 58:
									flag2 = kCS_File_Object.Check_TableName(current);
									num4 = 33;
									continue;
								case 39:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997B199 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 26;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
									{
										num4 = 10;
									}
									continue;
								case 22:
								case 66:
									if (num5 != 1882355188)
									{
										num6 = 34;
										goto IL_00ce;
									}
									goto case 37;
								case 20:
								case 46:
									if (num5 != 3643886984u)
									{
										num4 = 31;
										continue;
									}
									goto case 5;
								case 59:
									xlist_wall_arc = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 36;
									continue;
								case 48:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6FEDB5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 62;
										continue;
									}
									goto case 43;
								case 38:
									if (num5 > 1349408634)
									{
										num4 = 40;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
										{
											num4 = 63;
										}
										continue;
									}
									goto case 50;
								case 77:
									if (num5 != 2897746943u)
									{
										num4 = 12;
										continue;
									}
									goto case 53;
								case 28:
									if (num5 <= 3206729244u)
									{
										num4 = 77;
										continue;
									}
									goto case 47;
								case 74:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6755A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 10;
										continue;
									}
									goto case 59;
								case 0:
								case 7:
								case 10:
								case 11:
								case 13:
								case 14:
								case 15:
								case 24:
								case 25:
								case 29:
								case 32:
								case 36:
								case 41:
								case 42:
								case 44:
								case 45:
								case 49:
								case 52:
								case 55:
								case 57:
								case 62:
								case 65:
								case 68:
								case 69:
								case 71:
								case 73:
									flag3 = enumerator.MoveNext();
									num4 = 56;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
									{
										num4 = 54;
									}
									continue;
								case 12:
								case 72:
									if (num5 != 3206729244u)
									{
										num4 = 69;
										continue;
									}
									goto case 4;
								case 33:
									if (!flag2)
									{
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
										{
											num4 = 31;
										}
										continue;
									}
									goto case 40;
								case 64:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31379704 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 25;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
										{
											num4 = 37;
										}
										continue;
									}
									goto case 67;
								case 70:
								case 76:
									if (num5 != 1349408634)
									{
										num4 = 14;
										continue;
									}
									goto case 48;
								case 27:
									xlist_pile = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 42;
									continue;
								case 3:
								case 34:
									if (num5 != 1995654199)
									{
										num6 = 32;
										goto IL_00ce;
									}
									goto case 39;
								case 21:
									if (num5 <= 1995654199)
									{
										num4 = 38;
										continue;
									}
									goto case 28;
								case 18:
								case 35:
									xlist_column_arc = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num6 = 85;
									goto IL_00ce;
								case 16:
								case 54:
									xlist_door_arc = clsFunc_JSON.JSON_Convert_StringToClass<List<string>>(current);
									num4 = 29;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
									{
										num4 = 37;
									}
									continue;
								case 17:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73016274 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 52;
										continue;
									}
									goto case 27;
								case 75:
									break;
								case 2:
									return;
									IL_00d2:
									num4 = num7;
									continue;
									IL_00ce:
									num7 = num6;
									goto IL_00d2;
								}
								current = enumerator.Current;
								num4 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
								{
									num4 = 58;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num8 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
							{
								num8 = 0;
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
					case 19:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto case 5;
					case 6:
						flag = kCS_File_Object.xlist.Count == 0;
						num3 = 19;
						continue;
					case 17:
						xlist_beam = new List<string>();
						num = 15;
						break;
					case 14:
						kCS_File_Object.Load();
						num3 = 6;
						continue;
					case 18:
						xlist_column_arc = new List<string>();
						num = 7;
						break;
					case 9:
						xlist_axis_arc = new List<string>();
						num3 = 20;
						continue;
					case 20:
						xlist_column = new List<string>();
						num3 = 18;
						continue;
					case 11:
						xlist_door_arc = new List<string>();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 12;
						}
						continue;
					case 13:
						xlist_lkt = new List<string>();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						xlist_lkt = new List<string> { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB132 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62) };
						num = 29;
						break;
					case 16:
						xlist_beam = new List<string>
						{
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AB06 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x2A1D72AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea)
						};
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						text = "";
						num3 = 22;
						continue;
					case 4:
						xlist_pile = new List<string> { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x46A8E29 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6) };
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 2;
						}
						continue;
					case 21:
						xlist_border = new List<string>();
						num3 = 17;
						continue;
					case 10:
						xlist_axis = new List<string>();
						num3 = 9;
						continue;
					case 3:
						xlist_axis = new List<string> { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62F30 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30) };
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 12;
						}
						continue;
					case 8:
						xlist_border = new List<string> { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4577 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5) };
						num3 = 16;
						continue;
					case 7:
						xlist_wall_arc = new List<string>();
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 16;
						}
						continue;
					case 12:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_path);
						num3 = 14;
						continue;
					case 1:
						return;
					case 0:
						xlist_column = new List<string> { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BF6C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da) };
						num3 = 8;
						continue;
					case 15:
						xlist_pile = new List<string>();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 26;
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

	private static void Save()
	{
		int num = 21;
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
						if (num2 != 28)
						{
							if (num2 == 1009)
							{
								goto end_IL_0014;
							}
							goto case 12;
						}
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_pile));
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 17;
						}
						continue;
					case 18:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6FEDD5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106));
						num3 = 4;
						continue;
					case 2:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_wall_arc));
						num3 = 8;
						continue;
					case 8:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D49DA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea));
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_column_arc));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 9;
						}
						continue;
					case 15:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31329CA7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c));
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 4;
						}
						continue;
					case 19:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_axis));
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 18;
						}
						continue;
					case 4:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_axis_arc));
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 20;
						}
						continue;
					case 16:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28554272 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0));
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211FF61 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
						num3 = 7;
						continue;
					case 10:
						kCS_File_Object.Save();
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 13;
						}
						continue;
					case 0:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_beam));
						num3 = 11;
						continue;
					case 9:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F713C0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122));
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 12;
						}
						continue;
					case 14:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_border));
						num3 = 9;
						continue;
					case 5:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_lkt));
						num = 3;
						break;
					case 7:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_door_arc));
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 15;
						}
						continue;
					case 21:
						kCS_File_Object = new Helper_File.KCS_File_Object(file_path);
						num = 20;
						break;
					case 13:
						return;
					case 12:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(xlist_column));
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 28;
						}
						continue;
					case 11:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAD3A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62));
						num = 28;
						break;
					case 17:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0C994 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763));
						num3 = 5;
						continue;
					case 1:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x144867A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118));
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 2;
						}
						continue;
					case 20:
						kCS_File_Object.Add_TableName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E573D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c));
						num3 = 19;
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

	internal static bool Ehx1oPTGDBEH8GIMGCKg()
	{
		return syLRM4TGEUPVqrAnuIGL == null;
	}

	internal static KCS_Layer_Config DgyIgiTGRH7HcU6m8E3u()
	{
		return syLRM4TGEUPVqrAnuIGL;
	}
}
