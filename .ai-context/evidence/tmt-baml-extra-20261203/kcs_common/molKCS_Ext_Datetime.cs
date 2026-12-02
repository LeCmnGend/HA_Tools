using System;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using V1xf17xqaDc7ZS8uJOS;

namespace kcs_common;

[StandardModule]
public sealed class molKCS_Ext_Datetime
{
	private static molKCS_Ext_Datetime A2m1R4TJoPt7cXYWr560;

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
					if (num == 990)
					{
						break;
					}
					goto case 1;
				case 1:
					result = ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B6036 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V));
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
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

	public static string KCS_StandardTimeFormat(this DateTime d)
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4656A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
				{
					num2 = 0;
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
				case 1:
					result = ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(KCS_StandardTimeFormat(d));
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
					{
						num2 = 0;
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262566 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
					{
						num2 = 2;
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
					goto IL_0025;
				case 1:
					result = ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(KCS_StandardDateFormat(d));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
					{
						num2 = 5;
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA03727 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
				{
					num2 = 0;
				}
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
					if (num == 990)
					{
						break;
					}
					goto case 2;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -786525977 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
					{
						num2 = 7;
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

	public static bool KCS_CheckNotNull(this DateTime d)
	{
		int num = 1;
		bool result = default;
		string text = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						goto case 2;
					case 5:
						result = false;
						num = 13;
						break;
					case 1:
						text = KCS_StandardDateFormat(d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						result = true;
						num3 = 3;
						continue;
					case 2:
					case 3:
						return result;
					case 0:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A518B6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730105EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0);
						num = 4;
						break;
					case 4:
						if (flag)
						{
							num = 6;
							break;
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
		}
	}

	public static string KCS_Get_DateTime_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 25;
		TimeSpan timeSpan = default;
		DateTime dateTime = default;
		bool flag4 = default;
		string text = default;
		bool flag5 = default;
		DateTime dateTime2 = default;
		bool flag2 = default;
		bool flag = default;
		bool flag6 = default;
		double num4 = default;
		string result = default;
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
						if (num2 != 38)
						{
							if (num2 == 1019)
							{
								goto end_IL_0014;
							}
							goto case 28;
						}
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 2;
						continue;
					case 30:
						if (!flag4)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 28;
					case 28:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDA0D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BA6E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num3 = 34;
						}
						continue;
					case 24:
						flag5 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime2, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime2, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 28;
						}
						continue;
					case 4:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA548E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552A0C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 7;
						continue;
					case 13:
						if (!flag5)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
							{
								num3 = 31;
							}
							continue;
						}
						goto case 14;
					case 10:
						if (!flag2)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 19;
					case 5:
						if (flag)
						{
							num3 = 27;
							continue;
						}
						goto case 20;
					case 0:
						flag6 = isWithTime;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 18;
						}
						continue;
					case 25:
						dateTime2 = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 24;
						continue;
					case 27:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BE87 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 23:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(num4, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x284C3DD3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 3;
						continue;
					case 11:
					case 17:
						return result;
					case 18:
						if (!flag6)
						{
							break;
						}
						num3 = 4;
						continue;
					case 19:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EAD45 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8265 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 26;
						}
						continue;
					case 21:
						flag2 = isWithTime;
						num3 = 10;
						continue;
					case 22:
					case 31:
						goto end_IL_0010;
					case 20:
						flag3 = num4 < 30.0;
						num3 = 15;
						continue;
					case 14:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2188 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 12;
						}
						continue;
					case 2:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 4;
						}
						continue;
					case 8:
					case 16:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137FF20 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 21;
						}
						continue;
					case 3:
						flag4 = isWithTime;
						num3 = 30;
						continue;
					case 15:
						if (!flag3)
						{
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 16;
							}
							continue;
						}
						goto case 23;
					case 9:
						flag = num4 == 1.0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 15;
						}
						continue;
					case 1:
					case 6:
					case 7:
					case 12:
					case 26:
					case 29:
						break;
					}
					result = text;
					num3 = 19;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
					{
						num3 = 17;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			dateTime = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
			num = 38;
		}
	}

	public static string KCS_Get_Date_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 14;
		bool flag = default;
		bool flag6 = default;
		DateTime dateTime = default;
		TimeSpan timeSpan = default;
		DateTime dateTime2 = default;
		string text = default;
		bool flag3 = default;
		double num4 = default;
		bool flag4 = default;
		string result = default;
		bool flag5 = default;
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
						if (num2 != 35)
						{
							if (num2 == 1016)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						if (flag)
						{
							num3 = 24;
							continue;
						}
						goto case 2;
					case 19:
						if (flag6)
						{
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 16;
							}
							continue;
						}
						goto case 9;
					case 17:
						flag6 = uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 17;
						}
						continue;
					case 28:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 4;
						continue;
					case 1:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F383CD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AC56D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 3;
						continue;
					case 9:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21198A7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 15;
						continue;
					case 13:
						flag3 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 21;
						continue;
					case 21:
						if (flag3)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 0;
					case 14:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 13;
						continue;
					case 4:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 25;
						}
						continue;
					case 11:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1CBE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 20;
						}
						continue;
					case 10:
						if (flag4)
						{
							num3 = 8;
							continue;
						}
						goto case 2;
					case 8:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -489470578 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB402 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 7;
						break;
					case 6:
					case 12:
						return result;
					case 2:
					case 3:
					case 7:
					case 27:
						result = text;
						num3 = 6;
						continue;
					case 5:
					case 15:
						flag5 = isWithTime;
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 26;
						}
						continue;
					case 26:
						if (!flag5)
						{
							num3 = 27;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 26;
							}
							continue;
						}
						goto case 1;
					case 22:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A444 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 18;
						}
						continue;
					case 23:
						if (flag2)
						{
							num3 = 22;
							continue;
						}
						goto case 17;
					case 24:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EDF8F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x18104E70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 2;
						continue;
					case 0:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num = 28;
						break;
					case 16:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -740477164 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 4;
						}
						continue;
					case 20:
						flag4 = isWithTime;
						num3 = 10;
						continue;
					case 25:
						flag2 = num4 == 1.0;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 13;
						}
						continue;
					case 18:
						flag = isWithTime;
						num = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num = 35;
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
		}
	}

	public static string KCS_Get_Time(this DateTime d)
	{
		int num = 2;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -1070083929 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						break;
					case 1:
						result = text;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 10;
						}
						continue;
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
			DateTime dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B636D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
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
					goto IL_0025;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61DE2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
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
						break;
					}
					goto case 2;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AEB8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
					{
						num2 = 4;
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
				case 0:
				case 1:
					return result;
				case 2:
					break;
				}
				goto IL_003b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_003b;
				IL_003b:
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA363B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
				{
					num2 = 6;
				}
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D587F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F9A03 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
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

	public static string KCS_ToShowWeek(this DateTime d)
	{
		int num = 3;
		DateTime d2 = default;
		DateTime dateTime = default;
		string result = default;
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
							break;
						}
						goto end_IL_0014;
					case 2:
						d2 = KCS_GetEndOfWeek(d);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						dateTime = KCS_GetStartOfWeek(d);
						num3 = 2;
						continue;
					case 1:
						break;
					case 0:
						goto end_IL_0010;
					}
					return result;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			while (num2 == 991);
			result = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref dateTime, A8HDtKTj71555Mx4SXST.ffITjyAHBx5), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBB704 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), KCS_ToShowDateShort(d2), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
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
					goto IL_0025;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F263A00 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(-oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff) + 1), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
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
						break;
					}
					goto case 2;
				case 2:
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(7 - oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff)), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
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
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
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
		int num = 2;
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
							goto case 1;
						}
						dateTime = QnO4ucTjuphiVnSoO1NS.DwUTAOlWLtI(ref dateTime, 1, QnO4ucTjuphiVnSoO1NS.R3MTjCHsAri);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
					case 3:
						return result;
					case 2:
						break;
					case 0:
						result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref dateTime, -1.0, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 3;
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
			dateTime = KCS_GetStartOfMonth(d);
			num = 10;
		}
	}

	public static string KCS_GetDayOfWeek(this DateTime d)
	{
		int num = 10;
		string result = default;
		string text = default;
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
						if (num2 != 26 && num2 == 1007)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 3:
						break;
					case 18:
						goto IL_00e5;
					case 0:
					case 1:
					case 2:
					case 6:
					case 12:
					case 15:
					case 16:
					case 19:
						result = text;
						num3 = 4;
						continue;
					case 11:
						goto IL_011c;
					case 5:
						goto IL_0144;
					case 8:
						goto IL_016d;
					case 10:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9545A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 9;
						continue;
					case 4:
					case 14:
						return result;
					case 7:
						goto IL_020e;
					case 9:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 23;
						}
						continue;
					case 13:
						goto IL_026a;
					case 17:
						{
							switch (dayOfWeek)
							{
							case DayOfWeek.Tuesday:
								break;
							case DayOfWeek.Sunday:
								goto IL_00e5;
							case DayOfWeek.Friday:
								goto IL_011c;
							case DayOfWeek.Monday:
								goto IL_0144;
							case DayOfWeek.Wednesday:
								goto IL_016d;
							case DayOfWeek.Thursday:
								goto IL_020e;
							case DayOfWeek.Saturday:
								goto IL_026a;
							default:
								goto IL_02cb;
							}
							break;
						}
						IL_02cb:
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
						{
							num3 = 19;
						}
						continue;
						IL_011c:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68880222 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 6;
						continue;
						IL_026a:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1825295564 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 0;
						}
						continue;
						IL_00e5:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194B081 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num3 = 12;
						continue;
						IL_020e:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E0C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num3 = 2;
						continue;
						IL_016d:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1BB82 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 24;
						}
						continue;
						IL_0144:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D5825 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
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
			text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448103A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
			num = 26;
		}
	}

	public static int KCS_GetDayID(this DateTime d)
	{
		int num = 15;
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
						goto case 1;
					case 0:
					case 4:
						result = 6;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 2;
						}
						continue;
					case 15:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 14;
						}
						continue;
					case 10:
						result = 2;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						goto IL_0111;
					case 14:
						switch (dayOfWeek)
						{
						case DayOfWeek.Wednesday:
							break;
						case DayOfWeek.Monday:
							goto IL_0111;
						default:
							goto IL_0140;
						case DayOfWeek.Tuesday:
							goto IL_0183;
						case DayOfWeek.Saturday:
							goto IL_01b5;
						case DayOfWeek.Thursday:
							goto IL_01e7;
						case DayOfWeek.Friday:
							goto IL_0204;
						}
						goto case 10;
					case 5:
						goto IL_0183;
					case 7:
						goto IL_01b5;
					case 9:
						goto IL_01e7;
					case 8:
						goto IL_0204;
					case 1:
					case 3:
					case 6:
					case 11:
					case 12:
					case 13:
					case 16:
						{
							return result;
						}
						IL_0204:
						result = 4;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 11;
						}
						continue;
						IL_01e7:
						result = 3;
						num = 16;
						break;
						IL_01b5:
						result = 5;
						num = 23;
						break;
						IL_0183:
						result = 1;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 22;
						}
						continue;
						IL_0140:
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 0;
						}
						continue;
						IL_0111:
						result = 0;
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

	public static int KCS_GetWeekID(this DateTime d)
	{
		int num = 9;
		checked
		{
			int num4 = default;
			bool flag = default;
			DateTime dateTime = default;
			int result = default;
			int num6 = default;
			int num5 = default;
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
							if (num2 == 18)
							{
								num4 = 1;
								num3 = 11;
								continue;
							}
							goto IL_0057;
						case 2:
							flag = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref dateTime, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR) == DayOfWeek.Sunday;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 3;
							}
							continue;
						case 8:
							result = num6;
							num3 = 6;
							continue;
						case 6:
						case 7:
							return result;
						case 5:
							num6++;
							num3 = 10;
							continue;
						case 0:
						case 10:
							num4++;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
							{
								num3 = 4;
							}
							continue;
						case 3:
							if (!flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 5;
						case 4:
						case 11:
							if (num4 > num5)
							{
								num3 = 8;
								continue;
							}
							break;
						case 9:
							goto end_IL_0010;
						case 1:
							break;
						}
						goto IL_0198;
						IL_0057:
						if (num2 == 999)
						{
							break;
						}
						goto IL_0198;
						IL_0198:
						dateTime = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), num4);
						num3 = 2;
					}
					continue;
					end_IL_0010:
					break;
				}
				num5 = A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref d, A8HDtKTj71555Mx4SXST.ffITjyAHBx5) - 1;
				num = 18;
			}
		}
	}

	public static bool KCS_isWeekEnd(this DateTime d, bool isIncludeSatuday = false)
	{
		int num = 4;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						if (dayOfWeek == DayOfWeek.Sunday)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 8;
					case 4:
						break;
					case 2:
					case 10:
						result = false;
						num3 = 5;
						continue;
					case 8:
					case 11:
						if (dayOfWeek != DayOfWeek.Saturday)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 6;
					case 7:
					case 9:
						result = true;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 12;
						}
						continue;
					case 6:
						result = isIncludeSatuday;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
					case 1:
					case 3:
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
			dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
			num = 18;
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
						if (num2 != 11 && num2 == 992)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 1:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(KCS_ToShowDateShort(d2), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9A566 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), KCS_ToShowDateShort(d3), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 4;
						break;
					case 4:
						result = text;
						num = 11;
						break;
					case 2:
						d3 = KCS_GetEndOfWeek(d);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						d2 = KCS_GetStartOfWeek(d);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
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
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 2;
				case 2:
				case 3:
					return result;
				case 0:
					result = text;
					num2 = 3;
					break;
				case 1:
					text = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68880200 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F78753 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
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

	public static int KCS_Get_WorkDays(this DateTime sdate, DateTime edate)
	{
		int num = 6;
		checked
		{
			int num5 = default;
			int num6 = default;
			int num7 = default;
			int num4 = default;
			bool flag = default;
			DateTime d = default;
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
								goto case 11;
							}
							num5 = 0;
							num = 8;
							break;
						case 5:
							num6 = num7;
							num = 18;
							break;
						case 3:
						case 8:
							if (num5 > num6)
							{
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 11;
						case 7:
							num4++;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 10;
							}
							continue;
						case 10:
							num5++;
							num3 = 3;
							continue;
						case 9:
							if (flag)
							{
								num3 = 7;
								continue;
							}
							goto case 10;
						case 1:
							flag = !KCS_isWeekEnd(d);
							num3 = 9;
							continue;
						case 6:
							num7 = (int)dXd9YlTj2CrHxtyXpi9y.DwUTAOlWLtI(DateInterval.Day, sdate, edate, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1, dXd9YlTj2CrHxtyXpi9y.LIfTjKWEt82);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
							{
								num3 = 12;
							}
							continue;
						case 0:
						case 4:
							return result;
						case 11:
							d = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref sdate, num5, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 11;
							}
							continue;
						case 2:
							result = num4;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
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
	}

	public static int KCS_GetWeekNumOfMonth(this DateTime d)
	{
		int num = 1;
		DateTime d2 = default;
		int result = default;
		int num4 = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						d2 = KCS_GetEndOfMonth(d);
						num3 = 4;
						continue;
					case 0:
					case 3:
						return result;
					case 4:
						num4 = checked(KCS_GetWeekID(d2) - KCS_GetWeekID(d3) + 1);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						break;
					case 2:
						result = num4;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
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
			d3 = KCS_GetStartOfMonth(d);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
			{
				num = 8;
			}
		}
	}

	static molKCS_Ext_Datetime()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool G2NfetTJImQYaJpUMauo()
	{
		return A2m1R4TJoPt7cXYWr560 == null;
	}

	internal static molKCS_Ext_Datetime DJrQv0TJhYuGFENJgkhX()
	{
		return A2m1R4TJoPt7cXYWr560;
	}
}
