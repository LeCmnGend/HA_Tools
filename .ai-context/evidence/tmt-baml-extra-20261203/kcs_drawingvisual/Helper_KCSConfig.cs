using System;
using System.Collections;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using FVxHdrf59V9TivLr5LY;
using Microsoft.VisualBasic.CompilerServices;
using fM6eJpqxKuOEg9W7sAW;
using kcs_common;

namespace kcs_drawingvisual;

[StandardModule]
public sealed class Helper_KCSConfig
{
	internal static Helper_KCSConfig dM5uqGwMhyvBFIi0jtbJ;

	public static void File_Save_KCS_Config()
	{
		int num = 7;
		bool flag = default;
		string text = default;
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
						if (num2 != 14)
						{
							goto IL_0047;
						}
						goto case 1;
					case 2:
						if (!flag)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto end_IL_0010;
					case 4:
						goto end_IL_0010;
					case 3:
						return;
					case 7:
						text = HYKq5rgDqm();
						num3 = 6;
						continue;
					case 6:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 3;
						continue;
					case 1:
						streamWriter = new StreamWriter(clsSYS_VAR.File_KCS_Config, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
						{
							num3 = 13;
						}
						continue;
					case 5:
						break;
					}
					goto IL_013a;
					IL_0047:
					if (num2 == 995)
					{
						break;
					}
					goto IL_013a;
					IL_013a:
					LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
					num3 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
					{
						num3 = 0;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
			num = 14;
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
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (!flag)
						{
							num3 = 2;
							continue;
						}
						goto case 7;
					case 7:
						ru8qNlRdtb();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
					case 2:
						streamReader = new StreamReader(clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						try
						{
							string text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
							{
								num4 = 7;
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
									goto end_IL_00ec;
								}
								lTGqHVkHlV(text);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
								{
									num4 = 4;
								}
								continue;
								end_IL_00ec:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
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
									ru8qNlRdtb();
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
									{
										num6 = 1;
									}
									continue;
								case 1:
									break;
								case 2:
									goto end_IL_0176;
								}
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
								{
									num6 = 4;
								}
								continue;
								end_IL_0176:
								break;
							}
						}
						goto case 6;
					case 3:
						break;
					case 4:
						return;
					case 6:
						lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 5;
						}
						continue;
					case 5:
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
			flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
			num = 14;
		}
	}

	private static string FIIqAKan6G()
	{
		int num = 23;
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
							goto case 32;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1820916617 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 21;
						break;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26D440 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1808815391 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 13;
						}
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61338 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31370CC2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 26;
						break;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC776 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 18;
						}
						continue;
					case 23:
						arrayList = new ArrayList();
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 5;
						}
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A15762 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 8;
						break;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F75AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 11;
						}
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A517A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), pxJyaRqZCEloPHbXmY3.yOiqy8kOpJ(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C79D9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c))), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F39243 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA39F9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAC651 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 9;
						}
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EB9CB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C669DF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4A7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EBF4F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 12;
						break;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A348 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0C5FB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 31;
						}
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8701526 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABB34 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE062C4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 35;
						}
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF761 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 24;
						break;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x5EB1F66 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 5:
						result = TGvcgwfj8GeIfAfB9W6.U2BfH7OSBk(arrayList);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
					case 15:
						return result;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870EC70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6CEE8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3928F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x798ABEA5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508018AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBB034 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F8BF5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA0893 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 40;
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

	private static void xNBqToU5vI(object P_0)
	{
		int num = 3;
		bool flag2 = default;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num7 = default;
		uint num5 = default;
		string data_tag = default;
		string data_value = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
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
					case 4:
						flag2 = clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale == 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 85;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num4 = 163;
							}
							while (true)
							{
								int num6;
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
								switch (num4)
								{
								default:
									if (num7 != 240 && num7 == 1220)
									{
										goto IL_00b3;
									}
									goto case 0;
								case 29:
								case 66:
									if (num5 <= 507962101)
									{
										num4 = 107;
										continue;
									}
									goto case 221;
								case 145:
									if (num5 != 3973734394u)
									{
										num4 = 191;
										continue;
									}
									goto case 132;
								case 60:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2F7D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 114;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
										{
											num4 = 158;
										}
										continue;
									}
									goto case 0;
								case 220:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C696F5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 96;
										continue;
									}
									goto case 0;
								case 32:
								case 108:
									if (num5 != 4067840519u)
									{
										num4 = 216;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
										{
											num4 = 139;
										}
										continue;
									}
									goto case 192;
								case 10:
								case 140:
									if (num5 != 1210985884)
									{
										num4 = 196;
										continue;
									}
									goto case 214;
								case 157:
								case 183:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 230;
									continue;
								case 0:
								case 1:
								case 6:
								case 8:
								case 13:
								case 14:
								case 17:
								case 18:
								case 19:
								case 20:
								case 23:
								case 27:
								case 35:
								case 36:
								case 40:
								case 44:
								case 47:
								case 53:
								case 54:
								case 57:
								case 59:
								case 63:
								case 65:
								case 68:
								case 72:
								case 73:
								case 74:
								case 76:
								case 77:
								case 78:
								case 83:
								case 85:
								case 90:
								case 92:
								case 94:
								case 95:
								case 98:
								case 99:
								case 110:
								case 112:
								case 115:
								case 118:
								case 120:
								case 123:
								case 127:
								case 131:
								case 133:
								case 134:
								case 137:
								case 138:
								case 141:
								case 142:
								case 147:
								case 149:
								case 150:
								case 151:
								case 155:
								case 159:
								case 162:
								case 164:
								case 165:
								case 170:
								case 174:
								case 176:
								case 178:
								case 180:
								case 182:
								case 189:
								case 190:
								case 196:
								case 197:
								case 201:
								case 202:
								case 207:
								case 209:
								case 216:
								case 217:
								case 230:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num4 = 51;
									}
									continue;
								case 205:
								case 229:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num6 = 83;
									goto IL_00af;
								case 86:
								case 184:
									if (num5 != 3015179753u)
									{
										num4 = 76;
										continue;
									}
									goto case 143;
								case 62:
								case 160:
									clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD = Helper_String.KCS_StringToBoolean(data_value);
									num4 = 164;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num4 = 12;
									}
									continue;
								case 24:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
									num6 = 240;
									goto IL_00af;
								case 22:
								case 219:
									if (num5 != 3571724998u)
									{
										num4 = 36;
										continue;
									}
									goto case 102;
								case 71:
								case 185:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 94;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
									{
										num4 = 182;
									}
									continue;
								case 96:
								case 208:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 18;
									continue;
								case 135:
									if (num5 <= 1210985884)
									{
										num6 = 179;
										goto IL_00af;
									}
									goto case 173;
								case 70:
								case 228:
									if (num5 != 459820497)
									{
										num4 = 142;
										continue;
									}
									goto case 168;
								case 80:
									num5 = _003CPrivateImplementationDetails_003E_007B0B9C3E12_002D7DE8_002DBD5C_002DB500_002D4B2B93BEEB90_007D.ComputeStringHash(data_tag);
									num4 = 156;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
									{
										num4 = 38;
									}
									continue;
								case 91:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 99;
									continue;
								case 203:
									if (num5 != 2511802894u)
									{
										num6 = 184;
										goto IL_00af;
									}
									goto case 204;
								case 214:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E99301 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 137;
										continue;
									}
									goto case 48;
								case 93:
								case 166:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num6 = 201;
									goto IL_00af;
								case 84:
								case 172:
									if (num5 != 3641832461u)
									{
										num4 = 134;
										continue;
									}
									goto case 186;
								case 56:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 216;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
									{
										num4 = 40;
									}
									continue;
								case 124:
									if (num5 != 4128853848u)
									{
										num4 = 210;
										continue;
									}
									goto case 148;
								case 106:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BD28 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 62;
										continue;
									}
									goto case 0;
								case 4:
								case 232:
									if (num5 != 4135861428u)
									{
										num4 = 136;
										continue;
									}
									goto case 43;
								case 136:
								case 200:
									if (num5 != 4274230581u)
									{
										num4 = 115;
										continue;
									}
									goto case 34;
								case 152:
									if (num5 > 3981646622u)
									{
										num4 = 32;
										continue;
									}
									goto case 145;
								case 79:
									sTR_DATA_TAG2 = default;
									num4 = 213;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
									{
										num4 = 127;
									}
									continue;
								case 130:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4D69 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 65;
										continue;
									}
									goto case 56;
								case 177:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9B708 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 198;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
										{
											num4 = 112;
										}
										continue;
									}
									goto case 0;
								case 25:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46A2E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 166;
										continue;
									}
									goto case 0;
								case 82:
								case 188:
									if (num5 > 4131618605u)
									{
										num4 = 4;
										continue;
									}
									goto case 124;
								case 7:
								case 226:
									if (num5 != 1603194788)
									{
										num4 = 61;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
										{
											num4 = 21;
										}
										continue;
									}
									goto case 177;
								case 104:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 75;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
									{
										num4 = 174;
									}
									continue;
								case 42:
								case 169:
									if (num5 != 2161423890u)
									{
										num4 = 64;
										continue;
									}
									goto case 52;
								case 103:
									if (num5 != 3628602321u)
									{
										num4 = 84;
										continue;
									}
									goto case 55;
								case 186:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D41F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 78;
										continue;
									}
									goto case 104;
								case 30:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C7C5D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 141;
										continue;
									}
									goto case 111;
								case 64:
								case 97:
									if (num5 != 2226663794u)
									{
										num6 = 118;
										goto IL_00af;
									}
									goto case 106;
								case 211:
									if (num5 <= 3571724998u)
									{
										num4 = 37;
										continue;
									}
									goto case 163;
								case 175:
									if (num5 > 4084618138u)
									{
										num4 = 188;
										continue;
									}
									goto case 152;
								case 125:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7976D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 193;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
									{
										num4 = 187;
									}
									continue;
								case 144:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1045792047 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 209;
										continue;
									}
									goto case 9;
								case 154:
								case 222:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 63;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num4 = 108;
									}
									continue;
								case 199:
									clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 77;
									continue;
								case 50:
								case 193:
									clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = data_value;
									num4 = 8;
									continue;
								case 58:
								case 212:
									clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 74;
									continue;
								case 5:
								case 39:
									if (num5 > 1917027698)
									{
										num6 = 42;
										goto IL_00af;
									}
									goto case 187;
								case 107:
									if (num5 != 495837944)
									{
										num4 = 45;
										continue;
									}
									goto case 220;
								case 146:
									clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 95;
									continue;
								case 12:
									if (!flag)
									{
										num4 = 215;
										continue;
									}
									goto case 167;
								case 16:
									if (num5 != 1408221834)
									{
										num4 = 158;
										continue;
									}
									goto case 25;
								case 153:
									clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 217;
									continue;
								case 168:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720415C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 157;
									continue;
								case 46:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87016AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 64;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
										{
											num4 = 54;
										}
										continue;
									}
									goto case 117;
								case 61:
								case 116:
									if (num5 != 250965205)
									{
										num4 = 228;
										continue;
									}
									goto case 144;
								case 192:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D60F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num6 = 71;
										goto IL_00af;
									}
									goto case 0;
								case 100:
									data_tag = sTR_DATA_TAG3.data_tag;
									num4 = 80;
									continue;
								case 163:
									if (num5 <= 3641832461u)
									{
										num4 = 103;
										continue;
									}
									goto case 31;
								case 28:
								case 33:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 72;
									continue;
								case 3:
									if (num5 <= 3918033043u)
									{
										num4 = 211;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
										{
											num4 = 46;
										}
										continue;
									}
									goto case 175;
								case 52:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E84A93 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 94;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
										{
											num4 = 13;
										}
										continue;
									}
									goto case 24;
								case 9:
									clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = pxJyaRqZCEloPHbXmY3.KiEq4Q7JUV(data_value, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870EC0C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8));
									num4 = 123;
									continue;
								case 89:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EBFA9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 122;
									continue;
								case 111:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 112;
									continue;
								case 15:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5AD16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 154;
										continue;
									}
									goto case 0;
								case 221:
									if (num5 != 1019714528)
									{
										num4 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
										{
											num4 = 28;
										}
										continue;
									}
									goto case 30;
								case 227:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888EFD4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 81;
									continue;
								case 122:
								case 156:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 159;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
									{
										num4 = 165;
									}
									continue;
								case 21:
								case 194:
									if (num5 != 1699924795)
									{
										num4 = 231;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
										{
											num4 = 147;
										}
										continue;
									}
									goto case 89;
								case 75:
									if (num5 > 1488217776)
									{
										num4 = 7;
										continue;
									}
									goto case 16;
								case 55:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6DA2C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 205;
									continue;
								case 51:
								case 81:
									clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = data_value;
									num4 = 178;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
									{
										num4 = 122;
									}
									continue;
								case 187:
									if (num5 != 1810848762)
									{
										num4 = 129;
										continue;
									}
									goto case 125;
								case 218:
									data_value = sTR_DATA_TAG3.data_value;
									num4 = 100;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
									{
										num4 = 16;
									}
									continue;
								case 204:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2628A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 212;
									continue;
								case 129:
								case 224:
									if (num5 != 1917027698)
									{
										num4 = 149;
										continue;
									}
									goto case 195;
								case 181:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 180;
									continue;
								case 223:
									clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 138;
									continue;
								case 11:
								case 210:
									if (num5 != 4131618605u)
									{
										num4 = 23;
										continue;
									}
									goto case 15;
								case 37:
									if (num5 > 3015179753u)
									{
										num4 = 141;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
										{
											num4 = 87;
										}
										continue;
									}
									goto case 203;
								case 38:
									if (num5 <= 2226663794u)
									{
										num4 = 135;
										continue;
									}
									goto case 3;
								case 69:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888ED4E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num6 = 120;
										goto IL_00af;
									}
									goto case 91;
								case 48:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 151;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
									{
										num4 = 12;
									}
									continue;
								case 161:
								case 191:
									if (num5 != 3981646622u)
									{
										num4 = 41;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
										{
											num4 = 94;
										}
										continue;
									}
									goto case 227;
								case 87:
								case 225:
									if (num5 != 3209024052u)
									{
										num4 = 219;
										continue;
									}
									goto case 46;
								case 34:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C694F7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 231;
									continue;
								case 128:
								case 139:
									if (num5 != 4084618138u)
									{
										num4 = 127;
										continue;
									}
									goto case 69;
								case 171:
								case 198:
									clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 150;
									continue;
								case 105:
								case 231:
									clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = Helper_String.KCS_StringToInteger(data_value);
									num4 = 202;
									continue;
								case 49:
								case 158:
									if (num5 != 1488217776)
									{
										num4 = 20;
										continue;
									}
									goto case 130;
								case 126:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 57;
									continue;
								case 173:
									if (num5 > 1699924795)
									{
										num4 = 39;
										continue;
									}
									goto case 75;
								case 102:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A044A8E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 101;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
									{
										num4 = 18;
									}
									continue;
								case 121:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262BE2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 44;
										continue;
									}
									goto case 223;
								case 143:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A382 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 216;
										continue;
									}
									goto case 153;
								case 31:
									if (num5 != 3848156729u)
									{
										num4 = 67;
										continue;
									}
									goto case 88;
								case 179:
									if (num5 > 459820497)
									{
										num4 = 66;
										continue;
									}
									goto case 206;
								case 88:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79727 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 19;
										continue;
									}
									goto case 199;
								case 113:
								case 114:
									clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 110;
									continue;
								case 148:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E436D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 133;
										continue;
									}
									goto case 146;
								case 206:
									if (num5 != 234860177)
									{
										num6 = 116;
										goto IL_00af;
									}
									goto case 121;
								case 26:
								case 45:
									if (num5 != 507962101)
									{
										num6 = 176;
										goto IL_00af;
									}
									goto case 60;
								case 43:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x29B431F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 197;
										continue;
									}
									goto case 2;
								case 101:
								case 119:
									clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = data_value;
									num4 = 162;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
									{
										num4 = 44;
									}
									continue;
								case 2:
									clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 170;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num4 = 69;
									}
									continue;
								case 132:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F78AF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num6 = 35;
										goto IL_00af;
									}
									goto case 126;
								case 195:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9495E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 28;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
									{
										num4 = 109;
									}
									continue;
								case 41:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26D658 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 47;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
										{
											num4 = 200;
										}
										continue;
									}
									goto case 181;
								case 67:
								case 109:
									if (num5 != 3918033043u)
									{
										num4 = 73;
										continue;
									}
									goto case 41;
								case 117:
									clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 27;
									continue;
								case 167:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num4 = 79;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
										{
											num4 = 123;
										}
										continue;
									}
									sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									break;
								}
								case 213:
									sTR_DATA_TAG = sTR_DATA_TAG2;
									break;
								case 215:
									goto end_IL_00b7;
									IL_00b3:
									num4 = num7;
									continue;
									IL_00af:
									num7 = num6;
									goto IL_00b3;
								}
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								num4 = 218;
								continue;
								end_IL_00b7:
								break;
							}
						}
						finally
						{
							int num8;
							if (!(enumerator is IDisposable))
							{
								num8 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
								{
									num8 = 6;
								}
								goto IL_20ec;
							}
							goto IL_2110;
							IL_20ec:
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 990)
									{
										goto IL_20e8;
									}
									goto end_IL_20ec;
								case 1:
									break;
								case 2:
									goto end_IL_20ec;
								case 0:
									goto end_IL_20ec;
								}
								goto IL_2110;
								IL_20e8:
								num8 = num9;
								continue;
								end_IL_20ec:
								break;
							}
							goto end_IL_20af;
							IL_2110:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num8 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num8 = 1;
							}
							goto IL_20ec;
							end_IL_20af:;
						}
						goto case 4;
					case 0:
						goto end_IL_0010;
					case 1:
						return;
					case 3:
						arrayList = TGvcgwfj8GeIfAfB9W6.vIEfNhHS2C(P_0);
						num3 = 2;
						continue;
					}
					switch (num2)
					{
					case 992:
						break;
					default:
						return;
					case 11:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num3 = 1;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			if (flag2)
			{
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
				{
					num = 11;
				}
				continue;
			}
			break;
		}
	}

	private static void yRpqwT66Ua(object P_0)
	{
		int num = 1;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num6 = default;
		uint num4 = default;
		string data_tag = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
		int num8 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 194;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 226;
						}
						while (true)
						{
							int num5;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num6 != 316)
								{
									if (num6 == 1296)
									{
										goto IL_0074;
									}
									goto case 76;
								}
								goto case 2;
							case 152:
							case 179:
								if (num4 <= 1091979532)
								{
									num3 = 168;
									continue;
								}
								goto case 245;
							case 249:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6224A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 36;
									continue;
								}
								goto case 0;
							case 115:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF1EF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 260;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
									{
										num3 = 148;
									}
									continue;
								}
								goto case 128;
							case 54:
								if (num4 > 1379039052)
								{
									num5 = 159;
									goto IL_0070;
								}
								goto case 139;
							case 4:
							case 200:
								clsSYS_VAR.SYS_L_STEEL = data_value;
								num3 = 272;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
								{
									num3 = 240;
								}
								continue;
							case 270:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20CA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 164;
									continue;
								}
								goto case 94;
							case 136:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABC0A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 63;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
									{
										num3 = 127;
									}
									continue;
								}
								goto case 271;
							case 90:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010F86 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 4;
									continue;
								}
								goto case 2;
							case 66:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB850 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 123;
									continue;
								}
								goto case 2;
							case 50:
								if (num4 != 66551838)
								{
									num3 = 100;
									continue;
								}
								goto case 118;
							case 114:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36975 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 108;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
								{
									num3 = 287;
								}
								continue;
							case 81:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F82D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 213;
									continue;
								}
								goto case 173;
							case 300:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 207;
								continue;
							case 162:
							case 274:
								if (num4 != 1576195119)
								{
									num3 = 57;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
									{
										num3 = 252;
									}
									continue;
								}
								goto case 154;
							case 70:
								clsSYS_VAR.SYS_L_AXIS_CIRCLE = data_value;
								num3 = 56;
								continue;
							case 45:
								clsSYS_VAR.SYS_L_XREF = data_value;
								num3 = 33;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
								{
									num3 = 93;
								}
								continue;
							case 176:
							case 224:
								if (num4 != 1054065343)
								{
									num3 = 128;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
									{
										num3 = 40;
									}
									continue;
								}
								goto case 231;
							case 123:
							case 286:
								clsSYS_VAR.SYS_L_AXIS_SUB = data_value;
								num3 = 62;
								continue;
							case 248:
								if (num4 > 398315818)
								{
									num3 = 41;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
									{
										num3 = 116;
									}
									continue;
								}
								goto case 38;
							case 218:
								if (num4 != 1038360843)
								{
									num3 = 176;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
									{
										num3 = 274;
									}
									continue;
								}
								goto case 222;
							case 173:
								clsSYS_VAR.SYS_L_HATCH_PILE = data_value;
								num3 = 206;
								continue;
							case 48:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FE43 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 277;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
									{
										num3 = 160;
									}
									continue;
								}
								goto case 212;
							case 303:
								clsSYS_VAR.SYS_L_TEXT_THCT = data_value;
								num3 = 118;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
								{
									num3 = 64;
								}
								continue;
							case 217:
							case 276:
								if (num4 != 3846027420u)
								{
									num3 = 181;
									continue;
								}
								goto case 85;
							case 118:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4BA0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 233;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
									{
										num3 = 140;
									}
									continue;
								}
								goto case 296;
							case 197:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A8D5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 260;
									continue;
								}
								goto case 2;
							case 180:
							case 210:
								clsSYS_VAR.SYS_L_SSD = data_value;
								num3 = 163;
								continue;
							case 15:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36B21 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 239;
									continue;
								}
								goto case 169;
							case 8:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63614 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 261;
									continue;
								}
								goto case 78;
							case 37:
							case 301:
								if (num4 != 384605320)
								{
									num3 = 291;
									continue;
								}
								goto case 115;
							case 85:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77034 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 76;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
									{
										num3 = 55;
									}
									continue;
								}
								goto case 2;
							case 10:
							case 291:
								if (num4 != 398315818)
								{
									num3 = 257;
									continue;
								}
								goto case 82;
							case 111:
							case 119:
								if (num4 != 1718781314)
								{
									num3 = 127;
									continue;
								}
								goto case 136;
							case 65:
							case 246:
								if (num4 != 598560193)
								{
									num3 = 55;
									continue;
								}
								goto case 8;
							case 178:
								if (num4 > 1727270021)
								{
									num5 = 201;
									goto IL_0070;
								}
								goto case 287;
							case 41:
							case 150:
								if (num4 != 990405587)
								{
									num3 = 237;
									continue;
								}
								goto case 185;
							case 23:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94C3A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 209;
									continue;
								}
								goto case 2;
							case 299:
								if (num4 != 1115704526)
								{
									num3 = 302;
									continue;
								}
								goto case 48;
							case 135:
							case 202:
								if (num4 != 547625970)
								{
									num3 = 246;
									continue;
								}
								goto case 137;
							case 292:
								sTR_DATA_TAG2 = default;
								num3 = 145;
								continue;
							case 19:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79359 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 28;
									continue;
								}
								goto case 2;
							case 138:
							case 282:
								clsSYS_VAR.SYS_L_KHONG_IN = data_value;
								num3 = 151;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
								{
									num3 = 163;
								}
								continue;
							case 78:
								clsSYS_VAR.SYS_L_BEAM = data_value;
								num3 = 59;
								continue;
							case 262:
								clsSYS_VAR.SYS_L_AXIS = data_value;
								num3 = 84;
								continue;
							case 137:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20B8E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 211;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num3 = 60;
									}
									continue;
								}
								goto case 182;
							case 27:
							case 89:
								clsSYS_VAR.SYS_L_Plotter_Block = data_value;
								num3 = 223;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
								{
									num3 = 304;
								}
								continue;
							case 107:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC028 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 174;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num3 = 226;
									}
									continue;
								}
								goto case 220;
							case 77:
							case 172:
								if (num4 != 3238615497u)
								{
									num3 = 244;
									continue;
								}
								goto case 92;
							case 44:
							case 258:
								if (num4 != 1379039052)
								{
									num3 = 279;
									continue;
								}
								goto case 17;
							case 254:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A513A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num5 = 73;
									goto IL_0070;
								}
								goto case 2;
							case 73:
							case 124:
								clsSYS_VAR.SYS_L_COLUMN = data_value;
								num5 = 208;
								goto IL_0070;
							case 35:
								clsSYS_VAR.SYS_L_SSD_HIDDEN = data_value;
								num3 = 126;
								continue;
							case 165:
								if (num4 != 1428043137)
								{
									num3 = 162;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
									{
										num3 = 196;
									}
									continue;
								}
								goto case 131;
							case 229:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A9B4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 51;
								continue;
							case 128:
								clsSYS_VAR.SYS_L_THONGKE = data_value;
								num5 = 140;
								goto IL_0070;
							case 222:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51FA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 259;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
									{
										num3 = 293;
									}
									continue;
								}
								goto case 45;
							case 196:
								clsSYS_VAR.SYS_L_TEXT_TCK = data_value;
								num3 = 95;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
								{
									num3 = 79;
								}
								continue;
							case 43:
								clsSYS_VAR.SYS_L_XREF_LOCK = data_value;
								num3 = 60;
								continue;
							case 182:
								clsSYS_VAR.SYS_L_AXIS_LABEL = data_value;
								num3 = 2;
								continue;
							case 6:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A510E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 168;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
									{
										num3 = 170;
									}
									continue;
								}
								goto case 303;
							case 12:
							case 205:
								if (num4 != 2311736045u)
								{
									num3 = 103;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
									{
										num3 = 36;
									}
									continue;
								}
								goto case 130;
							case 127:
							case 294:
								if (num4 != 1727270021)
								{
									num3 = 195;
									continue;
								}
								goto case 107;
							case 143:
							case 232:
								if (num4 != 1325646115)
								{
									num5 = 44;
									goto IL_0070;
								}
								goto case 19;
							case 75:
							case 201:
								if (num4 > 2115520177)
								{
									num3 = 214;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num3 = 314;
									}
									continue;
								}
								goto case 161;
							case 146:
							case 175:
								clsSYS_VAR.SYS_L_STEEL_SNODE = data_value;
								num5 = 316;
								goto IL_0070;
							case 169:
								clsSYS_VAR.SYS_L_HATCH_COLUMN = data_value;
								num3 = 226;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
								{
									num3 = 300;
								}
								continue;
							case 82:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -740482454 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 234;
									continue;
								}
								goto case 242;
							case 154:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCD53 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 192;
									continue;
								}
								goto case 71;
							case 21:
							case 24:
								clsSYS_VAR.SYS_L_TEXT_TMCS = data_value;
								num3 = 316;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
								{
									num3 = 304;
								}
								continue;
							case 187:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F8CE1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 22;
									continue;
								}
								goto case 204;
							case 17:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BA32 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 259;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num3 = 250;
								}
								continue;
							case 67:
							case 110:
								if (num4 != 1617144915)
								{
									num3 = 135;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
									{
										num3 = 119;
									}
									continue;
								}
								goto case 15;
							case 167:
								if (num4 != 376073992)
								{
									num3 = 301;
									continue;
								}
								goto case 253;
							case 94:
								clsSYS_VAR.SYS_L_HIDDEN = data_value;
								num3 = 203;
								continue;
							case 231:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA91F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 91;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
									{
										num3 = 175;
									}
									continue;
								}
								goto case 2;
							case 100:
							case 272:
								if (num4 != 314517727)
								{
									num3 = 61;
									continue;
								}
								goto case 216;
							case 9:
							case 285:
								if (num4 != 3561039278u)
								{
									num3 = 121;
									continue;
								}
								goto case 249;
							case 296:
								clsSYS_VAR.SYS_L_WALL = data_value;
								num3 = 144;
								continue;
							case 2:
							case 3:
							case 11:
							case 18:
							case 22:
							case 26:
							case 29:
							case 30:
							case 31:
							case 33:
							case 36:
							case 39:
							case 46:
							case 49:
							case 55:
							case 56:
							case 57:
							case 59:
							case 60:
							case 61:
							case 62:
							case 63:
							case 64:
							case 69:
							case 79:
							case 83:
							case 84:
							case 95:
							case 96:
							case 97:
							case 103:
							case 106:
							case 109:
							case 121:
							case 122:
							case 125:
							case 126:
							case 140:
							case 144:
							case 147:
							case 148:
							case 151:
							case 153:
							case 155:
							case 156:
							case 157:
							case 158:
							case 160:
							case 163:
							case 164:
							case 166:
							case 170:
							case 174:
							case 184:
							case 186:
							case 189:
							case 192:
							case 193:
							case 194:
							case 195:
							case 199:
							case 203:
							case 206:
							case 208:
							case 211:
							case 213:
							case 215:
							case 219:
							case 221:
							case 223:
							case 226:
							case 228:
							case 230:
							case 233:
							case 234:
							case 235:
							case 237:
							case 238:
							case 239:
							case 240:
							case 244:
							case 247:
							case 252:
							case 257:
							case 261:
							case 263:
							case 265:
							case 267:
							case 273:
							case 275:
							case 277:
							case 278:
							case 279:
							case 280:
							case 281:
							case 284:
							case 289:
							case 290:
							case 293:
							case 295:
							case 304:
							case 305:
							case 306:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 75;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
								{
									num3 = 225;
								}
								continue;
							case 74:
							case 260:
								clsSYS_VAR.SYS_L_STEEL_BOTTOM = data_value;
								num3 = 221;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
								{
									num3 = 158;
								}
								continue;
							case 68:
							case 198:
								if (num4 != 2115520177)
								{
									num3 = 57;
									continue;
								}
								goto case 187;
							case 99:
							case 269:
								if (num4 != 2846604461u)
								{
									num3 = 93;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
									{
										num3 = 29;
									}
									continue;
								}
								goto case 6;
							case 53:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 298;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
									{
										num3 = 292;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 105:
							case 251:
								if (num4 != 2229802472u)
								{
									num3 = 12;
									continue;
								}
								goto case 16;
							case 207:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 171;
								continue;
							case 34:
							case 255:
								if (num4 != 3219029622u)
								{
									num3 = 77;
									continue;
								}
								goto case 66;
							case 130:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -606373682 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
								{
									num3 = 269;
								}
								continue;
							case 131:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21191C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 133;
									continue;
								}
								goto case 2;
							case 204:
								clsSYS_VAR.SYS_L_STIRRUP = data_value;
								num3 = 215;
								continue;
							case 47:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C66057 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 89;
									continue;
								}
								goto case 2;
							case 117:
							case 308:
								if (num4 != 2053870041)
								{
									num3 = 68;
									continue;
								}
								goto case 114;
							case 51:
							case 91:
								clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = data_value;
								num3 = 290;
								continue;
							case 0:
								clsSYS_VAR.SYS_L_COLUMN_FINISH = data_value;
								num3 = 199;
								continue;
							case 98:
							case 159:
								if (num4 > 2311736045u)
								{
									num5 = 132;
									goto IL_0070;
								}
								goto case 178;
							case 101:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B924 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
									{
										num3 = 280;
									}
									continue;
								}
								goto case 129;
							case 104:
								if (num4 != 2587361394u)
								{
									num3 = 99;
									continue;
								}
								goto case 229;
							case 259:
							case 266:
								clsSYS_VAR.SYS_L_CHI = data_value;
								num3 = 281;
								continue;
							case 134:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A511F0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 156;
									continue;
								}
								goto case 20;
							case 216:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D14F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 21;
								continue;
							case 133:
							case 288:
								clsSYS_VAR.SYS_L_STEEL_TOP = data_value;
								num5 = 267;
								goto IL_0070;
							case 42:
								if (num4 != 3263097709u)
								{
									num3 = 149;
									continue;
								}
								goto case 197;
							case 58:
								if (num4 != 426588853)
								{
									num3 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
									{
										num3 = 243;
									}
									continue;
								}
								goto case 23;
							case 243:
							case 307:
								if (num4 != 438639236)
								{
									num3 = 247;
									continue;
								}
								goto case 254;
							case 7:
							case 112:
								clsSYS_VAR.SYS_L_DIM = data_value;
								num3 = 221;
								continue;
							case 129:
								clsSYS_VAR.SYS_L_TEXT_TMC = data_value;
								num3 = 83;
								continue;
							case 268:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3CC5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 138;
								continue;
							case 225:
								if (!flag)
								{
									num3 = 283;
									continue;
								}
								goto case 53;
							case 141:
								if (num4 != 542307454)
								{
									num3 = 202;
									continue;
								}
								goto case 47;
							case 80:
								if (num4 != 1160825027)
								{
									num3 = 143;
									continue;
								}
								goto case 72;
							case 113:
							case 209:
								clsSYS_VAR.SYS_L_TEXT_BANVE_SO = data_value;
								num3 = 228;
								continue;
							case 14:
							case 108:
								clsSYS_VAR.SYS_L_SOTHEP_TEXT = data_value;
								num3 = 193;
								continue;
							case 185:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E4A1F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
									{
										num3 = 230;
									}
									continue;
								}
								goto case 43;
							case 1:
							case 5:
								clsSYS_VAR.SYS_L_TEXT = data_value;
								num3 = 305;
								continue;
							case 38:
								if (num4 <= 314517727)
								{
									num3 = 50;
									continue;
								}
								goto case 167;
							case 132:
							case 142:
								if (num4 <= 3238615497u)
								{
									num5 = 93;
									goto IL_0070;
								}
								goto case 188;
							case 245:
								if (num4 <= 1131284988)
								{
									num3 = 299;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
									{
										num3 = 244;
									}
									continue;
								}
								goto case 80;
							case 102:
							case 250:
								if (num4 != 1131284988)
								{
									num3 = 67;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
									{
										num3 = 49;
									}
									continue;
								}
								goto case 32;
							case 271:
								clsSYS_VAR.SYS_L_THONGKE_THIN = data_value;
								num3 = 136;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
								{
									num3 = 273;
								}
								continue;
							case 71:
								clsSYS_VAR.SYS_L_TEXT_SLCK = data_value;
								num3 = 157;
								continue;
							case 16:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AE40 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 180;
								continue;
							case 87:
								if (num4 != 863828822)
								{
									num3 = 150;
									continue;
								}
								goto case 101;
							case 20:
								clsSYS_VAR.SYS_L_STEEL_HIDDEN = data_value;
								num3 = 306;
								continue;
							case 28:
							case 191:
								clsSYS_VAR.SYS_L_COMMENT = data_value;
								num3 = 96;
								continue;
							case 214:
							case 241:
								if (num4 != 2160869982u)
								{
									num3 = 105;
									continue;
								}
								goto case 134;
							case 32:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1442 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 125;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num3 = 219;
									}
									continue;
								}
								goto case 196;
							case 92:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20D80 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 295;
									continue;
								}
								goto case 35;
							case 161:
								if (num4 != 1754691752)
								{
									num3 = 308;
									continue;
								}
								goto case 190;
							case 287:
								if (num4 > 1576195119)
								{
									num3 = 67;
									continue;
								}
								goto case 165;
							case 88:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF28B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 125;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num3 = 128;
									}
									continue;
								}
								goto case 52;
							case 171:
								num4 = _003CPrivateImplementationDetails_003E_007B0B9C3E12_002D7DE8_002DBD5C_002DB500_002D4B2B93BEEB90_007D.ComputeStringHash(data_tag);
								num3 = 54;
								continue;
							case 242:
								clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = data_value;
								num3 = 30;
								continue;
							case 220:
								clsSYS_VAR.SYS_L_LANH_TO = data_value;
								num3 = 105;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
								{
									num3 = 166;
								}
								continue;
							case 190:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855216C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 112;
								continue;
							case 168:
								if (num4 <= 990405587)
								{
									num3 = 87;
									continue;
								}
								goto case 218;
							case 120:
							case 181:
								if (num4 != 4230679885u)
								{
									num3 = 147;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
									{
										num3 = 177;
									}
									continue;
								}
								goto case 90;
							case 86:
							case 116:
								if (num4 <= 438639236)
								{
									num3 = 58;
									continue;
								}
								goto case 141;
							case 93:
								if (num4 <= 2846604461u)
								{
									num3 = 104;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
									{
										num3 = 37;
									}
									continue;
								}
								goto case 297;
							case 52:
								clsSYS_VAR.SYS_L_HATCH = data_value;
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
								{
									num3 = 249;
								}
								continue;
							case 188:
								if (num4 > 3561039278u)
								{
									num3 = 102;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
									{
										num3 = 177;
									}
									continue;
								}
								goto case 42;
							case 76:
							case 236:
								clsSYS_VAR.SYS_L_BORDER = data_value;
								num3 = 69;
								continue;
							case 72:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC68C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 275;
									continue;
								}
								goto case 262;
							case 212:
								clsSYS_VAR.SYS_L_PILE = data_value;
								num3 = 155;
								continue;
							case 25:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x144808A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 178;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
									{
										num3 = 256;
									}
									continue;
								}
								goto case 2;
							case 264:
							case 302:
								if (num4 != 1119195468)
								{
									num3 = 102;
									continue;
								}
								goto case 25;
							case 13:
							case 40:
								if (num4 != 1091979532)
								{
									num3 = 129;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
									{
										num3 = 186;
									}
									continue;
								}
								goto case 88;
							case 227:
							case 256:
								clsSYS_VAR.SYS_L_Plotter = data_value;
								num3 = 153;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
								{
									num3 = 44;
								}
								continue;
							case 253:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61104 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 46;
									continue;
								}
								goto case 70;
							case 297:
								if (num4 != 3173537809u)
								{
									num3 = 204;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
									{
										num3 = 34;
									}
									continue;
								}
								goto case 81;
							case 177:
							case 298:
								if (num4 != 3802249638u)
								{
									num3 = 57;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
									{
										num3 = 276;
									}
									continue;
								}
								goto case 270;
							case 139:
								if (num4 > 598560193)
								{
									num3 = 152;
									continue;
								}
								goto case 248;
							case 149:
							case 183:
								if (num4 != 3336219793u)
								{
									num3 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
									{
										num3 = 17;
									}
									continue;
								}
								goto case 268;
							case 145:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 283:
								return;
								IL_0070:
								num6 = num5;
								goto IL_0074;
								IL_0074:
								num3 = num6;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 300;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 298;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num7 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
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
									goto end_IL_2955;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
								{
									num7 = 6;
								}
								continue;
								end_IL_2955:
								break;
							}
						}
					}
				case 2:
					return;
				case 1:
					arrayList = TGvcgwfj8GeIfAfB9W6.vIEfNhHS2C(P_0);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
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

	private static string r7PqoEPHHv()
	{
		int num = 2;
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
							goto case 31;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4DB1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), clsSYS_VAR.SYS_L_STEEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B68EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), clsSYS_VAR.SYS_L_HATCH_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 2:
						arrayList = new ArrayList();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 30;
						}
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73010D1A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), clsSYS_VAR.SYS_L_TEXT_TMCS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 42;
						continue;
					case 34:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB617E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), clsSYS_VAR.SYS_L_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 5;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B6824 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), clsSYS_VAR.SYS_L_TEXT_TCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 39;
						continue;
					case 13:
					case 22:
						return result;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730109CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), clsSYS_VAR.SYS_L_AXIS_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 15;
						}
						continue;
					case 17:
						result = TGvcgwfj8GeIfAfB9W6.U2BfH7OSBk(arrayList);
						num = 22;
						break;
					case 41:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA9B5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), clsSYS_VAR.SYS_L_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 40;
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BDE21 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), clsSYS_VAR.SYS_L_STEEL_SNODE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62EF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), clsSYS_VAR.SYS_L_TEXT_BANVE_TEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B6C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), clsSYS_VAR.SYS_L_WALL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 8;
						}
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801E7A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), clsSYS_VAR.SYS_L_SOTHEP_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F806 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), clsSYS_VAR.SYS_L_Plotter_Block), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 11;
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119005 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), clsSYS_VAR.SYS_L_TEXT_TMC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 9;
						}
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870118C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), clsSYS_VAR.SYS_L_STIRRUP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 41;
						}
						continue;
					case 44:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C84C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), clsSYS_VAR.SYS_L_STEEL_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -2079371221 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), clsSYS_VAR.SYS_L_BEAM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						continue;
					case 43:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51336 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), clsSYS_VAR.SYS_L_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						continue;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD48D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), clsSYS_VAR.SYS_L_TEXT_THCT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A9F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), clsSYS_VAR.SYS_L_STEEL_TOP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119FDD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), clsSYS_VAR.SYS_L_HATCH_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 18;
						}
						continue;
					case 42:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AC78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), clsSYS_VAR.SYS_L_THONGKE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 37;
						continue;
					case 37:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4BF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), clsSYS_VAR.SYS_L_THONGKE_THIN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406D43 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), clsSYS_VAR.SYS_L_Plotter), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x697879B5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), clsSYS_VAR.SYS_L_SSD), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 13;
						}
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C86A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), clsSYS_VAR.SYS_L_CHI), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 36;
						}
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0683C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), clsSYS_VAR.SYS_L_XREF), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						continue;
					case 40:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F626 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), clsSYS_VAR.SYS_L_TEXT_SLCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2B3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), clsSYS_VAR.SYS_L_KHONG_IN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
						{
							num3 = 34;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552DAC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), clsSYS_VAR.SYS_L_TEXT_BANVE_SO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406673 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), clsSYS_VAR.SYS_L_AXIS_LABEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 45;
						continue;
					case 35:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A54E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), clsSYS_VAR.SYS_L_DIM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 32;
						}
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x144804AC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_L_HATCH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 43;
						continue;
					case 45:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x144803B0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_L_AXIS_SUB), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 9;
						break;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF9F8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), clsSYS_VAR.SYS_L_LANH_TO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 29;
						}
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2A4C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), clsSYS_VAR.SYS_L_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 38;
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4BD5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), clsSYS_VAR.SYS_L_AXIS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448065C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_L_STEEL_BOTTOM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 44;
						break;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480834 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), clsSYS_VAR.SYS_L_XREF_LOCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BCF1D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), clsSYS_VAR.SYS_L_COMMENT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 0;
						}
						continue;
					case 38:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87013A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), clsSYS_VAR.SYS_L_COLUMN_FINISH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 35;
						break;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7716C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), clsSYS_VAR.SYS_L_SOTHEP_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77034 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), clsSYS_VAR.SYS_L_BORDER), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 10;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540607D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), clsSYS_VAR.SYS_L_SSD_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 52;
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

	private static string wypqIv6Ye5()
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
							goto case 1;
						}
						goto case 3;
					case 1:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						return result;
					case 2:
						break;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552CA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), clsSYS_VAR.SYS_TextStyle), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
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
			result = TGvcgwfj8GeIfAfB9W6.U2BfH7OSBk(arrayList);
			num = 10;
		}
	}

	private static void oh5qhxKDD6(object P_0)
	{
		int num = 1;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num5 = default;
		string data_tag = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 4;
						while (true)
						{
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num5 != 19)
								{
									if (num5 != 999)
									{
										return;
									}
									goto IL_005f;
								}
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2119E49 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
									{
										num3 = 5;
									}
									continue;
								}
								goto case 0;
							case 1:
								if (!flag)
								{
									num3 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
									{
										num3 = 6;
									}
									continue;
								}
								goto case 11;
							case 6:
								sTR_DATA_TAG2 = default;
								num3 = 3;
								continue;
							case 0:
								clsSYS_VAR.SYS_TextStyle = data_value;
								num3 = 2;
								continue;
							case 5:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 10;
								continue;
							case 2:
							case 4:
							case 7:
							case 9:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
								{
									num3 = 12;
								}
								continue;
							case 10:
							{
								data_tag = sTR_DATA_TAG3.data_tag;
								int num4 = 19;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num4 = 2;
								}
								num5 = num4;
								goto IL_005f;
							}
							case 11:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
									{
										num3 = 1;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 3:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 8:
								return;
								IL_005f:
								num3 = num5;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 5;
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
									{
										num6 = 6;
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
				case 1:
					arrayList = TGvcgwfj8GeIfAfB9W6.vIEfNhHS2C(P_0);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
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

	private static string orDq9F1Zii()
	{
		int num = 1;
		ArrayList arrayList = default;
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
						if (num2 == 11)
						{
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94D50 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), clsSYS_VAR.SYS_HatchPattern_BetongLot), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto end_IL_0014;
					case 1:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						result = TGvcgwfj8GeIfAfB9W6.U2BfH7OSBk(arrayList);
						num3 = 4;
						continue;
					case 3:
					case 4:
						return result;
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
			while (num2 == 992);
			AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A7E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), clsSYS_VAR.SYS_HatchPattern_BetongCotThep), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
			{
				num = 9;
			}
		}
	}

	private static void iGVqjF6V2F(object P_0)
	{
		int num = 2;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num5 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		string data_value = default;
		string data_tag = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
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
					arrayList = TGvcgwfj8GeIfAfB9W6.vIEfNhHS2C(P_0);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 7;
						while (true)
						{
							int num4;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num5 != 23)
								{
									if (num5 == 1003)
									{
										goto IL_0087;
									}
									goto case 10;
								}
								goto case 4;
							case 1:
								sTR_DATA_TAG2 = default;
								num3 = 9;
								continue;
							case 4:
								clsSYS_VAR.SYS_HatchPattern_BetongLot = data_value;
								num4 = 13;
								goto IL_0083;
							case 11:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801284 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num4 = 23;
								goto IL_0083;
							case 5:
								if (!flag)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
									{
										num3 = 15;
									}
									continue;
								}
								goto case 8;
							case 10:
								clsSYS_VAR.SYS_HatchPattern_BetongCotThep = data_value;
								num3 = 6;
								continue;
							case 0:
							case 2:
							case 6:
							case 7:
							case 13:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
								{
									num3 = 21;
								}
								continue;
							case 14:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num3 = 3;
								}
								continue;
							case 12:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DCC36 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 20;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
									{
										num3 = 11;
									}
									continue;
								}
								goto case 10;
							case 3:
								data_tag = sTR_DATA_TAG3.data_tag;
								num4 = 12;
								goto IL_0083;
							case 8:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
									{
										num3 = 1;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 9:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 15:
								return;
								IL_0083:
								num5 = num4;
								goto IL_0087;
								IL_0087:
								num3 = num5;
								continue;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 14;
						}
					}
					finally
					{
						int num6;
						if (!(enumerator is IDisposable))
						{
							num6 = 2;
							goto IL_0332;
						}
						goto IL_037a;
						IL_037a:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num6 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
						{
							num6 = 1;
						}
						goto IL_0332;
						IL_0332:
						while (true)
						{
							switch (num6)
							{
							default:
								if (num7 == 990)
								{
									goto IL_032e;
								}
								break;
							case 2:
								goto end_IL_0332;
							case 0:
								break;
							case 1:
								goto end_IL_0332;
							}
							goto IL_037a;
							IL_032e:
							num6 = num7;
							continue;
							end_IL_0332:
							break;
						}
					}
				case 0:
					return;
				}
				break;
			}
		}
	}

	private static string HYKq5rgDqm()
	{
		int num = 9;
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
							goto case 5;
						}
						text = wypqIv6Ye5();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A850 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F77DBE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num3 = 7;
						}
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D27BA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 8:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
						text = FIIqAKan6G();
						num3 = 5;
						continue;
					case 10:
						text = r7PqoEPHHv();
						num3 = 11;
						continue;
					case 12:
						text = TGvcgwfj8GeIfAfB9W6.U2BfH7OSBk(arrayList);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 17;
						}
						continue;
					case 7:
						text = orDq9F1Zii();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						text = "";
						num = 8;
						break;
					case 4:
					case 6:
						return result;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D278A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num = 19;
						}
						break;
					case 2:
						result = text;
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

	private static void lTGqHVkHlV(object P_0)
	{
		int num = 2;
		int num9 = default;
		IEnumerator enumerator = default;
		int num5 = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_value = default;
		bool flag = default;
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
					goto IL_0025;
				case 1:
					try
					{
						ArrayList arrayList = TGvcgwfj8GeIfAfB9W6.vIEfNhHS2C(P_0);
						int num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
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
									int num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num4 = 13;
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
													goto IL_00cf;
												}
												goto case 10;
											}
											data_tag = sTR_DATA_TAG3.data_tag;
											num4 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
											{
												num4 = 23;
											}
											continue;
										case 9:
											xNBqToU5vI(data_value);
											num4 = 17;
											continue;
										case 1:
										case 15:
											iGVqjF6V2F(data_value);
											num6 = 8;
											goto IL_00cb;
										case 7:
										{
											object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											if (obj == null)
											{
												num4 = 21;
												continue;
											}
											sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
											break;
										}
										case 2:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A9CF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num4 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
												{
													num4 = 10;
												}
												continue;
											}
											goto case 0;
										case 19:
											if (!flag)
											{
												num4 = 23;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
												{
													num4 = 18;
												}
												continue;
											}
											goto case 7;
										case 22:
											data_value = sTR_DATA_TAG3.data_value;
											num6 = 30;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
											{
												num6 = 18;
											}
											goto IL_00cb;
										case 20:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9446A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num4 = 12;
												continue;
											}
											goto case 3;
										case 3:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -776048582 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num4 = 2;
												continue;
											}
											goto case 10;
										case 12:
										case 14:
											yRpqwT66Ua(data_value);
											num4 = 29;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
											{
												num4 = 0;
											}
											continue;
										case 10:
											oh5qhxKDD6(data_value);
											num4 = 5;
											continue;
										case 0:
										case 4:
										case 5:
										case 8:
										case 11:
										case 13:
										case 17:
											flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num4 = 19;
											continue;
										case 21:
											sTR_DATA_TAG2 = default;
											num4 = 16;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
											{
												num4 = 11;
											}
											continue;
										case 6:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1ADE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num4 = 20;
												continue;
											}
											goto case 9;
										case 16:
											sTR_DATA_TAG = sTR_DATA_TAG2;
											break;
										case 18:
											return;
											IL_00cf:
											num4 = num5;
											continue;
											IL_00cb:
											num5 = num6;
											goto IL_00cf;
										}
										sTR_DATA_TAG3 = sTR_DATA_TAG;
										num4 = 25;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
										{
											num4 = 22;
										}
									}
								}
								finally
								{
									int num7;
									if (!(enumerator is IDisposable))
									{
										num7 = 2;
										goto IL_04c4;
									}
									goto IL_050c;
									IL_050c:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num7 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num7 = 6;
									}
									goto IL_04c4;
									IL_04c4:
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 990)
											{
												goto IL_04c0;
											}
											goto end_IL_04c4;
										case 2:
											goto end_IL_04c4;
										case 1:
											break;
										case 0:
											goto end_IL_04c4;
										}
										goto IL_050c;
										IL_04c0:
										num7 = num8;
										continue;
										end_IL_04c4:
										break;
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
						int num10 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num10 = 1;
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
							case 1:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num10 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
								{
									num10 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					}
				case 0:
					return;
				case 2:
					break;
				}
				goto IL_0610;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0610;
				IL_0610:
				num2 = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	private static void ru8qNlRdtb()
	{
		int num = 13;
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
							goto case 26;
						}
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
						num = 29;
						break;
					case 40:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
						{
							num3 = 25;
						}
						continue;
					case 29:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 30;
						}
						continue;
					case 36:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
						num3 = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 16;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 8, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 5;
						break;
					case 28:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
						num = 14;
						break;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 32, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						continue;
					case 27:
						return;
					case 6:
						clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = 15m;
						num3 = 7;
						continue;
					case 32:
						PBTq1MIVJN();
						num3 = 27;
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 6, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						continue;
					case 26:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 0;
						}
						continue;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 12, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 43;
						}
						continue;
					case 13:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = clsSYS_VAR.SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
						num3 = 12;
						continue;
					case 25:
						clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = clsSYS_VAR.SYS_File_Style_Default;
						num3 = 26;
						continue;
					case 14:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
						num3 = 41;
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 14, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 19;
						}
						continue;
					case 34:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 37;
						}
						continue;
					case 7:
						clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
						{
							num3 = 35;
						}
						continue;
					case 31:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = 1.5m;
						num3 = 6;
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 25, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						continue;
					case 20:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 34;
						}
						continue;
					case 4:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
						num = 48;
						break;
					case 3:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = 8m;
						num3 = 22;
						continue;
					case 11:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = 1m;
						num3 = 30;
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 10, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 39;
						break;
					case 23:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406C51 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
						num3 = 4;
						continue;
					case 12:
						clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A9F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 23;
						}
						continue;
					case 0:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
						num3 = 16;
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 18, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						continue;
					case 30:
						clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 2;
						}
						continue;
					case 16:
						clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 11;
						}
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 16, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 17;
						}
						continue;
					case 35:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 9;
						continue;
					case 18:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 28;
						}
						continue;
					case 22:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = 6m;
						num3 = 31;
						continue;
					case 41:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
						num3 = 20;
						continue;
					case 2:
						clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = 2m;
						num3 = 3;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 22, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 1;
						}
						continue;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 28, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 20, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						continue;
					case 37:
						clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
						num3 = 36;
						continue;
					case 38:
						clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 18;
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

	private static void PBTq1MIVJN()
	{
		int num = 20;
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
							goto case 7;
						}
						clsSYS_VAR.SYS_L_AXIS_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB1BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 38;
						continue;
					case 7:
						clsSYS_VAR.SYS_L_COLUMN_FINISH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D24E2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 8;
						}
						continue;
					case 34:
						clsSYS_VAR.SYS_L_DIM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB619B0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 41;
						continue;
					case 20:
						clsSYS_VAR.SYS_L_AXIS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36513 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num = 52;
						break;
					case 30:
						clsSYS_VAR.SYS_HatchPattern_BetongLot = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E963D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911);
						num3 = 18;
						continue;
					case 0:
						clsSYS_VAR.SYS_L_Plotter_Block = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D43AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 39;
						}
						continue;
					case 40:
						clsSYS_VAR.SYS_L_TEXT_TMCS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508015F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num3 = 28;
						continue;
					case 4:
						clsSYS_VAR.SYS_L_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D248A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 7;
						continue;
					case 35:
						clsSYS_VAR.SYS_L_TEXT_BANVE_SO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7794C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 19;
						}
						continue;
					case 11:
						clsSYS_VAR.SYS_L_BORDER = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3A2B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
						num3 = 2;
						continue;
					case 28:
						clsSYS_VAR.SYS_L_THONGKE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -116321612 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 23;
						}
						continue;
					case 1:
						clsSYS_VAR.SYS_L_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E4F5F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
						num3 = 35;
						continue;
					case 14:
						clsSYS_VAR.SYS_L_STEEL_TOP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF1C2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num3 = 29;
						continue;
					case 42:
						clsSYS_VAR.SYS_L_STEEL_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04BB18 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb);
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 42;
						}
						continue;
					case 13:
						clsSYS_VAR.SYS_HatchPattern_BetongCotThep = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21199FB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 36;
						}
						continue;
					case 17:
						clsSYS_VAR.SYS_L_TEXT_TMC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA289 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						num3 = 40;
						continue;
					case 22:
						clsSYS_VAR.SYS_L_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A416 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num = 5;
						break;
					case 5:
						clsSYS_VAR.SYS_L_KHONG_IN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x15406ED7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 12;
						}
						continue;
					case 10:
						clsSYS_VAR.SYS_L_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36759 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f);
						num3 = 33;
						continue;
					case 23:
						clsSYS_VAR.SYS_L_HATCH_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE86E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
						num3 = 32;
						continue;
					case 43:
						clsSYS_VAR.SYS_L_STEEL_SNODE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137FC26 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num3 = 14;
						continue;
					case 38:
						clsSYS_VAR.SYS_L_AXIS_LABEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA33E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb);
						num3 = 27;
						continue;
					case 45:
						clsSYS_VAR.SYS_L_STEEL_BOTTOM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B948AE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 4;
						}
						continue;
					case 21:
						clsSYS_VAR.SYS_L_XREF = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x2157A8BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num = 15;
						break;
					case 9:
						clsSYS_VAR.SYS_L_THONGKE_THIN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BB8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 26;
						}
						continue;
					case 3:
						clsSYS_VAR.SYS_L_TEXT_TCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61F0A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 0;
						}
						continue;
					case 41:
						clsSYS_VAR.SYS_L_HATCH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF7D2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num3 = 23;
						continue;
					case 15:
						clsSYS_VAR.SYS_L_XREF_LOCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB42D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 24;
						}
						continue;
					case 29:
						clsSYS_VAR.SYS_L_STIRRUP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552880 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 33;
						}
						continue;
					case 27:
						clsSYS_VAR.SYS_L_AXIS_SUB = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FA11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num3 = 31;
						continue;
					case 25:
						clsSYS_VAR.SYS_L_TEXT_SLCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A2EC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 3;
						continue;
					case 31:
						clsSYS_VAR.SYS_L_BEAM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51DBA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
						num3 = 11;
						continue;
					case 36:
						clsSYS_VAR.SYS_L_SSD = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A320 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 6;
						continue;
					case 16:
						clsSYS_VAR.SYS_L_SOTHEP_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FC6B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num = 36;
						break;
					case 39:
						clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E4E6D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 16;
						}
						continue;
					case 44:
						clsSYS_VAR.SYS_L_TEXT_THCT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26278A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						num3 = 17;
						continue;
					case 32:
						clsSYS_VAR.SYS_L_HATCH_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB619F6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f);
						num3 = 22;
						continue;
					case 8:
						clsSYS_VAR.SYS_L_COMMENT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA032DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 34;
						continue;
					case 12:
						clsSYS_VAR.SYS_L_LANH_TO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06BC4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 44;
						}
						continue;
					case 2:
						clsSYS_VAR.SYS_L_CHI = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94EAA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c);
						num3 = 4;
						continue;
					case 19:
						clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C665E3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 25;
						continue;
					case 33:
						clsSYS_VAR.SYS_L_Plotter = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x7CF8B420 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 0;
						}
						continue;
					case 24:
						clsSYS_VAR.SYS_TextStyle = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF262 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num3 = 13;
						continue;
					case 18:
						return;
					case 6:
						clsSYS_VAR.SYS_L_SSD_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BD421 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54);
						num3 = 37;
						continue;
					case 37:
						clsSYS_VAR.SYS_L_STEEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4371 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 52;
						}
						continue;
					case 26:
						clsSYS_VAR.SYS_L_WALL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC5DF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
						num3 = 21;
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
					if (num == 990)
					{
						break;
					}
					goto case 2;
				case 2:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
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

	public static decimal Get_TextHeight_BIG(int DrawScale)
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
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
				result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	public static decimal Get_TextSpace(int DrawScale)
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
					if (num == 991)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 3:
					return result;
				case 1:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
					{
						num2 = 7;
					}
					break;
				case 2:
					clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = new decimal(0.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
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
					goto IL_0025;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 2:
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
					goto IL_0029;
				case 0:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 3;
					continue;
				case 1:
					clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = new decimal(3.2 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
				case 3:
					break;
				}
				goto IL_00aa;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_00aa;
				IL_00aa:
				return result;
			}
		}
	}

	public static int Get_DimFoot2(int DrawScale)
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
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
					{
						num2 = 1;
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
				clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = new decimal(2.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
				num2 = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
				{
					num2 = 2;
				}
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
						break;
					}
					goto case 1;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
					{
						num2 = 2;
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

	public static string Get_DimStyle(int DrawScale)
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
					result = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F814B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(DrawScale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_008a;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_008a;
				IL_008a:
				return result;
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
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

	static Helper_KCSConfig()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool EFVXQZwM9YBRhN6AKNs7()
	{
		return dM5uqGwMhyvBFIi0jtbJ == null;
	}

	internal static Helper_KCSConfig NQ2IRpwMjPQNkhkXfSU5()
	{
		return dM5uqGwMhyvBFIi0jtbJ;
	}
}
