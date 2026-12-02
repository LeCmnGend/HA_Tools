using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using kcs_drawingvisual;
using yro7GUtvli7Ixvvc2jB;

namespace A5NQMUt5K5EtglnacD8;

[StandardModule]
internal sealed class XhJNSGtj1TtWp9LaZ7d
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__0_002D0
	{
		public Rect _0024VB_0024Local_worldBound;

		internal static _Closure_0024__0_002D0 Tc58j6wgCmpFxMXPoCDb;

		public _Closure_0024__0_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject x)
		{
			int num = 2;
			Rect bounds = default;
			bool result = default;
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
						bounds = x.Get_Bounds();
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num2 = 3;
						}
						break;
					case 0:
					case 3:
						return result;
					case 1:
						result = f8Hx5QTttHyT419ZY7dO.DwUTAOlWLtI(ref bounds, _0024VB_0024Local_worldBound, f8Hx5QTttHyT419ZY7dO.Yu5TtqBceKq);
						num2 = 3;
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure_0024__0_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool AqKe0KwgBLhwdgjfmHTu()
		{
			return Tc58j6wgCmpFxMXPoCDb == null;
		}

		internal static _Closure_0024__0_002D0 HRkSMJwgbUy24Uv0PbEh()
		{
			return Tc58j6wgCmpFxMXPoCDb;
		}
	}

	internal static XhJNSGtj1TtWp9LaZ7d RCOGQSweMUDEBiEWsZGB;

	public static void zXetHSSqcW(object P_0, object P_1, ref List<kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject> P_2)
	{
		int num = 2;
		bool flag2 = default;
		bool flag = default;
		_Closure_0024__0_002D0 obj = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						if (flag2)
						{
							num3 = 7;
							continue;
						}
						goto case 3;
					case 1:
						flag2 = ((List<kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject>)P_1).Count == 0;
						num = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num = 16;
						}
						break;
					case 3:
						flag = (((KCS_Viewport2D)P_0).Scale == 0.0) | (((KCS_Viewport2D)P_0).Scale > 1000000000.0);
						num3 = 5;
						continue;
					case 5:
						if (!flag)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						return;
					case 2:
						obj = new _Closure_0024__0_002D0();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 14;
						}
						continue;
					case 7:
						return;
					case 6:
						return;
					case 8:
						return;
					case 0:
					case 9:
						obj._0024VB_0024Local_worldBound = ((KCS_Viewport2D)P_0).Get_WorldBounds();
						num = 4;
						break;
					case 4:
						P_2 = ((IEnumerable<kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject>)P_1).Where(obj._Lambda_0024__0).ToList();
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

	public static Rect i0jtNON7nD(IEnumerable<kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject> P_0)
	{
		int num = 4;
		bool flag8 = default;
		Rect rect = default;
		Rect result = default;
		bool flag = default;
		IEnumerator<kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject> enumerator = default;
		int num6 = default;
		bool flag7 = default;
		Rect bounds = default;
		bool flag6 = default;
		bool flag4 = default;
		kcs_drawingvisual.clsSYS_TYPE.cSTR_DrawingObject current = default;
		bool flag5 = default;
		bool flag3 = default;
		bool flag2 = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (flag8)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 8;
					case 3:
						rect = Y796hETYzSdbwDGgBPey.DwUTAOlWLtI(Y796hETYzSdbwDGgBPey.zqGTmAfjvuv);
						num3 = 2;
						continue;
					case 1:
					case 5:
					case 7:
						return result;
					case 8:
						result = rect;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						flag8 = !flag;
						num = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num = 15;
						}
						break;
					case 6:
						result = Y796hETYzSdbwDGgBPey.DwUTAOlWLtI(Y796hETYzSdbwDGgBPey.zqGTmAfjvuv);
						num3 = 5;
						continue;
					case 4:
						flag = false;
						num = 3;
						break;
					case 2:
						try
						{
							enumerator = P_0.GetEnumerator();
							int num4 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
							{
								num4 = 6;
							}
							while (true)
							{
								int num5;
								switch (num4)
								{
								default:
									if (num6 != 31)
									{
										if (num6 == 1011)
										{
											goto IL_0164;
										}
										goto case 4;
									}
									flag7 = IBapIbTmTK87SZ0pmU6l.DwUTAOlWLtI(ref bounds, IBapIbTmTK87SZ0pmU6l.OmHTmwR04W2);
									num4 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num4 = 28;
									}
									continue;
								case 13:
									uyeDiQTmosWrLehjdAW6.DwUTAOlWLtI(ref rect, bounds, uyeDiQTmosWrLehjdAW6.ER1TmIMQrGH);
									num4 = 17;
									continue;
								case 1:
									if (flag6)
									{
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
										{
											num4 = 12;
										}
										continue;
									}
									goto case 7;
								case 11:
									flag4 = current.type == kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.BlockATT;
									num4 = 19;
									continue;
								case 4:
								case 8:
								case 9:
								case 16:
								case 17:
								case 20:
								case 23:
									flag5 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
									{
										num4 = 21;
									}
									continue;
								case 2:
									if (flag3)
									{
										num4 = 4;
										continue;
									}
									goto case 11;
								case 0:
									rect = bounds;
									num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
									{
										num4 = 24;
									}
									continue;
								case 10:
									flag3 = current.type == kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Block;
									num4 = 2;
									continue;
								case 22:
									current = enumerator.Current;
									num4 = 10;
									continue;
								case 7:
									bounds = current.Get_Bounds();
									num5 = 31;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
									{
										num5 = 7;
									}
									goto IL_0160;
								case 5:
								case 14:
									flag6 = current.type == kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Text;
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
									{
										num4 = 20;
									}
									continue;
								case 6:
									if (flag7)
									{
										num4 = 20;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
										{
											num4 = 26;
										}
										continue;
									}
									goto case 3;
								case 21:
									if (!flag5)
									{
										num5 = 18;
										goto IL_0160;
									}
									goto case 22;
								case 3:
									flag2 = !flag;
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num4 = 4;
									}
									continue;
								case 19:
									if (flag4)
									{
										goto case 4;
									}
									num4 = 5;
									continue;
								case 12:
									if (flag2)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
										{
											num4 = 21;
										}
										continue;
									}
									goto case 13;
								case 15:
									flag = true;
									num5 = 23;
									goto IL_0160;
								case 18:
									break;
									IL_0164:
									num4 = num6;
									continue;
									IL_0160:
									num6 = num5;
									goto IL_0164;
								}
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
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
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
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

	public static double k45t1ImQWs(object P_0)
	{
		int num = 3;
		double result = default;
		DpiScale dpiScale = default;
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
				case 1:
					return result;
				case 2:
					result = JG0A3fTmhG0KZ7dZvp5u.DwUTAOlWLtI(ref dpiScale, JG0A3fTmhG0KZ7dZvp5u.l1oTm9DR9Cg);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
					{
						num2 = 1;
					}
					break;
				case 3:
					dpiScale = FP90OCTCaecWr8swigAT.DwUTAOlWLtI((Visual)P_0, FP90OCTCaecWr8swigAT.lkfTCeuQmYC);
					num2 = 2;
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static double iX4tZCKo7q(double P_0, double P_1 = 0.0)
	{
		int num = 3;
		double result = default;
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
						if (num2 == 11)
						{
							goto IL_004e;
						}
						if (num2 == 992)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 0:
					case 1:
						return result;
					case 2:
						if (flag)
						{
							num = 4;
							break;
						}
						goto IL_004e;
					case 3:
						flag = P_1 == 0.0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 11;
						}
						continue;
					case 4:
						{
							P_1 = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(WqYmSrtM3p1AKwt0bv0.SYS_Visual_DPI, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
							num = 11;
							break;
						}
						IL_004e:
						result = P_0 * 25.4 / P_1;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 1;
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

	public static double BxRtxBabHs(double P_0, double P_1 = 96.0)
	{
		int num = 5;
		double result = default;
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
						if (num2 != 12 && num2 == 993)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 1:
					case 2:
						return result;
					case 5:
						flag = P_1 == 0.0;
						num3 = 4;
						continue;
					case 4:
						if (flag)
						{
							break;
						}
						goto end_IL_0010;
					case 0:
						result = P_0 * P_1 / 25.4;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						break;
					}
					P_1 = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(WqYmSrtM3p1AKwt0bv0.SYS_Visual_DPI, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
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
			num = 12;
		}
	}

	public static Pen bMGt4tGouP(object P_0, double P_1, kcs_common.clsSYS_TYPE.ENUM_LineType P_2, int P_3)
	{
		int num = 10;
		Pen pen = default;
		double[] array = default;
		kcs_common.clsSYS_TYPE.ENUM_LineType eNUM_LineType = default;
		int num4 = default;
		bool flag = default;
		double num6 = default;
		Pen result = default;
		DoubleCollection doubleCollection = default;
		double num5 = default;
		bool flag2 = default;
		double[] array2 = default;
		bool flag3 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					double[] array3;
					switch (num3)
					{
					default:
						if (num2 != 40)
						{
							if (num2 == 1021)
							{
								goto end_IL_0014;
							}
							goto IL_03cd;
						}
						goto case 0;
					case 29:
						rDWkg3TmHvGoR2LsOAQJ.DwUTAOlWLtI(pen, PenLineCap.Flat, rDWkg3TmHvGoR2LsOAQJ.TS3TmNfV6CR);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 23;
						}
						continue;
					case 14:
					{
						double[] array4 = new double[4];
						Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array4, __ldtoken(_003CPrivateImplementationDetails_003E_007B0B9C3E12_002D7DE8_002DBD5C_002DB500_002D4B2B93BEEB90_007D._37FC6D44E661DBBF7AA38A3D6C9AA20F80B8AC8CEDCE32F83D3531FA7974AD86), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
						array = array4;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 1;
						}
						continue;
					}
					case 12:
						PSCQYLTEYTMYVRMrWNit.DwUTAOlWLtI(pen, PSCQYLTEYTMYVRMrWNit.dkxTEmWktJy);
						num3 = 28;
						continue;
					case 2:
						eNUM_LineType = P_2;
						num3 = 19;
						continue;
					case 18:
						num4 = 0;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
						{
							num3 = 15;
						}
						continue;
					case 15:
						num4 = checked(num4 + 1);
						num3 = 33;
						continue;
					case 9:
						flag = P_2 != kcs_common.clsSYS_TYPE.ENUM_LineType.Continuous;
						num3 = 22;
						continue;
					case 13:
						fS8m1NTmx40Z7UeF2q2Z.DwUTAOlWLtI(pen, PenLineCap.Flat, fS8m1NTmx40Z7UeF2q2Z.vKgTm4Tjv6h);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 37;
						}
						continue;
					case 8:
						num6 = 1.0 / P_1 * (double)P_3;
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 20;
						}
						continue;
					case 10:
						pen = new Pen((Brush)P_0, P_1);
						num3 = 9;
						continue;
					case 11:
					case 25:
						return result;
					case 16:
						PoQ5oKTmjqw4kU80NOXs.DwUTAOlWLtI(doubleCollection, num5 * num6, PoQ5oKTmjqw4kU80NOXs.epxTm5e11gX);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num3 = 29;
						}
						continue;
					case 0:
					case 3:
					case 24:
					case 26:
						flag2 = array != null;
						num3 = 21;
						continue;
					case 7:
						Xi032gTY1e5BcqUEaiWy.DwUTAOlWLtI(pen, new DashStyle(doubleCollection, 0.0), Xi032gTY1e5BcqUEaiWy.euhTYZOfjur);
						num3 = 29;
						continue;
					case 28:
						result = pen;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 1;
						}
						continue;
					case 30:
						array2 = array;
						num3 = 18;
						continue;
					case 27:
					case 33:
						flag3 = num4 < array2.Length;
						num3 = 17;
						continue;
					case 31:
						goto IL_0357;
					case 6:
						a4MZChTm7Ir1aNDljsAP.DwUTAOlWLtI(pen, PenLineJoin.Miter, a4MZChTm7Ir1aNDljsAP.NX4Tmyp6etX);
						num3 = 12;
						continue;
					case 17:
						if (!flag3)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num3 = 38;
							}
							continue;
						}
						goto case 1;
					case 5:
					case 32:
						goto IL_03cd;
					case 19:
						switch (eNUM_LineType)
						{
						case kcs_common.clsSYS_TYPE.ENUM_LineType.Center:
							break;
						case kcs_common.clsSYS_TYPE.ENUM_LineType.DashDot:
							goto IL_0357;
						case kcs_common.clsSYS_TYPE.ENUM_LineType.Dash:
							goto IL_03cd;
						default:
							goto IL_0409;
						case kcs_common.clsSYS_TYPE.ENUM_LineType.Hidden:
							goto IL_0485;
						}
						goto case 14;
					case 23:
						hB3dvxTm1upvVMbcU9mh.DwUTAOlWLtI(pen, PenLineCap.Flat, hB3dvxTm1upvVMbcU9mh.iZvTmZBYum9);
						num3 = 13;
						continue;
					case 1:
						num5 = array2[num4];
						num3 = 16;
						continue;
					case 20:
						doubleCollection = new DoubleCollection();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
						{
							num3 = 30;
						}
						continue;
					case 21:
						if (flag2)
						{
							num3 = 8;
							continue;
						}
						goto case 29;
					case 22:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 29;
					case 4:
						goto IL_0485;
						IL_0485:
						array = new double[2] { 2.0, 1.2 };
						num3 = 26;
						continue;
						IL_0409:
						num = 32;
						break;
						IL_0357:
						array3 = new double[4];
						Bv1Ic6TwQer95wnoNq4X.DwUTAOlWLtI(array3, __ldtoken(_003CPrivateImplementationDetails_003E_007B0B9C3E12_002D7DE8_002DBD5C_002DB500_002D4B2B93BEEB90_007D.AB8A761FFDF9F57CF4BDE8CA70E3EA1A79AC8D140A0F542B27E84177F48104C4), Bv1Ic6TwQer95wnoNq4X.S9XTwG5qqTn);
						array = array3;
						num = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num = 40;
						}
						break;
						IL_03cd:
						array = null;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 31;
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

	public static kcs_common.clsSYS_TYPE.ENUM_LineType e1lt7qUWGI(kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer P_0)
	{
		int num = 19;
		kcs_common.clsSYS_TYPE.ENUM_LineType result = default;
		kcs_common.clsSYS_TYPE.ENUM_LineType eNUM_LineType = default;
		kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer eNUM_DrawingObjectLayer = default;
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
							goto case 1;
						}
						goto case 6;
					case 6:
					case 8:
					case 10:
					case 15:
					case 17:
					case 20:
						result = eNUM_LineType;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 9;
						}
						continue;
					case 0:
					case 16:
						switch (eNUM_DrawingObjectLayer)
						{
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_BOTTOM:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_SNODE:
							break;
						default:
							goto IL_00d8;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STIRRUP:
							goto IL_00e2;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_TOP:
							goto IL_013b;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.SSD_HIDDEN:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_HIDDEN:
							goto IL_01d2;
						}
						goto case 6;
					case 13:
						goto IL_00e2;
					case 5:
						if (eNUM_DrawingObjectLayer != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.AXIS)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 14;
					case 4:
						goto IL_013b;
					case 19:
						eNUM_LineType = kcs_common.clsSYS_TYPE.ENUM_LineType.Continuous;
						num3 = 18;
						continue;
					case 3:
						goto IL_01d2;
					case 14:
						eNUM_LineType = kcs_common.clsSYS_TYPE.ENUM_LineType.Center;
						num3 = 20;
						continue;
					case 11:
						if (eNUM_DrawingObjectLayer != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.HIDDEN)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto IL_01d2;
					case 18:
						eNUM_DrawingObjectLayer = P_0;
						num3 = 7;
						continue;
					case 1:
					case 9:
						return result;
					case 2:
					case 12:
						if (eNUM_DrawingObjectLayer != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.BEAM)
						{
							num = 8;
							break;
						}
						goto IL_01d2;
					case 7:
						{
							if (eNUM_DrawingObjectLayer <= kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.BEAM)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 11;
						}
						IL_01d2:
						eNUM_LineType = kcs_common.clsSYS_TYPE.ENUM_LineType.Hidden;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 10;
						}
						continue;
						IL_013b:
						eNUM_LineType = kcs_common.clsSYS_TYPE.ENUM_LineType.Hidden;
						num3 = 17;
						continue;
						IL_00e2:
						eNUM_LineType = kcs_common.clsSYS_TYPE.ENUM_LineType.Continuous;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 6;
						}
						continue;
						IL_00d8:
						num = 27;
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

	public static double Tydtyb1HLF(kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer P_0)
	{
		int num = 2;
		kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer eNUM_DrawingObjectLayer = default;
		double num4 = default;
		double result = default;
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
						if (num2 != 33)
						{
							if (num2 == 1014)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						switch (eNUM_DrawingObjectLayer)
						{
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.AXIS_CIRCLE:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.AXIS_LABEL:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.AXIS_SUB:
							break;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.COLUMN:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.COLUMN_FINISH:
							goto IL_01f8;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.BEAM:
							goto IL_0254;
						default:
							goto IL_02ac;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.BORDER:
							goto IL_02da;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.AXIS:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.CHI:
							goto IL_033c;
						}
						goto IL_00fd;
					case 5:
						switch (eNUM_DrawingObjectLayer)
						{
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_SNODE:
							goto IL_00fd;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_BOTTOM:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_HIDDEN:
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STEEL_TOP:
							goto IL_01e2;
						case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.STIRRUP:
							goto IL_037f;
						}
						num3 = 18;
						continue;
					case 2:
						num4 = 0.07;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 7:
					case 9:
					case 10:
					case 11:
					case 14:
					case 16:
					case 17:
					case 21:
					case 25:
						goto IL_00fd;
					case 26:
						num4 = 0.05;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 10;
						}
						continue;
					case 12:
						if (eNUM_DrawingObjectLayer <= kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.KHONG_IN)
						{
							num = 33;
							break;
						}
						goto case 5;
					case 1:
						eNUM_DrawingObjectLayer = P_0;
						num3 = 12;
						continue;
					case 4:
						goto IL_01e2;
					case 24:
						goto IL_01f8;
					case 8:
					case 20:
						if (eNUM_DrawingObjectLayer != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.KHONG_IN)
						{
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
							{
								num3 = 9;
							}
							continue;
						}
						goto case 26;
					case 15:
						goto IL_0254;
					case 6:
						goto IL_02da;
					case 18:
					case 22:
						if (eNUM_DrawingObjectLayer != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer.Model3D_Beam)
						{
							num3 = 31;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
							{
								num3 = 21;
							}
							continue;
						}
						goto IL_02da;
					case 23:
						goto IL_033c;
					case 13:
						goto IL_037f;
					case 3:
					case 19:
						{
							return result;
						}
						IL_02ac:
						num = 8;
						break;
						IL_0254:
						num4 = 0.35;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
						{
							num3 = 11;
						}
						continue;
						IL_00fd:
						result = num4;
						num3 = 19;
						continue;
						IL_037f:
						num4 = 0.2;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
						{
							num3 = 7;
						}
						continue;
						IL_033c:
						num4 = 0.13;
						num = 14;
						break;
						IL_01e2:
						num4 = 0.5;
						num3 = 17;
						continue;
						IL_01f8:
						num4 = 0.45;
						num3 = 16;
						continue;
						IL_02da:
						num4 = 0.4;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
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

	public static double rd9tiESvee(kcs_common.clsSYS_TYPE.ENUM_LineThickness P_0)
	{
		int num = 13;
		kcs_common.clsSYS_TYPE.ENUM_LineThickness eNUM_LineThickness = default;
		double num4 = default;
		double result = default;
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
							goto case 1;
						}
						switch (eNUM_LineThickness)
						{
						case kcs_common.clsSYS_TYPE.ENUM_LineThickness.Medium:
							break;
						case kcs_common.clsSYS_TYPE.ENUM_LineThickness.Thick_Medium:
							goto IL_00d2;
						case kcs_common.clsSYS_TYPE.ENUM_LineThickness.Thin_Medium:
							goto IL_010c;
						default:
							goto IL_0178;
						case kcs_common.clsSYS_TYPE.ENUM_LineThickness.Thin:
							goto IL_01d6;
						case kcs_common.clsSYS_TYPE.ENUM_LineThickness.Thick:
							goto end_IL_0014_2;
						}
						goto case 7;
					case 12:
						goto end_IL_0010;
					case 13:
						num4 = 0.07;
						num3 = 12;
						continue;
					case 7:
						num4 = 0.35;
						num3 = 10;
						continue;
					case 6:
						goto IL_00d2;
					case 0:
						goto IL_010c;
					case 2:
					case 3:
					case 9:
					case 10:
					case 11:
					case 14:
					case 15:
						result = num4;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 8;
						}
						continue;
					case 1:
					case 8:
						return result;
					case 5:
						goto IL_01d6;
					case 4:
						break;
						IL_0178:
						num3 = 14;
						continue;
						IL_010c:
						num4 = 0.2;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 1;
						}
						continue;
						IL_01d6:
						num4 = 0.13;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 11;
						}
						continue;
						IL_00d2:
						num4 = 0.4;
						num3 = 3;
						continue;
						end_IL_0014_2:
						break;
					}
					num4 = 0.5;
					num3 = 9;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			eNUM_LineThickness = P_0;
			num = 22;
		}
	}

	public static Brush EjXtrMe2Sp(kcs_common.clsSYS_TYPE.ENUM_DrawingObjectLayer P_0)
	{
		int num = 1;
		Brush result = default;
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
					result = YXGtkRsRkm(kcs_common.clsSYS_TYPE.Get_ColorIndex_byLayer(P_0));
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_008f;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_008f;
				IL_008f:
				return result;
			}
		}
	}

	public static Brush YXGtkRsRkm(kcs_common.clsSYS_TYPE.ENUM_Color P_0, decimal opacity = 1m)
	{
		int num = 12;
		string text4 = default;
		Brush result = default;
		Brush brush = default;
		Color color2 = default;
		kcs_common.clsSYS_TYPE.ENUM_Color eNUM_Color = default;
		string text3 = default;
		Color color4 = default;
		string text2 = default;
		string text = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					Color color5;
					Color color;
					Color color6;
					Color color3;
					switch (num3)
					{
					default:
					{
						if (num2 != 64)
						{
							if (num2 == 1045)
							{
								goto end_IL_0014;
							}
							goto IL_06a3;
						}
						object obj4 = wnj0VATmuHMZGgAj3j1U.DwUTAOlWLtI(text4, wnj0VATmuHMZGgAj3j1U.GWmTmC6mFZo);
						if (obj4 == null)
						{
							num3 = 23;
							continue;
						}
						color5 = (Color)obj4;
						goto IL_07b8;
					}
					case 35:
						result = brush;
						num3 = 32;
						continue;
					case 20:
						result = null;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						goto IL_0187;
					case 33:
						color2 = default;
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num3 = 46;
						}
						continue;
					case 9:
						switch (eNUM_Color)
						{
						case kcs_common.clsSYS_TYPE.ENUM_Color.None:
							break;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Gray:
							goto IL_0187;
						default:
							goto IL_0231;
						case kcs_common.clsSYS_TYPE.ENUM_Color.White:
							goto IL_023b;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Red:
							goto IL_0261;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Blue:
							goto IL_0278;
						case kcs_common.clsSYS_TYPE.ENUM_Color.DarkRed:
							goto IL_02a1;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Black:
							goto IL_02e2;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Yellow:
							goto IL_0307;
						case kcs_common.clsSYS_TYPE.ENUM_Color.byInput:
							goto IL_0333;
						case kcs_common.clsSYS_TYPE.ENUM_Color.DarkOrange:
							goto IL_0492;
						case kcs_common.clsSYS_TYPE.ENUM_Color.LightGreen:
							goto IL_04be;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Green:
							goto IL_04e6;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Magenta:
							goto IL_053e;
						case kcs_common.clsSYS_TYPE.ENUM_Color.DimGray:
							goto IL_0588;
						case kcs_common.clsSYS_TYPE.ENUM_Color.LightYellow:
							goto IL_05c3;
						case kcs_common.clsSYS_TYPE.ENUM_Color.DarkBlue:
							goto IL_0615;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Lime:
							goto IL_0653;
						case kcs_common.clsSYS_TYPE.ENUM_Color.LightBlue:
							goto IL_06a3;
						case kcs_common.clsSYS_TYPE.ENUM_Color.Orange:
							goto IL_06c9;
						case kcs_common.clsSYS_TYPE.ENUM_Color.MintGreen:
							goto IL_06e0;
						}
						goto case 20;
					case 48:
						goto IL_023b;
					case 19:
						goto IL_0261;
					case 53:
						goto IL_0278;
					case 23:
						color2 = default;
						num3 = 28;
						continue;
					case 39:
						goto IL_02a1;
					case 4:
						PSCQYLTEYTMYVRMrWNit.DwUTAOlWLtI(brush, PSCQYLTEYTMYVRMrWNit.dkxTEmWktJy);
						num3 = 35;
						continue;
					case 5:
					case 30:
					case 32:
						return result;
					case 51:
						goto IL_02e2;
					case 11:
						eNUM_Color = P_0;
						num3 = 9;
						continue;
					case 43:
						goto IL_0307;
					case 2:
					case 6:
					case 7:
					case 13:
					case 14:
					case 17:
					case 21:
					case 22:
					case 24:
					case 27:
					case 34:
					case 37:
					case 38:
					case 41:
					case 42:
					case 47:
					case 54:
					case 55:
					case 56:
					case 57:
						goto IL_0333;
					case 0:
						color2 = default;
						num = 16;
						break;
					case 45:
						color2 = default;
						num3 = 26;
						continue;
					case 31:
						goto IL_0492;
					case 40:
						goto IL_04be;
					case 25:
						goto IL_04e6;
					case 15:
					{
						object obj3 = wnj0VATmuHMZGgAj3j1U.DwUTAOlWLtI(text3, wnj0VATmuHMZGgAj3j1U.GWmTmC6mFZo);
						if (obj3 == null)
						{
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 33;
							}
							continue;
						}
						color = (Color)obj3;
						goto IL_0834;
					}
					case 50:
						goto IL_053e;
					case 36:
						goto IL_0588;
					case 44:
						goto IL_05c3;
					case 12:
						color4 = QmfVadTmiFm7cHpSsEjH.DwUTAOlWLtI(QmfVadTmiFm7cHpSsEjH.xcgTmrbReyw);
						num3 = 11;
						continue;
					case 1:
						goto IL_0615;
					case 8:
						goto IL_0653;
					case 52:
						goto IL_06a3;
					case 18:
						goto IL_06c9;
					case 29:
						goto IL_06e0;
					case 49:
					{
						object obj2 = wnj0VATmuHMZGgAj3j1U.DwUTAOlWLtI(text2, wnj0VATmuHMZGgAj3j1U.GWmTmC6mFZo);
						if (obj2 == null)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						color6 = (Color)obj2;
						goto IL_077e;
					}
					case 16:
						color6 = color2;
						goto IL_077e;
					case 28:
						color5 = color2;
						goto IL_07b8;
					case 10:
					{
						object obj = wnj0VATmuHMZGgAj3j1U.DwUTAOlWLtI(text, wnj0VATmuHMZGgAj3j1U.GWmTmC6mFZo);
						if (obj == null)
						{
							num3 = 45;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 47;
							}
							continue;
						}
						color3 = (Color)obj;
						goto IL_0807;
					}
					case 26:
						color3 = color2;
						goto IL_0807;
					case 46:
						{
							color = color2;
							goto IL_0834;
						}
						IL_0807:
						color4 = color3;
						num3 = 37;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
						{
							num3 = 20;
						}
						continue;
						IL_0307:
						color4 = RSj4OITmt1IFrBeacuxZ.DwUTAOlWLtI(RSj4OITmt1IFrBeacuxZ.UpOTmqJxY40);
						num3 = 38;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 61;
						}
						continue;
						IL_0333:
						brush = new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(ycjqx4TmgxF8UFaQVvaF.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(opacity, 255m, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), ycjqx4TmgxF8UFaQVvaF.Ou5Tmds4yo6), nElfMhTm8Wr4MbXqvbyZ.DwUTAOlWLtI(ref color4, nElfMhTm8Wr4MbXqvbyZ.PbaTmUuueQp), qJwk9iTmLuxwNsKSgQ32.DwUTAOlWLtI(ref color4, qJwk9iTmLuxwNsKSgQ32.w7yTmX0XRNq), AclRqnTm6b7ylZZY0FOr.DwUTAOlWLtI(ref color4, AclRqnTm6b7ylZZY0FOr.eQ3TmOlwdps), qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 12;
						}
						continue;
						IL_06a3:
						color4 = If7GAXTmp0YiZXOFKdLg.DwUTAOlWLtI(If7GAXTmp0YiZXOFKdLg.o2DTmVoE84M);
						num3 = 21;
						continue;
						IL_077e:
						color4 = color6;
						num3 = 6;
						continue;
						IL_02e2:
						color4 = QmfVadTmiFm7cHpSsEjH.DwUTAOlWLtI(QmfVadTmiFm7cHpSsEjH.xcgTmrbReyw);
						num3 = 24;
						continue;
						IL_02a1:
						text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2854FE4C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0);
						num3 = 15;
						continue;
						IL_0278:
						color4 = i2Khn7Tm2Sr615Ms8uyS.DwUTAOlWLtI(i2Khn7Tm2Sr615Ms8uyS.goiTmK1tRow);
						num3 = 2;
						continue;
						IL_023b:
						color4 = P6it08TBtH8kr2ofJTVT.DwUTAOlWLtI(P6it08TBtH8kr2ofJTVT.EdeTBqgae6r);
						num3 = 34;
						continue;
						IL_0261:
						color4 = mOBoLtTmD9cvfhcOgVjl.DwUTAOlWLtI(mOBoLtTmD9cvfhcOgVjl.V7KTmRVOMsi);
						num3 = 41;
						continue;
						IL_0834:
						color4 = color;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 16;
						}
						continue;
						IL_0231:
						num3 = 42;
						continue;
						IL_06e0:
						text4 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5081C02A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3);
						num = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num = 64;
						}
						break;
						IL_06c9:
						color4 = WgkNh6TmnOEIHi1EcPAB.DwUTAOlWLtI(WgkNh6TmnOEIHi1EcPAB.Fy6Tm0RvwFu);
						num3 = 7;
						continue;
						IL_0653:
						color4 = zW8cNNTmBKgSntkfDnwY.DwUTAOlWLtI(zW8cNNTmBKgSntkfDnwY.tCKTmbfy7c7);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 32;
						}
						continue;
						IL_0615:
						text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1104043270 ^ -1138626975 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
						{
							num3 = 10;
						}
						continue;
						IL_0187:
						color4 = Jv4CfJTmaGTp88OTxCnl.DwUTAOlWLtI(Jv4CfJTmaGTp88OTxCnl.S3CTmelILti);
						num3 = 64;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 47;
						}
						continue;
						IL_05c3:
						color4 = m4XESfTmf1pZZhlUZr4t.DwUTAOlWLtI(m4XESfTmf1pZZhlUZr4t.PQLTmsgCPG0);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num3 = 17;
						}
						continue;
						IL_07b8:
						color4 = color5;
						num3 = 13;
						continue;
						IL_0588:
						color4 = BJc3T3TmMGh4hiUwXdP7.DwUTAOlWLtI(BJc3T3TmMGh4hiUwXdP7.VCdTmv1CrO9);
						num3 = 14;
						continue;
						IL_053e:
						color4 = YwZT4mTmYgYSluwIusSH.DwUTAOlWLtI(YwZT4mTmYgYSluwIusSH.jQZTmmCAKT5);
						num3 = 55;
						continue;
						IL_04e6:
						color4 = bwIWyuTmkUTTaOLEHbtL.DwUTAOlWLtI(bwIWyuTmkUTTaOLEHbtL.EwATm3pYoT9);
						num3 = 54;
						continue;
						IL_04be:
						text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BB2DDF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
						num3 = 49;
						continue;
						IL_0492:
						color4 = RSYSGFTmciSAetm813kE.DwUTAOlWLtI(RSYSGFTmciSAetm813kE.iYwTmEbiHTB);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 56;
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

	public static Brush S9vt30Ya7n(Color P_0, decimal opacity = 1m)
	{
		int num = 1;
		Brush brush = default;
		Brush result = default;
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
							goto case 0;
						}
						goto case 2;
					case 3:
						break;
					case 0:
						PSCQYLTEYTMYVRMrWNit.DwUTAOlWLtI(brush, PSCQYLTEYTMYVRMrWNit.dkxTEmWktJy);
						num3 = 3;
						continue;
					case 1:
						brush = new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(ycjqx4TmgxF8UFaQVvaF.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(opacity, 255m, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), ycjqx4TmgxF8UFaQVvaF.Ou5Tmds4yo6), nElfMhTm8Wr4MbXqvbyZ.DwUTAOlWLtI(ref P_0, nElfMhTm8Wr4MbXqvbyZ.PbaTmUuueQp), qJwk9iTmLuxwNsKSgQ32.DwUTAOlWLtI(ref P_0, qJwk9iTmLuxwNsKSgQ32.w7yTmX0XRNq), AclRqnTm6b7ylZZY0FOr.DwUTAOlWLtI(ref P_0, AclRqnTm6b7ylZZY0FOr.eQ3TmOlwdps), qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k));
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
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
			result = brush;
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
			{
				num = 6;
			}
		}
	}

	static XhJNSGtj1TtWp9LaZ7d()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool j8nGuVwev9ATc8FiuuBM()
	{
		return RCOGQSweMUDEBiEWsZGB == null;
	}

	internal static XhJNSGtj1TtWp9LaZ7d CXh2bCwegkLZfDGZDUIP()
	{
		return RCOGQSweMUDEBiEWsZGB;
	}
}
