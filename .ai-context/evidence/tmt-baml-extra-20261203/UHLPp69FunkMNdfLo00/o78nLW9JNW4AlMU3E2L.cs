using System;
using System.Collections;
using System.Runtime.InteropServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using Securedongle;
using b3vSW1gwF4lElEDwdse;
using lMF28G9nQlot1Jwe2ls;

namespace UHLPp69FunkMNdfLo00;

[StandardModule]
internal sealed class o78nLW9JNW4AlMU3E2L
{
	public struct isEU46NnkLArLjquskV
	{
		public short wYear;

		public short wMonth;

		public short wDayOfWeek;

		public short wDay;

		public short wHour;

		public short wMinute;

		public short wSecond;

		public short wMilliseconds;
	}

	private static ushort SDhandle;

	public static ushort SYS_Dongle_P1;

	public static ushort SYS_Dongle_P2;

	public static string Dongle_Time_Expiry;

	private static ushort p1;

	private static ushort p2;

	private static ushort p3;

	private static ushort p4;

	private static ushort retcode;

	private static uint lp1;

	private static uint lp2;

	private static byte[] buffer;

	private static uint[] tempHID;

	private static isEU46NnkLArLjquskV st;

	public static int Dongle_KCS_UID;

	public static int Dongle_KCS_Date_Loc;

	private static SecuredongleControl SD;

	private static string SHA512_for_Check;

	private static string Dongle_Dll_File;

	public const int SD_FIND = 1;

	public const int SD_FIND_NEXT = 2;

	public const int SD_OPEN = 3;

	public const int SD_CLOSE = 4;

	public const int SD_READ = 5;

	public const int SD_WRITE = 6;

	public const int SD_RANDOM = 7;

	public const int SD_SEED = 8;

	public const int SD_WRITE_USERID = 9;

	public const int SD_READ_USERID = 10;

	public const int SD_SET_MODULE = 11;

	public const int SD_CHECK_MODULE = 12;

	public const int SD_WRITE_ARITHMETIC = 13;

	public const int SD_CALCULATE1 = 14;

	public const int SD_CALCULATE2 = 15;

	public const int SD_CALCULATE3 = 16;

	public const int SD_DECREASE = 17;

	public const int SD_SET_RSAKEY_N = 29;

	public const int SD_SET_RSAKEY_D = 30;

	public const int SD_RSA_ENC = 44;

	public const int SD_RSA_DEC = 45;

	public const int SD_DES_ENC = 42;

	public const int SD_DES_DEC = 43;

	public const int SD_SET_DES_KEY = 41;

	public const int SD_SET_COUNTER_EX = 160;

	public const int SD_GET_COUNTER_EX = 161;

	public const int SD_SET_TIMER_EX = 162;

	public const int SD_GET_TIMER_EX = 163;

	public const int SD_ADJUST_TIMER_EX = 164;

	public const int SD_UPDATE_GEN_HEADER_EX = 165;

	public const int SD_UPDATE_GEN_EX = 166;

	public const int SD_UPDATE_CHECK_EX = 167;

	public const int SD_UPDATE_EX = 168;

	public const int SD_SET_UPDATE_KEY = 169;

	public const int SD_ADD_UPDATE_HEADER = 170;

	public const int SD_ADD_UPDATE_CONTENT = 171;

	public const int SD_GET_TIME_DWORD = 172;

	public const int ERR_SUCCESS = 0;

	public const int ERR_NO_SECUREDONGLE = 3;

	public const int ERR_INVALID_PASSWORD = 4;

	public const int ERR_INVALID_PASSWORD_OR_ID = 5;

	public const int ERR_SETID = 6;

	public const int ERR_INVALID_ADDR_OR_SIZE = 7;

	public const int ERR_UNKNOWN_COMMAND = 8;

	public const int ERR_NOTBELEVEL3 = 9;

	public const int ERR_READ = 10;

