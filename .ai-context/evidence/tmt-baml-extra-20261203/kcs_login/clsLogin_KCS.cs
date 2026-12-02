using System;
using System.Collections;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using sxuBq2Kx13oxjXAqdCc;
using z5DpHxpPnNasTXMWBOp;

namespace kcs_login;

public class clsLogin_KCS
{
	public struct STR_KCS_LOGIN_INFO
	{
		public string email;

		public string password;

		public bool is_autologin;

		public string hdd_info;

		private static object I6WmU0w0j1UPAY6ITpJb;

		public void Set_Default()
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
							switch (num2)
							{
							case 991:
								break;
							default:
								goto end_IL_0010;
							case 10:
								goto IL_00b6;
							}
							break;
						case 1:
							email = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536F7881 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							return;
						case 0:
							goto end_IL_0010;
						case 2:
							{
								hdd_info = clsFunc_HDD.Return_MACAddress();
								num3 = 3;
								continue;
							}
							IL_00b6:
							is_autologin = false;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
							{
								num3 = 2;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				password = "";
				num = 10;
			}
		}

		public string Get_to_String()
		{
			int num = 1;
			ArrayList arrayList = default;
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
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 4;
							}
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E8D527 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), email), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 4;
							continue;
						case 0:
							result = text;
							num3 = 6;
							continue;
						case 4:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB034E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), password), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 4;
							}
							continue;
						case 7:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE23D88 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), hdd_info), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 2;
							continue;
						case 3:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFCF2CB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(is_autologin, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 7;
							continue;
						case 5:
						case 6:
							return result;
						case 1:
							break;
						case 2:
							text = Ve9SYgpWJGvC1CNUHPe.fxEpS43LSs(arrayList);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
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
				arrayList = new ArrayList();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
				{
					num = 14;
				}
			}
		}

		public void Set_from_String(string xText)
		{
			int num = 1;
			int num9 = default;
			IEnumerator enumerator = default;
			int num6 = default;
			string data_value = default;
			string data_tag = default;
			bool flag = default;
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
			int num8 = default;
			int num11 = default;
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
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num2 = 7;
						}
						continue;
					case 2:
						return;
					case 0:
						try
						{
							ArrayList arrayList = Ve9SYgpWJGvC1CNUHPe.vVppzRy6gJ(xText);
							int num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 1;
							}
							while (true)
							{
								switch (num3)
								{
								case 0:
									return;
								default:
									if (num9 != 989)
									{
										return;
									}
									break;
								case 1:
									try
									{
										enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num4 = 13;
										while (true)
										{
											int num5;
											clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
											switch (num4)
											{
											default:
												if (num6 == 31)
												{
													return;
												}
												if (num6 == 1011)
												{
													goto IL_00dc;
												}
												goto case 6;
											case 12:
											case 19:
												hdd_info = data_value;
												num4 = 5;
												continue;
											case 22:
												if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -1498887001 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
												{
													num4 = 12;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
													{
														num4 = 26;
													}
													continue;
												}
												goto case 1;
											case 1:
											case 2:
											case 4:
											case 5:
											case 10:
											case 13:
											case 16:
												flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num4 = 23;
												continue;
											case 17:
												if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A68CEC1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
												{
													num4 = 17;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
													{
														num4 = 8;
													}
													continue;
												}
												goto case 9;
											case 6:
												data_tag = sTR_DATA_TAG3.data_tag;
												num5 = 11;
												goto IL_00d8;
											case 11:
												if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE80DF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
												{
													num4 = 15;
													continue;
												}
												goto case 17;
											case 23:
												if (!flag)
												{
													num5 = 31;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
													{
														num5 = 28;
													}
													goto IL_00d8;
												}
												goto case 21;
											case 18:
												is_autologin = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
												num4 = 10;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
												{
													num4 = 1;
												}
												continue;
											case 3:
												data_value = sTR_DATA_TAG3.data_value;
												num4 = 6;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
												{
													num4 = 18;
												}
												continue;
											case 7:
												sTR_DATA_TAG2 = default;
												num4 = 9;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
												{
													num4 = 0;
												}
												continue;
											case 15:
											case 20:
												email = data_value;
												num4 = 16;
												continue;
											case 8:
											case 14:
												password = data_value;
												num4 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
												{
													num4 = 26;
												}
												continue;
											case 9:
												if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1575729848 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
												{
													num4 = 24;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
													{
														num4 = 22;
													}
													continue;
												}
												goto case 18;
											case 21:
											{
												object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
												if (obj == null)
												{
													num4 = 7;
													continue;
												}
												sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
												break;
											}
											case 0:
												{
													sTR_DATA_TAG = sTR_DATA_TAG2;
													break;
												}
												IL_00dc:
												num4 = num6;
												continue;
												IL_00d8:
												num6 = num5;
												goto IL_00dc;
											}
											sTR_DATA_TAG3 = sTR_DATA_TAG;
											num4 = 3;
										}
									}
									finally
									{
										int num7;
										if (!(enumerator is IDisposable))
										{
											num7 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
											{
												num7 = 5;
											}
											goto IL_0503;
										}
										goto IL_0536;
										IL_0503:
										while (true)
										{
											switch (num7)
											{
											default:
												if (num8 == 990)
												{
													goto IL_04ff;
												}
												goto end_IL_0503;
											case 1:
												goto end_IL_0503;
											case 2:
												break;
											case 0:
												goto end_IL_0503;
											}
											goto IL_0536;
											IL_04ff:
											num7 = num8;
											continue;
											end_IL_0503:
											break;
										}
										goto end_IL_04c6;
										IL_0536:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
										{
											num7 = 5;
										}
										goto IL_0503;
										end_IL_04c6:;
									}
								}
								num3 = num9;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num10 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num10 = 1;
							}
							while (true)
							{
								switch (num10)
								{
								case 0:
									return;
								default:
									if (num11 == 989)
									{
										num10 = num11;
										continue;
									}
									break;
								case 1:
									break;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num10 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
								{
									num10 = 5;
								}
							}
						}
					}
					break;
				}
			}
		}

		public void Save()
		{
			int num = 1;
			string value = default;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 2:
						return;
					case 1:
						value = AEZIY1KZxNTAAKEYAMV.jubK4mqHmk(Get_to_String());
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						clsRegistry.Registry_KCS_Save_Key_Ex(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB062E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), value);
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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

		public void Load()
		{
			int num = 1;
			string text = default;
			int num4 = default;
			int num6 = default;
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
						return;
					case 1:
						text = clsRegistry.Registry_KCS_Load_Key_Ex(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A68CBA1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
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
					try
					{
						Set_from_String(AEZIY1KZxNTAAKEYAMV.m64K7W3AqC(text));
						int num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 3;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 != 988)
							{
								return;
							}
							num3 = num4;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num5 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num5 = 1;
						}
						while (true)
						{
							switch (num5)
							{
							case 2:
								return;
							default:
								if (num6 != 990)
								{
									return;
								}
								num5 = num6;
								break;
							case 1:
								Set_Default();
								num5 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num5 = 0;
								}
								break;
							case 0:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
								{
									num5 = 2;
								}
								break;
							}
						}
					}
				}
			}
		}

		static STR_KCS_LOGIN_INFO()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool dOTHA5w05v6khVDwMTnf()
		{
			return I6WmU0w0j1UPAY6ITpJb == null;
		}

		internal static object va9vIjw0HGhTeeym6pIN()
		{
			return I6WmU0w0j1UPAY6ITpJb;
		}
	}

	public struct STR_KCS_LOGIN_STATE
	{
		public bool login_state;

		public int login_id;

		public string name;

		public string image;

		public bool is_vipmember;

		public string api_token;

		public int config_profile_id;

		public string hdd_info;

		public int role_id;

		internal static object L1fXfPw0No73Uovr0GoQ;

		public void Set_Default()
		{
			int num = 6;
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
						case 3:
							return;
						case 7:
							role_id = 0;
							num3 = 3;
							continue;
						case 5:
							login_id = 0;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							goto end_IL_0010;
						case 8:
							name = "";
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num3 = 11;
							}
							continue;
						case 6:
							login_state = false;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
							{
								num3 = 5;
							}
							continue;
						case 4:
							hdd_info = clsFunc_HDD.Return_MACAddress();
							num3 = 7;
							continue;
						case 2:
							config_profile_id = 0;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 3;
							}
							continue;
						case 1:
							is_vipmember = false;
							num3 = 2;
							continue;
						}
						switch (num2)
						{
						case 996:
							break;
						default:
							return;
						case 15:
							image = "";
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 8;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				api_token = "";
				num = 15;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
				{
					num = 15;
				}
			}
		}

		public string Get_to_String()
		{
			int num = 4;
			ArrayList arrayList = default;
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
							if (num2 != 19)
							{
								if (num2 == 1000)
								{
									goto end_IL_0014;
								}
								goto case 7;
							}
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171F8ABF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(role_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 8;
							continue;
						case 10:
							result = text;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 0;
							}
							continue;
						case 9:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359CE907 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(config_profile_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 6;
							}
							continue;
						case 4:
							arrayList = new ArrayList();
							num3 = 3;
							continue;
						case 0:
						case 1:
							return result;
						case 12:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D0519 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), name), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 7;
							}
							continue;
						case 6:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21951D83 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(is_vipmember, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 5;
							continue;
						case 2:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B92FD6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(login_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 12;
							continue;
						case 5:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B59978 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), api_token), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 9;
							continue;
						case 11:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C65D4B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), hdd_info), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num = 19;
							break;
						case 8:
							text = Ve9SYgpWJGvC1CNUHPe.fxEpS43LSs(arrayList);
							num = 10;
							break;
						case 7:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E152D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), image), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 6;
							continue;
						case 3:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D463277 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(login_state, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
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
			}
		}

		public void Set_from_String(string xText)
		{
			int num = 2;
			int num4 = default;
			IEnumerator enumerator = default;
			int num7 = default;
			uint num6 = default;
			string data_tag = default;
			string data_value = default;
			bool flag = default;
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
			int num10 = default;
			int num12 = default;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						try
						{
							ArrayList arrayList = Ve9SYgpWJGvC1CNUHPe.vVppzRy6gJ(xText);
							int num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
							{
								num3 = 3;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 == 989)
									{
										goto IL_006f;
									}
									break;
								case 0:
									break;
								case 1:
									return;
								}
								break;
								IL_006f:
								num3 = num4;
							}
							try
							{
								enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
								int num5 = 51;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
								{
									num5 = 57;
								}
								while (true)
								{
									int num8;
									clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
									switch (num5)
									{
									default:
										if (num7 != 81 && num7 == 1061)
										{
											goto IL_00cf;
										}
										goto case 4;
									case 61:
										if (num6 <= 959716159)
										{
											num5 = 14;
											break;
										}
										goto case 5;
									case 13:
									case 57:
										if (num6 != 2369371622u)
										{
											num5 = 73;
											break;
										}
										goto case 7;
									case 40:
									case 49:
										if (num6 != 3037026525u)
										{
											num5 = 81;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
											{
												num5 = 16;
											}
											break;
										}
										goto case 2;
									case 36:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0B70D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											goto case 4;
										}
										num5 = 60;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
										{
											num5 = 72;
										}
										break;
									case 24:
									case 72:
										role_id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
										num5 = 15;
										break;
									case 14:
										if (num6 != 660156442)
										{
											num8 = 17;
											goto IL_00cb;
										}
										goto case 50;
									case 35:
										if (!flag)
										{
											num5 = 39;
											break;
										}
										goto case 71;
									case 0:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F71FC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											num5 = 46;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
											{
												num5 = 25;
											}
											break;
										}
										goto case 66;
									case 34:
										data_tag = sTR_DATA_TAG3.data_tag;
										num5 = 42;
										break;
									case 12:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -602777730 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
										{
											num5 = 70;
											break;
										}
										goto case 4;
									case 66:
										login_state = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
										num5 = 26;
										break;
									case 54:
									case 67:
										login_id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
										num5 = 44;
										break;
									case 8:
									case 17:
										if (num6 != 959716159)
										{
											num5 = 19;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
											{
												num5 = 9;
											}
											break;
										}
										goto case 36;
									case 43:
										if (num6 > 2829770791u)
										{
											num5 = 20;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
											{
												num5 = 14;
											}
											break;
										}
										goto case 10;
									case 11:
									case 27:
										api_token = data_value;
										num5 = 22;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
										{
											num5 = 3;
										}
										break;
									case 18:
									case 29:
										config_profile_id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
										num5 = 72;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num5 = 63;
										}
										break;
									case 38:
										data_value = sTR_DATA_TAG3.data_value;
										num5 = 67;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
										{
											num5 = 34;
										}
										break;
									case 50:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BA053 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											goto case 4;
										}
										num5 = 67;
										break;
									case 28:
										if (num6 <= 2369371622u)
										{
											num8 = 61;
											goto IL_00cb;
										}
										goto case 43;
									case 42:
										num6 = _003CPrivateImplementationDetails_003E_007B9D29F2FE_002D8B36_002D5056_002DB124_002D097D7FB34BE0_007D.ComputeStringHash(data_tag);
										num5 = 28;
										break;
									case 7:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B90966 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
										{
											num5 = 3;
											break;
										}
										goto case 4;
									case 1:
									case 16:
										if (num6 != 3869463192u)
										{
											num5 = 13;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
											{
												num5 = 4;
											}
											break;
										}
										goto case 0;
									case 30:
									case 68:
										is_vipmember = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
										num5 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
										{
											num5 = 18;
										}
										break;
									case 4:
									case 6:
									case 9:
									case 15:
									case 19:
									case 22:
									case 25:
									case 26:
									case 31:
									case 33:
									case 44:
									case 45:
									case 48:
									case 51:
									case 53:
									case 55:
									case 58:
									case 59:
									case 63:
									case 64:
									case 65:
									case 69:
									case 73:
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num5 = 35;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
										{
											num5 = 52;
										}
										break;
									case 5:
										if (num6 != 1729255339)
										{
											num5 = 57;
											break;
										}
										goto case 32;
									case 56:
									case 70:
										hdd_info = data_value;
										num5 = 65;
										break;
									case 3:
									case 41:
										name = data_value;
										num5 = 31;
										break;
									case 32:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14486BBA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											goto case 4;
										}
										num5 = 29;
										break;
									case 20:
									case 21:
										if (num6 != 3008443898u)
										{
											num5 = 49;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
											{
												num5 = 9;
											}
											break;
										}
										goto case 62;
									case 47:
										sTR_DATA_TAG2 = default;
										num5 = 46;
										break;
									case 10:
										if (num6 != 2577266244u)
										{
											num5 = 60;
											break;
										}
										goto case 12;
									case 62:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359D2067 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											num5 = 33;
											break;
										}
										goto case 23;
									case 52:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFCF26D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											goto case 4;
										}
										num5 = 47;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num5 = 68;
										}
										break;
									case 2:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A0481AC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											goto case 4;
										}
										num5 = 32;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
										{
											num5 = 27;
										}
										break;
									case 23:
										image = data_value;
										num8 = 81;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
										{
											num8 = 27;
										}
										goto IL_00cb;
									case 37:
									case 60:
										if (num6 != 2829770791u)
										{
											num5 = 64;
											break;
										}
										goto case 52;
									case 71:
									{
										object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
										if (obj == null)
										{
											num5 = 47;
											break;
										}
										sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
										goto IL_0b15;
									}
									case 46:
										sTR_DATA_TAG = sTR_DATA_TAG2;
										goto IL_0b15;
									case 39:
										return;
										IL_0b15:
										sTR_DATA_TAG3 = sTR_DATA_TAG;
										num8 = 38;
										goto IL_00cb;
										IL_00cb:
										num7 = num8;
										goto IL_00cf;
										IL_00cf:
										num5 = num7;
										break;
									}
								}
							}
							finally
							{
								int num9;
								if (!(enumerator is IDisposable))
								{
									num9 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
									{
										num9 = 3;
									}
									goto IL_0b63;
								}
								goto IL_0bab;
								IL_0b63:
								while (true)
								{
									switch (num9)
									{
									default:
										if (num10 == 990)
										{
											goto IL_0b5f;
										}
										break;
									case 1:
										goto end_IL_0b63;
									case 0:
										break;
									case 2:
										goto end_IL_0b63;
									}
									goto IL_0bab;
									IL_0b5f:
									num9 = num10;
									continue;
									end_IL_0b63:
									break;
								}
								goto end_IL_0b26;
								IL_0bab:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num9 = 2;
								goto IL_0b63;
								end_IL_0b26:;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num11 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num11 = 0;
							}
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 989)
									{
										num11 = num12;
										break;
									}
									return;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num11 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num11 = 5;
									}
									break;
								case 1:
									return;
								}
							}
						}
					case 0:
						return;
					case 2:
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}

		public void Save()
		{
			int num = 2;
			string value = default;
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
						clsRegistry.Registry_KCS_Save_Key_Ex(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABB12C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), value);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
						{
							num2 = 6;
						}
						continue;
					case 2:
						break;
					case 0:
						return;
					}
					goto IL_0079;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0079;
					IL_0079:
					value = AEZIY1KZxNTAAKEYAMV.jubK4mqHmk(Get_to_String());
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
					{
						num2 = 1;
					}
				}
			}
		}

		public void Load()
		{
			int num = 2;
			string text = default;
			int num4 = default;
			int num6 = default;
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
						text = clsRegistry.Registry_KCS_Load_Key_Ex(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536F783D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b));
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_007d;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_007d;
					IL_007d:
					try
					{
						Set_from_String(AEZIY1KZxNTAAKEYAMV.m64K7W3AqC(text));
						int num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 != 988)
							{
								return;
							}
							num3 = num4;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num5 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num5 = 2;
						}
						while (true)
						{
							switch (num5)
							{
							case 1:
								return;
							default:
								if (num6 == 990)
								{
									num5 = num6;
									continue;
								}
								break;
							case 2:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num5 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
								{
									num5 = 1;
								}
								continue;
							case 0:
								break;
							}
							Set_Default();
							num5 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num5 = 7;
							}
						}
					}
				}
			}
		}

		static STR_KCS_LOGIN_STATE()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool AepIMHw01iWFvMKgcJey()
		{
			return L1fXfPw0No73Uovr0GoQ == null;
		}

		internal static object bXJkbuw0ZF67R8XIdUUq()
		{
			return L1fXfPw0No73Uovr0GoQ;
		}
	}

	private const string SYS_REGISTRY_Key_Login_Info = "KetcauSoft LI";

	private const string SYS_REGISTRY_Key_Login_State = "KetcauSoft LS";

	public static STR_KCS_LOGIN_INFO SYS_Login_KCS;

	internal static clsLogin_KCS Hn93ZiwVYNQ97lFmBCXQ;

	public clsLogin_KCS()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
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

	public static bool Http_KCS_LoginByLisence(string email, string name)
	{
		int num = 24;
		string text2 = default;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
		STR_KCS_LOGIN_STATE sTR_KCS_LOGIN_STATE = default;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object2 = default;
		bool flag = default;
		STR_KCS_LOGIN_INFO sTR_KCS_LOGIN_INFO = default;
		string text = default;
		bool result = default;
		string new_value = default;
		int num5 = default;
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
						if (num2 != 39)
						{
							if (num2 == 1020)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						text2 = clsFunc_Net.Http_Post_Command(kcs_common.clsSYS_VAR.SYS_Link_API_KCS_Login_byLisence, kCS_DATA_Tag_Object);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 16;
						}
						continue;
					case 9:
						sTR_KCS_LOGIN_STATE.name = kCS_DATA_Tag_Object2.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE24504 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de));
						num3 = 26;
						continue;
					case 2:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 15;
						continue;
					case 21:
						sTR_KCS_LOGIN_INFO.is_autologin = false;
						num3 = 12;
						continue;
					case 11:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D47E1F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), text);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 31;
						}
						continue;
					case 10:
						sTR_KCS_LOGIN_STATE.Load();
						num3 = 37;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 1;
						}
						continue;
					case 24:
						text = molKCS_Ext_Datetime.KCS_ToDateForPostRequest(zLCgpjT3tIDAdvpJ2efo.DwUTAOlWLtI(zLCgpjT3tIDAdvpJ2efo.hD4T3qCRSUb));
						num3 = 23;
						continue;
					case 28:
						result = false;
						num3 = 16;
						continue;
					case 3:
						result = true;
						num3 = 30;
						continue;
					case 29:
						sTR_KCS_LOGIN_INFO = default;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 13;
						}
						continue;
					case 23:
						new_value = Helper_Func.md5(FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(email, text, kcs_common.clsSYS_VAR.SYS_Protect_Key_v4, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC));
						num = 18;
						break;
					case 4:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137BD96 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), name);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 18;
						}
						continue;
					case 12:
						sTR_KCS_LOGIN_INFO.hdd_info = clsFunc_HDD.Return_MACAddress();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 4;
						}
						continue;
					case 31:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28549DF4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp));
						num3 = 22;
						continue;
					case 19:
						sTR_KCS_LOGIN_STATE.api_token = kCS_DATA_Tag_Object2.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B59978 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870));
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 16;
						}
						continue;
					case 32:
						sTR_KCS_LOGIN_STATE.hdd_info = clsFunc_HDD.Return_MACAddress();
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 35;
						}
						continue;
					case 14:
						kCS_DATA_Tag_Object2 = clsFunc_JSON.DataTag_JObject_to_Object(clsFunc_JSON.Return_JSON_data_from_result(text2));
						num3 = 5;
						continue;
					case 7:
						sTR_KCS_LOGIN_INFO.password = "";
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 21;
						}
						continue;
					case 6:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x871AF1C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), email);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 4;
						}
						continue;
					case 8:
						try
						{
							bool flag2 = !clsFunc_JSON.Return_JSON_status_from_result(text2);
							int num4 = 3;
							while (true)
							{
								switch (num4)
								{
								case 2:
									break;
								default:
									if (num5 == 991)
									{
										num4 = num5;
										continue;
									}
									break;
								case 3:
									if (flag2)
									{
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
										{
											num4 = 1;
										}
										continue;
									}
									break;
								case 0:
									goto end_IL_03eb;
								case 1:
									result = false;
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
									{
										num4 = 5;
									}
									continue;
								}
								break;
							}
							goto case 29;
							end_IL_03eb:;
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									break;
								case 0:
									result = false;
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
									{
										num6 = 3;
									}
									continue;
								case 1:
									break;
								case 2:
									goto end_IL_04d6;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num6 = 2;
								continue;
								end_IL_04d6:
								break;
							}
						}
						goto case 16;
					case 5:
						sTR_KCS_LOGIN_STATE = default;
						num3 = 10;
						continue;
					case 22:
						kCS_DATA_Tag_Object.Add(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -690821955 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), new_value);
						num = 39;
						break;
					case 26:
						sTR_KCS_LOGIN_STATE.image = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_SERVER_NAME, kCS_DATA_Tag_Object2.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E913A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477)), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 28;
						}
						continue;
					case 16:
					case 27:
					case 30:
						return result;
					case 25:
						sTR_KCS_LOGIN_STATE.Save();
						num3 = 3;
						continue;
					case 15:
						if (flag)
						{
							num3 = 8;
							continue;
						}
						goto case 28;
					case 13:
						sTR_KCS_LOGIN_INFO.email = email;
						num3 = 7;
						continue;
					case 20:
						sTR_KCS_LOGIN_STATE.is_vipmember = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(kCS_DATA_Tag_Object2.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x313648AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b)), Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
						num3 = 19;
						continue;
					case 0:
						sTR_KCS_LOGIN_INFO.Save();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 14;
						}
						continue;
					case 1:
						sTR_KCS_LOGIN_STATE.login_state = true;
						num3 = 17;
						continue;
					case 17:
						sTR_KCS_LOGIN_STATE.login_id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(kCS_DATA_Tag_Object2.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE493B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808)), Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 9;
						continue;
					case 18:
						kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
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

	public static bool KCS_Login_Doit()
	{
		int num = 5;
		bool? flag = default;
		vLogin_KCS vLogin_KCS3 = default;
		bool value = default;
		vLogin_KCS vLogin_KCS2 = default;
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
							goto case 6;
						}
						flag = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vLogin_KCS3, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 6;
						continue;
					case 6:
						value = flag.Value;
						num3 = 2;
						continue;
					case 4:
						vLogin_KCS2 = vLogin_KCS3;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
					case 3:
						return value;
					case 5:
						vLogin_KCS3 = new vLogin_KCS();
						num3 = 4;
						continue;
					case 0:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(vLogin_KCS2.txtEmail, SYS_Login_KCS.email, x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num = 7;
						break;
					case 1:
						SYS_Login_KCS.Load();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						TfRR1xTDxvVuQnnZ6x6n.DwUTAOlWLtI(vLogin_KCS2.txtPassword, SYS_Login_KCS.password, TfRR1xTDxvVuQnnZ6x6n.zxxTD4Hb99t);
						num = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num = 0;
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

	public static void KCS_SignIn()
	{
		int num = 1;
		vSignIn_KCS vSignIn_KCS2 = default;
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
					vSignIn_KCS2 = new vSignIn_KCS();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
					{
						num2 = 3;
					}
					break;
				case 0:
					jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vSignIn_KCS2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
					{
						num2 = 2;
					}
					break;
				case 2:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	static clsLogin_KCS()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool IAE2SlwVmHoIVOvkDpZa()
	{
		return Hn93ZiwVYNQ97lFmBCXQ == null;
	}

	internal static clsLogin_KCS kOdovOwVtwZHOSxHc5X3()
	{
		return Hn93ZiwVYNQ97lFmBCXQ;
	}
}
