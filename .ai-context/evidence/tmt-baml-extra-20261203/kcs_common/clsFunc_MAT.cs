using System;
using System.Collections;
using System.Data;
using System.IO;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsFunc_MAT
{
	public struct STR_MAT_BETONG_INFO
	{
		public string Label;

		public decimal Rb;

		public decimal Rbt;

		public decimal Rbser;

		public decimal Rbtser;

		public decimal Fcu;

		public decimal Fck;

		public decimal Eb;

		public bool Is_Default;

		private static object xqOW26TFWYtKmx26iwOD;

		public STR_MAT_BETONG_INFO(DataRow xRow)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			int num = 18;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						if (num != 18)
						{
							if (num == 998)
							{
								goto end_IL_0019;
							}
							goto case 1;
						}
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num2 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num2 = 1;
						}
						break;
					case 0:
						Fcu = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB7044 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 4;
						break;
					case 7:
						Eb = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x508027C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 8;
						break;
					case 4:
						Fck = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x285519BA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num2 = 7;
						}
						break;
					case 8:
						Is_Default = j3L43qTI1q8pEH6Sim5E.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x417944D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), j3L43qTI1q8pEH6Sim5E.kx7TIZi09By);
						num2 = 6;
						break;
					case 9:
						Rbtser = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA937D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num2 = 8;
						}
						break;
					case 10:
						Rb = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BE3A3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num2 = 2;
						}
						break;
					case 5:
						Label = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x313734FC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
						num2 = 10;
						break;
					case 3:
						Rbser = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AF133 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 9;
						break;
					case 6:
						return;
					case 1:
						this = default;
						num2 = 5;
						break;
					case 2:
						Rbt = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BE3AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num2 = 6;
						}
						break;
					}
					continue;
					end_IL_0019:
					break;
				}
			}
		}

		static STR_MAT_BETONG_INFO()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool OxTeemTFPbW0eIreXdWv()
		{
			return xqOW26TFWYtKmx26iwOD == null;
		}

		internal static object VNldh6TFS70ToAZEXjAf()
		{
			return xqOW26TFWYtKmx26iwOD;
		}
	}

	public struct STR_MAT_COTTHEP_INFO
	{
		public string Label;

		public decimal Rs;

		public decimal Rsc;

		public decimal Rsw;

		public decimal Es;

		public bool Is_Default;

		private static object DnwptlTFzHkJuu8o8d4M;

		public STR_MAT_COTTHEP_INFO(DataRow xRow)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			int num = 2;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num3 != 15)
					{
						if (num3 == 995)
						{
							goto IL_0015;
						}
						goto case 3;
					}
					Rsw = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BE4C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
					num = 6;
					break;
				case 2:
					Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
					num = 7;
					break;
				case 4:
					return;
				case 0:
					Rs = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE05C2A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
					{
						num = 11;
					}
					break;
				case 5:
					Label = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x1995C4A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
					{
						num = 7;
					}
					break;
				case 6:
					Es = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB7B0E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
					num = 3;
					break;
				case 7:
					this = default;
					num = 5;
					break;
				case 3:
					Is_Default = j3L43qTI1q8pEH6Sim5E.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111BC0EC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), j3L43qTI1q8pEH6Sim5E.kx7TIZi09By);
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
					{
						num = 4;
					}
					break;
				case 1:
					{
						Rsc = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21949C61 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
						int num2 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num2 = 10;
						}
						num3 = num2;
						goto IL_0015;
					}
					IL_0015:
					num = num3;
					break;
				}
			}
		}

		static STR_MAT_COTTHEP_INFO()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool zq5NY0TlAYltdDowuaOB()
		{
			return DnwptlTFzHkJuu8o8d4M == null;
		}

		internal static object oOn3vNTlTJSkXRluYSvM()
		{
			return DnwptlTFzHkJuu8o8d4M;
		}
	}

	public struct STR_MAT_STEEL_INFO
	{
		public string Label;

		public decimal F;

		public decimal E;

		public bool Is_Default;

		private static object ymnCIJTlwZFPLuYhVV5C;

		public STR_MAT_STEEL_INFO(DataRow xRow)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 13)
					{
						if (num2 != 993)
						{
							break;
						}
						goto IL_0015;
					}
					Is_Default = j3L43qTI1q8pEH6Sim5E.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -22760798 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), j3L43qTI1q8pEH6Sim5E.kx7TIZi09By);
					num = 3;
					continue;
				case 5:
					Label = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E01BD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
					num = 4;
					continue;
				case 3:
					return;
				case 0:
				{
					E = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21949CDF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
					int num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
					{
						num3 = 13;
					}
					num2 = num3;
					goto IL_0015;
				}
				case 2:
					Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
					{
						num = 12;
					}
					continue;
				case 4:
					F = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(xRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x472082DC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
					num = 13;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
					{
						num = 0;
					}
					continue;
				case 1:
					break;
					IL_0015:
					num = num2;
					continue;
				}
				this = default;
				num = 5;
			}
		}

		public decimal Get_fyd(decimal Ym = 1.05m)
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
						result = VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(F, Ym, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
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

		public decimal Get_fv()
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
						result = new decimal(0.58 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Get_fyd(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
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

		public decimal Get_G()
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
						result = new decimal(0.4 * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(E, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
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

		static STR_MAT_STEEL_INFO()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool o14O11Tlo0xngLKRJfEm()
		{
			return ymnCIJTlwZFPLuYhVV5C == null;
		}

		internal static object dJ9o0RTlIKpswZGPF5wY()
		{
			return ymnCIJTlwZFPLuYhVV5C;
		}
	}

	private static string SYS_File_KCS_MAT_Default;

	private static string SYS_File_KCS_MAT_Local;

	private static string SYS_File_KCS_MAT_Project;

	public static DataTable Data_MAT_Betong_Table;

	public static DataTable Data_MAT_Cotthep_Table;

	public static DataTable Data_MAT_Steel_Table;

	internal static clsFunc_MAT pNcuUUTOGQOH3KdF29Gd;

	static clsFunc_MAT()
	{
		int num = 3;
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
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 2;
						continue;
					case 5:
						return;
					case 2:
						goto end_IL_0010;
					case 1:
						SYS_File_KCS_MAT_Default = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AF015 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513);
						num3 = 4;
						continue;
					case 4:
						SYS_File_KCS_MAT_Local = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BACD4B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						SYS_File_KCS_MAT_Project = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137CBAA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 5;
						}
						continue;
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 1;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
			{
				num = 3;
			}
		}
	}

	public clsFunc_MAT()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 2;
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

	private static void WMK19PGKY5()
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
						if (num2 != 37)
						{
							if (num2 == 1018)
							{
								goto end_IL_0014;
							}
							goto case 14;
						}
						Data_MAT_Steel_Table = new DataTable(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E88DAD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477));
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 21;
						}
						continue;
					case 8:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69B21B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 14;
						continue;
					case 26:
						knRg7XT7xgMB2bZ5pNSD.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EF45D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), true, knRg7XT7xgMB2bZ5pNSD.iW8T74mBns8);
						num3 = 17;
						continue;
					case 2:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F7AB83 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 4;
						continue;
					case 15:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B61D3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 29;
						continue;
					case 16:
						return;
					case 4:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720821C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 6;
						}
						continue;
					case 24:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE989D8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 30;
						}
						continue;
					case 20:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A048B88 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(bool).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 34;
						}
						continue;
					case 19:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE971E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(bool).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num = 7;
						break;
					case 22:
						knRg7XT7xgMB2bZ5pNSD.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2855E152 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), true, knRg7XT7xgMB2bZ5pNSD.iW8T74mBns8);
						num = 5;
						break;
					case 9:
						EPicgjT77q9jxHqYEESn.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE98936 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), 1L, EPicgjT77q9jxHqYEESn.QScT7yTdRgu);
						num3 = 8;
						continue;
					case 12:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F753CD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 2;
						}
						continue;
					case 25:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E88D11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(bool).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num = 36;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num = 37;
						}
						break;
					case 17:
						EPicgjT77q9jxHqYEESn.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E8697 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), 1L, EPicgjT77q9jxHqYEESn.QScT7yTdRgu);
						num3 = 12;
						continue;
					case 21:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAFD2F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 21;
						}
						continue;
					case 1:
						Data_MAT_Betong_Table = new DataTable(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50802058 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3));
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
						{
							num3 = 0;
						}
						continue;
					case 18:
						knRg7XT7xgMB2bZ5pNSD.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D469D43 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), true, knRg7XT7xgMB2bZ5pNSD.iW8T74mBns8);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 8;
						}
						continue;
					case 5:
						EPicgjT77q9jxHqYEESn.DwUTAOlWLtI(ArJyedT71Rgmjt621Nws.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6D642 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), ArJyedT71Rgmjt621Nws.netT7Ziu4HZ), 1L, EPicgjT77q9jxHqYEESn.QScT7yTdRgu);
						num = 23;
						break;
					case 29:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EF987 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num = 10;
						break;
					case 11:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888294E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 28;
						}
						continue;
					case 0:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E8697 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 22;
						}
						continue;
					case 6:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F2616DA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540596B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 20;
						continue;
					case 23:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888D694 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(string).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 11;
						continue;
					case 7:
						Data_MAT_Cotthep_Table = new DataTable(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -632800322 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0));
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 13;
						}
						continue;
					case 10:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE971D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 24;
						continue;
					case 13:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69B2D3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(int).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 26;
						continue;
					case 30:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE971E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 19;
						continue;
					case 27:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Cotthep_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA0E87 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 25;
						continue;
					case 14:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Steel_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB70E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
						num3 = 3;
						continue;
					case 28:
						zFdpiuT7HnTuKsVdOig8.DwUTAOlWLtI(oyh0kAT7jl1ocga8uKhC.DwUTAOlWLtI(Data_MAT_Betong_Table, oyh0kAT7jl1ocga8uKhC.wy8T75evctV), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD741B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(decimal).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), zFdpiuT7HnTuKsVdOig8.UMGT7NpWVlK);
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
		}
	}

	private static void Ka81j5nkx5()
	{
		int num = 11;
		DataRow dataRow = default;
		DataRow dataRow2 = default;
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
						if (num2 != 25)
						{
							if (num2 == 1006)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						dataRow = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_MAT_Cotthep_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 4;
						}
						continue;
					case 16:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755B5352 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), 350, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 8;
						}
						continue;
					case 13:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BAC133 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), 200000, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 18;
						continue;
					case 5:
						return;
					case 9:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A694A5D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), 350, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num = 7;
						break;
					case 3:
						eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Cotthep_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5936A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), 25, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28551984 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), 32500, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 10;
						}
						continue;
					case 17:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A52C22 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), 1.15, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 9;
						}
						continue;
					case 18:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E88D11 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), true, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E609EA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), 17, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 17;
						continue;
					case 14:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE971D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), 30, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 2;
						continue;
					case 8:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEB1E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), true, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 15;
						continue;
					case 10:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -606356932 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B978FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 15:
						eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Betong_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow2, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
						num = 25;
						break;
					case 4:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BF041 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), 22, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211AB41 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), 1.75, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 1;
						}
						continue;
					case 11:
						dataRow2 = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_MAT_Betong_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
						num3 = 10;
						continue;
					case 12:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0A0EFB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E88DEF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 16;
						}
						continue;
					case 7:
						pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E88DBB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), 280, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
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

	private static bool Vti15pxT7N()
	{
		int num = 4;
		IEnumerator enumerator = default;
		int num9 = default;
		string text = default;
		DataRow dataRow = default;
		StreamWriter streamWriter = default;
		bool flag = default;
		int num12 = default;
		string sYS_File_KCS_MAT_Project = default;
		int num5 = default;
		int num7 = default;
		bool result = default;
		bool flag3 = default;
		IEnumerator enumerator3 = default;
		int num19 = default;
		bool flag4 = default;
		DataRow dataRow3 = default;
		int num22 = default;
		IEnumerator enumerator2 = default;
		int num15 = default;
		DataRow dataRow2 = default;
		bool flag2 = default;
		int num17 = default;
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
							goto case 12;
						}
						try
						{
							enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Betong_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num8 = 12;
							while (true)
							{
								int num10;
								switch (num8)
								{
								default:
									if (num9 != 22)
									{
										if (num9 == 1002)
										{
											goto IL_0cb1;
										}
										goto case 13;
									}
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47207A92 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 7;
									continue;
								case 8:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D44C6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E0C8B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
									{
										num8 = 19;
									}
									continue;
								case 13:
									LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
									num8 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
									{
										num8 = 10;
									}
									continue;
								case 4:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FBCD82 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D466259 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num8 = 3;
									}
									continue;
								case 6:
									dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num10 = 22;
									goto IL_0cad;
								case 0:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A12A28 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE98E30 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 9;
									continue;
								case 7:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA77BF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB886E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 5;
									continue;
								case 1:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D02054 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F350C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
									{
										num8 = 16;
									}
									continue;
								case 9:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA3A78 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E0CAF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num8 = 1;
									}
									continue;
								case 11:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165DC99F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F261646 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 3;
									continue;
								case 5:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0E188 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE23444 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 11;
									continue;
								case 2:
									if (!flag)
									{
										num10 = 14;
										goto IL_0cad;
									}
									goto case 6;
								case 3:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D02054 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB28A0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num8 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
									{
										num8 = 13;
									}
									continue;
								case 10:
								case 12:
									flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num8 = 2;
									continue;
								case 14:
									break;
									IL_0cb1:
									num8 = num9;
									continue;
									IL_0cad:
									num9 = num10;
									goto IL_0cb1;
								}
								break;
							}
						}
						finally
						{
							int num11;
							if (!(enumerator is IDisposable))
							{
								num11 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num11 = 6;
								}
								goto IL_129f;
							}
							goto IL_12d2;
							IL_129f:
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 990)
									{
										goto IL_129b;
									}
									goto end_IL_129f;
								case 0:
									goto end_IL_129f;
								case 2:
									break;
								case 1:
									goto end_IL_129f;
								}
								goto IL_12d2;
								IL_129b:
								num11 = num12;
								continue;
								end_IL_129f:
								break;
							}
							goto end_IL_1262;
							IL_12d2:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num11 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
							{
								num11 = 0;
							}
							goto IL_129f;
							end_IL_1262:;
						}
						goto case 11;
					case 8:
						try
						{
							Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(sYS_File_KCS_MAT_Project, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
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
							int num6 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
							{
								num6 = 1;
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
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
									{
										num6 = 5;
									}
									continue;
								case 2:
									break;
								case 0:
									goto end_IL_0014_2;
								}
								result = false;
								num6 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
								{
									num6 = 1;
								}
							}
						}
						goto case 12;
					case 9:
						result = true;
						num3 = 7;
						continue;
					case 2:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04A534 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_MAT_Betong_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
						{
							num3 = 1;
						}
						continue;
					case 15:
						if (flag3)
						{
							num3 = 8;
							continue;
						}
						goto case 12;
					case 10:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A1B96E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_MAT_Steel_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 13;
						continue;
					case 5:
						try
						{
							enumerator3 = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Cotthep_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num18 = 7;
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 != 19)
									{
										if (num19 == 999)
										{
											goto IL_0298;
										}
										goto case 8;
									}
									if (!flag4)
									{
										num18 = 3;
										continue;
									}
									goto case 0;
								case 4:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD8B01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
									{
										num18 = 12;
									}
									continue;
								case 2:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47203FB6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E0C29 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 6;
									continue;
								case 5:
								case 7:
								{
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									int num20 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
									{
										num20 = 19;
									}
									num19 = num20;
									goto IL_0298;
								}
								case 8:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-274749178) ^ 0x40E0CCCE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B56B4A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
									{
										num18 = 15;
									}
									continue;
								case 0:
									dataRow3 = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator3, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num18 = 4;
									continue;
								case 1:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B7D16 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F350C1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
									{
										num18 = 9;
									}
									continue;
								case 10:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E07193 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB2F34 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 11;
									continue;
								case 9:
									LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
									num18 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
									{
										num18 = 10;
									}
									continue;
								case 6:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2111697 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE97A9E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num18 = 6;
									}
									continue;
								case 11:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB69366 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -223684495 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num18 = 2;
									continue;
								case 3:
									break;
									IL_0298:
									num18 = num19;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num21;
							if (!(enumerator3 is IDisposable))
							{
								num21 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
								{
									num21 = 2;
								}
								goto IL_0716;
							}
							goto IL_073a;
							IL_0716:
							while (true)
							{
								switch (num21)
								{
								default:
									if (num22 == 990)
									{
										goto IL_0712;
									}
									break;
								case 0:
									break;
								case 2:
									goto end_IL_0716;
								case 1:
									goto end_IL_0716;
								}
								goto IL_073a;
								IL_0712:
								num21 = num22;
								continue;
								end_IL_0716:
								break;
							}
							goto end_IL_06d9;
							IL_073a:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num21 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num21 = 1;
							}
							goto IL_0716;
							end_IL_06d9:;
						}
						goto case 10;
					case 3:
						flag3 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(sYS_File_KCS_MAT_Project, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 15;
						continue;
					case 1:
						goto end_IL_0010;
					case 13:
						num3 = 6;
						continue;
					case 12:
						streamWriter = new StreamWriter(sYS_File_KCS_MAT_Project, append: true, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						try
						{
							enumerator2 = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Steel_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num13 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num13 = 5;
							}
							while (true)
							{
								switch (num13)
								{
								default:
									if (num15 != 17)
									{
										if (num15 == 997)
										{
											goto IL_086b;
										}
										goto case 5;
									}
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EB179 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0CC69 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 9;
									continue;
								case 9:
									LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, text, LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
									num13 = 5;
									continue;
								case 2:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68889378 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68882E12 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 6;
									continue;
								case 0:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3A81F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
									{
										num13 = 1;
									}
									continue;
								case 1:
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F3ED3B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E01BD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									num13 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
									{
										num13 = 1;
									}
									continue;
								case 4:
									if (!flag2)
									{
										num13 = 3;
										continue;
									}
									goto case 8;
								case 5:
								case 7:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num13 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
									{
										num13 = 17;
									}
									continue;
								case 8:
									dataRow2 = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num13 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num13 = 0;
									}
									continue;
								case 6:
								{
									text = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(text, zfH7MDT9lu0lkTEBxsPG.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68889378 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE97106 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), zfH7MDT9lu0lkTEBxsPG.JmFT9W9CRbk), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
									int num14 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
									{
										num14 = 17;
									}
									num15 = num14;
									goto IL_086b;
								}
								case 3:
									break;
									IL_086b:
									num13 = num15;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num16;
							if (!(enumerator2 is IDisposable))
							{
								num16 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
								{
									num16 = 0;
								}
								goto IL_0be4;
							}
							goto IL_0c2c;
							IL_0be4:
							while (true)
							{
								switch (num16)
								{
								default:
									if (num17 == 990)
									{
										goto IL_0be0;
									}
									goto end_IL_0be4;
								case 0:
									goto end_IL_0be4;
								case 1:
									break;
								case 2:
									goto end_IL_0be4;
								}
								goto IL_0c2c;
								IL_0be0:
								num16 = num17;
								continue;
								end_IL_0be4:
								break;
							}
							goto end_IL_0ba7;
							IL_0c2c:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num16 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num16 = 2;
							}
							goto IL_0be4;
							end_IL_0ba7:;
						}
						goto case 0;
					case 14:
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 8;
						}
						continue;
					case 4:
						sYS_File_KCS_MAT_Project = SYS_File_KCS_MAT_Project;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 13;
						}
						continue;
					case 0:
						zo13xkT9uskYGCt28hf1.DwUTAOlWLtI(streamWriter, zo13xkT9uskYGCt28hf1.MMYT9C772Or);
						num3 = 9;
						continue;
					case 11:
						LQp9TYTIHsB9GXmYEVa3.DwUTAOlWLtI(streamWriter, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6F98DB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_MAT_Cotthep_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), LQp9TYTIHsB9GXmYEVa3.jNmTINRngo1);
						num3 = 14;
						continue;
					case 7:
					case 16:
						break;
						end_IL_0014_2:
						break;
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
			num = 23;
		}
	}

	private static bool eYB1HQ7YsU(object P_0)
	{
		int num = 2;
		bool result = default;
		int num4 = default;
		DataRow dataRow = default;
		object Return_Value = default;
		bool flag = default;
		string text = default;
		string[] array = default;
		DataRow dataRow2 = default;
		int xIndex = default;
		DataRow dataRow3 = default;
		int num11 = default;
		int num13 = default;
		string text3 = default;
		string text2 = default;
		int num15 = default;
		int num17 = default;
		DataRow dataRow4 = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
		int num6 = default;
		int num8 = default;
		int num19 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_002d;
				case 2:
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
					{
						num2 = 8;
					}
					continue;
				case 4:
					result = true;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 3:
					break;
				case 1:
					try
					{
						StreamReader streamReader = new StreamReader((string)P_0, detectEncodingFromByteOrderMarks: true);
						int num3 = 21;
						while (true)
						{
							int num9;
							switch (num3)
							{
							default:
								if (num4 != 82)
								{
									if (num4 == 1062)
									{
										goto IL_00b8;
									}
									goto case 10;
								}
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE98900 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num3 = 56;
								}
								continue;
							case 48:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_MAT_Betong_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
								{
									num3 = 11;
								}
								continue;
							case 18:
							{
								string[] xText5 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD73D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText5, ref xIndex, ref Return_Value);
								num3 = 9;
								continue;
							}
							case 70:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D15CC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
								{
									num3 = 18;
								}
								continue;
							case 4:
								xIndex = -1;
								num3 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
								{
									num3 = 78;
								}
								continue;
							case 64:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD8BC9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 74;
								continue;
							case 65:
							{
								string[] xText16 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68882EDA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText16, ref xIndex, ref Return_Value);
								num3 = 39;
								continue;
							}
							case 2:
								try
								{
									string[] xText13 = array;
									Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA9351 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									clsFunc.Return_Value_from_Array(xText13, ref xIndex, ref Return_Value);
									int num10 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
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
												continue;
											}
											break;
										case 1:
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1759163159 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num10 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
											{
												num10 = 0;
											}
											continue;
										case 0:
											break;
										}
										break;
									}
								}
								catch (Exception ex3)
								{
									Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
									Exception ex4 = ex3;
									int num12 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
									{
										num12 = 2;
									}
									while (true)
									{
										switch (num12)
										{
										default:
											if (num13 == 990)
											{
												num12 = num13;
												continue;
											}
											break;
										case 0:
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x73013652 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), true, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num12 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
											{
												num12 = 2;
											}
											continue;
										case 2:
											break;
										case 1:
											goto end_IL_051f;
										}
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num12 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
										{
											num12 = 8;
										}
										continue;
										end_IL_051f:
										break;
									}
								}
								goto case 44;
							case 21:
								text3 = "";
								num9 = 12;
								goto IL_00b4;
							case 34:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A04739E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 65;
								continue;
							case 45:
								array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(text2, new char[1] { '$' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 43;
								continue;
							case 33:
							{
								string[] xText6 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EF99D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText6, ref xIndex, ref Return_Value);
								num3 = 37;
								continue;
							}
							case 59:
								if (flag)
								{
									num3 = 32;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num3 = 68;
									}
									continue;
								}
								goto case 61;
							case 44:
								eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Cotthep_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow3, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
								num3 = 67;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num3 = 7;
								}
								continue;
							case 56:
								num3 = 29;
								continue;
							case 63:
							{
								string[] xText22 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E95A47 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText22, ref xIndex, ref Return_Value);
								num3 = 20;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
								{
									num3 = 1;
								}
								continue;
							}
							case 67:
								lry06MT92ibvvyUSbyuK.DwUTAOlWLtI(streamReader, lry06MT92ibvvyUSbyuK.GSjT9KKkMyc);
								num3 = 19;
								continue;
							case 32:
								dataRow3 = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_MAT_Cotthep_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
								num3 = 4;
								continue;
							case 9:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8702B02 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
								{
									num3 = 78;
								}
								continue;
							case 23:
								try
								{
									string[] xText19 = array;
									Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD7401 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									clsFunc.Return_Value_from_Array(xText19, ref xIndex, ref Return_Value);
									int num14 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
									{
										num14 = 3;
									}
									while (true)
									{
										switch (num14)
										{
										default:
											if (num15 != 12)
											{
												if (num15 == 992)
												{
													goto IL_0890;
												}
												goto case 3;
											}
											goto end_IL_0894;
										case 1:
										{
											string[] xText21 = array;
											Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEB1C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
											clsFunc.Return_Value_from_Array(xText21, ref xIndex, ref Return_Value);
											num14 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
											{
												num14 = 4;
											}
											break;
										}
										case 2:
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B9781A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num15 = 12;
											goto IL_0890;
										case 3:
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE233A6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num14 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
											{
												num14 = 1;
											}
											break;
										case 4:
										{
											string[] xText20 = array;
											Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D1208 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
											clsFunc.Return_Value_from_Array(xText20, ref xIndex, ref Return_Value);
											num14 = 2;
											break;
										}
										case 0:
											{
												pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB62EB0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
												num14 = 4;
												break;
											}
											IL_0890:
											num14 = num15;
											break;
										}
										continue;
										end_IL_0894:
										break;
									}
								}
								catch (Exception ex5)
								{
									Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
									Exception ex6 = ex5;
									int num16 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
									{
										num16 = 2;
									}
									while (true)
									{
										switch (num16)
										{
										default:
											switch (num17)
											{
											case 991:
												break;
											default:
												goto end_IL_0a9b;
											case 11:
												pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301367E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), 0, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
												num16 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
												{
													num16 = 6;
												}
												continue;
											}
											goto IL_0a97;
										case 2:
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F74FF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), 0, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num17 = 11;
											goto IL_0a97;
										case 1:
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997EA07 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), true, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num16 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
											{
												num16 = 0;
											}
											continue;
										case 0:
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num16 = 3;
											continue;
										case 3:
											break;
											IL_0a97:
											num16 = num17;
											continue;
											end_IL_0a9b:
											break;
										}
										break;
									}
								}
								goto case 26;
							case 24:
							{
								string[] xText18 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3132C793 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText18, ref xIndex, ref Return_Value);
								num3 = 35;
								continue;
							}
							case 38:
								dataRow4 = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_MAT_Steel_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
								num9 = 27;
								goto IL_00b4;
							case 68:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BF70F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num9 = 49;
								goto IL_00b4;
							case 7:
							case 13:
							case 14:
							case 17:
							case 52:
							case 58:
							case 73:
								flag3 = text2 == null;
								num3 = 3;
								continue;
							case 30:
								if (flag4)
								{
									num3 = 15;
									continue;
								}
								goto case 45;
							case 74:
							{
								string[] xText17 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow4, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x51B1F71A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText17, ref xIndex, ref Return_Value);
								num3 = 68;
								continue;
							}
							case 46:
								if (flag2)
								{
									num3 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
									{
										num3 = 17;
									}
									continue;
								}
								goto case 62;
							case 72:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301CE8C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num9 = 55;
								goto IL_00b4;
							case 43:
								text = text3;
								num3 = 48;
								continue;
							case 15:
								text3 = KcIY5PT97wE5iATubFDB.DwUTAOlWLtI(text2, checked(XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171E223F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6) + 1), KcIY5PT97wE5iATubFDB.KcJT9yDwNHn);
								num3 = 52;
								continue;
							case 1:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69417B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num9 = 20;
								goto IL_00b4;
							case 71:
							{
								string[] xText15 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6888D694 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText15, ref xIndex, ref Return_Value);
								num3 = 34;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
								{
									num3 = 69;
								}
								continue;
							}
							case 27:
								xIndex = -1;
								num3 = 50;
								continue;
							case 5:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116DF900 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 33;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
								{
									num3 = 40;
								}
								continue;
							case 0:
							{
								string[] xText14 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47208270 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText14, ref xIndex, ref Return_Value);
								num3 = 5;
								continue;
							}
							case 42:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE98936 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 47;
								continue;
							case 57:
							{
								string[] xText12 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68882946 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText12, ref xIndex, ref Return_Value);
								num3 = 70;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
								{
									num3 = 16;
								}
								continue;
							}
							case 53:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68882ED2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 24;
								continue;
							case 6:
								dataRow2 = CBM0ekT7i16XMgk3ILTW.DwUTAOlWLtI(Data_MAT_Betong_Table, CBM0ekT7i16XMgk3ILTW.yHZT7ryVvAw);
								num3 = 23;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
								{
									num3 = 54;
								}
								continue;
							case 10:
							case 66:
								text2 = oq8hwET9BfvBPQRfQjCX.DwUTAOlWLtI(streamReader, oq8hwET9BfvBPQRfQjCX.GvsT9bluvnH);
								num3 = 41;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
								{
									num3 = 64;
								}
								continue;
							case 69:
							{
								string[] xText11 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0CBA5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText11, ref xIndex, ref Return_Value);
								num3 = 60;
								continue;
							}
							case 49:
							{
								string[] xText10 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow4, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79539205 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText10, ref xIndex, ref Return_Value);
								num9 = 82;
								goto IL_00b4;
							}
							case 26:
								eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Betong_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow2, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
								num3 = 13;
								continue;
							case 40:
								eJa6OqT7B1IGuqEXoDmI.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Steel_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), dataRow4, eJa6OqT7B1IGuqEXoDmI.fR3T7budEgV);
								num9 = 73;
								goto IL_00b4;
							case 54:
								xIndex = -1;
								num3 = 36;
								continue;
							case 20:
								num3 = 37;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
								{
									num3 = 2;
								}
								continue;
							case 60:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EFE67 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 57;
								continue;
							case 16:
							{
								string[] xText9 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D01E2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText9, ref xIndex, ref Return_Value);
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num3 = 50;
								}
								continue;
							}
							case 47:
							{
								string[] xText8 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow4, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B56B4A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText8, ref xIndex, ref Return_Value);
								num3 = 64;
								continue;
							}
							case 37:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137CCDC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num9 = 69;
								goto IL_00b4;
							case 25:
								num3 = 23;
								continue;
							case 28:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_MAT_Cotthep_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num3 = 59;
								continue;
							case 36:
							{
								string[] xText7 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540A15B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText7, ref xIndex, ref Return_Value);
								num3 = 72;
								continue;
							}
							case 11:
								if (flag)
								{
									num3 = 62;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
									{
										num3 = 6;
									}
									continue;
								}
								goto case 28;
							case 3:
								if (!flag3)
								{
									num3 = 66;
									continue;
								}
								goto case 67;
							case 41:
								flag2 = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, null, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) | (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text2, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
								num3 = 46;
								continue;
							case 62:
								flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(pe5gq3T9xxLUa0QOexX1.DwUTAOlWLtI(text2, XmEpftT9jkoX9KRn6TSF.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AD851 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), XmEpftT9jkoX9KRn6TSF.AOMT95Qweb6), pe5gq3T9xxLUa0QOexX1.tWET94ZohSc), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD5D63 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
								{
									num3 = 30;
								}
								continue;
							case 8:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B980C4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 71;
								continue;
							case 39:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E95169 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
								{
									num3 = 22;
								}
								continue;
							case 31:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9A927 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num3 = 23;
								}
								continue;
							case 29:
								try
								{
									string[] xText4 = array;
									Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow4, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E95131 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									clsFunc.Return_Value_from_Array(xText4, ref xIndex, ref Return_Value);
									int num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
									{
										num5 = 7;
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
											pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x21949C31 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
											num5 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
											{
												num5 = 0;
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
									int num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
									{
										num7 = 1;
									}
									while (true)
									{
										switch (num7)
										{
										default:
											if (num8 == 990)
											{
												num7 = num8;
												continue;
											}
											break;
										case 2:
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num7 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
											{
												num7 = 8;
											}
											continue;
										case 1:
											break;
										case 0:
											goto end_IL_1663;
										}
										pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow4, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FB7078 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), true, pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
										num7 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
										{
											num7 = 3;
										}
										continue;
										end_IL_1663:
										break;
									}
								}
								goto case 40;
							case 51:
								if (!flag)
								{
									num3 = 58;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
									{
										num3 = 49;
									}
									continue;
								}
								goto case 38;
							case 61:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, JIdw7xT72IAg9HxVifEK.DwUTAOlWLtI(Data_MAT_Steel_Table, JIdw7xT72IAg9HxVifEK.HHnT7KWjB7u), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
								num9 = 51;
								goto IL_00b4;
							case 50:
							{
								string[] xText3 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow4, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6AC65 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText3, ref xIndex, ref Return_Value);
								num3 = 42;
								continue;
							}
							case 35:
								pbe5KST7kT59XCZRFmJC.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7D12A2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(Return_Value, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), pbe5KST7kT59XCZRFmJC.Vp1T73ngL2A);
								num3 = 63;
								continue;
							case 12:
								xIndex = -1;
								num3 = 76;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
								{
									num3 = 10;
								}
								continue;
							case 22:
							{
								string[] xText2 = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow3, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F261620 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText2, ref xIndex, ref Return_Value);
								num3 = 53;
								continue;
							}
							case 55:
							{
								string[] xText = array;
								Return_Value = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow = dataRow2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE989FE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								clsFunc.Return_Value_from_Array(xText, ref xIndex, ref Return_Value);
								num3 = 31;
								continue;
							}
							case 19:
								break;
								IL_00b8:
								num3 = num4;
								continue;
								IL_00b4:
								num4 = num9;
								goto IL_00b8;
							}
							break;
						}
					}
					catch (Exception ex7)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex7, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						Exception ex8 = ex7;
						int num18 = 2;
						while (true)
						{
							switch (num18)
							{
							case 0:
								break;
							default:
								if (num19 == 990)
								{
									num18 = num19;
									continue;
								}
								goto case 2;
							case 2:
								result = false;
								num18 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
								{
									num18 = 3;
								}
								continue;
							case 1:
								OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
								num18 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
								{
									num18 = 0;
								}
								continue;
							}
							break;
						}
						break;
					}
					goto case 4;
				}
				goto IL_0092;
				IL_002d:
				if (num == 992)
				{
					break;
				}
				goto IL_0092;
				IL_0092:
				return result;
			}
		}
	}

	public static void Khoi_tao_Vat_Lieu()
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 1;
				case 1:
					WMK19PGKY5();
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					QFP1NPnnRA();
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
					{
						num2 = 0;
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

	private static void QFP1NPnnRA()
	{
		int num = 4;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 2:
						return;
					case 4:
						nUyTWxT7cVLx9raTdeQi.DwUTAOlWLtI(Data_MAT_Betong_Table, nUyTWxT7cVLx9raTdeQi.pMMT7E1NIDK);
						num3 = 3;
						continue;
					case 8:
						eYB1HQ7YsU(SYS_File_KCS_MAT_Local);
						num3 = 2;
						continue;
					case 0:
						break;
					case 7:
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						goto case 8;
					case 1:
					case 5:
						bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8702BC2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), MsgBoxStyle.Information, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x50803B44 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num3 = 13;
						}
						continue;
					case 3:
						nUyTWxT7cVLx9raTdeQi.DwUTAOlWLtI(Data_MAT_Cotthep_Table, nUyTWxT7cVLx9raTdeQi.pMMT7E1NIDK);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						flag = eYB1HQ7YsU(SYS_File_KCS_MAT_Default);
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
			Ka81j5nkx5();
			num = 15;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
			{
				num = 4;
			}
		}
	}

	public static bool Hieu_Chinh_Vat_Lieu()
	{
		int num = 14;
		bool flag3 = default;
		bool flag2 = default;
		bool result = default;
		int num5 = default;
		int num8 = default;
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
						if (num2 == 27)
						{
							goto case 15;
						}
						if (num2 == 1008)
						{
							goto end_IL_0014;
						}
						goto case 13;
					case 20:
						nUyTWxT7cVLx9raTdeQi.DwUTAOlWLtI(Data_MAT_Betong_Table, nUyTWxT7cVLx9raTdeQi.pMMT7E1NIDK);
						num3 = 10;
						continue;
					case 3:
						nUyTWxT7cVLx9raTdeQi.DwUTAOlWLtI(Data_MAT_Steel_Table, nUyTWxT7cVLx9raTdeQi.pMMT7E1NIDK);
						num3 = 4;
						continue;
					case 10:
						nUyTWxT7cVLx9raTdeQi.DwUTAOlWLtI(Data_MAT_Cotthep_Table, nUyTWxT7cVLx9raTdeQi.pMMT7E1NIDK);
						num3 = 3;
						continue;
					case 7:
						if (flag3)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num3 = 19;
							}
							continue;
						}
						break;
					case 12:
						bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB2C0A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), MsgBoxStyle.Critical, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211B7E7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 22;
						}
						continue;
					case 17:
						num3 = 5;
						continue;
					case 2:
						break;
					case 8:
						if (!flag2)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 20;
					case 4:
						flag3 = !eYB1HQ7YsU(SYS_File_KCS_MAT_Project);
						num3 = 7;
						continue;
					case 16:
						result = false;
						num3 = 18;
						continue;
					case 5:
						try
						{
							pqGOFBT7DPAtYbCSDY1y.DwUTAOlWLtI(D9VP4aTooJB5IGCwnpfE.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD7255 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), D9VP4aTooJB5IGCwnpfE.tNgToIIi62J), pqGOFBT7DPAtYbCSDY1y.sMGT7Rk6wSk);
							int num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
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
							int num6 = 2;
							while (true)
							{
								switch (num6)
								{
								default:
									if (num8 != 10)
									{
										if (num8 != 990)
										{
											break;
										}
										goto IL_02a3;
									}
									goto end_IL_02a7;
								case 2:
									bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68882CA2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), MsgBoxStyle.Information, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE228F2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de), bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
									num6 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
									{
										num6 = 1;
									}
									continue;
								case 1:
									break;
								case 0:
									{
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										int num7 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
										{
											num7 = 10;
										}
										num8 = num7;
										goto IL_02a3;
									}
									IL_02a3:
									num6 = num8;
									continue;
								}
								result = false;
								num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
								{
									num6 = 7;
								}
								continue;
								end_IL_02a7:
								break;
							}
							goto case 1;
						}
						goto case 9;
					case 14:
						flag = !Vti15pxT7N();
						num3 = 13;
						continue;
					case 15:
						result = true;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 1;
						}
						continue;
					case 13:
						if (flag)
						{
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 17;
					case 9:
						flag2 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(SYS_File_KCS_MAT_Project, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 8;
						}
						continue;
					case 0:
						bnVYxZTTMUQOZB0n3APi.DwUTAOlWLtI(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3137CDF6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b), SYS_File_KCS_MAT_Project, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), MsgBoxStyle.Critical, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0AEA67 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), bnVYxZTTMUQOZB0n3APi.eNTTTvkEIvc);
						num3 = 16;
						continue;
					case 1:
					case 11:
					case 18:
					case 19:
						return result;
					case 6:
						result = false;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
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
			Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(SYS_File_KCS_MAT_Project, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
			num = 27;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
			{
				num = 4;
			}
		}
	}

	public static ArrayList Get_MAT_Betong_Array()
	{
		int num = 6;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag2 = default;
		DataRow dataRow = default;
		ArrayList arrayList = default;
		int num7 = default;
		bool flag = default;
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
						if (num2 != 14)
						{
							goto IL_0047;
						}
						try
						{
							enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Betong_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num4 = 4;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_0110;
										}
									}
									else if (!flag2)
									{
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
										{
											num4 = 1;
										}
										continue;
									}
									goto case 3;
								case 3:
									dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
									{
										num4 = 3;
									}
									continue;
								case 0:
								case 4:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num5 = 12;
									goto IL_0110;
								case 2:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-133860057) ^ 0x7F10773E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
									{
										num4 = 11;
									}
									continue;
								case 1:
									break;
									IL_0110:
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
								int num6 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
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
										goto end_IL_026e;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
									{
										num6 = 3;
									}
									continue;
									end_IL_026e:
									break;
								}
							}
						}
						goto case 0;
					case 5:
						if (!flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						break;
					case 6:
						flag = Data_MAT_Betong_Table == null;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						result = arrayList;
						num3 = 2;
						continue;
					case 4:
					case 7:
						goto end_IL_0010;
					case 2:
					case 3:
						return result;
					case 1:
						break;
					}
					goto IL_031a;
					IL_0047:
					if (num2 == 995)
					{
						break;
					}
					goto IL_031a;
					IL_031a:
					Khoi_tao_Vat_Lieu();
					num3 = 4;
				}
				continue;
				end_IL_0010:
				break;
			}
			arrayList = new ArrayList();
			num = 14;
		}
	}

	public static ArrayList Get_MAT_Cotthep_Array()
	{
		int num = 5;
		bool flag = default;
		ArrayList result = default;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag2 = default;
		DataRow dataRow = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 1;
					case 2:
					case 4:
						return result;
					case 1:
						arrayList = new ArrayList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 3;
						}
						continue;
					case 3:
						result = arrayList;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
						break;
					case 6:
						Khoi_tao_Vat_Lieu();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						try
						{
							enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Cotthep_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num4 = 3;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 12)
									{
										if (num6 == 992)
										{
											goto IL_0147;
										}
									}
									else if (!flag2)
									{
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
										{
											num4 = 4;
										}
										continue;
									}
									goto case 0;
								case 0:
									dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 2;
									continue;
								case 2:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0A464 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 4;
									continue;
								case 3:
								case 4:
								{
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									int num5 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
									{
										num5 = 12;
									}
									num6 = num5;
									goto IL_0147;
								}
								case 1:
									break;
									IL_0147:
									num4 = num6;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num7 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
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
										goto end_IL_02a4;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num7 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
									{
										num7 = 1;
									}
									continue;
									end_IL_02a4:
									break;
								}
							}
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
			flag = Data_MAT_Cotthep_Table == null;
			num = 13;
		}
	}

	public static ArrayList Get_MAT_Steel_Array()
	{
		int num = 1;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag2 = default;
		ArrayList arrayList = default;
		DataRow dataRow = default;
		int num8 = default;
		bool flag = default;
		ArrayList result = default;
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
							enumerator = WST8UXT7pcBiDQUkLDZ1.DwUTAOlWLtI(bKZAOwT7uFqSvdgImaIS.DwUTAOlWLtI(Data_MAT_Steel_Table, bKZAOwT7uFqSvdgImaIS.yFST7Cro6VA), WST8UXT7pcBiDQUkLDZ1.pZGT7VK3nSp);
							int num4 = 4;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 != 12)
									{
										if (num6 == 992)
										{
											goto IL_0122;
										}
										goto case 1;
									}
									if (!flag2)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
										{
											num4 = 5;
										}
										continue;
									}
									break;
								case 1:
								case 4:
								{
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									int num5 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
									{
										num5 = 0;
									}
									num6 = num5;
									goto IL_0122;
								}
								case 3:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(hQnhlwT7np9Mr1r7yjKu.DwUTAOlWLtI(dataRow, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6D68A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), hQnhlwT7np9Mr1r7yjKu.pnNT702Nk2W), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
									{
										num4 = 1;
									}
									continue;
								case 2:
									break;
								case 0:
									goto end_IL_0126;
									IL_0122:
									num4 = num6;
									continue;
								}
								dataRow = (DataRow)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num4 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
								{
									num4 = 7;
								}
								continue;
								end_IL_0126:
								break;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
								{
									num7 = 3;
								}
								goto IL_029a;
							}
							goto IL_02be;
							IL_029a:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_0296;
									}
									goto end_IL_029a;
								case 0:
									break;
								case 2:
									goto end_IL_029a;
								case 1:
									goto end_IL_029a;
								}
								goto IL_02be;
								IL_0296:
								num7 = num8;
								continue;
								end_IL_029a:
								break;
							}
							goto end_IL_025d;
							IL_02be:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num7 = 7;
							}
							goto IL_029a;
							end_IL_025d:;
						}
						goto case 7;
					case 2:
					case 3:
						break;
					case 6:
						Khoi_tao_Vat_Lieu();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						flag = Data_MAT_Cotthep_Table == null;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
						result = arrayList;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						if (!flag)
						{
							num3 = 3;
							continue;
						}
						goto case 6;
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
			while (num2 == 995);
			arrayList = new ArrayList();
			num = 14;
		}
	}

	public static STR_MAT_BETONG_INFO Return_MAT_Betong_Info_by_Label(string tLabel)
	{
		int num = 3;
		bool flag = default;
		DataRow[] array = default;
		string text = default;
		STR_MAT_BETONG_INFO result = default;
		STR_MAT_BETONG_INFO sTR_MAT_BETONG_INFO = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						flag = array.Length > 0;
						num3 = 9;
						continue;
					case 8:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_MAT_Betong_Table, text, IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num = 17;
						}
						break;
					case 1:
						result = sTR_MAT_BETONG_INFO;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 8;
						}
						continue;
					case 6:
						sTR_MAT_BETONG_INFO.Label = "";
						num3 = 5;
						continue;
					case 3:
						flag2 = Data_MAT_Betong_Table == null;
						num = 2;
						break;
					case 0:
						Khoi_tao_Vat_Lieu();
						num3 = 6;
						continue;
					case 7:
					case 10:
						return result;
					case 4:
						sTR_MAT_BETONG_INFO = new STR_MAT_BETONG_INFO(array[0]);
						num3 = 1;
						continue;
					case 2:
						if (flag2)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 6;
					case 5:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE98A52 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), tLabel, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C9209 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 8;
						continue;
					case 9:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto case 1;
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

	public static STR_MAT_COTTHEP_INFO Return_MAT_Cotthep_Info_by_Label(string tLabel)
	{
		int num = 3;
		DataRow[] array = default;
		string text = default;
		STR_MAT_COTTHEP_INFO result = default;
		STR_MAT_COTTHEP_INFO sTR_MAT_COTTHEP_INFO = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_MAT_Cotthep_Table, text, IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 8;
						continue;
					case 4:
					case 7:
						result = sTR_MAT_COTTHEP_INFO;
						num3 = 5;
						continue;
					case 3:
						sTR_MAT_COTTHEP_INFO.Label = "";
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num3 = 8;
						}
						continue;
					case 1:
						sTR_MAT_COTTHEP_INFO = new STR_MAT_COTTHEP_INFO(array[0]);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						break;
					case 5:
					case 6:
						return result;
					case 8:
						flag = array.Length > 0;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (!flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 1;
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
			text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536EFA17 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), tLabel, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B5BF8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
			num = 15;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
			{
				num = 8;
			}
		}
	}

	public static STR_MAT_STEEL_INFO Return_MAT_Steel_Info_by_Label(string tLabel)
	{
		int num = 7;
		string text = default;
		bool flag2 = default;
		STR_MAT_STEEL_INFO result = default;
		STR_MAT_STEEL_INFO sTR_MAT_STEEL_INFO = default;
		bool flag = default;
		DataRow[] array = default;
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
							goto case 5;
						}
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFD7063 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), tLabel, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x4720AE9A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
						{
							num3 = 7;
						}
						continue;
					case 10:
						if (flag2)
						{
							num3 = 3;
							continue;
						}
						goto case 5;
					case 1:
						Khoi_tao_Vat_Lieu();
						num3 = 2;
						continue;
					case 5:
						result = sTR_MAT_STEEL_INFO;
						num3 = 4;
						continue;
					case 6:
						if (flag)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					case 0:
					case 4:
						return result;
					case 9:
						array = IqCkGQT7YJhOdvGIwqMv.DwUTAOlWLtI(Data_MAT_Steel_Table, text, IqCkGQT7YJhOdvGIwqMv.UQqT7mtkr4H);
						num3 = 8;
						continue;
					case 2:
						break;
					case 8:
						flag2 = array.Length > 0;
						num3 = 10;
						continue;
					case 7:
						flag = Data_MAT_Steel_Table == null;
						num3 = 6;
						continue;
					case 3:
						sTR_MAT_STEEL_INFO = new STR_MAT_STEEL_INFO(array[0]);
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
			sTR_MAT_STEEL_INFO.Label = "";
			num = 17;
		}
	}

	internal static bool poPen2TOJIVbka1lVkLq()
	{
		return pNcuUUTOGQOH3KdF29Gd == null;
	}

	internal static clsFunc_MAT o3VianTOFuQHLMIJPLF9()
	{
		return pNcuUUTOGQOH3KdF29Gd;
	}
}
