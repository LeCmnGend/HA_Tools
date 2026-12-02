using System;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using PJ01gXV7uS9lHSa9iax;

namespace kcs_login;

[StandardModule]
public sealed class molKCS_Ext_Datetime
{
	internal static molKCS_Ext_Datetime usQtYAwnpARuGgw83N34;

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
				case 2:
					result = fk6aA6V4D0rFX3WKfsk.pBsVySABOX(NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3FBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V));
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
				goto IL_00b0;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00b0;
				IL_00b0:
				return result;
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B6036 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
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
					if (num == 990)
					{
						break;
					}
					goto case 1;
				case 1:
					result = fk6aA6V4D0rFX3WKfsk.pBsVySABOX(KCS_StandardTimeFormat(d));
					num2 = 6;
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77B38 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 7;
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
					goto IL_0025;
				case 2:
					result = fk6aA6V4D0rFX3WKfsk.pBsVySABOX(KCS_StandardDateFormat(d));
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3FBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AC593 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
				{
					num2 = 2;
				}
			}
		}
	}

	public static bool KCS_CheckNotNull(this DateTime d)
	{
		int num = 5;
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
							num3 = 2;
							continue;
						}
						goto IL_0043;
					case 4:
						flag = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F8537 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730105EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0);
						num3 = 3;
						continue;
					case 0:
						result = false;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						text = KCS_StandardDateFormat(d);
						num3 = 4;
						continue;
					case 1:
					case 2:
					case 6:
						break;
					case 3:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 0;
					}
					goto IL_014a;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_014a;
					IL_014a:
					return result;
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
		int num = 2;
		bool flag5 = default;
		string text = default;
		TimeSpan timeSpan = default;
		DateTime dateTime2 = default;
		bool flag3 = default;
		bool flag2 = default;
		DateTime dateTime = default;
		bool flag4 = default;
		double num4 = default;
		string result = default;
		bool flag6 = default;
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
						if (num2 != 37)
						{
							if (num2 == 1018)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (!flag5)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 29;
							}
							continue;
						}
						goto case 10;
					case 10:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B13E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69798D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 22;
						}
						continue;
					case 30:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 23;
						continue;
					case 12:
						if (flag3)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 6;
					case 1:
						flag2 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 19;
						continue;
					case 14:
					case 28:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BEDB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 20;
						continue;
					case 18:
						flag4 = num4 == 1.0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 21;
						}
						continue;
					case 15:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26C57C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E962B1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 13;
						break;
					case 6:
					case 13:
					case 16:
					case 22:
					case 29:
						result = text;
						num3 = 8;
						continue;
					case 19:
						if (!flag2)
						{
							num3 = 4;
							continue;
						}
						goto case 3;
					case 20:
						flag6 = isWithTime;
						num3 = 27;
						continue;
					case 8:
					case 24:
						return result;
					case 27:
						if (flag6)
						{
							num3 = 9;
							continue;
						}
						goto case 6;
					case 7:
						flag5 = isWithTime;
						num = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num = 37;
						}
						break;
					case 4:
					case 11:
						dateTime2 = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num3 = 30;
						continue;
					case 21:
						if (flag4)
						{
							num3 = 17;
							continue;
						}
						goto case 25;
					case 26:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(num4, mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1C8C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						flag3 = isWithTime;
						num3 = 12;
						continue;
					case 2:
						dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
						{
							num3 = 25;
						}
						continue;
					case 3:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BA6E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 16;
						continue;
					case 17:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D47F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num = 7;
						break;
					case 9:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x2FB113F5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AE2E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 6;
						break;
					case 5:
						if (!flag)
						{
							num3 = 28;
							continue;
						}
						goto case 26;
					case 23:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 18;
						continue;
					case 25:
						flag = num4 < 30.0;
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

	public static string KCS_Get_Date_HumanLook(this DateTime d, bool isWithTime = false)
	{
		int num = 17;
		string text = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag2 = default;
		DateTime dateTime2 = default;
		double num4 = default;
		TimeSpan timeSpan = default;
		bool flag3 = default;
		string result = default;
		bool flag4 = default;
		bool flag = default;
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
						if (num2 != 37)
						{
							if (num2 == 1018)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						goto case 5;
					case 2:
					case 25:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF326 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 24;
						}
						continue;
					case 9:
						if (flag6)
						{
							num3 = 29;
							continue;
						}
						goto case 4;
					case 14:
						if (!flag5)
						{
							num3 = 8;
							continue;
						}
						goto case 21;
					case 16:
						flag2 = (IwmEdjTjhfjkhKyJNBwt.DwUTAOlWLtI(XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IwmEdjTjhfjkhKyJNBwt.MJrTj9ktDqp) == 0) & (x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi) == x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref dateTime2, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi)) & (uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime2, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK));
						num3 = 18;
						continue;
					case 18:
						if (flag2)
						{
							num = 19;
							break;
						}
						goto case 3;
					case 21:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47205140 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552A0C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 37;
						break;
					case 10:
						flag6 = num4 == 1.0;
						num = 9;
						break;
					case 0:
						num4 = aOuAO1TjxRe7YAy9sRXM.DwUTAOlWLtI(ref timeSpan, aOuAO1TjxRe7YAy9sRXM.xBdTj4RAeIY);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 10;
						}
						continue;
					case 12:
						flag5 = isWithTime;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 14;
						}
						continue;
					case 15:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBA374 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB43F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 23;
						continue;
					case 17:
						dateTime2 = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
						num3 = 16;
						continue;
					case 29:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A17D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
						num3 = 30;
						continue;
					case 27:
						if (!flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 1;
					case 5:
					case 8:
					case 13:
					case 23:
						result = text;
						num3 = 20;
						continue;
					case 6:
						if (!flag4)
						{
							goto case 5;
						}
						num3 = 15;
						continue;
					case 22:
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8700736 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 26;
						}
						continue;
					case 4:
						flag = uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) == uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime2, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK);
						num3 = 11;
						continue;
					case 19:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B19E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 12;
						continue;
					case 30:
						flag4 = isWithTime;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						dateTime = XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref dateTime2, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh);
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 17;
						}
						continue;
					case 24:
					case 26:
						flag3 = isWithTime;
						num3 = 27;
						continue;
					case 7:
					case 20:
						return result;
					case 1:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15408A89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1525918998 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 6;
						}
						continue;
					case 28:
						timeSpan = IDCRwrTj121XaTtIRG59.DwUTAOlWLtI(ref dateTime, XGGFonTjoDAONWWOlChK.DwUTAOlWLtI(ref d, XGGFonTjoDAONWWOlChK.c7RTjIiXJlh), IDCRwrTj121XaTtIRG59.swiTjZAqkgq);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						if (!flag)
						{
							num3 = 25;
							continue;
						}
						goto case 22;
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
							goto case 3;
						}
						text = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF36C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
						num3 = 3;
						continue;
					case 3:
						result = text;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
					case 2:
						return result;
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
			DateTime dateTime = NMetgQTjTLmlTNlWC6pV.DwUTAOlWLtI(NMetgQTjTLmlTNlWC6pV.D7yTjw7Fou0);
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
			{
				num = 10;
			}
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BED9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
					{
						num2 = 0;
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F798A5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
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

	public static string KCS_ToShortDate(this DateTime d)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F798CD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D9CD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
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
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE07068 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0081;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0081;
				IL_0081:
				return result;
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0ADA89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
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

	public static string KCS_ToShowWeek(this DateTime d)
	{
		int num = 1;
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
							goto case 2;
						}
						d2 = KCS_GetEndOfWeek(d);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						result = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref dateTime, A8HDtKTj71555Mx4SXST.ffITjyAHBx5), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2116C11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), KCS_ToShowDateShort(d2), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 2;
						continue;
					case 2:
					case 3:
						return result;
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
			dateTime = KCS_GetStartOfWeek(d);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
			{
				num = 7;
			}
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
				result = NsqrbuT9zQppAtf715aM.DwUTAOlWLtI(ref d, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A50796 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), NsqrbuT9zQppAtf715aM.cPhTjA6sZ0V);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
				{
					num2 = 5;
				}
			}
		}
	}

	public static DateTime KCS_GetStartOfWeek(this DateTime d)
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
					result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref d, checked(-oJSTKCTji4nmoUSlLp2y.DwUTAOlWLtI(d, FirstDayOfWeek.Monday, oJSTKCTji4nmoUSlLp2y.b0eTjrw2Yff) + 1), cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0077;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0077;
				IL_0077:
				return result;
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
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
				result = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), 1);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
				{
					num2 = 7;
				}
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
					case 3:
						dateTime = KCS_GetStartOfMonth(d);
						num3 = 2;
						continue;
					case 0:
						break;
					case 2:
						dateTime = QnO4ucTjuphiVnSoO1NS.DwUTAOlWLtI(ref dateTime, 1, QnO4ucTjuphiVnSoO1NS.R3MTjCHsAri);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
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
			result = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref dateTime, -1.0, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
			num = 10;
		}
	}

	public static string KCS_GetDayOfWeek(this DateTime d)
	{
		int num = 6;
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
						goto case 1;
					case 11:
					case 17:
						return result;
					case 18:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B954B2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 16;
						}
						continue;
					case 6:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0285B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 5;
						}
						continue;
					case 12:
						goto IL_0173;
					case 1:
					case 3:
					case 4:
					case 7:
					case 8:
					case 13:
					case 14:
					case 15:
						result = text;
						num3 = 11;
						continue;
					case 5:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
						num3 = 2;
						continue;
					case 10:
						goto IL_01e7;
					case 2:
						switch (dayOfWeek)
						{
						case DayOfWeek.Thursday:
							break;
						case DayOfWeek.Saturday:
							goto IL_0173;
						case DayOfWeek.Sunday:
							goto IL_01e7;
						default:
							goto IL_0233;
						case DayOfWeek.Wednesday:
							goto IL_024c;
						case DayOfWeek.Friday:
							goto IL_0298;
						case DayOfWeek.Tuesday:
							goto IL_02f9;
						case DayOfWeek.Monday:
							goto IL_0327;
						}
						goto case 18;
					case 19:
						goto IL_024c;
					case 16:
						goto IL_0298;
					case 0:
						goto IL_02f9;
					case 9:
						goto IL_0327;
						IL_0327:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0285B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num = 26;
						break;
						IL_02f9:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0E031 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num3 = 3;
						continue;
						IL_0298:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C927F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 16;
						}
						continue;
						IL_024c:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997C657 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 4;
						continue;
						IL_0233:
						num3 = 13;
						continue;
						IL_01e7:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -693975784 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
						num3 = 15;
						continue;
						IL_0173:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E97D89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911);
						num = 8;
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

	public static int KCS_GetDayID(this DateTime d)
	{
		int num = 9;
		DayOfWeek dayOfWeek = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto IL_00e6;
						}
						switch (dayOfWeek)
						{
						case DayOfWeek.Friday:
							break;
						case DayOfWeek.Thursday:
							goto IL_00e6;
						case DayOfWeek.Wednesday:
							goto IL_00f4;
						case DayOfWeek.Monday:
							goto IL_0117;
						case DayOfWeek.Tuesday:
							goto IL_013a;
						default:
							goto IL_0178;
						case DayOfWeek.Saturday:
							goto IL_01d3;
						}
						goto case 15;
					case 0:
					case 2:
					case 4:
					case 7:
					case 8:
					case 11:
					case 13:
					case 16:
						return result;
					case 15:
						result = 4;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 10;
						}
						continue;
					case 12:
						goto IL_00e6;
					case 6:
						goto IL_00f4;
					case 14:
						goto IL_0117;
					case 5:
						goto IL_013a;
					case 3:
						goto IL_01d3;
					case 9:
						break;
					case 1:
					case 10:
						{
							result = 6;
							num3 = 13;
							continue;
						}
						IL_00f4:
						result = 2;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 8;
						}
						continue;
						IL_00e6:
						result = 3;
						num3 = 2;
						continue;
						IL_01d3:
						result = 5;
						num3 = 7;
						continue;
						IL_0178:
						num3 = 10;
						continue;
						IL_013a:
						result = 1;
						num3 = 11;
						continue;
						IL_0117:
						result = 0;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 0;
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
			dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
			num = 23;
		}
	}

	public static int KCS_GetWeekID(this DateTime d)
	{
		int num = 9;
		checked
		{
			int num5 = default;
			int num6 = default;
			DateTime dateTime = default;
			bool flag = default;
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
								goto case 5;
							}
							num5 = 1;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
							{
								num3 = 4;
							}
							continue;
						case 8:
							num6++;
							num3 = 7;
							continue;
						case 3:
						case 10:
							dateTime = new DateTime(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), num5);
							num = 6;
							break;
						case 6:
							flag = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref dateTime, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR) == DayOfWeek.Sunday;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 1;
							}
							continue;
						case 7:
							num5++;
							num3 = 5;
							continue;
						case 5:
						case 11:
							if (num5 <= num4)
							{
								num3 = 10;
								continue;
							}
							goto case 0;
						case 2:
						case 4:
							return result;
						case 0:
							result = num6;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							if (flag)
							{
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 7;
						case 9:
							num4 = A8HDtKTj71555Mx4SXST.DwUTAOlWLtI(ref d, A8HDtKTj71555Mx4SXST.ffITjyAHBx5) - 1;
							num = 18;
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
	}

	public static bool KCS_isWeekEnd(this DateTime d, bool isIncludeSatuday = false)
	{
		int num = 3;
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
							goto case 1;
						}
						goto case 4;
					case 0:
					case 7:
						if (dayOfWeek != DayOfWeek.Saturday)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
							{
								num3 = 14;
							}
							continue;
						}
						break;
					case 9:
						break;
					case 1:
					case 5:
						result = false;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
					case 6:
					case 10:
						return result;
					case 2:
						if (dayOfWeek != DayOfWeek.Sunday)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 8;
					case 8:
						result = true;
						num3 = 10;
						continue;
					case 3:
						dayOfWeek = tQ9nR4TjBEJbs1OPXjBA.DwUTAOlWLtI(ref d, tQ9nR4TjBEJbs1OPXjBA.gR3TjbHgLyR);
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
			result = isIncludeSatuday;
			num = 17;
		}
	}

	public static string KCS_GetWeekTitle(this DateTime d)
	{
		int num = 1;
		DateTime d2 = default;
		string result = default;
		string text = default;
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
							goto case 0;
						}
						d2 = KCS_GetEndOfWeek(d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						result = text;
						num3 = 3;
						continue;
					case 0:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(KCS_ToShowDateShort(d3), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953BE63 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), KCS_ToShowDateShort(d2), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 4;
						continue;
					case 1:
						break;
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
			d3 = KCS_GetStartOfWeek(d);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
			{
				num = 8;
			}
		}
	}

	public static string KCS_GetMonthTitle(this DateTime d)
	{
		int num = 2;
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
					goto case 0;
				case 0:
				case 3:
					return result;
				case 1:
					result = text;
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
					{
						num2 = 0;
					}
					break;
				case 2:
					text = RKdOZBToakspGZsiXJmG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50800B4C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(x6vlMeTjjKPpoVa4Zygf.DwUTAOlWLtI(ref d, x6vlMeTjjKPpoVa4Zygf.HdJTj5EYYAi), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABABFD9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref d, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK), HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RKdOZBToakspGZsiXJmG.cquToeT8itu);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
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

	public static int KCS_Get_WorkDays(this DateTime sdate, DateTime edate)
	{
		int num = 10;
		checked
		{
			int num5 = default;
			bool flag = default;
			DateTime d = default;
			int num6 = default;
			int result = default;
			int num4 = default;
			int num7 = default;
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
							if (num2 == 19)
							{
								goto case 11;
							}
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 9;
						case 6:
							num5 = 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
							{
								num3 = 11;
							}
							continue;
						case 8:
							flag = !KCS_isWeekEnd(d);
							num3 = 4;
							continue;
						case 4:
							if (!flag)
							{
								num3 = 3;
								continue;
							}
							goto case 2;
						case 10:
							num6 = (int)dXd9YlTj2CrHxtyXpi9y.DwUTAOlWLtI(DateInterval.Day, sdate, edate, FirstDayOfWeek.Sunday, FirstWeekOfYear.Jan1, dXd9YlTj2CrHxtyXpi9y.LIfTjKWEt82);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 7;
							}
							continue;
						case 3:
						case 12:
							break;
						case 1:
						case 7:
							return result;
						case 2:
							num4++;
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 5;
							}
							continue;
						case 11:
							if (num5 > num7)
							{
								num3 = 5;
								continue;
							}
							goto case 0;
						case 9:
							num7 = num6;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
							{
								num3 = 2;
							}
							continue;
						case 5:
							result = num4;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							d = cl17iNTjkEgTKB3WLcWG.DwUTAOlWLtI(ref sdate, num5, cl17iNTjkEgTKB3WLcWG.cyTTj3JuHqQ);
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
				num5++;
				num = 19;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
				{
					num = 10;
				}
			}
		}
	}

	public static int KCS_GetWeekNumOfMonth(this DateTime d)
	{
		int num = 4;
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
							goto case 0;
						}
						d2 = KCS_GetEndOfMonth(d);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
					case 2:
						return result;
					case 3:
						result = num4;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
						num4 = checked(KCS_GetWeekID(d2) - KCS_GetWeekID(d3) + 1);
						num3 = 3;
						continue;
					case 4:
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
			d3 = KCS_GetStartOfMonth(d);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
			{
				num = 0;
			}
		}
	}

	static molKCS_Ext_Datetime()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool k5IQ1QwnVFVPulZ8qr9D()
	{
		return usQtYAwnpARuGgw83N34 == null;
	}

	internal static molKCS_Ext_Datetime OwOiQOwnnwrCbI7sw4dH()
	{
		return usQtYAwnpARuGgw83N34;
	}
}
