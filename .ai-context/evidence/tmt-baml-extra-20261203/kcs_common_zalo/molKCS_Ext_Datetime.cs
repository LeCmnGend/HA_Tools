using System;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using vvmvEj23XXodm4YLQyx;

namespace kcs_common_zalo;

[StandardModule]
public sealed class molKCS_Ext_Datetime
{
	internal static molKCS_Ext_Datetime rgtGEJwKbdI4taGTRKMs;

	public static string KCS_ToDateMySql(this DateTime d)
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
				result = vjj6Zs2kfKHGWS5gA4o.U4i2usxNXJ(NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D93B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V));
				num2 = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
				{
					num2 = 0;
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
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
				{
					num2 = 4;
				}
			}
		}
	}

	public static string KCS_StandardTimeFormat_ForQuery(this DateTime d)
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
					result = vjj6Zs2kfKHGWS5gA4o.U4i2usxNXJ(KCS_StandardTimeFormat(d));
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0089;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0089;
				IL_0089:
				return result;
			}
		}
	}

	public static string KCS_StandardDateFormat(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010544 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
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

	public static string KCS_StandardDateFormat_ForQuery(this DateTime d)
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
					result = vjj6Zs2kfKHGWS5gA4o.U4i2usxNXJ(KCS_StandardDateFormat(d));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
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

	public static string KCS_ToDateForPostRequest(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3FBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
					{
						num2 = 3;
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

	public static string KCS_TimeToCheck(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3FFD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
					{
						num2 = 1;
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

	public static bool KCS_CheckNotNull(this DateTime d)
	{
		int num = 1;
		bool result = default;
		bool flag = default;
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
						if (num2 == 13)
						{
							result = true;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto IL_0043;
					case 3:
					case 5:
					case 6:
						return result;
					case 4:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 2;
					case 2:
						result = false;
						num3 = 6;
						continue;
					case 0:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F469 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE825D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0);
						num3 = 4;
						continue;
					case 1:
						break;
					}
					goto IL_010d;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_010d;
					IL_010d:
					text = KCS_StandardDateFormat(d);
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
					{
						num3 = 0;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 13;
		}
	}

	public static string KCS_Get_DateTime_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 22;
		bool flag4 = default;
		string text = default;
		DateTime dateTime2 = default;
		double num4 = default;
		TimeSpan timeSpan = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag6 = default;
		DateTime dateTime = default;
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
						if (num2 != 34)
						{
							if (num2 == 1015)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						if (flag4)
						{
							num3 = 16;
							continue;
						}
						goto case 2;
					case 16:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480FE2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num = 13;
						break;
					case 21:
						flag4 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime2, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime2, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num = 34;
						break;
					case 10:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 18;
						continue;
					case 25:
						flag5 = isWithTime;
						num = 6;
						break;
					case 12:
						if (flag3)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
							{
								num3 = 28;
							}
							continue;
						}
						goto case 14;
					case 27:
						if (flag6)
						{
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
							{
								num3 = 17;
							}
							continue;
						}
						goto case 4;
					case 5:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31371FE6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94B9A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 4;
						continue;
					case 18:
						flag3 = num4 == 1.0;
						num3 = 12;
						continue;
					case 3:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A121 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 24;
						continue;
					case 23:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(num4, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B868 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 25;
						}
						continue;
					case 0:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2625E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 11;
						}
						continue;
					case 15:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B13E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA0D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 19;
						continue;
					case 2:
						dateTime = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num3 = 26;
						continue;
					case 9:
						if (flag)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 4;
					case 22:
						dateTime2 = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 21;
						continue;
					case 24:
						flag6 = isWithTime;
						num3 = 27;
						continue;
					case 6:
						if (!flag5)
						{
							goto case 4;
						}
						num3 = 5;
						continue;
					case 26:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
					case 7:
						return result;
					case 8:
						if (flag2)
						{
							num3 = 23;
							continue;
						}
						goto case 3;
					case 14:
						flag2 = num4 < 30.0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 8;
						}
						continue;
					case 17:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C687B7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F4B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 20;
						continue;
					case 4:
					case 13:
					case 19:
					case 20:
						result = text;
						num3 = 7;
						continue;
					case 11:
						flag = isWithTime;
						num = 9;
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

	public static string KCS_Get_Date_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 11;
		string text = default;
		double num4 = default;
		TimeSpan timeSpan = default;
		DateTime dateTime2 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag = default;
		bool flag2 = default;
		string result = default;
		DateTime dateTime = default;
		bool flag4 = default;
		bool flag3 = default;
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
							goto case 12;
						}
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D2A30 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B1CC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 12;
						continue;
					case 15:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 17;
						}
						continue;
					case 24:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BA78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 17;
						continue;
					case 14:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 15;
						continue;
					case 22:
						if (flag6)
						{
							num3 = 16;
							continue;
						}
						goto case 12;
					case 23:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E20BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 13;
						continue;
					case 0:
						flag5 = num4 == 1.0;
						num3 = 8;
						continue;
					case 9:
						if (flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 4;
					case 16:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE95AE2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF9C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 36;
						}
						continue;
					case 17:
						flag2 = isWithTime;
						num3 = 5;
						continue;
					case 12:
					case 18:
					case 21:
					case 26:
						result = text;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 5;
						}
						continue;
					case 1:
					case 25:
						return result;
					case 2:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26C57C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FFE9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 18;
						continue;
					case 6:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DCAEE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 4;
						}
						continue;
					case 19:
					case 20:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -896836747 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 29;
						continue;
					case 4:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num3 = 14;
						continue;
					case 27:
						flag4 = uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK);
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 18;
						}
						continue;
					case 7:
						flag3 = isWithTime;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 36;
						}
						continue;
					case 13:
					case 29:
						flag6 = isWithTime;
						num3 = 22;
						continue;
					case 8:
						if (flag5)
						{
							num3 = 24;
							continue;
						}
						goto case 27;
					case 28:
						if (!flag4)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 19;
							}
							continue;
						}
						goto case 23;
					case 3:
						if (flag3)
						{
							break;
						}
						goto case 12;
					case 11:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 10;
						continue;
					case 5:
						if (!flag2)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num3 = 26;
							}
							continue;
						}
						goto case 2;
					case 10:
						flag = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 9;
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
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
			{
				num = 36;
			}
		}
	}

	public static string KCS_Get_Time(this DateTime d)
	{
		int num = 2;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 0;
					case 3:
						break;
					case 0:
						return result;
					case 1:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A452 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
					{
						DateTime dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
						{
							num3 = 7;
						}
						continue;
					}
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
			result = text;
			num = 10;
		}
	}

	public static string KCS_VersionDate(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C92ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
					{
						num2 = 7;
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

	public static string KCS_TimeToFilename(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BE6F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
					{
						num2 = 5;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F8571 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
					{
						num2 = 4;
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A121 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
					{
						num2 = 2;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B636F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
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
					goto IL_0025;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F9A03 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
					{
						num2 = 5;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_00a6;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00a6;
				IL_00a6:
				return result;
			}
		}
	}

	public static string KCS_ToShowWeek(this DateTime d)
	{
		int num = 1;
		string result = default;
		DateTime dateTime = default;
		DateTime d2 = default;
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
							goto case 2;
						}
						result = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref dateTime, A8HDtKTj71555Mx4SXST.ffITjyAHBx5), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA40FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), KCS_ToShowDateShort(d2), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						break;
					case 1:
						dateTime = KCS_GetStartOfWeek(d);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					case 3:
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
			d2 = KCS_GetEndOfWeek(d);
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
			{
				num = 10;
			}
		}
	}

	public static string KCS_ToShowDateShort(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DD54C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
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
					if (num == 990)
					{
						break;
					}
					goto case 1;
				case 1:
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(-oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff) + 1), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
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

	public static DateTime KCS_GetEndOfWeek(this DateTime d)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(7 - oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff)), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num2 = 3;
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
					goto IL_0025;
				case 2:
					result = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), 1);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0078;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0078;
				IL_0078:
				return result;
			}
		}
	}

	public static DateTime KCS_GetEndOfMonth(this DateTime d)
	{
		int num = 1;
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
							goto case 1;
						}
						result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref dateTime, -1.0, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
						num = 3;
						break;
					case 0:
						dateTime = QnO4ucTjuphiVnSoO1NS.DwUTAOlWLtI(ref dateTime, 1, QnO4ucTjuphiVnSoO1NS.R3MTjCHsAri);
						num = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num = 10;
						}
						break;
					case 1:
						dateTime = KCS_GetStartOfMonth(d);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					case 3:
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

	public static string KCS_GetDayOfWeek(this DateTime d)
	{
		int num = 19;
		string text = default;
		string result = default;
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
						if (num2 != 26)
						{
							if (num2 == 1007)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						goto case 5;
					case 2:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x688802DA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num = 13;
						break;
					case 4:
					case 16:
						return result;
					case 14:
						goto IL_00ee;
					case 19:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1095280053 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						num = 18;
						break;
					case 5:
					case 8:
					case 9:
					case 10:
					case 11:
					case 13:
					case 15:
					case 17:
						result = text;
						num3 = 4;
						continue;
					case 18:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
						goto IL_017c;
					case 1:
						goto IL_01e6;
					case 6:
						goto IL_0223;
					case 3:
						goto IL_024c;
					case 12:
						goto IL_0299;
					case 0:
						{
							switch (dayOfWeek)
							{
							case DayOfWeek.Tuesday:
								break;
							case DayOfWeek.Saturday:
								goto IL_00ee;
							case DayOfWeek.Wednesday:
								goto IL_017c;
							case DayOfWeek.Monday:
								goto IL_01e6;
							case DayOfWeek.Sunday:
								goto IL_0223;
							case DayOfWeek.Thursday:
								goto IL_024c;
							case DayOfWeek.Friday:
								goto IL_0299;
							default:
								goto IL_0308;
							}
							goto case 2;
						}
						IL_0308:
						num3 = 11;
						continue;
						IL_0299:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137E04A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 19;
						}
						continue;
						IL_024c:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -791555552 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
						num = 26;
						break;
						IL_0223:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAAB32 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 17;
						continue;
						IL_01e6:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E97D71 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911);
						num3 = 9;
						continue;
						IL_017c:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BEBB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 8;
						}
						continue;
						IL_00ee:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E203B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
						num3 = 15;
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
						if (num2 != 23 && num2 == 1004)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 6:
						result = 1;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
					case 10:
						result = 6;
						num3 = 3;
						continue;
					case 4:
						goto IL_00e2;
					case 0:
					case 3:
					case 7:
					case 9:
					case 11:
					case 12:
					case 13:
						return result;
					case 16:
						goto IL_0135;
					case 14:
						goto IL_0176;
					case 8:
						goto IL_0184;
					case 1:
						switch (dayOfWeek)
						{
						case DayOfWeek.Tuesday:
							break;
						case DayOfWeek.Saturday:
							goto IL_00e2;
						case DayOfWeek.Friday:
							goto IL_0135;
						case DayOfWeek.Monday:
							goto IL_0176;
						case DayOfWeek.Thursday:
							goto IL_0184;
						default:
							goto IL_01b3;
						case DayOfWeek.Wednesday:
							goto IL_01cc;
						}
						goto case 6;
					case 15:
						goto IL_01cc;
					case 2:
						{
							dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
							{
								num3 = 12;
							}
							continue;
						}
						IL_01cc:
						result = 2;
						num = 23;
						break;
						IL_01b3:
						num3 = 10;
						continue;
						IL_0184:
						result = 3;
						num3 = 11;
						continue;
						IL_0176:
						result = 0;
						num3 = 12;
						continue;
						IL_0135:
						result = 4;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 2;
						}
						continue;
						IL_00e2:
						result = 5;
						num = 7;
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

	public static int KCS_GetWeekID(this DateTime d)
	{
		int num = 6;
		checked
		{
			bool flag = default;
			DateTime dateTime = default;
			int num5 = default;
			int num6 = default;
			int result = default;
			int num4 = default;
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
								goto case 1;
							}
							if (flag)
							{
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
								{
									num3 = 6;
								}
								continue;
							}
							goto case 7;
						case 9:
							dateTime = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), num5);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num3 = 9;
							}
							continue;
						case 4:
							flag = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref dateTime, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR) == DayOfWeek.Sunday;
							num = 17;
							break;
						case 10:
							num6++;
							num3 = 7;
							continue;
						case 2:
							result = num6;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
							{
								num3 = 0;
							}
							continue;
						case 5:
							num5 = 1;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 12;
							}
							continue;
						case 1:
						case 3:
							if (num5 > num4)
							{
								num = 2;
								break;
							}
							goto case 9;
						case 6:
							num4 = A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref d, A8HDtKTj71555Mx4SXST.ffITjyAHBx5) - 1;
							num = 5;
							break;
						case 7:
							num5++;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
						case 8:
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
	}

	public static bool KCS_isWeekEnd(this DateTime d, bool isIncludeSatuday = false)
	{
		int num = 10;
		bool result = default;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						goto case 7;
					case 7:
						result = false;
						num3 = 11;
						break;
					case 0:
					case 1:
						if (dayOfWeek != DayOfWeek.Saturday)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 3:
						result = isIncludeSatuday;
						num3 = 2;
						break;
					case 10:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
						{
							num3 = 9;
						}
						break;
					case 6:
					case 8:
						result = true;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 8;
						}
						break;
					case 2:
					case 4:
					case 5:
					case 11:
						return result;
					case 9:
						if (dayOfWeek != DayOfWeek.Sunday)
						{
							goto case 0;
						}
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 4;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 18;
		}
	}

	public static string KCS_GetWeekTitle(this DateTime d)
	{
		int num = 1;
		DateTime d3 = default;
		string result = default;
		string text = default;
		DateTime d2 = default;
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
						if (num2 != 11 && num2 == 992)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 0:
						d3 = KCS_GetEndOfWeek(d);
						num3 = 3;
						continue;
					case 4:
						return result;
					case 3:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(KCS_ToShowDateShort(d2), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D3E80 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), KCS_ToShowDateShort(d3), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						d2 = KCS_GetStartOfWeek(d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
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
			result = text;
			num = 11;
		}
	}

	public static string KCS_GetMonthTitle(this DateTime d)
	{
		int num = 2;
		string text = default;
		string result = default;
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
				case 2:
					text = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE070F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE070FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
					{
						num2 = 1;
					}
					break;
				case 0:
				case 3:
					return result;
				case 1:
					result = text;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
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

	public static int KCS_Get_WorkDays(this DateTime sdate, DateTime edate)
	{
		int num = 9;
		checked
		{
			int num5 = default;
			bool flag = default;
			DateTime d = default;
			int result = default;
			int num7 = default;
			int num6 = default;
			int num4 = default;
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
									goto end_IL_0014;
								}
								goto case 1;
							}
							num5 = 0;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 10;
							}
							continue;
						case 6:
							num5++;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 4;
							}
							continue;
						case 2:
							flag = !KCS_isWeekEnd(d);
							num = 5;
							break;
						case 10:
							d = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref sdate, num5, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
						case 7:
							return result;
						case 9:
							num7 = (int)dXd9YlTj2CrHxtyXpi9y.DwUTAOlWLtI(DateInterval.Day, sdate, edate, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1, dXd9YlTj2CrHxtyXpi9y.LIfTjKWEt82);
							num3 = 8;
							continue;
						case 8:
							num6 = num7;
							num = 18;
							break;
						case 0:
						case 4:
							if (num5 > num6)
							{
								num3 = 11;
								continue;
							}
							goto case 10;
						case 11:
							result = num4;
							num3 = 7;
							continue;
						case 5:
							if (flag)
							{
								num3 = 3;
								continue;
							}
							goto case 6;
						case 3:
							num4++;
							num3 = 6;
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
		int num = 4;
		DateTime d2 = default;
		int result = default;
		DateTime d3 = default;
		int num4 = default;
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
							goto case 4;
						}
						goto case 0;
					case 3:
						d2 = KCS_GetEndOfMonth(d);
						num3 = 2;
						continue;
					case 1:
						break;
					case 0:
						return result;
					case 4:
						d3 = KCS_GetStartOfMonth(d);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						num4 = checked(KCS_GetWeekID(d2) - KCS_GetWeekID(d3) + 1);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 9;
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
			result = num4;
			num = 11;
		}
	}

	static molKCS_Ext_Datetime()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool YkWrpgwK2UoUlKiMQE5Z()
	{
		return rgtGEJwKbdI4taGTRKMs == null;
	}

	internal static molKCS_Ext_Datetime QFwF9LwKK3tERnn74Qfj()
	{
		return rgtGEJwKbdI4taGTRKMs;
	}
}
