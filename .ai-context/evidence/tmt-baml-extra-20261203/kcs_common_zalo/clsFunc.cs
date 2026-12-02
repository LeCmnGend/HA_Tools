using CYJNnyMJ6nK08TNYbtw;
using L1wy0vBY2FQ5m29mSwb;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using qbVVTaBEIbrGXNoOTYJ;

namespace kcs_common_zalo;

public class clsFunc
{
	public const int SYS_ID_Zalo_ZNS_Reponse_000_OK = 0;

	public const int SYS_ID_Zalo_ZNS_Reponse_108_SoDienThoaiKhongDung = -108;

	public const int SYS_ID_Zalo_ZNS_Reponse_118_SoDienThoaiChuaDangKyZalo = -118;

	public const int SYS_ID_Zalo_ZNS_Reponse_124_AccessTokenInvalid = -124;

	public const int SYS_ID_Zalo_ZNS_Reponse_999_Khong_Lay_Duoc_AccessToken = 999;

	public const string SYS_TEXT_Zalo_ZNS_Reponse_108_SoDienThoaiKhongDung = "Số điện thoại không tồn tại !";

	public const string SYS_TEXT_Zalo_ZNS_Reponse_118_SoDienThoaiChuaDangKyZalo = "Số điện thoại chưa đăng ký Zalo !";

	public const string SYS_TEXT_Zalo_ZNS_Reponse_124_AccessTokenInvalid = "Không kết nối được với Zalo !";

	public const string SYS_TEXT_Zalo_ZNS_Reponse_999_Khong_Lay_Duoc_AccessToken = "Mang đăng ký đang bị lỗi !";

	internal static clsFunc dT2YPYw28FKP1NL4HKiK;

	public clsFunc()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
		{
			num = 1;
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

	public static string Return_Zalo_Reponse_Error(int error_id)
	{
		int num = 2;
		string result = default;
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
					result = cHZwRnBcoqZ8GJUnDEG.k7aBDBSidN(error_id);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
					{
						num2 = 6;
					}
					continue;
				case 0:
				case 1:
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
				return result;
			}
		}
	}

	public static int Zalo_Send_ZNS_OTP(string phone, string otp)
	{
		int num = 10;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		string text = default;
		int result = default;
		string template_id = default;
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
							goto case 0;
						}
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 12;
						}
						continue;
					case 10:
						text = s0Ts31BRTRMpTP4ZeR6.KyQBmPnoAn();
						num3 = 9;
						continue;
					case 4:
						result = clsFunc_Net.Http_Zalo_Send_ZNS(text, phone, template_id, kCS_DATA_Tag_Object);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
					case 2:
					case 3:
						return result;
					case 8:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2102183 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), otp);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 16;
						}
						continue;
					case 5:
						result = 999;
						num = 2;
						break;
					case 1:
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						goto case 5;
					case 9:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
					case 7:
						template_id = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7300BCCC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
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

	static clsFunc()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool FpQGShw2UE9qtJLDM0xk()
	{
		return dT2YPYw28FKP1NL4HKiK == null;
	}

	internal static clsFunc oUeMZdw2Lg23ZZmWxB4b()
	{
		return dT2YPYw28FKP1NL4HKiK;
	}
}
