using System;
using System.Linq;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using UHLPp69FunkMNdfLo00;
using kcs_lisence_wpf;
using kcs_login;
using mwYqGe5TM9q7GhtJ8kF;

namespace OJpX3Ej5IhmjTgTU4oL;

[StandardModule]
internal sealed class rUEdUkjjayP3kyaNoM3
{
	internal static rUEdUkjjayP3kyaNoM3 e9biIGTUPOv5JpValIIB;

	public static clsLisence.cSTR_LISENCE_CHECK_RESULT R4TjHtP9PS(bool P_0)
	{
		int num = 5;
		bool flag = default;
		clsLisence.cSTR_LISENCE_CHECK_RESULT cSTR_LISENCE_CHECK_RESULT = default;
		clsLisence.cSTR_LISENCE_CHECK_RESULT result = default;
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
							goto case 1;
						}
						flag = !cSTR_LISENCE_CHECK_RESULT.check & P_0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
					case 2:
						return result;
					case 5:
						break;
					case 3:
						result = cSTR_LISENCE_CHECK_RESULT;
						num3 = 2;
						continue;
					case 4:
						cSTR_LISENCE_CHECK_RESULT.Show_Error();
						num3 = 3;
						continue;
					case 0:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto case 3;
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
			cSTR_LISENCE_CHECK_RESULT = YdqjNiiJcn();
			num = 12;
		}
	}

	public static clsLisence.cSTR_LISENCE_CHECK_RESULT YdqjNiiJcn()
	{
		int num = 20;
		clsLisence.cSTR_LISENCE_CHECK_RESULT cSTR_LISENCE_CHECK_RESULT = default;
		int num4 = default;
		bool flag = default;
		clsLisence.cSTR_LISENCE_CHECK_RESULT result = default;
		int[] source = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int[] array;
					switch (num3)
					{
					default:
						if (num2 != 30)
						{
							if (num2 == 1011)
							{
								goto end_IL_0014;
							}
							goto case 15;
						}
						clsLogin_Lisence.SYS_Login_Info_Lisence.Load();
						num3 = 15;
						continue;
					case 9:
						cSTR_LISENCE_CHECK_RESULT.error_id = num4;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 23;
						}
						continue;
					case 6:
						switch (num4)
						{
						case 45:
							goto IL_010b;
						case 42:
							goto IL_02a9;
						case 41:
						case 43:
						case 44:
							goto IL_02f8;
						}
						num3 = 3;
						continue;
					case 1:
					case 21:
						goto IL_010b;
					case 3:
					case 5:
						if (num4 != 59)
						{
							num3 = 2;
							continue;
						}
						goto IL_02f8;
					case 20:
						num4 = o78nLW9JNW4AlMU3E2L.v3uj9pY92Z(rwYmEr5AxhVxwuH0i1t.SYS_INPUT.Modul_ID);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 19;
						}
						continue;
					case 22:
						if (flag)
						{
							num = 21;
							break;
						}
						goto case 9;
					case 13:
					case 17:
						return result;
					case 4:
					case 7:
					case 10:
					case 12:
					case 23:
						result = cSTR_LISENCE_CHECK_RESULT;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 17;
						}
						continue;
					case 15:
						clsLogin_Lisence.SYS_Login_Info_Lisence.H_Lisence_Expdate = o78nLW9JNW4AlMU3E2L.Dongle_Time_Expiry;
						num3 = 8;
						continue;
					case 19:
						cSTR_LISENCE_CHECK_RESULT = new clsLisence.cSTR_LISENCE_CHECK_RESULT
						{
							check = false,
							edate = "",
							api_token = "",
							error_id = 0
						};
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
					case 11:
						cSTR_LISENCE_CHECK_RESULT.error_id = 59;
						num3 = 10;
						continue;
					case 16:
						goto IL_02a9;
					case 18:
						cSTR_LISENCE_CHECK_RESULT.edate = o78nLW9JNW4AlMU3E2L.Dongle_Time_Expiry;
						num = 30;
						break;
					case 14:
						goto IL_02f8;
					case 0:
						flag = source.Contains(rwYmEr5AxhVxwuH0i1t.SYS_INPUT.Modul_ID);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 8;
						}
						continue;
					case 8:
						{
							clsLogin_Lisence.SYS_Login_Info_Lisence.Save();
							num3 = 7;
							continue;
						}
						IL_02f8:
						cSTR_LISENCE_CHECK_RESULT.error_id = num4;
						num3 = 4;
						continue;
						IL_02a9:
						array = new int[3];
						Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array, __ldtoken(_003CPrivateImplementationDetails_003E_007B5C480C35_002DA139_002D4E59_002DB284_002D6F59BAE19F05_007D.AC75FE9D6D08972BF18B325F8AD4B6F3F308B173B04FD52376E103DB72DC13E0), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
						source = array;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 0;
						}
						continue;
						IL_010b:
						cSTR_LISENCE_CHECK_RESULT.check = true;
						num3 = 18;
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

	public static string QWPj14roXV()
	{
		int num = 1;
		int num5 = default;
		string text = default;
		string result = default;
		int num8 = default;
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
				case 1:
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					try
					{
						uint num3 = o78nLW9JNW4AlMU3E2L.ANOjTM0B96();
						int num4 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num4 = 7;
						}
						while (true)
						{
							switch (num4)
							{
							default:
								if (num5 != 10)
								{
									if (num5 == 990)
									{
										goto IL_008e;
									}
									goto case 2;
								}
								goto end_IL_0092;
							case 0:
								text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1BADC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), o78nLW9JNW4AlMU3E2L.hlkjItIxgV(num3), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
								num4 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
								{
									num4 = 2;
								}
								break;
							case 2:
							{
								result = text;
								int num6 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
								{
									num6 = 10;
								}
								num5 = num6;
								goto IL_008e;
							}
							case 1:
								{
									text = gtpBFSTxjC1rGmchYAIk.DwUTAOlWLtI(ref num3, gtpBFSTxjC1rGmchYAIk.AJmTx5jp3g6);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num4 = 7;
									}
									break;
								}
								IL_008e:
								num4 = num5;
								break;
							}
							continue;
							end_IL_0092:
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num7 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num7 = 2;
						}
						while (true)
						{
							switch (num7)
							{
							default:
								if (num8 == 990)
								{
									num7 = num8;
									continue;
								}
								break;
							case 0:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
								{
									num7 = 1;
								}
								continue;
							case 2:
								break;
							case 1:
								goto end_IL_01b1;
							}
							result = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E892F7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
							num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num7 = 2;
							}
							continue;
							end_IL_01b1:
							break;
						}
					}
					break;
				case 2:
					break;
				}
				return result;
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static rUEdUkjjayP3kyaNoM3()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool g83soKTUSMPNjlZHUN9R()
	{
		return e9biIGTUPOv5JpValIIB == null;
	}

	internal static rUEdUkjjayP3kyaNoM3 E1kOn0TUzhelJqqEAlQI()
	{
		return e9biIGTUPOv5JpValIIB;
	}
}
