using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using A5NQMUt5K5EtglnacD8;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using llyMjCtCpokwQ2altkL;
using tM8L7pfGGtyQGV6LlaW;

namespace kcs_drawingvisual;

public class KCS_SnapVisual : DrawingVisual
{
	private KCS_Viewport2D SYS_Viewport;

	private static KCS_SnapVisual NYjAZEwecYfwqZ8hpelO;

	public KCS_SnapVisual(KCS_Viewport2D _Viewport)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
		{
			num = 7;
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
				return;
			case 1:
				SYS_Viewport = _Viewport;
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
				{
					num = 0;
				}
				break;
			}
		}
	}

	public void Draw(List<clsSYS_TYPE.cSTR_DrawingObject> SYS_SnapObject)
	{
		int num = 2;
		int num10 = default;
		DrawingContext drawingContext = default;
		int num7 = default;
		List<clsSYS_TYPE.cSTR_DrawingObject>.Enumerator enumerator = default;
		int num13 = default;
		Pen pen = default;
		Brush brush = default;
		double num9 = default;
		kcs_common.clsSYS_TYPE.ENUM_LineType eNUM_LineType = default;
		int num12 = default;
		kcs_common.clsSYS_TYPE.ENUM_Color eNUM_Color = default;
		double value = default;
		double value4 = default;
		double value3 = default;
		double value2 = default;
		bool flag = default;
		kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType type = default;
		clsSYS_TYPE.cSTR_DrawingObject current = default;
		clsSYS_TYPE.cSTR_DrawingSnapObject cSTR_DrawingSnapObject = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Point> list = default;
		int num15 = default;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						num10 = checked((int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(16.0 / SYS_Viewport.Scale, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g));
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						return;
					case 0:
						drawingContext = gBQKsFTRl2hUq2pPNwH4.DwUTAOlWLtI(this, gBQKsFTRl2hUq2pPNwH4.IA8TRWdoBJ9);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						try
						{
							double num4 = XhJNSGtj1TtWp9LaZ7d.k45t1ImQWs(this);
							int num5 = 2;
							while (true)
							{
								switch (num5)
								{
								case 0:
									return;
								default:
									if (num7 != 11)
									{
										if (num7 != 991)
										{
											break;
										}
										goto IL_00da;
									}
									try
									{
										enumerator = SYS_SnapObject.ToList().GetEnumerator();
										int num8 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
										{
											num8 = 14;
										}
										while (true)
										{
											int num11;
											switch (num8)
											{
											default:
												if (num13 != 29)
												{
													if (num13 == 1009)
													{
														goto IL_0185;
													}
													goto case 11;
												}
												goto end_IL_0189;
											case 5:
												pen = XhJNSGtj1TtWp9LaZ7d.bMGt4tGouP(brush, num9, eNUM_LineType, num12);
												num11 = 13;
												goto IL_0181;
											case 3:
												eNUM_Color = kcs_common.clsSYS_TYPE.ENUM_Color.Yellow;
												num11 = 21;
												goto IL_0181;
											case 4:
												MMkTCWTRzMkFfI0dZitX.DwUTAOlWLtI(drawingContext, pen, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(new kcs_common.clsSYS_TYPE.cSTR_Point(new decimal(value), new decimal(value4))), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(new kcs_common.clsSYS_TYPE.cSTR_Point(new decimal(value3), new decimal(value2))), MMkTCWTRzMkFfI0dZitX.sL2TYAPrH2f);
												num11 = 12;
												goto IL_0181;
											case 11:
											case 12:
											case 14:
											case 16:
												flag = enumerator.MoveNext();
												num8 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
												{
													num8 = 27;
												}
												break;
											case 13:
												type = current.type;
												num8 = 9;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
												{
													num8 = 7;
												}
												break;
											case 20:
												value2 = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingSnapObject.center_point.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)num10 / 2.0;
												num8 = 10;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
												{
													num8 = 14;
												}
												break;
											case 19:
												value = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingSnapObject.center_point.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)num10 / 2.0;
												num8 = 18;
												break;
											case 17:
												LOKaIYtu9oM2nUFtser.ykRtK06Fpp(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(list), pen, _0020: true);
												num11 = 9;
												goto IL_0181;
											case 15:
												list = Helper_Math.Convert_REC_to_Point_List(new decimal(value), new decimal(value2), new decimal(value3), new decimal(value4), isWithClose: true);
												num8 = 17;
												break;
											case 1:
												cSTR_DrawingSnapObject = (clsSYS_TYPE.cSTR_DrawingSnapObject)current;
												num8 = 20;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
												{
													num8 = 19;
												}
												break;
											case 6:
												current = enumerator.Current;
												num8 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
												{
													num8 = 6;
												}
												break;
											case 18:
												value3 = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingSnapObject.center_point.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + (double)num10 / 2.0;
												num8 = 20;
												break;
											case 2:
												if (!flag)
												{
													num11 = 29;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
													{
														num11 = 19;
													}
													goto IL_0181;
												}
												goto case 6;
											case 7:
												if (type != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.SnapObject)
												{
													num8 = 28;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
													{
														num8 = 16;
													}
													break;
												}
												goto case 1;
											case 10:
												value4 = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingSnapObject.center_point.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + (double)num10 / 2.0;
												num8 = 29;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
												{
													num8 = 15;
												}
												break;
											case 21:
												brush = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(eNUM_Color);
												num8 = 5;
												break;
											case 9:
												MMkTCWTRzMkFfI0dZitX.DwUTAOlWLtI(drawingContext, pen, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(new kcs_common.clsSYS_TYPE.cSTR_Point(new decimal(value), new decimal(value2))), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(new kcs_common.clsSYS_TYPE.cSTR_Point(new decimal(value3), new decimal(value4))), MMkTCWTRzMkFfI0dZitX.sL2TYAPrH2f);
												num8 = 4;
												break;
											case 8:
												eNUM_LineType = kcs_common.clsSYS_TYPE.ENUM_LineType.Continuous;
												num8 = 3;
												break;
											case 0:
												{
													num9 = 1.0 / SYS_Viewport.Scale;
													num8 = 8;
													break;
												}
												IL_0181:
												num13 = num11;
												goto IL_0185;
												IL_0185:
												num8 = num13;
												break;
											}
											continue;
											end_IL_0189:
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
										int num14 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num14 = 6;
										}
										while (true)
										{
											switch (num14)
											{
											default:
												if (num15 == 988)
												{
													num14 = num15;
													continue;
												}
												break;
											case 0:
												break;
											}
											break;
										}
									}
									break;
								case 2:
									JcMasuTRPCtOsSvUdMlV.DwUTAOlWLtI(drawingContext, SYS_Viewport.GetTransform(), JcMasuTRPCtOsSvUdMlV.uxcTRSLnafb);
									num5 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
									{
										num5 = 11;
									}
									continue;
								case 1:
								{
									int num6 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
									{
										num6 = 11;
									}
									num7 = num6;
									goto IL_00da;
								}
								case 3:
									break;
									IL_00da:
									num5 = num7;
									continue;
								}
								mcuZIkTYo7TDdXqt9SVr.DwUTAOlWLtI(drawingContext, mcuZIkTYo7TDdXqt9SVr.OBqTYImfTsN);
								num5 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
								{
									num5 = 0;
								}
							}
						}
						finally
						{
							int num16;
							if (drawingContext == null)
							{
								num16 = 2;
								goto IL_064e;
							}
							goto IL_0672;
							IL_0672:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(drawingContext, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num16 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num16 = 0;
							}
							goto IL_064e;
							IL_064e:
							while (true)
							{
								switch (num16)
								{
								default:
									if (num17 == 990)
									{
										goto IL_064a;
									}
									break;
								case 1:
									break;
								case 2:
									goto end_IL_064e;
								case 0:
									goto end_IL_064e;
								}
								goto IL_0672;
								IL_064a:
								num16 = num17;
								continue;
								end_IL_064e:
								break;
							}
						}
					case 2:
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
			num12 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(SYS_Viewport.DrawingScale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
			num = 10;
		}
	}

	public void Clear()
	{
		int num = 2;
		DrawingContext drawingContext = default;
		int num4 = default;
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
						return;
					}
					finally
					{
						if (drawingContext != null)
						{
							int num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 0;
							}
							while (true)
							{
								switch (num3)
								{
								default:
									if (num4 == 989)
									{
										num3 = num4;
										continue;
									}
									break;
								case 0:
									break;
								case 1:
									goto end_IL_0077;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(drawingContext, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
								{
									num3 = 1;
								}
								continue;
								end_IL_0077:
								break;
							}
						}
					}
				case 2:
					drawingContext = gBQKsFTRl2hUq2pPNwH4.DwUTAOlWLtI(this, gBQKsFTRl2hUq2pPNwH4.IA8TRWdoBJ9);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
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

	static KCS_SnapVisual()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool RpMUNPweEG9wNQIPym62()
	{
		return NYjAZEwecYfwqZ8hpelO == null;
	}

	internal static KCS_SnapVisual ExOKt8weDMbUmUB9yXyx()
	{
		return NYjAZEwecYfwqZ8hpelO;
	}
}
