using CYJNnyMJ6nK08TNYbtw;
using Microsoft.Win32;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsRegistry
{
	public static string KCS_Root_Key;

	private static clsRegistry MXhw5VTQC5cfm1Hx4uoV;

	static clsRegistry()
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
						if (num2 == 10)
						{
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num = 2;
							break;
						}
						goto end_IL_0014;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num = 4;
						}
						break;
					case 0:
						return;
					case 3:
						KCS_Root_Key = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888505C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 3;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 991)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public clsRegistry()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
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

	public static void Registry_KCS_Save_Key_Ex(string key, string value)
	{
		int num = 2;
		bool flag = default;
		RegistryKey registryKey = default;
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
							goto case 0;
						}
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						goto case 3;
					case 0:
					case 5:
						FCILsNTyl5ZLbmkfZSLg.DwUTAOlWLtI(registryKey, key, value, RegistryValueKind.String, FCILsNTyl5ZLbmkfZSLg.fUgTyWwDKZE);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 4;
						}
						continue;
					case 6:
						registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, KCS_Root_Key, true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, KCS_Root_Key, true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						tnnraNTyJ1yVUtiYE1dB.DwUTAOlWLtI(Registry.CurrentUser, KCS_Root_Key, tnnraNTyJ1yVUtiYE1dB.uiHTyFLBbpu);
						num3 = 6;
						continue;
					case 4:
						return;
					case 1:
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
			flag = registryKey == null;
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
			{
				num = 2;
			}
		}
	}

	public static string Registry_KCS_Load_Key_Ex(string key)
	{
		int num = 4;
		bool flag = default;
		string text = default;
		string result = default;
		RegistryKey registryKey = default;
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
							goto case 9;
						}
						if (!flag)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 6;
					case 4:
						text = "";
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 11;
						}
						continue;
					case 6:
						result = text;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 12;
						}
						continue;
					case 9:
						result = text;
						num = 7;
						break;
					case 1:
					case 5:
					case 7:
						return result;
					case 2:
					case 8:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(gjmcO9TyPX569HDH00Tb.DwUTAOlWLtI(registryKey, key, "", gjmcO9TyPX569HDH00Tb.cIKTySI9Ewb), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 9;
						continue;
					case 0:
						flag = registryKey == null;
						num = 16;
						break;
					case 3:
						registryKey = lvuifuTHTx8ONXZCdxSW.DwUTAOlWLtI(Registry.CurrentUser, KCS_Root_Key, lvuifuTHTx8ONXZCdxSW.qnJTHwka8Vf);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 6;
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

	public static bool Check_Registry_KCS_Exit()
	{
		int num = 3;
		bool flag = default;
		RegistryKey registryKey = default;
		bool result = default;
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
						if (num2 == 13)
						{
							flag = registryKey == null;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto IL_0043;
					case 4:
						result = false;
						num3 = 2;
						continue;
					case 6:
						result = true;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						if (flag)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 6;
					case 3:
						goto end_IL_0010;
					case 1:
					case 2:
					case 5:
						break;
					}
					goto IL_0118;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_0118;
					IL_0118:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, KCS_Root_Key, true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
			num = 13;
		}
	}

	private static void Twv12m7aZj()
	{
		int num = 2;
		RegistryKey registryKey = default;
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
						hZnJqLTiovA6QiDCR89Q.DwUTAOlWLtI(registryKey, hZnJqLTiovA6QiDCR89Q.vFfTiIhgA9J);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
						return;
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
						tF2YxmTiTCUvAndDvxcI.DwUTAOlWLtI(registryKey, clsSYS_VAR.SYS_REG_Soft_Name, w81AG0T5MqEGeliLh7o0.DwUTAOlWLtI(ADqQHJTyzIa1ShOttBpT.DwUTAOlWLtI(ADqQHJTyzIa1ShOttBpT.y4rTiAqJm3O), w81AG0T5MqEGeliLh7o0.TiyT5vi7hyX), tF2YxmTiTCUvAndDvxcI.vxfTiw8ENS8);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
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
			registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D6D38 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
			num = 9;
		}
	}

	private static void rie1KQ5XPt()
	{
		int num = 2;
		RegistryKey registryKey = default;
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
					case 1:
						rVLeTMTih7p38MtZel5y.DwUTAOlWLtI(registryKey, clsSYS_VAR.SYS_REG_Soft_Name, rVLeTMTih7p38MtZel5y.wodTi9GAh5b);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						goto end_IL_0010;
					case 2:
						{
							registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -553715644 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						end_IL_0014:
						break;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			hZnJqLTiovA6QiDCR89Q.DwUTAOlWLtI(registryKey, hZnJqLTiovA6QiDCR89Q.vFfTiIhgA9J);
			num = 9;
		}
	}

	private static bool pGO1p8K2ER()
	{
		int num = 3;
		bool result = default;
		bool flag = default;
		RegistryKey registryKey = default;
		bool flag2 = default;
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
							goto case 3;
						}
						result = flag;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 11;
						}
						continue;
					case 5:
					case 6:
						hZnJqLTiovA6QiDCR89Q.DwUTAOlWLtI(registryKey, hZnJqLTiovA6QiDCR89Q.vFfTiIhgA9J);
						num = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num = 16;
						}
						break;
					case 0:
						flag = true;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 5;
						}
						continue;
					case 8:
						if (!flag2)
						{
							num = 7;
							break;
						}
						goto case 0;
					case 3:
						registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0E29E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
						num3 = 2;
						continue;
					case 2:
						flag2 = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(vUHuy9THoOMNoZetntVa.DwUTAOlWLtI(registryKey, clsSYS_VAR.SYS_REG_Soft_Name, vUHuy9THoOMNoZetntVa.lYGTHIv0I5T), null, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
						num3 = 8;
						continue;
					case 7:
					case 9:
						flag = false;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
					case 4:
						return result;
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

	private static string Der1VHNeRJ()
	{
		int num = 5;
		RegistryKey registryKey = default;
		bool flag = default;
		string result = default;
		string text = default;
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
							goto case 6;
						}
						registryKey = bC4QdtT5PLwGRSLyM3lU.DwUTAOlWLtI(Registry.CurrentUser, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F266940 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), true, bC4QdtT5PLwGRSLyM3lU.DKpT5SOrrvi);
						num3 = 2;
						continue;
					case 2:
						flag = iCGVg8Tij1cFGP2NyT6m.DwUTAOlWLtI(vUHuy9THoOMNoZetntVa.DwUTAOlWLtI(registryKey, clsSYS_VAR.SYS_REG_Soft_Name, vUHuy9THoOMNoZetntVa.lYGTHIv0I5T), null, false, iCGVg8Tij1cFGP2NyT6m.dNOTi5tct3m);
						num3 = 4;
						continue;
					case 0:
						result = text;
						num = 3;
						break;
					case 5:
						text = "";
						num = 14;
						break;
					case 6:
						hZnJqLTiovA6QiDCR89Q.DwUTAOlWLtI(registryKey, hZnJqLTiovA6QiDCR89Q.vFfTiIhgA9J);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(vUHuy9THoOMNoZetntVa.DwUTAOlWLtI(registryKey, clsSYS_VAR.SYS_REG_Soft_Name, vUHuy9THoOMNoZetntVa.lYGTHIv0I5T), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num = 6;
						break;
					case 3:
					case 7:
						return result;
					case 4:
						if (flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 6;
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

	public static void REG_Check_Start_with_Window(bool is_make_StartWithWindow = true, bool is_CreateNew_EventIfExist = false)
	{
		int num = 11;
		bool flag2 = default;
		string text = default;
		bool flag4 = default;
		bool flag3 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						flag2 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, w81AG0T5MqEGeliLh7o0.DwUTAOlWLtI(ADqQHJTyzIa1ShOttBpT.DwUTAOlWLtI(ADqQHJTyzIa1ShOttBpT.y4rTiAqJm3O), w81AG0T5MqEGeliLh7o0.TiyT5vi7hyX), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & is_CreateNew_EventIfExist;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 6;
						}
						continue;
					case 9:
						return;
					case 5:
						if (flag4)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
							{
								num3 = 8;
							}
							continue;
						}
						return;
					case 11:
						flag3 = is_make_StartWithWindow;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						Twv12m7aZj();
						num3 = 9;
						continue;
					case 15:
						text = Der1VHNeRJ();
						num3 = 12;
						continue;
					case 3:
						return;
					case 16:
						return;
					case 12:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
					case 14:
						flag4 = pGO1p8K2ER();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 5;
						}
						continue;
					case 13:
						rie1KQ5XPt();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 1;
						}
						continue;
					case 8:
						rie1KQ5XPt();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
						{
							num3 = 12;
						}
						continue;
					case 7:
						Twv12m7aZj();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 0;
						}
						continue;
					case 10:
						if (!flag3)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 14;
							}
							continue;
						}
						goto case 15;
					case 6:
						if (!flag2)
						{
							return;
						}
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
						if (flag)
						{
							break;
						}
						goto case 7;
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
			num = 23;
		}
	}

	internal static bool cMZ0R8TQBfWyN3PAoLUm()
	{
		return MXhw5VTQC5cfm1Hx4uoV == null;
	}

	internal static clsRegistry skdaY7TQbjcce6IMbbGw()
	{
		return MXhw5VTQC5cfm1Hx4uoV;
	}
}
