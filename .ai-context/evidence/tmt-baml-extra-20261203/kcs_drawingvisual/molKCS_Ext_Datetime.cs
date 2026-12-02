using System;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using hJEaEMfKuoslMnpJDOu;

namespace kcs_drawingvisual;

[StandardModule]
public sealed class molKCS_Ext_Datetime
{
	private static molKCS_Ext_Datetime c5pFPYwMBdDLN2LFGdgp;

	public static string KCS_ToDateMySql(this DateTime d)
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
				case 0:
				case 1:
					return result;
				case 2:
					break;
				}
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				result = qkK18Cf2jfbMOvXoft5.YTefpl2CGh(NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB4BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V));
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public static string KCS_StandardTimeFormat(this DateTime d)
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
				case 0:
				case 1:
					return result;
				case 2:
					break;
				}
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C8DE3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public static string KCS_StandardTimeFormat_ForQuery(this DateTime d)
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
				case 0:
				case 2:
					return result;
				case 1:
					break;
				}
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				result = qkK18Cf2jfbMOvXoft5.YTefpl2CGh(KCS_StandardTimeFormat(d));
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static string KCS_StandardDateFormat(this DateTime d)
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A04A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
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

	public static string KCS_StandardDateFormat_ForQuery(this DateTime d)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = qkK18Cf2jfbMOvXoft5.YTefpl2CGh(KCS_StandardDateFormat(d));
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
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

	public static string KCS_ToDateForPostRequest(this DateTime d)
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD40E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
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

	public static string KCS_TimeToCheck(this DateTime d)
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8701874 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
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

	public static bool KCS_CheckNotNull(this DateTime d)
	{
		int num = 3;
		bool flag = default;
		string text = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						goto case 0;
					case 2:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3FD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61D24 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0);
						num3 = 5;
						continue;
					case 6:
						break;
					case 0:
					case 1:
						return result;
					case 4:
						result = true;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						text = KCS_StandardDateFormat(d);
						num3 = 2;
						continue;
					case 5:
						if (flag)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 7;
							}
							continue;
						}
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
			result = false;
			num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
			{
				num = 13;
			}
		}
	}

	public static string KCS_Get_DateTime_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 23;
		bool flag2 = default;
		bool flag4 = default;
		bool flag = default;
		string text = default;
		double num4 = default;
		DateTime dateTime = default;
		bool flag3 = default;
		DateTime dateTime2 = default;
		bool flag6 = default;
		bool flag5 = default;
		string result = default;
		TimeSpan timeSpan = default;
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
						if (num2 != 39)
						{
							if (num2 == 1020)
							{
								goto end_IL_0014;
							}
							goto case 16;
						}
						if (flag2)
						{
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 21;
							}
							continue;
						}
						goto case 2;
					case 31:
						if (!flag4)
						{
							num3 = 24;
							continue;
						}
						goto case 0;
					case 12:
						flag = isWithTime;
						num3 = 4;
						continue;
					case 0:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(num4, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B868 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num = 3;
						break;
					case 23:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 22;
						continue;
					case 17:
						if (!flag3)
						{
							num3 = 27;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
							{
								num3 = 26;
							}
							continue;
						}
						goto case 6;
					case 7:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26C57C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2188 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 11;
						continue;
					case 14:
					case 27:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num3 = 19;
						continue;
					case 15:
						if (!flag6)
						{
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 8;
					case 3:
						flag5 = isWithTime;
						num3 = 20;
						continue;
					case 16:
						flag6 = num4 == 1.0;
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 15;
						}
						continue;
					case 8:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1CFA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 12;
						continue;
					case 2:
					case 11:
					case 13:
					case 25:
					case 26:
					case 29:
						result = text;
						num3 = 32;
						continue;
					case 20:
						if (!flag5)
						{
							num3 = 25;
							continue;
						}
						goto case 28;
					case 21:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9AB16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7985B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 29;
						}
						continue;
					case 1:
						flag2 = isWithTime;
						num = 39;
						break;
					case 19:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 18;
						continue;
					case 5:
					case 10:
						flag4 = num4 < 30.0;
						num = 31;
						break;
					case 18:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 16;
						continue;
					case 22:
						flag3 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 19;
						}
						continue;
					case 9:
					case 24:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4015 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FFE9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num = 2;
						break;
					case 28:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE62E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0379B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 26;
						continue;
					case 4:
						if (!flag)
						{
							num3 = 35;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 7;
					case 30:
					case 32:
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

	public static string KCS_Get_Date_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 24;
		TimeSpan timeSpan = default;
		DateTime dateTime2 = default;
		string text = default;
		double num4 = default;
		bool flag6 = default;
		bool flag4 = default;
		bool flag5 = default;
		DateTime dateTime = default;
		bool flag3 = default;
		bool flag = default;
		string result = default;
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
						if (num2 != 36)
						{
							if (num2 == 1017)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 12;
						continue;
					case 19:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE08F7E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D47E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 8;
						break;
					case 21:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9423A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 10;
						}
						continue;
					case 12:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 9;
						}
						continue;
					case 16:
						flag6 = isWithTime;
						num3 = 29;
						continue;
					case 5:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x795341E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194AFB1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 6;
						continue;
					case 10:
						flag4 = isWithTime;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 34;
						}
						continue;
					case 1:
					case 17:
						flag5 = uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 20;
						}
						continue;
					case 23:
						flag3 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 28;
						continue;
					case 2:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165DA769 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3671 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 9;
						continue;
					case 3:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num = 36;
						}
						break;
					case 27:
						if (!flag)
						{
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 4;
					case 28:
						if (flag3)
						{
							num = 21;
							break;
						}
						goto case 3;
					case 29:
						if (!flag6)
						{
							goto case 6;
						}
						num3 = 2;
						continue;
					case 6:
					case 8:
					case 9:
						result = text;
						num3 = 13;
						continue;
					case 24:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 23;
						continue;
					case 20:
						if (!flag5)
						{
							num3 = 7;
							continue;
						}
						goto case 25;
					case 0:
					case 26:
						flag2 = isWithTime;
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 22;
						}
						continue;
					case 4:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A0CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 16;
						}
						continue;
					case 18:
						if (!flag4)
						{
							goto case 6;
						}
						num = 5;
						break;
					case 11:
					case 13:
						return result;
					case 22:
						if (flag2)
						{
							num3 = 19;
							continue;
						}
						goto case 6;
					case 25:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB0350 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
					case 14:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AE64 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 26;
						continue;
					case 15:
						flag = num4 == 1.0;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 18;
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

	public static string KCS_Get_Time(this DateTime d)
	{
		int num = 3;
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
						if (num2 == 10)
						{
							break;
						}
						goto IL_0037;
					case 2:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2625F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
					{
						DateTime dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 2;
						}
						continue;
					}
					case 1:
						break;
					case 0:
						goto end_IL_0010;
					}
					goto IL_00be;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00be;
					IL_00be:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = text;
			num = 10;
		}
	}

	public static string KCS_VersionDate(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA29C3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0087;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0087;
				IL_0087:
				return result;
			}
		}
	}

	public static string KCS_TimeToFilename(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F798A5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_00a5;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00a5;
				IL_00a5:
				return result;
			}
		}
	}

	public static string KCS_ToShortDate(this DateTime d)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1616572963 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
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

	public static string KCS_ToShowDate(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E962FB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
					{
						num2 = 5;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0087;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0087;
				IL_0087:
				return result;
			}
		}
	}

	public static string KCS_ToShowMonth(this DateTime d)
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
				case 0:
				case 1:
					return result;
				case 2:
					break;
				}
				goto IL_005f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005f;
				IL_005f:
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F9A7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
				{
					num2 = 2;
				}
			}
		}
	}

	public static string KCS_ToShowTime(this DateTime d)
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
					if (num == 990)
					{
						break;
					}
					goto case 2;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE9D81 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static string KCS_ToShowWeek(this DateTime d)
	{
		int num = 3;
		DateTime d2 = default;
		string result = default;
		DateTime dateTime = default;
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
						d2 = KCS_GetEndOfWeek(d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 5;
						}
						continue;
					case 1:
					case 2:
						return result;
					case 0:
						result = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref dateTime, A8HDtKTj71555Mx4SXST.ffITjyAHBx5), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA0D39 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), KCS_ToShowDateShort(d2), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 2;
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
			dateTime = KCS_GetStartOfWeek(d);
			num = 10;
		}
	}

	public static string KCS_ToShowDateShort(this DateTime d)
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
					if (num == 990)
					{
						break;
					}
					goto case 2;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137E09A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static DateTime KCS_GetStartOfWeek(this DateTime d)
	{
		int num = 1;
		DateTime result = default;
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
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(-oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff) + 1), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_009b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_009b;
				IL_009b:
				return result;
			}
		}
	}

	public static DateTime KCS_GetEndOfWeek(this DateTime d)
	{
		int num = 2;
		DateTime result = default;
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
				case 0:
				case 1:
					return result;
				case 2:
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(7 - oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff)), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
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

	public static DateTime KCS_GetStartOfMonth(this DateTime d)
	{
		int num = 2;
		DateTime result = default;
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
					goto case 2;
				case 2:
					result = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), 1);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
					{
						num2 = 5;
					}
					continue;
				case 0:
				case 1:
					return result;
				}
				break;
			}
		}
	}

	public static DateTime KCS_GetEndOfMonth(this DateTime d)
	{
		int num = 3;
		DateTime result = default;
		DateTime dateTime = default;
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
							goto case 3;
						}
						goto case 1;
					case 1:
						return result;
					case 2:
						dateTime = QnO4ucTjuphiVnSoO1NS.DwUTAOlWLtI(ref dateTime, 1, QnO4ucTjuphiVnSoO1NS.R3MTjCHsAri);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						break;
					case 3:
						dateTime = KCS_GetStartOfMonth(d);
						num3 = 2;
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
			result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref dateTime, -1.0, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
			{
				num = 10;
			}
		}
	}

	public static string KCS_GetDayOfWeek(this DateTime d)
	{
		int num = 4;
		string text = default;
		DayOfWeek dayOfWeek = default;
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
						if (num2 != 26 && num2 == 1007)
						{
							goto end_IL_0014;
						}
						goto case 5;
					case 17:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BECAC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num = 18;
						break;
					case 0:
						switch (dayOfWeek)
						{
						case DayOfWeek.Monday:
							break;
						default:
							goto IL_00d5;
						case DayOfWeek.Wednesday:
							goto IL_012b;
						case DayOfWeek.Saturday:
							goto IL_019b;
						case DayOfWeek.Tuesday:
							goto IL_01c3;
						case DayOfWeek.Friday:
							goto IL_0242;
						case DayOfWeek.Sunday:
							goto IL_02c1;
						case DayOfWeek.Thursday:
							goto IL_0310;
						}
						goto case 17;
					case 4:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73011A12 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						goto IL_012b;
					case 10:
						goto IL_019b;
					case 13:
						goto IL_01c3;
					case 5:
					case 6:
					case 9:
					case 11:
					case 14:
					case 15:
					case 16:
					case 18:
						result = text;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 7;
						}
						continue;
					case 8:
						goto IL_0242;
					case 2:
						goto IL_02c1;
					case 7:
					case 12:
						return result;
					case 19:
						goto IL_0310;
					case 3:
						{
							dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num3 = 10;
							}
							continue;
						}
						IL_00d5:
						num = 11;
						break;
						IL_0310:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C9277 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num3 = 15;
						}
						continue;
						IL_02c1:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E52F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
						num3 = 15;
						continue;
						IL_0242:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B7FAA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647);
						num3 = 5;
						continue;
						IL_01c3:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C678E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 16;
						continue;
						IL_019b:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194B089 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num = 26;
						break;
						IL_012b:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04A7D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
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

	public static int KCS_GetDayID(this DateTime d)
	{
		int num = 2;
		int result = default;
		DayOfWeek dayOfWeek = default;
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
							goto case 3;
						}
						goto case 11;
					case 11:
						result = 6;
						num3 = 12;
						continue;
					case 1:
						switch (dayOfWeek)
						{
						case DayOfWeek.Monday:
							goto IL_00db;
						case DayOfWeek.Friday:
							goto IL_0122;
						case DayOfWeek.Saturday:
							goto IL_0145;
						case DayOfWeek.Thursday:
							goto IL_0165;
						case DayOfWeek.Tuesday:
							goto IL_021d;
						case DayOfWeek.Wednesday:
							goto IL_022b;
						}
						num = 23;
						break;
					case 15:
						goto IL_00db;
					case 7:
						goto IL_0122;
					case 0:
						goto IL_0145;
					case 3:
					case 4:
					case 6:
					case 9:
					case 10:
					case 12:
					case 13:
					case 14:
						return result;
					case 16:
						goto IL_0165;
					case 2:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 23;
						}
						continue;
					case 5:
						goto IL_021d;
					case 8:
						goto IL_022b;
						IL_022b:
						result = 2;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 9;
						}
						continue;
						IL_021d:
						result = 1;
						num3 = 3;
						continue;
						IL_0165:
						result = 3;
						num3 = 13;
						continue;
						IL_0145:
						result = 5;
						num = 14;
						break;
						IL_0122:
						result = 4;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 12;
						}
						continue;
						IL_00db:
						result = 0;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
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

	public static int KCS_GetWeekID(this DateTime d)
	{
		int num = 12;
		checked
		{
			int num4 = default;
			int num5 = default;
			int result = default;
			bool flag = default;
			DateTime dateTime = default;
			int num6 = default;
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
								goto case 1;
							}
							goto case 5;
						case 5:
							num4++;
							num3 = 7;
							continue;
						case 6:
							num5++;
							num3 = 5;
							continue;
						case 2:
							result = num5;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							if (!flag)
							{
								num = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
								{
									num = 19;
								}
								break;
							}
							goto case 6;
						case 10:
							flag = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref dateTime, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR) == DayOfWeek.Sunday;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 17;
							}
							continue;
						case 8:
						case 9:
							dateTime = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), num4);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 10;
							}
							continue;
						case 12:
							num6 = A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref d, A8HDtKTj71555Mx4SXST.ffITjyAHBx5) - 1;
							num = 11;
							break;
						case 0:
						case 4:
							return result;
						case 11:
							num4 = 1;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
						case 7:
							if (num4 <= num6)
							{
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 2;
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
	}

	public static bool KCS_isWeekEnd(this DateTime d, bool isIncludeSatuday = false)
	{
		int num = 1;
		DayOfWeek dayOfWeek = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
						}
						else if (dayOfWeek != DayOfWeek.Sunday)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 9;
					case 0:
					case 3:
					case 6:
					case 7:
						return result;
					case 1:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num = 12;
						}
						break;
					case 5:
					case 10:
						result = false;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 0;
						}
						continue;
					case 9:
						result = true;
						num = 7;
						break;
					case 2:
						result = isIncludeSatuday;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
					case 8:
						if (dayOfWeek != DayOfWeek.Saturday)
						{
							num3 = 5;
							continue;
						}
						goto case 2;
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

	public static string KCS_GetWeekTitle(this DateTime d)
	{
		int num = 2;
		DateTime d3 = default;
		string text = default;
		DateTime d2 = default;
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
						if (num2 == 11)
						{
							d3 = KCS_GetEndOfWeek(d);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto IL_003b;
					case 0:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(KCS_ToShowDateShort(d2), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BE63 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), KCS_ToShowDateShort(d3), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 3;
						}
						continue;
					case 3:
						result = text;
						num3 = 4;
						continue;
					case 1:
					case 4:
						break;
					case 2:
						goto end_IL_0010;
					}
					goto IL_0101;
					IL_003b:
					if (num2 == 992)
					{
						break;
					}
					goto IL_0101;
					IL_0101:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			d2 = KCS_GetStartOfWeek(d);
			num = 11;
		}
	}

	public static string KCS_GetMonthTitle(this DateTime d)
	{
		int num = 1;
		string result = default;
		string text = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_0029;
				case 0:
					result = text;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
					{
						num2 = 2;
					}
					continue;
				case 2:
				case 3:
					return result;
				case 1:
					break;
				}
				goto IL_0062;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_0062;
				IL_0062:
				text = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA2973 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F78753 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static int KCS_Get_WorkDays(this DateTime sdate, DateTime edate)
	{
		int num = 6;
		checked
		{
			int result = default;
			int num7 = default;
			bool flag = default;
			int num6 = default;
			int num4 = default;
			int num5 = default;
			DateTime d = default;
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
							result = num7;
							num3 = 3;
							continue;
						case 9:
							if (!flag)
							{
								num3 = 7;
								continue;
							}
							goto case 2;
						case 5:
							num6 = num4;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
						case 12:
							if (num5 > num6)
							{
								num = 19;
								break;
							}
							goto case 1;
						case 2:
							num7++;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
						case 11:
							return result;
						case 10:
							flag = !KCS_isWeekEnd(d);
							num3 = 9;
							continue;
						case 1:
							d = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref sdate, num5, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num3 = 2;
							}
							continue;
						case 8:
							num5 = 0;
							num = 4;
							break;
						case 0:
						case 7:
							num5++;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 12;
							}
							continue;
						case 6:
							num4 = (int)dXd9YlTj2CrHxtyXpi9y.DwUTAOlWLtI(DateInterval.Day, sdate, edate, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1, dXd9YlTj2CrHxtyXpi9y.LIfTjKWEt82);
							num3 = 5;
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
	}

	public static int KCS_GetWeekNumOfMonth(this DateTime d)
	{
		int num = 2;
		int result = default;
		int num4 = default;
		DateTime d2 = default;
		DateTime d3 = default;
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
						case 992:
							break;
						case 11:
							goto IL_0075;
						default:
							goto end_IL_0010;
						}
						break;
					case 0:
					case 4:
						return result;
					case 1:
						goto end_IL_0010;
					case 3:
						result = num4;
						num3 = 4;
						continue;
					case 2:
						{
							d2 = KCS_GetStartOfMonth(d);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
							{
								num3 = 0;
							}
							continue;
						}
						IL_0075:
						num4 = checked(KCS_GetWeekID(d3) - KCS_GetWeekID(d2) + 1);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 11;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			d3 = KCS_GetEndOfMonth(d);
			num = 11;
		}
	}

	static molKCS_Ext_Datetime()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool vjdZU1wMbev8b7sFbbl0()
	{
		return c5pFPYwMBdDLN2LFGdgp == null;
	}

	internal static molKCS_Ext_Datetime Jf50DhwM2Fg9Lmj9ISHV()
	{
		return c5pFPYwMBdDLN2LFGdgp;
	}
}
