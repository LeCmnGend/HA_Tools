using System;
using System.Collections;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using TJ3w20Y2vpZg8TN1Bxs;
using kcs_common;
using r8GWGQR0OlAtNLrSpdV;

namespace kcs_assistant;

[StandardModule]
public sealed class Helper_KCSConfig
{
	private static Helper_KCSConfig PRhDpJwmOcpK2uaQbHU7;

	public static void File_Save_KCS_Config()
	{
		int num = 5;
		bool flag = default;
		StreamWriter streamWriter = default;
		string text = default;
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
						goto IL_0096;
					case 0:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto IL_0096;
					case 6:
						return;
					case 1:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 6;
						}
						continue;
					case 4:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 1;
						continue;
					case 5:
						text = WUuR2gUOrO();
						num3 = 4;
						continue;
					case 3:
						break;
						IL_0096:
						streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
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
			while (num2 == 994);
			Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
			{
				num = 10;
			}
		}
	}

	public static void File_Load_KCS_Config()
	{
		int num = 2;
		StreamReader streamReader = default;
		bool flag = default;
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
							goto case 0;
						}
						QXrRpVe3V0();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
						{
							num3 = 7;
						}
						continue;
					case 3:
						return;
					case 2:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						return;
					case 0:
						try
						{
							string text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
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
									goto end_IL_012e;
								}
								nkRRKUcK4k(text);
								num4 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num4 = 6;
								}
								continue;
								end_IL_012e:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num6 = 2;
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
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num6 = 7;
									}
									continue;
								case 2:
									QXrRpVe3V0();
									num6 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
									{
										num6 = 1;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						break;
					case 1:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 5;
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
			num = 13;
		}
	}

	private static string olFRiho3uD()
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
						if (num2 != 40)
						{
							if (num2 == 1021)
							{
								goto end_IL_0014;
							}
							goto case 20;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F9EB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BCFA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 32;
						}
						continue;
					case 30:
						result = SbUH7ZYbhyMEyhp4ubP.arNYKiiFKw(arrayList);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 15;
						}
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465AF9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953ACF3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 10;
						}
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165DB62B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 7;
						}
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE209EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801928 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 40;
						break;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -844431642 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 31;
						}
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F2A0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0607A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 21;
						}
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x795353BD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -2049845680 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 6;
						break;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448024E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 37;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 22;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6CCA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9BA2A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 23;
						}
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1248 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F05C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 4;
						}
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F71E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B0796 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						continue;
					case 15:
					case 25:
						return result;
					case 3:
						arrayList = new ArrayList();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 20;
						}
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4F9B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), HfA5nYRnf2B4fxR2Wl4.kCTRDP5OuS(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15409E83 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566))), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 7;
						break;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21945FFD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE09EA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 7;
						}
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6955B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 11;
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B945BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0C457 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 26;
						}
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B3699 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E3965 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9B1C0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 21;
						}
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AAB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x5278A404 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 1;
						}
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B24DF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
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

	private static void tkkRr5HHmD(object P_0)
	{
		int num = 2;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		string data_tag = default;
		uint num7 = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		bool flag2 = default;
		int num9 = default;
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
							goto case 1;
						}
						return;
					case 1:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 124;
							while (true)
							{
								IL_0075:
								int num5 = num4;
								while (true)
								{
									IL_0079:
									int num6 = num5;
									while (true)
									{
										clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
										switch (num6)
										{
										default:
											if (num5 != 239)
											{
												if (num5 == 1219)
												{
													goto IL_0079;
												}
												goto case 131;
											}
											goto case 0;
										case 204:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171ECC4D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 212;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
												{
													num6 = 21;
												}
												continue;
											}
											goto case 0;
										case 56:
										case 102:
											if (num7 != 3571724998u)
											{
												num6 = 7;
												continue;
											}
											goto case 10;
										case 64:
											clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = Helper_String.KCS_StringToInteger(data_value);
											num6 = 203;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
											{
												num6 = 79;
											}
											continue;
										case 166:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 215;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
											{
												num6 = 214;
											}
											continue;
										case 73:
											sTR_DATA_TAG2 = default;
											num6 = 27;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
											{
												num6 = 214;
											}
											continue;
										case 199:
											if (num7 != 4128853848u)
											{
												num6 = 116;
												continue;
											}
											goto case 164;
										case 201:
											clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 214;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
											{
												num6 = 49;
											}
											continue;
										case 128:
										case 218:
											clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 155;
											continue;
										case 33:
											num7 = _003CPrivateImplementationDetails_003E_007B269DE8D8_002D0693_002D9652_002D960D_002D12B763D015C1_007D.ComputeStringHash(data_tag);
											num6 = 157;
											continue;
										case 17:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31320789 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 99;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
												{
													num6 = 80;
												}
												continue;
											}
											goto case 0;
										case 194:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 81;
											continue;
										case 15:
											if (num7 != 3848156729u)
											{
												num6 = 149;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
												{
													num6 = 12;
												}
												continue;
											}
											goto case 174;
										case 18:
										case 219:
											clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 115;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
											{
												num6 = 142;
											}
											continue;
										case 41:
										case 211:
											if (num7 <= 507962101)
											{
												num6 = 198;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
												{
													num6 = 63;
												}
												continue;
											}
											goto case 59;
										case 141:
											data_tag = sTR_DATA_TAG3.data_tag;
											num6 = 33;
											continue;
										case 152:
											clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num4 = 45;
											break;
										case 106:
										case 196:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 57;
											continue;
										case 69:
										case 153:
											clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 76;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
											{
												num6 = 218;
											}
											continue;
										case 39:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C834D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 119;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
												{
													num6 = 91;
												}
												continue;
											}
											goto case 47;
										case 24:
										case 149:
											if (num7 != 3918033043u)
											{
												num4 = 159;
												break;
											}
											goto case 25;
										case 157:
											if (num7 > 2226663794u)
											{
												num6 = 147;
												continue;
											}
											goto case 121;
										case 150:
										case 179:
											if (num7 != 4274230581u)
											{
												num6 = 223;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
												{
													num6 = 183;
												}
												continue;
											}
											goto case 96;
										case 98:
										case 154:
											clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = data_value;
											num6 = 126;
											continue;
										case 100:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36C77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 154;
												continue;
											}
											goto case 0;
										case 63:
											if (num7 != 495837944)
											{
												num6 = 130;
												continue;
											}
											goto case 134;
										case 29:
										case 222:
											if (num7 != 250965205)
											{
												num6 = 170;
												continue;
											}
											goto case 92;
										case 51:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x688813E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 179;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
												{
													num6 = 69;
												}
												continue;
											}
											goto case 0;
										case 206:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46A7AD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 200;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
												{
													num6 = 209;
												}
												continue;
											}
											goto case 0;
										case 121:
											if (num7 <= 1210985884)
											{
												num6 = 183;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
												{
													num6 = 39;
												}
												continue;
											}
											goto case 198;
										case 127:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4E60 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 185;
												continue;
											}
											goto case 0;
										case 110:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720431A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num6 = 62;
											continue;
										case 173:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A2E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num4 = 128;
											break;
										case 212:
										case 228:
											clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 171;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
											{
												num6 = 88;
											}
											continue;
										case 185:
										case 191:
											clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 120;
											continue;
										case 134:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DD046 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 105;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
												{
													num6 = 134;
												}
												continue;
											}
											goto case 86;
										case 129:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B3549 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 146;
												continue;
											}
											goto case 0;
										case 21:
										case 146:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 70;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
											{
												num6 = 90;
											}
											continue;
										case 72:
										case 215:
											if (num7 != 1488217776)
											{
												num6 = 136;
												continue;
											}
											goto case 34;
										case 30:
										case 195:
											if (num7 > 4084618138u)
											{
												num6 = 93;
												continue;
											}
											goto case 8;
										case 96:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6EED0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 22;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
												{
													num6 = 67;
												}
												continue;
											}
											goto case 64;
										case 231:
											data_value = sTR_DATA_TAG3.data_value;
											num6 = 141;
											continue;
										case 36:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BC60 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num6 = 9;
											continue;
										case 101:
										case 116:
											if (num7 != 4131618605u)
											{
												num6 = 193;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
												{
													num6 = 136;
												}
												continue;
											}
											goto case 38;
										case 131:
										case 175:
											if (num7 != 4084618138u)
											{
												num6 = 188;
												continue;
											}
											goto case 132;
										case 11:
											if (num7 != 3973734394u)
											{
												num6 = 167;
												continue;
											}
											goto case 129;
										case 130:
										case 158:
											if (num7 != 507962101)
											{
												num4 = 40;
												break;
											}
											goto case 22;
										case 162:
											if (num7 <= 1488217776)
											{
												num6 = 24;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
												{
													num6 = 60;
												}
												continue;
											}
											goto case 50;
										case 83:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79535591 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 90;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
												{
													num6 = 142;
												}
												continue;
											}
											goto case 217;
										case 60:
											if (num7 != 1408221834)
											{
												num4 = 72;
												break;
											}
											goto case 83;
										case 32:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165DB6E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 13;
												continue;
											}
											goto case 58;
										case 71:
										case 227:
											clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
											num6 = 216;
											continue;
										case 82:
										case 167:
											if (num7 != 3981646622u)
											{
												num4 = 239;
												break;
											}
											goto case 110;
										case 180:
											if (num7 > 3015179753u)
											{
												num6 = 68;
												continue;
											}
											goto case 23;
										case 220:
											if (num7 <= 1917027698)
											{
												num6 = 12;
												continue;
											}
											goto case 205;
										case 202:
											if (num7 != 3628602321u)
											{
												num6 = 182;
												continue;
											}
											goto case 204;
										case 144:
										{
											object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											if (obj == null)
											{
												num6 = 73;
												continue;
											}
											sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
											goto IL_204d;
										}
										case 8:
											if (num7 > 3981646622u)
											{
												num6 = 113;
												continue;
											}
											goto case 11;
										case 118:
											clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 6;
											continue;
										case 25:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA5379 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 80;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
												{
													num6 = 140;
												}
												continue;
											}
											goto case 201;
										case 0:
										case 2:
										case 3:
										case 5:
										case 6:
										case 7:
										case 13:
										case 14:
										case 16:
										case 26:
										case 28:
										case 31:
										case 35:
										case 37:
										case 40:
										case 43:
										case 45:
										case 46:
										case 49:
										case 53:
										case 54:
										case 55:
										case 57:
										case 66:
										case 67:
										case 70:
										case 74:
										case 76:
										case 78:
										case 79:
										case 80:
										case 81:
										case 84:
										case 88:
										case 90:
										case 91:
										case 95:
										case 97:
										case 103:
										case 104:
										case 105:
										case 107:
										case 111:
										case 114:
										case 115:
										case 120:
										case 122:
										case 124:
										case 125:
										case 126:
										case 133:
										case 136:
										case 138:
										case 140:
										case 142:
										case 145:
										case 151:
										case 155:
										case 156:
										case 159:
										case 160:
										case 161:
										case 169:
										case 171:
										case 176:
										case 181:
										case 186:
										case 187:
										case 188:
										case 189:
										case 193:
										case 197:
										case 203:
										case 207:
										case 208:
										case 214:
										case 216:
										case 223:
											flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num6 = 52;
											continue;
										case 44:
										case 190:
											if (num7 != 1917027698)
											{
												num6 = 35;
												continue;
											}
											goto case 17;
										case 1:
											clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 99;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
											{
												num6 = 138;
											}
											continue;
										case 132:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E3A67 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num6 = 106;
											continue;
										case 183:
											if (num7 > 459820497)
											{
												num6 = 211;
												continue;
											}
											goto case 200;
										case 205:
											if (num7 != 2161423890u)
											{
												num6 = 87;
												continue;
											}
											goto case 143;
										case 94:
										case 182:
											if (num7 != 3641832461u)
											{
												num6 = 169;
												continue;
											}
											goto case 127;
										case 109:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 125;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
											{
												num6 = 60;
											}
											continue;
										case 4:
										case 209:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 39;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
											{
												num6 = 80;
											}
											continue;
										case 148:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31370D0A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 46;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
												{
													num6 = 19;
												}
												continue;
											}
											goto case 109;
										case 48:
										case 62:
											clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = data_value;
											num6 = 122;
											continue;
										case 85:
										case 172:
											if (num7 != 1699924795)
											{
												num6 = 57;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
												{
													num6 = 53;
												}
												continue;
											}
											goto case 148;
										case 38:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAD1B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num4 = 18;
											break;
										case 68:
										case 225:
											if (num7 != 3209024052u)
											{
												num6 = 56;
												continue;
											}
											goto case 165;
										case 164:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010B76 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 111;
												continue;
											}
											goto case 118;
										case 20:
										case 112:
											clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD = Helper_String.KCS_StringToBoolean(data_value);
											num6 = 161;
											continue;
										case 50:
											if (num7 != 1603194788)
											{
												num6 = 238;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
												{
													num6 = 85;
												}
												continue;
											}
											goto case 119;
										case 93:
										case 139:
											if (num7 > 4131618605u)
											{
												num6 = 224;
												continue;
											}
											goto case 199;
										case 42:
										case 213:
											if (num7 != 1210985884)
											{
												num6 = 37;
												continue;
											}
											goto case 206;
										case 217:
											clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 208;
											continue;
										case 9:
										case 108:
											clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 133;
											continue;
										case 23:
											if (num7 != 2511802894u)
											{
												num6 = 184;
												continue;
											}
											goto case 173;
										case 22:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E3A0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 189;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
												{
													num6 = 170;
												}
												continue;
											}
											goto case 19;
										case 58:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 84;
											continue;
										case 200:
											if (num7 != 234860177)
											{
												num6 = 29;
												continue;
											}
											goto case 39;
										case 10:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720434A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 66;
												continue;
											}
											goto case 178;
										case 19:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
											{
												num6 = 5;
											}
											continue;
										case 178:
											clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = data_value;
											num6 = 103;
											continue;
										case 61:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBEC7C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 176;
												continue;
											}
											goto case 194;
										case 92:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7746A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num6 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
											{
												num6 = 89;
											}
											continue;
										case 165:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21196C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 173;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
												{
													num6 = 115;
												}
												continue;
											}
											goto case 163;
										case 59:
											if (num7 != 1019714528)
											{
												num6 = 213;
												continue;
											}
											goto case 32;
										case 147:
										case 229:
											if (num7 > 3918033043u)
											{
												num6 = 195;
												continue;
											}
											goto case 75;
										case 210:
										case 230:
											if (num7 <= 3641832461u)
											{
												num6 = 202;
												continue;
											}
											goto case 15;
										case 75:
											if (num7 > 3571724998u)
											{
												num6 = 210;
												continue;
											}
											goto case 180;
										case 52:
											if (!flag2)
											{
												num6 = 177;
												continue;
											}
											goto case 144;
										case 99:
										case 168:
											clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 14;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
											{
												num6 = 26;
											}
											continue;
										case 89:
										case 226:
											clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = HfA5nYRnf2B4fxR2Wl4.PmGRcrLBkZ(data_value, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2116C6B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
											num6 = 26;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
											{
												num6 = 138;
											}
											continue;
										case 113:
										case 192:
											if (num7 != 4067840519u)
											{
												num6 = 175;
												continue;
											}
											goto case 135;
										case 163:
											clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 88;
											continue;
										case 123:
										case 170:
											if (num7 != 459820497)
											{
												num6 = 104;
												continue;
											}
											goto case 61;
										case 143:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -880936377 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num6 = 71;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
											{
												num6 = 153;
											}
											continue;
										case 47:
											clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 3;
											continue;
										case 87:
										case 221:
											if (num7 != 2226663794u)
											{
												num6 = 187;
												continue;
											}
											goto case 65;
										case 12:
											if (num7 != 1810848762)
											{
												num6 = 44;
												continue;
											}
											goto case 100;
										case 198:
											if (num7 <= 1699924795)
											{
												num6 = 162;
												continue;
											}
											goto case 220;
										case 86:
											clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
											num6 = 15;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
											{
												num6 = 114;
											}
											continue;
										case 34:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE062C4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num4 = 74;
												break;
											}
											goto case 77;
										case 117:
										case 224:
											if (num7 != 4135861428u)
											{
												num6 = 179;
												continue;
											}
											goto case 51;
										case 119:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E96FD7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 63;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
												{
													num6 = 55;
												}
												continue;
											}
											goto case 152;
										case 135:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94412 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 156;
												continue;
											}
											goto case 166;
										case 174:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F016 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 54;
												continue;
											}
											goto case 1;
										case 65:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB611F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												goto case 0;
											}
											num6 = 112;
											continue;
										case 137:
										case 184:
											if (num7 != 3015179753u)
											{
												num6 = 187;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
												{
													num6 = 181;
												}
												continue;
											}
											goto case 36;
										case 77:
											clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
											num6 = 163;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
											{
												num6 = 2;
											}
											continue;
										case 27:
											sTR_DATA_TAG = sTR_DATA_TAG2;
											goto IL_204d;
										case 177:
											goto end_IL_007d;
											IL_204d:
											sTR_DATA_TAG3 = sTR_DATA_TAG;
											num6 = 231;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
											{
												num6 = 234;
											}
											continue;
										}
										goto IL_0075;
										continue;
										end_IL_007d:
										break;
									}
									break;
								}
								break;
							}
						}
						finally
						{
							int num8;
							if (!(enumerator is IDisposable))
							{
								num8 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
								{
									num8 = 1;
								}
								goto IL_20b0;
							}
							goto IL_20f8;
							IL_20b0:
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 990)
									{
										goto IL_20ac;
									}
									goto end_IL_20b0;
								case 0:
									goto end_IL_20b0;
								case 2:
									break;
								case 1:
									goto end_IL_20b0;
								}
								goto IL_20f8;
								IL_20ac:
								num8 = num9;
								continue;
								end_IL_20b0:
								break;
							}
							goto end_IL_2073;
							IL_20f8:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num8 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num8 = 1;
							}
							goto IL_20b0;
							end_IL_2073:;
						}
						goto case 3;
					case 0:
						return;
					case 2:
						arrayList = SbUH7ZYbhyMEyhp4ubP.MEWYprt4vY(P_0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
							{
								num3 = 7;
							}
							continue;
						}
						break;
					case 3:
						flag = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale == 0;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 12;
						}
						continue;
					case 5:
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
			clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
			num = 12;
		}
	}

	private static void CNNRkM6Dkd(object P_0)
	{
		int num = 1;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		string data_value = default;
		uint num6 = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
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
				case 1:
					arrayList = SbUH7ZYbhyMEyhp4ubP.MEWYprt4vY(P_0);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					break;
				case 2:
					return;
				}
				goto IL_0061;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0061;
				IL_0061:
				try
				{
					enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
					int num3 = 158;
					while (true)
					{
						int num4 = num3;
						while (true)
						{
							int num5 = num4;
							while (true)
							{
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
								switch (num5)
								{
								default:
									if (num4 != 318)
									{
										if (num4 == 1298)
										{
											goto end_IL_008b;
										}
										goto case 0;
									}
									goto case 268;
								case 81:
								case 264:
									clsSYS_VAR.SYS_L_PILE = data_value;
									num5 = 32;
									continue;
								case 244:
									clsSYS_VAR.SYS_L_STEEL_BOTTOM = data_value;
									num5 = 205;
									continue;
								case 38:
									if (num6 <= 1379039052)
									{
										num5 = 204;
										continue;
									}
									goto case 26;
								case 114:
									if (num6 != 1754691752)
									{
										num5 = 155;
										continue;
									}
									goto case 41;
								case 175:
								case 282:
									if (num6 <= 2115520177)
									{
										num5 = 114;
										continue;
									}
									goto case 123;
								case 59:
								case 70:
									clsSYS_VAR.SYS_L_Plotter = data_value;
									num5 = 89;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
									{
										num5 = 283;
									}
									continue;
								case 128:
								case 201:
									if (num6 != 384605320)
									{
										num3 = 164;
										break;
									}
									goto case 226;
								case 95:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FF91 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 261;
										continue;
									}
									goto case 0;
								case 89:
								case 206:
									if (num6 != 3219029622u)
									{
										num5 = 192;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
										{
											num5 = 243;
										}
										continue;
									}
									goto case 227;
								case 150:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F771FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 152;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
										{
											num5 = 272;
										}
										continue;
									}
									goto case 274;
								case 10:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D0CB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 288;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
										{
											num5 = 119;
										}
										continue;
									}
									goto case 0;
								case 16:
									sTR_DATA_TAG2 = default;
									num5 = 266;
									continue;
								case 226:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B022 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 66;
										continue;
									}
									goto case 87;
								case 92:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1586292398 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 277;
										continue;
									}
									goto case 47;
								case 17:
									if (num6 != 1038360843)
									{
										num5 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
										{
											num5 = 162;
										}
										continue;
									}
									goto case 303;
								case 27:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B050 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 116;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
										{
											num5 = 218;
										}
										continue;
									}
									goto case 189;
								case 63:
								case 236:
									if (num6 != 547625970)
									{
										num5 = 74;
										continue;
									}
									goto case 33;
								case 108:
								case 143:
									clsSYS_VAR.SYS_L_AXIS_CIRCLE = data_value;
									num5 = 208;
									continue;
								case 248:
								case 279:
									clsSYS_VAR.SYS_L_HATCH_PILE = data_value;
									num5 = 285;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
									{
										num5 = 76;
									}
									continue;
								case 36:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -693969410 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 235;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
										{
											num5 = 18;
										}
										continue;
									}
									goto case 0;
								case 193:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6609B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 142;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
										{
											num5 = 79;
										}
										continue;
									}
									goto case 0;
								case 23:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3DC3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 93;
										continue;
									}
									goto case 110;
								case 306:
									if (!flag)
									{
										num5 = 20;
										continue;
									}
									goto case 75;
								case 52:
									clsSYS_VAR.SYS_L_XREF = data_value;
									num5 = 168;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
									{
										num5 = 113;
									}
									continue;
								case 2:
								case 131:
									if (num6 != 3846027420u)
									{
										num5 = 296;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
										{
											num5 = 45;
										}
										continue;
									}
									goto case 12;
								case 234:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC3BA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 190;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
										{
											num5 = 206;
										}
										continue;
									}
									goto case 0;
								case 169:
									if (num6 != 3173537809u)
									{
										num5 = 206;
										continue;
									}
									goto case 288;
								case 69:
								case 155:
									if (num6 != 2053870041)
									{
										num3 = 263;
										break;
									}
									goto case 203;
								case 87:
									clsSYS_VAR.SYS_L_THONGKE = data_value;
									num3 = 199;
									break;
								case 98:
									clsSYS_VAR.SYS_L_CHI = data_value;
									num5 = 269;
									continue;
								case 194:
									if (num6 != 1428043137)
									{
										num5 = 182;
										continue;
									}
									goto case 213;
								case 50:
								case 278:
									clsSYS_VAR.SYS_L_HIDDEN = data_value;
									num5 = 73;
									continue;
								case 134:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC372 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 304;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
										{
											num5 = 12;
										}
										continue;
									}
									goto case 0;
								case 64:
								case 133:
									clsSYS_VAR.SYS_L_THONGKE_THIN = data_value;
									num5 = 312;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
									{
										num5 = 46;
									}
									continue;
								case 174:
									data_tag = sTR_DATA_TAG3.data_tag;
									num5 = 57;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
									{
										num5 = 156;
									}
									continue;
								case 310:
									if (num6 <= 990405587)
									{
										num5 = 175;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
										{
											num5 = 103;
										}
										continue;
									}
									goto case 17;
								case 149:
									if (num6 <= 314517727)
									{
										num5 = 267;
										continue;
									}
									goto case 186;
								case 275:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BDD2D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 11;
										continue;
									}
									goto case 188;
								case 172:
									if (num6 > 398315818)
									{
										num5 = 216;
										continue;
									}
									goto case 149;
								case 273:
									if (num6 <= 2846604461u)
									{
										num5 = 141;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
										{
											num5 = 309;
										}
										continue;
									}
									goto case 169;
								case 129:
									if (num6 != 1160825027)
									{
										num5 = 90;
										continue;
									}
									goto case 88;
								case 154:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0658A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 80;
										continue;
									}
									goto case 179;
								case 65:
								case 261:
									clsSYS_VAR.SYS_L_COLUMN_FINISH = data_value;
									num5 = 43;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
									{
										num5 = 220;
									}
									continue;
								case 290:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B358 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 278;
										continue;
									}
									goto case 0;
								case 67:
									if (num6 != 426588853)
									{
										num5 = 145;
										continue;
									}
									goto case 193;
								case 29:
								case 297:
									clsSYS_VAR.SYS_L_KHONG_IN = data_value;
									num5 = 61;
									continue;
								case 47:
									clsSYS_VAR.SYS_L_TEXT_TMC = data_value;
									num5 = 136;
									continue;
								case 267:
									if (num6 != 66551838)
									{
										num5 = 24;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
										{
											num5 = 7;
										}
										continue;
									}
									goto case 27;
								case 100:
									clsSYS_VAR.SYS_L_TEXT_TMCS = data_value;
									num5 = 301;
									continue;
								case 231:
								case 265:
									clsSYS_VAR.SYS_L_COLUMN = data_value;
									num5 = 183;
									continue;
								case 51:
								case 84:
									clsSYS_VAR.SYS_L_AXIS_SUB = data_value;
									num5 = 79;
									continue;
								case 35:
								case 235:
									clsSYS_VAR.SYS_L_XREF_LOCK = data_value;
									num5 = 27;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
									{
										num5 = 291;
									}
									continue;
								case 223:
									clsSYS_VAR.SYS_L_SOTHEP_TEXT = data_value;
									num5 = 147;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
									{
										num5 = 35;
									}
									continue;
								case 94:
								case 148:
									clsSYS_VAR.SYS_L_Plotter_Block = data_value;
									num5 = 146;
									continue;
								case 192:
								case 300:
									if (num6 != 3238615497u)
									{
										num5 = 293;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
										{
											num5 = 276;
										}
										continue;
									}
									goto case 154;
								case 142:
								case 163:
									clsSYS_VAR.SYS_L_TEXT_BANVE_SO = data_value;
									num5 = 144;
									continue;
								case 137:
									if (num6 <= 1131284988)
									{
										num5 = 146;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num5 = 78;
										}
										continue;
									}
									goto case 129;
								case 33:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F8CF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 151;
										continue;
									}
									goto case 0;
								case 186:
									if (num6 != 376073992)
									{
										num5 = 128;
										continue;
									}
									goto case 62;
								case 156:
								case 250:
									if (num6 <= 1091979532)
									{
										num5 = 310;
										continue;
									}
									goto case 137;
								case 177:
								case 190:
									clsSYS_VAR.SYS_L_STIRRUP = data_value;
									num5 = 225;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
									{
										num5 = 9;
									}
									continue;
								case 7:
								case 249:
									if (num6 != 314517727)
									{
										num5 = 239;
										continue;
									}
									goto case 215;
								case 6:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABD94 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 121;
									continue;
								case 83:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BB78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num3 = 297;
									break;
								case 164:
								case 241:
									if (num6 != 398315818)
									{
										num5 = 145;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
										{
											num5 = 289;
										}
										continue;
									}
									goto case 275;
								case 45:
								case 262:
									if (num6 != 1718781314)
									{
										num5 = 126;
										continue;
									}
									goto case 219;
								case 101:
								case 104:
									clsSYS_VAR.SYS_L_LANH_TO = data_value;
									num5 = 40;
									continue;
								case 145:
								case 195:
									if (num6 != 438639236)
									{
										num5 = 171;
										continue;
									}
									goto case 293;
								case 281:
									if (num6 != 3263097709u)
									{
										num3 = 48;
										break;
									}
									goto case 233;
								case 34:
								case 260:
									clsSYS_VAR.SYS_L_HATCH = data_value;
									num5 = 256;
									continue;
								case 85:
								case 97:
									clsSYS_VAR.SYS_L_SSD = data_value;
									num5 = 18;
									continue;
								case 71:
								case 151:
									clsSYS_VAR.SYS_L_AXIS_LABEL = data_value;
									num5 = 79;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
									{
										num5 = 91;
									}
									continue;
								case 268:
									if (num6 != 1119195468)
									{
										num5 = 210;
										continue;
									}
									goto case 298;
								case 181:
								case 296:
									if (num6 != 4230679885u)
									{
										num3 = 125;
										break;
									}
									goto case 150;
								case 119:
								case 207:
									clsSYS_VAR.SYS_L_TEXT_SLCK = data_value;
									num5 = 232;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
									{
										num5 = 309;
									}
									continue;
								case 78:
									if (num6 != 1115704526)
									{
										num3 = 318;
										break;
									}
									goto case 39;
								case 185:
								case 280:
									if (num6 != 3561039278u)
									{
										num5 = 246;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
										{
											num5 = 76;
										}
										continue;
									}
									goto case 95;
								case 293:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAB15 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 265;
									continue;
								case 123:
									if (num6 != 2160869982u)
									{
										num5 = 287;
										continue;
									}
									goto case 6;
								case 295:
									clsSYS_VAR.SYS_L_STEEL_TOP = data_value;
									num5 = 243;
									continue;
								case 15:
								case 117:
									if (num6 != 1379039052)
									{
										num5 = 139;
										continue;
									}
									goto case 294;
								case 307:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881600 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num3 = 173;
										break;
									}
									goto case 21;
								case 227:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E419B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 51;
										continue;
									}
									goto case 0;
								case 219:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3E79 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 64;
									continue;
								case 203:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E96885 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 55;
										continue;
									}
									goto case 223;
								case 74:
								case 178:
									if (num6 != 598560193)
									{
										num3 = 271;
										break;
									}
									goto case 23;
								case 118:
								case 257:
									if (num6 != 2311736045u)
									{
										num5 = 140;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
										{
											num5 = 30;
										}
										continue;
									}
									goto case 109;
								case 0:
								case 3:
								case 4:
								case 8:
								case 11:
								case 14:
								case 18:
								case 19:
								case 24:
								case 25:
								case 30:
								case 31:
								case 32:
								case 40:
								case 42:
								case 43:
								case 44:
								case 46:
								case 53:
								case 54:
								case 55:
								case 60:
								case 61:
								case 66:
								case 72:
								case 73:
								case 76:
								case 79:
								case 80:
								case 86:
								case 91:
								case 93:
								case 102:
								case 105:
								case 106:
								case 107:
								case 111:
								case 112:
								case 116:
								case 120:
								case 124:
								case 125:
								case 127:
								case 130:
								case 132:
								case 135:
								case 136:
								case 138:
								case 139:
								case 144:
								case 146:
								case 147:
								case 152:
								case 153:
								case 157:
								case 158:
								case 165:
								case 168:
								case 170:
								case 171:
								case 173:
								case 183:
								case 184:
								case 191:
								case 196:
								case 197:
								case 198:
								case 199:
								case 200:
								case 205:
								case 208:
								case 212:
								case 217:
								case 218:
								case 220:
								case 221:
								case 224:
								case 225:
								case 229:
								case 232:
								case 238:
								case 239:
								case 243:
								case 245:
								case 246:
								case 251:
								case 253:
								case 255:
								case 256:
								case 258:
								case 269:
								case 270:
								case 271:
								case 276:
								case 277:
								case 283:
								case 284:
								case 289:
								case 291:
								case 299:
								case 301:
								case 302:
								case 305:
								case 309:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num5 = 306;
									continue;
								case 58:
									if (num6 <= 1576195119)
									{
										num5 = 194;
										continue;
									}
									goto case 56;
								case 188:
									clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = data_value;
									num5 = 270;
									continue;
								case 247:
								case 285:
									if (num6 <= 3238615497u)
									{
										num3 = 273;
										break;
									}
									goto case 166;
								case 240:
								case 304:
									clsSYS_VAR.SYS_L_STEEL_SNODE = data_value;
									num5 = 124;
									continue;
								case 303:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26223E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 43;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
										{
											num5 = 78;
										}
										continue;
									}
									goto case 52;
								case 82:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA87F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 289;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
										{
											num5 = 5;
										}
										continue;
									}
									goto case 0;
								case 252:
									data_value = sTR_DATA_TAG3.data_value;
									num5 = 174;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
									{
										num5 = 67;
									}
									continue;
								case 211:
									if (num6 > 1727270021)
									{
										num5 = 175;
										continue;
									}
									goto case 58;
								case 22:
									clsSYS_VAR.SYS_L_TEXT = data_value;
									num5 = 284;
									continue;
								case 110:
									clsSYS_VAR.SYS_L_BEAM = data_value;
									num5 = 191;
									continue;
								case 68:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26226A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 224;
										continue;
									}
									goto case 176;
								case 213:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCD3B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 221;
										continue;
									}
									goto case 295;
								case 62:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C66B23 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 126;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
										{
											num5 = 108;
										}
										continue;
									}
									goto case 0;
								case 77:
								case 126:
									if (num6 != 1727270021)
									{
										num5 = 60;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
										{
											num5 = 63;
										}
										continue;
									}
									goto case 237;
								case 179:
									clsSYS_VAR.SYS_L_SSD_HIDDEN = data_value;
									num5 = 197;
									continue;
								case 176:
									clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = data_value;
									num3 = 53;
									break;
								case 233:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010C6C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 3;
										continue;
									}
									goto case 244;
								case 161:
								case 216:
									if (num6 > 438639236)
									{
										num5 = 160;
										continue;
									}
									goto case 67;
								case 90:
								case 113:
									if (num6 != 1325646115)
									{
										num5 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
										{
											num5 = 135;
										}
										continue;
									}
									goto case 307;
								case 180:
								case 287:
									if (num6 != 2229802472u)
									{
										num5 = 257;
										continue;
									}
									goto case 37;
								case 56:
									if (num6 != 1617144915)
									{
										num5 = 262;
										continue;
									}
									goto case 99;
								case 159:
								case 162:
									if (num6 != 1054065343)
									{
										num5 = 207;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
										{
											num5 = 286;
										}
										continue;
									}
									goto case 134;
								case 57:
									num6 = _003CPrivateImplementationDetails_003E_007B269DE8D8_002D0693_002D9652_002D960D_002D12B763D015C1_007D.ComputeStringHash(data_tag);
									num5 = 38;
									continue;
								case 140:
								case 254:
									clsSYS_VAR.SYS_L_HATCH_COLUMN = data_value;
									num5 = 251;
									continue;
								case 5:
								case 222:
									clsSYS_VAR.SYS_L_TEXT_TCK = data_value;
									num5 = 253;
									continue;
								case 141:
									if (num6 != 2587361394u)
									{
										num5 = 203;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
										{
											num5 = 209;
										}
										continue;
									}
									goto case 68;
								case 298:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3845 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 59;
									continue;
								case 214:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4F6B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 138;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
										{
											num5 = 268;
										}
										continue;
									}
									goto case 96;
								case 49:
									clsSYS_VAR.SYS_L_BORDER = data_value;
									num5 = 255;
									continue;
								case 99:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C853F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 254;
									continue;
								case 294:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0640C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 229;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
										{
											num5 = 250;
										}
										continue;
									}
									goto case 98;
								case 28:
								case 160:
									if (num6 != 542307454)
									{
										num5 = 145;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
										{
											num5 = 236;
										}
										continue;
									}
									goto case 228;
								case 41:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3463 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 14;
										continue;
									}
									goto case 167;
								case 167:
									clsSYS_VAR.SYS_L_DIM = data_value;
									num5 = 102;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
									{
										num5 = 63;
									}
									continue;
								case 21:
									clsSYS_VAR.SYS_L_COMMENT = data_value;
									num5 = 212;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
									{
										num5 = 158;
									}
									continue;
								case 230:
								case 286:
									if (num6 != 1091979532)
									{
										num5 = 132;
										continue;
									}
									goto case 308;
								case 88:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2629C0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 259;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
									{
										num5 = 178;
									}
									continue;
								case 109:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8B01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 4;
										continue;
									}
									goto case 22;
								case 204:
									if (num6 > 598560193)
									{
										num5 = 250;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
										{
											num5 = 97;
										}
										continue;
									}
									goto case 172;
								case 13:
								case 182:
									if (num6 != 1576195119)
									{
										num5 = 196;
										continue;
									}
									goto case 10;
								case 237:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF351 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 104;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
									{
										num5 = 205;
									}
									continue;
								case 202:
									if (num6 != 3802249638u)
									{
										num5 = 131;
										continue;
									}
									goto case 290;
								case 9:
								case 210:
									if (num6 != 1131284988)
									{
										num5 = 56;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
										{
											num5 = 165;
										}
										continue;
									}
									goto case 82;
								case 26:
									if (num6 > 2311736045u)
									{
										num5 = 247;
										continue;
									}
									goto case 211;
								case 259:
								case 272:
									clsSYS_VAR.SYS_L_AXIS = data_value;
									num5 = 107;
									continue;
								case 215:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4B30 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 184;
										continue;
									}
									goto case 100;
								case 37:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A5A3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 85;
									continue;
								case 96:
									clsSYS_VAR.SYS_L_TEXT_THCT = data_value;
									num5 = 198;
									continue;
								case 1:
								case 115:
									if (num6 != 990405587)
									{
										num5 = 111;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
										{
											num5 = 214;
										}
										continue;
									}
									goto case 36;
								case 308:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B6BC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 34;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num5 = 287;
									}
									continue;
								case 187:
								case 263:
									if (num6 != 2115520177)
									{
										num5 = 142;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
										{
											num5 = 72;
										}
										continue;
									}
									goto case 234;
								case 39:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABEF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 135;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
										{
											num5 = 264;
										}
										continue;
									}
									goto case 0;
								case 209:
								case 242:
									if (num6 != 2846604461u)
									{
										num5 = 232;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
										{
											num5 = 123;
										}
										continue;
									}
									goto case 214;
								case 288:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730102E2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 279;
									continue;
								case 189:
									clsSYS_VAR.SYS_L_WALL = data_value;
									num5 = 127;
									continue;
								case 274:
									clsSYS_VAR.SYS_L_STEEL = data_value;
									num5 = 19;
									continue;
								case 48:
								case 122:
									if (num6 != 3336219793u)
									{
										num5 = 280;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
										{
											num5 = 255;
										}
										continue;
									}
									goto case 83;
								case 121:
								case 292:
									clsSYS_VAR.SYS_L_STEEL_HIDDEN = data_value;
									num5 = 238;
									continue;
								case 12:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3DEB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num3 = 105;
										break;
									}
									goto case 49;
								case 166:
									if (num6 <= 3561039278u)
									{
										num5 = 281;
										continue;
									}
									goto case 202;
								case 103:
									if (num6 != 863828822)
									{
										num3 = 115;
										break;
									}
									goto case 92;
								case 228:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E965DD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num5 = 310;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
									{
										num5 = 94;
									}
									continue;
								case 75:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num3 = 16;
										break;
									}
									sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									goto IL_2aeb;
								}
								case 266:
									sTR_DATA_TAG = sTR_DATA_TAG2;
									goto IL_2aeb;
								case 20:
									return;
									IL_2aeb:
									sTR_DATA_TAG3 = sTR_DATA_TAG;
									num5 = 252;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
									{
										num5 = 113;
									}
									continue;
								}
								goto end_IL_0087;
								continue;
								end_IL_008b:
								break;
							}
							continue;
							end_IL_0087:
							break;
						}
					}
				}
				finally
				{
					int num7;
					if (!(enumerator is IDisposable))
					{
						num7 = 2;
						goto IL_2b39;
					}
					goto IL_2b5d;
					IL_2b5d:
					cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
					num7 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
					{
						num7 = 1;
					}
					goto IL_2b39;
					IL_2b39:
					while (true)
					{
						switch (num7)
						{
						default:
							if (num8 == 990)
							{
								goto IL_2b35;
							}
							goto end_IL_2b39;
						case 0:
							break;
						case 2:
							goto end_IL_2b39;
						case 1:
							goto end_IL_2b39;
						}
						goto IL_2b5d;
						IL_2b35:
						num7 = num8;
						continue;
						end_IL_2b39:
						break;
					}
				}
			}
		}
	}

	private static string StHR3wDIcf()
	{
		int num = 13;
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
							goto case 26;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61478 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), clsSYS_VAR.SYS_L_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 44;
						continue;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46515B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), clsSYS_VAR.SYS_L_Plotter), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -847057331 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), clsSYS_VAR.SYS_L_TEXT_TMC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B5F1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), clsSYS_VAR.SYS_L_DIM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801C2E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), clsSYS_VAR.SYS_L_HATCH_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A5D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), clsSYS_VAR.SYS_L_CHI), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 37;
						break;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C8A91 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), clsSYS_VAR.SYS_L_XREF), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7942D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), clsSYS_VAR.SYS_L_AXIS_LABEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EC32D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), clsSYS_VAR.SYS_L_STIRRUP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 52;
						break;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x2A1D7FFC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), clsSYS_VAR.SYS_L_TEXT_THCT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 13:
						arrayList = new ArrayList();
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 12;
						}
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x3C134219 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), clsSYS_VAR.SYS_L_STEEL_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 25;
						break;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465C65 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), clsSYS_VAR.SYS_L_SSD_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						continue;
					case 42:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF2C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), clsSYS_VAR.SYS_L_COMMENT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2DDA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), clsSYS_VAR.SYS_L_AXIS_SUB), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2B1C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), clsSYS_VAR.SYS_L_LANH_TO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 35;
						break;
					case 41:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCEDD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_SOTHEP_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 3;
						}
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36F59 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), clsSYS_VAR.SYS_L_AXIS_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 28;
						}
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB17BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), clsSYS_VAR.SYS_L_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 34;
						break;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE067AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), clsSYS_VAR.SYS_L_WALL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2980 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), clsSYS_VAR.SYS_L_THONGKE_THIN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 45;
						}
						continue;
					case 20:
						result = SbUH7ZYbhyMEyhp4ubP.arNYKiiFKw(arrayList);
						num3 = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 47;
						}
						continue;
					case 37:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E34C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_L_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 43;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BDB8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), clsSYS_VAR.SYS_L_XREF_LOCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 33;
						break;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A7EC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), clsSYS_VAR.SYS_L_HATCH_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCDD1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_STEEL_SNODE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 35:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF33F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), clsSYS_VAR.SYS_L_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 41;
						continue;
					case 38:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BDFC5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), clsSYS_VAR.SYS_L_THONGKE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801DF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), clsSYS_VAR.SYS_L_STEEL_BOTTOM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 43:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAABF9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_L_COLUMN_FINISH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211935F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), clsSYS_VAR.SYS_L_BEAM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F8E7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), clsSYS_VAR.SYS_L_BORDER), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 45:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA31EB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), clsSYS_VAR.SYS_L_TEXT_BANVE_TEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 42;
						break;
					case 14:
					case 40:
						return result;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3A41 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), clsSYS_VAR.SYS_L_AXIS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FE8D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), clsSYS_VAR.SYS_L_SOTHEP_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x330D43FA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), clsSYS_VAR.SYS_L_Plotter_Block), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 47;
						}
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A811 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), clsSYS_VAR.SYS_L_TEXT_BANVE_SO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num3 = 45;
						}
						continue;
					case 34:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20D4C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), clsSYS_VAR.SYS_L_KHONG_IN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABE56 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), clsSYS_VAR.SYS_L_STEEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 42;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x73CAA351 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), clsSYS_VAR.SYS_L_SSD), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 39;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAB9F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_L_HATCH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 52;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 23;
						}
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A70A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), clsSYS_VAR.SYS_L_STEEL_TOP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 11;
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A510AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), clsSYS_VAR.SYS_L_TEXT_TMCS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 38;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1771798440 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), clsSYS_VAR.SYS_L_TEXT_TCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 44:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B69C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), clsSYS_VAR.SYS_L_TEXT_SLCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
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

	private static string EW8RuMH1JF()
	{
		int num = 1;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508012EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), clsSYS_VAR.SYS_TextStyle), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
					case 3:
						return result;
					case 1:
						break;
					case 0:
						result = SbUH7ZYbhyMEyhp4ubP.arNYKiiFKw(arrayList);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 8;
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
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
			{
				num = 1;
			}
		}
	}

	private static void x89RCtbxQI(object P_0)
	{
		int num = 1;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		bool flag = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		int num6 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					arrayList = SbUH7ZYbhyMEyhp4ubP.MEWYprt4vY(P_0);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 0;
						}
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
										goto IL_009c;
									}
									goto case 0;
								}
								if (!flag)
								{
									num3 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
									{
										num3 = 7;
									}
									continue;
								}
								goto case 5;
							case 9:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
								{
									num3 = 7;
								}
								continue;
							case 11:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num3 = 13;
								}
								continue;
							case 8:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6619F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 4;
									continue;
								}
								goto case 2;
							case 6:
								sTR_DATA_TAG2 = default;
								num3 = 10;
								continue;
							case 2:
								clsSYS_VAR.SYS_TextStyle = data_value;
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
								{
									num3 = 1;
								}
								continue;
							case 0:
							case 1:
							case 3:
							case 4:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num4 = 19;
								goto IL_009c;
							case 5:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num3 = 17;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 10:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 7:
								return;
								IL_009c:
								num3 = num4;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num3 = 10;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num5 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num5 = 0;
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
									break;
								case 0:
									goto end_IL_0309;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
								{
									num5 = 0;
								}
								continue;
								end_IL_0309:
								break;
							}
						}
					}
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private static string LpyRBHF6pE()
	{
		int num = 3;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						result = SbUH7ZYbhyMEyhp4ubP.arNYKiiFKw(arrayList);
						num = 4;
						break;
					case 3:
						arrayList = new ArrayList();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04BEC2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), clsSYS_VAR.SYS_HatchPattern_BetongLot), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 11;
						break;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF5E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), clsSYS_VAR.SYS_HatchPattern_BetongCotThep), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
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
		}
	}

	private static void lr5RbYXhD1(object P_0)
	{
		int num = 1;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		bool flag = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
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
				case 2:
					return;
				case 1:
					arrayList = SbUH7ZYbhyMEyhp4ubP.MEWYprt4vY(P_0);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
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
					int num3 = 14;
					while (true)
					{
						int num4 = num3;
						while (true)
						{
							int num5 = num4;
							while (true)
							{
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
								switch (num5)
								{
								case 8:
									return;
								default:
									if (num4 != 23)
									{
										if (num4 == 1003)
										{
											goto end_IL_008c;
										}
										goto case 2;
									}
									data_value = sTR_DATA_TAG3.data_value;
									num5 = 19;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
									{
										num5 = 11;
									}
									continue;
								case 3:
								case 5:
								case 7:
								case 9:
								case 14:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num5 = 10;
									continue;
								case 13:
									clsSYS_VAR.SYS_HatchPattern_BetongCotThep = data_value;
									num3 = 5;
									break;
								case 10:
									if (!flag)
									{
										num5 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
										{
											num5 = 8;
										}
										continue;
									}
									goto case 1;
								case 11:
									data_tag = sTR_DATA_TAG3.data_tag;
									num5 = 6;
									continue;
								case 15:
									sTR_DATA_TAG2 = default;
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
									{
										num5 = 1;
									}
									continue;
								case 2:
								case 12:
									clsSYS_VAR.SYS_HatchPattern_BetongLot = data_value;
									num5 = 3;
									continue;
								case 1:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num5 = 15;
										continue;
									}
									sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									goto IL_02e1;
								}
								case 4:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881BC8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 2;
										continue;
									}
									goto case 3;
								case 6:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A7E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
										{
											num5 = 4;
										}
										continue;
									}
									goto case 13;
								case 0:
									{
										sTR_DATA_TAG = sTR_DATA_TAG2;
										goto IL_02e1;
									}
									IL_02e1:
									sTR_DATA_TAG3 = sTR_DATA_TAG;
									num3 = 23;
									break;
								}
								goto end_IL_0088;
								continue;
								end_IL_008c:
								break;
							}
							continue;
							end_IL_0088:
							break;
						}
					}
				}
				finally
				{
					int num6;
					if (!(enumerator is IDisposable))
					{
						num6 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num6 = 0;
						}
						goto IL_032f;
					}
					goto IL_0353;
					IL_032f:
					while (true)
					{
						switch (num6)
						{
						default:
							if (num7 == 990)
							{
								goto IL_032b;
							}
							goto end_IL_032f;
						case 1:
							break;
						case 2:
							goto end_IL_032f;
						case 0:
							goto end_IL_032f;
						}
						goto IL_0353;
						IL_032b:
						num6 = num7;
						continue;
						end_IL_032f:
						break;
					}
					goto end_IL_02f2;
					IL_0353:
					cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
					num6 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
					{
						num6 = 5;
					}
					goto IL_032f;
					end_IL_02f2:;
				}
			}
		}
	}

	private static string WUuR2gUOrO()
	{
		int num = 5;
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
							goto case 0;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63BD8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 5:
						text = "";
						num3 = 4;
						continue;
					case 12:
						text = StHR3wDIcf();
						num = 8;
						break;
					case 4:
						arrayList = new ArrayList();
						num3 = 2;
						continue;
					case 2:
						text = olFRiho3uD();
						num3 = 6;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE201E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						result = text;
						num3 = 11;
						continue;
					case 7:
						text = SbUH7ZYbhyMEyhp4ubP.arNYKiiFKw(arrayList);
						num3 = 9;
						continue;
					case 0:
					case 11:
						return result;
					case 10:
						text = EW8RuMH1JF();
						num3 = 3;
						continue;
					case 1:
						text = LpyRBHF6pE();
						num = 19;
						break;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63BA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5080127C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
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

	private static void nkRRKUcK4k(object P_0)
	{
		int num = 1;
		int num9 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_tag = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		int num8 = default;
		int num11 = default;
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
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					try
					{
						ArrayList arrayList = SbUH7ZYbhyMEyhp4ubP.MEWYprt4vY(P_0);
						int num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							case 1:
								return;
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
									int num4 = 22;
									while (true)
									{
										int num6;
										clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
										switch (num4)
										{
										case 6:
											return;
										default:
											if (num5 != 30)
											{
												if (num5 == 1010)
												{
													goto IL_00dc;
												}
												goto case 16;
											}
											goto case 9;
										case 21:
											data_value = sTR_DATA_TAG3.data_value;
											num6 = 7;
											goto IL_00d8;
										case 12:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A22C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num4 = 11;
												continue;
											}
											goto case 0;
										case 18:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A6CC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num6 = 30;
												goto IL_00d8;
											}
											goto case 12;
										case 8:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA031A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num6 = 15;
												goto IL_00d8;
											}
											goto case 1;
										case 9:
											x89RCtbxQI(data_value);
											num4 = 19;
											continue;
										case 16:
										{
											object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											if (obj == null)
											{
												num6 = 3;
												goto IL_00d8;
											}
											sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
											break;
										}
										case 1:
											tkkRr5HHmD(data_value);
											num4 = 14;
											continue;
										case 15:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA6D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num4 = 18;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
												{
													num4 = 20;
												}
												continue;
											}
											goto case 13;
										case 7:
											data_tag = sTR_DATA_TAG3.data_tag;
											num4 = 8;
											continue;
										case 5:
										case 11:
											lr5RbYXhD1(data_value);
											num4 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
											{
												num4 = 4;
											}
											continue;
										case 13:
											CNNRkM6Dkd(data_value);
											num4 = 2;
											continue;
										case 0:
										case 2:
										case 10:
										case 14:
										case 19:
										case 20:
										case 22:
											flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num4 = 4;
											continue;
										case 4:
											if (!flag)
											{
												num4 = 6;
												continue;
											}
											goto case 16;
										case 3:
											sTR_DATA_TAG2 = default;
											num4 = 17;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
											{
												num4 = 1;
											}
											continue;
										case 17:
											{
												sTR_DATA_TAG = sTR_DATA_TAG2;
												break;
											}
											IL_00d8:
											num5 = num6;
											goto IL_00dc;
											IL_00dc:
											num4 = num5;
											continue;
										}
										sTR_DATA_TAG3 = sTR_DATA_TAG;
										num4 = 21;
									}
								}
								finally
								{
									if (enumerator is IDisposable)
									{
										int num7 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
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
												break;
											case 1:
												goto end_IL_048b;
											}
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num7 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
											{
												num7 = 1;
											}
											continue;
											end_IL_048b:
											break;
										}
									}
								}
							}
							num3 = num9;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num10 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
						{
							num10 = 0;
						}
						while (true)
						{
							switch (num10)
							{
							case 1:
								return;
							default:
								if (num11 == 989)
								{
									num10 = num11;
									continue;
								}
								break;
							case 0:
								break;
							}
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num10 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
							{
								num10 = 0;
							}
						}
					}
				}
				break;
			}
		}
		while (num == 990);
	}

	private static void QXrRpVe3V0()
	{
		int num = 5;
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
							goto case 27;
						}
						clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = clsSYS_VAR.SYS_File_Style_Default;
						num3 = 15;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 14, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						continue;
					case 6:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
						num3 = 8;
						continue;
					case 8:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
						num3 = 10;
						continue;
					case 35:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 22, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 32, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 47;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 41;
						}
						continue;
					case 37:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 28, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 7:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
						num3 = 29;
						continue;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 25, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 37;
						}
						continue;
					case 18:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 23;
						}
						continue;
					case 17:
						clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
						num = 39;
						break;
					case 33:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num = 48;
						break;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 6, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 14;
						break;
					case 13:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 33;
						}
						continue;
					case 39:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 20;
						continue;
					case 27:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = 1.5m;
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 34;
						}
						continue;
					case 15:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
						num3 = 6;
						continue;
					case 41:
						XhnRVYOyaB();
						num = 28;
						break;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 16, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 8;
						}
						continue;
					case 4:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BC2C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 2;
						continue;
					case 9:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = 8m;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 18, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 20, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 19;
						}
						continue;
					case 24:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
						num3 = 13;
						continue;
					case 22:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = 2m;
						num3 = 9;
						continue;
					case 29:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
						num3 = 12;
						continue;
					case 38:
						clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = 15m;
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 17;
						}
						continue;
					case 34:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 25;
						}
						continue;
					case 1:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
						num3 = 22;
						continue;
					case 5:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = clsSYS_VAR.SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 4;
						}
						continue;
					case 12:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
						num3 = 24;
						continue;
					case 28:
						return;
					case 16:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
						num3 = 18;
						continue;
					case 25:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 16;
						}
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 10, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 2:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB256 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 40;
						continue;
					case 40:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 34;
						}
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 8, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						continue;
					case 23:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 31;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 12, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 10:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = 1m;
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 1;
						}
						continue;
					case 11:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = 6m;
						num3 = 27;
						continue;
					case 31:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
						num3 = 7;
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

	private static void XhnRVYOyaB()
	{
		int num = 40;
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
							goto case 42;
						}
						clsSYS_VAR.SYS_L_SSD_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA35BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb);
						num3 = 33;
						continue;
					case 35:
						clsSYS_VAR.SYS_L_HATCH_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8701C0E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 26;
						}
						continue;
					case 2:
						clsSYS_VAR.SYS_L_DIM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F814B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106);
						num3 = 9;
						continue;
					case 41:
						clsSYS_VAR.SYS_L_TEXT_BANVE_SO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x3B2194D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 45;
						}
						continue;
					case 13:
						clsSYS_VAR.SYS_L_XREF = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BB42 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 3;
						continue;
					case 9:
						clsSYS_VAR.SYS_L_HATCH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x688819BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 35;
						continue;
					case 40:
						clsSYS_VAR.SYS_L_AXIS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BC3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 39;
						continue;
					case 4:
						clsSYS_VAR.SYS_L_THONGKE_THIN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1124007038 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
						num3 = 7;
						continue;
					case 1:
						clsSYS_VAR.SYS_L_KHONG_IN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36793 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num = 42;
						break;
					case 7:
						clsSYS_VAR.SYS_L_WALL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94A5A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 13;
						continue;
					case 44:
						clsSYS_VAR.SYS_L_AXIS_SUB = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94E62 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 32;
						continue;
					case 25:
						clsSYS_VAR.SYS_L_AXIS_LABEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194AA29 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 44;
						}
						continue;
					case 27:
						clsSYS_VAR.SYS_L_COMMENT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A59C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num3 = 2;
						}
						continue;
					case 38:
						clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D453D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num3 = 6;
						continue;
					case 11:
						clsSYS_VAR.SYS_L_Plotter = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD443B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 19;
						continue;
					case 23:
						clsSYS_VAR.SYS_L_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119C27 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 9;
						}
						continue;
					case 32:
						clsSYS_VAR.SYS_L_BEAM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF6B0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num3 = 36;
						continue;
					case 0:
						clsSYS_VAR.SYS_HatchPattern_BetongLot = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F8481 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106);
						num3 = 20;
						continue;
					case 34:
						clsSYS_VAR.SYS_L_CHI = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3341 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 16;
						}
						continue;
					case 12:
						clsSYS_VAR.SYS_L_COLUMN_FINISH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881868 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 27;
						continue;
					case 31:
						clsSYS_VAR.SYS_L_THONGKE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480E60 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 4;
						}
						continue;
					case 42:
						clsSYS_VAR.SYS_L_LANH_TO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BAA7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 29;
						continue;
					case 26:
						clsSYS_VAR.SYS_L_HATCH_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB0E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 25;
						}
						continue;
					case 43:
						clsSYS_VAR.SYS_L_TEXT_TCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0358D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 10;
						continue;
					case 39:
						clsSYS_VAR.SYS_L_AXIS_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63818 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 25;
						}
						continue;
					case 15:
						clsSYS_VAR.SYS_L_STEEL_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E961A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num3 = 12;
						}
						continue;
					case 33:
						clsSYS_VAR.SYS_L_STEEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA034B5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
						{
							num3 = 37;
						}
						continue;
					case 21:
						clsSYS_VAR.SYS_L_TEXT_TMCS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77A12 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 31;
						continue;
					case 24:
						clsSYS_VAR.SYS_L_TEXT_TMC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465445 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
						num3 = 21;
						continue;
					case 22:
						clsSYS_VAR.SYS_L_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD42C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num = 41;
						break;
					case 6:
						clsSYS_VAR.SYS_L_TEXT_SLCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC88C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f);
						num3 = 43;
						continue;
					case 17:
						clsSYS_VAR.SYS_L_SSD = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FC15 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num = 52;
						}
						break;
					case 19:
						clsSYS_VAR.SYS_L_Plotter_Block = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C8911 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 30;
						continue;
					case 10:
						clsSYS_VAR.SYS_L_TEXT_THCT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFBBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 24;
						continue;
					case 20:
						return;
					case 18:
						clsSYS_VAR.SYS_L_SOTHEP_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51BE4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
						num3 = 17;
						continue;
					case 8:
						clsSYS_VAR.SYS_L_STEEL_SNODE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC753 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 5;
						}
						continue;
					case 45:
						clsSYS_VAR.SYS_TextStyle = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F5B7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c);
						num3 = 14;
						continue;
					case 30:
						clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B9CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 18;
						continue;
					case 5:
						clsSYS_VAR.SYS_L_STEEL_TOP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20556 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
						num3 = 28;
						continue;
					case 36:
						clsSYS_VAR.SYS_L_BORDER = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A697CA5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						num3 = 34;
						continue;
					case 28:
						clsSYS_VAR.SYS_L_STIRRUP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -690824985 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54);
						num3 = 22;
						continue;
					case 16:
						clsSYS_VAR.SYS_L_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77EAC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 12;
						}
						continue;
					case 14:
						clsSYS_VAR.SYS_HatchPattern_BetongCotThep = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B619C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
						clsSYS_VAR.SYS_L_XREF_LOCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A04B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
						num3 = 45;
						continue;
					case 29:
						clsSYS_VAR.SYS_L_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801056 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 16;
						}
						continue;
					case 37:
						clsSYS_VAR.SYS_L_STEEL_BOTTOM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3545 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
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

	public static decimal Get_TextHeight(int DrawScale)
	{
		int num = 1;
		decimal result = default;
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
				result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
				{
					num2 = 2;
				}
			}
		}
	}

	public static decimal Get_TextHeight_BIG(int DrawScale)
	{
		int num = 1;
		decimal result = default;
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
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_0093;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0093;
				IL_0093:
				return result;
			}
		}
	}

	public static decimal Get_TextHeight_MID(int DrawScale)
	{
		int num = 1;
		decimal result = default;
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
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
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

	public static decimal Get_TextSpace(int DrawScale)
	{
		int num = 3;
		decimal result = default;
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
				case 3:
					clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = new decimal(0.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 2;
					break;
				case 0:
				case 1:
					return result;
				case 2:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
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

	public static int Get_DimSpace(int DrawScale)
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
					goto IL_0025;
				case 2:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_009d;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_009d;
				IL_009d:
				return result;
			}
		}
	}

	public static int Get_DimFoot(int DrawScale)
	{
		int num = 3;
		int result = default;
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
				case 1:
					return result;
				case 2:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
					{
						num2 = 0;
					}
					continue;
				case 3:
					break;
				}
				goto IL_00a3;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_00a3;
				IL_00a3:
				clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = new decimal(3.2 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
				{
					num2 = 2;
				}
			}
		}
	}

	public static int Get_DimFoot2(int DrawScale)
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
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 1;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
					{
						num2 = 3;
					}
					break;
				case 0:
				case 3:
					return result;
				case 2:
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = new decimal(2.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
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

	public static int Get_DimExt(int DrawScale)
	{
		int num = 1;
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
				case 2:
					return result;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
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

	public static string Get_DimStyle(int DrawScale)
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
					result = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6390A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(DrawScale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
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
				goto IL_0090;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0090;
				IL_0090:
				return result;
			}
		}
	}

	public static int Get_BorderGap(int DrawScale)
	{
		int num = 1;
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
				case 2:
					return result;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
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

	static Helper_KCSConfig()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool GAX8pvwmQH9ROCqurQ4C()
	{
		return PRhDpJwmOcpK2uaQbHU7 == null;
	}

	internal static Helper_KCSConfig wny4AawmGgWAY0v1flkc()
	{
		return PRhDpJwmOcpK2uaQbHU7;
	}
}
