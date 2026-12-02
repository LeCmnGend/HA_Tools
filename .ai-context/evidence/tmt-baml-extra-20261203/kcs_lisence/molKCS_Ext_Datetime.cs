using System;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using erZxJVHgbPXusiPrVsp;

namespace kcs_lisence;

[StandardModule]
public sealed class molKCS_Ext_Datetime
{
	internal static molKCS_Ext_Datetime wWpHSmTLGVPscmqpf3Mn;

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
				case 1:
					result = auvMl9HvSrW3h48MNZY.DpgHdQAmuu(NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137FFD6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V));
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_008c;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_008c;
				IL_008c:
				return result;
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137FFD6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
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
				case 1:
					result = auvMl9HvSrW3h48MNZY.DpgHdQAmuu(KCS_StandardTimeFormat(d));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
					{
						num2 = 6;
					}
					continue;
				case 0:
				case 2:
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137FFFC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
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
					result = auvMl9HvSrW3h48MNZY.DpgHdQAmuu(KCS_StandardDateFormat(d));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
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
						break;
					}
					goto case 1;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9620D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
					{
						num2 = 4;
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
					goto IL_0025;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1C12 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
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
		string text = default;
		bool flag = default;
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
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 5:
						result = false;
						num3 = 6;
						continue;
					case 2:
					case 6:
						return result;
					case 1:
						text = KCS_StandardDateFormat(d);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FF39 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A46A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0);
						num3 = 3;
						continue;
					case 4:
						break;
					case 3:
						if (flag)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 5;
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
			while (num2 == 994);
			result = true;
			num = 13;
		}
	}

	public static string KCS_Get_DateTime_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 22;
		bool flag3 = default;
		string text = default;
		bool flag6 = default;
		bool flag4 = default;
		DateTime dateTime2 = default;
		DateTime dateTime = default;
		bool flag = default;
		string result = default;
		TimeSpan timeSpan = default;
		bool flag5 = default;
		double num4 = default;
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
						if (num2 != 37)
						{
							if (num2 == 1018)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						flag3 = isWithTime;
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 28;
						}
						continue;
					case 8:
					case 15:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94BD0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 32;
						}
						continue;
					case 9:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15408A89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21198ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 16;
						continue;
					case 0:
						if (!flag6)
						{
							num3 = 8;
							continue;
						}
						break;
					case 23:
						if (flag4)
						{
							num3 = 9;
							continue;
						}
						goto case 5;
					case 1:
						flag4 = isWithTime;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 35;
						}
						continue;
					case 18:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6DD2A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7985B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 10;
						continue;
					case 14:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num3 = 17;
						continue;
					case 27:
						flag = isWithTime;
						num3 = 19;
						continue;
					case 11:
					case 29:
						return result;
					case 17:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 6;
						}
						continue;
					case 25:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63DA6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 24;
						continue;
					case 7:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870189C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 27;
						}
						continue;
					case 12:
						if (flag5)
						{
							num3 = 34;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 20;
					case 2:
						flag5 = num4 == 1.0;
						num3 = 12;
						continue;
					case 5:
					case 10:
					case 13:
					case 16:
					case 24:
					case 26:
						result = text;
						num3 = 11;
						continue;
					case 28:
						if (!flag3)
						{
							num3 = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num3 = 11;
							}
							continue;
						}
						goto case 18;
					case 3:
						break;
					case 6:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 2;
						continue;
					case 21:
						flag2 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 30;
						continue;
					case 4:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9823D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA0D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 15;
						}
						continue;
					case 30:
						if (flag2)
						{
							num3 = 25;
							continue;
						}
						goto case 14;
					case 20:
						flag6 = num4 < 30.0;
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 22:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 18;
						}
						continue;
					case 19:
						if (!flag)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
							{
								num3 = 31;
							}
							continue;
						}
						goto case 4;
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
			text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(num4, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D9E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
			num = 37;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
			{
				num = 23;
			}
		}
	}

	public static string KCS_Get_Date_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 27;
		string text = default;
		bool flag3 = default;
		double num4 = default;
		TimeSpan timeSpan = default;
		DateTime dateTime2 = default;
		DateTime dateTime = default;
		bool flag6 = default;
		bool flag = default;
		bool flag5 = default;
		bool flag4 = default;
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
							goto case 14;
						}
						goto case 8;
					case 0:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9823D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63DA6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 22;
						continue;
					case 28:
						if (flag3)
						{
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 15;
					case 10:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
					case 29:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num = 16;
						break;
					case 3:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D47B7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num3 = 25;
						continue;
					case 27:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 26;
						continue;
					case 9:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2117861 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BE91 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 6;
						}
						continue;
					case 13:
						flag6 = isWithTime;
						num = 20;
						break;
					case 12:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC409 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num = 13;
						break;
					case 20:
						if (flag6)
						{
							num3 = 9;
							continue;
						}
						goto case 5;
					case 26:
						flag = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 17;
						continue;
					case 2:
						if (flag5)
						{
							num3 = 19;
							continue;
						}
						goto case 6;
					case 24:
						if (flag4)
						{
							num3 = 18;
							continue;
						}
						goto case 5;
					case 6:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BEDB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 7;
						}
						continue;
					case 4:
						flag3 = num4 == 1.0;
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 28;
						}
						continue;
					case 11:
					case 23:
						return result;
					case 8:
						flag4 = isWithTime;
						num3 = 24;
						continue;
					case 5:
					case 7:
					case 21:
					case 22:
						result = text;
						num3 = 11;
						continue;
					case 16:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 29;
						}
						continue;
					case 15:
						flag5 = uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK);
						num3 = 2;
						continue;
					case 25:
						flag2 = isWithTime;
						num3 = 14;
						continue;
					case 17:
						if (!flag)
						{
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num3 = 34;
							}
							continue;
						}
						goto case 3;
					case 18:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA548E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194AFB1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 21;
						}
						continue;
					case 19:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E97D0D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num = 36;
						break;
					case 14:
						if (!flag2)
						{
							num3 = 7;
							continue;
						}
						goto case 0;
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
		int num = 1;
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
						result = text;
						num3 = 2;
						continue;
					case 0:
						break;
					case 2:
					case 3:
						return result;
					case 1:
					{
						DateTime dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 0;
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
			text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB43F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
			{
				num = 9;
			}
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7641C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406AFB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_00ab;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00ab;
				IL_00ab:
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D911 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
				{
					num2 = 1;
				}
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
						break;
					}
					goto case 1;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61D56 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
					{
						num2 = 5;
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

	public static string KCS_ToShowMonth(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1959906261 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0082;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0082;
				IL_0082:
				return result;
			}
		}
	}

	public static string KCS_ToShowTime(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14481006 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
					{
						num2 = 6;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0082;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0082;
				IL_0082:
				return result;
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
			do
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 == 10)
						{
							d2 = KCS_GetEndOfWeek(d);
							num3 = 2;
							continue;
						}
						goto end_IL_0014;
					case 2:
						result = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref dateTime, A8HDtKTj71555Mx4SXST.ffITjyAHBx5), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9B694 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), KCS_ToShowDateShort(d2), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						break;
					case 0:
					case 1:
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
			while (num2 == 991);
			dateTime = KCS_GetStartOfWeek(d);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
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
						break;
					}
					goto case 1;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BC81F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
					{
						num2 = 4;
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
				result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(7 - oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff)), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public static DateTime KCS_GetStartOfMonth(this DateTime d)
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
					result = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), 1);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
					{
						num2 = 3;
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

	public static DateTime KCS_GetEndOfMonth(this DateTime d)
	{
		int num = 1;
		DateTime dateTime = default;
		DateTime result = default;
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
						dateTime = QnO4ucTjuphiVnSoO1NS.DwUTAOlWLtI(ref dateTime, 1, QnO4ucTjuphiVnSoO1NS.R3MTjCHsAri);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref dateTime, -1.0, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 0:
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
			dateTime = KCS_GetStartOfMonth(d);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
			{
				num = 5;
			}
		}
	}

	public static string KCS_GetDayOfWeek(this DateTime d)
	{
		int num = 5;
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
						goto case 0;
					case 7:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x144810D2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
						{
							num3 = 2;
						}
						continue;
					case 19:
						goto IL_0128;
					case 9:
						goto IL_0175;
					case 17:
						goto IL_01b8;
					case 2:
						goto IL_01f5;
					case 8:
						goto IL_0238;
					case 4:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 13;
						}
						continue;
					case 15:
						goto IL_02a3;
					case 3:
					case 14:
						return result;
					case 13:
						switch (dayOfWeek)
						{
						case DayOfWeek.Sunday:
							break;
						case DayOfWeek.Monday:
							goto IL_0128;
						case DayOfWeek.Tuesday:
							goto IL_0175;
						case DayOfWeek.Friday:
							goto IL_01b8;
						case DayOfWeek.Wednesday:
							goto IL_01f5;
						case DayOfWeek.Thursday:
							goto IL_0238;
						case DayOfWeek.Saturday:
							goto IL_02a3;
						default:
							goto IL_031b;
						}
						goto case 7;
					case 5:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69664D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 26;
						}
						continue;
					case 0:
					case 1:
					case 6:
					case 10:
					case 11:
					case 12:
					case 16:
					case 18:
						{
							result = text;
							num = 3;
							break;
						}
						IL_031b:
						num3 = 6;
						continue;
						IL_02a3:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A1A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num3 = 10;
						}
						continue;
						IL_0128:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7646E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 21;
						}
						continue;
						IL_0238:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BDB37 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num = 11;
						break;
						IL_01f5:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D3E58 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 26;
						}
						continue;
						IL_01b8:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7877B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						num = 26;
						break;
						IL_0175:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997C65F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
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
		}
	}

	public static int KCS_GetDayID(this DateTime d)
	{
		int num = 5;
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
						goto case 12;
					case 0:
					case 1:
					case 7:
					case 8:
					case 10:
					case 11:
					case 13:
					case 16:
						return result;
					case 9:
						result = 3;
						num3 = 13;
						continue;
					case 15:
						goto IL_00c2;
					case 14:
						goto IL_00df;
					case 4:
						switch (dayOfWeek)
						{
						case DayOfWeek.Thursday:
							break;
						case DayOfWeek.Monday:
							goto IL_00c2;
						case DayOfWeek.Tuesday:
							goto IL_00df;
						default:
							goto IL_0132;
						case DayOfWeek.Friday:
							goto IL_0151;
						case DayOfWeek.Wednesday:
							goto IL_0174;
						case DayOfWeek.Saturday:
							goto IL_0210;
						}
						goto case 9;
					case 6:
						goto IL_0151;
					case 2:
						goto IL_0174;
					case 5:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 4;
						continue;
					case 12:
						result = 6;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 17;
						}
						continue;
					case 3:
						goto IL_0210;
						IL_0210:
						result = 5;
						num3 = 16;
						continue;
						IL_0174:
						result = 2;
						num3 = 8;
						continue;
						IL_0151:
						result = 4;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 10;
						}
						continue;
						IL_0132:
						num = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num = 12;
						}
						break;
						IL_00df:
						result = 1;
						num = 7;
						break;
						IL_00c2:
						result = 0;
						num3 = 10;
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
		int num = 2;
		checked
		{
			int num5 = default;
			bool flag = default;
			DateTime dateTime = default;
			int num6 = default;
			int num4 = default;
			int result = default;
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
								goto case 3;
							}
							goto case 7;
						case 1:
							num5 = 1;
							num3 = 5;
							continue;
						case 8:
							flag = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref dateTime, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR) == DayOfWeek.Sunday;
							num3 = 9;
							continue;
						case 3:
						case 5:
							if (num5 > num6)
							{
								num = 10;
								break;
							}
							goto case 6;
						case 9:
							if (!flag)
							{
								num = 18;
								break;
							}
							goto case 0;
						case 0:
							num4++;
							num3 = 7;
							continue;
						case 2:
							num6 = A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref d, A8HDtKTj71555Mx4SXST.ffITjyAHBx5) - 1;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
							{
								num3 = 18;
							}
							continue;
						case 6:
							dateTime = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), num5);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
						case 11:
							return result;
						case 10:
							result = num4;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 11;
							}
							continue;
						case 7:
							num5++;
							num3 = 3;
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

	public static bool KCS_isWeekEnd(this DateTime d, bool isIncludeSatuday = false)
	{
		int num = 5;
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
						if (num2 != 17 && num2 == 998)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 3:
					case 7:
						if (dayOfWeek != DayOfWeek.Saturday)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 2;
							}
							continue;
						}
						break;
					case 5:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 4;
						continue;
					case 6:
						result = true;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						break;
					case 4:
						if (dayOfWeek != DayOfWeek.Sunday)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 6;
					case 1:
					case 8:
					case 10:
						return result;
					case 2:
					case 9:
						result = false;
						num3 = 8;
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
			result = isIncludeSatuday;
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
			{
				num = 17;
			}
		}
	}

	public static string KCS_GetWeekTitle(this DateTime d)
	{
		int num = 3;
		string text = default;
		DateTime d2 = default;
		DateTime d3 = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(KCS_ToShowDateShort(d2), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E52C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), KCS_ToShowDateShort(d3), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						d2 = KCS_GetStartOfWeek(d);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						result = text;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						break;
					case 0:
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
			d3 = KCS_GetEndOfWeek(d);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
			{
				num = 4;
			}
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
				case 2:
				case 3:
					return result;
				case 1:
					text = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DD5BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A199 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
					break;
				}
				goto IL_00f1;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_00f1;
				IL_00f1:
				result = text;
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
				{
					num2 = 8;
				}
			}
		}
	}

	public static int KCS_Get_WorkDays(this DateTime sdate, DateTime edate)
	{
		int num = 11;
		checked
		{
			bool flag = default;
			DateTime d = default;
			int num4 = default;
			int result = default;
			int num7 = default;
			int num5 = default;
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
								goto case 2;
							}
							if (!flag)
							{
								num3 = 5;
								continue;
							}
							goto case 4;
						case 8:
							d = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref sdate, num4, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
							num3 = 12;
							continue;
						case 0:
							result = num7;
							num3 = 2;
							continue;
						case 2:
						case 3:
							return result;
						case 5:
						case 7:
							num4++;
							num3 = 6;
							continue;
						case 4:
							num7++;
							num3 = 7;
							continue;
						case 10:
							num5 = num6;
							num3 = 9;
							continue;
						case 9:
							num4 = 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
							{
								num3 = 11;
							}
							continue;
						case 11:
							num6 = (int)dXd9YlTj2CrHxtyXpi9y.DwUTAOlWLtI(DateInterval.Day, sdate, edate, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1, dXd9YlTj2CrHxtyXpi9y.LIfTjKWEt82);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 13;
							}
							continue;
						case 12:
							break;
						case 1:
						case 6:
							if (num4 > num5)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
								{
									num3 = 16;
								}
								continue;
							}
							goto case 8;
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
				flag = !KCS_isWeekEnd(d);
				num = 19;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
				{
					num = 4;
				}
			}
		}
	}

	public static int KCS_GetWeekNumOfMonth(this DateTime d)
	{
		int num = 3;
		int result = default;
		int num4 = default;
		DateTime d3 = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						result = num4;
						num = 4;
						break;
					case 1:
					case 4:
						return result;
					case 2:
						d3 = KCS_GetEndOfMonth(d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						num4 = checked(KCS_GetWeekID(d3) - KCS_GetWeekID(d2) + 1);
						num = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num = 11;
						}
						break;
					case 3:
						d2 = KCS_GetStartOfMonth(d);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 11;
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

	static molKCS_Ext_Datetime()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool F3cBAETLJPt2SwbbioY2()
	{
		return wWpHSmTLGVPscmqpf3Mn == null;
	}

	internal static molKCS_Ext_Datetime GmpDZ1TLFX3JWrmaMSwr()
	{
		return wWpHSmTLGVPscmqpf3Mn;
	}
}
