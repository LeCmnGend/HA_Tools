using CYJNnyMJ6nK08TNYbtw;
using Dql0Wtjzt40icoB6Tkx;
using OJpX3Ej5IhmjTgTU4oL;
using PDLWYNjEA2vyMjnNITk;
using UHLPp69FunkMNdfLo00;
using WRGt9AjbjsGmZVUYUTF;
using b3vSW1gwF4lElEDwdse;
using fbNsTSj7WjO4QUZcTgQ;
using kcs_common;
using kcs_lisence_wpf;
using kcs_login;
using mwYqGe5TM9q7GhtJ8kF;
using wcRvwqjdP7ZqA7F3jib;

namespace kcs_lisence;

public class clsMain
{
	internal static clsMain GouuJaTLoiwRq6vommJD;

	public clsMain()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 3;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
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

	public static kcs_lisence_wpf.clsLisence.cSTR_LISENCE_CHECK_RESULT Check_Lisence(string Shortname, string Fullname, string SoftFullID, bool isCanPassWhenOffline, bool isBuzz)
	{
		int num = 10;
		int num4 = default;
		kcs_lisence_wpf.clsLisence.cSTR_LISENCE_CHECK_RESULT result = default;
		kcs_lisence_wpf.clsLisence.cSTR_LISENCE_CHECK_RESULT cSTR_LISENCE_CHECK_RESULT = default;
		bool flag = default;
		int a_Lisence_Mode = default;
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
						if (num2 != 25)
						{
							if (num2 == 1006)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						goto case 13;
					case 15:
						num4 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(taVZn3TjgUwPtm2WiR8k.DwUTAOlWLtI(SoftFullID, 2, taVZn3TjgUwPtm2WiR8k.k9TTjdep5mP), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 17;
						continue;
					case 13:
						return result;
					case 16:
						cSTR_LISENCE_CHECK_RESULT = rUEdUkjjayP3kyaNoM3.R4TjHtP9PS(isBuzz);
						num3 = 6;
						continue;
					case 8:
						if (flag)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 22;
							}
							continue;
						}
						goto case 3;
					case 9:
						clsLogin_Lisence.SYS_Login_Info_Lisence.Load();
						num3 = 15;
						continue;
					case 0:
						switch (a_Lisence_Mode)
						{
						case 3:
							break;
						default:
							goto IL_0133;
						case 1:
							goto IL_01a1;
						case 2:
							goto IL_01f3;
						}
						goto case 16;
					case 3:
						cSTR_LISENCE_CHECK_RESULT = KCG61Uj4CF4fMrmWTDu.igfjymUXha(isBuzz);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 18;
						}
						continue;
					case 10:
						cSTR_LISENCE_CHECK_RESULT = new kcs_lisence_wpf.clsLisence.cSTR_LISENCE_CHECK_RESULT
						{
							check = false,
							edate = "",
							api_token = "",
							error_id = 0
						};
						num3 = 9;
						continue;
					case 7:
					case 12:
					case 14:
						goto IL_01a1;
					case 2:
					case 4:
					case 6:
					case 18:
						result = cSTR_LISENCE_CHECK_RESULT;
						num = 25;
						break;
					case 5:
						Lv9AaWjg6sKr9qjiWq1.dxnjWWeUEb();
						num = 3;
						break;
					case 11:
						goto IL_01f3;
					case 1:
						a_Lisence_Mode = clsLogin_Lisence.SYS_Login_Info_Lisence.A_Lisence_Mode;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 23;
						}
						continue;
					case 17:
						{
							rwYmEr5AxhVxwuH0i1t.SYS_INPUT = new dP5rqQjSlKkckIf5gVI.T3eenVNakH9DdiGuqdm(Shortname, Fullname, num4);
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						IL_01f3:
						cSTR_LISENCE_CHECK_RESULT = kcs_lisence_wpf.clsLisence.Check_Lisence_Online(isCanPassWhenOffline, isBuzz);
						num3 = 2;
						continue;
						IL_01a1:
						flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(rwYmEr5AxhVxwuH0i1t.SYS_HDD_Info_ID_Array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 8;
						}
						continue;
						IL_0133:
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

	public static clsSYS_TYPE.STR_LISENCE_CHECK_RESULT Check_Lisence_Free(string NameFoCheck, bool isBuzz)
	{
		int num = 4;
		clsSYS_TYPE.STR_LISENCE_CHECK_RESULT result = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						rwYmEr5AxhVxwuH0i1t.SYS_INPUT.Shortname = NameFoCheck;
						num = 2;
						break;
					case 0:
						result = sTR_LISENCE_CHECK_RESULT;
						num = 5;
						break;
					case 2:
						Lv9AaWjg6sKr9qjiWq1.dxnjWWeUEb();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						sTR_LISENCE_CHECK_RESULT = new clsSYS_TYPE.STR_LISENCE_CHECK_RESULT(new_check: false, "", 0);
						num = 12;
						break;
					case 3:
						sTR_LISENCE_CHECK_RESULT = tTYEo4jBqMad4pwbtt5.rrojKM4kgN(isBuzz);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
					case 5:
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

	public static string Get_Dongle_Expdate()
	{
		int num = 3;
		bool flag = default;
		int num4 = default;
		string text = default;
		string result = default;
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
							goto case 3;
						}
						flag = num4 > 0;
						num3 = 4;
						continue;
					case 1:
						text = o78nLW9JNW4AlMU3E2L.hlkjItIxgV(num4);
						num3 = 6;
						continue;
					case 6:
					case 7:
						result = text;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 10;
						}
						continue;
					case 4:
						if (!flag)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 1;
					case 3:
						text = "";
						num3 = 2;
						continue;
					case 2:
						break;
					case 0:
					case 5:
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
			num4 = checked((int)o78nLW9JNW4AlMU3E2L.ANOjTM0B96());
			num = 14;
		}
	}

	public static void Get_HDD_Output_Info()
	{
		int num = 2;
		string xText = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					kcs_common.clsFunc.MsgBox_Thong_bao(xText);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					return;
				case 2:
					xText = Lv9AaWjg6sKr9qjiWq1.aHojPh7xI2();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
					{
						num2 = 2;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	public static void Get_Dongle_Output_Info()
	{
		int num = 1;
		string xText = default;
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
					goto case 1;
				case 1:
					xText = rUEdUkjjayP3kyaNoM3.QWPj14roXV();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
					{
						num2 = 4;
					}
					break;
				case 2:
					return;
				case 0:
					kcs_common.clsFunc.MsgBox_Thong_bao(xText);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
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

	public static string Get_News()
	{
		int num = 1;
		string result = default;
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
					goto case 1;
				case 1:
					result = A7jEI8jcvmrX2lJ0EHG.fEujsDU15q();
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					return result;
				}
				break;
			}
		}
	}

	public static string Check_Update()
	{
		int num = 1;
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
				case 1:
					result = A7jEI8jcvmrX2lJ0EHG.H6tja0inUi();
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0083;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0083;
				IL_0083:
				return result;
			}
		}
	}

	public static void KCS_Inside_Count()
	{
		int num = 1;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					A7jEI8jcvmrX2lJ0EHG.yINjMGASwl();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					return;
				}
				break;
			}
		}
		while (num == 989);
	}

	public static void KCS_Soft_Counter(string REG_Soft_Name)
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
					A7jEI8jcvmrX2lJ0EHG.m5ojvqDGud(REG_Soft_Name);
					num2 = 4;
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

	static clsMain()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool nasdkETLIuagmBukjSur()
	{
		return GouuJaTLoiwRq6vommJD == null;
	}

	internal static clsMain cHk3kwTLhGQFcqA8R1Nc()
	{
		return GouuJaTLoiwRq6vommJD;
	}
}
