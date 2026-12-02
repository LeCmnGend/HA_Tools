using System;
using System.Collections;
using System.Reflection;
using CYJNnyMJ6nK08TNYbtw;
using Newtonsoft.Json.Linq;
using V1xf17xqaDc7ZS8uJOS;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsKCS_DATA_Tag_v2
{
	public class KCS_DATA_Tag_Value
	{
		private string _data_tag;

		private string _data_value;

		internal static KCS_DATA_Tag_Value CurlDtTlXns0NYlsT9hi;

		public string data_tag
		{
			get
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
							result = _data_tag;
							num2 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num2 = 0;
							}
							continue;
						case 0:
						case 2:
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
			set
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
							_data_tag = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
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
		}

		public string data_value
		{
			get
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
							result = _data_value;
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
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
			set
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
							_data_value = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num2 = 3;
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
		}

		public KCS_DATA_Tag_Value(string new_tag, string new_value)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
			{
				num = 1;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 1;
				case 0:
					return;
				case 1:
					data_tag = new_tag;
					num = 2;
					break;
				case 2:
					data_value = new_value;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
					{
						num = 3;
					}
					break;
				}
			}
		}

		public KCS_DATA_Tag_Value(string xText)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 989)
					{
						num = num2;
						break;
					}
					return;
				case 0:
					Set_from_String(xText);
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
					{
						num = 1;
					}
					break;
				case 1:
					return;
				}
			}
		}

		public string Get_to_String()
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
					case 0:
						result = ImnYyjxtU3yoMpU8QWa.e5XxMJGQqv(text);
						num2 = 3;
						break;
					case 2:
					case 3:
						return result;
					case 1:
						text = sjskgdToLoyr8K2SOfWb.DwUTAOlWLtI(new string[5]
						{
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E70DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638),
							data_tag,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EAF5F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638),
							data_value,
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D1CE0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea)
						}, sjskgdToLoyr8K2SOfWb.c6ZToXQW6T8);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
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

		public void Set_from_String(string xText)
		{
			int num = 6;
			bool flag2 = default;
			string[] array = default;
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
						case 5:
							if (flag2)
							{
								num3 = 14;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
								{
									num3 = 9;
								}
								continue;
							}
							goto case 0;
						case 7:
							data_tag = array[0];
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num3 = 3;
							}
							continue;
						case 1:
							if (flag)
							{
								goto end_IL_0010;
							}
							goto case 4;
						case 6:
							flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, 1, pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E0211 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 5;
							continue;
						case 3:
							data_value = ImnYyjxtU3yoMpU8QWa.vhhxvmlj6X(text);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
							{
								num3 = 16;
							}
							continue;
						case 0:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(taVZn3TjgUwPtm2WiR8k.DwUTAOlWLtI(xText, 1, taVZn3TjgUwPtm2WiR8k.k9TTjdep5mP), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F746C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							text = UcL1uvRwa9(array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE08D64 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea));
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
							{
								num3 = 7;
							}
							continue;
						case 4:
							array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(xText, new char[1] { ':' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
							num3 = 2;
							continue;
						case 9:
							xText = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(xText, 2, KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num3 = 14;
							}
							continue;
						case 8:
							return;
						}
						switch (num2)
						{
						case 997:
							break;
						default:
							return;
						case 16:
							xText = pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(xText, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) - 1), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc);
							num3 = 4;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
				{
					num = 4;
				}
			}
		}

		static KCS_DATA_Tag_Value()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool V8PODCTl6PadSjmCaDWq()
		{
			return CurlDtTlXns0NYlsT9hi == null;
		}

		internal static KCS_DATA_Tag_Value uF60QDTlOjZuS1qEIjpq()
		{
			return CurlDtTlXns0NYlsT9hi;
		}
	}

	public class KCS_DATA_Tag_Object
	{
		public ArrayList value_array;

		internal static KCS_DATA_Tag_Object wm3reWTlQGcqQNdfnOOK;

		public KCS_DATA_Tag_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
			{
				num = 1;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 989)
					{
						num = num2;
						continue;
					}
					break;
				case 0:
					return;
				case 1:
					break;
				}
				value_array = new ArrayList();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
				{
					num = 5;
				}
			}
		}

		public KCS_DATA_Tag_Object(string xText)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 989)
					{
						num = num2;
						continue;
					}
					break;
				case 0:
					return;
				case 1:
					break;
				}
				Set_from_String(xText);
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
				{
					num = 0;
				}
			}
		}

		public void Add(string new_tag, string new_value)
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
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(value_array, new KCS_DATA_Tag_Value(new_tag, new_value), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num2 = 1;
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

		public string Get_Value_by_Tag(string tag_name)
		{
			int num = 4;
			string result = default;
			string text = default;
			IEnumerator enumerator = default;
			int num4 = default;
			bool flag = default;
			KCS_DATA_Tag_Value kCS_DATA_Tag_Value = default;
			bool flag2 = default;
			int num6 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 1:
					case 2:
						return result;
					case 0:
						result = text;
						num2 = 2;
						break;
					case 4:
						text = "";
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num2 = 3;
						}
						break;
					case 3:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(value_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 11;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 != 16)
									{
										if (num4 == 996)
										{
											goto IL_00dc;
										}
									}
									else if (!flag)
									{
										num3 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
										{
											num3 = 6;
										}
										continue;
									}
									goto case 2;
								case 2:
									kCS_DATA_Tag_Value = (KCS_DATA_Tag_Value)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num3 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
									{
										num3 = 7;
									}
									continue;
								case 3:
									flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(kCS_DATA_Tag_Value.data_tag, xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4), xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(tag_name, xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num3 = 7;
									continue;
								case 0:
									break;
								case 7:
									if (!flag2)
									{
										num3 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
										{
											num3 = 5;
										}
										continue;
									}
									goto case 8;
								case 1:
								case 4:
								case 6:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 16;
									goto IL_00dc;
								case 8:
									text = kCS_DATA_Tag_Value.data_value;
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
									{
										num3 = 12;
									}
									continue;
								case 5:
									break;
									IL_00dc:
									num3 = num4;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
								{
									num5 = 6;
								}
								while (true)
								{
									switch (num5)
									{
									default:
										if (num6 == 989)
										{
											num5 = num6;
											continue;
										}
										break;
									case 1:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
										{
											num5 = 1;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 0;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		public void Set_Value_by_Tag(string tag_name, string set_value)
		{
			int num = 1;
			IEnumerator enumerator = default;
			ArrayList arrayList = default;
			KCS_DATA_Tag_Value kCS_DATA_Tag_Value = default;
			KCS_DATA_Tag_Value kCS_DATA_Tag_Value2 = default;
			bool flag = default;
			bool flag2 = default;
			int num8 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					IL_0010:
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						case 0:
							try
							{
								enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(value_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
								int num4 = 3;
								while (true)
								{
									IL_0071:
									int num5 = num4;
									while (true)
									{
										IL_0075:
										int num6 = num5;
										while (true)
										{
											switch (num6)
											{
											default:
												if (num5 != 18)
												{
													if (num5 == 998)
													{
														goto IL_0075;
													}
													goto case 5;
												}
												goto case 3;
											case 5:
											case 8:
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, kCS_DATA_Tag_Value, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num4 = 18;
												break;
											case 0:
												kCS_DATA_Tag_Value = (KCS_DATA_Tag_Value)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
												num6 = 6;
												continue;
											case 7:
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, kCS_DATA_Tag_Value2, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num6 = 10;
												continue;
											case 3:
											case 10:
												flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num6 = 9;
												continue;
											case 1:
												kCS_DATA_Tag_Value2 = new KCS_DATA_Tag_Value(tag_name, set_value);
												num6 = 7;
												continue;
											case 6:
												flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Value.data_tag, tag_name, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
												num4 = 2;
												break;
											case 2:
												if (!flag2)
												{
													num6 = 12;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
													{
														num6 = 5;
													}
													continue;
												}
												goto case 1;
											case 9:
												if (!flag)
												{
													num4 = 4;
													break;
												}
												goto case 0;
											case 4:
												goto end_IL_0079;
											}
											goto IL_0071;
											continue;
											end_IL_0079:
											break;
										}
										break;
									}
									break;
								}
							}
							finally
							{
								if (enumerator is IDisposable)
								{
									int num7 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
									{
										num7 = 0;
									}
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 989)
											{
												num7 = num8;
												continue;
											}
											break;
										case 0:
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num7 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
											{
												num7 = 1;
											}
											continue;
										case 1:
											break;
										}
										break;
									}
								}
							}
							goto case 3;
						case 2:
							return;
						case 3:
							b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(value_array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
							num = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num = 10;
							}
							goto end_IL_0014;
						case 1:
							arrayList = new ArrayList();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
							{
								num3 = 4;
							}
							continue;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							AwvuNYT5uaMhgdiJpf47.DwUTAOlWLtI(value_array, arrayList, AwvuNYT5uaMhgdiJpf47.rN1T5CoQn14);
							num3 = 2;
							continue;
						}
						goto IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					break;
				}
			}
		}

		public string Get_to_String()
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
						result = DataTag_Array_to_String(value_array);
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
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

		public void Set_from_String(string xText)
		{
			int num = 1;
			IEnumerator enumerator = default;
			ArrayList arrayList = default;
			int num6 = default;
			string xText2 = default;
			bool flag = default;
			int num8 = default;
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
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						case 2:
							return;
						case 1:
							value_array = new ArrayList();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 4;
							}
							continue;
						case 3:
							try
							{
								enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
								int num4 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
								{
									num4 = 0;
								}
								while (true)
								{
									int num5;
									switch (num4)
									{
									case 1:
										return;
									default:
										if (num6 != 12)
										{
											if (num6 != 992)
											{
												return;
											}
											goto IL_00a4;
										}
										AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(value_array, new KCS_DATA_Tag_Value(xText2), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
										num5 = 3;
										goto IL_00a0;
									case 4:
										if (!flag)
										{
											num4 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
											{
												num4 = 1;
											}
											break;
										}
										goto case 2;
									case 0:
									case 3:
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num5 = 4;
										goto IL_00a0;
									case 2:
										{
											xText2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
											num5 = 12;
											goto IL_00a0;
										}
										IL_00a0:
										num6 = num5;
										goto IL_00a4;
										IL_00a4:
										num4 = num6;
										break;
									}
								}
							}
							finally
							{
								int num7;
								if (!(enumerator is IDisposable))
								{
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num7 = 1;
									}
									goto IL_01b6;
								}
								goto IL_01da;
								IL_01b2:
								num7 = num8;
								goto IL_01b6;
								IL_01da:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num8 = 2;
								goto IL_01b2;
								IL_01b6:
								switch (num7)
								{
								case 0:
									goto IL_01da;
								case 1:
									goto end_IL_0179;
								case 2:
									goto end_IL_0179;
								}
								if (num8 == 990)
								{
									goto IL_01b2;
								}
								goto IL_01da;
								end_IL_0179:;
							}
						case 0:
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
				arrayList = DataTag_String_to_Array(xText);
				num = 3;
			}
		}

		public KCS_DATA_Tag_Object Get_Null()
		{
			int num = 2;
			KCS_DATA_Tag_Object result = default;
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
						result = new KCS_DATA_Tag_Object();
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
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

		public bool isNull()
		{
			int num = 1;
			bool result = default;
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
								goto case 3;
							}
							goto case 5;
						case 2:
							result = true;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
							{
								num3 = 6;
							}
							continue;
						case 3:
						case 4:
						case 6:
							return result;
						case 0:
							if (!flag)
							{
								break;
							}
							goto case 2;
						case 1:
							flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(value_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 0;
							}
							continue;
						case 5:
							result = false;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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
				num = 13;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
				{
					num = 5;
				}
			}
		}

		static KCS_DATA_Tag_Object()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool tLvyTsTlGKfbugsXLCey()
		{
			return wm3reWTlQGcqQNdfnOOK == null;
		}

		internal static KCS_DATA_Tag_Object eRDADSTlJLpikk9C1P61()
		{
			return wm3reWTlQGcqQNdfnOOK;
		}
	}

	public class KCS_DATA_Tag_Array
	{
		public ArrayList object_array;

		internal static KCS_DATA_Tag_Array mr2vCrTlF4F9suSc82Bm;

		public KCS_DATA_Tag_Array()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
			{
				num = 4;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 989)
					{
						num = num2;
						break;
					}
					return;
				case 1:
					return;
				case 0:
					object_array = new ArrayList();
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
					{
						num = 1;
					}
					break;
				}
			}
		}

		public KCS_DATA_Tag_Array(string xText)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 989)
					{
						num = num2;
						break;
					}
					return;
				case 1:
					return;
				case 0:
					Set_from_String(xText);
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
					{
						num = 1;
					}
					break;
				}
			}
		}

		public void Add(KCS_DATA_Tag_Object new_object)
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0021;
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_0035;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0035;
					IL_0035:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(object_array, new_object, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
					{
						num2 = 4;
					}
				}
			}
		}

		public void Clear()
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0021;
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_0035;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0035;
					IL_0035:
					object_array = new ArrayList();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
					{
						num2 = 6;
					}
				}
			}
		}

		public int Count()
		{
			int num = 2;
			int result = default;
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
						result = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc);
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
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

		public string Find_Value(string match_tag, string match_value, string find_tag)
		{
			int num = 2;
			string result = default;
			string text = default;
			IEnumerator enumerator = default;
			int num4 = default;
			bool flag2 = default;
			bool flag = default;
			KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
			int num7 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 3:
					case 4:
						return result;
					case 0:
						result = text;
						num2 = 3;
						break;
					case 2:
						text = "";
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num2 = 4;
						}
						break;
					case 1:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(object_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num3 = 7;
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 != 15)
									{
										if (num4 == 995)
										{
											goto IL_00b2;
										}
										goto case 5;
									}
									if (!flag2)
									{
										num3 = 3;
										continue;
									}
									goto case 2;
								case 1:
								case 3:
								case 7:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num3 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
									{
										num3 = 0;
									}
									continue;
								case 2:
									text = kCS_DATA_Tag_Object.Get_Value_by_Tag(find_tag);
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
									{
										num3 = 3;
									}
									continue;
								case 4:
									kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
									{
										num3 = 5;
									}
									continue;
								case 0:
									if (!flag)
									{
										num3 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
										{
											num3 = 6;
										}
										continue;
									}
									goto case 4;
								case 5:
								{
									flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(match_tag), match_value, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									int num5 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
									{
										num5 = 15;
									}
									num4 = num5;
									goto IL_00b2;
								}
								case 6:
									break;
									IL_00b2:
									num3 = num4;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
								{
									num6 = 2;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_026b;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
									{
										num6 = 0;
									}
									continue;
									end_IL_026b:
									break;
								}
							}
						}
						goto case 0;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		public bool Set_Value(string match_tag, string match_value, string find_tag, string update_value)
		{
			int num = 9;
			IEnumerator enumerator = default;
			int num6 = default;
			bool flag4 = default;
			KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
			bool flag3 = default;
			bool flag2 = default;
			ArrayList arrayList = default;
			int num8 = default;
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
							if (num2 != 17)
							{
								if (num2 == 998)
								{
									goto end_IL_0014;
								}
							}
							else
							{
								try
								{
									enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(object_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
									int num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
									{
										num4 = 0;
									}
									while (true)
									{
										switch (num4)
										{
										default:
											if (num6 != 16)
											{
												if (num6 == 996)
												{
													goto IL_00ca;
												}
												goto case 4;
											}
											if (!flag4)
											{
												num4 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
												{
													num4 = 4;
												}
												continue;
											}
											goto case 6;
										case 7:
											kCS_DATA_Tag_Object.Set_Value_by_Tag(find_tag, update_value);
											num4 = 4;
											continue;
										case 8:
											flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(match_tag), match_value, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
											num4 = 2;
											continue;
										case 0:
										case 5:
										{
											flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											int num5 = 16;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
											{
												num5 = 4;
											}
											num6 = num5;
											goto IL_00ca;
										}
										case 6:
											kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											num4 = 8;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
											{
												num4 = 6;
											}
											continue;
										case 2:
											if (flag3)
											{
												num4 = 7;
												continue;
											}
											break;
										case 4:
											flag2 = true;
											num4 = 3;
											continue;
										case 3:
											break;
										case 1:
											goto end_IL_00ce;
											IL_00ca:
											num4 = num6;
											continue;
										}
										AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, kCS_DATA_Tag_Object, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
										num4 = 5;
										continue;
										end_IL_00ce:
										break;
									}
								}
								finally
								{
									int num7;
									if (!(enumerator is IDisposable))
									{
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
										{
											num7 = 7;
										}
										goto IL_0260;
									}
									goto IL_02a8;
									IL_0260:
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 990)
											{
												goto IL_025c;
											}
											goto end_IL_0260;
										case 0:
											goto end_IL_0260;
										case 2:
											break;
										case 1:
											goto end_IL_0260;
										}
										goto IL_02a8;
										IL_025c:
										num7 = num8;
										continue;
										end_IL_0260:
										break;
									}
									goto end_IL_0223;
									IL_02a8:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
									{
										num7 = 7;
									}
									goto IL_0260;
									end_IL_0223:;
								}
							}
							goto case 8;
						case 1:
						case 6:
							b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(object_array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 15;
							}
							continue;
						case 9:
							break;
						case 5:
							if (!flag)
							{
								num3 = 6;
								continue;
							}
							goto case 4;
						case 4:
							result = false;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num3 = 7;
							}
							continue;
						case 8:
							flag = !flag2;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							result = true;
							num3 = 2;
							continue;
						case 0:
							AwvuNYT5uaMhgdiJpf47.DwUTAOlWLtI(object_array, arrayList, AwvuNYT5uaMhgdiJpf47.rN1T5CoQn14);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 3;
							}
							continue;
						case 2:
						case 7:
						case 10:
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
				arrayList = new ArrayList();
				num = 17;
			}
		}

		public void Remove_Object(string match_tag, string match_value)
		{
			int num = 9;
			checked
			{
				int num5 = default;
				int num6 = default;
				KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
				bool flag = default;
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
								goto case 11;
							case 5:
								num5 = num6;
								num3 = 10;
								continue;
							case 8:
								num6 = 0;
								num3 = 11;
								continue;
							case 2:
							case 7:
								kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(object_array, num6, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								num3 = 6;
								continue;
							case 4:
								if (flag)
								{
									num = 5;
									break;
								}
								goto case 3;
							case 3:
								num6++;
								num = 18;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
								{
									num = 17;
								}
								break;
							case 1:
							case 10:
								QtNd0eT5B45xYbZTFnvl.DwUTAOlWLtI(object_array, num5, QtNd0eT5B45xYbZTFnvl.AL6T5bySBiK);
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
								{
									num3 = 0;
								}
								continue;
							case 6:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(match_tag), match_value, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num3 = 4;
								continue;
							case 0:
								return;
							case 11:
								if (num6 <= num4)
								{
									num3 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
									{
										num3 = 6;
									}
									continue;
								}
								goto case 1;
							case 9:
								num4 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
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

		public KCS_DATA_Tag_Object Get_First()
		{
			int num = 1;
			KCS_DATA_Tag_Object result = default;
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							result = (KCS_DATA_Tag_Object)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(object_array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 0;
							}
							break;
						case 2:
						case 3:
						case 5:
							return result;
						case 4:
							result = null;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num3 = 10;
							}
							break;
						case 0:
							if (flag)
							{
								goto end_IL_0010;
							}
							goto case 4;
						case 1:
							flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 3;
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
				num = 12;
			}
		}

		public KCS_DATA_Tag_Object Get_Last()
		{
			int num = 2;
			bool flag = default;
			KCS_DATA_Tag_Object result = default;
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
							if (num2 != 12 && num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						case 1:
							if (flag)
							{
								num3 = 4;
								continue;
							}
							break;
						case 3:
							break;
						case 0:
						case 5:
							return result;
						case 4:
							result = (KCS_DATA_Tag_Object)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(object_array, checked(P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1), zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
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
				result = null;
				num = 12;
			}
		}

		public ArrayList Get_Array_by_Tag(string tag_name)
		{
			int num = 4;
			ArrayList arrayList = default;
			ArrayList result = default;
			IEnumerator enumerator = default;
			int num4 = default;
			bool flag = default;
			KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
			int num7 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 4:
						arrayList = new ArrayList();
						num2 = 3;
						break;
					case 1:
						result = arrayList;
						num2 = 2;
						break;
					case 0:
					case 2:
						return result;
					case 3:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(object_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num3 = 2;
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 != 12)
									{
										if (num4 == 992)
										{
											goto IL_00b2;
										}
										goto case 1;
									}
									if (!flag)
									{
										num3 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
										{
											num3 = 0;
										}
										continue;
									}
									goto case 4;
								case 3:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, kCS_DATA_Tag_Object.Get_Value_by_Tag(tag_name), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
									{
										num3 = 11;
									}
									continue;
								case 1:
								case 2:
								{
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									int num5 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num5 = 12;
									}
									num4 = num5;
									goto IL_00b2;
								}
								case 4:
									kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num3 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
									{
										num3 = 4;
									}
									continue;
								case 0:
									break;
									IL_00b2:
									num3 = num4;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
								{
									num6 = 1;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_01fb;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
									{
										num6 = 6;
									}
									continue;
									end_IL_01fb:
									break;
								}
							}
						}
						goto case 1;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		public void Update_AtLast(KCS_DATA_Tag_Object tag_object)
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
						Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(object_array, checked(P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1), tag_object, Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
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

		public void SortByTag(string tag_name)
		{
			int num = 9;
			checked
			{
				int num8 = default;
				int num5 = default;
				int num9 = default;
				KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
				KCS_DATA_Tag_Object kCS_DATA_Tag_Object2 = default;
				int num4 = default;
				bool flag = default;
				int num10 = default;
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
									goto case 9;
								}
								goto case 5;
							case 2:
								num8++;
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
								{
									num3 = 8;
								}
								continue;
							case 8:
								num5 = 0;
								num = 19;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
								{
									num = 23;
								}
								break;
							case 6:
							case 11:
								if (num8 > num9)
								{
									num = 16;
									break;
								}
								goto case 12;
							case 12:
								kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(object_array, num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								num3 = 10;
								continue;
							case 10:
								kCS_DATA_Tag_Object2 = (KCS_DATA_Tag_Object)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(object_array, num8, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								num3 = 3;
								continue;
							case 1:
								return;
							case 13:
								num8 = num4;
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
								{
									num3 = 19;
								}
								continue;
							case 7:
								if (flag)
								{
									num3 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
									{
										num3 = 20;
									}
									continue;
								}
								goto case 2;
							case 4:
								num9 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
								num3 = 13;
								continue;
							case 9:
								num10 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(object_array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 2;
								num3 = 8;
								continue;
							case 16:
								num5++;
								num3 = 5;
								continue;
							case 15:
							{
								ArrayList arrayList = object_array;
								int num6;
								object Value_ = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, num6 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								ArrayList arrayList2;
								int num7;
								object Value_2 = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2 = object_array, num7 = num8, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList2, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Value_2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num6, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Value_, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num3 = 2;
								}
								continue;
							}
							case 3:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Object.Get_Value_by_Tag(tag_name), kCS_DATA_Tag_Object2.Get_Value_by_Tag(tag_name), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) > 0;
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
								{
									num3 = 5;
								}
								continue;
							case 5:
								if (num5 > num10)
								{
									return;
								}
								num3 = 14;
								continue;
							case 0:
							case 14:
								num4 = num5 + 1;
								num3 = 4;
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

		public string Get_to_String()
		{
			int num = 3;
			ArrayList arrayList = default;
			IEnumerator enumerator = default;
			int num4 = default;
			KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
			bool flag = default;
			int num6 = default;
			string result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_002d;
					case 3:
						arrayList = new ArrayList();
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num2 = 2;
						}
						continue;
					case 2:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(object_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 0;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 != 12)
									{
										if (num4 == 992)
										{
											goto IL_00b6;
										}
										goto case 2;
									}
									goto end_IL_00ba;
								case 0:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, kCS_DATA_Tag_Object.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num3 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
									{
										num3 = 4;
									}
									continue;
								case 1:
								case 3:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num3 = 2;
									continue;
								case 4:
									break;
								case 2:
									{
										if (flag)
										{
											break;
										}
										num4 = 12;
										goto IL_00b6;
									}
									IL_00b6:
									num3 = num4;
									continue;
								}
								kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
								{
									num3 = 0;
								}
								continue;
								end_IL_00ba:
								break;
							}
						}
						finally
						{
							int num5;
							if (!(enumerator is IDisposable))
							{
								num5 = 2;
								goto IL_01bf;
							}
							goto IL_0207;
							IL_0207:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num5 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num5 = 1;
							}
							goto IL_01bf;
							IL_01bf:
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 == 990)
									{
										goto IL_01bb;
									}
									goto end_IL_01bf;
								case 2:
									goto end_IL_01bf;
								case 0:
									break;
								case 1:
									goto end_IL_01bf;
								}
								goto IL_0207;
								IL_01bb:
								num5 = num6;
								continue;
								end_IL_01bf:
								break;
							}
						}
						goto case 0;
					case 0:
						result = DataTag_UniversalArray_to_String(arrayList);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
					case 4:
						break;
					}
					goto IL_0280;
					IL_002d:
					if (num == 992)
					{
						break;
					}
					goto IL_0280;
					IL_0280:
					return result;
				}
			}
		}

		public void Set_from_String(string xText)
		{
			int num = 1;
			IEnumerator enumerator = default;
			ArrayList arrayList = default;
			KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
			bool flag = default;
			string xText2 = default;
			int num7 = default;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 3:
						return;
					case 2:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num3 = 4;
							while (true)
							{
								int num4 = num3;
								do
								{
									int num5 = num4;
									while (true)
									{
										switch (num5)
										{
										case 0:
											return;
										default:
											if (num4 == 13)
											{
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(object_array, kCS_DATA_Tag_Object, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num5 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
												{
													num5 = 0;
												}
												continue;
											}
											goto end_IL_0068;
										case 2:
											if (!flag)
											{
												num5 = 11;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
												{
													num5 = 0;
												}
												continue;
											}
											goto case 1;
										case 1:
											xText2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
											num5 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
											{
												num5 = 3;
											}
											continue;
										case 4:
										case 5:
											flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num5 = 2;
											continue;
										case 3:
											break;
										}
										goto end_IL_0064;
										continue;
										end_IL_0068:
										break;
									}
									continue;
									end_IL_0064:
									break;
								}
								while (num4 == 993);
								kCS_DATA_Tag_Object = new KCS_DATA_Tag_Object(xText2);
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
								{
									num3 = 3;
								}
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num6 = 5;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num6 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
										{
											num6 = 1;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
						}
					case 0:
						arrayList = DataTag_UniversalString_to_Array(xText);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num2 = 0;
						}
						continue;
					case 1:
						object_array = new ArrayList();
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num2 = 0;
						}
						continue;
					}
					break;
				}
			}
			while (num == 991);
		}

		static KCS_DATA_Tag_Array()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool JVgBkfTll5ojjSdvYPbZ()
		{
			return mr2vCrTlF4F9suSc82Bm == null;
		}

		internal static KCS_DATA_Tag_Array NTFjQATlWWq2qp9GNFVC()
		{
			return mr2vCrTlF4F9suSc82Bm;
		}
	}

	public const int KCS_DataTag_Object_Type_01_Value = 1;

	public const int KCS_DataTag_Object_Type_02_Object = 2;

	public const int KCS_DataTag_Object_Type_03_Array = 3;

	private const string SYS_DATA_TAG_Splitter = ":";

	private const string SYS_DATA_TAG_OpenSign = "{";

	private const string SYS_DATA_TAG_CloseSign = "}";

	private const string SYS_DATA_TAG_OpenSign_Array = "[";

	private const string SYS_DATA_TAG_CloseSign_Array = "]";

	internal static clsKCS_DATA_Tag_v2 v1UL9HTQNYrxvH13mZps;

	public clsKCS_DATA_Tag_v2()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
		{
			num = 2;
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

	public static ArrayList DataTag_String_to_Array(string xText)
	{
		int num = 29;
		checked
		{
			int num8 = default;
			ArrayList result = default;
			ArrayList arrayList = default;
			int num6 = default;
			int num7 = default;
			int num4 = default;
			bool flag7 = default;
			int num5 = default;
			string text2 = default;
			bool flag2 = default;
			string text = default;
			bool flag6 = default;
			bool flag4 = default;
			bool flag = default;
			bool flag3 = default;
			bool flag5 = default;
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
							if (num2 != 50)
							{
								if (num2 == 1031)
								{
									goto end_IL_0014;
								}
								goto case 6;
							}
							num8 = XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6);
							num3 = 39;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 34;
							}
							continue;
						case 15:
							result = arrayList;
							num = 13;
							break;
						case 34:
							num6 = num7;
							num3 = 40;
							continue;
						case 31:
							num4++;
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 19;
							}
							continue;
						case 5:
							if (!flag7)
							{
								num3 = 16;
								continue;
							}
							goto case 42;
						case 6:
						case 7:
							num5 = 1;
							num3 = 25;
							continue;
						case 11:
							result = arrayList;
							num3 = 9;
							continue;
						case 4:
							result = arrayList;
							num3 = 17;
							continue;
						case 37:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text2, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
							{
								num3 = 12;
							}
							continue;
						case 16:
						case 41:
							num4 = 1;
							num3 = 49;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
							{
								num3 = 3;
							}
							continue;
						case 42:
							result = arrayList;
							num3 = 19;
							continue;
						case 2:
							if (flag2)
							{
								num3 = 36;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
								{
									num3 = 15;
								}
								continue;
							}
							goto case 1;
						case 23:
						case 24:
							flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB62074 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 2;
							continue;
						case 38:
							if (!flag6)
							{
								num = 14;
								break;
							}
							goto case 11;
						case 20:
							if (flag4)
							{
								num3 = 33;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
								{
									num3 = 27;
								}
								continue;
							}
							goto case 33;
						case 25:
						case 26:
						case 32:
							flag7 = num5 >= XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6);
							num = 5;
							break;
						case 35:
							text = BqTVOWTjLb0dKbIpdZG0.DwUTAOlWLtI(xText, num6, 1, BqTVOWTjLb0dKbIpdZG0.mJnTjXeAUis);
							num3 = 8;
							continue;
						case 28:
							flag6 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xText, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 38;
							continue;
						case 27:
							text2 = BqTVOWTjLb0dKbIpdZG0.DwUTAOlWLtI(xText, num5, num6 - num5 + 1, BqTVOWTjLb0dKbIpdZG0.mJnTjXeAUis);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
							{
								num3 = 37;
							}
							continue;
						case 3:
							num7 = num5 + 1;
							num = 50;
							break;
						case 40:
						case 43:
							if (num6 > num8)
							{
								num3 = 32;
								continue;
							}
							goto case 35;
						case 21:
						case 39:
							flag = eEZ94UTjPfgGlyFaSt3a.DwUTAOlWLtI(xText, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47208CA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), eEZ94UTjPfgGlyFaSt3a.T3xTjS6tCpQ) < 0;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 8:
							flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAC4D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 10;
							continue;
						case 29:
							arrayList = new ArrayList();
							num3 = 44;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 28;
							}
							continue;
						case 30:
							if (!flag5)
							{
								num3 = 39;
								continue;
							}
							goto case 4;
						case 33:
							num6++;
							num3 = 43;
							continue;
						case 14:
						case 18:
							flag5 = eEZ94UTjPfgGlyFaSt3a.DwUTAOlWLtI(xText, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04851A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), eEZ94UTjPfgGlyFaSt3a.T3xTjS6tCpQ) < 0;
							num3 = 47;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 30;
							}
							continue;
						case 10:
							if (!flag3)
							{
								num3 = 23;
								continue;
							}
							goto case 31;
						case 9:
						case 13:
						case 17:
						case 19:
						case 22:
							return result;
						case 12:
							num5 = num6 + 1;
							num3 = 26;
							continue;
						case 1:
							flag4 = num4 == 0;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 20;
							}
							continue;
						case 36:
							num4--;
							num3 = 38;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							if (!flag)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
								{
									num3 = 17;
								}
								continue;
							}
							goto case 15;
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

	public static string DataTag_Array_to_String(ArrayList xArray)
	{
		int num = 2;
		string result = default;
		string text = default;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag2 = default;
		ArrayList arrayList = default;
		KCS_DATA_Tag_Value kCS_DATA_Tag_Value = default;
		int num7 = default;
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
						if (num2 != 15 && num2 == 996)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 5:
						result = text;
						num3 = 3;
						continue;
					case 0:
						result = "";
						num = 15;
						break;
					case 6:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num4 = 4;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 != 992)
										{
											goto end_IL_00cb;
										}
										goto IL_00c7;
									}
									if (!flag2)
									{
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
										{
											num4 = 1;
										}
										continue;
									}
									break;
								case 3:
								case 4:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num5 = 12;
									goto IL_00c7;
								case 0:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, kCS_DATA_Tag_Value.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 3;
									continue;
								case 2:
									break;
								case 1:
									goto end_IL_00cb;
									IL_00c7:
									num4 = num5;
									continue;
								}
								kCS_DATA_Tag_Value = (KCS_DATA_Tag_Value)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num4 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
								{
									num4 = 0;
								}
								continue;
								end_IL_00cb:
								break;
							}
						}
						finally
						{
							int num6;
							if (!(enumerator is IDisposable))
							{
								num6 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
								{
									num6 = 0;
								}
								goto IL_01fa;
							}
							goto IL_0242;
							IL_01fa:
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										goto IL_01f6;
									}
									goto end_IL_01fa;
								case 0:
									goto end_IL_01fa;
								case 1:
									break;
								case 2:
									goto end_IL_01fa;
								}
								goto IL_0242;
								IL_01f6:
								num6 = num7;
								continue;
								end_IL_01fa:
								break;
							}
							goto end_IL_01bd;
							IL_0242:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 2;
							goto IL_01fa;
							end_IL_01bd:;
						}
						goto case 4;
					case 4:
						text = C7A1CK2a3d(arrayList, "");
						num3 = 5;
						continue;
					case 2:
						flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(xArray, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
					case 7:
						return result;
					case 1:
						if (flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 8;
					case 8:
						arrayList = new ArrayList();
						num = 6;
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

	public static ArrayList DataTag_UniversalString_to_Array(string xText)
	{
		int num = 14;
		checked
		{
			int num8 = default;
			int num5 = default;
			int num7 = default;
			bool flag4 = default;
			bool flag6 = default;
			bool flag3 = default;
			ArrayList result = default;
			ArrayList arrayList = default;
			bool flag = default;
			int num4 = default;
			int num6 = default;
			string text2 = default;
			bool flag7 = default;
			string text = default;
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
							if (num2 != 48)
							{
								if (num2 == 1029)
								{
									goto end_IL_0014;
								}
								goto case 13;
							}
							num8 = num5 + 1;
							num3 = 30;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
							{
								num3 = 48;
							}
							continue;
						case 32:
							num7 = 1;
							num3 = 5;
							continue;
						case 29:
							flag4 = eEZ94UTjPfgGlyFaSt3a.DwUTAOlWLtI(xText, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3FA5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), eEZ94UTjPfgGlyFaSt3a.T3xTjS6tCpQ) < 0;
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num3 = 6;
							}
							continue;
						case 13:
							flag6 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xText, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
							{
								num3 = 1;
							}
							continue;
						case 12:
							flag3 = eEZ94UTjPfgGlyFaSt3a.DwUTAOlWLtI(xText, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63D0E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), eEZ94UTjPfgGlyFaSt3a.T3xTjS6tCpQ) < 0;
							num3 = 10;
							continue;
						case 28:
							result = arrayList;
							num = 3;
							break;
						case 26:
							if (!flag)
							{
								num3 = 22;
								continue;
							}
							goto case 16;
						case 40:
							num8 = 1;
							num3 = 17;
							continue;
						case 27:
						case 37:
							if (num5 <= num4)
							{
								num = 15;
								break;
							}
							goto case 17;
						case 8:
							num5 = num6;
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 37;
							}
							continue;
						case 21:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A1CD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 40;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 26;
							}
							continue;
						case 4:
							if (flag7)
							{
								num3 = 35;
								continue;
							}
							goto case 21;
						case 36:
							text = BqTVOWTjLb0dKbIpdZG0.DwUTAOlWLtI(xText, num8 + 1, num5 - num8 - 1, BqTVOWTjLb0dKbIpdZG0.mJnTjXeAUis);
							num3 = 31;
							continue;
						case 16:
							num7--;
							num3 = 37;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
							{
								num3 = 0;
							}
							continue;
						case 17:
						case 18:
						case 30:
							flag5 = num8 >= XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num3 = 24;
							}
							continue;
						case 24:
							if (flag5)
							{
								num3 = 40;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num3 = 28;
								}
								continue;
							}
							goto case 32;
						case 7:
							flag7 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A4FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num = 4;
							break;
						case 19:
						case 34:
							num5++;
							num3 = 27;
							continue;
						case 1:
							if (flag6)
							{
								num3 = 41;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 12;
						case 5:
							num6 = num8 + 1;
							num3 = 33;
							continue;
						case 9:
							result = arrayList;
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 36;
							}
							continue;
						case 41:
							result = arrayList;
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
							{
								num3 = 29;
							}
							continue;
						case 15:
						case 38:
							text2 = BqTVOWTjLb0dKbIpdZG0.DwUTAOlWLtI(xText, num5, 1, BqTVOWTjLb0dKbIpdZG0.mJnTjXeAUis);
							num3 = 7;
							continue;
						case 3:
						case 11:
						case 20:
						case 23:
						case 39:
							return result;
						case 35:
							num7++;
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num3 = 1;
							}
							continue;
						case 6:
							if (flag4)
							{
								num = 2;
								break;
							}
							goto case 40;
						case 10:
							if (flag3)
							{
								num3 = 9;
								continue;
							}
							goto case 29;
						case 0:
						case 22:
							flag2 = num7 == 0;
							num3 = 25;
							continue;
						case 25:
							if (!flag2)
							{
								num3 = 27;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
								{
									num3 = 34;
								}
								continue;
							}
							goto case 36;
						case 2:
							result = arrayList;
							num3 = 39;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 26;
							}
							continue;
						case 33:
							num4 = XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(xText, XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6);
							num3 = 8;
							continue;
						case 31:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num = 48;
							break;
						case 14:
							arrayList = new ArrayList();
							num3 = 13;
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

	public static string DataTag_UniversalArray_to_String(ArrayList xArray)
	{
		int num = 2;
		bool flag3 = default;
		string result = default;
		bool flag2 = default;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num6 = default;
		string text = default;
		string text2 = default;
		bool flag = default;
		int num8 = default;
		string text3 = default;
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
						if (num2 != 20 && num2 == 1001)
						{
							goto end_IL_0014;
						}
						goto case 7;
					case 4:
						flag3 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(xArray, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 5;
						}
						continue;
					case 9:
						result = "";
						num3 = 12;
						continue;
					case 5:
						if (!flag3)
						{
							num3 = 11;
							continue;
						}
						goto case 9;
					case 8:
						result = "";
						num3 = 7;
						continue;
					case 7:
					case 12:
					case 13:
						return result;
					case 2:
						flag2 = xArray == null;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 15;
						}
						continue;
					case 1:
						if (flag2)
						{
							num3 = 8;
							continue;
						}
						goto case 4;
					case 10:
					case 11:
						arrayList = new ArrayList();
						num3 = 3;
						continue;
					case 6:
						break;
					case 3:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xArray, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								int num5;
								switch (num4)
								{
								default:
									if (num6 != 13)
									{
										if (num6 == 993)
										{
											goto IL_01d9;
										}
										goto case 0;
									}
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, text, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 5;
									continue;
								case 1:
									text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -2103392266 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BD749 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
									num5 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
									{
										num5 = 5;
									}
									goto IL_01d5;
								case 3:
									if (flag)
									{
										break;
									}
									num5 = 2;
									goto IL_01d5;
								case 0:
								case 5:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 3;
									continue;
								case 4:
									break;
								case 2:
									goto end_IL_01dd;
									IL_01d9:
									num4 = num6;
									continue;
									IL_01d5:
									num6 = num5;
									goto IL_01d9;
								}
								text2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
								{
									num4 = 9;
								}
								continue;
								end_IL_01dd:
								break;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
								{
									num7 = 1;
								}
								goto IL_0350;
							}
							goto IL_0398;
							IL_0350:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_034c;
									}
									goto end_IL_0350;
								case 1:
									goto end_IL_0350;
								case 2:
									break;
								case 0:
									goto end_IL_0350;
								}
								goto IL_0398;
								IL_034c:
								num7 = num8;
								continue;
								end_IL_0350:
								break;
							}
							goto end_IL_0313;
							IL_0398:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num7 = 0;
							}
							goto IL_0350;
							end_IL_0313:;
						}
						break;
					case 0:
						goto end_IL_0010;
					}
					text3 = C7A1CK2a3d(arrayList, "");
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
					{
						num3 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = text3;
			num = 20;
		}
	}

	public static string DataTag_GetValueByTag(string xText, string TagName)
	{
		int num = 4;
		KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		string result = default;
		string text = default;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		KCS_DATA_Tag_Value kCS_DATA_Tag_Value = default;
		bool flag2 = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						kCS_DATA_Tag_Object = new KCS_DATA_Tag_Object(xText);
						num = 3;
						break;
					case 0:
					case 2:
						return result;
					case 1:
						result = text;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(kCS_DATA_Tag_Object.value_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 2;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 16)
									{
										if (num5 != 996)
										{
											break;
										}
										goto IL_00c4;
									}
									if (!flag)
									{
										num4 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
										{
											num4 = 1;
										}
										continue;
									}
									goto case 7;
								case 7:
									text = kCS_DATA_Tag_Value.data_value;
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num4 = 14;
									}
									continue;
								case 5:
									if (!flag2)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
										{
											num4 = 13;
										}
										continue;
									}
									goto case 3;
								case 8:
									goto end_IL_00c8;
								case 3:
									kCS_DATA_Tag_Value = (KCS_DATA_Tag_Value)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 6;
									continue;
								case 6:
									flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Value.data_tag, TagName, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num5 = 16;
									goto IL_00c4;
								case 1:
								case 2:
								case 4:
									break;
								case 0:
									goto end_IL_00c8;
									IL_00c4:
									num4 = num5;
									continue;
								}
								flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num4 = 5;
								continue;
								end_IL_00c8:
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
								{
									num6 = 0;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_024e;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
									{
										num6 = 2;
									}
									continue;
									end_IL_024e:
									break;
								}
							}
						}
						goto case 1;
					case 4:
						text = "";
						num = 11;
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

	public static string DataTag_GetValueByTag(KCS_DATA_Tag_Object xObject, string TagName)
	{
		int num = 2;
		string result = default;
		IEnumerator enumerator = default;
		int num4 = default;
		bool flag = default;
		string text = default;
		KCS_DATA_Tag_Value kCS_DATA_Tag_Value = default;
		bool flag2 = default;
		int num7 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 992)
					{
						goto end_IL_0014;
					}
					goto case 1;
				case 3:
				case 4:
					return result;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(xObject.value_array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 3;
						while (true)
						{
							int num5;
							switch (num3)
							{
							default:
								if (num4 != 16)
								{
									if (num4 != 996)
									{
										break;
									}
									goto IL_006e;
								}
								goto end_IL_0072;
							case 2:
								if (!flag)
								{
									num3 = 16;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
									{
										num3 = 4;
									}
									continue;
								}
								goto case 6;
							case 1:
								goto end_IL_0072;
							case 6:
								text = kCS_DATA_Tag_Value.data_value;
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
								{
									num3 = 1;
								}
								continue;
							case 7:
								kCS_DATA_Tag_Value = (KCS_DATA_Tag_Value)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num5 = 5;
								goto IL_006a;
							case 8:
								if (!flag2)
								{
									num5 = 16;
									goto IL_006a;
								}
								goto case 7;
							case 5:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kCS_DATA_Tag_Value.data_tag, TagName, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
								{
									num3 = 2;
								}
								continue;
							case 0:
							case 3:
							case 4:
								break;
								IL_006a:
								num4 = num5;
								goto IL_006e;
								IL_006e:
								num3 = num4;
								continue;
							}
							flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
							num3 = 8;
							continue;
							end_IL_0072:
							break;
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num6 = 1;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 989)
									{
										num6 = num7;
										continue;
									}
									break;
								case 1:
									break;
								case 0:
									goto end_IL_0222;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
								{
									num6 = 0;
								}
								continue;
								end_IL_0222:
								break;
							}
						}
					}
					break;
				case 2:
					text = "";
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
					{
						num2 = 8;
					}
					continue;
				case 0:
					break;
				}
				result = text;
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
				{
					num2 = 0;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static string DataTag_Class_to_String(object xvalue)
	{
		int num = 1;
		string to_String = default;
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
					to_String = DataTag_Class_to_DataTagObject(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xvalue, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx)).Get_to_String();
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					return to_String;
				}
				break;
			}
		}
	}

	public static KCS_DATA_Tag_Object DataTag_Class_to_DataTagObject(object xvalue)
	{
		int num = 7;
		int num4 = default;
		KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		string new_tag = default;
		string new_value = default;
		bool flag2 = default;
		bool flag = default;
		PropertyInfo[] array = default;
		PropertyInfo[] array2 = default;
		KCS_DATA_Tag_Object result = default;
		object obj = default;
		PropertyInfo propertyInfo = default;
		Type type = default;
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
							goto case 14;
						}
						num4 = checked(num4 + 1);
						num3 = 10;
						continue;
					case 11:
					case 16:
						kCS_DATA_Tag_Object.Add(new_tag, new_value);
						num = 26;
						break;
					case 12:
						if (flag2)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 14;
							}
							continue;
						}
						goto case 18;
					case 4:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						goto case 14;
					case 19:
						kCS_DATA_Tag_Object = new KCS_DATA_Tag_Object();
						num3 = 13;
						continue;
					case 13:
						array = array2;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
					case 3:
						return result;
					case 18:
						new_value = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 15;
						}
						continue;
					case 0:
						new_value = molKCS_Ext_Datetime.KCS_StandardTimeFormat(NwFn4UTyxL3JIVFVRFFq.DwUTAOlWLtI(obj, NwFn4UTyxL3JIVFVRFFq.XpGTy4qDmBj));
						num3 = 16;
						continue;
					case 5:
						new_tag = DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(propertyInfo, DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB);
						num3 = 17;
						continue;
					case 14:
						propertyInfo = array[num4];
						num3 = 5;
						continue;
					case 1:
						num4 = 0;
						num3 = 8;
						continue;
					case 15:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(oAIi9bT9gQKPwXHKCnty.DwUTAOlWLtI(propertyInfo, oAIi9bT9gQKPwXHKCnty.L9WT9dDnQqq), DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB), xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0E022 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 26;
						}
						continue;
					case 17:
						obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(OSjt0dT987hO98fA0MkR.DwUTAOlWLtI(propertyInfo, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xvalue, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), OSjt0dT987hO98fA0MkR.YGUT9Ul8QEw), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 15;
						}
						continue;
					case 7:
						type = JLKuVbTyDVlXXDkE4Am4.DwUTAOlWLtI(xvalue, JLKuVbTyDVlXXDkE4Am4.PlYTyR5oPLu);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 25;
						}
						continue;
					case 6:
						array2 = iPd6JkTyjtEpKyTrJhD1.DwUTAOlWLtI(type, iPd6JkTyjtEpKyTrJhD1.ByxTy5TYZRN);
						num3 = 19;
						continue;
					case 9:
						result = kCS_DATA_Tag_Object;
						num3 = 2;
						continue;
					case 8:
					case 10:
						flag = num4 < array.Length;
						num = 4;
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

	public static object DataTag_String_to_Class<T>(string xText)
	{
		KCS_DATA_Tag_Object datatag_object = new KCS_DATA_Tag_Object(xText);
		return DataTag_Object_to_Class<T>(datatag_object);
	}

	public static object DataTag_Object_to_Class<T>(KCS_DATA_Tag_Object datatag_object)
	{
		T val = Activator.CreateInstance<T>();
		PropertyInfo[] array = iPd6JkTyjtEpKyTrJhD1.DwUTAOlWLtI(val.GetType(), iPd6JkTyjtEpKyTrJhD1.ByxTy5TYZRN);
		PropertyInfo[] array2 = array;
		foreach (PropertyInfo propertyInfo in array2)
		{
			string tagName = DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(propertyInfo, DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB);
			object obj = DataTag_GetValueByTag(datatag_object, tagName);
			string text = xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(oAIi9bT9gQKPwXHKCnty.DwUTAOlWLtI(propertyInfo, oAIi9bT9gQKPwXHKCnty.L9WT9dDnQqq), DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB), xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4);
			if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D6F84 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
			{
				if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CC337 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
				{
					if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E03B3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
					{
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E673EE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7D605 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								if (obj == null || wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2) || wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31370B82 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
								{
									GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, false, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
								}
								else
								{
									GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, P8WOHgTyMD5G7Nn7UaKG.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), P8WOHgTyMD5G7Nn7UaKG.EC3Tyv8O947), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
								}
							}
							else if (hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(oAIi9bT9gQKPwXHKCnty.DwUTAOlWLtI(propertyInfo, oAIi9bT9gQKPwXHKCnty.L9WT9dDnQqq), DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB), xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A88CF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba))
							{
								if (obj == null || wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
								{
									GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, 0, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
								}
								else
								{
									GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, Helper_String.KCS_StringToInteger(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP)), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
								}
							}
							else if (obj != null && !wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
							{
								GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
							}
						}
						else if (obj == null || wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
						{
							GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, 0, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
						}
						else
						{
							GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, zdVLZ2TyaWiCNHPZHqcf.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), zdVLZ2TyaWiCNHPZHqcf.nq6Tye4QVpp), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
						}
					}
					else if (obj == null || wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
					{
						GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, 0, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
					}
					else
					{
						GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, rm2gmJTyfU37476SueFe.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), rm2gmJTyfU37476SueFe.dv6TysmZfEH), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
					}
				}
				else if (obj == null || wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
				{
					GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, UVIaRETyY7g8ZcHaFVAc.DwUTAOlWLtI(0, UVIaRETyY7g8ZcHaFVAc.PdNTymhRJHT), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
				}
				else
				{
					GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, YdimdcTytEcvkHZ6H8CZ.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), YdimdcTytEcvkHZ6H8CZ.zOITyqcOLIY), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
				}
			}
			else if (obj != null && !wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(obj, "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2))
			{
				GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, S9Ij0UTHjj2qtBqLBeKS.DwUTAOlWLtI(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP), S9Ij0UTHjj2qtBqLBeKS.BX6TH5U6gD5), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
			}
		}
		return val;
	}

	public static object DataTag_JObject_to_Class<T>(JObject xobject)
	{
		T val = Activator.CreateInstance<T>();
		PropertyInfo[] array = iPd6JkTyjtEpKyTrJhD1.DwUTAOlWLtI(val.GetType(), iPd6JkTyjtEpKyTrJhD1.ByxTy5TYZRN);
		PropertyInfo[] array2 = array;
		foreach (PropertyInfo propertyInfo in array2)
		{
			string text = DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(propertyInfo, DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB);
			string text2 = qiKqPNT48Rjt0qQtAQ0W.DwUTAOlWLtI(SWBOQ7T4tIQw4NjeNY5m.DwUTAOlWLtI(xobject, text, SWBOQ7T4tIQw4NjeNY5m.zimT4qlXeXb), qiKqPNT48Rjt0qQtAQ0W.CPHT4UpTuoo);
			string text3 = xSMJveT9QbrdyCarXq5B.DwUTAOlWLtI(DnX6hgT9t5TLvMUMPSLQ.DwUTAOlWLtI(oAIi9bT9gQKPwXHKCnty.DwUTAOlWLtI(propertyInfo, oAIi9bT9gQKPwXHKCnty.L9WT9dDnQqq), DnX6hgT9t5TLvMUMPSLQ.uOUT9quo3yB), xSMJveT9QbrdyCarXq5B.uCtT9GnxVG4);
			if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD0E53 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
			{
				if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B2EE2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
				{
					if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x295AF338 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
					{
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194E1F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1771084246 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26D118 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F260E56 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, true, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
									}
									else
									{
										GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, q9hjnVTy6asyJGZNxShG.DwUTAOlWLtI(text2, q9hjnVTy6asyJGZNxShG.RFuTyOEKVD9), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
									}
								}
								else
								{
									GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, false, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
								}
							}
							else
							{
								GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, text2, GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
							}
						}
						else
						{
							GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, WLllBxTyLMh04EBcHNwK.DwUTAOlWLtI(text2, WLllBxTyLMh04EBcHNwK.XFFTyXirTpb), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
						}
					}
					else
					{
						GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, D5kPABTy8EXtqvj1p2Le.DwUTAOlWLtI(text2, D5kPABTy8EXtqvj1p2Le.MUKTyUY8Fo6), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
					}
				}
				else
				{
					GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, odSHZUTygqOLbGYPB8Wq.DwUTAOlWLtI(text2, odSHZUTygqOLbGYPB8Wq.zOETydAoboF), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
				}
			}
			else
			{
				GgS92MT9LPBqp5fAZjRK.DwUTAOlWLtI(propertyInfo, val, S9Ij0UTHjj2qtBqLBeKS.DwUTAOlWLtI(text2, S9Ij0UTHjj2qtBqLBeKS.BX6TH5U6gD5), GgS92MT9LPBqp5fAZjRK.KSCT9XyMPOK);
			}
		}
		return val;
	}

	private static string UcL1uvRwa9(object P_0, object P_1)
	{
		int num = 3;
		checked
		{
			bool flag2 = default;
			int num5 = default;
			int num4 = default;
			string text = default;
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
							if (num2 != 22)
							{
								if (num2 == 1003)
								{
									goto end_IL_0014;
								}
								goto case 8;
							}
							goto IL_01bd;
						case 10:
							flag2 = ((Array)P_0).Length > 2;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 7;
							}
							continue;
						case 0:
						case 15:
							if (num5 > num4)
							{
								num = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
								{
									num = 22;
								}
								break;
							}
							goto case 6;
						case 1:
							num5++;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 0;
							}
							continue;
						case 7:
							num5 = 2;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num3 = 15;
							}
							continue;
						case 11:
							if (flag2)
							{
								num3 = 5;
								continue;
							}
							goto IL_01bd;
						case 9:
							text = (string)((object[])P_0)[1];
							num3 = 10;
							continue;
						case 13:
							if (flag)
							{
								num = 4;
								break;
							}
							goto case 9;
						case 8:
						case 12:
						case 14:
							return result;
						case 6:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, (string)P_1, (string)((object[])P_0)[num5], FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num = 1;
							break;
						case 3:
							text = "";
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num3 = 21;
							}
							continue;
						case 2:
							flag = ((Array)P_0).Length <= 1;
							num3 = 13;
							continue;
						case 4:
							result = "";
							num3 = 12;
							continue;
						case 5:
							{
								num4 = ((Array)P_0).Length - 1;
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
								{
									num3 = 7;
								}
								continue;
							}
							IL_01bd:
							result = text;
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
	}

	private static string C7A1CK2a3d(object P_0, object P_1, bool P_2 = false)
	{
		int num = 3;
		checked
		{
			bool flag2 = default;
			int num4 = default;
			string text = default;
			string result = default;
			int num5 = default;
			bool flag3 = default;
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
							if (num2 != 27)
							{
								if (num2 == 1008)
								{
									goto end_IL_0014;
								}
								goto case 7;
							}
							if (flag2)
							{
								num = 12;
								break;
							}
							goto case 19;
						case 6:
							num4++;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 9;
							}
							continue;
						case 11:
							text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, (string)P_1, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(P_0, num4, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 6;
							continue;
						case 7:
						case 16:
						case 20:
							return result;
						case 18:
							result = "";
							num3 = 7;
							continue;
						case 8:
							num4 = 1;
							num3 = 14;
							continue;
						case 13:
						case 17:
							text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(P_0, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 4;
							continue;
						case 0:
						case 1:
							num5 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(P_0, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
							num3 = 8;
							continue;
						case 19:
							result = text;
							num3 = 20;
							continue;
						case 3:
							flag3 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(P_0, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
							num = 2;
							break;
						case 9:
						case 14:
							if (num4 > num5)
							{
								num3 = 15;
								continue;
							}
							goto case 11;
						case 4:
							flag = P_2;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num3 = 5;
							}
							continue;
						case 2:
							if (!flag3)
							{
								num3 = 17;
								continue;
							}
							goto case 18;
						case 10:
							text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(P_1, zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(P_0, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 27;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 0;
							}
							continue;
						case 15:
							flag2 = P_2;
							num = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num = 27;
							}
							break;
						case 5:
							if (!flag)
							{
								num3 = 1;
								continue;
							}
							goto case 10;
						case 12:
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, (string)P_1, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num3 = 19;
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

	static clsKCS_DATA_Tag_v2()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool TPMml0TQ1vXAtNNwptJI()
	{
		return v1UL9HTQNYrxvH13mZps == null;
	}

	internal static clsKCS_DATA_Tag_v2 RyFpKcTQZMvjLxsIa1Bw()
	{
		return v1UL9HTQNYrxvH13mZps;
	}
}
