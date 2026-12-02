using System;
using System.Collections;
using System.IO;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsSTK
{
	public struct STR_Thong_Ke_Info
	{
		public int A_Symbol;

		public string B_Name;

		public int C_Type;

		public int D_SL;

		public decimal E_mo;

		public decimal F_size1;

		public decimal G_size2;

		public decimal H_size3;

		public decimal I_size4;

		public int J_L;

		private static object xY6sreTW7GEhpIc957cr;

		public STR_Thong_Ke_Info(string xText)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
			{
				num = 10;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 10)
					{
						if (num2 != 990)
						{
							break;
						}
						goto IL_0015;
					}
					return;
				case 0:
				{
					Set_from_String(xText);
					int num3 = 10;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
					{
						num3 = 4;
					}
					num2 = num3;
					goto IL_0015;
				}
				case 1:
					this = default;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
					{
						num = 6;
					}
					continue;
				case 2:
					break;
					IL_0015:
					num = num2;
					continue;
				}
				Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
				num = 1;
			}
		}

		public int Get_CK_Start_ID(int Header_ID)
		{
			int num = 2;
			int result = default;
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
						case 0:
							result = checked(Header_ID + 1);
							num3 = 3;
							break;
						case 3:
						case 4:
						case 6:
							return result;
						case 1:
							if (!flag)
							{
								goto end_IL_0010;
							}
							goto case 0;
						case 5:
							result = 0;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 10;
							}
							break;
						case 2:
							flag = Header_ID < TK_Num;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 13;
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
				num = 13;
			}
		}

		public int Get_CK_End_ID(int Header_ID)
		{
			int num = 4;
			checked
			{
				int num4 = default;
				int result = default;
				bool flag = default;
				int num6 = default;
				int num5 = default;
				int tK_Num = default;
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
								if (num2 != 23)
								{
									if (num2 == 1004)
									{
										goto end_IL_0014;
									}
									goto case 3;
								}
								num4 = Header_ID + 1;
								num = 6;
								break;
							case 10:
							case 14:
								return result;
							case 11:
							case 13:
								flag = TK_List[num6].A_Symbol == 1;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
								{
									num3 = 13;
								}
								continue;
							case 1:
								if (flag)
								{
									num3 = 2;
									continue;
								}
								goto case 15;
							case 15:
								num6++;
								num3 = 16;
								continue;
							case 2:
								num5 = num6 - 1;
								num = 7;
								break;
							case 4:
								num5 = 0;
								num = 23;
								break;
							case 0:
							case 16:
								if (num6 <= tK_Num)
								{
									num3 = 13;
									continue;
								}
								goto case 3;
							case 3:
							case 7:
								flag2 = num5 == 0;
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
								{
									num3 = 9;
								}
								continue;
							case 12:
								num6 = num4;
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
								{
									num3 = 4;
								}
								continue;
							case 5:
								num5 = TK_Num;
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
								{
									num3 = 8;
								}
								continue;
							case 9:
								if (flag2)
								{
									num3 = 5;
									continue;
								}
								goto case 8;
							case 6:
								tK_Num = TK_Num;
								num3 = 22;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
								{
									num3 = 12;
								}
								continue;
							case 8:
								result = num5;
								num3 = 14;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
								{
									num3 = 17;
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

		public string Get_to_String()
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
							if (num2 != 18)
							{
								if (num2 == 999)
								{
									goto end_IL_0014;
								}
								goto case 5;
							}
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855A476 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(I_size4, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num = 5;
							break;
						case 4:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79532F11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(G_size2, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 6;
							continue;
						case 1:
						case 8:
							return result;
						case 11:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31327AC3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(F_size1, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num = 4;
							break;
						case 3:
							text = HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(A_Symbol, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp);
							num3 = 2;
							continue;
						case 9:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5961C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(D_SL, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26AB8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(E_mo, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 11;
							continue;
						case 10:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540E47F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(C_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 9;
							continue;
						case 6:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1553026963 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(H_size3, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num = 18;
							break;
						case 7:
							result = text;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 8;
							}
							continue;
						case 2:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -960080082 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), B_Name, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 10;
							}
							continue;
						case 5:
							text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB9296 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(J_L, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 14;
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

		public void Set_from_String(string xText)
		{
			int num = 3;
			int xIndex = default;
			string[] array = default;
			int num6 = default;
			ref decimal reference2 = default;
			ref string reference3 = default;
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
						case 2:
							xIndex = -1;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							try
							{
								string[] xText2 = array;
								ref int a_Symbol = ref A_Symbol;
								ref int reference = ref a_Symbol;
								object Return_Value = a_Symbol;
								clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
								int num4 = 11;
								while (true)
								{
									int num5;
									switch (num4)
									{
									default:
										switch (num6)
										{
										case 1006:
											break;
										default:
											return;
										case 26:
											reference = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
											num4 = 13;
											goto end_IL_0098;
										}
										goto IL_0094;
									case 3:
										reference2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
										num4 = 16;
										break;
									case 4:
									{
										string[] xText10 = array;
										ref decimal i_size = ref I_size4;
										reference2 = ref i_size;
										Return_Value = i_size;
										clsFunc.Return_Value_from_Array(xText10, ref xIndex, ref Return_Value);
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
										{
											num4 = 8;
										}
										break;
									}
									case 6:
									{
										string[] xText5 = array;
										ref int d_SL = ref D_SL;
										reference = ref d_SL;
										Return_Value = d_SL;
										clsFunc.Return_Value_from_Array(xText5, ref xIndex, ref Return_Value);
										num4 = 26;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
										{
											num4 = 0;
										}
										break;
									}
									case 2:
									{
										string[] xText4 = array;
										ref decimal f_size = ref F_size1;
										reference2 = ref f_size;
										Return_Value = f_size;
										clsFunc.Return_Value_from_Array(xText4, ref xIndex, ref Return_Value);
										num4 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
										{
											num4 = 3;
										}
										break;
									}
									case 17:
									{
										string[] xText11 = array;
										ref string b_Name = ref B_Name;
										reference3 = ref b_Name;
										Return_Value = b_Name;
										clsFunc.Return_Value_from_Array(xText11, ref xIndex, ref Return_Value);
										num4 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
										{
											num4 = 5;
										}
										break;
									}
									case 12:
										reference2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
										num4 = 18;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
										{
											num4 = 6;
										}
										break;
									case 15:
									{
										string[] xText9 = array;
										ref int c_Type = ref C_Type;
										reference = ref c_Type;
										Return_Value = c_Type;
										clsFunc.Return_Value_from_Array(xText9, ref xIndex, ref Return_Value);
										num4 = 14;
										break;
									}
									case 11:
										reference = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
										num4 = 17;
										break;
									case 18:
									{
										string[] xText8 = array;
										ref decimal h_size = ref H_size3;
										reference2 = ref h_size;
										Return_Value = h_size;
										clsFunc.Return_Value_from_Array(xText8, ref xIndex, ref Return_Value);
										num4 = 10;
										break;
									}
									case 0:
										reference = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
										num4 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
										{
											num4 = 1;
										}
										break;
									case 1:
									{
										string[] xText7 = array;
										ref decimal e_mo = ref E_mo;
										reference2 = ref e_mo;
										Return_Value = e_mo;
										clsFunc.Return_Value_from_Array(xText7, ref xIndex, ref Return_Value);
										num5 = 7;
										goto IL_0090;
									}
									case 9:
									{
										string[] xText6 = array;
										ref int j_L = ref J_L;
										reference = ref j_L;
										Return_Value = j_L;
										clsFunc.Return_Value_from_Array(xText6, ref xIndex, ref Return_Value);
										num5 = 26;
										goto IL_0090;
									}
									case 8:
										reference2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
										num4 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
										{
											num4 = 20;
										}
										break;
									case 10:
										reference2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
										num4 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
										{
											num4 = 4;
										}
										break;
									case 14:
										reference = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(Return_Value, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
										{
											num4 = 15;
										}
										break;
									case 7:
										reference2 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Return_Value, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
										num4 = 2;
										break;
									case 5:
										reference3 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(Return_Value, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num5 = 15;
										goto IL_0090;
									case 16:
									{
										string[] xText3 = array;
										ref decimal g_size = ref G_size2;
										reference2 = ref g_size;
										Return_Value = g_size;
										clsFunc.Return_Value_from_Array(xText3, ref xIndex, ref Return_Value);
										num5 = 12;
										goto IL_0090;
									}
									case 13:
										return;
										IL_0090:
										num6 = num5;
										goto IL_0094;
										IL_0094:
										num4 = num6;
										break;
										end_IL_0098:
										break;
									}
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num7 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num7 = 1;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											break;
										}
										return;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num7 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
										{
											num7 = 0;
										}
										break;
									case 0:
										return;
									}
								}
							}
						case 3:
							goto end_IL_0010;
						case 1:
							return;
						}
						break;
					}
					if (num2 != 991)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
				}
				array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(xText, new char[1] { '$' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
				num = 2;
			}
		}

		static STR_Thong_Ke_Info()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool mlnhJeTWy3KZHdTtFRjQ()
		{
			return xY6sreTW7GEhpIc957cr == null;
		}

		internal static object tmhZEWTWi61DZM6N9uuO()
		{
			return xY6sreTW7GEhpIc957cr;
		}
	}

	public class cSTR_SteelLib
	{
		internal static cSTR_SteelLib TT39YtTWrBXqAVnBxK9T;

		public int id
		{
			get;
			[CompilerGenerated]
			set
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
						field = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string label
		{
			get;
			[CompilerGenerated]
			set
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
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num2 = 3;
						}
					}
				}
			}
		}

		public int type_id
		{
			get;
			[CompilerGenerated]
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
						case 0:
							return;
						case 1:
							field = value;
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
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
		}

		public decimal mo
		{
			get;
			[CompilerGenerated]
			set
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
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public decimal size1
		{
			get;
			[CompilerGenerated]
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
						case 0:
							return;
						case 1:
							field = value;
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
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
		}

		public decimal size2
		{
			get;
			[CompilerGenerated]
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
						case 0:
							return;
						case 1:
							field = value;
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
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
		}

		public decimal size3
		{
			get;
			[CompilerGenerated]
			set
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
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public decimal size4
		{
			get;
			[CompilerGenerated]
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
						case 0:
							return;
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num2 = 4;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public cSTR_SteelLib()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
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

		static cSTR_SteelLib()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool UmT3t9TWk44eQS9ZF4sK()
		{
			return TT39YtTWrBXqAVnBxK9T == null;
		}

		internal static cSTR_SteelLib qlPg0CTW3AW9qdrpbyA7()
		{
			return TT39YtTWrBXqAVnBxK9T;
		}
	}

	public static string SYS_FileName;

	public static string SYS_File_STK_Export;

	public static string SYS_File_STK_Export_2;

	public static string SYS_File_STK_UserDefine;

	public static clsKCS_Database Data_SteelLib;

	public static STR_Thong_Ke_Info[] TK_List;

	public static int TK_Num;

	public static STR_Thong_Ke_Info[] TK_Hidden_List;

	public static int TK_Hidden_Num;

	public static int SYS_TK_Type;

	public static ArrayList SYS_Data_Array;

	public const int SYS_ID_TK_SYMBOL_CK = 1;

	public const int SYS_ID_TK_SYMBOL_TK = 2;

	public const int SYS_ID_TYPE_01_GOC_DEU_CANH = 1;

	public const int SYS_ID_TYPE_02_GOC_KHONG_DEU_CANH = 2;

	public const int SYS_ID_TYPE_03_CHU_I = 3;

	public const int SYS_ID_TYPE_04_CHU_H = 4;

	public const int SYS_ID_TYPE_05_CHU_C = 5;

	public const int SYS_ID_TYPE_06_CHU_C_CANH_SONG_SONG = 6;

	public const int SYS_ID_TYPE_07_HOP = 7;

	public const int SYS_ID_TYPE_08_XA_GO_C = 8;

	public const int SYS_ID_TYPE_09_XA_GO_Z = 9;

	public const int SYS_ID_TYPE_10_THEP_ONG = 10;

	public const int SYS_ID_TYPE_11_THEP_TO_HOP = 11;

	public const int SYS_ID_TYPE_12_THEP_BAN = 12;

	public const int SYS_ID_TYPE_13_BULONG = 13;

	public const int SYS_ID_TYPE_98_DIEN_TICH_VA_CHIEU_DAY = 98;

	public const int SYS_ID_TYPE_99_USER_DEFINE = 99;

	public const int SYS_ID_TYPE_91_USER_DEFINE2 = 91;

	internal static clsSTK vm6Y8JTQ2E9qQJA0J0So;

	static clsSTK()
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						SYS_File_STK_Export = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAF8D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 8;
						continue;
					case 1:
						TK_List = new STR_Thong_Ke_Info[10001];
						num3 = 3;
						continue;
					case 7:
						TK_Hidden_List = new STR_Thong_Ke_Info[1001];
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 15;
						}
						continue;
					case 10:
						Data_SteelLib = new clsKCS_Database(kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(cSTR_SteelLib).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln));
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						SYS_File_STK_UserDefine = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(Helper_Func.Return_App_Path(), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAB26D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 10;
						}
						continue;
					case 8:
						SYS_File_STK_Export_2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F32F53 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						return;
					case 2:
						break;
					case 9:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 4;
						continue;
					case 0:
						SYS_Data_Array = new ArrayList();
						num3 = 6;
						continue;
					case 3:
						TK_Num = 0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
						{
							num3 = 7;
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
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 17;
		}
	}

	public clsSTK()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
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

	public static void STK_Add_Element(string xlabel, int Quantity)
	{
		int num = 1;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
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
					sTR_Thong_Ke_Info = bgi1nhNpRH(xlabel, Quantity);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_Data_Array, sTR_Thong_Ke_Info.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
					{
						num2 = 6;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	public static void STK_Add_Plate_L1_L2_T(string xlabel, int Quantity, decimal L1, decimal L2, decimal T)
	{
		int num = 1;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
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
				case 0:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_Data_Array, sTR_Thong_Ke_Info.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
					{
						num2 = 4;
					}
					continue;
				case 1:
					break;
				}
				goto IL_006f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_006f;
				IL_006f:
				sTR_Thong_Ke_Info = K3910F3Q6j(xlabel, Quantity, 12, L1, L2, T, 0m, 0, 0m);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static void STK_Add_Plate_A_T(string xlabel, int Quantity, decimal A, int T)
	{
		int num = 2;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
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
					sTR_Thong_Ke_Info = K3910F3Q6j(xlabel, Quantity, 98, A, new decimal(T), 0m, 0m, 0, 0m);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
					return;
				case 1:
					break;
				}
				goto IL_007b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_007b;
				IL_007b:
				AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_Data_Array, sTR_Thong_Ke_Info.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static void STK_Add_Bolt(string xlabel, int Quantity, decimal Fi, int L)
	{
		int num = 2;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					sTR_Thong_Ke_Info = K3910F3Q6j(xlabel, Quantity, 13, Fi, 0m, 0m, 0m, L, 0m);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_Data_Array, sTR_Thong_Ke_Info.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
					{
						num2 = 5;
					}
					continue;
				case 0:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	public static void STK_Add_Purlin_C(string xlabel, int quantity, decimal H, decimal B, decimal H1, decimal t, int L)
	{
		int num = 2;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
		decimal num4 = default;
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						return;
					case 1:
						sTR_Thong_Ke_Info = K3910F3Q6j(xlabel, quantity, 8, H, B, H1, t, L, num4);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						num4 = new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(H, bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(2m, B, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), H1, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), t, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) * 0.001 * 7.85);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 1;
						}
						continue;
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
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_Data_Array, sTR_Thong_Ke_Info.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
			{
				num = 9;
			}
		}
	}

	public static void STK_Add_Purlin_Z(string xlabel, int quantity, decimal H, decimal B1, decimal B, decimal H1, decimal t, int L)
	{
		int num = 1;
		decimal num4 = default;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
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
					case 1:
						num4 = new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(H, B1, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), B, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), H1, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), t, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) * 0.001 * 7.85);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						goto end_IL_0010;
					case 2:
						return;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_Data_Array, sTR_Thong_Ke_Info.Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			sTR_Thong_Ke_Info = K3910F3Q6j(xlabel, quantity, 9, H, B1, H1, t, L, num4);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
			{
				num = 9;
			}
		}
	}

	private static STR_Thong_Ke_Info bgi1nhNpRH(object P_0, int P_1)
	{
		int num = 3;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
		STR_Thong_Ke_Info result = default;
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
						goto case 1;
					case 3:
						sTR_Thong_Ke_Info.A_Symbol = 1;
						num = 2;
						break;
					case 1:
						return result;
					case 0:
						sTR_Thong_Ke_Info.D_SL = P_1;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						sTR_Thong_Ke_Info.B_Name = (string)P_0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						result = sTR_Thong_Ke_Info;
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

	private static STR_Thong_Ke_Info K3910F3Q6j(object P_0, int P_1, int P_2, decimal P_3, decimal P_4, decimal P_5, decimal P_6, int P_7, decimal P_8)
	{
		int num = 6;
		STR_Thong_Ke_Info sTR_Thong_Ke_Info = default;
		STR_Thong_Ke_Info result = default;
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
							goto case 8;
						}
						sTR_Thong_Ke_Info.G_size2 = P_4;
						num3 = 9;
						continue;
					case 10:
						break;
					case 1:
						sTR_Thong_Ke_Info.I_size4 = P_6;
						num3 = 7;
						continue;
					case 11:
						sTR_Thong_Ke_Info.E_mo = P_8;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
						{
							num3 = 10;
						}
						continue;
					case 8:
						sTR_Thong_Ke_Info.D_SL = P_1;
						num3 = 11;
						continue;
					case 5:
						sTR_Thong_Ke_Info.B_Name = (string)P_0;
						num3 = 3;
						continue;
					case 3:
						sTR_Thong_Ke_Info.C_Type = P_2;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 8;
						}
						continue;
					case 9:
						sTR_Thong_Ke_Info.H_size3 = P_5;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						result = sTR_Thong_Ke_Info;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
						sTR_Thong_Ke_Info.J_L = P_7;
						num3 = 2;
						continue;
					case 0:
					case 4:
						return result;
					case 6:
						sTR_Thong_Ke_Info.A_Symbol = 2;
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
			sTR_Thong_Ke_Info.F_size1 = P_3;
			num = 18;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
			{
				num = 8;
			}
		}
	}

	public static void STK_NewFile()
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
					SYS_Data_Array = new ArrayList();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
					{
						num2 = 4;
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

	public static void STK_ExportFile()
	{
		int num = 2;
		bool flag2 = default;
		string sYS_File_STK_Export_ = default;
		StreamWriter streamWriter = default;
		int num9 = default;
		int num11 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		string text = default;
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
							goto case 3;
						}
						if (flag2)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 5;
					case 1:
						break;
					case 0:
						return;
					case 2:
						sYS_File_STK_Export_ = SYS_File_STK_Export_2;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
						streamWriter = new StreamWriter(sYS_File_STK_Export_, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 4;
						continue;
					case 6:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(sYS_File_STK_Export_, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num8 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num8 = 0;
							}
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 988)
									{
										num8 = num9;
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
							int num10 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num10 = 3;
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
								num10 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
								{
									num10 = 0;
								}
							}
						}
						goto case 5;
					case 4:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_Data_Array, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
							{
								num4 = 7;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_0255;
										}
										goto case 4;
									}
									goto end_IL_0259;
								case 0:
								case 3:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num4 = 1;
									}
									continue;
								case 4:
									LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num4 = 5;
									}
									continue;
								case 2:
									break;
								case 1:
									{
										if (flag)
										{
											break;
										}
										num5 = 12;
										goto IL_0255;
									}
									IL_0255:
									num4 = num5;
									continue;
								}
								text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
								num4 = 4;
								continue;
								end_IL_0259:
								break;
							}
						}
						finally
						{
							int num6;
							if (!(enumerator is IDisposable))
							{
								num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
								{
									num6 = 7;
								}
								goto IL_0373;
							}
							goto IL_0397;
							IL_0373:
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										goto IL_036f;
									}
									break;
								case 2:
									break;
								case 1:
									goto end_IL_0373;
								case 0:
									goto end_IL_0373;
								}
								goto IL_0397;
								IL_036f:
								num6 = num7;
								continue;
								end_IL_0373:
								break;
							}
							goto end_IL_0336;
							IL_0397:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num6 = 0;
							}
							goto IL_0373;
							end_IL_0336:;
						}
						goto case 3;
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
			flag2 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(sYS_File_STK_Export_, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
			{
				num = 13;
			}
		}
	}

	public static void STK_Save_SteelLib()
	{
		int num = 1;
		ArrayList arrayList = default;
		string file_name = default;
		IEnumerator enumerator = default;
		int num5 = default;
		cSTR_SteelLib xvalue = default;
		bool flag = default;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						arrayList = new ArrayList();
						num3 = 3;
						continue;
					case 2:
						Helper_File.Save_File_Ex(file_name, arrayList);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 3:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(Data_SteelLib.Select_All(), MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_00f4;
										}
										goto case 4;
									}
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, clsKCS_DATA_Tag_v2.DataTag_Class_to_DataTagObject(xvalue).Get_to_String(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 2;
									continue;
								case 1:
									xvalue = (cSTR_SteelLib)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num5 = 12;
									goto IL_00f4;
								case 4:
									if (!flag)
									{
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 1;
								case 0:
								case 2:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 4;
									continue;
								case 3:
									break;
									IL_00f4:
									num4 = num5;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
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
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
										{
											num6 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 2;
					case 0:
						return;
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
			file_name = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E0643 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
			{
				num = 10;
			}
		}
	}

	public static void STK_Load_SteelLib()
	{
		int num = 4;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num5 = default;
		cSTR_SteelLib xvalue = default;
		bool flag2 = default;
		string xText = default;
		int num7 = default;
		string file_name = default;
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
							goto case 0;
						}
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
							{
								num4 = 2;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 13)
									{
										if (num5 == 993)
										{
											goto IL_0096;
										}
										goto case 1;
									}
									Data_SteelLib.Add_Row(xvalue);
									num4 = 4;
									break;
								case 2:
								case 4:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
									{
										num4 = 2;
									}
									break;
								case 5:
									xText = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
									{
										num4 = 8;
									}
									break;
								case 0:
									xvalue = (cSTR_SteelLib)clsKCS_DATA_Tag_v2.DataTag_String_to_Class<cSTR_SteelLib>(xText);
									num5 = 13;
									goto IL_0096;
								case 1:
									if (!flag2)
									{
										num4 = 3;
										break;
									}
									goto case 5;
								case 3:
									return;
									IL_0096:
									num4 = num5;
									break;
								}
							}
						}
						finally
						{
							int num6;
							if (!(enumerator is IDisposable))
							{
								num6 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
								{
									num6 = 1;
								}
								goto IL_01ce;
							}
							goto IL_0216;
							IL_01ce:
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										goto IL_01ca;
									}
									break;
								case 1:
									goto end_IL_01ce;
								case 0:
									break;
								case 2:
									goto end_IL_01ce;
								}
								goto IL_0216;
								IL_01ca:
								num6 = num7;
								continue;
								end_IL_01ce:
								break;
							}
							goto end_IL_0191;
							IL_0216:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 2;
							goto IL_01ce;
							end_IL_0191:;
						}
					case 4:
						file_name = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137B4E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num3 = 3;
						continue;
					case 3:
						arrayList = Helper_File.Load_File_Ex(file_name);
						num3 = 2;
						continue;
					case 5:
						break;
					case 6:
						if (flag)
						{
							num3 = 7;
							continue;
						}
						break;
					case 2:
						flag = arrayList == null;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 6;
						}
						continue;
					case 1:
						return;
					case 7:
						return;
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
			Data_SteelLib.Clear();
			num = 14;
		}
	}

	internal static bool AbFUphTQKEqoUemcIE6R()
	{
		return vm6Y8JTQ2E9qQJA0J0So == null;
	}

	internal static clsSTK H193gjTQpGWwLhAoYaM4()
	{
		return vm6Y8JTQ2E9qQJA0J0So;
	}
}
