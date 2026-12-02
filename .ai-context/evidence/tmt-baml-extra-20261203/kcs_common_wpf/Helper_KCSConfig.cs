using System;
using System.Collections;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using kcs_common;
using lmDxh9uRjQGwMgUkd1S;
using uiSSwhCnwbjHp1nE6fL;

namespace kcs_common_wpf;

[StandardModule]
public sealed class Helper_KCSConfig
{
	private static Helper_KCSConfig hKxOAZwk3ihAaPiwrc6y;

	public static void File_Save_KCS_Config()
	{
		int num = 1;
		string text = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						return;
					case 1:
						text = Ybxun75FlY();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(kcs_common.clsSYS_VAR.File_KCS_Config, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 5;
						}
						continue;
					case 6:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 5;
						continue;
					case 4:
						if (flag)
						{
							num = 3;
							break;
						}
						goto case 2;
					case 0:
						flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(kcs_common.clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 4;
						continue;
					case 2:
						streamWriter = new StreamWriter(kcs_common.clsSYS_VAR.File_KCS_Config, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 6;
						continue;
					case 5:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num = 13;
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

	public static void File_Load_KCS_Config()
	{
		int num = 2;
		StreamReader streamReader = default;
		int num5 = default;
		int num7 = default;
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
						if (num2 != 14)
						{
							goto end_IL_0014;
						}
						try
						{
							string text = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
							int num4 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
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
									goto end_IL_0193;
								}
								xxgu0CCsiy(text);
								num4 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
								{
									num4 = 1;
								}
								continue;
								end_IL_0193:
								break;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num6 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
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
								case 2:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
									{
										num6 = 0;
									}
									continue;
								case 0:
									dwKucPqK7D();
									num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
									{
										num6 = 3;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
						goto case 4;
					case 5:
						return;
					case 6:
						return;
					case 2:
						flag = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(kcs_common.clsSYS_VAR.File_KCS_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						dwKucPqK7D();
						num3 = 5;
						continue;
					case 4:
						lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
					case 3:
						break;
					case 1:
						if (!flag)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
							{
								num3 = 0;
							}
							continue;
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
			while (num2 == 995);
			streamReader = new StreamReader(kcs_common.clsSYS_VAR.File_KCS_Config, detectEncodingFromByteOrderMarks: true);
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
			{
				num = 14;
			}
		}
	}

	private static string l8Suu9rKmN()
	{
		int num = 8;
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
							goto case 3;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EC40F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 20;
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9937F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 21;
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F262A34 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), RCPiN8uDSEYRG9OBvss.bsiutATApG(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B07EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290))), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 3;
						}
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA0B43 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BC94D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num3 = 29;
						}
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36E27 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 9;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47204264 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 40;
						}
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -949875325 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 18;
						}
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F2F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 23;
						break;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46A5D1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6989AD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 11;
						break;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855273A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						continue;
					case 8:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 7;
						}
						continue;
					case 5:
						result = lh7qetCVhPWgu1mQPXA.sKnC0oyOJd(arrayList);
						num3 = 4;
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BDB0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 5;
						continue;
					case 6:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA038E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x154064E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num = 40;
						}
						break;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x56112EB7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EBFA9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B3549 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 22;
						}
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x870E988 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F36C77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 6;
						break;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26D10A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 19;
						}
						continue;
					case 23:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x28F74A3A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 16;
						}
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21945BB3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), wmZUpJT9pkQmvUI3BhYB.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien, wmZUpJT9pkQmvUI3BhYB.LMST9VtfcF5)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E6CEE8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D05CF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 2;
						break;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0C62B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 0;
						}
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4EFB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						continue;
					case 4:
					case 28:
						return result;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5504C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 34;
						}
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5AD70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 23;
						}
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A3521 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 26;
						break;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAF59 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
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

	private static void A1wuCkJHRI(object P_0)
	{
		int num = 4;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num6 = default;
		string data_value = default;
		uint num5 = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		int num9 = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 5:
						return;
					case 0:
						break;
					case 3:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 73;
							while (true)
							{
								int num7;
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
								switch (num4)
								{
								default:
									if (num6 != 241)
									{
										if (num6 == 1221)
										{
											goto IL_00ae;
										}
										goto case 90;
									}
									goto case 57;
								case 183:
								case 230:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = data_value;
									num4 = 100;
									continue;
								case 98:
									if (num5 <= 1488217776)
									{
										num4 = 206;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
										{
											num4 = 30;
										}
										continue;
									}
									goto case 227;
								case 97:
									if (num5 != 4067840519u)
									{
										num4 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
										{
											num4 = 221;
										}
										continue;
									}
									goto case 12;
								case 64:
									if (num5 != 234860177)
									{
										num4 = 38;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
										{
											num4 = 101;
										}
										continue;
									}
									goto case 200;
								case 190:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 18;
									continue;
								case 59:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B552BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 205;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
										{
											num4 = 140;
										}
										continue;
									}
									goto case 0;
								case 103:
								case 144:
									if (num5 != 3848156729u)
									{
										num4 = 88;
										continue;
									}
									goto case 177;
								case 57:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 131;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num4 = 2;
									}
									continue;
								case 89:
								case 189:
									if (num5 != 2226663794u)
									{
										num4 = 210;
										continue;
									}
									goto case 93;
								case 158:
								case 218:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num7 = 20;
									goto IL_00aa;
								case 53:
								case 147:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = data_value;
									num4 = 49;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
									{
										num4 = 145;
									}
									continue;
								case 72:
									if (num5 != 3628602321u)
									{
										num4 = 206;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
										{
											num4 = 174;
										}
										continue;
									}
									goto case 186;
								case 106:
								case 113:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 52;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num4 = 121;
									}
									continue;
								case 145:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B624A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 75;
										continue;
									}
									goto case 6;
								case 55:
								case 77:
									if (num5 != 4131618605u)
									{
										num4 = 81;
										continue;
									}
									goto case 145;
								case 56:
								case 220:
									if (num5 != 4135861428u)
									{
										num4 = 68;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
										{
											num4 = 5;
										}
										continue;
									}
									goto case 219;
								case 9:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E84FC7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 18;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
										{
											num4 = 99;
										}
										continue;
									}
									goto case 0;
								case 124:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EC5EF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 61;
										continue;
									}
									goto case 0;
								case 116:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6D9F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 192;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
										{
											num4 = 1;
										}
										continue;
									}
									goto case 0;
								case 70:
								case 174:
									if (num5 != 3641832461u)
									{
										num4 = 103;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
										{
											num4 = 134;
										}
										continue;
									}
									goto case 170;
								case 13:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x39F77B7F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 208;
										continue;
									}
									goto case 0;
								case 182:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5E9A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num7 = 94;
										goto IL_00aa;
									}
									goto case 0;
								case 8:
								case 19:
									if (num5 != 4084618138u)
									{
										num7 = 198;
										goto IL_00aa;
									}
									goto case 45;
								case 69:
								case 214:
									if (num5 != 1917027698)
									{
										num4 = 80;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
										{
											num4 = 41;
										}
										continue;
									}
									goto case 37;
								case 68:
								case 212:
									if (num5 != 4274230581u)
									{
										num4 = 91;
										continue;
									}
									goto case 194;
								case 44:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 199;
									continue;
								case 171:
									if (num5 != 1810848762)
									{
										num4 = 69;
										continue;
									}
									goto case 127;
								case 186:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE09CBC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 218;
										continue;
									}
									goto case 0;
								case 114:
									if (num5 > 3641832461u)
									{
										num4 = 103;
										continue;
									}
									goto case 72;
								case 154:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F390E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num7 = 241;
									goto IL_00aa;
								case 17:
								case 195:
									if (num5 != 3015179753u)
									{
										num4 = 36;
										continue;
									}
									goto case 163;
								case 35:
									if (num5 != 4128853848u)
									{
										num4 = 126;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
										{
											num4 = 77;
										}
										continue;
									}
									goto case 226;
								case 156:
									data_tag = sTR_DATA_TAG3.data_tag;
									num4 = 105;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
									{
										num4 = 136;
									}
									continue;
								case 2:
									if (num5 > 459820497)
									{
										num4 = 117;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num4 = 106;
										}
										continue;
									}
									goto case 64;
								case 105:
									if (num5 > 2226663794u)
									{
										num4 = 168;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
										{
											num4 = 51;
										}
										continue;
									}
									goto case 71;
								case 61:
								case 148:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array = RCPiN8uDSEYRG9OBvss.ivKuYM66Sd(data_value, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2116C6B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
									num4 = 67;
									continue;
								case 165:
									if (num5 <= 3981646622u)
									{
										num4 = 110;
										continue;
									}
									goto case 97;
								case 41:
								case 160:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 132;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
									{
										num4 = 191;
									}
									continue;
								case 83:
								case 151:
									if (num5 != 1699924795)
									{
										num4 = 65;
										continue;
									}
									goto case 59;
								case 85:
								case 86:
									if (num5 != 3981646622u)
									{
										num4 = 34;
										continue;
									}
									goto case 120;
								case 111:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x25FC2A15 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 118;
										continue;
									}
									goto case 0;
								case 12:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720BE44 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num7 = 4;
									goto IL_00aa;
								case 127:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881234 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 183;
									continue;
								case 5:
								case 63:
									if (num5 != 459820497)
									{
										num4 = 196;
										continue;
									}
									goto case 116;
								case 149:
									if (num5 != 2511802894u)
									{
										num4 = 195;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
										{
											num4 = 147;
										}
										continue;
									}
									goto case 58;
								case 140:
								case 197:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 81;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
									{
										num4 = 14;
									}
									continue;
								case 46:
								case 94:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 15;
									continue;
								case 170:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1174 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 51;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
										{
											num4 = 95;
										}
										continue;
									}
									goto case 126;
								case 92:
								case 168:
									if (num5 <= 3918033043u)
									{
										num4 = 107;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
										{
											num4 = 241;
										}
										continue;
									}
									goto case 135;
								case 6:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 194;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
									{
										num4 = 223;
									}
									continue;
								case 163:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1140 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 153;
										continue;
									}
									goto case 0;
								case 173:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720434A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 147;
										continue;
									}
									goto case 0;
								case 184:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E3ED1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 127;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
										{
											num4 = 104;
										}
										continue;
									}
									goto case 115;
								case 222:
									if (num5 <= 1917027698)
									{
										num4 = 171;
										continue;
									}
									goto case 28;
								case 112:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 232;
									continue;
								case 176:
									if (num5 <= 3015179753u)
									{
										num7 = 149;
										goto IL_00aa;
									}
									goto case 7;
								case 4:
								case 166:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 211;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
									{
										num4 = 166;
									}
									continue;
								case 93:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE06316 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 142;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
										{
											num4 = 92;
										}
										continue;
									}
									goto case 32;
								case 136:
									num5 = _003CPrivateImplementationDetails_003E_007B6B7B14D3_002DAED5_002D125A_002D8930_002DD1D00661B6EB_007D.ComputeStringHash(data_tag);
									num4 = 105;
									continue;
								case 133:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 81;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
									{
										num4 = 33;
									}
									continue;
								case 130:
								case 217:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = data_value;
									num4 = 42;
									continue;
								case 219:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7754A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
										{
											num4 = 104;
										}
										continue;
									}
									goto case 112;
								case 228:
									if (num5 != 495837944)
									{
										num4 = 119;
										continue;
									}
									goto case 182;
								case 78:
								case 118:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 169;
									continue;
								case 0:
								case 10:
								case 11:
								case 14:
								case 15:
								case 16:
								case 18:
								case 20:
								case 21:
								case 33:
								case 34:
								case 36:
								case 40:
								case 42:
								case 47:
								case 48:
								case 49:
								case 50:
								case 51:
								case 52:
								case 54:
								case 60:
								case 62:
								case 65:
								case 66:
								case 67:
								case 73:
								case 74:
								case 75:
								case 80:
								case 81:
								case 82:
								case 87:
								case 91:
								case 95:
								case 100:
								case 101:
								case 102:
								case 104:
								case 108:
								case 121:
								case 123:
								case 128:
								case 129:
								case 131:
								case 132:
								case 134:
								case 138:
								case 139:
								case 141:
								case 142:
								case 146:
								case 155:
								case 161:
								case 162:
								case 164:
								case 169:
								case 175:
								case 179:
								case 185:
								case 188:
								case 191:
								case 193:
								case 196:
								case 198:
								case 199:
								case 202:
								case 203:
								case 204:
								case 206:
								case 207:
								case 210:
								case 211:
								case 213:
								case 215:
								case 216:
								case 223:
								case 232:
								case 233:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 26;
									continue;
								case 115:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 82;
									continue;
								case 84:
								case 88:
									if (num5 != 3918033043u)
									{
										num4 = 206;
										continue;
									}
									goto case 154;
								case 125:
									sTR_DATA_TAG2 = default;
									num4 = 31;
									continue;
								case 194:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26D63C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 157;
									continue;
								case 167:
								case 180:
									if (num5 > 4131618605u)
									{
										num4 = 199;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
										{
											num4 = 220;
										}
										continue;
									}
									goto case 35;
								case 30:
									if (num5 != 1408221834)
									{
										num4 = 231;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
										{
											num4 = 119;
										}
										continue;
									}
									goto case 184;
								case 109:
								case 208:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = Y0TSC9T9nsCpexJKChdn.DwUTAOlWLtI(data_value, Y0TSC9T9nsCpexJKChdn.CsFT90UM6u2);
									num4 = 74;
									continue;
								case 150:
									data_value = sTR_DATA_TAG3.data_value;
									num4 = 156;
									continue;
								case 143:
								case 157:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = Helper_String.KCS_StringToInteger(data_value);
									num4 = 164;
									continue;
								case 205:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62746 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 148;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
										{
											num4 = 10;
										}
										continue;
									}
									goto case 44;
								case 117:
								case 221:
									if (num5 > 507962101)
									{
										num4 = 23;
										continue;
									}
									goto case 228;
								case 27:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953AC5D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 122;
										continue;
									}
									goto case 0;
								case 200:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE94C7A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 203;
										continue;
									}
									goto case 133;
								case 32:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_App_KSM_isStartup_withCAD = Helper_String.KCS_StringToBoolean(data_value);
									num4 = 202;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
									{
										num4 = 185;
									}
									continue;
								case 229:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 145;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
									{
										num4 = 52;
									}
									continue;
								case 3:
								case 231:
									if (num5 != 1488217776)
									{
										num4 = 162;
										continue;
									}
									goto case 27;
								case 177:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1218180454 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 139;
										continue;
									}
									goto case 137;
								case 24:
								case 225:
									if (num5 != 1210985884)
									{
										num4 = 47;
										continue;
									}
									goto case 111;
								case 90:
								case 192:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 69;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
									{
										num4 = 0;
									}
									continue;
								case 110:
									if (num5 != 3973734394u)
									{
										num4 = 86;
										continue;
									}
									goto case 9;
								case 1:
								case 159:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 102;
									continue;
								case 39:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51500 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 113;
									continue;
								case 7:
									if (num5 != 3209024052u)
									{
										num4 = 25;
										continue;
									}
									goto case 205;
								case 122:
								case 201:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 60;
									continue;
								case 28:
									if (num5 != 2161423890u)
									{
										num4 = 89;
										continue;
									}
									goto case 13;
								case 137:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 207;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
									{
										num4 = 108;
									}
									continue;
								case 135:
									if (num5 > 4084618138u)
									{
										num4 = 76;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
										{
											num4 = 167;
										}
										continue;
									}
									goto case 165;
								case 226:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EC48F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 138;
										continue;
									}
									goto case 190;
								case 29:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 161;
									continue;
								case 96:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6989AD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 45;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
										{
											num4 = 204;
										}
										continue;
									}
									goto case 22;
								case 25:
								case 172:
									if (num5 != 3571724998u)
									{
										num4 = 78;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
										{
											num4 = 188;
										}
										continue;
									}
									goto case 173;
								case 58:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21195BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 192;
									continue;
								case 23:
								case 76:
									if (num5 != 1019714528)
									{
										num7 = 225;
										goto IL_00aa;
									}
									goto case 181;
								case 119:
								case 152:
									if (num5 != 507962101)
									{
										num4 = 199;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
										{
											num4 = 50;
										}
										continue;
									}
									goto case 96;
								case 99:
								case 209:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_San = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 66;
									continue;
								case 120:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE9B0BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										goto case 0;
									}
									num4 = 130;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
									{
										num4 = 32;
									}
									continue;
								case 37:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -786537687 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num4 = 160;
										continue;
									}
									goto case 0;
								case 107:
									if (num5 <= 3571724998u)
									{
										num4 = 176;
										continue;
									}
									goto case 114;
								case 178:
									if (num5 <= 1699924795)
									{
										num4 = 98;
										continue;
									}
									goto case 222;
								case 79:
								case 153:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num4 = 101;
									continue;
								case 181:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F39243 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 216;
										continue;
									}
									goto case 229;
								case 38:
								case 43:
									if (num5 != 250965205)
									{
										num7 = 63;
										goto IL_00aa;
									}
									goto case 124;
								case 45:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E84EDD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num4 = 62;
										continue;
									}
									goto case 29;
								case 227:
									if (num5 != 1603194788)
									{
										num4 = 151;
										continue;
									}
									goto case 39;
								case 22:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(data_value, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
									num4 = 207;
									continue;
								case 126:
									kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = LKJBJtT9h4y5gJdBee8j.DwUTAOlWLtI(data_value, LKJBJtT9h4y5gJdBee8j.c3ZT99ppmmH);
									num7 = 179;
									goto IL_00aa;
								case 71:
									if (num5 <= 1210985884)
									{
										num4 = 2;
										continue;
									}
									goto case 178;
								case 26:
									if (!flag)
									{
										num4 = 187;
										continue;
									}
									goto case 224;
								case 224:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num4 = 125;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
										{
											num4 = 96;
										}
										continue;
									}
									sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									break;
								}
								case 31:
									sTR_DATA_TAG = sTR_DATA_TAG2;
									break;
								case 187:
									goto end_IL_00b2;
									IL_00ae:
									num4 = num6;
									continue;
									IL_00aa:
									num6 = num7;
									goto IL_00ae;
								}
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								num4 = 150;
								continue;
								end_IL_00b2:
								break;
							}
						}
						finally
						{
							int num8;
							if (!(enumerator is IDisposable))
							{
								num8 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
								{
									num8 = 1;
								}
								goto IL_2164;
							}
							goto IL_2188;
							IL_2164:
							while (true)
							{
								switch (num8)
								{
								default:
									if (num9 == 990)
									{
										goto IL_2160;
									}
									goto end_IL_2164;
								case 0:
									break;
								case 1:
									goto end_IL_2164;
								case 2:
									goto end_IL_2164;
								}
								goto IL_2188;
								IL_2160:
								num8 = num9;
								continue;
								end_IL_2164:
								break;
							}
							goto end_IL_2127;
							IL_2188:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num8 = 2;
							goto IL_2164;
							end_IL_2127:;
						}
						goto case 2;
					case 1:
						if (!flag2)
						{
							num3 = 5;
							continue;
						}
						break;
					case 2:
						flag2 = kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale == 0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						arrayList = lh7qetCVhPWgu1mQPXA.nZ6CclMn2T(P_0);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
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
			kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
			num = 12;
		}
	}

	private static void NKcuBDc5nK(object P_0)
	{
		int num = 1;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num6 = default;
		uint num4 = default;
		string data_tag = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		int num8 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					arrayList = lh7qetCVhPWgu1mQPXA.nZ6CclMn2T(P_0);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 153;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num3 = 39;
						}
						while (true)
						{
							int num5;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num6 != 317)
								{
									if (num6 == 1297)
									{
										goto IL_009c;
									}
									goto case 267;
								}
								goto case 165;
							case 131:
								if (num4 <= 2311736045u)
								{
									num3 = 89;
									continue;
								}
								goto case 144;
							case 133:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE94504 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 24;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
									{
										num3 = 266;
									}
									continue;
								}
								goto case 2;
							case 201:
							case 248:
								if (num4 != 1131284988)
								{
									num3 = 218;
									continue;
								}
								goto case 53;
							case 68:
							case 88:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = data_value;
								num3 = 210;
								continue;
							case 224:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE948AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 240;
									continue;
								}
								goto case 2;
							case 298:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2612 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 68;
									continue;
								}
								goto case 2;
							case 112:
								if (num4 > 438639236)
								{
									num3 = 55;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
									{
										num3 = 222;
									}
									continue;
								}
								goto case 87;
							case 15:
								if (num4 != 1428043137)
								{
									num3 = 304;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
									{
										num3 = 7;
									}
									continue;
								}
								goto case 195;
							case 146:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2836 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 214;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
									{
										num3 = 312;
									}
									continue;
								}
								goto case 263;
							case 236:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E636C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 125;
									continue;
								}
								goto case 256;
							case 75:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F494 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 230;
									continue;
								}
								goto case 2;
							case 258:
								sTR_DATA_TAG2 = default;
								num3 = 297;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
								{
									num3 = 213;
								}
								continue;
							case 283:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B94CDC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 102;
									continue;
								}
								goto case 182;
							case 2:
							case 3:
							case 4:
							case 18:
							case 19:
							case 23:
							case 25:
							case 26:
							case 32:
							case 36:
							case 43:
							case 44:
							case 64:
							case 65:
							case 67:
							case 69:
							case 71:
							case 72:
							case 79:
							case 81:
							case 83:
							case 84:
							case 91:
							case 96:
							case 97:
							case 98:
							case 101:
							case 102:
							case 103:
							case 104:
							case 105:
							case 108:
							case 110:
							case 111:
							case 114:
							case 118:
							case 119:
							case 120:
							case 122:
							case 125:
							case 127:
							case 128:
							case 136:
							case 137:
							case 139:
							case 142:
							case 147:
							case 150:
							case 152:
							case 153:
							case 154:
							case 157:
							case 158:
							case 159:
							case 162:
							case 163:
							case 173:
							case 179:
							case 180:
							case 181:
							case 183:
							case 184:
							case 185:
							case 188:
							case 189:
							case 190:
							case 193:
							case 199:
							case 203:
							case 204:
							case 208:
							case 210:
							case 212:
							case 214:
							case 215:
							case 216:
							case 217:
							case 218:
							case 219:
							case 221:
							case 223:
							case 227:
							case 229:
							case 234:
							case 237:
							case 238:
							case 239:
							case 243:
							case 244:
							case 245:
							case 249:
							case 251:
							case 252:
							case 259:
							case 260:
							case 261:
							case 268:
							case 274:
							case 280:
							case 290:
							case 293:
							case 295:
							case 296:
							case 304:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 117;
								continue;
							case 63:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14480576 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 219;
									continue;
								}
								goto case 51;
							case 61:
							case 240:
								kcs_common.clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = data_value;
								num3 = 67;
								continue;
							case 7:
							case 168:
								if (num4 != 1576195119)
								{
									num3 = 199;
									continue;
								}
								goto case 145;
							case 226:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA707 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 246;
									continue;
								}
								goto case 2;
							case 198:
								if (num4 <= 1576195119)
								{
									num3 = 15;
									continue;
								}
								goto case 60;
							case 191:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB615D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 90;
									continue;
								}
								goto case 2;
							case 172:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB617E6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 31;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
									{
										num3 = 224;
									}
									continue;
								}
								goto case 2;
							case 49:
								num4 = _003CPrivateImplementationDetails_003E_007B6B7B14D3_002DAED5_002D125A_002D8930_002DD1D00661B6EB_007D.ComputeStringHash(data_tag);
								num3 = 278;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
								{
									num3 = 285;
								}
								continue;
							case 186:
							case 306:
								if (num4 != 384605320)
								{
									num3 = 73;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
									{
										num3 = 193;
									}
									continue;
								}
								goto case 209;
							case 287:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC3BA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 251;
									continue;
								}
								goto case 50;
							case 40:
							case 194:
								kcs_common.clsSYS_VAR.SYS_L_SSD = data_value;
								num3 = 190;
								continue;
							case 177:
							case 270:
								if (num4 != 1119195468)
								{
									num3 = 201;
									continue;
								}
								goto case 283;
							case 60:
								if (num4 != 1617144915)
								{
									num3 = 275;
									continue;
								}
								goto case 5;
							case 123:
							case 307:
								if (num4 != 376073992)
								{
									num3 = 215;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
									{
										num3 = 306;
									}
									continue;
								}
								goto case 100;
							case 56:
								kcs_common.clsSYS_VAR.SYS_L_WALL = data_value;
								num3 = 36;
								continue;
							case 35:
							case 74:
								if (num4 != 4230679885u)
								{
									num3 = 61;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
									{
										num3 = 212;
									}
									continue;
								}
								goto case 42;
							case 82:
								kcs_common.clsSYS_VAR.SYS_L_XREF = data_value;
								num3 = 98;
								continue;
							case 10:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63662 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 232;
									continue;
								}
								goto case 2;
							case 70:
								if (num4 != 3802249638u)
								{
									num3 = 77;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
									{
										num3 = 297;
									}
									continue;
								}
								goto case 174;
							case 28:
							case 48:
								if (num4 != 990405587)
								{
									num3 = 150;
									continue;
								}
								goto case 226;
							case 134:
								if (num4 != 1754691752)
								{
									num3 = 93;
									continue;
								}
								goto case 236;
							case 20:
								kcs_common.clsSYS_VAR.SYS_L_TEXT = data_value;
								num3 = 223;
								continue;
							case 59:
								kcs_common.clsSYS_VAR.SYS_L_COLUMN_FINISH = data_value;
								num3 = 142;
								continue;
							case 55:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1AD9C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 57;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
									{
										num3 = 4;
									}
									continue;
								}
								goto case 2;
							case 8:
								if (num4 <= 2846604461u)
								{
									num3 = 38;
									continue;
								}
								goto case 47;
							case 34:
								if (num4 != 1038360843)
								{
									num3 = 143;
									continue;
								}
								goto case 233;
							case 269:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F793C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 300;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
								{
									num3 = 58;
								}
								continue;
							case 277:
							case 291:
								if (num4 != 3219029622u)
								{
									num3 = 284;
									continue;
								}
								goto case 21;
							case 126:
								if (num4 != 66551838)
								{
									num3 = 125;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
									{
										num3 = 24;
									}
									continue;
								}
								goto case 41;
							case 155:
								if (num4 <= 1091979532)
								{
									num3 = 171;
									continue;
								}
								goto case 141;
							case 132:
							case 161:
								if (num4 != 1379039052)
								{
									num3 = 252;
									continue;
								}
								goto case 75;
							case 207:
							case 265:
								if (num4 != 2229802472u)
								{
									num3 = 85;
									continue;
								}
								goto case 228;
							case 46:
							case 166:
								if (num4 <= 3561039278u)
								{
									num5 = 273;
									goto IL_0098;
								}
								goto case 70;
							case 169:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61514 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 145;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
									{
										num3 = 179;
									}
									continue;
								}
								goto case 156;
							case 286:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB4980 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 287;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
									{
										num3 = 71;
									}
									continue;
								}
								goto case 299;
							case 33:
							case 196:
								kcs_common.clsSYS_VAR.SYS_L_THONGKE = data_value;
								num3 = 44;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
								{
									num3 = 80;
								}
								continue;
							case 51:
								kcs_common.clsSYS_VAR.SYS_L_LANH_TO = data_value;
								num3 = 180;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
								{
									num3 = 152;
								}
								continue;
							case 80:
							case 271:
								kcs_common.clsSYS_VAR.SYS_L_BEAM = data_value;
								num3 = 274;
								continue;
							case 124:
							case 264:
								if (num4 != 2115520177)
								{
									num3 = 65;
									continue;
								}
								goto case 287;
							case 100:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79443 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 164;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
									{
										num3 = 158;
									}
									continue;
								}
								goto case 45;
							case 14:
							case 211:
								if (num4 != 438639236)
								{
									num3 = 25;
									continue;
								}
								goto case 10;
							case 27:
							case 30:
								kcs_common.clsSYS_VAR.SYS_L_HATCH_PILE = data_value;
								num3 = 72;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
								{
									num3 = 204;
								}
								continue;
							case 66:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465C29 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 193;
									continue;
								}
								goto case 309;
							case 57:
							case 86:
								kcs_common.clsSYS_VAR.SYS_L_STEEL_SNODE = data_value;
								num3 = 104;
								continue;
							case 77:
							case 135:
								if (num4 != 598560193)
								{
									num3 = 311;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
									{
										num3 = 229;
									}
									continue;
								}
								goto case 129;
							case 53:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D465EB3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 95;
								continue;
							case 95:
							case 301:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_TCK = data_value;
								num3 = 304;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
								{
									num3 = 302;
								}
								continue;
							case 276:
								if (num4 != 863828822)
								{
									num3 = 48;
									continue;
								}
								goto case 281;
							case 39:
							case 202:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_BANVE_SO = data_value;
								num3 = 105;
								continue;
							case 171:
								if (num4 <= 990405587)
								{
									num3 = 276;
									continue;
								}
								goto case 34;
							case 149:
								kcs_common.clsSYS_VAR.SYS_L_STEEL_HIDDEN = data_value;
								num3 = 294;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num3 = 261;
								}
								continue;
							case 250:
							case 297:
								if (num4 != 3846027420u)
								{
									num3 = 74;
									continue;
								}
								goto case 269;
							case 148:
								if (num4 != 1115704526)
								{
									num5 = 270;
									goto IL_0098;
								}
								goto case 172;
							case 288:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B6FC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 27;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
								{
									num3 = 136;
								}
								continue;
							case 228:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62370 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 207;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
								{
									num3 = 194;
								}
								continue;
							case 45:
								kcs_common.clsSYS_VAR.SYS_L_AXIS_CIRCLE = data_value;
								num3 = 102;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num3 = 128;
								}
								continue;
							case 200:
							case 302:
								if (num4 != 2160869982u)
								{
									num3 = 207;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num3 = 92;
									}
									continue;
								}
								goto case 289;
							case 174:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E969E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 178;
									continue;
								}
								goto case 2;
							case 242:
							case 246:
								kcs_common.clsSYS_VAR.SYS_L_XREF_LOCK = data_value;
								num3 = 18;
								continue;
							case 225:
							case 232:
								kcs_common.clsSYS_VAR.SYS_L_COLUMN = data_value;
								num3 = 245;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num3 = 208;
								}
								continue;
							case 143:
							case 205:
								if (num4 != 1054065343)
								{
									num3 = 106;
									continue;
								}
								goto case 55;
							case 16:
							case 279:
								if (num4 != 3336219793u)
								{
									num3 = 113;
									continue;
								}
								goto case 285;
							case 42:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21192B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 308;
								continue;
							case 117:
								if (!flag)
								{
									num3 = 253;
									continue;
								}
								goto case 52;
							case 284:
							case 303:
								if (num4 != 3238615497u)
								{
									num3 = 79;
									continue;
								}
								goto case 286;
							case 165:
								if (num4 != 547625970)
								{
									num3 = 135;
									continue;
								}
								goto case 37;
							case 0:
							case 266:
								kcs_common.clsSYS_VAR.SYS_L_Plotter_Block = data_value;
								num3 = 234;
								continue;
							case 289:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953A8FD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num5 = 296;
									goto IL_0098;
								}
								goto case 149;
							case 94:
							case 178:
								kcs_common.clsSYS_VAR.SYS_L_HIDDEN = data_value;
								num3 = 120;
								continue;
							case 140:
								data_tag = sTR_DATA_TAG3.data_tag;
								num3 = 49;
								continue;
							case 87:
								if (num4 != 426588853)
								{
									num3 = 14;
									continue;
								}
								goto case 231;
							case 93:
							case 262:
								if (num4 != 2053870041)
								{
									num3 = 264;
									continue;
								}
								goto case 66;
							case 90:
							case 305:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_TMCS = data_value;
								num3 = 91;
								continue;
							case 247:
							case 292:
								kcs_common.clsSYS_VAR.SYS_L_AXIS_SUB = data_value;
								num3 = 111;
								continue;
							case 62:
							case 187:
								kcs_common.clsSYS_VAR.SYS_L_KHONG_IN = data_value;
								num3 = 239;
								continue;
							case 12:
							case 167:
								kcs_common.clsSYS_VAR.SYS_L_AXIS = data_value;
								num3 = 101;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
								{
									num3 = 316;
								}
								continue;
							case 89:
								if (num4 > 1727270021)
								{
									num3 = 206;
									continue;
								}
								goto case 198;
							case 129:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F368F3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 80;
								continue;
							case 141:
								if (num4 <= 1131284988)
								{
									num3 = 148;
									continue;
								}
								goto case 175;
							case 13:
							case 31:
								kcs_common.clsSYS_VAR.SYS_L_PILE = data_value;
								num3 = 259;
								continue;
							case 6:
							case 308:
								kcs_common.clsSYS_VAR.SYS_L_STEEL = data_value;
								num3 = 176;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
								{
									num3 = 157;
								}
								continue;
							case 257:
								if (num4 > 314517727)
								{
									num5 = 123;
									goto IL_0098;
								}
								goto case 126;
							case 285:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8B425 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 62;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num3 = 194;
									}
									continue;
								}
								goto case 2;
							case 5:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD483F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 215;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
									{
										num3 = 180;
									}
									continue;
								}
								goto case 176;
							case 156:
								kcs_common.clsSYS_VAR.SYS_L_THONGKE_THIN = data_value;
								num3 = 286;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
								{
									num3 = 181;
								}
								continue;
							case 92:
								kcs_common.clsSYS_VAR.SYS_L_AXIS_LABEL = data_value;
								num3 = 216;
								continue;
							case 37:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51410 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
									{
										num3 = 122;
									}
									continue;
								}
								goto case 92;
							case 281:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0671A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num5 = 3;
									goto IL_0098;
								}
								goto case 54;
							case 175:
								if (num4 != 1160825027)
								{
									num3 = 282;
									continue;
								}
								goto case 254;
							case 17:
							case 109:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_SLCK = data_value;
								num3 = 185;
								continue;
							case 121:
								kcs_common.clsSYS_VAR.SYS_L_STEEL_TOP = data_value;
								num3 = 243;
								continue;
							case 21:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE8E37 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 247;
									continue;
								}
								goto case 2;
							case 144:
								if (num4 > 3238615497u)
								{
									num3 = 150;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
									{
										num3 = 46;
									}
									continue;
								}
								goto case 8;
							case 9:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C66E5F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 137;
									continue;
								}
								goto case 20;
							case 197:
							case 230:
								kcs_common.clsSYS_VAR.SYS_L_CHI = data_value;
								num5 = 217;
								goto IL_0098;
							case 263:
								kcs_common.clsSYS_VAR.SYS_L_STEEL_BOTTOM = data_value;
								num3 = 139;
								continue;
							case 1:
							case 160:
								if (num4 != 1727270021)
								{
									num3 = 103;
									continue;
								}
								goto case 63;
							case 299:
								kcs_common.clsSYS_VAR.SYS_L_SSD_HIDDEN = data_value;
								num3 = 183;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num3 = 185;
								}
								continue;
							case 233:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137F8A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 83;
									continue;
								}
								goto case 82;
							case 73:
							case 99:
								if (num4 != 398315818)
								{
									num3 = 275;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
									{
										num3 = 227;
									}
									continue;
								}
								goto case 224;
							case 38:
								if (num4 != 2587361394u)
								{
									num3 = 267;
									continue;
								}
								goto case 298;
							case 29:
							case 222:
								if (num4 != 542307454)
								{
									num5 = 317;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
									{
										num5 = 93;
									}
									goto IL_0098;
								}
								goto case 133;
							case 106:
							case 116:
								if (num4 != 1091979532)
								{
									num3 = 280;
									continue;
								}
								goto case 164;
							case 255:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5ABF4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 23;
									continue;
								}
								goto case 59;
							case 272:
							case 275:
								if (num4 != 1718781314)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num3 = 220;
									}
									continue;
								}
								goto case 169;
							case 78:
							case 206:
								if (num4 > 2115520177)
								{
									num3 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
									{
										num3 = 200;
									}
									continue;
								}
								goto case 134;
							case 76:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881600 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 11;
									continue;
								}
								goto case 2;
							case 54:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_TMC = data_value;
								num3 = 127;
								continue;
							case 50:
								kcs_common.clsSYS_VAR.SYS_L_STIRRUP = data_value;
								num3 = 290;
								continue;
							case 235:
								kcs_common.clsSYS_VAR.SYS_L_HATCH = data_value;
								num3 = 308;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
								{
									num3 = 64;
								}
								continue;
							case 220:
							case 282:
								if (num4 != 1325646115)
								{
									num3 = 132;
									continue;
								}
								goto case 76;
							case 176:
								kcs_common.clsSYS_VAR.SYS_L_HATCH_COLUMN = data_value;
								num3 = 189;
								continue;
							case 209:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BDFC5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 196;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
								{
									num3 = 209;
								}
								continue;
							case 130:
								kcs_common.clsSYS_VAR.SYS_L_TEXT_THCT = data_value;
								num3 = 221;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
								{
									num3 = 268;
								}
								continue;
							case 231:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62EC2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 39;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
								{
									num3 = 93;
								}
								continue;
							case 182:
								kcs_common.clsSYS_VAR.SYS_L_Plotter = data_value;
								num3 = 163;
								continue;
							case 145:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3F3D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 17;
								continue;
							case 309:
								kcs_common.clsSYS_VAR.SYS_L_SOTHEP_TEXT = data_value;
								num5 = 114;
								goto IL_0098;
							case 107:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A510E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 108;
									continue;
								}
								goto case 130;
							case 24:
							case 115:
								if (num4 != 314517727)
								{
									num3 = 221;
									continue;
								}
								goto case 191;
							case 267:
							case 294:
								if (num4 != 2846604461u)
								{
									num3 = 147;
									continue;
								}
								goto case 107;
							case 58:
							case 241:
								kcs_common.clsSYS_VAR.SYS_L_BORDER = data_value;
								num3 = 237;
								continue;
							case 113:
							case 300:
								if (num4 != 3561039278u)
								{
									num5 = 188;
									goto IL_0098;
								}
								goto case 255;
							case 278:
								if (num4 <= 1379039052)
								{
									num3 = 151;
									continue;
								}
								goto case 131;
							case 151:
								if (num4 <= 598560193)
								{
									num3 = 45;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
									{
										num3 = 192;
									}
									continue;
								}
								goto case 155;
							case 195:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21191C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num5 = 184;
									goto IL_0098;
								}
								goto case 121;
							case 41:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540625D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 122;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
									{
										num3 = 97;
									}
									continue;
								}
								goto case 56;
							case 254:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AC95D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 2;
								}
								num3 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num3 = 151;
								}
								continue;
							case 256:
								kcs_common.clsSYS_VAR.SYS_L_DIM = data_value;
								num3 = 154;
								continue;
							case 11:
							case 170:
								kcs_common.clsSYS_VAR.SYS_L_COMMENT = data_value;
								num3 = 297;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
								{
									num3 = 84;
								}
								continue;
							case 164:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20CB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									num3 = 203;
									continue;
								}
								goto case 235;
							case 273:
								if (num4 != 3263097709u)
								{
									num3 = 16;
									continue;
								}
								goto case 146;
							case 47:
								if (num4 != 3173537809u)
								{
									num3 = 291;
									continue;
								}
								goto case 288;
							case 85:
							case 138:
								if (num4 != 2311736045u)
								{
									num3 = 81;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
									{
										num3 = 217;
									}
									continue;
								}
								goto case 9;
							case 192:
								if (num4 <= 398315818)
								{
									num5 = 257;
									goto IL_0098;
								}
								goto case 112;
							case 22:
								data_value = sTR_DATA_TAG3.data_value;
								num3 = 140;
								continue;
							case 52:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 147;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
									{
										num3 = 258;
									}
									continue;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								break;
							}
							case 213:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								break;
							case 253:
								return;
								IL_009c:
								num3 = num6;
								continue;
								IL_0098:
								num6 = num5;
								goto IL_009c;
							}
							sTR_DATA_TAG3 = sTR_DATA_TAG;
							num3 = 221;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 22;
							}
						}
					}
					finally
					{
						int num7;
						if (!(enumerator is IDisposable))
						{
							num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
							{
								num7 = 0;
							}
							goto IL_2a4d;
						}
						goto IL_2a95;
						IL_2a4d:
						while (true)
						{
							switch (num7)
							{
							default:
								if (num8 == 990)
								{
									goto IL_2a49;
								}
								break;
							case 1:
								goto end_IL_2a4d;
							case 0:
								break;
							case 2:
								goto end_IL_2a4d;
							}
							goto IL_2a95;
							IL_2a49:
							num7 = num8;
							continue;
							end_IL_2a4d:
							break;
						}
						goto end_IL_2a10;
						IL_2a95:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num7 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num7 = 2;
						}
						goto IL_2a4d;
						end_IL_2a10:;
					}
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private static string wnlubN3XjS()
	{
		int num = 6;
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
							goto case 32;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAAC83 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), kcs_common.clsSYS_VAR.SYS_L_AXIS_SUB), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 3;
						}
						continue;
					case 34:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997DE1D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), kcs_common.clsSYS_VAR.SYS_L_TEXT_BANVE_TEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 8;
						}
						continue;
					case 30:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A49A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), kcs_common.clsSYS_VAR.SYS_L_KHONG_IN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 4;
						}
						continue;
					case 19:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEABCCA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), kcs_common.clsSYS_VAR.SYS_L_TEXT_TMCS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 51;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 38;
						}
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x87013A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), kcs_common.clsSYS_VAR.SYS_L_COLUMN_FINISH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 22;
						continue;
					case 26:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x2A1D7DB0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), kcs_common.clsSYS_VAR.SYS_L_SOTHEP_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
						{
							num3 = 34;
						}
						continue;
					case 40:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51FC6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), kcs_common.clsSYS_VAR.SYS_L_TEXT_BANVE_SO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 34;
						continue;
					case 32:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63528 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), kcs_common.clsSYS_VAR.SYS_L_TEXT_THCT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 8;
						break;
					case 44:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4913 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), kcs_common.clsSYS_VAR.SYS_L_TEXT_SLCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						continue;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E63468 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), kcs_common.clsSYS_VAR.SYS_L_STEEL_SNODE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 35;
						continue;
					case 39:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285521C8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), kcs_common.clsSYS_VAR.SYS_L_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 29;
						}
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21190B5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), kcs_common.clsSYS_VAR.SYS_L_WALL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 40;
						continue;
					case 42:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A5129C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), kcs_common.clsSYS_VAR.SYS_L_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 26;
						continue;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50801F1E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), kcs_common.clsSYS_VAR.SYS_L_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 30;
						continue;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F82D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), kcs_common.clsSYS_VAR.SYS_L_HATCH_PILE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 11;
						}
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF16B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), kcs_common.clsSYS_VAR.SYS_L_TEXT_TCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 32;
						break;
					case 15:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD4BA1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), kcs_common.clsSYS_VAR.SYS_L_CHI), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 39;
						continue;
					case 16:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20CB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), kcs_common.clsSYS_VAR.SYS_L_HATCH), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 28;
						}
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -284520162 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), kcs_common.clsSYS_VAR.SYS_L_SOTHEP_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 2;
						continue;
					case 37:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997D039 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), kcs_common.clsSYS_VAR.SYS_L_STEEL_BOTTOM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 41;
						continue;
					case 43:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x74FB8573 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), kcs_common.clsSYS_VAR.SYS_L_SSD_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 35:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BFA48 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), kcs_common.clsSYS_VAR.SYS_L_STEEL_TOP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
						{
							num3 = 29;
						}
						continue;
					case 45:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E635C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), kcs_common.clsSYS_VAR.SYS_L_HATCH_COLUMN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 34;
						}
						continue;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04B3BA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), kcs_common.clsSYS_VAR.SYS_L_BEAM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 20;
						break;
					case 31:
						result = lh7qetCVhPWgu1mQPXA.sKnC0oyOJd(arrayList);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 7;
						}
						continue;
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D0A236 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), kcs_common.clsSYS_VAR.SYS_L_AXIS_CIRCLE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 8;
						}
						continue;
					case 14:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB3D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), kcs_common.clsSYS_VAR.SYS_L_XREF_LOCK), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 13;
						continue;
					case 21:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62006 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), kcs_common.clsSYS_VAR.SYS_L_TEXT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 44;
						continue;
					case 38:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E96A9B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), kcs_common.clsSYS_VAR.SYS_L_THONGKE), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 24;
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132FEAB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), kcs_common.clsSYS_VAR.SYS_L_SSD), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 43;
						}
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF4A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), kcs_common.clsSYS_VAR.SYS_L_XREF), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D4089 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), kcs_common.clsSYS_VAR.SYS_L_Plotter_Block), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DC1BE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), kcs_common.clsSYS_VAR.SYS_L_COMMENT), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3E99 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), kcs_common.clsSYS_VAR.SYS_L_TEXT_TMC), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 19;
						continue;
					case 41:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF053 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), kcs_common.clsSYS_VAR.SYS_L_STEEL_HIDDEN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1231303350 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), kcs_common.clsSYS_VAR.SYS_L_AXIS_LABEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 52;
						break;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2194A7B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), kcs_common.clsSYS_VAR.SYS_L_THONGKE_THIN), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 45;
						}
						continue;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C816F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), kcs_common.clsSYS_VAR.SYS_L_AXIS), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 36;
						continue;
					case 23:
					case 27:
						return result;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881796 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), kcs_common.clsSYS_VAR.SYS_L_LANH_TO), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num3 = 10;
						}
						continue;
					case 6:
						arrayList = new ArrayList();
						num3 = 5;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F82A1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), kcs_common.clsSYS_VAR.SYS_L_Plotter), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 46;
						}
						continue;
					case 20:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F793C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), kcs_common.clsSYS_VAR.SYS_L_BORDER), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 13;
						}
						continue;
					case 7:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB49AC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), kcs_common.clsSYS_VAR.SYS_L_STEEL), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 37;
						continue;
					case 33:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881404 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), kcs_common.clsSYS_VAR.SYS_L_STIRRUP), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 21;
						}
						continue;
					case 22:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A6972ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), kcs_common.clsSYS_VAR.SYS_L_DIM), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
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

	private static string qFGu2tBiFF()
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
						if (num2 == 10)
						{
							break;
						}
						goto end_IL_0014;
					case 1:
						arrayList = new ArrayList();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1247294575 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), kcs_common.clsSYS_VAR.SYS_TextStyle), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						break;
					case 2:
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
			result = lh7qetCVhPWgu1mQPXA.sKnC0oyOJd(arrayList);
			num = 10;
		}
	}

	private static void gkyuKJ0o8k(object P_0)
	{
		int num = 2;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		string data_value = default;
		bool flag = default;
		string data_tag = default;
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
					goto IL_0025;
				case 2:
					arrayList = lh7qetCVhPWgu1mQPXA.nZ6CclMn2T(P_0);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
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
					int num3 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
					{
						num3 = 8;
					}
					while (true)
					{
						clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
						switch (num3)
						{
						case 4:
							return;
						default:
							if (num4 != 19)
							{
								if (num4 == 999)
								{
									goto IL_009d;
								}
								goto case 1;
							}
							sTR_DATA_TAG = sTR_DATA_TAG2;
							break;
						case 7:
							kcs_common.clsSYS_VAR.SYS_TextStyle = data_value;
							num3 = 3;
							continue;
						case 1:
							if (!flag)
							{
								num3 = 4;
								continue;
							}
							goto case 11;
						case 5:
							if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B768 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
							{
								num3 = 6;
								continue;
							}
							goto case 7;
						case 2:
							data_value = sTR_DATA_TAG3.data_value;
							num3 = 10;
							continue;
						case 10:
							data_tag = sTR_DATA_TAG3.data_tag;
							num3 = 5;
							continue;
						case 0:
						{
							sTR_DATA_TAG2 = default;
							int num5 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num5 = 19;
							}
							num4 = num5;
							goto IL_009d;
						}
						case 11:
						{
							object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
							if (obj == null)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
								{
									num3 = 0;
								}
								continue;
							}
							sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
							break;
						}
						case 3:
						case 6:
						case 8:
						case 9:
							{
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							IL_009d:
							num3 = num4;
							continue;
						}
						sTR_DATA_TAG3 = sTR_DATA_TAG;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 2;
						}
					}
				}
				finally
				{
					if (enumerator is IDisposable)
					{
						int num6 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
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
								goto end_IL_02b1;
							}
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
							{
								num6 = 4;
							}
							continue;
							end_IL_02b1:
							break;
						}
					}
				}
			}
		}
	}

	private static string Eddupsnx2u()
	{
		int num = 2;
		string result = default;
		ArrayList arrayList = default;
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
						if (num2 != 11)
						{
							goto end_IL_0014;
						}
						goto case 4;
					case 4:
						return result;
					case 1:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE20172 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), kcs_common.clsSYS_VAR.SYS_HatchPattern_BetongCotThep), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 3;
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB61BD6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), kcs_common.clsSYS_VAR.SYS_HatchPattern_BetongLot), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 8;
						}
						continue;
					case 2:
						arrayList = new ArrayList();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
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
			while (num2 == 992);
			result = lh7qetCVhPWgu1mQPXA.sKnC0oyOJd(arrayList);
			num = 11;
		}
	}

	private static void qpeuVGioGN(object P_0)
	{
		int num = 2;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		string data_tag = default;
		string data_value = default;
		bool flag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		int num7 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					arrayList = lh7qetCVhPWgu1mQPXA.nZ6CclMn2T(P_0);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
					{
						num2 = 0;
					}
					continue;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 8;
						while (true)
						{
							int num5;
							clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
							switch (num3)
							{
							default:
								if (num4 != 24)
								{
									if (num4 == 1004)
									{
										goto IL_0087;
									}
									goto case 0;
								}
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -561476690 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
								{
									num3 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
									{
										num3 = 23;
									}
									break;
								}
								goto case 5;
							case 5:
								if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8701E40 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
								{
									goto case 0;
								}
								num3 = 11;
								break;
							case 3:
							case 11:
								kcs_common.clsSYS_VAR.SYS_HatchPattern_BetongLot = data_value;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
								{
									num3 = 17;
								}
								break;
							case 0:
							case 1:
							case 8:
							case 10:
							case 12:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 9;
								break;
							case 14:
								data_value = sTR_DATA_TAG3.data_value;
								num5 = 7;
								goto IL_0083;
							case 6:
								sTR_DATA_TAG2 = default;
								num3 = 2;
								break;
							case 7:
								data_tag = sTR_DATA_TAG3.data_tag;
								num5 = 24;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
								{
									num5 = 22;
								}
								goto IL_0083;
							case 9:
								if (!flag)
								{
									num3 = 4;
									break;
								}
								goto case 15;
							case 13:
							case 16:
								kcs_common.clsSYS_VAR.SYS_HatchPattern_BetongCotThep = data_value;
								num3 = 10;
								break;
							case 15:
							{
								object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								if (obj == null)
								{
									num3 = 6;
									break;
								}
								sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
								goto IL_02f8;
							}
							case 2:
								sTR_DATA_TAG = sTR_DATA_TAG2;
								goto IL_02f8;
							case 4:
								return;
								IL_02f8:
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								num5 = 14;
								goto IL_0083;
								IL_0087:
								num3 = num4;
								break;
								IL_0083:
								num4 = num5;
								goto IL_0087;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num6 = 4;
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
									goto end_IL_0346;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num6 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
								{
									num6 = 0;
								}
								continue;
								end_IL_0346:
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
		while (num == 990);
	}

	private static string Ybxun75FlY()
	{
		int num = 2;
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
							goto case 3;
						}
						text = lh7qetCVhPWgu1mQPXA.sKnC0oyOJd(arrayList);
						num3 = 5;
						continue;
					case 8:
						text = l8Suu9rKmN();
						num3 = 3;
						continue;
					case 0:
					case 6:
						return result;
					case 5:
						result = text;
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 9:
						text = Eddupsnx2u();
						num3 = 4;
						continue;
					case 11:
						text = qFGu2tBiFF();
						num3 = 10;
						continue;
					case 2:
						text = "";
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						text = wnlubN3XjS();
						num = 12;
						break;
					case 1:
						arrayList = new ArrayList();
						num3 = 8;
						continue;
					case 10:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3913 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x730103E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB27C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 19;
						break;
					case 12:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, new clsSYS_DATA_Tag.STR_DATA_TAG(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x3D2606E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), text), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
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

	private static void xxgu0CCsiy(object P_0)
	{
		int num = 1;
		int num4 = default;
		IEnumerator enumerator = default;
		int num6 = default;
		string data_tag = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG3 = default;
		string data_value = default;
		clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG2 = default;
		bool flag = default;
		int num8 = default;
		int num10 = default;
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
				case 2:
					return;
				case 1:
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
					{
						num2 = 5;
					}
					continue;
				case 0:
					try
					{
						ArrayList arrayList = lh7qetCVhPWgu1mQPXA.nZ6CclMn2T(P_0);
						int num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 5;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							default:
								if (num4 == 989)
								{
									goto IL_0091;
								}
								break;
							case 1:
								break;
							}
							break;
							IL_0091:
							num3 = num4;
						}
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num5 = 4;
							while (true)
							{
								clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG;
								switch (num5)
								{
								case 19:
									return;
								default:
									if (num6 != 29)
									{
										if (num6 == 1009)
										{
											goto IL_00dc;
										}
										goto case 7;
									}
									data_tag = sTR_DATA_TAG3.data_tag;
									num5 = 3;
									continue;
								case 7:
									NKcuBDc5nK(data_value);
									num5 = 2;
									continue;
								case 20:
									qpeuVGioGN(data_value);
									num5 = 15;
									continue;
								case 3:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79E69 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
										{
											num5 = 17;
										}
										continue;
									}
									goto case 14;
								case 1:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA3073 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
										{
											num5 = 10;
										}
										continue;
									}
									goto case 7;
								case 6:
									data_value = sTR_DATA_TAG3.data_value;
									num6 = 29;
									goto IL_00dc;
								case 5:
									sTR_DATA_TAG2 = default;
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
									{
										num5 = 28;
									}
									continue;
								case 16:
									if (!flag)
									{
										num5 = 19;
										continue;
									}
									goto case 11;
								case 11:
								{
									object obj = zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									if (obj == null)
									{
										num5 = 5;
										continue;
									}
									sTR_DATA_TAG = (clsSYS_DATA_Tag.STR_DATA_TAG)obj;
									break;
								}
								case 2:
								case 4:
								case 12:
								case 15:
								case 17:
								case 18:
								case 21:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
									{
										num5 = 16;
									}
									continue;
								case 9:
								case 13:
									gkyuKJ0o8k(data_value);
									num5 = 21;
									continue;
								case 8:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132F2C7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
									{
										num5 = 17;
										continue;
									}
									goto case 20;
								case 14:
									A1wuCkJHRI(data_value);
									num5 = 18;
									continue;
								case 10:
									if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(data_tag, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B7DC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
									{
										num5 = 9;
										continue;
									}
									goto case 8;
								case 0:
									{
										sTR_DATA_TAG = sTR_DATA_TAG2;
										break;
									}
									IL_00dc:
									num5 = num6;
									continue;
								}
								sTR_DATA_TAG3 = sTR_DATA_TAG;
								num5 = 6;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
								{
									num7 = 5;
								}
								goto IL_0456;
							}
							goto IL_047a;
							IL_0456:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_0452;
									}
									goto end_IL_0456;
								case 2:
									break;
								case 1:
									goto end_IL_0456;
								case 0:
									goto end_IL_0456;
								}
								goto IL_047a;
								IL_0452:
								num7 = num8;
								continue;
								end_IL_0456:
								break;
							}
							goto end_IL_0419;
							IL_047a:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num7 = 0;
							}
							goto IL_0456;
							end_IL_0419:;
						}
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex2 = ex;
						int num9 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num9 = 4;
						}
						while (true)
						{
							switch (num9)
							{
							case 1:
								return;
							default:
								if (num10 == 989)
								{
									num9 = num10;
									continue;
								}
								break;
							case 0:
								break;
							}
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num9 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
							{
								num9 = 3;
							}
						}
					}
				}
				break;
			}
		}
	}

	private static void dwKucPqK7D()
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
						if (num2 != 48)
						{
							if (num2 == 1029)
							{
								goto end_IL_0014;
							}
							goto case 38;
						}
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 25, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 15;
						}
						continue;
					case 6:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext = 1.5m;
						num3 = 7;
						continue;
					case 30:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuKhoangCach = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DCCE8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f);
						num3 = 26;
						continue;
					case 8:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 8, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 32;
						}
						continue;
					case 33:
						oAvuEZnkCe();
						num = 9;
						break;
					case 14:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopTungCauKien = true;
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 35;
						}
						continue;
					case 41:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = 1m;
						num3 = 16;
						continue;
					case 20:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_Type = kcs_common.clsSYS_VAR.SYS_ID_KCS_CONFIG_TongHopCotThep_01_TheoNhomDuongKinh;
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 19;
						}
						continue;
					case 34:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_KhoangCach2DoanNoi = 12;
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 39;
						}
						continue;
					case 4:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 32, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 45;
						}
						continue;
					case 32:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Scale = 1;
						num = 40;
						break;
					case 27:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 22, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num = 27;
						}
						break;
					case 40:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_FILE_STYLE = kcs_common.clsSYS_VAR.SYS_File_Style_Default;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 28;
						}
						continue;
					case 3:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG = 5m;
						num3 = 41;
						continue;
					case 10:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanThan = 25;
						num3 = 11;
						continue;
					case 26:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong = 40;
						num3 = 34;
						continue;
					case 21:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = 6m;
						num = 6;
						break;
					case 5:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_THT = 1;
						num3 = 14;
						continue;
					case 16:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_WidthFactor = 0.7m;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 38;
						}
						continue;
					case 23:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_Lamtron_TK = 2;
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 5;
						}
						continue;
					case 28:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT = 2.5m;
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
						{
							num3 = 8;
						}
						continue;
					case 36:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T1 = 100;
						num = 22;
						break;
					case 15:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght = 6;
						num3 = 13;
						continue;
					case 39:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNeo = 30;
						num3 = 10;
						continue;
					case 7:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BorderGap = 15m;
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 15;
						}
						continue;
					case 29:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 28, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 4;
						break;
					case 17:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 6, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 8;
						continue;
					case 9:
						return;
					case 13:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 6;
						}
						continue;
					case 18:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 20, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 27;
						continue;
					case 22:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_LotMong_T2 = 100;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num3 = 12;
						}
						continue;
					case 12:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_StirrupDoanBeMoc = 10;
						num3 = 23;
						continue;
					case 24:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 12, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 2;
						}
						continue;
					case 38:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space = 2m;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 27;
						}
						continue;
					case 19:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BarNote_KyHieuDuongKinh = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BC2C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 30;
						}
						continue;
					case 31:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 16, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 37;
						continue;
					case 35:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_THONGKE_TongHopCotThep_HaoHut = 5m;
						num3 = 32;
						continue;
					case 37:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 18, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 18;
						break;
					case 11:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Detail_Cover_PhanMong = 40;
						num = 36;
						break;
					case 0:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 10, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 24;
						}
						continue;
					case 25:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID = 4m;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Fi_Array, 14, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 31;
						continue;
					case 1:
						kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = 8m;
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

	private static void oAvuEZnkCe()
	{
		int num = 21;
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
						kcs_common.clsSYS_VAR.SYS_L_THONGKE_THIN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF821 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 40;
						continue;
					case 43:
						kcs_common.clsSYS_VAR.SYS_L_COMMENT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3A43 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
						num3 = 45;
						continue;
					case 27:
						kcs_common.clsSYS_VAR.SYS_L_LANH_TO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5A4EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num = 30;
						break;
					case 0:
						kcs_common.clsSYS_VAR.SYS_L_HATCH_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79CDF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						num3 = 35;
						continue;
					case 28:
						kcs_common.clsSYS_VAR.SYS_L_SOTHEP_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285529A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 25;
						continue;
					case 9:
						kcs_common.clsSYS_VAR.SYS_TextStyle = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C66635 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 23;
						continue;
					case 16:
						kcs_common.clsSYS_VAR.SYS_L_KHONG_IN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -1079036688 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9);
						num3 = 27;
						continue;
					case 34:
						kcs_common.clsSYS_VAR.SYS_HatchPattern_BetongLot = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB1D8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 1;
						}
						continue;
					case 38:
						kcs_common.clsSYS_VAR.SYS_L_HATCH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D2536 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 0;
						}
						continue;
					case 40:
						kcs_common.clsSYS_VAR.SYS_L_WALL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8BF51 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
						num = 22;
						break;
					case 22:
						kcs_common.clsSYS_VAR.SYS_L_XREF = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DCB90 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 19;
						}
						continue;
					case 42:
						kcs_common.clsSYS_VAR.SYS_L_STEEL_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFAD5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 29;
						continue;
					case 45:
						kcs_common.clsSYS_VAR.SYS_L_DIM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26215C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						num3 = 38;
						continue;
					case 29:
						kcs_common.clsSYS_VAR.SYS_L_STEEL_SNODE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABAA39D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
						num3 = 51;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 6;
						}
						continue;
					case 30:
						kcs_common.clsSYS_VAR.SYS_L_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536ECE33 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
						num3 = 2;
						continue;
					case 12:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_BANVE_TEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1418606041 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
						num3 = 10;
						continue;
					case 23:
						kcs_common.clsSYS_VAR.SYS_HatchPattern_BetongCotThep = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BF27A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 34;
						}
						continue;
					case 41:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_THCT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881F78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 4;
						continue;
					case 21:
						kcs_common.clsSYS_VAR.SYS_L_AXIS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D46504F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
						{
							num3 = 15;
						}
						continue;
					case 13:
						kcs_common.clsSYS_VAR.SYS_L_SSD = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68881EFE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0);
						num3 = 26;
						continue;
					case 32:
						kcs_common.clsSYS_VAR.SYS_L_STIRRUP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BD563 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54);
						num3 = 3;
						continue;
					case 1:
						return;
					case 39:
						kcs_common.clsSYS_VAR.SYS_L_BEAM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB1DE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 37;
						continue;
					case 17:
						kcs_common.clsSYS_VAR.SYS_L_COLUMN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E3A01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
						num3 = 15;
						continue;
					case 7:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_TMCS = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAF879 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 36;
						continue;
					case 26:
						kcs_common.clsSYS_VAR.SYS_L_SSD_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D4655D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8);
						num3 = 31;
						continue;
					case 19:
						kcs_common.clsSYS_VAR.SYS_L_XREF_LOCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9BB4E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da);
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 9;
						}
						continue;
					case 20:
						kcs_common.clsSYS_VAR.SYS_L_AXIS_CIRCLE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD45E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 18;
						continue;
					case 44:
						kcs_common.clsSYS_VAR.SYS_L_STEEL_BOTTOM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D22BC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
						num3 = 42;
						continue;
					case 35:
						kcs_common.clsSYS_VAR.SYS_L_HATCH_PILE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x55FF0708 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 33;
						}
						continue;
					case 25:
						kcs_common.clsSYS_VAR.SYS_L_SOTHEP_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997DA05 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 4;
						}
						continue;
					case 36:
						kcs_common.clsSYS_VAR.SYS_L_THONGKE = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B628E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num = 52;
						break;
					case 11:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_TCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B62B74 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30);
						num3 = 41;
						continue;
					case 5:
						kcs_common.clsSYS_VAR.SYS_L_AXIS_SUB = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C662C3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 39;
						continue;
					case 2:
						kcs_common.clsSYS_VAR.SYS_L_Plotter = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2039C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
						num3 = 14;
						continue;
					case 10:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_SLCK = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAFBF5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 11;
						continue;
					case 14:
						kcs_common.clsSYS_VAR.SYS_L_Plotter_Block = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B582 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 28;
						continue;
					case 8:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_BANVE_SO = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EC8C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b);
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 12;
						}
						continue;
					case 15:
						kcs_common.clsSYS_VAR.SYS_L_COLUMN_FINISH = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28552F66 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 43;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 15;
						}
						continue;
					case 37:
						kcs_common.clsSYS_VAR.SYS_L_BORDER = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2620D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 21;
						}
						continue;
					case 31:
						kcs_common.clsSYS_VAR.SYS_L_STEEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEAB72C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 44;
						}
						continue;
					case 24:
						kcs_common.clsSYS_VAR.SYS_L_CHI = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F79D6B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70);
						num3 = 17;
						continue;
					case 6:
						kcs_common.clsSYS_VAR.SYS_L_STEEL_TOP = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -423780575 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5);
						num3 = 32;
						continue;
					case 33:
						kcs_common.clsSYS_VAR.SYS_L_HIDDEN = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A51CAC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c);
						num3 = 16;
						continue;
					case 18:
						kcs_common.clsSYS_VAR.SYS_L_AXIS_LABEL = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720B454 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
						num3 = 5;
						continue;
					case 4:
						kcs_common.clsSYS_VAR.SYS_L_TEXT_TMC = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FDB1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
						num3 = 7;
						continue;
					case 3:
						kcs_common.clsSYS_VAR.SYS_L_TEXT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0350D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
						num3 = 49;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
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
						goto end_IL_0014;
					}
					goto case 0;
				case 0:
				case 1:
					return result;
				case 2:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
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
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_BIG, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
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

	public static decimal Get_TextHeight_MID(int DrawScale)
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
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
					{
						num2 = 0;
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
					goto case 2;
				case 2:
					kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space = new decimal(0.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num2 = 1;
					}
					break;
				case 1:
					result = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
					{
						num2 = 8;
					}
					break;
				case 0:
				case 3:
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
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Space, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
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
				case 2:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
					{
						num2 = 1;
					}
					continue;
				case 3:
					kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot = new decimal(3.2 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
					{
						num2 = 7;
					}
					continue;
				case 0:
				case 1:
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
					goto case 1;
				case 1:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
					{
						num2 = 3;
					}
					break;
				case 0:
				case 3:
					return result;
				case 2:
					kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Foot2 = new decimal(2.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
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
				result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
				num2 = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
				{
					num2 = 1;
				}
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
					result = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0FB45 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(DrawScale, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_00ae;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00ae;
				IL_00ae:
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
					goto IL_0025;
				case 2:
					result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_BorderGap, new decimal(DrawScale), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0079;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0079;
				IL_0079:
				return result;
			}
		}
	}

	static Helper_KCSConfig()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Lk0UE1wkuu7h8G5valsh()
	{
		return hKxOAZwk3ihAaPiwrc6y == null;
	}

	internal static Helper_KCSConfig BlE5ArwkCDvOY3r08S6P()
	{
		return hKxOAZwk3ihAaPiwrc6y;
	}
}
