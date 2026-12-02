using System;
using System.Collections;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using V1xf17xqaDc7ZS8uJOS;
using b3vSW1gwF4lElEDwdse;
using mSZSVZZ2O91kqVC2syn;
using nMPTY6x3lkjoughPc4M;

namespace kcs_common;

public class clsKCS_Config
{
	public struct STR_KCS_CONFIG_STATE
	{
		public bool login_state;

		public int login_id;

		public int config_profile_id;

		private static object ua2K5DTWmZEuH2j3N6Vo;

		public STR_KCS_CONFIG_STATE(bool new_state, int new_id, int new_profile_id)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
			{
				num = 2;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num3 != 12)
					{
						if (num3 == 992)
						{
							goto IL_0015;
						}
						goto case 4;
					}
					return;
				case 2:
					Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
					num = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
					{
						num = 0;
					}
					break;
				case 1:
					login_state = new_state;
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
					{
						num = 3;
					}
					break;
				case 3:
					login_id = new_id;
					num = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
					{
						num = 12;
					}
					break;
				case 4:
				{
					config_profile_id = new_profile_id;
					int num2 = 12;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
					{
						num2 = 4;
					}
					num3 = num2;
					goto IL_0015;
				}
				case 0:
					{
						this = default;
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num = 1;
						}
						break;
					}
					IL_0015:
					num = num3;
					break;
				}
			}
		}

		public void Set_Default()
		{
			int num = 2;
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
							if (num2 == 9)
							{
								login_id = 0;
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto IL_0033;
						case 1:
							return;
						case 2:
							goto end_IL_0010;
						case 0:
							break;
						}
						goto IL_007f;
						IL_0033:
						if (num2 == 990)
						{
							break;
						}
						goto IL_007f;
						IL_007f:
						config_profile_id = 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 5;
						}
					}
					continue;
					end_IL_0010:
					break;
				}
				login_state = false;
				num = 9;
			}
		}

		public string Get_to_String()
		{
			int num = 5;
			ArrayList arrayList = default;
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
							if (num2 == 12)
							{
								AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x25FCBFCF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(login_state, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
								num3 = 4;
								continue;
							}
							goto IL_003f;
						case 5:
							goto end_IL_0010;
						case 4:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB67950 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(login_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num3 = 6;
							}
							continue;
						case 1:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C60363 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(config_profile_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 2;
							continue;
						case 2:
							result = TKrctwxkKIFHGpY3B1s.QSDxuMkdLH(arrayList);
							num3 = 3;
							continue;
						case 0:
						case 3:
							break;
						}
						goto IL_019b;
						IL_003f:
						if (num2 == 993)
						{
							break;
						}
						goto IL_019b;
						IL_019b:
						return result;
					}
					continue;
					end_IL_0010:
					break;
				}
				arrayList = new ArrayList();
				num = 12;
			}
		}

		public void Set_from_String(string xText)
		{
			int num = 1;
			IEnumerator enumerator = default;
			ArrayList arrayList = default;
			int num5 = default;
			string data_tag = default;
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
			string data_value = default;
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
			bool flag = default;
			int num7 = default;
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
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num3 = 10;
							while (true)
							{
								int num4;
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
								switch (num3)
								{
								default:
									if (num5 != 26)
									{
										if (num5 == 1006)
										{
											goto IL_005f;
										}
										goto case 0;
									}
									goto case 1;
								case 4:
									data_tag = sTR_DATA_TAG3.data_tag;
									num4 = 17;
									goto IL_005b;
								case 11:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2641BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num3 = 16;
										continue;
									}
									goto case 0;
								case 1:
									login_state = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
									num3 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
									{
										num3 = 16;
									}
									continue;
								case 0:
									login_id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num3 = 8;
									continue;
								case 9:
									data_value = sTR_DATA_TAG3.data_value;
									num3 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
									{
										num3 = 18;
									}
									continue;
								case 13:
									config_profile_id = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num3 = 12;
									continue;
								case 6:
									sTR_DATA_TAG2 = default;
									num3 = 14;
									continue;
								case 2:
								case 5:
								case 8:
								case 10:
								case 12:
								case 15:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num3 = 7;
									continue;
								case 7:
									if (!flag)
									{
										num3 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
										{
											num3 = 10;
										}
										continue;
									}
									goto case 18;
								case 17:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28554E66 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 26;
										goto IL_005b;
									}
									goto case 11;
								case 16:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301618A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num3 = 5;
										continue;
									}
									goto case 13;
								case 18:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num3 = 6;
										continue;
									}
									sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									break;
								}
								case 14:
									sTR_DATA_TAG = sTR_DATA_TAG2;
									break;
								case 3:
									return;
									IL_005f:
									num3 = num5;
									continue;
									IL_005b:
									num5 = num4;
									goto IL_005f;
								}
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								num3 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
								{
									num3 = 19;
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
									num6 = 7;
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
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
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
					case 1:
						break;
					case 2:
						return;
					}
					goto IL_0430;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0430;
					IL_0430:
					arrayList = TKrctwxkKIFHGpY3B1s.sU6xCvPac9(xText);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		public void Load()
		{
			int num = 6;
			StreamReader streamReader = default;
			string file_KCS_Config_State = default;
			int num5 = default;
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
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							Set_Default();
							num3 = 3;
							continue;
						case 7:
							streamReader = new StreamReader(file_KCS_Config_State, detectEncodingFromByteOrderMarks: true);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num3 = 8;
							}
							continue;
						case 3:
							return;
						case 1:
							try
							{
								string from_String = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
								int num4 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
								{
									num4 = 1;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 == 989)
										{
											num4 = num5;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_00d5;
									}
									Set_from_String(from_String);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
									{
										num4 = 0;
									}
									continue;
									end_IL_00d5:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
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
										Set_Default();
										num6 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
										{
											num6 = 1;
										}
										continue;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num6 = 2;
										continue;
									case 2:
										break;
									}
									break;
								}
							}
							goto case 0;
						case 2:
							return;
						case 0:
							lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
							num3 = 2;
							continue;
						case 6:
							file_KCS_Config_State = File_KCS_Config_State;
							num3 = 5;
							continue;
						case 5:
							flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_KCS_Config_State, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
							num3 = 4;
							continue;
						case 4:
							if (flag)
							{
								break;
							}
							goto case 7;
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
				num = 14;
			}
		}

		public void Save()
		{
			int num = 2;
			string to_String = default;
			bool flag = default;
			StreamWriter streamWriter = default;
			string file_KCS_Config_State = default;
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
							if (num2 != 14)
							{
								if (num2 == 995)
								{
									goto end_IL_0014;
								}
								goto case 6;
							}
							return;
						case 4:
							to_String = Get_to_String();
							num3 = 3;
							continue;
						case 5:
							if (flag)
							{
								num3 = 7;
								continue;
							}
							goto case 0;
						case 0:
							streamWriter = new StreamWriter(file_KCS_Config_State, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
							num = 4;
							break;
						case 2:
							file_KCS_Config_State = File_KCS_Config_State;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, to_String, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 6;
							}
							continue;
						case 6:
							zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
							num = 14;
							break;
						case 1:
							flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(file_KCS_Config_State, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
							num3 = 5;
							continue;
						case 7:
							try
							{
								Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(file_KCS_Config_State, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
								int num4 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
								{
									num4 = 0;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 == 988)
										{
											num4 = num5;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
								{
									num6 = 5;
								}
								while (true)
								{
									switch (num6)
									{
									case 1:
										return;
									default:
										if (num7 == 989)
										{
											num6 = num7;
											continue;
										}
										break;
									case 0:
										break;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num6 = 1;
									}
								}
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

		static STR_KCS_CONFIG_STATE()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool uM5xIuTWtKxu8tjPyw8X()
		{
			return ua2K5DTWmZEuH2j3N6Vo == null;
		}

		internal static object FoWX2KTWqptrYyBE4B6v()
		{
			return ua2K5DTWmZEuH2j3N6Vo;
		}
	}

	public static string File_KCS_Config_State;

	private static string File_KCS_Config_oldVersion;

	public static string SYS_File_Style_Default;

	private static string server_name;

	private static string user_name;

	private static string password;

	private static string database_name;

	private static string table_name;

	internal static clsKCS_Config m7T68jTQsAcrE1rZhMbh;

	static clsKCS_Config()
	{
		int num = 4;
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
							goto case 6;
						}
						password = clsSYS_VAR.SQL_Data_Password;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 3;
						continue;
					case 2:
						File_KCS_Config_State = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720F202 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						File_KCS_Config_oldVersion = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E67EB8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 10;
						continue;
					case 0:
						SYS_File_Style_Default = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1978689522 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 14;
						}
						continue;
					case 5:
						break;
					case 7:
						database_name = clsSYS_VAR.SQL_Data_DatabaseName;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 15;
						}
						continue;
					case 9:
						server_name = clsSYS_VAR.SQL_Data_ServerName;
						num3 = 5;
						continue;
					case 1:
						table_name = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAE245 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 8;
						}
						continue;
					case 8:
						return;
					case 10:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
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
			user_name = clsSYS_VAR.SQL_Data_UserName;
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
			{
				num = 17;
			}
		}
	}

	public clsKCS_Config()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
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

	public static void File_Save_KCS_Config()
	{
		int num = 2;
		StreamWriter streamWriter = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 4;
						continue;
					case 5:
						return;
					case 0:
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						break;
					case 4:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 5;
						continue;
					case 1:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 11;
						}
						continue;
					case 6:
					case 7:
						goto end_IL_0010;
					case 2:
						text = KCS_Config_Get_to_String();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 3;
						}
						continue;
					case 3:
						break;
					}
					Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
					num3 = 7;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
			num = 14;
		}
	}

	public static void File_Save_KCS_Config_wOnline()
	{
		int num = 4;
		bool flag = default;
		string text = default;
		STR_KCS_CONFIG_STATE sTR_KCS_CONFIG_STATE = default;
		bool flag2 = default;
		StreamWriter streamWriter = default;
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
							goto case 10;
						}
						return;
					case 5:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						text = KCS_Config_Get_to_String();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 8;
						}
						continue;
					case 3:
						sTR_KCS_CONFIG_STATE.Load();
						num3 = 8;
						continue;
					case 8:
						flag2 = sTR_KCS_CONFIG_STATE.login_state & (sTR_KCS_CONFIG_STATE.config_profile_id > 0);
						num = 10;
						break;
					case 2:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num = 17;
						break;
					case 1:
						if (flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 9;
					case 6:
						SQL_Config_Profile_Update(sTR_KCS_CONFIG_STATE.config_profile_id, "", text);
						num3 = 5;
						continue;
					case 9:
						streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 2;
						continue;
					case 10:
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						goto case 5;
					case 7:
						Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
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
		}
	}

	public static void File_Load_KCS_Config()
	{
		int num = 2;
		bool flag = default;
		StreamReader streamReader = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						return;
					case 2:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto case 0;
					case 0:
						streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
						num3 = 5;
						continue;
					case 3:
						goto end_IL_0010;
					case 4:
						return;
					case 5:
						try
						{
							string xText = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num4 = 1;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 989)
									{
										num4 = num5;
										continue;
									}
									break;
								case 0:
									KCS_Config_Set_from_String(xText);
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
									{
										num4 = 1;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 2;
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
									goto case 2;
								case 2:
									KCS_Config_Default();
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
									{
										num6 = 0;
									}
									continue;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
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
						break;
					case 6:
						break;
					}
					lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
					num3 = 4;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			KCS_Config_Default();
			num = 13;
		}
	}

	public static void File_Load_KCS_Config_wOnline()
	{
		int num = 7;
		bool flag2 = default;
		string text = default;
		STR_KCS_CONFIG_STATE sTR_KCS_CONFIG_STATE = default;
		bool flag3 = default;
		bool flag = default;
		bool flag5 = default;
		bool flag4 = default;
		StreamReader streamReader = default;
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
						if (num2 == 30)
						{
							flag2 = eEZ94UTjPfgGlyFaSt3a.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE95CF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), eEZ94UTjPfgGlyFaSt3a.T3xTjS6tCpQ) < 0;
							num = 23;
							break;
						}
						goto end_IL_0014;
					case 11:
						return;
					case 21:
						return;
					case 8:
						text = SQL_Config_Profile_Get_byID(sTR_KCS_CONFIG_STATE.config_profile_id);
						num3 = 17;
						continue;
					case 5:
						if (!flag3)
						{
							num3 = 28;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 8;
					case 16:
						KCS_Config_Set_from_String(TKrctwxkKIFHGpY3B1s.uivx2u5PqK(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEB79F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808)));
						num = 30;
						break;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(clsSYS_VAR.SYS_L_BORDER, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 8;
						}
						continue;
					case 12:
						if (!flag)
						{
							num3 = 21;
							continue;
						}
						goto case 22;
					case 4:
					case 14:
					case 15:
						flag5 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 2;
						continue;
					case 17:
						flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 13;
						}
						continue;
					case 18:
						KCS_Config_Default();
						num3 = 20;
						continue;
					case 2:
						if (flag5)
						{
							num3 = 18;
							continue;
						}
						goto case 9;
					case 6:
						flag3 = sTR_KCS_CONFIG_STATE.login_state & (sTR_KCS_CONFIG_STATE.config_profile_id > 0);
						num3 = 5;
						continue;
					case 1:
						lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 29;
						}
						continue;
					case 20:
						return;
					case 0:
						return;
					case 19:
						try
						{
							string xText = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 == 989)
									{
										num4 = num5;
										continue;
									}
									break;
								case 1:
									KCS_Config_Set_from_String(xText);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
									{
										num4 = 1;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 2;
							while (true)
							{
								IL_02fe:
								int num7 = num6;
								while (true)
								{
									switch (num7)
									{
									default:
										goto IL_0313;
									case 2:
										KCS_Config_Default();
										num7 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
										{
											num7 = 1;
										}
										continue;
									case 1:
										break;
									case 0:
										goto end_IL_0302;
									}
									goto IL_034b;
									IL_0313:
									if (num6 == 990)
									{
										goto IL_02fe;
									}
									goto IL_034b;
									IL_034b:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
									{
										num7 = 0;
									}
									continue;
									end_IL_0302:
									break;
								}
								break;
							}
						}
						goto case 1;
					case 10:
						clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
						num3 = 3;
						continue;
					case 13:
						if (!flag4)
						{
							num3 = 14;
							continue;
						}
						goto case 16;
					case 22:
						KCS_STYLE_DEFAULT();
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 11;
						}
						continue;
					case 23:
						if (flag2)
						{
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 3;
					case 7:
						sTR_KCS_CONFIG_STATE.Load();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 6;
						}
						continue;
					case 9:
						streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
						num3 = 19;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 1011)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public static bool SQL_Config_Profile_Upload(int user_id, string name, string value)
	{
		int num = 3;
		bool result = default;
		bool flag = default;
		ArrayList arrayList = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						result = flag;
						num = 5;
						break;
					case 3:
						clsFunc_SQL.SQL_Connect_Start(server_name, user_name, password, database_name);
						num = 2;
						break;
					case 1:
						clsFunc_SQL.SQL_Connect_Close();
						num = 15;
						break;
					case 2:
						arrayList = new ArrayList();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 2;
						}
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8702D70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(value)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26670C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(name)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B90A3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(user_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						flag = clsFunc_SQL.SQL_InsertData(table_name, arrayList) != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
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

	public static ArrayList SQL_Config_Profile_Get_Array(int user_id)
	{
		int num = 1;
		ArrayList arrayList = default;
		string condition = default;
		string[] colname_list = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 2;
					case 6:
						arrayList = clsFunc_SQL.SQL_GetData(table_name, condition, colname_list);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						return result;
					case 4:
						result = arrayList;
						num = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num = 13;
						}
						break;
					case 0:
						colname_list = new string[3]
						{
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3A81F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1E6AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D1472 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea)
						};
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						clsFunc_SQL.SQL_Connect_Start(server_name, user_name, password, database_name);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						clsFunc_SQL.SQL_Connect_Close();
						num = 4;
						break;
					case 3:
						condition = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F321B1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(user_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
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

	public static string SQL_Config_Profile_Get_byID(int profile_id)
	{
		int num = 5;
		string[] colname_list = default;
		bool flag = default;
		string condition = default;
		string text = default;
		ArrayList arrayList = default;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						colname_list = new string[3]
						{
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A16F0C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E67F5A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9),
							DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D1472 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea)
						};
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 9;
						}
						continue;
					case 9:
						if (!flag)
						{
							num3 = 7;
							continue;
						}
						goto case 3;
					case 1:
						condition = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D63A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(profile_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						text = "";
						num3 = 4;
						continue;
					case 3:
						text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num = 2;
						break;
					case 0:
						arrayList = clsFunc_SQL.SQL_GetData(table_name, condition, colname_list);
						num3 = 6;
						continue;
					case 11:
						result = text;
						num3 = 10;
						continue;
					case 4:
						clsFunc_SQL.SQL_Connect_Start(server_name, user_name, password, database_name);
						num = 18;
						break;
					case 8:
					case 10:
						return result;
					case 6:
						flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
						num3 = 9;
						continue;
					case 2:
					case 7:
						clsFunc_SQL.SQL_Connect_Close();
						num3 = 11;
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

	public static bool SQL_Config_Profile_Update(int profile_id, string name, string value)
	{
		int num = 9;
		bool flag2 = default;
		ArrayList arrayList = default;
		string condition = default;
		bool result = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						flag2 = clsFunc_SQL.SQL_UpdateData(table_name, arrayList, condition);
						num3 = 2;
						continue;
					case 4:
						result = flag2;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21949A4B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(value)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 11:
						if (!flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 6;
					case 9:
						clsFunc_SQL.SQL_Connect_Start(server_name, user_name, password, database_name);
						num3 = 8;
						continue;
					case 1:
					case 7:
						return result;
					case 5:
						flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(value, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num = 11;
						break;
					case 8:
						arrayList = new ArrayList();
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29979B7B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), ImnYyjxtU3yoMpU8QWa.wGBxfGwm3N(name)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 5;
						}
						continue;
					case 12:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto case 5;
					case 10:
					case 13:
						condition = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7DA77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(profile_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num = 20;
						break;
					case 0:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(name, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 12;
						continue;
					case 2:
						clsFunc_SQL.SQL_Connect_Close();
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

	private static string i6h1EZmZ0i()
	{
		int num = 28;
		ArrayList arrayList = default;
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
						if (num2 != 38)
						{
							if (num2 == 1019)
							{
								goto end_IL_0014;
							}
							goto case 14;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C695ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DD0DE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						continue;
					case 28:
						arrayList = new ArrayList();
						num3 = 27;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E384B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B35AF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAFE7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
						{
							num3 = 24;
						}
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508018AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 10;
						break;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA390D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 11;
						}
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x3266F716 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15409935 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 29;
						break;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1821281252 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31320577 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51500 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94412 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 10:
						result = TKrctwxkKIFHGpY3B1s.QSDxuMkdLH(arrayList);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 25;
						}
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4659D9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), h25jtJZb7HgRp05x1wn.XtAZVNPqj5(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5ECE0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c))), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 6;
						break;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F78806 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						continue;
					case 1:
					case 25:
						return result;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B0320 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 3;
						}
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010B76 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46A49B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num = 36;
						}
						break;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5080E700 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 30;
						}
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6CD86 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num3 = 7;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAD49 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448FB18 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num3 = 12;
						}
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C66A0D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F238 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262B14 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FAAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDB15D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F14E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA4000 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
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
		}
	}

	private static void KHP1DqeDoQ(object P_0)
	{
		int num = 2;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num6 = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		uint num4 = default;
		string data_value = default;
		bool flag2 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
		int num8 = default;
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
					arrayList = TKrctwxkKIFHGpY3B1s.sU6xCvPac9(P_0);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
					{
						num2 = 2;
					}
					continue;
				case 0:
					return;
				case 1:
					break;
				}
				goto IL_0062;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0062;
				IL_0062:
				try
				{
					enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
					int num3 = 165;
					while (true)
					{
						int num5;
						clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
						switch (num3)
						{
						case 133:
							return;
						default:
							if (num6 != 230)
							{
								if (num6 == 1210)
								{
									goto IL_0088;
								}
								goto case 51;
							}
							data_tag = sTR_DATA_TAG3.data_tag;
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
							{
								num3 = 181;
							}
							continue;
						case 190:
						case 221:
							if (num4 != 1810848762)
							{
								num3 = 4;
								continue;
							}
							goto case 10;
						case 53:
						case 93:
							if (num4 != 3641832461u)
							{
								num3 = 138;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
								{
									num3 = 135;
								}
								continue;
							}
							goto case 88;
						case 81:
						case 193:
							if (num4 != 1488217776)
							{
								num3 = 196;
								continue;
							}
							goto case 96;
						case 27:
						case 31:
							if (num4 != 507962101)
							{
								num3 = 125;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
								{
									num3 = 57;
								}
								continue;
							}
							goto case 87;
						case 178:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285524A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num5 = 79;
								goto IL_0084;
							}
							goto case 0;
						case 106:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B01EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 71;
								continue;
							}
							goto case 33;
						case 112:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79535569 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 159;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 0;
						case 95:
						case 100:
							clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 143;
							continue;
						case 199:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 154;
							continue;
						case 80:
							if (num4 != 1408221834)
							{
								num3 = 193;
								continue;
							}
							goto case 113;
						case 44:
							if (num4 != 1699924795)
							{
								num3 = 100;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num3 = 221;
								}
								continue;
							}
							goto case 67;
						case 54:
						case 73:
							if (num4 != 3628602321u)
							{
								num3 = 53;
								continue;
							}
							goto case 63;
						case 96:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BCFA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 216;
								continue;
							}
							goto case 0;
						case 59:
						case 83:
							clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 103;
							continue;
						case 156:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B351D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 22;
								continue;
							}
							goto case 0;
						case 70:
						case 164:
							clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = data_value;
							num5 = 102;
							goto IL_0084;
						case 75:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE09F62 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 214;
								continue;
							}
							goto case 140;
						case 9:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C7F89 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 164;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
							{
								num3 = 166;
							}
							continue;
						case 64:
							if (num4 > 3641832461u)
							{
								num3 = 139;
								continue;
							}
							goto case 217;
						case 152:
						case 173:
							clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 47;
							continue;
						case 23:
						case 213:
							if (num4 > 3571724998u)
							{
								num3 = 73;
								continue;
							}
							goto case 105;
						case 105:
							if (num4 != 3209024052u)
							{
								num3 = 157;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
								{
									num3 = 9;
								}
								continue;
							}
							goto case 45;
						case 134:
							if (num4 <= 459820497)
							{
								num3 = 40;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num3 = 96;
								}
								continue;
							}
							goto case 92;
						case 10:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406533 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 225;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num3 = 200;
								}
								continue;
							}
							goto case 56;
						case 51:
							if (num4 != 1917027698)
							{
								num3 = 180;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num3 = 57;
								}
								continue;
							}
							goto case 204;
						case 87:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA09E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 226;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
								{
									num3 = 208;
								}
								continue;
							}
							goto case 0;
						case 7:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31320577 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 168;
								continue;
							}
							goto case 151;
						case 118:
						case 185:
							clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 142;
							continue;
						case 35:
						case 196:
							if (num4 != 1603194788)
							{
								num3 = 132;
								continue;
							}
							goto case 218;
						case 150:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953AF8F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 185;
								continue;
							}
							goto case 0;
						case 205:
							clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 69;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
							{
								num3 = 46;
							}
							continue;
						case 192:
							clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 146;
							continue;
						case 222:
							if (flag2)
							{
								num3 = 68;
								continue;
							}
							goto case 37;
						case 217:
							if (num4 > 3015179753u)
							{
								num3 = 213;
								continue;
							}
							goto case 29;
						case 11:
						case 119:
							if (num4 != 1210985884)
							{
								num3 = 172;
								continue;
							}
							goto case 169;
						case 33:
							clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = data_value;
							num3 = 26;
							continue;
						case 79:
						case 129:
							clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 135;
							continue;
						case 157:
						case 219:
							if (num4 != 3571724998u)
							{
								num3 = 116;
								continue;
							}
							goto case 106;
						case 182:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x154065C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 43;
								continue;
							}
							goto case 30;
						case 187:
						case 216:
							clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 195;
							continue;
						case 67:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F789CE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 45;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
								{
									num3 = 66;
								}
								continue;
							}
							goto case 0;
						case 140:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 126;
							continue;
						case 61:
						case 91:
							clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 59;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 82;
							}
							continue;
						case 169:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5516C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 111;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num3 = 60;
								}
								continue;
							}
							goto case 148;
						case 24:
						case 211:
							clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 126;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 0;
							}
							continue;
						case 151:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 192;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num3 = 210;
							}
							continue;
						case 218:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51500 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 100;
								continue;
							}
							goto case 0;
						case 88:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953ACF3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 183;
								continue;
							}
							goto case 86;
						case 39:
						case 215:
							if (num4 != 459820497)
							{
								num3 = 108;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
								{
									num3 = 103;
								}
								continue;
							}
							goto case 75;
						case 149:
						case 171:
							if (num4 != 4084618138u)
							{
								num3 = 49;
								continue;
							}
							goto case 159;
						case 57:
						case 114:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num5 = 197;
							goto IL_0084;
						case 148:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 34;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 122;
							}
							continue;
						case 155:
							sTR_DATA_TAG2 = default;
							num3 = 158;
							continue;
						case 45:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6977A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 91;
							continue;
						case 76:
							data_value = sTR_DATA_TAG3.data_value;
							num5 = 230;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num5 = 95;
							}
							goto IL_0084;
						case 181:
							num4 = _003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(data_tag);
							num3 = 48;
							continue;
						case 92:
							if (num4 <= 507962101)
							{
								num5 = 50;
								goto IL_0084;
							}
							goto case 167;
						case 5:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A2E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 131;
								continue;
							}
							goto case 205;
						case 37:
							clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 99;
							continue;
						case 159:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B90C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
							{
								num3 = 17;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
								{
									num3 = 168;
								}
								continue;
							}
							goto case 0;
						case 2:
							if (num4 <= 1210985884)
							{
								num5 = 134;
								goto IL_0084;
							}
							goto case 78;
						case 1:
						case 3:
							clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
							num3 = 161;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
							{
								num3 = 99;
							}
							continue;
						case 21:
						case 22:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 153;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 20;
							}
							continue;
						case 68:
							clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 0;
							num3 = 93;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 36;
							}
							continue;
						case 12:
						case 66:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 101;
							continue;
						case 15:
						case 97:
							clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 38;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 144;
							}
							continue;
						case 40:
							if (num4 != 234860177)
							{
								num3 = 89;
								continue;
							}
							goto case 201;
						case 86:
							clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 19;
							continue;
						case 186:
						case 194:
							if (num4 != 3015179753u)
							{
								num3 = 130;
								continue;
							}
							goto case 20;
						case 117:
							flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_value, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
							num3 = 222;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
							{
								num3 = 23;
							}
							continue;
						case 65:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E84FC7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 190;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
							{
								num3 = 57;
							}
							continue;
						case 204:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165DB4D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 24;
							continue;
						case 124:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953AD8F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 90;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
								{
									num3 = 179;
								}
								continue;
							}
							goto case 117;
						case 18:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA39F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
								{
									num3 = 100;
								}
								continue;
							}
							goto case 199;
						case 110:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6976F1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 83;
							continue;
						case 17:
						case 120:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 174;
							continue;
						case 188:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F78806 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 173;
							continue;
						case 136:
						case 208:
							clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 52;
							continue;
						case 198:
						case 202:
							if (num4 != 3973734394u)
							{
								num3 = 74;
								continue;
							}
							goto case 65;
						case 123:
						case 206:
							if (num4 != 3918033043u)
							{
								num3 = 175;
								continue;
							}
							goto case 188;
						case 50:
							if (num4 != 495837944)
							{
								num3 = 27;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
								{
									num3 = 164;
								}
								continue;
							}
							goto case 7;
						case 203:
						case 207:
							if (num4 > 4084618138u)
							{
								num3 = 58;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
								{
									num3 = 84;
								}
								continue;
							}
							goto case 72;
						case 62:
						{
							object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
							if (obj == null)
							{
								num5 = 155;
								goto IL_0084;
							}
							sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
							break;
						}
						case 14:
						case 74:
							if (num4 != 3981646622u)
							{
								num3 = 55;
								continue;
							}
							goto case 9;
						case 63:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA474C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 160;
								continue;
							}
							goto case 145;
						case 13:
						case 180:
							if (num4 != 2161423890u)
							{
								num5 = 141;
								goto IL_0084;
							}
							goto case 112;
						case 32:
						case 170:
							if (num4 <= 1810848762)
							{
								num3 = 44;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
								{
									num3 = 229;
								}
								continue;
							}
							goto case 51;
						case 145:
							clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
							num3 = 176;
							continue;
						case 72:
							if (num4 != 4067840519u)
							{
								num3 = 149;
								continue;
							}
							goto case 18;
						case 201:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BD9FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num3 = 41;
							continue;
						case 56:
							clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = data_value;
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 122;
							}
							continue;
						case 58:
						case 128:
							if (num4 != 4128853848u)
							{
								num3 = 127;
								continue;
							}
							goto case 178;
						case 29:
							if (num4 != 2226663794u)
							{
								num3 = 209;
								continue;
							}
							goto case 124;
						case 41:
						case 184:
							clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
							num3 = 189;
							continue;
						case 38:
							if (num4 > 3918033043u)
							{
								num3 = 120;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
								{
									num3 = 198;
								}
								continue;
							}
							goto case 115;
						case 30:
							clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = h25jtJZb7HgRp05x1wn.BwAZKIeb52(data_value, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5ECE0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c));
							num3 = 6;
							continue;
						case 113:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A698D77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								goto case 0;
							}
							num5 = 15;
							goto IL_0084;
						case 167:
							if (num4 != 1019714528)
							{
								num3 = 119;
								continue;
							}
							goto case 156;
						case 0:
						case 4:
						case 6:
						case 16:
						case 19:
						case 25:
						case 26:
						case 28:
						case 34:
						case 36:
						case 42:
						case 43:
						case 46:
						case 47:
						case 49:
						case 52:
						case 55:
						case 60:
						case 69:
						case 71:
						case 77:
						case 82:
						case 85:
						case 90:
						case 94:
						case 99:
						case 101:
						case 102:
						case 103:
						case 104:
						case 108:
						case 109:
						case 111:
						case 116:
						case 121:
						case 122:
						case 125:
						case 126:
						case 130:
						case 131:
						case 132:
						case 135:
						case 137:
						case 138:
						case 141:
						case 142:
						case 143:
						case 144:
						case 146:
						case 147:
						case 153:
						case 154:
						case 160:
						case 161:
						case 162:
						case 163:
						case 165:
						case 166:
						case 168:
						case 172:
						case 174:
						case 175:
						case 176:
						case 177:
						case 179:
						case 183:
						case 189:
						case 195:
						case 197:
						case 200:
						case 210:
						case 212:
						case 214:
						case 220:
							flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
							num5 = 191;
							goto IL_0084;
						case 48:
							if (num4 <= 2161423890u)
							{
								num3 = 2;
								continue;
							}
							goto case 64;
						case 107:
						case 127:
							if (num4 != 4135861428u)
							{
								num3 = 25;
								continue;
							}
							goto case 150;
						case 84:
						case 89:
							if (num4 != 250965205)
							{
								num3 = 79;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
								{
									num3 = 215;
								}
								continue;
							}
							goto case 182;
						case 20:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B7C2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num5 = 179;
								goto IL_0084;
							}
							goto case 192;
						case 115:
							if (num4 != 3848156729u)
							{
								num5 = 123;
								goto IL_0084;
							}
							goto case 110;
						case 78:
							if (num4 > 1603194788)
							{
								num3 = 32;
								continue;
							}
							goto case 80;
						case 8:
						case 209:
							if (num4 != 2511802894u)
							{
								num3 = 177;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
								{
									num3 = 194;
								}
								continue;
							}
							goto case 5;
						case 98:
						case 139:
							if (num4 > 3981646622u)
							{
								num3 = 207;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
								{
									num3 = 82;
								}
								continue;
							}
							goto case 38;
						case 191:
							if (!flag)
							{
								num3 = 133;
								continue;
							}
							goto case 62;
						case 158:
							{
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							}
							IL_0084:
							num6 = num5;
							goto IL_0088;
							IL_0088:
							num3 = num6;
							continue;
						}
						sTR_DATA_TAG3 = sTR_DATA_TAG;
						num3 = 76;
					}
				}
				finally
				{
					int num7;
					if (!(enumerator is IDisposable))
					{
						num7 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num7 = 1;
						}
						goto IL_2045;
					}
					goto IL_2069;
					IL_2045:
					while (true)
					{
						switch (num7)
						{
						default:
							if (num8 == 990)
							{
								goto IL_2041;
							}
							goto end_IL_2045;
						case 0:
							break;
						case 2:
							goto end_IL_2045;
						case 1:
							goto end_IL_2045;
						}
						goto IL_2069;
						IL_2041:
						num7 = num8;
						continue;
						end_IL_2045:
						break;
					}
					goto end_IL_2008;
					IL_2069:
					cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
					num7 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
					{
						num7 = 1;
					}
					goto IL_2045;
					end_IL_2008:;
				}
			}
		}
	}

	private static void fAS1ReYoJN(object P_0)
	{
		int num = 2;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num6 = default;
		string data_tag = default;
		uint num4 = default;
		string data_value = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		int num8 = default;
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
					arrayList = TKrctwxkKIFHGpY3B1s.sU6xCvPac9(P_0);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 304;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 220;
						}
						while (true)
						{
							int num5;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num6 != 319)
								{
									if (num6 == 1299)
									{
										goto IL_009c;
									}
									goto case 186;
								}
								goto case 6;
							case 35:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF400 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num5 = 54;
									goto IL_0098;
								}
								goto case 277;
							case 61:
							case 129:
								if (num4 != 990405587)
								{
									num3 = 176;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
									{
										num3 = 180;
									}
									continue;
								}
								goto case 88;
							case 34:
							case 143:
								clsSYS_VAR.SYS_L_Plotter = data_value;
								num3 = 122;
								continue;
							case 266:
							case 303:
								if (num4 != 438639236)
								{
									num3 = 156;
									continue;
								}
								goto case 283;
							case 285:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3EDF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 196;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
									{
										num3 = 132;
									}
									continue;
								}
								goto case 0;
							case 110:
							case 178:
								clsSYS_VAR.SYS_L_SSD = data_value;
								num3 = 21;
								continue;
							case 134:
							case 256:
								if (num4 != 3336219793u)
								{
									num3 = 272;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
									{
										num3 = 212;
									}
									continue;
								}
								goto case 78;
							case 148:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406017 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num5 = 178;
								goto IL_0098;
							case 27:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x6B78821F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 152;
									continue;
								}
								goto case 0;
							case 145:
								if (num4 != 863828822)
								{
									num3 = 129;
									continue;
								}
								goto case 115;
							case 204:
								if (num4 <= 1379039052)
								{
									num3 = 159;
									continue;
								}
								goto case 59;
							case 170:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1798490061 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num5 = 319;
									goto IL_0098;
								}
								goto case 0;
							case 58:
							case 68:
								clsSYS_VAR.SYS_L_HIDDEN = data_value;
								num3 = 312;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
								{
									num3 = 276;
								}
								continue;
							case 146:
								clsSYS_VAR.SYS_L_COLUMN = data_value;
								num3 = 287;
								continue;
							case 136:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D0CB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 17;
									continue;
								}
								goto case 0;
							case 5:
							case 280:
								if (num4 != 1325646115)
								{
									num3 = 258;
									continue;
								}
								goto case 31;
							case 159:
								if (num4 <= 598560193)
								{
									num3 = 30;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
									{
										num3 = 182;
									}
									continue;
								}
								goto case 299;
							case 95:
								clsSYS_VAR.SYS_L_TEXT_THCT = data_value;
								num3 = 182;
								continue;
							case 116:
							case 245:
								clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = data_value;
								num3 = 235;
								continue;
							case 278:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51FA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 206;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
									{
										num3 = 299;
									}
									continue;
								}
								goto case 270;
							case 71:
							case 223:
								if (num4 != 1718781314)
								{
									num3 = 253;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
									{
										num3 = 27;
									}
									continue;
								}
								goto case 201;
							case 69:
								clsSYS_VAR.SYS_L_STEEL_TOP = data_value;
								num3 = 64;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
								{
									num3 = 181;
								}
								continue;
							case 47:
							case 274:
								if (num4 != 1091979532)
								{
									num3 = 94;
									continue;
								}
								goto case 33;
							case 37:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E4A53 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 37;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
									{
										num3 = 116;
									}
									continue;
								}
								goto case 0;
							case 53:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79409 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 91;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
									{
										num3 = 24;
									}
									continue;
								}
								goto case 180;
							case 138:
							case 197:
								clsSYS_VAR.SYS_L_PILE = data_value;
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
								{
									num3 = 8;
								}
								continue;
							case 254:
							case 310:
								if (num4 != 1576195119)
								{
									num3 = 195;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
									{
										num3 = 219;
									}
									continue;
								}
								goto case 136;
							case 244:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D288E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 89;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
									{
										num3 = 215;
									}
									continue;
								}
								goto case 298;
							case 253:
							case 260:
								if (num4 != 1727270021)
								{
									num3 = 49;
									continue;
								}
								goto case 309;
							case 123:
								clsSYS_VAR.SYS_L_STEEL_HIDDEN = data_value;
								num3 = 291;
								continue;
							case 163:
							case 282:
								clsSYS_VAR.SYS_L_AXIS = data_value;
								num3 = 17;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num3 = 73;
								}
								continue;
							case 43:
							case 76:
								if (num4 != 398315818)
								{
									num3 = 193;
									continue;
								}
								goto case 213;
							case 72:
							case 271:
								clsSYS_VAR.SYS_L_KHONG_IN = data_value;
								num3 = 175;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
								{
									num3 = 75;
								}
								continue;
							case 8:
								clsSYS_VAR.SYS_L_STEEL_SNODE = data_value;
								num3 = 210;
								continue;
							case 31:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -651289351 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 262;
									continue;
								}
								goto case 0;
							case 270:
								clsSYS_VAR.SYS_L_XREF = data_value;
								num3 = 131;
								continue;
							case 298:
								clsSYS_VAR.SYS_L_STIRRUP = data_value;
								num3 = 56;
								continue;
							case 185:
							case 262:
								clsSYS_VAR.SYS_L_COMMENT = data_value;
								num3 = 225;
								continue;
							case 33:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC1F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num5 = 286;
									goto IL_0098;
								}
								goto case 121;
							case 241:
								if (num4 <= 1727270021)
								{
									num3 = 295;
									continue;
								}
								goto case 87;
							case 83:
								clsSYS_VAR.SYS_L_AXIS_LABEL = data_value;
								num3 = 199;
								continue;
							case 86:
							case 258:
								if (num4 != 1379039052)
								{
									num3 = 66;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
									{
										num3 = 224;
									}
									continue;
								}
								goto case 20;
							case 290:
								if (num4 != 1754691752)
								{
									num3 = 234;
									continue;
								}
								goto case 106;
							case 198:
							case 292:
								clsSYS_VAR.SYS_L_SOTHEP_TEXT = data_value;
								num3 = 288;
								continue;
							case 203:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B6F1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 267;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
								{
									num3 = 134;
								}
								continue;
							case 102:
							case 308:
								clsSYS_VAR.SYS_L_XREF_LOCK = data_value;
								num3 = 306;
								continue;
							case 158:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A84A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 62;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
									{
										num3 = 280;
									}
									continue;
								}
								goto case 305;
							case 124:
							case 194:
								if (num4 != 547625970)
								{
									num3 = 221;
									continue;
								}
								goto case 32;
							case 160:
							case 209:
								clsSYS_VAR.SYS_L_STEEL = data_value;
								num3 = 15;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
								{
									num3 = 314;
								}
								continue;
							case 247:
							case 267:
								clsSYS_VAR.SYS_L_HATCH_COLUMN = data_value;
								num3 = 77;
								continue;
							case 32:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881174 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 51;
									continue;
								}
								goto case 83;
							case 64:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B943C2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 140;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
									{
										num3 = 247;
									}
									continue;
								}
								goto case 0;
							case 207:
								if (num4 != 1115704526)
								{
									num3 = 79;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
									{
										num3 = 144;
									}
									continue;
								}
								goto case 246;
							case 248:
								if (num4 != 1038360843)
								{
									num3 = 135;
									continue;
								}
								goto case 278;
							case 173:
							case 177:
								if (num4 != 3802249638u)
								{
									num3 = 167;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
									{
										num3 = 43;
									}
									continue;
								}
								goto case 228;
							case 90:
							case 152:
								clsSYS_VAR.SYS_L_STEEL_BOTTOM = data_value;
								num3 = 21;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
								{
									num3 = 57;
								}
								continue;
							case 295:
								if (num4 <= 1576195119)
								{
									num5 = 311;
									goto IL_0098;
								}
								goto case 289;
							case 246:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B2F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 197;
									continue;
								}
								goto case 0;
							case 187:
								clsSYS_VAR.SYS_L_TEXT_TMCS = data_value;
								num3 = 120;
								continue;
							case 78:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1798489803 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 72;
								continue;
							case 19:
							case 65:
								if (num4 != 2311736045u)
								{
									num3 = 97;
									continue;
								}
								goto case 296;
							case 142:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21191C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 45;
									continue;
								}
								goto case 69;
							case 42:
							case 164:
								if (num4 != 1131284988)
								{
									num3 = 16;
									continue;
								}
								goto case 285;
							case 141:
								if (num4 != 2587361394u)
								{
									num3 = 70;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
									{
										num3 = 52;
									}
									continue;
								}
								goto case 37;
							case 259:
								if (num4 != 66551838)
								{
									num3 = 81;
									continue;
								}
								goto case 64;
							case 172:
								clsSYS_VAR.SYS_L_BORDER = data_value;
								num5 = 251;
								goto IL_0098;
							case 135:
							case 229:
								if (num4 != 1054065343)
								{
									num3 = 47;
									continue;
								}
								goto case 3;
							case 118:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x284C353D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 179;
									continue;
								}
								goto case 95;
							case 309:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -967654641 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 200;
									continue;
								}
								goto case 0;
							case 12:
								if (num4 <= 314517727)
								{
									num3 = 259;
									continue;
								}
								goto case 186;
							case 23:
							case 140:
								clsSYS_VAR.SYS_L_WALL = data_value;
								num3 = 37;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
								{
									num3 = 0;
								}
								continue;
							case 255:
							case 301:
								if (num4 != 3238615497u)
								{
									num3 = 249;
									continue;
								}
								goto case 279;
							case 63:
							case 189:
								clsSYS_VAR.SYS_L_SSD_HIDDEN = data_value;
								num3 = 112;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
								{
									num3 = 226;
								}
								continue;
							case 144:
							case 275:
								if (num4 != 2229802472u)
								{
									num3 = 65;
									continue;
								}
								goto case 148;
							case 137:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B659 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 46;
									continue;
								}
								goto case 187;
							case 205:
							case 222:
								if (num4 != 3173537809u)
								{
									num3 = 92;
									continue;
								}
								goto case 166;
							case 227:
							case 234:
								if (num4 != 2053870041)
								{
									num3 = 287;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
									{
										num3 = 101;
									}
									continue;
								}
								goto case 11;
							case 93:
							case 162:
								clsSYS_VAR.SYS_L_COLUMN_FINISH = data_value;
								num3 = 215;
								continue;
							case 75:
								if (num4 > 1131284988)
								{
									num3 = 242;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
									{
										num3 = 120;
									}
									continue;
								}
								goto case 207;
							case 133:
							case 157:
								if (num4 > 3561039278u)
								{
									num3 = 177;
									continue;
								}
								goto case 67;
							case 4:
							case 139:
								clsSYS_VAR.SYS_L_THONGKE_THIN = data_value;
								num3 = 273;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
								{
									num3 = 156;
								}
								continue;
							case 165:
								if (num4 > 2846604461u)
								{
									num3 = 222;
									continue;
								}
								goto case 141;
							case 17:
							case 147:
								clsSYS_VAR.SYS_L_TEXT_SLCK = data_value;
								num3 = 300;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
								{
									num3 = 239;
								}
								continue;
							case 311:
								if (num4 != 1428043137)
								{
									num3 = 254;
									continue;
								}
								goto case 142;
							case 283:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285521C8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 281;
									continue;
								}
								goto case 146;
							case 237:
								num4 = _003CPrivateImplementationDetails_003E_007B242467CC_002D05D7_002DB056_002D958D_002DF4470D4BDE9E_007D.ComputeStringHash(data_tag);
								num3 = 204;
								continue;
							case 200:
							case 216:
								clsSYS_VAR.SYS_L_LANH_TO = data_value;
								num3 = 192;
								continue;
							case 115:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB615F4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 276;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
									{
										num3 = 104;
									}
									continue;
								}
								goto case 130;
							case 3:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4991 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 227;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
									{
										num3 = 208;
									}
									continue;
								}
								goto case 8;
							case 166:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E96581 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num5 = 214;
									goto IL_0098;
								}
								goto case 195;
							case 111:
							case 117:
								clsSYS_VAR.SYS_L_DIM = data_value;
								num3 = 25;
								continue;
							case 85:
							case 132:
								clsSYS_VAR.SYS_L_TEXT_TCK = data_value;
								num3 = 98;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
								{
									num3 = 289;
								}
								continue;
							case 105:
							case 242:
								if (num4 != 1160825027)
								{
									num5 = 5;
									goto IL_0098;
								}
								goto case 263;
							case 14:
							case 66:
								if (num4 != 2160869982u)
								{
									num3 = 144;
									continue;
								}
								goto case 7;
							case 74:
								if (num4 > 3238615497u)
								{
									num3 = 133;
									continue;
								}
								goto case 165;
							case 52:
							case 238:
								if (num4 != 2846604461u)
								{
									num5 = 55;
									goto IL_0098;
								}
								goto case 118;
							case 88:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A384 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num5 = 308;
								goto IL_0098;
							case 277:
								clsSYS_VAR.SYS_L_Plotter_Block = data_value;
								num3 = 119;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num3 = 222;
								}
								continue;
							case 289:
								if (num4 != 1617144915)
								{
									num3 = 71;
									continue;
								}
								goto case 203;
							case 299:
								if (num4 <= 1091979532)
								{
									num3 = 207;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
									{
										num3 = 80;
									}
									continue;
								}
								goto case 75;
							case 100:
								if (num4 > 438639236)
								{
									num3 = 268;
									continue;
								}
								goto case 190;
							case 269:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465C49 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 209;
								continue;
							case 263:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA03BAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 282;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
								{
									num3 = 318;
								}
								continue;
							case 67:
								if (num4 != 3263097709u)
								{
									num3 = 134;
									continue;
								}
								goto case 27;
							case 121:
								clsSYS_VAR.SYS_L_HATCH = data_value;
								num3 = 202;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
								{
									num3 = 52;
								}
								continue;
							case 232:
							case 268:
								if (num4 != 542307454)
								{
									num3 = 124;
									continue;
								}
								goto case 35;
							case 0:
							case 2:
							case 9:
							case 13:
							case 15:
							case 16:
							case 18:
							case 21:
							case 24:
							case 25:
							case 26:
							case 28:
							case 41:
							case 45:
							case 46:
							case 48:
							case 49:
							case 50:
							case 51:
							case 54:
							case 55:
							case 56:
							case 57:
							case 60:
							case 62:
							case 70:
							case 73:
							case 77:
							case 89:
							case 91:
							case 94:
							case 96:
							case 97:
							case 98:
							case 99:
							case 103:
							case 104:
							case 108:
							case 109:
							case 112:
							case 114:
							case 119:
							case 120:
							case 122:
							case 125:
							case 126:
							case 128:
							case 131:
							case 149:
							case 150:
							case 151:
							case 153:
							case 156:
							case 161:
							case 171:
							case 175:
							case 176:
							case 179:
							case 181:
							case 182:
							case 183:
							case 184:
							case 192:
							case 193:
							case 196:
							case 199:
							case 202:
							case 206:
							case 208:
							case 210:
							case 214:
							case 215:
							case 217:
							case 219:
							case 220:
							case 224:
							case 225:
							case 226:
							case 230:
							case 231:
							case 235:
							case 239:
							case 240:
							case 249:
							case 250:
							case 251:
							case 252:
							case 257:
							case 264:
							case 273:
							case 276:
							case 281:
							case 284:
							case 286:
							case 287:
							case 288:
							case 291:
							case 293:
							case 294:
							case 297:
							case 300:
							case 302:
							case 304:
							case 306:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 20;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
								{
									num3 = 236;
								}
								continue;
							case 272:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 155;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
									{
										num3 = 239;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 84:
								clsSYS_VAR.SYS_L_THONGKE = data_value;
								num5 = 91;
								goto IL_0098;
							case 261:
								clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = data_value;
								num3 = 220;
								continue;
							case 154:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 44;
								continue;
							case 10:
							case 218:
								clsSYS_VAR.SYS_L_CHI = data_value;
								num3 = 302;
								continue;
							case 307:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B50B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 285;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num3 = 171;
									}
									continue;
								}
								goto case 172;
							case 167:
							case 174:
								if (num4 != 3846027420u)
								{
									num3 = 265;
									continue;
								}
								goto case 307;
							case 106:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C863F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 111;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
									{
										num3 = 30;
									}
									continue;
								}
								goto case 0;
							case 30:
								if (num4 <= 398315818)
								{
									num3 = 287;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
									{
										num3 = 12;
									}
									continue;
								}
								goto case 100;
							case 296:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4E81 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num5 = 107;
								goto IL_0098;
							case 92:
							case 243:
								if (num4 != 3219029622u)
								{
									num3 = 301;
									continue;
								}
								goto case 53;
							case 80:
								if (num4 <= 990405587)
								{
									num5 = 145;
									goto IL_0098;
								}
								goto case 248;
							case 195:
								clsSYS_VAR.SYS_L_HATCH_PILE = data_value;
								num3 = 50;
								continue;
							case 22:
							case 221:
								if (num4 != 598560193)
								{
									num3 = 128;
									continue;
								}
								goto case 170;
							case 59:
								if (num4 <= 2311736045u)
								{
									num3 = 241;
									continue;
								}
								goto case 74;
							case 113:
								clsSYS_VAR.SYS_L_TEXT_BANVE_SO = data_value;
								num5 = 293;
								goto IL_0098;
							case 186:
								if (num4 != 376073992)
								{
									num3 = 169;
									continue;
								}
								goto case 158;
							case 228:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -2110730742 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 68;
								continue;
							case 87:
								if (num4 > 2115520177)
								{
									num3 = 14;
									continue;
								}
								goto case 290;
							case 101:
							case 127:
								if (num4 != 2115520177)
								{
									num5 = 257;
									goto IL_0098;
								}
								goto case 244;
							case 155:
								sTR_DATA_TAG2 = default;
								num3 = 191;
								continue;
							case 236:
								if (!flag)
								{
									num3 = 29;
									continue;
								}
								goto case 272;
							case 38:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABC28 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 231;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num3 = 282;
									}
									continue;
								}
								goto case 84;
							case 305:
								clsSYS_VAR.SYS_L_AXIS_CIRCLE = data_value;
								num3 = 138;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
								{
									num3 = 70;
								}
								continue;
							case 213:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79299 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 184;
									continue;
								}
								goto case 261;
							case 190:
								if (num4 != 426588853)
								{
									num3 = 266;
									continue;
								}
								goto case 36;
							case 6:
								clsSYS_VAR.SYS_L_BEAM = data_value;
								num3 = 230;
								continue;
							case 188:
							case 212:
								if (num4 != 3561039278u)
								{
									num3 = 151;
									continue;
								}
								goto case 168;
							case 168:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x2BD794FC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 93;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
								{
									num3 = 188;
								}
								continue;
							case 11:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2BBC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 158;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
								{
									num3 = 198;
								}
								continue;
							case 180:
								clsSYS_VAR.SYS_L_AXIS_SUB = data_value;
								num3 = 41;
								continue;
							case 40:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119FAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 143;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
								{
									num3 = 196;
								}
								continue;
							case 7:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870111C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 136;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
									{
										num3 = 99;
									}
									continue;
								}
								goto case 123;
							case 81:
							case 211:
								if (num4 != 314517727)
								{
									num3 = 112;
									continue;
								}
								goto case 137;
							case 107:
							case 233:
								clsSYS_VAR.SYS_L_TEXT = data_value;
								num3 = 153;
								continue;
							case 201:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E370B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num5 = 139;
								goto IL_0098;
							case 44:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 237;
								continue;
							case 279:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B4E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 189;
								continue;
							case 130:
								clsSYS_VAR.SYS_L_TEXT_TMC = data_value;
								num3 = 2;
								continue;
							case 36:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79FFB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 103;
									continue;
								}
								goto case 113;
							case 20:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF892 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 10;
								continue;
							case 39:
							case 79:
								if (num4 != 1119195468)
								{
									num3 = 231;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
									{
										num3 = 42;
									}
									continue;
								}
								goto case 40;
							case 1:
							case 265:
								if (num4 != 4230679885u)
								{
									num3 = 74;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
									{
										num3 = 217;
									}
									continue;
								}
								goto case 269;
							case 82:
							case 169:
								if (num4 != 384605320)
								{
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
									{
										num3 = 76;
									}
									continue;
								}
								goto case 38;
							case 191:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 29:
								return;
								IL_0098:
								num6 = num5;
								goto IL_009c;
								IL_009c:
								num3 = num6;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 282;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
							{
								num3 = 154;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num7 = 3;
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
									break;
								case 1:
									goto end_IL_2b0f;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
								{
									num7 = 1;
								}
								continue;
								end_IL_2b0f:
								break;
							}
						}
					}
				case 0:
					return;
				}
				break;
			}
		}
	}

	private static string HTn1YD74wL()
	{
		int num = 12;
		ArrayList arrayList = default;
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
						if (num2 != 52)
						{
							if (num2 == 1033)
							{
								goto end_IL_0014;
							}
							goto case 29;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCC47 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_WALL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x36C87548 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), clsSYS_VAR.SYS_L_COLUMN_FINISH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 21;
						break;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465A2D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), clsSYS_VAR.SYS_L_AXIS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						continue;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A64E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), clsSYS_VAR.SYS_L_HATCH_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 52;
						break;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3375 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_L_AXIS_LABEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BDD4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), clsSYS_VAR.SYS_L_AXIS_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 12:
						arrayList = new ArrayList();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 17;
						}
						continue;
					case 43:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4806 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), clsSYS_VAR.SYS_L_CHI), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 44;
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881150 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), clsSYS_VAR.SYS_L_AXIS_SUB), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 3;
						}
						continue;
					case 41:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A746 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), clsSYS_VAR.SYS_L_TEXT_BANVE_TEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 5;
						break;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F790B3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), clsSYS_VAR.SYS_L_TEXT_TMC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 35;
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FD9D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), clsSYS_VAR.SYS_L_STEEL_TOP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E364F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_L_TEXT_SLCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 49;
						}
						continue;
					case 37:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B940D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), clsSYS_VAR.SYS_L_HATCH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA03C29 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), clsSYS_VAR.SYS_L_BEAM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 40;
						break;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3537 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_L_SOTHEP_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -162489369 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), clsSYS_VAR.SYS_L_DIM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
						{
							num3 = 37;
						}
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552DDA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), clsSYS_VAR.SYS_L_XREF_LOCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F319 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), clsSYS_VAR.SYS_L_TEXT_BANVE_SO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 41;
						continue;
					case 34:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA85F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_L_TEXT_THCT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 36;
						}
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6970E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), clsSYS_VAR.SYS_L_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0F747 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), clsSYS_VAR.SYS_L_TEXT_TCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 34;
						continue;
					case 40:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -459228744 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), clsSYS_VAR.SYS_L_BORDER), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 43;
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC359 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_Plotter), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 42;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0ACE6F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), clsSYS_VAR.SYS_L_COMMENT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E35C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_L_SOTHEP_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 0:
					case 14:
						return result;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -881324286 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), clsSYS_VAR.SYS_L_LANH_TO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D37D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), clsSYS_VAR.SYS_L_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 4;
						}
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3453 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_L_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						continue;
					case 35:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E4501 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), clsSYS_VAR.SYS_L_TEXT_TMCS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 1;
						}
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A7B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), clsSYS_VAR.SYS_L_THONGKE_THIN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 39;
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC32A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), clsSYS_VAR.SYS_L_STEEL_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 45;
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AC25D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), clsSYS_VAR.SYS_L_HATCH_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 38;
						}
						continue;
					case 38:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A8DD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), clsSYS_VAR.SYS_L_Plotter_Block), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B797 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), clsSYS_VAR.SYS_L_STIRRUP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCE4B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_STEEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						continue;
					case 42:
						result = TKrctwxkKIFHGpY3B1s.QSDxuMkdLH(arrayList);
						num3 = 14;
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A941 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), clsSYS_VAR.SYS_L_THONGKE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 25;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C8727 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), clsSYS_VAR.SYS_L_SSD_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262F44 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), clsSYS_VAR.SYS_L_KHONG_IN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAAC3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_L_SSD), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 3;
						break;
					case 45:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A912 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), clsSYS_VAR.SYS_L_STEEL_SNODE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						continue;
					case 44:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A513A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), clsSYS_VAR.SYS_L_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8BDB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), clsSYS_VAR.SYS_L_STEEL_BOTTOM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4791 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), clsSYS_VAR.SYS_L_XREF), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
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
		}
	}

	private static string jix1mnEbZT()
	{
		int num = 2;
		string result = default;
		ArrayList arrayList = default;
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
							result = TKrctwxkKIFHGpY3B1s.QSDxuMkdLH(arrayList);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto IL_0037;
					case 1:
						goto end_IL_0010;
					case 2:
						arrayList = new ArrayList();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 3:
						break;
					}
					goto IL_00e0;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00e0;
					IL_00e0:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DCC18 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), clsSYS_VAR.SYS_TextStyle), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 10;
		}
	}

	private static void bM71tqkAy8(object P_0)
	{
		int num = 2;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num4 = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_value = default;
		int num6 = default;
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
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 7;
						while (true)
						{
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num4 != 19)
								{
									if (num4 == 999)
									{
										goto IL_005f;
									}
									goto case 1;
								}
								if (!flag)
								{
									num3 = 8;
									continue;
								}
								goto case 11;
							case 0:
								sTR_DATA_TAG2 = default;
								num3 = 5;
								continue;
							case 10:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 9;
								continue;
							case 9:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F365E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 4;
									continue;
								}
								goto case 3;
							case 1:
							case 4:
							case 6:
							case 7:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num4 = 19;
								goto IL_005f;
							case 3:
								clsSYS_VAR.SYS_TextStyle = data_value;
								num3 = 6;
								continue;
							case 2:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num3 = 11;
								}
								continue;
							case 11:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
									{
										num3 = 0;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 5:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 8:
								return;
								IL_005f:
								num3 = num4;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 2;
							}
						}
					}
					finally
					{
						int num5;
						if (!(enumerator is IDisposable))
						{
							num5 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
							{
								num5 = 1;
							}
							goto IL_0264;
						}
						goto IL_0288;
						IL_0264:
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 990)
								{
									goto IL_0260;
								}
								break;
							case 2:
								break;
							case 1:
								goto end_IL_0264;
							case 0:
								goto end_IL_0264;
							}
							goto IL_0288;
							IL_0260:
							num5 = num6;
							continue;
							end_IL_0264:
							break;
						}
						goto end_IL_0227;
						IL_0288:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num5 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num5 = 6;
						}
						goto IL_0264;
						end_IL_0227:;
					}
				case 0:
					return;
				case 2:
					arrayList = TKrctwxkKIFHGpY3B1s.sU6xCvPac9(P_0);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
					{
						num2 = 7;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	private static string wEg1q0Q8IX()
	{
		int num = 3;
		ArrayList arrayList = default;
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
							goto case 2;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480928 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_HatchPattern_BetongLot), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 4:
						result = TKrctwxkKIFHGpY3B1s.QSDxuMkdLH(arrayList);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 1:
						return result;
					case 3:
						arrayList = new ArrayList();
						num = 2;
						break;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B81B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), clsSYS_VAR.SYS_HatchPattern_BetongCotThep), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num = 4;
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

	private static void e511fRWUkh(object P_0)
	{
		int num = 1;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num5 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = default;
		bool flag = default;
		string data_tag = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		int num7 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					arrayList = TKrctwxkKIFHGpY3B1s.sU6xCvPac9(P_0);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 16;
						}
						while (true)
						{
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3;
							int num4;
							switch (num3)
							{
							default:
								if (num5 != 24)
								{
									if (num5 == 1004)
									{
										goto IL_009c;
									}
									goto case 2;
								}
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								break;
							case 0:
							case 7:
							case 13:
							case 15:
							case 16:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
								{
									num3 = 11;
								}
								continue;
							case 6:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFF4F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 2;
									continue;
								}
								goto case 14;
							case 3:
							case 9:
								clsSYS_VAR.SYS_HatchPattern_BetongLot = data_value;
								num3 = 15;
								continue;
							case 14:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536ECCE1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num4 = 3;
								goto IL_0098;
							case 10:
								data_tag = sTR_DATA_TAG2.data_tag;
								num3 = 6;
								continue;
							case 11:
								if (!flag)
								{
									num3 = 4;
									continue;
								}
								goto case 1;
							case 8:
								data_value = sTR_DATA_TAG2.data_value;
								num3 = 10;
								continue;
							case 5:
								sTR_DATA_TAG = default;
								num4 = 24;
								goto IL_0098;
							case 2:
							case 12:
								clsSYS_VAR.SYS_HatchPattern_BetongCotThep = data_value;
								num3 = 18;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
								{
									num3 = 7;
								}
								continue;
							case 1:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num4 = 5;
									goto IL_0098;
								}
								sTR_DATA_TAG3 = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 4:
								return;
								IL_0098:
								num5 = num4;
								goto IL_009c;
								IL_009c:
								num3 = num5;
								continue;
							}
							sTR_DATA_TAG2 = sTR_DATA_TAG3;
							num3 = 8;
						}
					}
					finally
					{
						int num6;
						if (!(enumerator is IDisposable))
						{
							num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
							{
								num6 = 2;
							}
							goto IL_032a;
						}
						goto IL_035d;
						IL_032a:
						while (true)
						{
							switch (num6)
							{
							default:
								if (num7 == 990)
								{
									goto IL_0326;
								}
								goto end_IL_032a;
							case 1:
								goto end_IL_032a;
							case 2:
								break;
							case 0:
								goto end_IL_032a;
							}
							goto IL_035d;
							IL_0326:
							num6 = num7;
							continue;
							end_IL_032a:
							break;
						}
						goto end_IL_02ed;
						IL_035d:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num6 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num6 = 8;
						}
						goto IL_032a;
						end_IL_02ed:;
					}
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	public static string KCS_Config_Get_to_String()
	{
		int num = 12;
		ArrayList arrayList = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF55E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						arrayList = new ArrayList();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						result = text;
						num = 2;
						break;
					case 12:
						text = "";
						num3 = 11;
						continue;
					case 5:
						text = jix1mnEbZT();
						num3 = 7;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F2C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 8;
						break;
					case 2:
					case 9:
						return result;
					case 8:
						text = TKrctwxkKIFHGpY3B1s.QSDxuMkdLH(arrayList);
						num3 = 4;
						continue;
					case 0:
						text = HTn1YD74wL();
						num3 = 6;
						continue;
					case 1:
						text = i6h1EZmZ0i();
						num = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num = 5;
						}
						break;
					case 3:
						text = wEg1q0Q8IX();
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 10;
						}
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1AEE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 5;
						}
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD464F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 3;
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

	public static void KCS_Config_Set_from_String(string xText)
	{
		int num = 2;
		int num9 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		string data_tag = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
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
						goto end_IL_0014;
					}
					goto case 1;
				case 1:
					try
					{
						ArrayList arrayList = TKrctwxkKIFHGpY3B1s.sU6xCvPac9(xText);
						int num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num9 != 989)
								{
									return;
								}
								break;
							case 0:
								try
								{
									enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
									int num4 = 18;
									while (true)
									{
										int num6;
										clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
										switch (num4)
										{
										default:
											if (num5 != 30)
											{
												if (num5 == 1010)
												{
													goto IL_00ba;
												}
												goto case 3;
											}
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A6EE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 20;
												goto IL_00b6;
											}
											goto case 12;
										case 17:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A9A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num4 = 8;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
												{
													num4 = 9;
												}
												continue;
											}
											goto case 13;
										case 13:
											bM71tqkAy8(data_value);
											num4 = 22;
											continue;
										case 4:
										case 5:
											e511fRWUkh(data_value);
											num4 = 21;
											continue;
										case 12:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFFC7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num4 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
												{
													num4 = 17;
												}
												continue;
											}
											goto case 7;
										case 11:
											data_tag = sTR_DATA_TAG3.data_tag;
											num6 = 30;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
											{
												num6 = 6;
											}
											goto IL_00b6;
										case 6:
											data_value = sTR_DATA_TAG3.data_value;
											num4 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
											{
												num4 = 10;
											}
											continue;
										case 7:
											fAS1ReYoJN(data_value);
											num4 = 19;
											continue;
										case 9:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE94416 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 3;
											}
											num4 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
											{
												num4 = 23;
											}
											continue;
										case 14:
											sTR_DATA_TAG2 = default;
											num4 = 16;
											continue;
										case 3:
										case 8:
										case 15:
										case 18:
										case 19:
										case 21:
										case 22:
											flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num4 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
											{
												num4 = 3;
											}
											continue;
										case 10:
											if (!flag)
											{
												num4 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
												{
													num4 = 13;
												}
												continue;
											}
											goto case 2;
										case 0:
										case 20:
											KHP1DqeDoQ(data_value);
											num4 = 15;
											continue;
										case 2:
										{
											object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											if (obj == null)
											{
												num4 = 29;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
												{
													num4 = 14;
												}
												continue;
											}
											sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
											break;
										}
										case 16:
											sTR_DATA_TAG = sTR_DATA_TAG2;
											break;
										case 1:
											return;
											IL_00ba:
											num4 = num5;
											continue;
											IL_00b6:
											num5 = num6;
											goto IL_00ba;
										}
										sTR_DATA_TAG3 = sTR_DATA_TAG;
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
										{
											num4 = 1;
										}
									}
								}
								finally
								{
									if (enumerator is IDisposable)
									{
										int num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
										{
											num7 = 3;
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
												num7 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
												{
													num7 = 0;
												}
												continue;
											case 1:
												break;
											}
											break;
										}
									}
								}
							case 1:
								return;
							}
							num3 = num9;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num10 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num10 = 0;
						}
						while (true)
						{
							switch (num10)
							{
							default:
								if (num11 == 989)
								{
									num10 = num11;
									break;
								}
								return;
							case 0:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num10 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num10 = 4;
								}
								break;
							case 1:
								return;
							}
						}
					}
				case 2:
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
					{
						num2 = 1;
					}
					break;
				case 0:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void KCS_Config_Default()
	{
		int num = 12;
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
						if (num2 != 46)
						{
							if (num2 == 1027)
							{
								goto end_IL_0014;
							}
							goto case 20;
						}
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = 8m;
						num3 = 25;
						continue;
					case 9:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 35;
						}
						continue;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 28, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						continue;
					case 8:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 29;
						}
						continue;
					case 37:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
						num = 4;
						break;
					case 15:
						KCS_STYLE_DEFAULT();
						num3 = 16;
						continue;
					case 26:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 5;
						}
						continue;
					case 29:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 43;
						}
						continue;
					case 25:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = 1.5m;
						num3 = 28;
						continue;
					case 18:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
						num3 = 8;
						continue;
					case 19:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8431 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
						num3 = 14;
						continue;
					case 3:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
						num3 = 18;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 20, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 25;
						}
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 22, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						continue;
					case 17:
						clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
						num3 = 27;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 16, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 41;
						}
						continue;
					case 2:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 39;
						continue;
					case 0:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
						num3 = 26;
						continue;
					case 14:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = 1m;
						num3 = 33;
						continue;
					case 11:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2623B2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 19;
						}
						continue;
					case 38:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 5;
						}
						continue;
					case 35:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
						num3 = 38;
						continue;
					case 12:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = clsSYS_VAR.SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
						num3 = 11;
						continue;
					case 20:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 3;
						}
						continue;
					case 16:
						return;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 25, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 32, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 36;
						}
						continue;
					case 5:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 21;
						}
						continue;
					case 21:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 17;
						}
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 14, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 44;
						}
						continue;
					case 30:
						clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
						num3 = 2;
						continue;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 6, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 34;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 18, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						continue;
					case 28:
						clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = 15m;
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num3 = 34;
						}
						continue;
					case 27:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 37;
						}
						continue;
					case 24:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = 2m;
						num = 46;
						break;
					case 33:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
						num3 = 24;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 10, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 34:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 8, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 12, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 20;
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

	public static void KCS_STYLE_DEFAULT()
	{
		int num = 35;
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
						if (num2 != 52)
						{
							if (num2 == 1033)
							{
								goto end_IL_0014;
							}
							goto case 17;
						}
						clsSYS_VAR.SYS_L_COLUMN_FINISH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480A88 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 5;
						}
						continue;
					case 9:
						clsSYS_VAR.SYS_L_STEEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194AC9F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 22;
						}
						continue;
					case 16:
						clsSYS_VAR.SYS_L_AXIS_SUB = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BF96 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 4;
						continue;
					case 22:
						clsSYS_VAR.SYS_L_STEEL_BOTTOM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B95A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 13;
						continue;
					case 11:
						clsSYS_VAR.SYS_L_Plotter_Block = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F81A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106);
						num3 = 18;
						continue;
					case 30:
						clsSYS_VAR.SYS_L_THONGKE_THIN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536ECBCF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 51;
						}
						continue;
					case 33:
						clsSYS_VAR.SYS_L_SSD_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79B95 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 9;
						}
						continue;
					case 12:
						clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -657421981 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 34;
						}
						continue;
					case 27:
						clsSYS_VAR.SYS_L_HATCH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63918 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 36;
						continue;
					case 35:
						clsSYS_VAR.SYS_L_AXIS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3023 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb);
						num3 = 34;
						continue;
					case 3:
						clsSYS_VAR.SYS_L_HATCH_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F367AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num3 = 25;
						continue;
					case 32:
						clsSYS_VAR.SYS_HatchPattern_BetongLot = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801528 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num3 = 21;
						continue;
					case 43:
						clsSYS_VAR.SYS_L_STEEL_TOP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A272 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 7;
						}
						continue;
					case 45:
						clsSYS_VAR.SYS_L_XREF = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552B20 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 35;
						}
						continue;
					case 0:
						clsSYS_VAR.SYS_L_SSD = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE94194 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060);
						num3 = 33;
						continue;
					case 8:
						clsSYS_VAR.SYS_L_TEXT_TMC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301078A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
						num3 = 42;
						continue;
					case 13:
						clsSYS_VAR.SYS_L_STEEL_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0348B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 15;
						continue;
					case 25:
						clsSYS_VAR.SYS_L_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4652D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
						num3 = 20;
						continue;
					case 44:
						clsSYS_VAR.SYS_L_WALL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69784D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 42;
						}
						continue;
					case 5:
						clsSYS_VAR.SYS_L_COMMENT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA591 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						num3 = 19;
						continue;
					case 6:
						clsSYS_VAR.SYS_L_SOTHEP_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06C70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						clsSYS_VAR.SYS_L_STIRRUP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62BEE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num3 = 39;
						continue;
					case 20:
						clsSYS_VAR.SYS_L_KHONG_IN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A5B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 7;
						}
						continue;
					case 17:
						clsSYS_VAR.SYS_L_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFCC7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num = 52;
						break;
					case 42:
						clsSYS_VAR.SYS_L_TEXT_TMCS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20644 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 1;
						}
						continue;
					case 38:
						clsSYS_VAR.SYS_L_Plotter = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552E68 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 11;
						continue;
					case 26:
						clsSYS_VAR.SYS_L_LANH_TO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119CDB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
						num3 = 40;
						continue;
					case 18:
						clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A7F6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
						num3 = 6;
						continue;
					case 15:
						clsSYS_VAR.SYS_L_STEEL_SNODE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119BA1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
						num3 = 43;
						continue;
					case 40:
						clsSYS_VAR.SYS_L_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC007 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 38;
						continue;
					case 39:
						clsSYS_VAR.SYS_L_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE940FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060);
						num3 = 10;
						continue;
					case 23:
						clsSYS_VAR.SYS_L_TEXT_SLCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB632 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 29;
						continue;
					case 2:
						clsSYS_VAR.SYS_L_BORDER = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -414573163 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 35;
						}
						continue;
					case 21:
						return;
					case 29:
						clsSYS_VAR.SYS_L_TEXT_TCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D239E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num = 14;
						break;
					case 28:
						clsSYS_VAR.SYS_L_AXIS_LABEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406F9D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
						num3 = 16;
						continue;
					case 36:
						clsSYS_VAR.SYS_L_HATCH_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AAAA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 5;
						}
						continue;
					case 10:
						clsSYS_VAR.SYS_L_TEXT_BANVE_SO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8087 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
						num3 = 12;
						continue;
					case 14:
						clsSYS_VAR.SYS_L_TEXT_THCT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BCEB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 8;
						continue;
					case 4:
						clsSYS_VAR.SYS_L_BEAM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BB4D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 2;
						}
						continue;
					case 37:
						clsSYS_VAR.SYS_HatchPattern_BetongCotThep = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D209E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 32;
						continue;
					case 31:
						clsSYS_VAR.SYS_L_CHI = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A162 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 17;
						}
						continue;
					case 34:
						clsSYS_VAR.SYS_L_AXIS_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552FB2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 28;
						}
						continue;
					case 41:
						clsSYS_VAR.SYS_L_XREF_LOCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D8A7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 35;
						}
						continue;
					case 19:
						clsSYS_VAR.SYS_L_DIM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A470 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 27;
						continue;
					case 24:
						clsSYS_VAR.SYS_TextStyle = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E963BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911);
						num3 = 37;
						continue;
					case 1:
						clsSYS_VAR.SYS_L_THONGKE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F362C3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num3 = 5;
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

	public static void File_Save_KCS_Config_oldVersion()
	{
		int num = 27;
		string text = default;
		string text2 = default;
		StreamWriter streamWriter = default;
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
						if (num2 != 80)
						{
							if (num2 == 1061)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, h25jtJZb7HgRp05x1wn.XtAZVNPqj5(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448FB64 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118)), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 17;
						continue;
					case 20:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 9;
						continue;
					case 13:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 58;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 42;
						}
						continue;
					case 44:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_HATCH_PILE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 66;
						continue;
					case 3:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_XREF_LOCK, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 19;
						}
						continue;
					case 29:
						text = clsSYS_VAR.SYS_TextStyle;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 8;
						}
						continue;
					case 57:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num = 14;
						break;
					case 58:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 34;
						break;
					case 71:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_BORDER, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 23;
						continue;
					case 65:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_TMCS, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 68;
						continue;
					case 45:
						text = clsSYS_VAR.SYS_HatchPattern_BetongCotThep;
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 47;
						}
						continue;
					case 27:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(File_KCS_Config_oldVersion, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 26;
						continue;
					case 33:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 69;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num = 80;
						}
						break;
					case 61:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_STEEL, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 1;
						}
						continue;
					case 16:
						text = HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp);
						num3 = 60;
						continue;
					case 46:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 68;
						}
						continue;
					case 11:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 71;
						}
						continue;
					case 53:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_THONGKE_THIN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 18;
						}
						continue;
					case 10:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_SLCK, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 75;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 6;
						}
						continue;
					case 21:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_KHONG_IN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
						{
							num3 = 72;
						}
						continue;
					case 18:
						text = "";
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 23;
						}
						continue;
					case 70:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_SOTHEP_CIRCLE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 22;
						}
						continue;
					case 35:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_STEEL_TOP, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 37;
						break;
					case 68:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_THONGKE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 53;
						continue;
					case 38:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_THCT, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 62;
						continue;
					case 0:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_XREF, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 1;
						}
						continue;
					case 69:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_STEEL_SNODE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 35;
						}
						continue;
					case 72:
						text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6B3D6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 64;
						continue;
					case 47:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_HatchPattern_BetongLot, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 57;
						continue;
					case 62:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_TMC, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 65;
						}
						continue;
					case 66:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_Plotter_Block, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 11;
						continue;
					case 55:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_BANVE_SO, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 71;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 54;
						}
						continue;
					case 17:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 4;
						}
						continue;
					case 26:
						if (flag)
						{
							num3 = 15;
							continue;
						}
						goto case 72;
					case 43:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 67;
						break;
					case 12:
						text = clsSYS_VAR.SYS_L_AXIS;
						num3 = 49;
						continue;
					case 36:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_PILE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num3 = 70;
						}
						continue;
					case 19:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 4;
						continue;
					case 6:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_TCK, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 38;
						continue;
					case 41:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_COMMENT, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 8;
						}
						continue;
					case 2:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 71;
						}
						continue;
					case 23:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_CHI, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 72;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 39;
						}
						continue;
					case 30:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_BEAM, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 71;
						break;
					case 64:
						streamWriter = new StreamWriter(File_KCS_Config_oldVersion, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 75;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 18;
						}
						continue;
					case 52:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 13;
						continue;
					case 42:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_LANH_TO, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 59;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 36;
						}
						continue;
					case 51:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 43;
						break;
					case 7:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_HATCH, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 28;
						continue;
					case 8:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 8;
						}
						continue;
					case 54:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_TEXT_BANVE_TEN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
						{
							num3 = 41;
						}
						continue;
					case 60:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 51;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 21;
						}
						continue;
					case 56:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_COLUMN_FINISH, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 31;
						continue;
					case 32:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_HATCH_COLUMN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 50;
						continue;
					case 5:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 12;
						continue;
					case 50:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_WALL, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 55;
						continue;
					case 31:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_DIM, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 7;
						}
						continue;
					case 39:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_COLUMN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 56;
						}
						continue;
					case 37:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_STIRRUP, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 46;
						}
						continue;
					case 14:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num = 59;
						break;
					case 34:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 5;
						continue;
					case 1:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_STEEL_BOTTOM, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 22;
						continue;
					case 73:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_AXIS_LABEL, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 24;
						continue;
					case 4:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 33;
						continue;
					case 59:
						return;
					case 49:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_AXIS_CIRCLE, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 73;
						}
						continue;
					case 28:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_HIDDEN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 21;
						continue;
					case 25:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 2;
						continue;
					case 15:
						Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(File_KCS_Config_oldVersion, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
						num3 = 72;
						continue;
					case 63:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_SSD_HIDDEN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 61;
						continue;
					case 48:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_SOTHEP_TEXT, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 40;
						continue;
					case 9:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 52;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 27;
						}
						continue;
					case 24:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_AXIS_SUB, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 30;
						continue;
					case 22:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_STEEL_HIDDEN, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 69;
						continue;
					case 40:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, clsSYS_VAR.SYS_L_SSD, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 63;
						continue;
					case 67:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, text2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 25;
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

	public static void File_Load_KCS_Config_oldVersion()
	{
		int num = 5;
		StreamReader streamReader = default;
		string text2 = default;
		bool flag = default;
		int num6 = default;
		string[] array = default;
		object Return_Value = default;
		int xIndex = default;
		int num14 = default;
		int num16 = default;
		int num40 = default;
		int num42 = default;
		string text3 = default;
		int num25 = default;
		int num33 = default;
		int num36 = default;
		int num30 = default;
		int num21 = default;
		int num24 = default;
		int num38 = default;
		int num8 = default;
		int num12 = default;
		int num44 = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						streamReader = new StreamReader(File_KCS_Config_oldVersion, detectEncodingFromByteOrderMarks: true);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						return;
					case 2:
						return;
					case 3:
					case 8:
						text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68889372 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num = 15;
						}
						break;
					case 5:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(File_KCS_Config_oldVersion, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num = 4;
						break;
					case 4:
						if (!flag)
						{
							num3 = 8;
							continue;
						}
						goto case 7;
					case 7:
						KCS_Config_Default();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 15;
						}
						continue;
					case 6:
						try
						{
							string text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 7;
							while (true)
							{
								int num5;
								switch (num4)
								{
								default:
								{
									if (num6 != 50)
									{
										if (num6 == 1030)
										{
											goto IL_016a;
										}
										goto case 39;
									}
									string[] xText60 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi;
									clsFunc.Return_Value_from_Array(xText60, ref xIndex, ref Return_Value);
									num4 = 40;
									continue;
								}
								case 26:
									try
									{
										string[] xText12 = array;
										Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE;
										clsFunc.Return_Value_from_Array(xText12, ref xIndex, ref Return_Value);
										int num13 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
										{
											num13 = 1;
										}
										while (true)
										{
											switch (num13)
											{
											default:
												if (num14 == 989)
												{
													num13 = num14;
													continue;
												}
												break;
											case 0:
												break;
											case 1:
												goto end_IL_0285;
											}
											clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
											num13 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
											{
												num13 = 1;
											}
											continue;
											end_IL_0285:
											break;
										}
									}
									catch (Exception ex3)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex4 = ex3;
										int num15 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
										{
											num15 = 5;
										}
										while (true)
										{
											switch (num15)
											{
											default:
												if (num16 != 990)
												{
													break;
												}
												goto IL_0315;
											case 1:
												clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = SYS_File_Style_Default;
												num16 = 2;
												goto IL_0315;
											case 2:
												break;
											case 0:
												goto end_IL_0319;
												IL_0315:
												num15 = num16;
												continue;
											}
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num15 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
											{
												num15 = 4;
											}
											continue;
											end_IL_0319:
											break;
										}
									}
									goto case 31;
								case 13:
									clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num4 = 22;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num4 = 43;
									}
									continue;
								case 29:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 23;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
									{
										num4 = 41;
									}
									continue;
								case 28:
									try
									{
										string[] xText62 = array;
										Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT;
										clsFunc.Return_Value_from_Array(xText62, ref xIndex, ref Return_Value);
										int num39 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
										{
											num39 = 0;
										}
										while (true)
										{
											switch (num39)
											{
											default:
												if (num40 == 989)
												{
													num39 = num40;
													continue;
												}
												break;
											case 0:
												break;
											case 1:
												goto end_IL_044b;
											}
											clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
											num39 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
											{
												num39 = 5;
											}
											continue;
											end_IL_044b:
											break;
										}
									}
									catch (Exception ex13)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex13, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex14 = ex13;
										int num41 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
										{
											num41 = 8;
										}
										while (true)
										{
											switch (num41)
											{
											default:
												if (num42 == 990)
												{
													num41 = num42;
													continue;
												}
												goto case 0;
											case 0:
												clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
												num41 = 2;
												continue;
											case 2:
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num41 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
												{
													num41 = 1;
												}
												continue;
											case 1:
												break;
											}
											break;
										}
									}
									goto case 16;
								case 7:
									array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { dTOB8xT9TBAeF61IMx9K.DwUTAOlWLtI(text2, dTOB8xT9TBAeF61IMx9K.zIhT9wotCpj) }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
									num4 = 5;
									continue;
								case 34:
								{
									string[] xText61 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh;
									clsFunc.Return_Value_from_Array(xText61, ref xIndex, ref Return_Value);
									num4 = 36;
									continue;
								}
								case 11:
								{
									string[] xText59 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK;
									clsFunc.Return_Value_from_Array(xText59, ref xIndex, ref Return_Value);
									num4 = 35;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
									{
										num4 = 1;
									}
									continue;
								}
								case 18:
								{
									string[] xText58 = array;
									Return_Value = text3;
									clsFunc.Return_Value_from_Array(xText58, ref xIndex, ref Return_Value);
									num4 = 27;
									continue;
								}
								case 15:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num5 = 50;
									goto IL_0166;
								case 38:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = j3L43qTI1q8pEH6Sim5E.DwUTAOlWLtI(Return_Value, j3L43qTI1q8pEH6Sim5E.kx7TIZi09By);
									num4 = 33;
									continue;
								case 17:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 19;
									continue;
								case 3:
								{
									string[] xText57 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1;
									clsFunc.Return_Value_from_Array(xText57, ref xIndex, ref Return_Value);
									num4 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
									{
										num4 = 9;
									}
									continue;
								}
								case 21:
								{
									string[] xText56 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT;
									clsFunc.Return_Value_from_Array(xText56, ref xIndex, ref Return_Value);
									num4 = 12;
									continue;
								}
								case 16:
									num5 = 42;
									goto IL_0166;
								case 32:
									num4 = 23;
									continue;
								case 8:
								{
									string[] xText55 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc;
									clsFunc.Return_Value_from_Array(xText55, ref xIndex, ref Return_Value);
									num5 = 6;
									goto IL_0166;
								}
								case 42:
									try
									{
										text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
										int num17 = 65;
										while (true)
										{
											int num18;
											switch (num17)
											{
											default:
											{
												if (num25 != 85)
												{
													if (num25 == 1065)
													{
														goto IL_06f8;
													}
													goto case 60;
												}
												string[] xText37 = array;
												Return_Value = clsSYS_VAR.SYS_L_THONGKE;
												clsFunc.Return_Value_from_Array(xText37, ref xIndex, ref Return_Value);
												num17 = 24;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
												{
													num17 = 68;
												}
												continue;
											}
											case 32:
												try
												{
													string[] xText49 = array;
													Return_Value = clsSYS_VAR.SYS_L_COMMENT;
													clsFunc.Return_Value_from_Array(xText49, ref xIndex, ref Return_Value);
													int num32 = 4;
													while (true)
													{
														switch (num32)
														{
														default:
															if (num33 != 12)
															{
																if (num33 == 992)
																{
																	goto IL_0886;
																}
																goto case 3;
															}
															clsSYS_VAR.SYS_L_XREF = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
															num32 = 3;
															continue;
														case 0:
															clsSYS_VAR.SYS_L_XREF_LOCK = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
															num32 = 2;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
															{
																num32 = 5;
															}
															continue;
														case 3:
														{
															string[] xText51 = array;
															Return_Value = clsSYS_VAR.SYS_L_XREF_LOCK;
															clsFunc.Return_Value_from_Array(xText51, ref xIndex, ref Return_Value);
															num32 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
															{
																num32 = 4;
															}
															continue;
														}
														case 1:
														{
															string[] xText50 = array;
															Return_Value = clsSYS_VAR.SYS_L_XREF;
															clsFunc.Return_Value_from_Array(xText50, ref xIndex, ref Return_Value);
															num33 = 12;
															goto IL_0886;
														}
														case 4:
															clsSYS_VAR.SYS_L_COMMENT = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
															num32 = 1;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
															{
																num32 = 12;
															}
															continue;
														case 2:
															break;
															IL_0886:
															num32 = num33;
															continue;
														}
														break;
													}
												}
												catch (Exception ex9)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex9, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													Exception ex10 = ex9;
													int num34 = 7;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
													{
														num34 = 0;
													}
													while (true)
													{
														switch (num34)
														{
														default:
															if (num36 != 11)
															{
																if (num36 == 991)
																{
																	goto IL_09ce;
																}
																goto case 3;
															}
															goto end_IL_09d2;
														case 3:
															clsSYS_VAR.SYS_L_XREF = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FEC5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
															num34 = 2;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
															{
																num34 = 4;
															}
															break;
														case 0:
															clsSYS_VAR.SYS_L_COMMENT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E638E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
															num34 = 3;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
															{
																num34 = 5;
															}
															break;
														case 2:
															clsSYS_VAR.SYS_L_XREF_LOCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87019AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8);
															num34 = 11;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
															{
																num34 = 1;
															}
															break;
														case 1:
															{
																OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																int num35 = 11;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
																{
																	num35 = 4;
																}
																num36 = num35;
																goto IL_09ce;
															}
															IL_09ce:
															num34 = num36;
															break;
														}
														continue;
														end_IL_09d2:
														break;
													}
												}
												goto case 77;
											case 28:
												clsSYS_VAR.SYS_L_BEAM = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 29;
												continue;
											case 74:
											{
												string[] xText42 = array;
												Return_Value = clsSYS_VAR.SYS_L_SSD_HIDDEN;
												clsFunc.Return_Value_from_Array(xText42, ref xIndex, ref Return_Value);
												num17 = 50;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
												{
													num17 = 56;
												}
												continue;
											}
											case 13:
											{
												string[] xText35 = array;
												Return_Value = clsSYS_VAR.SYS_L_COLUMN;
												clsFunc.Return_Value_from_Array(xText35, ref xIndex, ref Return_Value);
												num17 = 39;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
												{
													num17 = 7;
												}
												continue;
											}
											case 48:
												clsSYS_VAR.SYS_L_LANH_TO = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 34;
												continue;
											case 11:
												clsSYS_VAR.SYS_L_STEEL_TOP = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 69;
												continue;
											case 63:
												clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 37;
												continue;
											case 57:
												clsSYS_VAR.SYS_L_WALL = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 44;
												continue;
											case 3:
											{
												string[] xText26 = array;
												Return_Value = clsSYS_VAR.SYS_L_HATCH_COLUMN;
												clsFunc.Return_Value_from_Array(xText26, ref xIndex, ref Return_Value);
												num17 = 43;
												continue;
											}
											case 76:
												clsSYS_VAR.SYS_TextStyle = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
												num17 = 30;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
												{
													num17 = 23;
												}
												continue;
											case 37:
											{
												string[] xText21 = array;
												Return_Value = clsSYS_VAR.SYS_L_SOTHEP_TEXT;
												clsFunc.Return_Value_from_Array(xText21, ref xIndex, ref Return_Value);
												num17 = 14;
												continue;
											}
											case 61:
											{
												string[] xText19 = array;
												Return_Value = clsSYS_VAR.SYS_L_STEEL;
												clsFunc.Return_Value_from_Array(xText19, ref xIndex, ref Return_Value);
												num17 = 5;
												continue;
											}
											case 58:
											{
												string[] xText15 = array;
												Return_Value = clsSYS_VAR.SYS_L_LANH_TO;
												clsFunc.Return_Value_from_Array(xText15, ref xIndex, ref Return_Value);
												num17 = 48;
												continue;
											}
											case 18:
											{
												string[] xText54 = array;
												Return_Value = clsSYS_VAR.SYS_L_TEXT_THCT;
												clsFunc.Return_Value_from_Array(xText54, ref xIndex, ref Return_Value);
												num17 = 31;
												continue;
											}
											case 36:
											{
												string[] xText53 = array;
												Return_Value = clsSYS_VAR.SYS_L_AXIS_SUB;
												clsFunc.Return_Value_from_Array(xText53, ref xIndex, ref Return_Value);
												num17 = 27;
												continue;
											}
											case 24:
												clsSYS_VAR.SYS_L_AXIS_LABEL = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 36;
												continue;
											case 73:
												clsSYS_VAR.SYS_L_STIRRUP = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 41;
												continue;
											case 33:
												clsSYS_VAR.SYS_L_SSD = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 72;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
												{
													num17 = 74;
												}
												continue;
											case 4:
											{
												string[] xText52 = array;
												Return_Value = clsSYS_VAR.SYS_L_COLUMN_FINISH;
												clsFunc.Return_Value_from_Array(xText52, ref xIndex, ref Return_Value);
												num17 = 59;
												continue;
											}
											case 53:
												clsSYS_VAR.SYS_L_AXIS_CIRCLE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 8;
												continue;
											case 39:
											{
												string[] xText48 = array;
												Return_Value = clsSYS_VAR.SYS_L_TEXT_SLCK;
												clsFunc.Return_Value_from_Array(xText48, ref xIndex, ref Return_Value);
												num17 = 72;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
												{
													num17 = 40;
												}
												continue;
											}
											case 62:
											{
												string[] xText47 = array;
												Return_Value = clsSYS_VAR.SYS_L_TEXT_TMC;
												clsFunc.Return_Value_from_Array(xText47, ref xIndex, ref Return_Value);
												num17 = 25;
												continue;
											}
											case 70:
											{
												string[] xText46 = array;
												Return_Value = clsSYS_VAR.SYS_L_HIDDEN;
												clsFunc.Return_Value_from_Array(xText46, ref xIndex, ref Return_Value);
												num17 = 15;
												continue;
											}
											case 50:
											{
												string[] xText45 = array;
												Return_Value = clsSYS_VAR.SYS_L_STEEL_TOP;
												clsFunc.Return_Value_from_Array(xText45, ref xIndex, ref Return_Value);
												num17 = 11;
												continue;
											}
											case 30:
											{
												string[] xText44 = array;
												Return_Value = clsSYS_VAR.SYS_L_TEXT_TMCS;
												clsFunc.Return_Value_from_Array(xText44, ref xIndex, ref Return_Value);
												num17 = 12;
												continue;
											}
											case 2:
												clsSYS_VAR.SYS_L_STEEL_BOTTOM = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 47;
												continue;
											case 49:
												clsSYS_VAR.SYS_L_KHONG_IN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 58;
												continue;
											case 66:
												clsSYS_VAR.SYS_L_TEXT_TCK = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num18 = 18;
												goto IL_06f4;
											case 67:
												clsSYS_VAR.SYS_L_HATCH = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num18 = 70;
												goto IL_06f4;
											case 16:
											{
												string[] xText43 = array;
												Return_Value = clsSYS_VAR.SYS_L_TEXT_TCK;
												clsFunc.Return_Value_from_Array(xText43, ref xIndex, ref Return_Value);
												num17 = 66;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
												{
													num17 = 44;
												}
												continue;
											}
											case 75:
												clsSYS_VAR.SYS_L_CHI = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 76;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
												{
													num17 = 13;
												}
												continue;
											case 22:
												clsSYS_VAR.SYS_L_TEXT = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 39;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
												{
													num17 = 66;
												}
												continue;
											case 5:
												clsSYS_VAR.SYS_L_STEEL = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 54;
												continue;
											case 52:
											{
												string[] xText41 = array;
												Return_Value = clsSYS_VAR.SYS_L_CHI;
												clsFunc.Return_Value_from_Array(xText41, ref xIndex, ref Return_Value);
												num18 = 75;
												goto IL_06f4;
											}
											case 65:
												array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { dTOB8xT9TBAeF61IMx9K.DwUTAOlWLtI(text2, dTOB8xT9TBAeF61IMx9K.zIhT9wotCpj) }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
												num17 = 1;
												continue;
											case 42:
												clsSYS_VAR.SYS_L_PILE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 60;
												continue;
											case 77:
												num17 = 46;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
												{
													num17 = 25;
												}
												continue;
											case 44:
												try
												{
													string[] xText39 = array;
													Return_Value = clsSYS_VAR.SYS_L_TEXT_BANVE_SO;
													clsFunc.Return_Value_from_Array(xText39, ref xIndex, ref Return_Value);
													int num26 = 2;
													while (true)
													{
														IL_0fd3:
														int num27 = num26;
														while (true)
														{
															IL_0fd7:
															int num28 = num27;
															while (true)
															{
																switch (num28)
																{
																default:
																	if (num27 == 10)
																	{
																		goto end_IL_0fd7;
																	}
																	goto IL_0ffa;
																case 1:
																{
																	string[] xText40 = array;
																	Return_Value = clsSYS_VAR.SYS_L_TEXT_BANVE_TEN;
																	clsFunc.Return_Value_from_Array(xText40, ref xIndex, ref Return_Value);
																	num28 = 7;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
																	{
																		num28 = 0;
																	}
																	continue;
																}
																case 0:
																	goto end_IL_0fdb;
																case 2:
																	break;
																}
																goto IL_105a;
																IL_0ffa:
																if (num27 == 990)
																{
																	goto IL_0fd7;
																}
																goto IL_105a;
																IL_105a:
																clsSYS_VAR.SYS_L_TEXT_BANVE_SO = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
																num28 = 1;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
																{
																	num28 = 5;
																}
																continue;
																end_IL_0fdb:
																break;
															}
															clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
															num26 = 10;
															goto IL_0fd3;
															continue;
															end_IL_0fd7:
															break;
														}
														break;
													}
												}
												catch (Exception ex7)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex7, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													Exception ex8 = ex7;
													int num29 = 2;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
													{
														num29 = 3;
													}
													while (true)
													{
														switch (num29)
														{
														default:
															if (num30 != 10)
															{
																if (num30 == 990)
																{
																	goto IL_10ca;
																}
																goto case 2;
															}
															clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC6C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
															num29 = 4;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
															{
																num29 = 0;
															}
															continue;
														case 0:
															OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
															num29 = 1;
															continue;
														case 2:
														{
															clsSYS_VAR.SYS_L_TEXT_BANVE_SO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x7634D34D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
															int num31 = 3;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
															{
																num31 = 10;
															}
															num30 = num31;
															goto IL_10ca;
														}
														case 1:
															break;
															IL_10ca:
															num29 = num30;
															continue;
														}
														break;
													}
												}
												goto case 35;
											case 45:
											{
												string[] xText38 = array;
												Return_Value = clsSYS_VAR.SYS_L_AXIS_CIRCLE;
												clsFunc.Return_Value_from_Array(xText38, ref xIndex, ref Return_Value);
												num17 = 53;
												continue;
											}
											case 38:
												clsSYS_VAR.SYS_L_STEEL_SNODE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 35;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
												{
													num17 = 50;
												}
												continue;
											case 6:
											{
												string[] xText36 = array;
												Return_Value = clsSYS_VAR.SYS_L_WALL;
												clsFunc.Return_Value_from_Array(xText36, ref xIndex, ref Return_Value);
												num17 = 57;
												continue;
											}
											case 25:
												clsSYS_VAR.SYS_L_TEXT_TMC = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 21;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
												{
													num17 = 30;
												}
												continue;
											case 8:
											{
												string[] xText34 = array;
												Return_Value = clsSYS_VAR.SYS_L_AXIS_LABEL;
												clsFunc.Return_Value_from_Array(xText34, ref xIndex, ref Return_Value);
												num18 = 24;
												goto IL_06f4;
											}
											case 55:
											{
												string[] xText33 = array;
												Return_Value = clsSYS_VAR.SYS_L_AXIS;
												clsFunc.Return_Value_from_Array(xText33, ref xIndex, ref Return_Value);
												num17 = 81;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
												{
													num17 = 0;
												}
												continue;
											}
											case 1:
												xIndex = -1;
												num17 = 55;
												continue;
											case 27:
												clsSYS_VAR.SYS_L_AXIS_SUB = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 64;
												continue;
											case 41:
											{
												string[] xText32 = array;
												Return_Value = clsSYS_VAR.SYS_L_TEXT;
												clsFunc.Return_Value_from_Array(xText32, ref xIndex, ref Return_Value);
												num18 = 22;
												goto IL_06f4;
											}
											case 64:
											{
												string[] xText31 = array;
												Return_Value = clsSYS_VAR.SYS_L_BEAM;
												clsFunc.Return_Value_from_Array(xText31, ref xIndex, ref Return_Value);
												num17 = 28;
												continue;
											}
											case 56:
												clsSYS_VAR.SYS_L_SSD_HIDDEN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num18 = 61;
												goto IL_06f4;
											case 9:
											{
												string[] xText30 = array;
												Return_Value = clsSYS_VAR.SYS_L_KHONG_IN;
												clsFunc.Return_Value_from_Array(xText30, ref xIndex, ref Return_Value);
												num17 = 49;
												continue;
											}
											case 46:
												try
												{
													string[] xText28 = array;
													Return_Value = clsSYS_VAR.SYS_L_HATCH_PILE;
													clsFunc.Return_Value_from_Array(xText28, ref xIndex, ref Return_Value);
													int num19 = 2;
													while (true)
													{
														switch (num19)
														{
														default:
															switch (num21)
															{
															case 990:
																break;
															default:
																goto end_IL_1359;
															case 10:
																clsSYS_VAR.SYS_L_Plotter_Block = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
																num19 = 1;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
																{
																	num19 = 6;
																}
																continue;
															}
															goto IL_1355;
														case 2:
															clsSYS_VAR.SYS_L_HATCH_PILE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
															num19 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
															{
																num19 = 9;
															}
															continue;
														case 0:
														{
															string[] xText29 = array;
															Return_Value = clsSYS_VAR.SYS_L_Plotter_Block;
															clsFunc.Return_Value_from_Array(xText29, ref xIndex, ref Return_Value);
															int num20 = 10;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
															{
																num20 = 2;
															}
															num21 = num20;
															goto IL_1355;
														}
														case 1:
															break;
															IL_1355:
															num19 = num21;
															continue;
															end_IL_1359:
															break;
														}
														break;
													}
												}
												catch (Exception ex5)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													Exception ex6 = ex5;
													int num22 = 1;
													while (true)
													{
														switch (num22)
														{
														default:
															if (num24 != 10)
															{
																if (num24 != 990)
																{
																	break;
																}
																goto IL_1448;
															}
															clsSYS_VAR.SYS_L_Plotter_Block = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61952 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
															num22 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
															{
																num22 = 9;
															}
															continue;
														case 0:
															break;
														case 1:
														{
															clsSYS_VAR.SYS_L_HATCH_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -312513477 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
															int num23 = 6;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
															{
																num23 = 10;
															}
															num24 = num23;
															goto IL_1448;
														}
														case 2:
															goto end_IL_144c;
															IL_1448:
															num22 = num24;
															continue;
														}
														OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
														num22 = 2;
														continue;
														end_IL_144c:
														break;
													}
												}
												goto case 76;
											case 31:
												clsSYS_VAR.SYS_L_TEXT_THCT = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 62;
												continue;
											case 72:
												clsSYS_VAR.SYS_L_TEXT_SLCK = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 27;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
												{
													num17 = 16;
												}
												continue;
											case 12:
												clsSYS_VAR.SYS_L_TEXT_TMCS = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num18 = 69;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
												{
													num18 = 85;
												}
												goto IL_06f4;
											case 60:
											{
												string[] xText25 = array;
												Return_Value = clsSYS_VAR.SYS_L_SOTHEP_CIRCLE;
												clsFunc.Return_Value_from_Array(xText25, ref xIndex, ref Return_Value);
												num17 = 63;
												continue;
											}
											case 34:
											{
												string[] xText27 = array;
												Return_Value = clsSYS_VAR.SYS_L_PILE;
												clsFunc.Return_Value_from_Array(xText27, ref xIndex, ref Return_Value);
												num18 = 42;
												goto IL_06f4;
											}
											case 21:
												clsSYS_VAR.SYS_L_DIM = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num18 = 26;
												goto IL_06f4;
											case 71:
												clsSYS_VAR.SYS_L_THONGKE_THIN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 39;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
												{
													num17 = 3;
												}
												continue;
											case 14:
												clsSYS_VAR.SYS_L_SOTHEP_TEXT = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 17;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
												{
													num17 = 21;
												}
												continue;
											case 59:
												clsSYS_VAR.SYS_L_COLUMN_FINISH = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 51;
												continue;
											case 19:
												clsSYS_VAR.SYS_L_BORDER = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 52;
												continue;
											case 7:
												clsSYS_VAR.SYS_L_COLUMN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
												{
													num17 = 22;
												}
												continue;
											case 29:
											{
												string[] xText24 = array;
												Return_Value = clsSYS_VAR.SYS_L_BORDER;
												clsFunc.Return_Value_from_Array(xText24, ref xIndex, ref Return_Value);
												num17 = 19;
												continue;
											}
											case 35:
												num17 = 32;
												continue;
											case 26:
											{
												string[] xText23 = array;
												Return_Value = clsSYS_VAR.SYS_L_HATCH;
												clsFunc.Return_Value_from_Array(xText23, ref xIndex, ref Return_Value);
												num17 = 67;
												continue;
											}
											case 20:
											{
												string[] xText22 = array;
												Return_Value = clsSYS_VAR.SYS_L_STEEL_SNODE;
												clsFunc.Return_Value_from_Array(xText22, ref xIndex, ref Return_Value);
												num17 = 77;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
												{
													num17 = 38;
												}
												continue;
											}
											case 68:
												clsSYS_VAR.SYS_L_THONGKE = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 40;
												continue;
											case 54:
											{
												string[] xText20 = array;
												Return_Value = clsSYS_VAR.SYS_L_STEEL_BOTTOM;
												clsFunc.Return_Value_from_Array(xText20, ref xIndex, ref Return_Value);
												num17 = 39;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
												{
													num17 = 2;
												}
												continue;
											}
											case 47:
											{
												string[] xText18 = array;
												Return_Value = clsSYS_VAR.SYS_L_STEEL_HIDDEN;
												clsFunc.Return_Value_from_Array(xText18, ref xIndex, ref Return_Value);
												num17 = 10;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
												{
													num17 = 52;
												}
												continue;
											}
											case 51:
											{
												string[] xText17 = array;
												Return_Value = clsSYS_VAR.SYS_L_DIM;
												clsFunc.Return_Value_from_Array(xText17, ref xIndex, ref Return_Value);
												num17 = 21;
												continue;
											}
											case 0:
												clsSYS_VAR.SYS_L_AXIS = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 45;
												continue;
											case 15:
												clsSYS_VAR.SYS_L_HIDDEN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num18 = 9;
												goto IL_06f4;
											case 10:
												clsSYS_VAR.SYS_L_STEEL_HIDDEN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 20;
												continue;
											case 43:
												clsSYS_VAR.SYS_L_HATCH_COLUMN = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num17 = 6;
												continue;
											case 69:
											{
												string[] xText16 = array;
												Return_Value = clsSYS_VAR.SYS_L_STIRRUP;
												clsFunc.Return_Value_from_Array(xText16, ref xIndex, ref Return_Value);
												num17 = 73;
												continue;
											}
											case 40:
											{
												string[] xText14 = array;
												Return_Value = clsSYS_VAR.SYS_L_THONGKE_THIN;
												clsFunc.Return_Value_from_Array(xText14, ref xIndex, ref Return_Value);
												num17 = 71;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
												{
													num17 = 16;
												}
												continue;
											}
											case 17:
											{
												string[] xText13 = array;
												Return_Value = clsSYS_VAR.SYS_L_SSD;
												clsFunc.Return_Value_from_Array(xText13, ref xIndex, ref Return_Value);
												num17 = 33;
												continue;
											}
											case 23:
												break;
												IL_06f8:
												num17 = num25;
												continue;
												IL_06f4:
												num25 = num18;
												goto IL_06f8;
											}
											break;
										}
									}
									catch (Exception ex11)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex11, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex12 = ex11;
										int num37 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
										{
											num37 = 4;
										}
										while (true)
										{
											switch (num37)
											{
											default:
												if (num38 == 990)
												{
													num37 = num38;
													continue;
												}
												break;
											case 0:
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num37 = 2;
												continue;
											case 1:
												KCS_STYLE_DEFAULT();
												num37 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
												{
													num37 = 0;
												}
												continue;
											case 2:
												break;
											}
											break;
										}
									}
									goto case 32;
								case 31:
									num4 = 28;
									continue;
								case 1:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 21;
									continue;
								case 5:
									xIndex = -1;
									num4 = 20;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
									{
										num4 = 32;
									}
									continue;
								case 37:
								{
									string[] xText11 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong;
									clsFunc.Return_Value_from_Array(xText11, ref xIndex, ref Return_Value);
									num4 = 15;
									continue;
								}
								case 25:
								{
									string[] xText10 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien;
									clsFunc.Return_Value_from_Array(xText10, ref xIndex, ref Return_Value);
									num4 = 38;
									continue;
								}
								case 22:
								{
									string[] xText9 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong;
									clsFunc.Return_Value_from_Array(xText9, ref xIndex, ref Return_Value);
									num4 = 29;
									continue;
								}
								case 33:
									text3 = "";
									num4 = 18;
									continue;
								case 27:
									text3 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num4 = 24;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
									{
										num4 = 39;
									}
									continue;
								case 23:
									try
									{
										text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
										int num7 = 4;
										while (true)
										{
											int num9;
											switch (num7)
											{
											default:
											{
												if (num8 != 13)
												{
													if (num8 != 993)
													{
														break;
													}
													goto IL_1ab4;
												}
												string[] xText8 = array;
												Return_Value = clsSYS_VAR.SYS_HatchPattern_BetongCotThep;
												clsFunc.Return_Value_from_Array(xText8, ref xIndex, ref Return_Value);
												num9 = 3;
												goto IL_1ab0;
											}
											case 4:
												array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text, new char[1] { dTOB8xT9TBAeF61IMx9K.DwUTAOlWLtI(text2, dTOB8xT9TBAeF61IMx9K.zIhT9wotCpj) }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
												num7 = 2;
												continue;
											case 0:
												clsSYS_VAR.SYS_HatchPattern_BetongLot = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num7 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
												{
													num7 = 1;
												}
												continue;
											case 2:
												xIndex = -1;
												num9 = 13;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
												{
													num9 = 5;
												}
												goto IL_1ab0;
											case 5:
											{
												string[] xText7 = array;
												Return_Value = clsSYS_VAR.SYS_HatchPattern_BetongLot;
												clsFunc.Return_Value_from_Array(xText7, ref xIndex, ref Return_Value);
												num7 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
												{
													num7 = 2;
												}
												continue;
											}
											case 3:
												break;
											case 1:
												goto end_IL_1ab8;
												IL_1ab0:
												num8 = num9;
												goto IL_1ab4;
												IL_1ab4:
												num7 = num8;
												continue;
											}
											clsSYS_VAR.SYS_HatchPattern_BetongCotThep = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
											num7 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
											{
												num7 = 5;
											}
											continue;
											end_IL_1ab8:
											break;
										}
									}
									catch (Exception ex)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex2 = ex;
										int num10 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
										{
											num10 = 1;
										}
										while (true)
										{
											switch (num10)
											{
											default:
												if (num12 != 10)
												{
													if (num12 != 990)
													{
														break;
													}
													goto IL_1c33;
												}
												goto end_IL_1c37;
											case 1:
												clsSYS_VAR.SYS_HatchPattern_BetongCotThep = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB42EE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6);
												num10 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
												{
													num10 = 0;
												}
												continue;
											case 0:
												break;
											case 2:
												{
													OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
													int num11 = 10;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
													{
														num11 = 10;
													}
													num12 = num11;
													goto IL_1c33;
												}
												IL_1c33:
												num10 = num12;
												continue;
											}
											clsSYS_VAR.SYS_HatchPattern_BetongLot = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9430E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060);
											num10 = 2;
											continue;
											end_IL_1c37:
											break;
										}
									}
									break;
								case 12:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 30;
									continue;
								case 19:
								{
									string[] xText6 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2;
									clsFunc.Return_Value_from_Array(xText6, ref xIndex, ref Return_Value);
									num5 = 4;
									goto IL_0166;
								}
								case 14:
								{
									string[] xText5 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach;
									clsFunc.Return_Value_from_Array(xText5, ref xIndex, ref Return_Value);
									num4 = 13;
									continue;
								}
								case 6:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 25;
									continue;
								case 40:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 3;
									continue;
								case 0:
								{
									string[] xText4 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut;
									clsFunc.Return_Value_from_Array(xText4, ref xIndex, ref Return_Value);
									num4 = 2;
									continue;
								}
								case 4:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
									{
										num4 = 32;
									}
									continue;
								case 39:
									clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = h25jtJZb7HgRp05x1wn.BwAZKIeb52(text3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x29972D01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc));
									num4 = 37;
									continue;
								case 24:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 34;
									continue;
								case 36:
									clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num4 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
									{
										num4 = 29;
									}
									continue;
								case 20:
								{
									string[] xText3 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type;
									clsFunc.Return_Value_from_Array(xText3, ref xIndex, ref Return_Value);
									num4 = 24;
									continue;
								}
								case 9:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num4 = 11;
									continue;
								case 41:
								{
									string[] xText2 = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo;
									clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
									num4 = 9;
									continue;
								}
								case 10:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
									num5 = 8;
									goto IL_0166;
								case 2:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 26;
									continue;
								case 30:
								{
									string[] xText = array;
									Return_Value = clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan;
									clsFunc.Return_Value_from_Array(xText, ref xIndex, ref Return_Value);
									num4 = 10;
									continue;
								}
								case 35:
									break;
									IL_016a:
									num4 = num6;
									continue;
									IL_0166:
									num6 = num5;
									goto IL_016a;
								}
								break;
							}
						}
						catch (Exception ex15)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex15, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex16 = ex15;
							int num43 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
							{
								num43 = 1;
							}
							while (true)
							{
								switch (num43)
								{
								default:
									if (num44 == 990)
									{
										num43 = num44;
										continue;
									}
									goto case 2;
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num43 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
									{
										num43 = 0;
									}
									continue;
								case 1:
									KCS_Config_Default();
									num43 = 2;
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 1;
					case 1:
						lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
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
		}
	}

	internal static bool sV6ZBlTQaM8RR0lT1gvI()
	{
		return m7T68jTQsAcrE1rZhMbh == null;
	}

	internal static clsKCS_Config nImCFdTQerTsBxLBJHbU()
	{
		return m7T68jTQsAcrE1rZhMbh;
	}
}
