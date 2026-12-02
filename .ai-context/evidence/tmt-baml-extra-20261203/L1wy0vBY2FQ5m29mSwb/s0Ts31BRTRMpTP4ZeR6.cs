using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using PUcWlSBqeq8ZliWFcah;
using kcs_common;
using kcs_common_zalo;

namespace L1wy0vBY2FQ5m29mSwb;

[StandardModule]
internal sealed class s0Ts31BRTRMpTP4ZeR6
{
	private static s0Ts31BRTRMpTP4ZeR6 cFX9Igw2QGNEO4aRenLE;

	public static string KyQBmPnoAn()
	{
		int num = 3;
		string result = default;
		bool flag = default;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		bool flag2 = default;
		string text = default;
		string new_value = default;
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
						if (num2 != 21 && num2 == 1002)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 7:
					case 10:
						result = "";
						num3 = 4;
						continue;
					case 6:
						if (!flag)
						{
							num3 = 7;
							continue;
						}
						goto case 9;
					case 2:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 14:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 5;
						}
						continue;
					case 5:
						if (flag2)
						{
							num = 13;
							break;
						}
						goto case 0;
					case 9:
						result = clsFunc_JSON.Return_JSON_data_from_result(text);
						num = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num = 21;
						}
						break;
					case 4:
					case 8:
					case 12:
						return result;
					case 13:
						flag = clsFunc_JSON.Return_JSON_status_from_result(text);
						num = 6;
						break;
					case 3:
						new_value = kcs_common_zalo.Helper_Func.md5(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(kcs_common_zalo.molKCS_Ext_Datetime.KCS_StandardDateFormat(H9YqLqTxLHdI6Ki3hlV3.DwUTAOlWLtI(H9YqLqTxLHdI6Ki3hlV3.XlFTxXxGS9H)), clsSYS_VAR.SYS_Protect_Key_v3, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						result = "";
						num3 = 12;
						continue;
					case 1:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BE939 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), new_value);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 11;
						}
						continue;
					case 11:
						text = clsFunc_Net.Http_Post_Command(xnYcSIBtLloL5PXbQTE.SYS_Link_API_KCM_Get_Zalo_Access_Token, kCS_DATA_Tag_Object);
						num3 = 14;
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

	static s0Ts31BRTRMpTP4ZeR6()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool vgWeVLw2G1fo75CtxlWX()
	{
		return cFX9Igw2QGNEO4aRenLE == null;
	}

	internal static s0Ts31BRTRMpTP4ZeR6 QFZqk2w2JnfbkWrisDNH()
	{
		return cFX9Igw2QGNEO4aRenLE;
	}
}
