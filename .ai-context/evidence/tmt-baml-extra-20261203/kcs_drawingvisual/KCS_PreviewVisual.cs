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
using yro7GUtvli7Ixvvc2jB;

namespace kcs_drawingvisual;

public class KCS_PreviewVisual : DrawingVisual
{
	private KCS_Viewport2D SYS_Viewport;

	private static KCS_PreviewVisual hkQONIweVhKFfqqyuerE;

	public KCS_PreviewVisual(KCS_Viewport2D _Viewport)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
		{
			num = 1;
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
					continue;
				}
				break;
			case 0:
				break;
			case 1:
				return;
			}
			SYS_Viewport = _Viewport;
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
			{
				num = 1;
			}
		}
	}

	public void Draw(List<clsSYS_TYPE.cSTR_DrawingObject> SYS_PreviewObjectData)
	{
		int num = 3;
		int num12 = default;
		DrawingContext drawingContext = default;
		List<clsSYS_TYPE.cSTR_DrawingObject>.Enumerator enumerator = default;
		int num8 = default;
		Brush brush2 = default;
		kcs_common.clsSYS_TYPE.ENUM_Color eNUM_Color = default;
		bool flag = default;
		double num7 = default;
		clsSYS_TYPE.cSTR_DrawingText cSTR_DrawingText = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_Rebar cSTR_DrawingStructureElement_Rebar = default;
		clsSYS_TYPE.cSTR_DrawingObject current = default;
		Brush brush4 = default;
		kcs_common.clsSYS_TYPE.ENUM_LineType eNUM_LineType = default;
		clsSYS_TYPE.cSTR_DrawingHatch cSTR_DrawingHatch = default;
		Brush brush3 = default;
		Pen pen = default;
		clsSYS_TYPE.cSTR_DrawingPolygon cSTR_DrawingPolygon = default;
		bool flag2 = default;
		kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType type = default;
		int num3 = default;
		bool flag3 = default;
		clsSYS_TYPE.cSTR_DrawingPolyline cSTR_DrawingPolyline = default;
		clsSYS_TYPE.cSTR_DrawingLine cSTR_DrawingLine = default;
		Brush brush = default;
		clsSYS_TYPE.cSTR_DrawingCircle cSTR_DrawingCircle = default;
		int num11 = default;
		int num14 = default;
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
					try
					{
						double num4 = XhJNSGtj1TtWp9LaZ7d.k45t1ImQWs(this);
						int num5 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num5 = 3;
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (num12 != 11)
								{
									if (num12 != 991)
									{
										break;
									}
									goto IL_0072;
								}
								num5 = 3;
								continue;
							case 1:
								JcMasuTRPCtOsSvUdMlV.DwUTAOlWLtI(drawingContext, SYS_Viewport.GetTransform(), JcMasuTRPCtOsSvUdMlV.uxcTRSLnafb);
								num12 = 11;
								goto IL_0072;
							case 3:
								try
								{
									enumerator = SYS_PreviewObjectData.ToList().GetEnumerator();
									int num6 = 9;
									while (true)
									{
										int num9;
										switch (num6)
										{
										default:
											if (num8 == 53)
											{
												goto case 29;
											}
											if (num8 == 1033)
											{
												goto IL_00f3;
											}
											goto IL_03f5;
										case 41:
											brush2 = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(eNUM_Color);
											num6 = 2;
											continue;
										case 6:
											if (!flag)
											{
												num6 = 29;
												continue;
											}
											goto case 12;
										case 27:
											num7 = 1.0 / SYS_Viewport.Scale;
											num6 = 42;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
											{
												num6 = 32;
											}
											continue;
										case 1:
											LOKaIYtu9oM2nUFtser.nAHtBDbsEM(drawingContext, cSTR_DrawingText, eNUM_Color);
											num6 = 35;
											continue;
										case 43:
											cSTR_DrawingStructureElement_Rebar = (clsSYS_TYPE.cSTR_DrawingStructureElement_Rebar)current;
											num9 = 22;
											goto IL_00ef;
										case 7:
											brush4 = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(eNUM_Color, new decimal(WqYmSrtM3p1AKwt0bv0.SYS_Config_BrushOpacity));
											num6 = 19;
											continue;
										case 20:
											eNUM_LineType = current.line_type;
											num6 = 33;
											continue;
										case 15:
											LOKaIYtu9oM2nUFtser.odEtbW9ZFb(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingHatch.points), brush3, pen);
											num6 = 10;
											continue;
										case 29:
											eNUM_Color = kcs_common.clsSYS_TYPE.ENUM_Color.Magenta;
											num9 = 41;
											goto IL_00ef;
										case 19:
											LOKaIYtu9oM2nUFtser.odEtbW9ZFb(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingPolygon.points), brush4, pen);
											num6 = 22;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
											{
												num6 = 36;
											}
											continue;
										case 2:
											flag2 = !SYS_Viewport.isWith_Thickness;
											num9 = 32;
											goto IL_00ef;
										case 24:
											cSTR_DrawingHatch = (clsSYS_TYPE.cSTR_DrawingHatch)current;
											num6 = 5;
											continue;
										case 33:
											flag = current.line_type == kcs_common.clsSYS_TYPE.ENUM_LineType.byLayer;
											num6 = 6;
											continue;
										case 23:
											goto IL_03e1;
										case 25:
											goto IL_03f5;
										case 13:
											switch (type)
											{
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Hatch:
												break;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Polygon:
												goto IL_03e1;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Text:
												goto IL_03f5;
											default:
												goto IL_044d;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.ARC:
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Rectangule:
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.BlockATT:
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Block:
												goto IL_0482;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Circle:
												goto IL_05bd;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Line:
												goto IL_0645;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Polyline:
												goto IL_06b4;
											}
											goto case 24;
										case 21:
											type = current.type;
											num6 = 13;
											continue;
										case 9:
										case 10:
										case 11:
										case 18:
										case 28:
										case 35:
										case 36:
										case 38:
										case 40:
										case 45:
											goto IL_0482;
										case 14:
											num7 = XhJNSGtj1TtWp9LaZ7d.Tydtyb1HLF(current.layer) * (double)num3;
											num6 = 20;
											continue;
										case 5:
											brush3 = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(eNUM_Color, new decimal(WqYmSrtM3p1AKwt0bv0.SYS_Config_BrushOpacity));
											num6 = 15;
											continue;
										case 12:
											eNUM_LineType = XhJNSGtj1TtWp9LaZ7d.e1lt7qUWGI(current.layer);
											num9 = 53;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
											{
												num9 = 0;
											}
											goto IL_00ef;
										case 22:
											LOKaIYtu9oM2nUFtser.ykRtK06Fpp(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingStructureElement_Rebar.points), pen);
											num6 = 28;
											continue;
										case 30:
											current = enumerator.Current;
											num6 = 14;
											continue;
										case 26:
											if (!flag3)
											{
												num6 = 45;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
												{
													num6 = 3;
												}
												continue;
											}
											goto case 30;
										case 17:
											goto IL_05bd;
										case 39:
											LOKaIYtu9oM2nUFtser.ykRtK06Fpp(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingPolyline.points), pen);
											num6 = 11;
											continue;
										case 32:
											if (!flag2)
											{
												num6 = 8;
												continue;
											}
											goto case 27;
										case 4:
											MMkTCWTRzMkFfI0dZitX.DwUTAOlWLtI(drawingContext, pen, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingLine.start_point), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingLine.end_point), MMkTCWTRzMkFfI0dZitX.sL2TYAPrH2f);
											num6 = 40;
											continue;
										case 31:
										case 37:
											if (type != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Rebar_Type1)
											{
												num6 = 38;
												continue;
											}
											goto case 43;
										case 0:
											goto IL_0645;
										case 8:
										case 42:
											pen = XhJNSGtj1TtWp9LaZ7d.bMGt4tGouP(brush2, num7, eNUM_LineType, num3);
											num6 = 21;
											continue;
										case 16:
											brush = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(eNUM_Color, new decimal(WqYmSrtM3p1AKwt0bv0.SYS_Config_BrushOpacity));
											num6 = 47;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
											{
												num6 = 34;
											}
											continue;
										case 44:
											goto IL_06b4;
										case 34:
											DT8DS4TYT7kLEkQiQCkD.DwUTAOlWLtI(drawingContext, brush, pen, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingCircle.center_point), cSTR_DrawingCircle.radius, cSTR_DrawingCircle.radius, DT8DS4TYT7kLEkQiQCkD.hQDTYwhCBRy);
											num6 = 45;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
											{
												num6 = 44;
											}
											continue;
										case 3:
											break;
											IL_03f5:
											cSTR_DrawingText = (clsSYS_TYPE.cSTR_DrawingText)current;
											num6 = 22;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
											{
												num6 = 1;
											}
											continue;
											IL_00f3:
											num6 = num8;
											continue;
											IL_06b4:
											cSTR_DrawingPolyline = (clsSYS_TYPE.cSTR_DrawingPolyline)current;
											num9 = 39;
											goto IL_00ef;
											IL_0645:
											cSTR_DrawingLine = (clsSYS_TYPE.cSTR_DrawingLine)current;
											num6 = 4;
											continue;
											IL_05bd:
											cSTR_DrawingCircle = (clsSYS_TYPE.cSTR_DrawingCircle)current;
											num6 = 16;
											continue;
											IL_0482:
											flag3 = enumerator.MoveNext();
											num6 = 26;
											continue;
											IL_044d:
											num6 = 31;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
											{
												num6 = 14;
											}
											continue;
											IL_03e1:
											cSTR_DrawingPolygon = (clsSYS_TYPE.cSTR_DrawingPolygon)current;
											num6 = 7;
											continue;
											IL_00ef:
											num8 = num9;
											goto IL_00f3;
										}
										break;
									}
								}
								finally
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									int num10 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
									{
										num10 = 0;
									}
									while (true)
									{
										switch (num10)
										{
										default:
											if (num11 == 988)
											{
												num10 = num11;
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
							case 0:
								break;
							case 2:
								return;
								IL_0072:
								num5 = num12;
								continue;
							}
							mcuZIkTYo7TDdXqt9SVr.DwUTAOlWLtI(drawingContext, mcuZIkTYo7TDdXqt9SVr.OBqTYImfTsN);
							num5 = 2;
						}
					}
					finally
					{
						if (drawingContext != null)
						{
							int num13 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num13 = 0;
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
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(drawingContext, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num13 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
									{
										num13 = 2;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
					}
				case 0:
					return;
				case 3:
					num3 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(SYS_Viewport.DrawingScale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
					{
						num2 = 2;
					}
					break;
				case 2:
					drawingContext = gBQKsFTRl2hUq2pPNwH4.DwUTAOlWLtI(this, gBQKsFTRl2hUq2pPNwH4.IA8TRWdoBJ9);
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
					goto IL_0025;
				case 2:
					drawingContext = gBQKsFTRl2hUq2pPNwH4.DwUTAOlWLtI(this, gBQKsFTRl2hUq2pPNwH4.IA8TRWdoBJ9);
					num2 = 7;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
					return;
				case 1:
					break;
				}
				goto IL_0068;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0068;
				IL_0068:
				try
				{
					return;
				}
				finally
				{
					int num3;
					if (drawingContext == null)
					{
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 8;
						}
						goto IL_00a6;
					}
					goto IL_00ee;
					IL_00a6:
					while (true)
					{
						switch (num3)
						{
						default:
							if (num4 == 990)
							{
								goto IL_00a2;
							}
							break;
						case 1:
							goto end_IL_00a6;
						case 0:
							break;
						case 2:
							goto end_IL_00a6;
						}
						goto IL_00ee;
						IL_00a2:
						num3 = num4;
						continue;
						end_IL_00a6:
						break;
					}
					goto end_IL_006d;
					IL_00ee:
					cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(drawingContext, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
					num3 = 2;
					goto IL_00a6;
					end_IL_006d:;
				}
			}
		}
	}

	static KCS_PreviewVisual()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool MavmdVwend26ZqC1Lrwi()
	{
		return hkQONIweVhKFfqqyuerE == null;
	}

	internal static KCS_PreviewVisual Dq7KeZwe0g8Jlu6UJP4x()
	{
		return hkQONIweVhKFfqqyuerE;
	}
}
