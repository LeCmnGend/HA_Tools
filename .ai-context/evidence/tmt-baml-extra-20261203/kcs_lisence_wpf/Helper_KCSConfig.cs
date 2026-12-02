using System;
using System.Collections;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using KIbNTecsUKnQxa7tpfG;
using Microsoft.VisualBasic.CompilerServices;
using auxTjW0gm1AKlqCDAZy;
using kcs_common;

namespace kcs_lisence_wpf;

[StandardModule]
public sealed class Helper_KCSConfig
{
	private static Helper_KCSConfig cpxBFUwEUnWpt9MyHeIT;

	public static void File_Save_KCS_Config()
	{
		int num = 4;
		bool flag = default;
		StreamWriter streamWriter = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 0;
					case 5:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 2;
						continue;
					case 1:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 7;
						}
						continue;
					case 3:
						break;
					case 4:
						text = MZI0sM9ZJT();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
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
			flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
			num = 13;
		}
	}

	public static void File_Load_KCS_Config()
	{
		int num = 3;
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
						if (num2 != 14)
						{
							goto end_IL_0014;
						}
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						goto case 0;
					case 1:
						try
						{
							string text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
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
								case 0:
									break;
								case 1:
									goto end_IL_009b;
								}
								JsG0almvhd(text);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num4 = 3;
								}
								continue;
								end_IL_009b:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num6 = 7;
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
									goto case 0;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 2;
									continue;
								case 1:
									uWI0ei4GOA();
									num6 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
									{
										num6 = 0;
									}
									continue;
								case 2:
									break;
								}
								break;
							}
						}
						goto case 2;
					case 7:
						return;
					case 3:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num = 14;
						break;
					case 5:
					case 6:
						streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
						num = 4;
						break;
					case 0:
						uWI0ei4GOA();
						num = 7;
						break;
					case 4:
						return;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 995)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	private static string aNM0EHoR4H()
	{
		int num = 18;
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
							goto case 16;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3B23 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B7F6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 2;
						}
						continue;
					case 20:
						result = zWN7G1cfgblw7gyMPhh.S2NcaSIbIy(arrayList);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5EBCE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B6EC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCABB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2F768 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 11;
						break;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA50F1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A2CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 35;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6CCA4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
						{
							num3 = 13;
						}
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6261E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAFE7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 9;
						}
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720407C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46A47D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 37;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BCFA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F397BB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 9;
						}
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAC727 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
					case 10:
						return result;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D486D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 17;
						}
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBECA0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B945BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A698B0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 36;
						}
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010BC0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79535569 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448FCD2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE94920 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
						{
							num3 = 25;
						}
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47204200 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 14;
						}
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1127608116 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262896 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 40;
						break;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0F02D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), xGVIgo0vrRExcoP8FSB.eoa0UNd2Ob(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B2369 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54))), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 6;
						}
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x154098D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A998 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B33D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 5;
						}
						continue;
					case 18:
						arrayList = new ArrayList();
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 35;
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

	private static void Dr50D6Phe9(object P_0)
	{
		int num = 1;
		bool flag2 = default;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num7 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_value = default;
		uint num5 = default;
		string data_tag = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = default;
		int num9 = default;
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
							goto case 2;
						}
						return;
					case 2:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
						{
							num = 12;
						}
						break;
					case 5:
						flag2 = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale == 0;
						num3 = 4;
						continue;
					case 1:
						arrayList = zWN7G1cfgblw7gyMPhh.hVBcev1kk3(P_0);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 12;
						}
						continue;
					case 3:
						return;
					case 4:
						if (!flag2)
						{
							num = 3;
							break;
						}
						goto case 2;
					case 0:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 190;
							while (true)
							{
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2;
								int num6;
								switch (num4)
								{
								default:
									if (num7 != 236)
									{
										if (num7 == 1216)
										{
											goto IL_0110;
										}
										goto case 0;
									}
									sTR_DATA_TAG2 = sTR_DATA_TAG3;
									break;
								case 122:
								case 212:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 57;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
									{
										num4 = 71;
									}
									continue;
								case 9:
									if (num5 != 4128853848u)
									{
										num4 = 205;
										continue;
									}
									goto case 106;
								case 76:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBB702 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 173;
										continue;
									}
									goto case 0;
								case 159:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E99067 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 72;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
										{
											num4 = 144;
										}
										continue;
									}
									goto case 0;
								case 110:
								case 128:
									if (num5 > 507962101)
									{
										num4 = 26;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
										{
											num4 = 195;
										}
										continue;
									}
									goto case 148;
								case 42:
								case 46:
									if (num5 != 507962101)
									{
										num4 = 172;
										continue;
									}
									goto case 130;
								case 115:
									clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = xGVIgo0vrRExcoP8FSB.XE60dnUYJM(data_value, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DD50E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea));
									num4 = 171;
									continue;
								case 157:
								case 188:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 18;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
									{
										num4 = 70;
									}
									continue;
								case 126:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE09BF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 74;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
										{
											num4 = 119;
										}
										continue;
									}
									goto case 83;
								case 209:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 224;
									continue;
								case 8:
								case 107:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 100;
									continue;
								case 31:
									clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 209;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
									{
										num4 = 47;
									}
									continue;
								case 32:
									if (num5 > 3571724998u)
									{
										num4 = 40;
										continue;
									}
									goto case 74;
								case 93:
								case 154:
									if (num5 != 3848156729u)
									{
										num4 = 158;
										continue;
									}
									goto case 27;
								case 134:
									if (num5 != 1810848762)
									{
										num4 = 116;
										continue;
									}
									goto case 80;
								case 80:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881234 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 183;
										continue;
									}
									goto case 146;
								case 50:
								case 82:
									if (num5 != 1210985884)
									{
										num4 = 145;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
										{
											num4 = 96;
										}
										continue;
									}
									goto case 102;
								case 43:
								case 182:
									clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = data_value;
									num4 = 223;
									continue;
								case 0:
								case 1:
								case 3:
								case 5:
								case 12:
								case 13:
								case 15:
								case 19:
								case 20:
								case 24:
								case 25:
								case 28:
								case 34:
								case 36:
								case 38:
								case 47:
								case 51:
								case 53:
								case 54:
								case 56:
								case 57:
								case 59:
								case 64:
								case 65:
								case 70:
								case 71:
								case 81:
								case 84:
								case 87:
								case 90:
								case 95:
								case 96:
								case 99:
								case 100:
								case 104:
								case 105:
								case 108:
								case 113:
								case 119:
								case 123:
								case 127:
								case 135:
								case 136:
								case 137:
								case 139:
								case 143:
								case 152:
								case 153:
								case 156:
								case 160:
								case 162:
								case 164:
								case 166:
								case 167:
								case 170:
								case 171:
								case 172:
								case 174:
								case 177:
								case 180:
								case 183:
								case 184:
								case 185:
								case 186:
								case 187:
								case 190:
								case 194:
								case 196:
								case 198:
								case 202:
								case 206:
								case 211:
								case 214:
								case 218:
								case 222:
								case 223:
								case 224:
								case 227:
								case 228:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 62;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
									{
										num4 = 155;
									}
									continue;
								case 61:
									if (num5 != 4135861428u)
									{
										num4 = 117;
										continue;
									}
									goto case 22;
								case 151:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171ECCAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 25;
										continue;
									}
									goto case 141;
								case 203:
								case 217:
									if (num5 != 250965205)
									{
										num4 = 225;
										continue;
									}
									goto case 208;
								case 142:
									if (num5 <= 3918033043u)
									{
										num6 = 32;
										goto IL_010c;
									}
									goto case 118;
								case 21:
									sTR_DATA_TAG3 = default;
									num6 = 154;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
									{
										num6 = 236;
									}
									goto IL_010c;
								case 120:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num4 = 81;
									}
									continue;
								case 69:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 108;
									continue;
								case 176:
								case 210:
									if (num5 != 1603194788)
									{
										num4 = 114;
										continue;
									}
									goto case 18;
								case 138:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B91DC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 87;
										continue;
									}
									goto case 201;
								case 48:
								case 158:
									if (num5 != 3918033043u)
									{
										num4 = 218;
										continue;
									}
									goto case 151;
								case 62:
								case 199:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 206;
									continue;
								case 146:
									clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = data_value;
									num4 = 99;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
									{
										num4 = 145;
									}
									continue;
								case 78:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFDB2D9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 43;
										continue;
									}
									goto case 0;
								case 133:
									if (num5 > 3981646622u)
									{
										num4 = 131;
										continue;
									}
									goto case 33;
								case 89:
									clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 177;
									continue;
								case 7:
								case 88:
									if (num5 > 1917027698)
									{
										num4 = 178;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
										{
											num4 = 91;
										}
										continue;
									}
									goto case 134;
								case 52:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9B8D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 65;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
										{
											num4 = 106;
										}
										continue;
									}
									goto case 2;
								case 4:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1076077289 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 153;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
										{
											num4 = 38;
										}
										continue;
									}
									goto case 120;
								case 114:
								case 140:
									if (num5 != 1699924795)
									{
										num4 = 202;
										continue;
									}
									goto case 103;
								case 148:
									if (num5 != 495837944)
									{
										num4 = 42;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
										{
											num4 = 150;
										}
										continue;
									}
									goto case 58;
								case 44:
									clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 57;
									continue;
								case 169:
									clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 64;
									continue;
								case 189:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x154067A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 220;
										continue;
									}
									goto case 0;
								case 165:
									if (num5 != 1408221834)
									{
										num4 = 72;
										continue;
									}
									goto case 76;
								case 116:
								case 132:
									if (num5 != 1917027698)
									{
										num4 = 38;
										continue;
									}
									goto case 14;
								case 18:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -22770620 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
										{
											num4 = 41;
										}
										continue;
									}
									goto case 163;
								case 6:
									clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 104;
									continue;
								case 26:
								case 173:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 152;
									continue;
								case 129:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE062A0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 127;
										continue;
									}
									goto case 6;
								case 106:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0ACBC9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 194;
										continue;
									}
									goto case 207;
								case 216:
									if (num5 > 1488217776)
									{
										num4 = 210;
										continue;
									}
									goto case 165;
								case 58:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE94BA0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 107;
										continue;
									}
									goto case 0;
								case 150:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D3970 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 60;
									continue;
								case 102:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -406411788 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 53;
										continue;
									}
									goto case 69;
								case 17:
								case 181:
									if (num5 != 4084618138u)
									{
										num4 = 167;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
										{
											num4 = 47;
										}
										continue;
									}
									goto case 191;
								case 29:
									if (num5 <= 2226663794u)
									{
										num4 = 63;
										continue;
									}
									goto case 142;
								case 11:
								case 45:
									if (num5 != 3209024052u)
									{
										num4 = 35;
										continue;
									}
									goto case 97;
								case 109:
								case 144:
									clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = data_value;
									num4 = 214;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
									{
										num4 = 196;
									}
									continue;
								case 86:
								case 131:
									if (num5 != 4067840519u)
									{
										num4 = 181;
										continue;
									}
									goto case 197;
								case 213:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x2F061D78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num6 = 157;
									goto IL_010c;
								case 111:
									if (num5 != 234860177)
									{
										num4 = 203;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
										{
											num4 = 154;
										}
										continue;
									}
									goto case 75;
								case 200:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 184;
									continue;
								case 117:
								case 193:
									if (num5 != 4274230581u)
									{
										num4 = 170;
										continue;
									}
									goto case 150;
								case 72:
								case 121:
									if (num5 != 1488217776)
									{
										num4 = 160;
										continue;
									}
									goto case 213;
								case 77:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 56;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
									{
										num4 = 0;
									}
									continue;
								case 149:
									if (num5 != 3628602321u)
									{
										num4 = 67;
										continue;
									}
									goto case 52;
								case 37:
								case 195:
									if (num5 != 1019714528)
									{
										num4 = 82;
										continue;
									}
									goto case 23;
								case 73:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8701540 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 34;
										continue;
									}
									goto case 55;
								case 101:
								case 220:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 136;
									continue;
								case 49:
									data_value = sTR_DATA_TAG.data_value;
									num4 = 94;
									continue;
								case 74:
									if (num5 > 3015179753u)
									{
										num4 = 45;
										continue;
									}
									goto case 41;
								case 215:
									if (num5 > 1699924795)
									{
										num4 = 40;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
										{
											num4 = 7;
										}
										continue;
									}
									goto case 216;
								case 55:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 123;
									continue;
								case 85:
									if (num5 <= 4131618605u)
									{
										num4 = 9;
										continue;
									}
									goto case 61;
								case 39:
								case 91:
									if (num5 != 2161423890u)
									{
										num6 = 112;
										goto IL_010c;
									}
									goto case 126;
								case 97:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552428 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 105;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
										{
											num4 = 44;
										}
										continue;
									}
									goto case 44;
								case 207:
									clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 135;
									continue;
								case 197:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF64D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 85;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
									{
										num4 = 161;
									}
									continue;
								case 63:
									if (num5 <= 1210985884)
									{
										num6 = 178;
										goto IL_010c;
									}
									goto case 215;
								case 27:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010AAE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 50;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
										{
											num4 = 84;
										}
										continue;
									}
									goto case 169;
								case 125:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 198;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num4 = 8;
									}
									continue;
								case 66:
								case 204:
									clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD = Helper_String.KCS_StringToBoolean(data_value);
									num4 = 211;
									continue;
								case 145:
								case 205:
									if (num5 != 4131618605u)
									{
										num6 = 95;
										goto IL_010c;
									}
									goto case 73;
								case 14:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5EB56 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 166;
										continue;
									}
									goto case 200;
								case 41:
									if (num5 != 2511802894u)
									{
										num4 = 168;
										continue;
									}
									goto case 129;
								case 35:
								case 79:
									if (num5 != 3571724998u)
									{
										num4 = 15;
										continue;
									}
									goto case 78;
								case 40:
								case 92:
									if (num5 > 3641832461u)
									{
										num4 = 154;
										continue;
									}
									goto case 149;
								case 16:
								case 168:
									if (num5 != 3015179753u)
									{
										num4 = 227;
										continue;
									}
									goto case 189;
								case 67:
								case 68:
									if (num5 != 3641832461u)
									{
										num4 = 113;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
										{
											num4 = 232;
										}
										continue;
									}
									goto case 4;
								case 201:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num4 = 224;
									}
									continue;
								case 124:
									num5 = _003CPrivateImplementationDetails_003E_007BD78B3574_002D1B74_002DF358_002DA5B3_002D6E691241A51D_007D.ComputeStringHash(data_tag);
									num4 = 29;
									continue;
								case 98:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x44C38908 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num6 = 199;
									goto IL_010c;
								case 178:
									if (num5 > 459820497)
									{
										num4 = 46;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
										{
											num4 = 110;
										}
										continue;
									}
									goto case 111;
								case 33:
									if (num5 != 3973734394u)
									{
										num4 = 221;
										continue;
									}
									goto case 138;
								case 191:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E992FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 162;
										continue;
									}
									goto case 125;
								case 22:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4D1C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 41;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
										{
											num4 = 54;
										}
										continue;
									}
									goto case 89;
								case 118:
									if (num5 <= 4084618138u)
									{
										num4 = 191;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
										{
											num4 = 133;
										}
										continue;
									}
									goto case 85;
								case 208:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06036 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 186;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
										{
											num4 = 170;
										}
										continue;
									}
									goto case 115;
								case 155:
									if (!flag)
									{
										num4 = 226;
										continue;
									}
									goto case 192;
								case 30:
								case 60:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = Helper_String.KCS_StringToInteger(data_value);
									num4 = 196;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num4 = 89;
									}
									continue;
								case 179:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06316 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 66;
									continue;
								case 141:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num6 = 59;
									goto IL_010c;
								case 83:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
									{
										num4 = 119;
									}
									continue;
								case 103:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6CFC6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 137;
										continue;
									}
									goto case 77;
								case 130:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7687B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 12;
										continue;
									}
									goto case 209;
								case 175:
								case 225:
									if (num5 != 459820497)
									{
										num4 = 164;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
										{
											num4 = 20;
										}
										continue;
									}
									goto case 98;
								case 10:
								case 161:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num6 = 185;
									goto IL_010c;
								case 23:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE94B6C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
									{
										num4 = 212;
									}
									continue;
								case 147:
								case 221:
									if (num5 != 3981646622u)
									{
										num4 = 36;
										continue;
									}
									goto case 159;
								case 112:
								case 219:
									if (num5 != 2226663794u)
									{
										num4 = 187;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
										{
											num4 = 195;
										}
										continue;
									}
									goto case 179;
								case 163:
									clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 28;
									continue;
								case 2:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 210;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
									{
										num4 = 51;
									}
									continue;
								case 75:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51674 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 188;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
										{
											num4 = 139;
										}
										continue;
									}
									goto case 31;
								case 94:
									data_tag = sTR_DATA_TAG.data_tag;
									num4 = 124;
									continue;
								case 192:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num4 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
										{
											num4 = 138;
										}
										continue;
									}
									sTR_DATA_TAG2 = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									break;
								}
								case 226:
									goto end_IL_0114;
									IL_010c:
									num7 = num6;
									goto IL_0110;
									IL_0110:
									num4 = num7;
									continue;
								}
								sTR_DATA_TAG = sTR_DATA_TAG2;
								num4 = 49;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
								{
									num4 = 111;
								}
								continue;
								end_IL_0114:
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num8 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num8 = 0;
								}
								while (true)
								{
									switch (num8)
									{
									default:
										if (num9 == 989)
										{
											num8 = num9;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_20b1;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num8 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
									{
										num8 = 1;
									}
									continue;
									end_IL_20b1:
									break;
								}
							}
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

	private static void TpE0RofOxt(object P_0)
	{
		int num = 2;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num5 = default;
		uint num4 = default;
		string data_tag = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		bool flag = default;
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
						goto end_IL_0014;
					}
					goto case 1;
				case 0:
					return;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 88;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 157;
						}
						while (true)
						{
							int num6;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							case 196:
								return;
							default:
								if (num5 != 326)
								{
									if (num5 == 1306)
									{
										goto IL_0075;
									}
									goto case 208;
								}
								goto case 275;
							case 42:
							case 53:
								if (num4 != 2846604461u)
								{
									num3 = 127;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
									{
										num3 = 289;
									}
									continue;
								}
								goto case 208;
							case 202:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0ACE93 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num6 = 326;
									goto IL_0071;
								}
								goto case 0;
							case 206:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20DAC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 303;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
								{
									num3 = 8;
								}
								continue;
							case 40:
							case 96:
								if (num4 != 547625970)
								{
									num3 = 274;
									continue;
								}
								goto case 17;
							case 169:
							case 296:
								if (num4 != 2311736045u)
								{
									num3 = 54;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
									{
										num3 = 119;
									}
									continue;
								}
								goto case 198;
							case 270:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B940B2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 32;
									continue;
								}
								goto case 0;
							case 264:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285521C8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 45;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
									{
										num3 = 56;
									}
									continue;
								}
								goto case 29;
							case 262:
								clsSYS_VAR.SYS_L_XREF_LOCK = data_value;
								num3 = 171;
								continue;
							case 95:
							case 315:
								clsSYS_VAR.SYS_L_TEXT_TMC = data_value;
								num3 = 135;
								continue;
							case 187:
							case 313:
								if (num4 != 3561039278u)
								{
									num3 = 272;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
									{
										num3 = 61;
									}
									continue;
								}
								goto case 270;
							case 199:
								clsSYS_VAR.SYS_L_AXIS_SUB = data_value;
								num3 = 305;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
								{
									num3 = 0;
								}
								continue;
							case 54:
							case 105:
								clsSYS_VAR.SYS_L_TEXT_THCT = data_value;
								num3 = 55;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
								{
									num3 = 112;
								}
								continue;
							case 7:
							case 113:
								clsSYS_VAR.SYS_L_STEEL_SNODE = data_value;
								num3 = 142;
								continue;
							case 104:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E96B95 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 141;
									continue;
								}
								goto case 0;
							case 166:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94C3A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 75;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
									{
										num3 = 117;
									}
									continue;
								}
								goto case 0;
							case 208:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1ACDC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num6 = 105;
									goto IL_0071;
								}
								goto case 0;
							case 172:
							case 273:
								if (num4 != 1038360843)
								{
									num3 = 239;
									continue;
								}
								goto case 178;
							case 32:
							case 91:
								clsSYS_VAR.SYS_L_COLUMN_FINISH = data_value;
								num3 = 228;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
								{
									num3 = 65;
								}
								continue;
							case 165:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 48;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
								{
									num3 = 80;
								}
								continue;
							case 272:
								if (num4 > 990405587)
								{
									num3 = 36;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
									{
										num3 = 273;
									}
									continue;
								}
								goto case 234;
							case 45:
							case 241:
								if (num4 != 1091979532)
								{
									num3 = 195;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
									{
										num3 = 108;
									}
									continue;
								}
								goto case 261;
							case 2:
							case 12:
								if (num4 != 2115520177)
								{
									num3 = 316;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num3 = 41;
									}
									continue;
								}
								goto case 278;
							case 239:
							case 254:
								if (num4 != 1054065343)
								{
									num3 = 45;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
									{
										num3 = 155;
									}
									continue;
								}
								goto case 235;
							case 213:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x1697488D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 263;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
								{
									num3 = 315;
								}
								continue;
							case 72:
							case 305:
								clsSYS_VAR.SYS_L_HATCH_COLUMN = data_value;
								num3 = 237;
								continue;
							case 198:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B30A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 20;
									continue;
								}
								goto case 127;
							case 248:
								if (num4 != 3263097709u)
								{
									num3 = 215;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
									{
										num3 = 136;
									}
									continue;
								}
								goto case 140;
							case 31:
							case 117:
								clsSYS_VAR.SYS_L_TEXT_BANVE_SO = data_value;
								num3 = 98;
								continue;
							case 101:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AF50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 276;
									continue;
								}
								goto case 0;
							case 133:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x2410AA3E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 16;
									continue;
								}
								goto case 125;
							case 247:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x480590E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 310;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num3 = 69;
									}
									continue;
								}
								goto case 0;
							case 168:
							case 317:
								if (num4 != 542307454)
								{
									num3 = 96;
									continue;
								}
								goto case 230;
							case 36:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AEE6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 287;
									continue;
								}
								goto case 137;
							case 278:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4959 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 156;
									continue;
								}
								goto case 0;
							case 11:
								if (num4 != 2587361394u)
								{
									num3 = 42;
									continue;
								}
								goto case 148;
							case 243:
								clsSYS_VAR.SYS_L_XREF = data_value;
								num3 = 286;
								continue;
							case 203:
								if (num4 > 1379039052)
								{
									num3 = 221;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
									{
										num3 = 244;
									}
									continue;
								}
								goto case 47;
							case 143:
							case 194:
								if (num4 != 1325646115)
								{
									num3 = 145;
									continue;
								}
								goto case 101;
							case 78:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B45A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 80;
									continue;
								}
								goto case 199;
							case 17:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06384 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 23;
									continue;
								}
								goto case 205;
							case 62:
							case 210:
								if (num4 != 2229802472u)
								{
									num3 = 296;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
									{
										num3 = 298;
									}
									continue;
								}
								goto case 28;
							case 79:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F368DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 159;
									continue;
								}
								goto case 221;
							case 201:
							case 274:
								if (num4 != 598560193)
								{
									num3 = 134;
									continue;
								}
								goto case 37;
							case 288:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62E24 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 162;
									continue;
								}
								goto case 0;
							case 271:
							case 307:
								if (num4 != 3802249638u)
								{
									num3 = 257;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num3 = 40;
									}
									continue;
								}
								goto case 90;
							case 205:
								clsSYS_VAR.SYS_L_AXIS_LABEL = data_value;
								num3 = 251;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num3 = 77;
								}
								continue;
							case 100:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36B19 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 184;
								continue;
							case 275:
								clsSYS_VAR.SYS_L_CHI = data_value;
								num3 = 124;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
								{
									num3 = 179;
								}
								continue;
							case 149:
							case 160:
								if (num4 != 1727270021)
								{
									num3 = 277;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
									{
										num3 = 271;
									}
									continue;
								}
								goto case 89;
							case 152:
								if (num4 != 1617144915)
								{
									num3 = 82;
									continue;
								}
								goto case 246;
							case 276:
							case 299:
								clsSYS_VAR.SYS_L_COMMENT = data_value;
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
								{
									num3 = 129;
								}
								continue;
							case 48:
								num4 = _003CPrivateImplementationDetails_003E_007BD78B3574_002D1B74_002DF358_002DA5B3_002D6E691241A51D_007D.ComputeStringHash(data_tag);
								num6 = 203;
								goto IL_0071;
							case 57:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B947 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 229;
									continue;
								}
								goto case 262;
							case 38:
							case 204:
								if (num4 != 3219029622u)
								{
									num3 = 179;
									continue;
								}
								goto case 78;
							case 192:
								if (!flag)
								{
									num3 = 196;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
									{
										num3 = 169;
									}
									continue;
								}
								goto case 265;
							case 0:
							case 4:
							case 5:
							case 9:
							case 10:
							case 13:
							case 16:
							case 18:
							case 20:
							case 21:
							case 23:
							case 24:
							case 25:
							case 26:
							case 27:
							case 39:
							case 43:
							case 46:
							case 49:
							case 50:
							case 51:
							case 55:
							case 56:
							case 60:
							case 61:
							case 63:
							case 71:
							case 73:
							case 77:
							case 80:
							case 85:
							case 88:
							case 98:
							case 108:
							case 112:
							case 118:
							case 119:
							case 120:
							case 122:
							case 124:
							case 126:
							case 128:
							case 129:
							case 131:
							case 132:
							case 134:
							case 135:
							case 138:
							case 142:
							case 144:
							case 157:
							case 159:
							case 161:
							case 164:
							case 167:
							case 171:
							case 173:
							case 174:
							case 176:
							case 180:
							case 185:
							case 186:
							case 200:
							case 209:
							case 212:
							case 214:
							case 216:
							case 222:
							case 223:
							case 224:
							case 226:
							case 228:
							case 229:
							case 231:
							case 233:
							case 237:
							case 240:
							case 250:
							case 251:
							case 253:
							case 256:
							case 259:
							case 263:
							case 269:
							case 277:
							case 279:
							case 280:
							case 282:
							case 284:
							case 286:
							case 287:
							case 289:
							case 290:
							case 291:
							case 292:
							case 295:
							case 297:
							case 300:
							case 302:
							case 304:
							case 311:
							case 312:
							case 316:
							case 318:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 192;
								continue;
							case 301:
							case 306:
								if (num4 != 3173537809u)
								{
									num3 = 204;
									continue;
								}
								goto case 93;
							case 74:
							case 219:
								if (num4 > 2115520177)
								{
									num3 = 262;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
									{
										num3 = 84;
									}
									continue;
								}
								goto case 41;
							case 33:
							case 136:
								if (num4 != 3336219793u)
								{
									num3 = 313;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
									{
										num3 = 97;
									}
									continue;
								}
								goto case 36;
							case 175:
								if (num4 > 438639236)
								{
									num3 = 168;
									continue;
								}
								goto case 283;
							case 34:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87012BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 153;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num3 = 1;
									}
									continue;
								}
								goto case 0;
							case 8:
							case 245:
								clsSYS_VAR.SYS_L_BEAM = data_value;
								num3 = 290;
								continue;
							case 267:
								if (num4 != 1428043137)
								{
									num3 = 258;
									continue;
								}
								goto case 104;
							case 93:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D26B8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 224;
									continue;
								}
								goto case 14;
							case 28:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AE40 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 193;
									continue;
								}
								goto case 0;
							case 141:
							case 260:
								clsSYS_VAR.SYS_L_STEEL_TOP = data_value;
								num3 = 25;
								continue;
							case 125:
								clsSYS_VAR.SYS_L_PILE = data_value;
								num3 = 318;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
								{
									num3 = 239;
								}
								continue;
							case 76:
								if (num4 > 1727270021)
								{
									num3 = 219;
									continue;
								}
								goto case 110;
							case 47:
								if (num4 > 598560193)
								{
									num3 = 52;
									continue;
								}
								goto case 188;
							case 150:
							case 181:
								if (num4 != 4230679885u)
								{
									num3 = 233;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
									{
										num3 = 43;
									}
									continue;
								}
								goto case 206;
							case 37:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A513D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num6 = 8;
									goto IL_0071;
								}
								goto case 0;
							case 249:
								data_value = sTR_DATA_TAG3.data_value;
								num6 = 165;
								goto IL_0071;
							case 75:
							case 257:
								if (num4 != 3846027420u)
								{
									num3 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
									{
										num3 = 181;
									}
									continue;
								}
								goto case 79;
							case 109:
							case 258:
								if (num4 != 1576195119)
								{
									num3 = 26;
									continue;
								}
								goto case 59;
							case 188:
								if (num4 <= 398315818)
								{
									num3 = 115;
									continue;
								}
								goto case 175;
							case 22:
							case 197:
								if (num4 != 1160825027)
								{
									num3 = 194;
									continue;
								}
								goto case 309;
							case 106:
								clsSYS_VAR.SYS_L_HIDDEN = data_value;
								num3 = 5;
								continue;
							case 35:
							case 130:
								clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = data_value;
								num3 = 269;
								continue;
							case 1:
							case 211:
								clsSYS_VAR.SYS_L_SSD_HIDDEN = data_value;
								num3 = 164;
								continue;
							case 158:
							case 227:
								clsSYS_VAR.SYS_L_STEEL_BOTTOM = data_value;
								num3 = 263;
								continue;
							case 3:
							case 82:
								if (num4 != 1718781314)
								{
									num3 = 160;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
									{
										num3 = 188;
									}
									continue;
								}
								goto case 86;
							case 294:
								clsSYS_VAR.SYS_L_TEXT_SLCK = data_value;
								num3 = 312;
								continue;
							case 14:
								clsSYS_VAR.SYS_L_HATCH_PILE = data_value;
								num3 = 21;
								continue;
							case 145:
							case 177:
								if (num4 != 1379039052)
								{
									num3 = 50;
									continue;
								}
								goto case 202;
							case 41:
								if (num4 != 1754691752)
								{
									num3 = 218;
									continue;
								}
								goto case 232;
							case 81:
							case 179:
								if (num4 != 3238615497u)
								{
									num3 = 85;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
									{
										num3 = 10;
									}
									continue;
								}
								goto case 64;
							case 64:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010FAA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
								{
									num3 = 90;
								}
								continue;
							case 242:
							case 244:
								if (num4 > 2311736045u)
								{
									num3 = 92;
									continue;
								}
								goto case 76;
							case 255:
							case 308:
								if (num4 != 398315818)
								{
									num3 = 9;
									continue;
								}
								goto case 285;
							case 236:
								if (num4 > 3561039278u)
								{
									num6 = 307;
									goto IL_0071;
								}
								goto case 248;
							case 84:
							case 268:
								if (num4 != 2160869982u)
								{
									num3 = 62;
									continue;
								}
								goto case 189;
							case 107:
								if (num4 > 2846604461u)
								{
									num3 = 306;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
									{
										num3 = 302;
									}
									continue;
								}
								goto case 11;
							case 178:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A39C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 226;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
									{
										num3 = 86;
									}
									continue;
								}
								goto case 243;
							case 189:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20E6E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 155;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
									{
										num3 = 223;
									}
									continue;
								}
								goto case 293;
							case 148:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE945F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 190;
								continue;
							case 44:
							case 220:
								clsSYS_VAR.SYS_L_THONGKE_THIN = data_value;
								num3 = 291;
								continue;
							case 309:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21194DD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 69;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
									{
										num3 = 314;
									}
									continue;
								}
								goto case 0;
							case 215:
							case 266:
								clsSYS_VAR.SYS_L_LANH_TO = data_value;
								num3 = 118;
								continue;
							case 94:
								clsSYS_VAR.SYS_L_TEXT_TCK = data_value;
								num3 = 277;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
								{
									num3 = 71;
								}
								continue;
							case 261:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3680F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 135;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
									{
										num3 = 282;
									}
									continue;
								}
								goto case 111;
							case 137:
								clsSYS_VAR.SYS_L_KHONG_IN = data_value;
								num3 = 77;
								continue;
							case 6:
							case 207:
								if (num4 != 384605320)
								{
									num6 = 255;
									goto IL_0071;
								}
								goto case 247;
							case 230:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC373 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 63;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
									{
										num3 = 8;
									}
									continue;
								}
								goto case 298;
							case 66:
							case 184:
								clsSYS_VAR.SYS_L_WALL = data_value;
								num3 = 240;
								continue;
							case 285:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AE90 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 272;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
								{
									num3 = 35;
								}
								continue;
							case 69:
							case 170:
								clsSYS_VAR.SYS_L_AXIS = data_value;
								num6 = 49;
								goto IL_0071;
							case 102:
								sTR_DATA_TAG2 = default;
								num3 = 182;
								continue;
							case 147:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B0A6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 161;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
									{
										num3 = 207;
									}
									continue;
								}
								goto case 94;
							case 234:
								if (num4 != 863828822)
								{
									num3 = 191;
									continue;
								}
								goto case 213;
							case 90:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881652 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 185;
									continue;
								}
								goto case 106;
							case 298:
								clsSYS_VAR.SYS_L_Plotter_Block = data_value;
								num3 = 205;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
								{
									num3 = 51;
								}
								continue;
							case 87:
							case 153:
								clsSYS_VAR.SYS_L_SOTHEP_TEXT = data_value;
								num3 = 259;
								continue;
							case 30:
							case 191:
								if (num4 != 990405587)
								{
									num3 = 192;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
									{
										num3 = 180;
									}
									continue;
								}
								goto case 57;
							case 140:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F6D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 227;
								continue;
							case 193:
							case 217:
								clsSYS_VAR.SYS_L_SSD = data_value;
								num3 = 231;
								continue;
							case 232:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F770CE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 18;
									continue;
								}
								goto case 314;
							case 154:
								clsSYS_VAR.SYS_L_TEXT_TMCS = data_value;
								num3 = 297;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
								{
									num3 = 121;
								}
								continue;
							case 252:
							case 310:
								clsSYS_VAR.SYS_L_THONGKE = data_value;
								num3 = 128;
								continue;
							case 86:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FCB1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 220;
								continue;
							case 151:
							case 281:
								if (num4 != 376073992)
								{
									num3 = 207;
									continue;
								}
								goto case 70;
							case 58:
							case 92:
								if (num4 <= 3238615497u)
								{
									num3 = 107;
									continue;
								}
								goto case 236;
							case 111:
								clsSYS_VAR.SYS_L_HATCH = data_value;
								num3 = 250;
								continue;
							case 65:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285522C4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
									{
										num3 = 200;
									}
									continue;
								}
								goto case 154;
							case 183:
							case 303:
								clsSYS_VAR.SYS_L_STEEL = data_value;
								num3 = 299;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num3 = 173;
								}
								continue;
							case 29:
								clsSYS_VAR.SYS_L_COLUMN = data_value;
								num3 = 157;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
								{
									num3 = 190;
								}
								continue;
							case 67:
							case 195:
								clsSYS_VAR.SYS_L_AXIS_CIRCLE = data_value;
								num3 = 216;
								continue;
							case 97:
							case 218:
								if (num4 != 2053870041)
								{
									num3 = 2;
									continue;
								}
								goto case 34;
							case 127:
								clsSYS_VAR.SYS_L_TEXT = data_value;
								num3 = 295;
								continue;
							case 59:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE94B24 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 126;
									continue;
								}
								goto case 294;
							case 246:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20F98 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 78;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
								{
									num3 = 305;
								}
								continue;
							case 15:
								if (num4 != 1115704526)
								{
									num3 = 78;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
									{
										num3 = 114;
									}
									continue;
								}
								goto case 133;
							case 110:
								if (num4 <= 1576195119)
								{
									num3 = 267;
									continue;
								}
								goto case 152;
							case 89:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7713A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 266;
								continue;
							case 19:
							case 156:
								clsSYS_VAR.SYS_L_STIRRUP = data_value;
								num3 = 174;
								continue;
							case 103:
							case 114:
								if (num4 != 1119195468)
								{
									num3 = 68;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
									{
										num3 = 316;
									}
									continue;
								}
								goto case 288;
							case 115:
								if (num4 > 314517727)
								{
									num3 = 151;
									continue;
								}
								goto case 83;
							case 314:
								clsSYS_VAR.SYS_L_DIM = data_value;
								num3 = 222;
								continue;
							case 235:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1522 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 227;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
								{
									num3 = 7;
								}
								continue;
							case 155:
							case 190:
								clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = data_value;
								num3 = 132;
								continue;
							case 68:
							case 238:
								if (num4 != 1131284988)
								{
									num3 = 176;
									continue;
								}
								goto case 147;
							case 83:
								if (num4 != 66551838)
								{
									num3 = 135;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
									{
										num3 = 121;
									}
									continue;
								}
								goto case 100;
							case 221:
								clsSYS_VAR.SYS_L_BORDER = data_value;
								num3 = 53;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
								{
									num3 = 209;
								}
								continue;
							case 116:
							case 225:
								if (num4 != 438639236)
								{
									num3 = 177;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
									{
										num3 = 60;
									}
									continue;
								}
								goto case 264;
							case 293:
								clsSYS_VAR.SYS_L_STEEL_HIDDEN = data_value;
								num3 = 24;
								continue;
							case 52:
							case 123:
								if (num4 > 1091979532)
								{
									num3 = 163;
									continue;
								}
								goto case 272;
							case 99:
							case 162:
								clsSYS_VAR.SYS_L_Plotter = data_value;
								num3 = 300;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
								{
									num3 = 96;
								}
								continue;
							case 70:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540661D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 195;
								continue;
							case 283:
								if (num4 != 426588853)
								{
									num3 = 225;
									continue;
								}
								goto case 166;
							case 139:
							case 163:
								if (num4 > 1131284988)
								{
									num3 = 22;
									continue;
								}
								goto case 15;
							case 121:
							case 146:
								if (num4 != 314517727)
								{
									num3 = 304;
									continue;
								}
								goto case 65;
							case 265:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 102;
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 182:
								{
									sTR_DATA_TAG = sTR_DATA_TAG2;
									break;
								}
								IL_0071:
								num5 = num6;
								goto IL_0075;
								IL_0075:
								num3 = num5;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 249;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num7 = 7;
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
								case 1:
									break;
								case 0:
									goto end_IL_2ba1;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
								{
									num7 = 0;
								}
								continue;
								end_IL_2ba1:
								break;
							}
						}
					}
				case 2:
					arrayList = zWN7G1cfgblw7gyMPhh.hVBcev1kk3(P_0);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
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

	private static string Kb10YF7QIU()
	{
		int num = 32;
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
							goto case 33;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20E36 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), clsSYS_VAR.SYS_L_STEEL_SNODE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 39;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B621AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), clsSYS_VAR.SYS_L_TEXT_TMCS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB17EE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), clsSYS_VAR.SYS_L_COMMENT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801380 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), clsSYS_VAR.SYS_L_XREF), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DCD6A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), clsSYS_VAR.SYS_L_XREF_LOCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 3;
						}
						continue;
					case 38:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E96999 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), clsSYS_VAR.SYS_L_COLUMN_FINISH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCF7F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_DIM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 42;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABE7A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), clsSYS_VAR.SYS_L_SSD_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 36;
						break;
					case 32:
						arrayList = new ArrayList();
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 43;
						}
						continue;
					case 40:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E460D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), clsSYS_VAR.SYS_L_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 38;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20FF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), clsSYS_VAR.SYS_L_THONGKE_THIN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 21;
						}
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20D3A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), clsSYS_VAR.SYS_L_SOTHEP_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 41;
						break;
					case 29:
					case 43:
						return result;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F8CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), clsSYS_VAR.SYS_L_TEXT_BANVE_SO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 21;
						}
						continue;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B34A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), clsSYS_VAR.SYS_L_STEEL_TOP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 34:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997DEC1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), clsSYS_VAR.SYS_L_Plotter), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 37;
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262986 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), clsSYS_VAR.SYS_L_AXIS_LABEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 30;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0ACD85 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), clsSYS_VAR.SYS_L_TEXT_TMC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 15;
						break;
					case 41:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B941AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), clsSYS_VAR.SYS_L_SOTHEP_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480576 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_L_LANH_TO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855230A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), clsSYS_VAR.SYS_L_STIRRUP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77210 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), clsSYS_VAR.SYS_L_STEEL_BOTTOM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 27;
						}
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79003 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), clsSYS_VAR.SYS_L_WALL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 28;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953AAD9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), clsSYS_VAR.SYS_L_BEAM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 41;
						}
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF4F6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), clsSYS_VAR.SYS_L_TEXT_BANVE_TEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6600B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), clsSYS_VAR.SYS_L_HATCH_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -173342610 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), clsSYS_VAR.SYS_L_SSD), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 38;
						}
						continue;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x4E0F1227 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), clsSYS_VAR.SYS_L_STEEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 11;
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1124005300 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_L_THONGKE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 12;
						}
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F5DE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), clsSYS_VAR.SYS_L_KHONG_IN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0F3F1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), clsSYS_VAR.SYS_L_AXIS_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						continue;
					case 44:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4F4B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), clsSYS_VAR.SYS_L_TEXT_TCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 52;
						}
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC2DC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), clsSYS_VAR.SYS_L_HATCH_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 19;
						}
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD49C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), clsSYS_VAR.SYS_L_STEEL_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 52;
						break;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63528 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), clsSYS_VAR.SYS_L_TEXT_THCT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F3D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), clsSYS_VAR.SYS_L_Plotter_Block), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 34;
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B2A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), clsSYS_VAR.SYS_L_AXIS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 32;
						}
						continue;
					case 37:
						result = zWN7G1cfgblw7gyMPhh.S2NcaSIbIy(arrayList);
						num3 = 29;
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9694F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), clsSYS_VAR.SYS_L_CHI), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 40;
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4AA5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), clsSYS_VAR.SYS_L_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 16;
						break;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8E37 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), clsSYS_VAR.SYS_L_AXIS_SUB), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						continue;
					case 35:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x3D260B7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), clsSYS_VAR.SYS_L_BORDER), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 22;
						}
						continue;
					case 45:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51336 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), clsSYS_VAR.SYS_L_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						continue;
					case 42:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953AA25 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), clsSYS_VAR.SYS_L_HATCH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 45;
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E634C2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), clsSYS_VAR.SYS_L_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 19;
						}
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0F6A5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), clsSYS_VAR.SYS_L_TEXT_SLCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 44;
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

	private static string jyy0mJTw0f()
	{
		int num = 1;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						result = zWN7G1cfgblw7gyMPhh.S2NcaSIbIy(arrayList);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						break;
					case 1:
						arrayList = new ArrayList();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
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
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61BB8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), clsSYS_VAR.SYS_TextStyle), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
			{
				num = 10;
			}
		}
	}

	private static void hNp0th6uMX(object P_0)
	{
		int num = 2;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num5 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_value = default;
		int num7 = default;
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
					arrayList = zWN7G1cfgblw7gyMPhh.hVBcev1kk3(P_0);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
					return;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 0;
						}
						while (true)
						{
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							case 10:
								return;
							default:
								if (num5 != 19)
								{
									if (num5 == 999)
									{
										goto IL_009d;
									}
									goto case 0;
								}
								sTR_DATA_TAG2 = default;
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
								{
									num3 = 9;
								}
								continue;
							case 0:
							case 2:
							case 3:
							case 5:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 4;
								continue;
							case 7:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77D0A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
									{
										num3 = 3;
									}
									continue;
								}
								goto case 11;
							case 1:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 7;
								continue;
							case 4:
								if (!flag)
								{
									num3 = 19;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
									{
										num3 = 10;
									}
									continue;
								}
								goto case 8;
							case 11:
								clsSYS_VAR.SYS_TextStyle = data_value;
								num3 = 2;
								continue;
							case 8:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									int num4 = 19;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
									{
										num4 = 8;
									}
									num5 = num4;
									goto IL_009d;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 6:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
								{
									num3 = 19;
								}
								continue;
							case 9:
								{
									sTR_DATA_TAG = sTR_DATA_TAG2;
									break;
								}
								IL_009d:
								num3 = num5;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 6;
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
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
									goto end_IL_02c6;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
								{
									num6 = 0;
								}
								continue;
								end_IL_02c6:
								break;
							}
						}
					}
				}
				break;
			}
		}
	}

	private static string Lpq0qHmLFL()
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
						switch (num2)
						{
						case 992:
							break;
						default:
							goto end_IL_0010;
						case 11:
							goto IL_00f3;
						}
						break;
					case 3:
						result = zWN7G1cfgblw7gyMPhh.S2NcaSIbIy(arrayList);
						num3 = 4;
						continue;
					case 2:
						arrayList = new ArrayList();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						goto end_IL_0010;
					case 0:
					case 4:
						{
							return result;
						}
						IL_00f3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E39C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), clsSYS_VAR.SYS_HatchPattern_BetongLot), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFF4F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), clsSYS_VAR.SYS_HatchPattern_BetongCotThep), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 11;
		}
	}

	private static void kRY0fPqIgj(object P_0)
	{
		int num = 1;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_tag = default;
		bool flag = default;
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
					arrayList = zWN7G1cfgblw7gyMPhh.hVBcev1kk3(P_0);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 3;
						while (true)
						{
							int num5;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num4 != 23)
								{
									if (num4 == 1003)
									{
										goto IL_0087;
									}
									goto case 5;
								}
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
								{
									num3 = 11;
								}
								break;
							case 2:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A2D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 16;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
									{
										num3 = 5;
									}
									break;
								}
								goto case 4;
							case 9:
								if (!flag)
								{
									num3 = 7;
									break;
								}
								goto case 1;
							case 11:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 2;
								break;
							case 10:
								sTR_DATA_TAG2 = default;
								num3 = 23;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
								{
									num3 = 12;
								}
								break;
							case 0:
							case 3:
							case 6:
							case 13:
							case 15:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num5 = 9;
								goto IL_0083;
							case 4:
								clsSYS_VAR.SYS_HatchPattern_BetongCotThep = data_value;
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
								{
									num3 = 15;
								}
								break;
							case 8:
							case 14:
								clsSYS_VAR.SYS_HatchPattern_BetongLot = data_value;
								num3 = 13;
								break;
							case 1:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
									{
										num3 = 4;
									}
									break;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								goto IL_0334;
							}
							case 5:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B6640 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 14;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
								{
									num3 = 16;
								}
								break;
							case 12:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								goto IL_0334;
							case 7:
								return;
								IL_0083:
								num4 = num5;
								goto IL_0087;
								IL_0087:
								num3 = num4;
								break;
								IL_0334:
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								num5 = 23;
								goto IL_0083;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
							{
								num6 = 6;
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
									num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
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
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private static string MZI0sM9ZJT()
	{
		int num = 1;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						text = Lpq0qHmLFL();
						num3 = 3;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF55E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 7:
						text = aNM0EHoR4H();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 12;
						}
						continue;
					case 9:
						text = Kb10YF7QIU();
						num3 = 8;
						continue;
					case 5:
						text = zWN7G1cfgblw7gyMPhh.S2NcaSIbIy(arrayList);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 8;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63BD8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 2:
						break;
					case 4:
					case 10:
						return result;
					case 12:
						text = jyy0mJTw0f();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						arrayList = new ArrayList();
						num3 = 7;
						continue;
					case 6:
						result = text;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
						{
							num3 = 5;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2623F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 12;
						}
						continue;
					case 1:
						text = "";
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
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
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0F9F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 19;
		}
	}

	private static void JsG0almvhd(object P_0)
	{
		int num = 1;
		int num9 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		string data_value = default;
		string data_tag = default;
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
					goto IL_0025;
				case 1:
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					break;
				case 2:
					return;
				}
				goto IL_0059;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0059;
				IL_0059:
				try
				{
					ArrayList arrayList = zWN7G1cfgblw7gyMPhh.hVBcev1kk3(P_0);
					int num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
					{
						num3 = 2;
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
								int num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num4 = 17;
								}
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
												goto IL_00ef;
											}
											goto case 3;
										}
										goto case 1;
									case 17:
										TpE0RofOxt(data_value);
										num4 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
										{
											num4 = 10;
										}
										continue;
									case 19:
										Dr50D6Phe9(data_value);
										num4 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
										{
											num4 = 17;
										}
										continue;
									case 8:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881B00 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											num4 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
											{
												num4 = 21;
											}
											continue;
										}
										goto case 17;
									case 9:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AC313 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											goto case 1;
										}
										num4 = 17;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
										{
											num4 = 7;
										}
										continue;
									case 12:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFFF7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
										{
											num4 = 8;
											continue;
										}
										goto case 19;
									case 16:
										data_value = sTR_DATA_TAG3.data_value;
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
										{
											num4 = 13;
										}
										continue;
									case 13:
										data_tag = sTR_DATA_TAG3.data_tag;
										num6 = 12;
										goto IL_00eb;
									case 22:
										sTR_DATA_TAG2 = default;
										num4 = 20;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
										{
											num4 = 29;
										}
										continue;
									case 3:
									case 6:
										hNp0th6uMX(data_value);
										num6 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
										{
											num6 = 30;
										}
										goto IL_00eb;
									case 11:
										if (!flag)
										{
											num4 = 18;
											continue;
										}
										goto case 5;
									case 0:
									case 7:
										kRY0fPqIgj(data_value);
										num4 = 4;
										continue;
									case 5:
									{
										object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
										if (obj == null)
										{
											num4 = 22;
											continue;
										}
										sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
										break;
									}
									case 21:
										if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04BE18 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
										{
											num4 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
											{
												num4 = 14;
											}
											continue;
										}
										goto case 9;
									case 1:
									case 2:
									case 4:
									case 10:
									case 14:
									case 15:
										flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
										{
											num4 = 15;
										}
										continue;
									case 20:
										sTR_DATA_TAG = sTR_DATA_TAG2;
										break;
									case 18:
										return;
										IL_00eb:
										num5 = num6;
										goto IL_00ef;
										IL_00ef:
										num4 = num5;
										continue;
									}
									sTR_DATA_TAG3 = sTR_DATA_TAG;
									num4 = 28;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num4 = 16;
									}
								}
							}
							finally
							{
								int num7;
								if (!(enumerator is IDisposable))
								{
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
									{
										num7 = 2;
									}
									goto IL_051d;
								}
								goto IL_0550;
								IL_051d:
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											goto IL_0519;
										}
										goto end_IL_051d;
									case 1:
										goto end_IL_051d;
									case 2:
										break;
									case 0:
										goto end_IL_051d;
									}
									goto IL_0550;
									IL_0519:
									num7 = num8;
									continue;
									end_IL_051d:
									break;
								}
								goto end_IL_04e0;
								IL_0550:
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
								{
									num7 = 8;
								}
								goto IL_051d;
								end_IL_04e0:;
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
					int num10 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num10 = 4;
							}
							break;
						case 1:
							return;
						}
					}
				}
			}
		}
	}

	private static void uWI0ei4GOA()
	{
		int num = 37;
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
							goto case 23;
						}
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 21;
						}
						continue;
					case 27:
						clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = 15m;
						num = 11;
						break;
					case 13:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 45;
						}
						continue;
					case 40:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = 2m;
						num3 = 24;
						continue;
					case 20:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
						num3 = 26;
						continue;
					case 4:
						Dtl0MaDuMh();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 44;
						}
						continue;
					case 8:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
						num3 = 20;
						continue;
					case 18:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 14;
						}
						continue;
					case 1:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
						num3 = 35;
						continue;
					case 33:
						clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = clsSYS_VAR.SYS_File_Style_Default;
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 31;
						}
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 22, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 26;
						}
						continue;
					case 14:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 30;
						}
						continue;
					case 32:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
						num3 = 25;
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 20, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 6;
						}
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 32, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 17:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
						num3 = 40;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 12, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 8, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 11:
						clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 13;
						}
						continue;
					case 36:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61B5E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 37;
						}
						continue;
					case 31:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
						num3 = 18;
						continue;
					case 29:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
						num3 = 31;
						continue;
					case 41:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465049 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 7;
						}
						continue;
					case 24:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = 8m;
						num3 = 6;
						continue;
					case 37:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = clsSYS_VAR.SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
						num3 = 36;
						continue;
					case 12:
						return;
					case 0:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
						num3 = 29;
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 6, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 3:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 32;
						}
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 16, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 26:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 30;
						}
						continue;
					case 38:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 21;
						}
						continue;
					case 6:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = 6m;
						num3 = 34;
						continue;
					case 35:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = 1m;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 20;
						}
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 25, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 23;
						break;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 28, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 30;
						}
						continue;
					case 21:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 34:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = 1.5m;
						num3 = 27;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 14, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 25:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
						num = 48;
						break;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 18, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 22;
						break;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 10, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 35;
						}
						continue;
					case 16:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 30;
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

	private static void Dtl0MaDuMh()
	{
		int num = 28;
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
							goto case 22;
						}
						clsSYS_VAR.SYS_L_HATCH_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A5EF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 30;
						}
						continue;
					case 33:
						clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -896837145 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 37;
						continue;
					case 26:
						return;
					case 1:
						clsSYS_VAR.SYS_L_Plotter = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x4762AEEC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num3 = 16;
						continue;
					case 39:
						clsSYS_VAR.SYS_L_THONGKE_THIN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06E16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
						num3 = 36;
						continue;
					case 36:
						clsSYS_VAR.SYS_L_WALL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61CDC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 38;
						continue;
					case 6:
						clsSYS_VAR.SYS_L_XREF_LOCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6978AD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 51;
						}
						continue;
					case 18:
						clsSYS_VAR.SYS_L_HATCH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A462 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num = 52;
						break;
					case 14:
						clsSYS_VAR.SYS_L_THONGKE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B04E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 39;
						continue;
					case 23:
						clsSYS_VAR.SYS_L_TEXT_THCT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F879D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106);
						num3 = 24;
						continue;
					case 21:
						clsSYS_VAR.SYS_L_SSD_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119B23 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
						num3 = 8;
						continue;
					case 4:
						clsSYS_VAR.SYS_L_AXIS_SUB = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137FA92 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num3 = 11;
						continue;
					case 43:
						clsSYS_VAR.SYS_L_DIM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x688819AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 18;
						continue;
					case 25:
						clsSYS_VAR.SYS_HatchPattern_BetongCotThep = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D891 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 17;
						continue;
					case 11:
						clsSYS_VAR.SYS_L_BEAM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F165 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
						{
							num3 = 35;
						}
						continue;
					case 10:
						clsSYS_VAR.SYS_L_CHI = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730100E2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
						num3 = 7;
						continue;
					case 40:
						clsSYS_VAR.SYS_L_SSD = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C8EA3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 21;
						continue;
					case 44:
						clsSYS_VAR.SYS_L_TEXT_TCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D45F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num = 23;
						break;
					case 9:
						clsSYS_VAR.SYS_L_STEEL_TOP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62BCC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num3 = 22;
						continue;
					case 3:
						clsSYS_VAR.SYS_L_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61F8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						clsSYS_VAR.SYS_L_LANH_TO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AA18 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763);
						num3 = 19;
						continue;
					case 15:
						clsSYS_VAR.SYS_L_SOTHEP_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881E80 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 40;
						}
						continue;
					case 5:
						clsSYS_VAR.SYS_L_STEEL_SNODE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x77E6AB5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 11;
						}
						continue;
					case 20:
						clsSYS_VAR.SYS_L_STEEL_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61E0C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 5;
						continue;
					case 37:
						clsSYS_VAR.SYS_L_TEXT_SLCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46542D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
						num3 = 44;
						continue;
					case 42:
						clsSYS_VAR.SYS_L_COLUMN_FINISH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BD285 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54);
						num3 = 32;
						continue;
					case 27:
						clsSYS_VAR.SYS_L_AXIS_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0AB90 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 51;
						}
						continue;
					case 45:
						clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7780A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 15;
						continue;
					case 29:
						clsSYS_VAR.SYS_L_KHONG_IN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262122 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						num3 = 2;
						continue;
					case 34:
						clsSYS_VAR.SYS_L_TEXT_BANVE_SO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B88C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 33;
						}
						continue;
					case 30:
						clsSYS_VAR.SYS_L_HATCH_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3BE9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 31;
						}
						continue;
					case 7:
						clsSYS_VAR.SYS_L_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1A150 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 40;
						}
						continue;
					case 38:
						clsSYS_VAR.SYS_L_XREF = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06EDE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 6;
						}
						continue;
					case 31:
						clsSYS_VAR.SYS_L_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536ECEE1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
						num = 29;
						break;
					case 16:
						clsSYS_VAR.SYS_L_Plotter_Block = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB47B6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6);
						num3 = 45;
						continue;
					case 41:
						clsSYS_VAR.SYS_L_TEXT_TMCS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD41E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 14;
						continue;
					case 0:
						clsSYS_VAR.SYS_TextStyle = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FEE7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 25;
						}
						continue;
					case 24:
						clsSYS_VAR.SYS_L_TEXT_TMC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x68E14C9E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 41;
						}
						continue;
					case 12:
						clsSYS_VAR.SYS_L_AXIS_LABEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA03203 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 4;
						continue;
					case 22:
						clsSYS_VAR.SYS_L_STIRRUP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B6206 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647);
						num3 = 3;
						continue;
					case 19:
						clsSYS_VAR.SYS_L_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F0A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c);
						num3 = 52;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 1;
						}
						continue;
					case 28:
						clsSYS_VAR.SYS_L_AXIS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x25FCDDF7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 27;
						}
						continue;
					case 8:
						clsSYS_VAR.SYS_L_STEEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BDBF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num3 = 48;
						}
						continue;
					case 32:
						clsSYS_VAR.SYS_L_COMMENT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C881F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c);
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 49;
						}
						continue;
					case 17:
						clsSYS_VAR.SYS_HatchPattern_BetongLot = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77AC8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 31;
						}
						continue;
					case 13:
						clsSYS_VAR.SYS_L_STEEL_BOTTOM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61E28 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 20;
						continue;
					case 35:
						clsSYS_VAR.SYS_L_BORDER = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF644 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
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

	public static decimal Get_TextHeight(int DrawScale)
	{
		int num = 2;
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
				result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
				num2 = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
				{
					num2 = 1;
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
				result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
				{
					num2 = 0;
				}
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 2:
					return result;
				case 1:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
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
					goto case 2;
				case 3:
					clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = new decimal(0.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 2;
					break;
				case 2:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
					{
						num2 = 0;
					}
					break;
				case 0:
				case 1:
					return result;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static int Get_DimSpace(int DrawScale)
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
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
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

	public static int Get_DimFoot(int DrawScale)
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
					goto IL_0029;
				case 2:
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = new decimal(3.2 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
					{
						num2 = 0;
					}
					continue;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 3:
					break;
				}
				goto IL_00e3;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_00e3;
				IL_00e3:
				return result;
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
					goto case 0;
				case 2:
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = new decimal(2.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
					{
						num2 = 1;
					}
					break;
				case 0:
				case 3:
					return result;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 3;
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
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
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
					if (num == 990)
					{
						break;
					}
					goto case 1;
				case 1:
					result = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20354 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(DrawScale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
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

	public static int Get_BorderGap(int DrawScale)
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
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
					{
						num2 = 2;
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

	static Helper_KCSConfig()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool QZDtQjwEL1sjV6s520ej()
	{
		return cpxBFUwEUnWpt9MyHeIT == null;
	}

	internal static Helper_KCSConfig wGR5ErwEX5UTvrVhREpD()
	{
		return cpxBFUwEUnWpt9MyHeIT;
	}
}
