using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using kcs_lisence_wpf;
using kcs_login;

namespace kcs_lisence;

public class clsLisence
{
	internal static clsLisence tYCg2kTUEho0Dm6ia9Cl;

	public clsLisence()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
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

	public static void Set_REG_Name(string Soft_Name, string SoftName_forCheck, string Fullname, string Soft_ID, int Soft_Group, string Main_Caption)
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						return;
					case 3:
						kcs_common.clsSYS_VAR.SYS_REG_Soft_FullName = Fullname;
						num3 = 4;
						continue;
					case 4:
						kcs_common.clsSYS_VAR.SYS_REG_Soft_ID = Soft_ID;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						break;
					case 0:
						kcs_common.clsSYS_VAR.SYS_REG_Soft_Name_forCheck = SoftName_forCheck;
						num3 = 3;
						continue;
					case 1:
						kcs_common.clsSYS_VAR.SYS_REG_Soft_Name = Soft_Name;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						kcs_common.clsSYS_VAR.SYS_REG_Soft_Group = Soft_Group;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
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
			kcs_common.clsSYS_VAR.SYS_Main_Caption = Main_Caption;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
			{
				num = 10;
			}
		}
	}

	public static bool KCS_Check_Lisence_Start()
	{
		int num = 7;
		bool check = default;
		kcs_lisence_wpf.clsLisence.cSTR_LISENCE_CHECK_RESULT cSTR_LISENCE_CHECK_RESULT = default;
		bool flag = default;
		bool isCanPassWhenOffline = default;
		bool isBuzz = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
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
						check = cSTR_LISENCE_CHECK_RESULT.check;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						kcs_common.clsSYS_VAR.SYS_REG_Soft_Name_forCheck = kcs_common.clsSYS_VAR.SYS_REG_Soft_Name;
						num3 = 9;
						continue;
					case 8:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 4;
					case 7:
						if (kcs_common.clsSYS_VAR.SYS_REG_Soft_Name_forCheck == null)
						{
							num3 = 6;
							continue;
						}
						goto case 1;
					case 0:
					case 9:
						isCanPassWhenOffline = false;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						break;
					case 5:
					case 10:
						return check;
					case 1:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_REG_Soft_Name_forCheck, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_01c2;
					case 3:
						isBuzz = true;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						{
							num4 = 1;
							goto IL_01c2;
						}
						IL_01c2:
						flag = (byte)num4 != 0;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 10;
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
			cSTR_LISENCE_CHECK_RESULT = clsMain.Check_Lisence(kcs_common.clsSYS_VAR.SYS_REG_Soft_Name, kcs_common.clsSYS_VAR.SYS_REG_Soft_FullName, kcs_common.clsSYS_VAR.SYS_REG_Soft_ID, isCanPassWhenOffline, isBuzz);
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
			{
				num = 17;
			}
		}
	}

	public static bool KCS_Check_Lisence_Silent(bool isCanPassWhenOffline)
	{
		int num = 1;
		bool check = default;
		kcs_lisence_wpf.clsLisence.cSTR_LISENCE_CHECK_RESULT cSTR_LISENCE_CHECK_RESULT = default;
		bool isBuzz = default;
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
						if (num2 != 10)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 3:
						return check;
					case 2:
						break;
					case 0:
						cSTR_LISENCE_CHECK_RESULT = clsMain.Check_Lisence(kcs_common.clsSYS_VAR.SYS_REG_Soft_Name, kcs_common.clsSYS_VAR.SYS_REG_Soft_FullName, kcs_common.clsSYS_VAR.SYS_REG_Soft_ID, isCanPassWhenOffline, isBuzz);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						isBuzz = false;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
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
			while (num2 == 991);
			check = cSTR_LISENCE_CHECK_RESULT.check;
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
			{
				num = 10;
			}
		}
	}

	public static bool KCS_Check_Lisence_Free()
	{
		int num = 2;
		bool check = default;
		bool isBuzz = default;
		clsSYS_TYPE.STR_LISENCE_CHECK_RESULT sTR_LISENCE_CHECK_RESULT = default;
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
							goto IL_0037;
						}
						goto case 3;
					case 3:
						return check;
					case 2:
						isBuzz = true;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						goto end_IL_0010;
					case 1:
						break;
					}
					goto IL_00a7;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00a7;
					IL_00a7:
					sTR_LISENCE_CHECK_RESULT = clsMain.Check_Lisence_Free(kcs_common.clsSYS_VAR.SYS_REG_Soft_Name_forCheck, isBuzz);
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
					{
						num3 = 5;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			check = sTR_LISENCE_CHECK_RESULT.check;
			num = 10;
		}
	}

	public static bool KCS_Check_Lisence_Free_Silent()
	{
		int num = 2;
		bool check = default;
		bool isBuzz = default;
		clsSYS_TYPE.STR_LISENCE_CHECK_RESULT sTR_LISENCE_CHECK_RESULT = default;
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
							goto IL_0037;
						}
						goto case 3;
					case 3:
						return check;
					case 0:
						goto end_IL_0010;
					case 2:
						isBuzz = false;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						break;
					}
					goto IL_0092;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_0092;
					IL_0092:
					sTR_LISENCE_CHECK_RESULT = clsMain.Check_Lisence_Free(kcs_common.clsSYS_VAR.SYS_REG_Soft_Name_forCheck, isBuzz);
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
					{
						num3 = 0;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			check = sTR_LISENCE_CHECK_RESULT.check;
			num = 10;
		}
	}

	public static void KCS_API_Soft_Counter(bool isForCAD = false)
	{
		int num = 9;
		clsKCS_API.STR_KCS_API_Request xrequest = default;
		bool flag = default;
		string query = default;
		clsKCS_API.STR_KCS_API_Request_for_SoftREG sTR_KCS_API_Request_for_SoftREG = default;
		clsKCS_API.clsKCS_API_Object clsKCS_API_Object = default;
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
						xrequest = default;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						return;
					case 12:
						return;
					case 6:
						if (flag)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 11;
					case 0:
						xrequest.query = query;
						num = 3;
						break;
					case 1:
						sTR_KCS_API_Request_for_SoftREG.soft_name = kcs_common.clsSYS_VAR.SYS_REG_Soft_Name;
						num3 = 10;
						continue;
					case 7:
						xrequest.type = clsKCS_API.ENUM_API_RequestType.REG_SoftCounter;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						clsMain.KCS_Soft_Counter(kcs_common.clsSYS_VAR.SYS_REG_Soft_Name);
						num3 = 12;
						continue;
					case 11:
						sTR_KCS_API_Request_for_SoftREG = default;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
					{
						clsKCS_API.STR_KCS_API_Result sTR_KCS_API_Result = clsKCS_API_Object.Call_API(xrequest);
						num3 = 2;
						continue;
					}
					case 10:
						query = clsFunc_JSON.JSON_Convert_Class_to_JSON(sTR_KCS_API_Request_for_SoftREG);
						num3 = 5;
						continue;
					case 9:
						clsLogin_Lisence.SYS_Login_Info_Lisence.Load();
						num = 8;
						break;
					case 8:
						flag = !isForCAD | !clsLogin_Lisence.SYS_Login_Info_Lisence.A_isCadOffline;
						num3 = 6;
						continue;
					case 5:
						clsKCS_API_Object = new clsKCS_API.clsKCS_API_Object(clsKCS_API.ENUM_API_PIPE.KCS_Inside);
						num = 19;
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

	static clsLisence()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool o6rkxLTUD8vnFCDTSeHq()
	{
		return tYCg2kTUEho0Dm6ia9Cl == null;
	}

	internal static clsLisence rgGpTeTURQIZFL7htkMJ()
	{
		return tYCg2kTUEho0Dm6ia9Cl;
	}
}