	public const int ERR_WRITE = 11;

	public const int ERR_RANDOM = 12;

	public const int ERR_SEED = 13;

	public const int ERR_CALCULATE = 14;

	public const int ERR_NO_OPEN = 15;

	public const int ERR_OPEN_OVERFLOW = 16;

	public const int ERR_NOMORE = 17;

	public const int ERR_NEED_FIND = 18;

	public const int ERR_DECREASE = 19;

	public const int ERR_AR_BADCOMMAND = 20;

	public const int ERR_AR_UNKNOWN_OPCODE = 21;

	public const int ERR_AR_WRONGBEGIN = 22;

	public const int ERR_AR_WRONG_END = 23;

	public const int ERR_AR_VALUEOVERFLOW = 24;

	public const int ERR_UNKNOWN = 65535;

	public const int ERR_RECEIVE_NULL = 256;

	internal static o78nLW9JNW4AlMU3E2L sl3mvyTUFwB16hKanXxN;

	static o78nLW9JNW4AlMU3E2L()
	{
		int num = 8;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_000d;
							}
							goto case 3;
						}
						return;
					case 10:
						Dongle_KCS_Date_Loc = 1;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 11;
						}
						continue;
					case 4:
						SYS_Dongle_P2 = 43936;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 2;
						}
						continue;
					case 11:
						SD = new SecuredongleControl();
						num3 = 5;
						continue;
					case 8:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 7;
						continue;
					case 1:
						tempHID = new uint[17];
						num3 = 3;
						continue;
					case 9:
						break;
					case 0:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						Dongle_KCS_UID = 20120321;
						num3 = 10;
						continue;
					case 5:
						SHA512_for_Check = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD6D61 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						buffer = new byte[1025];
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						SYS_Dongle_P1 = 9788;
						num3 = 4;
						continue;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
			Dongle_Dll_File = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1579468094 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
			{
				num = 18;
			}
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetSystemTime", ExactSpelling = true, SetLastError = true)]
	public static extern void BE89lyRiQd(ref isEU46NnkLArLjquskV P_0);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory", ExactSpelling = true, SetLastError = true)]
	public static extern void OSV9WfMLa7(byte[] P_0, ref isEU46NnkLArLjquskV P_1, int P_2);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory", ExactSpelling = true, SetLastError = true)]
	public static extern void VGd9PB8J0M(ref isEU46NnkLArLjquskV P_0, byte[] P_1, int P_2);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory", ExactSpelling = true, SetLastError = true)]
	public static extern void Q7x9SdYUIX(byte[] P_0, ref int P_1, int P_2);

	[DllImport("kernel32", CharSet = CharSet.Ansi, EntryPoint = "RtlMoveMemory", ExactSpelling = true, SetLastError = true)]
	public static extern void UcS9zKsQPr(ref int P_0, byte[] P_1, int P_2);

	public static ArrayList Nw2jABi42A()
	{
		int num = 6;
		bool flag3 = default;
		ArrayList arrayList = default;
		bool flag = default;
		bool flag2 = default;
		ArrayList result = default;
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
						if (num2 != 27)
						{
							if (num2 == 1008)
							{
								goto end_IL_000d;
							}
							goto case 11;
						}
						if (flag3)
						{
							num3 = 9;
							continue;
						}
						goto case 19;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, lp1, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 11;
						}
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, lp1, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 9;
						}
						continue;
					case 17:
						if (!flag)
						{
							num3 = 20;
							continue;
						}
						goto case 3;
					case 14:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 1, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 11;
						}
						continue;
					case 5:
						p2 = SYS_Dongle_P2;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 4;
						}
						continue;
					case 11:
						flag2 = retcode == 0;
						num3 = 10;
						continue;
					case 4:
						p3 = 0;
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 0;
						}
						continue;
					case 19:
						result = arrayList;
						num3 = 7;
						continue;
					case 0:
						p4 = 0;
						num3 = 2;
						continue;
					case 10:
						if (!flag2)
						{
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 1;
					case 12:
					case 13:
					case 18:
					case 20:
						flag3 = retcode == 0;
						num = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
						{
							num = 12;
						}
						break;
					case 2:
						arrayList = new ArrayList();
						num3 = 14;
						continue;
					case 6:
						p1 = SYS_Dongle_P1;
						num = 5;
						break;
					case 7:
					case 16:
						return result;
					case 15:
						flag = retcode == 0;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 17;
						}
						continue;
					case 8:
					case 9:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 2, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 11;
						continue;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
		}
	}

	public static uint ANOjTM0B96()
	{
		int num = 11;
		uint result = default;
		uint num7 = default;
		ArrayList arrayList = default;
		bool flag6 = default;
		bool flag = default;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag3 = default;
		uint num5 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		int num9 = default;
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
								goto end_IL_000d;
							}
							goto case 1;
						}
						goto case 0;
					case 8:
						result = num7;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
						{
							num3 = 4;
						}
						continue;
					case 7:
						arrayList = Nw2jABi42A();
						num3 = 13;
						continue;
					case 10:
						if (flag6)
						{
							num3 = 2;
							continue;
						}
						goto case 12;
					case 5:
						result = 0u;
						num = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num = 13;
						}
						break;
					case 1:
						p3 = 0;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 2;
						}
						continue;
					case 11:
						flag6 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(Dongle_Dll_File, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 10;
						}
						continue;
					case 12:
					case 14:
						p1 = SYS_Dongle_P1;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 15;
						}
						continue;
					case 3:
						p4 = 0;
						num3 = 7;
						continue;
					case 0:
					case 4:
						return result;
					case 6:
						p2 = SYS_Dongle_P2;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						flag = !GTFe159VVsrslX69yxe.bdh9fIL6cm(Dongle_Dll_File, SHA512_for_Check);
						num3 = 9;
						continue;
					case 13:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 16;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 24)
									{
										if (num6 == 1004)
										{
											goto IL_022f;
										}
										goto case 1;
									}
									flag3 = retcode == 0;
									num4 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
									{
										num4 = 22;
									}
									continue;
								case 5:
									if (!flag3)
									{
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
										{
											num4 = 15;
										}
										continue;
									}
									goto case 10;
								case 8:
									lp1 = num5;
									num4 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
									{
										num4 = 2;
									}
									continue;
								case 6:
									flag4 = retcode == 0;
									num4 = 3;
									continue;
								case 2:
									retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 3, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
									num6 = 24;
									goto IL_022f;
								case 9:
									if (flag5)
									{
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
										{
											num4 = 23;
										}
										continue;
									}
									goto case 1;
								case 0:
									flag5 = (double)Dongle_KCS_UID == bUpGtUTTlVw77UHcudM5.DwUTAOlWLtI(y27V3ZTxTW16XuuB7nOW.DwUTAOlWLtI(lp1, y27V3ZTxTW16XuuB7nOW.IIJTxwNH3G9), bUpGtUTTlVw77UHcudM5.tCITTWoj5Y1);
									num4 = 9;
									continue;
								case 12:
								case 16:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
									{
										num4 = 1;
									}
									continue;
								case 1:
								case 4:
								case 14:
									retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 4, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
									num4 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
									{
										num4 = 12;
									}
									continue;
								case 3:
									if (!flag4)
									{
										num4 = 14;
										continue;
									}
									goto case 0;
								case 7:
									num7 = num5;
									num4 = 4;
									continue;
								case 10:
									retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 10, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
									num4 = 6;
									continue;
								case 11:
									num5 = XvMx1mTZzmg1FtW5d94A.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), XvMx1mTZzmg1FtW5d94A.qrQTxAANNoq);
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
									{
										num4 = 21;
									}
									continue;
								case 13:
									if (!flag2)
									{
										num4 = 15;
										continue;
									}
									goto case 11;
								case 15:
									break;
									IL_022f:
									num4 = num6;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num8;
							if (!(enumerator is IDisposable))
							{
								num8 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num8 = 6;
								}
								goto IL_0598;
							}
							goto IL_05e0;
							IL_05e0:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num9 = 2;
							goto IL_0594;
							IL_0594:
							num8 = num9;
							goto IL_0598;
							IL_0598:
							switch (num8)
							{
							case 1:
								goto end_IL_055b;
							case 0:
								goto IL_05e0;
							case 2:
								goto end_IL_055b;
							}
							if (num9 == 990)
							{
								goto IL_0594;
							}
							end_IL_055b:;
						}
						goto case 8;
					case 9:
						if (!flag)
						{
							num = 12;
							break;
						}
						goto case 5;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
		}
	}

	public static bool Q1YjwtwQgA(object P_0, object P_1)
	{
		int num = 19;
		ushort num4 = default;
		ushort num5 = default;
		bool flag2 = default;
		bool flag3 = default;
		bool flag = default;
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
					{
						if (num2 != 27)
						{
							if (num2 == 1008)
							{
								goto end_IL_000d;
							}
							goto case 14;
						}
						SecuredongleControl sD = SD;
						num4 = eXqE29TxoUIJKJQlSLwV.DwUTAOlWLtI(P_1, eXqE29TxoUIJKJQlSLwV.RB2TxIQARaR);
						num5 = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(sD, 12, ref SDhandle, ref lp1, ref lp2, ref num4, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 12;
						continue;
					}
					case 10:
						flag2 = false;
						num3 = 6;
						continue;
					case 8:
						p3 = 0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 17;
						}
						continue;
					case 1:
						flag3 = p2 == 1;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						flag = retcode == 0;
						num3 = 5;
						continue;
					case 14:
						flag2 = false;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 20;
						}
						continue;
					case 13:
						flag2 = true;
						num = 3;
						break;
					case 17:
						lp1 = XvMx1mTZzmg1FtW5d94A.DwUTAOlWLtI(P_0, XvMx1mTZzmg1FtW5d94A.qrQTxAANNoq);
						num = 15;
						break;
					case 0:
						retcode = num5;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 2;
						}
						continue;
					case 7:
					case 11:
						return result;
					case 18:
						p2 = SYS_Dongle_P2;
						num = 8;
						break;
					case 9:
						if (flag3)
						{
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 10;
					case 15:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 3, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num = 25;
						}
						break;
					case 4:
						p4 = 0;
						num = 17;
						break;
					case 16:
						result = flag2;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 11;
						}
						continue;
					case 19:
						p1 = SYS_Dongle_P1;
						num = 18;
						break;
					case 3:
					case 6:
					case 20:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 4, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 5;
						}
						continue;
					case 12:
						P_1 = num4;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 24;
						}
						continue;
					case 5:
						if (flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 14;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
		}
	}

	public static string twdjobOGdL(isEU46NnkLArLjquskV P_0)
	{
		int num = 3;
		bool flag = default;
		bool flag2 = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_000d;
							}
							goto case 1;
						}
						if (flag)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 6;
					case 7:
					case 12:
						flag = P_0.wDay >= 10;
						num = 20;
						break;
					case 5:
						if (!flag2)
						{
							num3 = 11;
							continue;
						}
						goto case 13;
					case 13:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDB4A3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(P_0.wMonth, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 12;
						continue;
					case 2:
						flag2 = P_0.wMonth >= 10;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
						{
							num3 = 5;
						}
						continue;
					case 8:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDB4A3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(P_0.wDay, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 4;
						}
						continue;
					case 6:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A1D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(P_0.wDay, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 6;
						}
						continue;
					case 9:
					case 11:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04A74C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(P_0.wMonth, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 7;
						continue;
					case 0:
					case 4:
						result = text;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 7;
						}
						continue;
					case 3:
						text = HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(P_0.wYear, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp);
						num = 2;
						break;
					case 1:
					case 10:
						return result;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
		}
	}

	public static string hlkjItIxgV(object P_0)
	{
		int num = 5;
		bool flag = default;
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
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_000d;
							}
							goto case 14;
						}
						if (flag)
						{
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 16;
					case 4:
						p2 = SYS_Dongle_P2;
						num3 = 7;
						continue;
					case 5:
						p1 = SYS_Dongle_P1;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 7;
						}
						continue;
					case 6:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 4, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 4, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 13;
						continue;
					case 14:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 163, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 3;
						continue;
					case 7:
						p3 = 0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						result = twdjobOGdL(st);
						num3 = 15;
						continue;
					case 3:
						flag = retcode != 0;
						num = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num = 24;
						}
						break;
					case 2:
						p4 = 0;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 10;
						}
						continue;
					case 13:
						result = "";
						num = 11;
						break;
					case 10:
						lp1 = XvMx1mTZzmg1FtW5d94A.DwUTAOlWLtI(P_0, XvMx1mTZzmg1FtW5d94A.qrQTxAANNoq);
						num3 = 17;
						continue;
					case 16:
						VGd9PB8J0M(ref st, buffer, synEh2TxhqPTBvUjaFNA.DwUTAOlWLtI(st, synEh2TxhqPTBvUjaFNA.MnFTx9YXVCU));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 6;
						}
						continue;
					case 11:
					case 12:
					case 15:
						return result;
					case 8:
						p1 = checked((ushort)Dongle_KCS_Date_Loc);
						num3 = 9;
						continue;
					case 17:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 3, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 8;
						continue;
					case 9:
						p3 = 1;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 3;
						}
						continue;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
		}
	}

	public static string JIBjhKVl92(object P_0)
	{
		int num = 10;
		bool flag = default;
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
					{
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_000d;
							}
							goto case 5;
						}
						string text = twdjobOGdL(st);
						num3 = 12;
						continue;
					}
					case 11:
						if (flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 15;
					case 6:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 4, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num3 = 1;
						}
						continue;
					case 12:
						OSV9WfMLa7(buffer, ref st, synEh2TxhqPTBvUjaFNA.DwUTAOlWLtI(st, synEh2TxhqPTBvUjaFNA.MnFTx9YXVCU));
						num3 = 5;
						continue;
					case 13:
						p4 = 0;
						num3 = 2;
						continue;
					case 15:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 4, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 17;
						continue;
					case 10:
						p1 = SYS_Dongle_P1;
						num3 = 9;
						continue;
					case 0:
					case 3:
					case 4:
						return result;
					case 2:
						lp1 = XvMx1mTZzmg1FtW5d94A.DwUTAOlWLtI(P_0, XvMx1mTZzmg1FtW5d94A.qrQTxAANNoq);
						num3 = 7;
						continue;
					case 14:
						break;
					case 16:
						p3 = 0;
						num3 = 13;
						continue;
					case 9:
						p2 = SYS_Dongle_P2;
						num3 = 16;
						continue;
					case 1:
						result = "";
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 7;
						}
						continue;
					case 8:
						flag = retcode != 0;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 4;
						}
						continue;
					case 17:
						result = twdjobOGdL(st);
						num3 = 3;
						continue;
					case 5:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 164, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 8;
						continue;
					case 7:
						retcode = O4cDqKTZPUoe832LRpUg.DwUTAOlWLtI(SD, 3, ref SDhandle, ref lp1, ref lp2, ref p1, ref p2, ref p3, ref p4, buffer, O4cDqKTZPUoe832LRpUg.lSLTZSvl6i7);
						num3 = 14;
						continue;
					}
					goto end_IL_0009;
					continue;
					end_IL_000d:
					break;
				}
				continue;
				end_IL_0009:
				break;
			}
			BE89lyRiQd(ref st);
			num = 24;
		}
	}

	public static int v3uj9pY92Z(object P_0)
	{
		int num = 1;
		int result = default;
		int num5 = default;
		bool flag = default;
		bool flag2 = default;
		bool flag5 = default;
		string text2 = default;
		bool flag3 = default;
		bool flag4 = default;
		string text = default;
		int num8 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_001e;
				case 2:
					return result;
				case 0:
					try
					{
						uint num3 = ANOjTM0B96();
						int num4 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num4 = 6;
						}
						while (true)
						{
							int num6;
							switch (num4)
							{
							default:
								switch (num5)
								{
								case 1013:
									break;
								default:
									goto end_IL_006e;
								case 33:
									result = 45;
									num4 = 16;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
									{
										num4 = 11;
									}
									continue;
								}
								goto IL_006a;
							case 21:
								if (flag)
								{
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
									{
										num4 = 12;
									}
									continue;
								}
								goto case 9;
							case 23:
								break;
							case 4:
								result = 43;
								num6 = 5;
								goto IL_0066;
							case 24:
								if (flag2)
								{
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
									{
										num4 = 13;
									}
									continue;
								}
								goto case 22;
							case 2:
								break;
							case 19:
								flag5 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num4 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num4 = 14;
								}
								continue;
							case 17:
								break;
							case 1:
								if (!flag3)
								{
									num4 = 12;
									continue;
								}
								goto case 15;
							case 22:
								flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, text2, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) < 0;
								num4 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num4 = 21;
								}
								continue;
							case 7:
								text = hlkjItIxgV(num3);
								num6 = 8;
								goto IL_0066;
							case 3:
							case 6:
								Dongle_Time_Expiry = text;
								num6 = 27;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num6 = 33;
								}
								goto IL_0066;
							case 10:
								result = 42;
								num6 = 23;
								goto IL_0066;
							case 0:
								result = 59;
								num4 = 11;
								continue;
							case 20:
								result = 44;
								num4 = 2;
								continue;
							case 5:
								break;
							case 14:
								if (flag5)
								{
									num4 = 4;
									continue;
								}
								goto case 7;
							case 15:
								result = 41;
								num4 = 17;
								continue;
							case 25:
								if (!flag4)
								{
									num4 = 6;
									continue;
								}
								goto case 20;
							case 9:
								text2 = JIBjhKVl92(num3);
								num4 = 23;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
								{
									num4 = 19;
								}
								continue;
							case 11:
								break;
							case 8:
								flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num4 = 24;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
								{
									num4 = 25;
								}
								continue;
							case 18:
								flag3 = (ulong)num3 == 0;
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
								{
									num4 = 6;
								}
								continue;
							case 12:
							case 13:
								flag = !Q1YjwtwQgA(num3, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(P_0, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx));
								num4 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
								{
									num4 = 21;
								}
								continue;
							case 16:
								break;
								IL_006a:
								num4 = num5;
								continue;
								IL_0066:
								num5 = num6;
								goto IL_006a;
								end_IL_006e:
								break;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num7 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num7 = 0;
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
								goto case 1;
							case 1:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num7 = 2;
								continue;
							case 0:
								result = 59;
								num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
								{
									num7 = 8;
								}
								continue;
							case 2:
								break;
							}
							break;
						}
					}
					goto case 2;
				case 1:
					break;
				}
				goto IL_04a7;
				IL_001e:
				if (num == 990)
				{
					break;
				}
				goto IL_04a7;
				IL_04a7:
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	internal static bool gi5UdXTUlKO9PH3LP2Yr()
	{
		return sl3mvyTUFwB16hKanXxN == null;
	}

	internal static o78nLW9JNW4AlMU3E2L QS04oATUWCNQgBLMwBBD()
	{
		return sl3mvyTUFwB16hKanXxN;
	}
}
