using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Media;
using A5NQMUt5K5EtglnacD8;
using CYJNnyMJ6nK08TNYbtw;
using VUo4JOtVMX2Mfh7C5mO;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using llyMjCtCpokwQ2altkL;
using tM8L7pfGGtyQGV6LlaW;
using yro7GUtvli7Ixvvc2jB;

namespace kcs_drawingvisual;

public class KCS_DrawingVisual : DrawingVisual
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<clsSYS_TYPE.cSTR_DrawingObject, kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType> _0024I2_002D0;

		public static Func<clsSYS_TYPE.cSTR_DrawingObject, int> _0024I2_002D2;

		internal static _Closure_0024__ GM893QwgjioLPF1XjEAl;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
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

		static _Closure_0024__()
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
						case 0:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							goto end_IL_0010;
						case 1:
							_0024I = new _Closure_0024__();
							num3 = 2;
							continue;
						case 2:
							return;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num3 = 4;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
				num = 10;
			}
		}

		[SpecialName]
		internal kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType _Lambda_0024__2_002D0(clsSYS_TYPE.cSTR_DrawingObject x)
		{
			int num = 2;
			kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType type = default;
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
						type = x.type;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 1:
						return type;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__2_002D2(clsSYS_TYPE.cSTR_DrawingObject x)
		{
			int num = 1;
			int order_id = default;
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
						return order_id;
					case 1:
						order_id = x.order_id;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num2 = 5;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		internal static bool wXEif3wg56CK4YOQttlL()
		{
			return GM893QwgjioLPF1XjEAl == null;
		}

		internal static _Closure_0024__ C077CCwgHupcvKxK34aE()
		{
			return GM893QwgjioLPF1XjEAl;
		}
	}

	private KCS_Viewport2D SYS_Viewport;

	internal static KCS_DrawingVisual MRtPmmweCwhLCdImemwU;

	public KCS_DrawingVisual(KCS_Viewport2D _Viewport)
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 3;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
		{
			num = 0;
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
				SYS_Viewport = _Viewport;
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
				{
					num = 5;
				}
				break;
			case 1:
				return;
			}
		}
	}

	public void Draw(List<clsSYS_TYPE.cSTR_DrawingObject> SYS_ViewportObjectData)
	{
		int num = 1;
		decimal drawingScale = default;
		int num5 = default;
		List<clsSYS_TYPE.cSTR_DrawingObject> source = default;
		DrawingContext drawingContext = default;
		List<clsSYS_TYPE.cSTR_DrawingObject>.Enumerator enumerator = default;
		int num16 = default;
		Pen pen = default;
		clsSYS_TYPE.cSTR_DrawingLeader cSTR_DrawingLeader = default;
		Brush brush4 = default;
		clsSYS_TYPE.cSTR_DrawingCircle cSTR_DrawingCircle = default;
		double value2 = default;
		bool flag12 = default;
		clsSYS_TYPE.cSTR_DrawingLine cSTR_DrawingLine = default;
		clsSYS_TYPE.cSTR_DrawingObject current = default;
		double num17 = default;
		Brush brush = default;
		clsSYS_TYPE.cSTR_DrawingPolygon cSTR_DrawingPolygon = default;
		double value = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_Stirrup_Round cSTR_DrawingStructureElement_Stirrup_Round = default;
		clsSYS_TYPE.cSTR_DrawingText cSTR_DrawingText = default;
		kcs_common.clsSYS_TYPE.ENUM_LineType eNUM_LineType = default;
		double value3 = default;
		bool flag6 = default;
		bool flag11 = default;
		bool flag13 = default;
		clsSYS_TYPE.cSTR_DrawingHatch cSTR_DrawingHatch = default;
		bool flag5 = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_Rebar cSTR_DrawingStructureElement_Rebar = default;
		bool flag7 = default;
		Brush brush2 = default;
		List<List<kcs_common.clsSYS_TYPE.cSTR_Point>>.Enumerator enumerator2 = default;
		int num12 = default;
		List<List<Point>> list2 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Point> current2 = default;
		bool flag4 = default;
		int num15 = default;
		bool flag2 = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_RebarNode cSTR_DrawingStructureElement_RebarNode = default;
		kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType type = default;
		bool flag17 = default;
		bool flag15 = default;
		bool flag10 = default;
		Brush brush3 = default;
		bool flag18 = default;
		clsSYS_TYPE.cSTR_DrawingPolyline cSTR_DrawingPolyline = default;
		bool flag14 = default;
		bool flag16 = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_Stirrup_C cSTR_DrawingStructureElement_Stirrup_C = default;
		List<List<Point>> list3 = default;
		bool flag8 = default;
		List<List<kcs_common.clsSYS_TYPE.cSTR_Point>>.Enumerator enumerator3 = default;
		int num20 = default;
		bool flag9 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Point> current3 = default;
		int num22 = default;
		bool flag = default;
		bool flag3 = default;
		int num24 = default;
		int num26 = default;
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
				case 1:
					drawingScale = SYS_Viewport.DrawingScale;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
					{
						num2 = 0;
					}
					break;
				case 3:
					return;
				case 2:
					try
					{
						double num3 = XhJNSGtj1TtWp9LaZ7d.k45t1ImQWs(this);
						int num4 = 4;
						while (true)
						{
							switch (num4)
							{
							case 1:
								return;
							default:
								switch (num5)
								{
								default:
									return;
								case 992:
									break;
								case 12:
									source = SYS_ViewportObjectData.Where([SpecialName] (clsSYS_TYPE.cSTR_DrawingObject obj) =>
									{
										int num27 = 1;
										bool flag19 = default;
										bool result = default;
										while (true)
										{
											int num28 = num27;
											while (true)
											{
												int num29 = num28;
												while (true)
												{
													switch (num29)
													{
													default:
														if (num28 != 12)
														{
															if (num28 == 993)
															{
																goto end_IL_0014;
															}
															goto case 2;
														}
														if (flag19)
														{
															num29 = 6;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
															{
																num29 = 0;
															}
															continue;
														}
														goto case 5;
													case 1:
														break;
													case 0:
														result = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(((clsSYS_TYPE.cSTR_DrawingLine)obj).Get_Line().Get_L(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) * SYS_Viewport.Scale >= 3.0;
														num29 = 2;
														continue;
													case 2:
													case 3:
													case 4:
														return result;
													case 5:
														result = true;
														num29 = 4;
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
											flag19 = obj is clsSYS_TYPE.cSTR_DrawingLine;
											num27 = 12;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
											{
												num27 = 10;
											}
										}
									}).ToList();
									num4 = 3;
									continue;
								}
								goto IL_008b;
							case 4:
								JcMasuTRPCtOsSvUdMlV.DwUTAOlWLtI(drawingContext, SYS_Viewport.GetTransform(), JcMasuTRPCtOsSvUdMlV.uxcTRSLnafb);
								num4 = 2;
								continue;
							case 0:
								break;
							case 3:
								try
								{
									enumerator = source.OrderBy((_Closure_0024__._0024I2_002D2 == null) ? (_Closure_0024__._0024I2_002D2 = [SpecialName] (clsSYS_TYPE.cSTR_DrawingObject x) =>
									{
										int num27 = 1;
										int order_id = default;
										while (true)
										{
											int num28 = num27;
											while (true)
											{
												switch (num28)
												{
												default:
													if (num27 == 990)
													{
														goto end_IL_0014;
													}
													goto case 0;
												case 0:
												case 2:
													return order_id;
												case 1:
													order_id = x.order_id;
													num28 = 0;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
													{
														num28 = 5;
													}
													break;
												}
												continue;
												end_IL_0014:
												break;
											}
										}
									}) : _Closure_0024__._0024I2_002D2).ToList().GetEnumerator();
									int num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
									{
										num6 = 4;
									}
									while (true)
									{
										int num10;
										int num7;
										int num9;
										int num8;
										switch (num6)
										{
										default:
											if (num16 != 125)
											{
												if (num16 == 1105)
												{
													goto IL_01a8;
												}
												goto case 48;
											}
											goto IL_0ba7;
										case 19:
											cXJAbvtpvvtRCKtj8Gt.rTnttuhv2k(drawingContext, pen, cSTR_DrawingLeader.points, cSTR_DrawingLeader.dim_scale, cSTR_DrawingLeader.leader_head_type);
											num6 = 38;
											continue;
										case 79:
											brush4 = XhJNSGtj1TtWp9LaZ7d.S9vt30Ya7n(cSTR_DrawingCircle.fill_brush_byInput, new decimal(value2));
											num6 = 80;
											continue;
										case 97:
											flag12 = cSTR_DrawingCircle.opacity > 0.0;
											num6 = 111;
											continue;
										case 80:
											DT8DS4TYT7kLEkQiQCkD.DwUTAOlWLtI(drawingContext, brush4, pen, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingCircle.center_point), cSTR_DrawingCircle.radius, cSTR_DrawingCircle.radius, DT8DS4TYT7kLEkQiQCkD.hQDTYwhCBRy);
											num6 = 43;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
											{
												num6 = 92;
											}
											continue;
										case 4:
											cSTR_DrawingLine = (clsSYS_TYPE.cSTR_DrawingLine)current;
											num6 = 67;
											continue;
										case 8:
											num17 = XhJNSGtj1TtWp9LaZ7d.Tydtyb1HLF(current.layer) * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(drawingScale, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
											num6 = 77;
											continue;
										case 100:
											brush = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(cSTR_DrawingPolygon.fill_brush, new decimal(value));
											num10 = 53;
											goto IL_01a4;
										case 68:
											cXJAbvtpvvtRCKtj8Gt.SthtEkM1Mo(drawingContext, cSTR_DrawingStructureElement_Stirrup_Round.start_point, cSTR_DrawingStructureElement_Stirrup_Round.end_point, cSTR_DrawingStructureElement_Stirrup_Round.info, pen, _0020: true);
											num6 = 87;
											continue;
										case 86:
											LOKaIYtu9oM2nUFtser.nAHtBDbsEM(drawingContext, cSTR_DrawingText, cSTR_DrawingText.stroke_color);
											num6 = 5;
											continue;
										case 81:
											goto IL_0582;
										case 54:
											pen = XhJNSGtj1TtWp9LaZ7d.bMGt4tGouP(XhJNSGtj1TtWp9LaZ7d.S9vt30Ya7n(current.stroke_color_byInput), num17, eNUM_LineType, PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(drawingScale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n));
											num6 = 43;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
											{
												num6 = 75;
											}
											continue;
										case 58:
											value = WqYmSrtM3p1AKwt0bv0.SYS_Config_BrushOpacity;
											num6 = 103;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
											{
												num6 = 106;
											}
											continue;
										case 115:
											eNUM_LineType = XhJNSGtj1TtWp9LaZ7d.e1lt7qUWGI(current.layer);
											num6 = 73;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
											{
												num6 = 45;
											}
											continue;
										case 40:
											value3 = WqYmSrtM3p1AKwt0bv0.SYS_Config_BrushOpacity;
											num6 = 16;
											continue;
										case 98:
											if (flag6)
											{
												num6 = 114;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
												{
													num6 = 34;
												}
												continue;
											}
											goto case 20;
										case 53:
											flag11 = cSTR_DrawingPolygon.fill_brush == kcs_common.clsSYS_TYPE.ENUM_Color.byInput;
											num6 = 95;
											continue;
										case 12:
										case 77:
											flag13 = !SYS_Viewport.isWith_Thickness;
											num6 = 17;
											continue;
										case 78:
											value3 = cSTR_DrawingHatch.opacity;
											num6 = 15;
											continue;
										case 85:
											if (flag5)
											{
												num6 = 54;
												continue;
											}
											goto case 44;
										case 93:
											if (cSTR_DrawingPolygon.inner_loops == null)
											{
												num6 = 109;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
												{
													num6 = 54;
												}
												continue;
											}
											goto case 113;
										case 84:
											cXJAbvtpvvtRCKtj8Gt.v57tnSE47U(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingStructureElement_Rebar.points), cSTR_DrawingStructureElement_Rebar.isWith_RoundCorner, cSTR_DrawingStructureElement_Rebar.info, pen);
											num6 = 117;
											continue;
										case 21:
											num7 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(cSTR_DrawingText.text_string, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
											break;
										case 64:
											if (flag7)
											{
												num6 = 55;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
												{
													num6 = 35;
												}
												continue;
											}
											goto case 26;
										case 45:
											brush2 = XhJNSGtj1TtWp9LaZ7d.EjXtrMe2Sp(current.layer);
											num6 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
											{
												num6 = 66;
											}
											continue;
										case 33:
											try
											{
												enumerator2 = cSTR_DrawingPolygon.inner_loops.GetEnumerator();
												int num11 = 4;
												while (true)
												{
													switch (num11)
													{
													case 3:
														break;
													default:
														if (num12 != 13)
														{
															if (num12 == 993)
															{
																goto IL_0828;
															}
															goto case 1;
														}
														LOKaIYtu9oM2nUFtser.Ywpt277SVw(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingPolygon.points), list2, brush, pen);
														num11 = 2;
														continue;
													case 5:
													{
														list2.Add(aYLfVRfQyn6PteZlIWh.TPcflr8JVA(current2));
														int num13 = 3;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
														{
															num13 = 13;
														}
														num12 = num13;
														goto IL_0828;
													}
													case 0:
														if (!flag4)
														{
															num11 = 5;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
															{
																num11 = 3;
															}
															continue;
														}
														goto case 1;
													case 1:
														current2 = enumerator2.Current;
														num11 = 5;
														continue;
													case 2:
													case 4:
														{
															flag4 = enumerator2.MoveNext();
															num11 = 13;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
															{
																num11 = 0;
															}
															continue;
														}
														IL_0828:
														num11 = num12;
														continue;
													}
													break;
												}
											}
											finally
											{
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												int num14 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
												{
													num14 = 0;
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
											goto IL_0ba7;
										case 106:
											flag2 = cSTR_DrawingPolygon.opacity > 0.0;
											num6 = 61;
											continue;
										case 82:
											cSTR_DrawingStructureElement_RebarNode = (clsSYS_TYPE.cSTR_DrawingStructureElement_RebarNode)current;
											num10 = 90;
											goto IL_01a4;
										case 108:
											switch (type)
											{
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Line:
												break;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Polygon:
												goto IL_0582;
											default:
												goto IL_0a0e;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Circle:
												goto IL_0a29;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Text:
												goto IL_0a53;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.ARC:
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Rectangule:
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.BlockATT:
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Block:
												goto IL_0ba7;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Polyline:
												goto IL_0c04;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Hatch:
												goto IL_0e9f;
											}
											goto case 4;
										case 17:
											if (!flag13)
											{
												num6 = 39;
												continue;
											}
											goto case 116;
										case 27:
											goto IL_0a29;
										case 20:
											if (cSTR_DrawingHatch.inner_loops == null)
											{
												num6 = 72;
												continue;
											}
											goto case 7;
										case 74:
											goto IL_0a53;
										case 113:
											num9 = ((cSTR_DrawingPolygon.inner_loops.Count > 0) ? 1 : 0);
											goto IL_1599;
										case 28:
										case 32:
											switch (type)
											{
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.BreakLine:
												goto IL_0ba7;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Leader:
												goto IL_0c37;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Stirrup_C:
												goto IL_131b;
											case kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Stirrup_Round:
												goto IL_147a;
											}
											num10 = 3;
											goto IL_01a4;
										case 44:
											pen = XhJNSGtj1TtWp9LaZ7d.bMGt4tGouP(XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(current.stroke_color), num17, eNUM_LineType, PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(drawingScale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n));
											num6 = 30;
											continue;
										case 18:
											if (!flag17)
											{
												num6 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
												{
													num6 = 109;
												}
												continue;
											}
											goto case 37;
										case 56:
											if (flag15)
											{
												num6 = 115;
												continue;
											}
											goto case 45;
										case 7:
											num8 = ((cSTR_DrawingHatch.inner_loops.Count > 0) ? 1 : 0);
											goto IL_15a6;
										case 2:
										case 3:
										case 5:
										case 10:
										case 29:
										case 35:
										case 38:
										case 42:
										case 43:
										case 50:
										case 70:
										case 83:
										case 87:
										case 88:
										case 89:
										case 110:
										case 112:
										case 117:
											goto IL_0ba7;
										case 11:
											flag10 = current.stroke_color != kcs_common.clsSYS_TYPE.ENUM_Color.None;
											num6 = 63;
											continue;
										case 102:
											goto IL_0c04;
										case 34:
											brush3 = XhJNSGtj1TtWp9LaZ7d.S9vt30Ya7n(cSTR_DrawingHatch.fill_brush_byInput, new decimal(value3));
											num6 = 20;
											continue;
										case 99:
											goto IL_0c37;
										case 36:
											if (flag18)
											{
												num6 = 83;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
												{
													num6 = 51;
												}
												continue;
											}
											goto case 86;
										case 52:
										case 104:
											flag18 = cSTR_DrawingText.stroke_color == kcs_common.clsSYS_TYPE.ENUM_Color.None;
											num6 = 36;
											continue;
										case 6:
											LOKaIYtu9oM2nUFtser.ykRtK06Fpp(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingPolyline.points), pen, cSTR_DrawingPolyline.is_closed);
											num6 = 112;
											continue;
										case 1:
											if (!flag14)
											{
												num6 = 12;
												continue;
											}
											goto case 8;
										case 14:
											if (!flag16)
											{
												num6 = 118;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
												{
													num6 = 52;
												}
												continue;
											}
											goto IL_0ba7;
										case 60:
											cXJAbvtpvvtRCKtj8Gt.jfQtcbiRVh(drawingContext, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingStructureElement_Stirrup_C.start_point.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingStructureElement_Stirrup_C.start_point.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingStructureElement_Stirrup_C.end_point.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_DrawingStructureElement_Stirrup_C.end_point.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), pen);
											num6 = 70;
											continue;
										case 26:
											LOKaIYtu9oM2nUFtser.odEtbW9ZFb(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingPolygon.points), brush, pen);
											num10 = 125;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
											{
												num10 = 54;
											}
											goto IL_01a4;
										case 13:
											flag15 = current.line_type == kcs_common.clsSYS_TYPE.ENUM_LineType.byLayer;
											num6 = 56;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
											{
												num6 = 38;
											}
											continue;
										case 37:
											list3 = new List<List<Point>>();
											num10 = 101;
											goto IL_01a4;
										case 90:
											cXJAbvtpvvtRCKtj8Gt.cejtDveh30(drawingContext, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingStructureElement_RebarNode.insertPoint), cSTR_DrawingStructureElement_RebarNode.stroke_color, checked((int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(cSTR_DrawingStructureElement_RebarNode.scale, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g)), pen);
											num6 = 15;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
											{
												num6 = 89;
											}
											continue;
										case 67:
											MMkTCWTRzMkFfI0dZitX.DwUTAOlWLtI(drawingContext, pen, aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingLine.start_point), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(cSTR_DrawingLine.end_point), MMkTCWTRzMkFfI0dZitX.sL2TYAPrH2f);
											num6 = 99;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
											{
												num6 = 50;
											}
											continue;
										case 59:
											flag14 = current.line_thickness == kcs_common.clsSYS_TYPE.ENUM_LineThickness.byLayer;
											num6 = 14;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
											{
												num6 = 1;
											}
											continue;
										case 96:
											goto IL_0e9f;
										case 23:
										case 39:
											eNUM_LineType = current.line_type;
											num6 = 13;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
											{
												num6 = 119;
											}
											continue;
										case 24:
											brush4 = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(cSTR_DrawingCircle.fill_brush, new decimal(value2));
											num6 = 65;
											continue;
										case 107:
											num17 = XhJNSGtj1TtWp9LaZ7d.rd9tiESvee(current.line_thickness) * OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(drawingScale, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC);
											num6 = 59;
											continue;
										case 66:
											pen = XhJNSGtj1TtWp9LaZ7d.bMGt4tGouP(brush2, num17, eNUM_LineType, PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(drawingScale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n));
											num6 = 102;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
											{
												num6 = 11;
											}
											continue;
										case 16:
											flag8 = cSTR_DrawingHatch.opacity > 0.0;
											num6 = 103;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
											{
												num6 = 89;
											}
											continue;
										case 51:
											LOKaIYtu9oM2nUFtser.nAHtBDbsEM(drawingContext, cSTR_DrawingText);
											num6 = 29;
											continue;
										case 47:
											current = enumerator.Current;
											num6 = 69;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
											{
												num6 = 107;
											}
											continue;
										case 30:
										case 75:
											type = current.type;
											num6 = 41;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
											{
												num6 = 44;
											}
											continue;
										case 73:
											value2 = cSTR_DrawingCircle.opacity;
											num6 = 24;
											continue;
										case 92:
											if (cSTR_DrawingText.text_string == null)
											{
												num6 = 98;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
												{
													num6 = 76;
												}
												continue;
											}
											goto case 21;
										case 116:
											num17 = 1.0 / SYS_Viewport.Scale;
											num6 = 23;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
											{
												num6 = 24;
											}
											continue;
										case 111:
											if (flag12)
											{
												num6 = 73;
												continue;
											}
											goto case 24;
										case 95:
											if (flag11)
											{
												num6 = 69;
												continue;
											}
											goto case 93;
										case 55:
											list2 = new List<List<Point>>();
											num6 = 33;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
											{
												num6 = 89;
											}
											continue;
										case 63:
											if (flag10)
											{
												num6 = 94;
												continue;
											}
											goto case 30;
										case 101:
											try
											{
												enumerator3 = cSTR_DrawingHatch.inner_loops.GetEnumerator();
												int num18 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
												{
													num18 = 2;
												}
												while (true)
												{
													int num19;
													switch (num18)
													{
													case 4:
														break;
													default:
														if (num20 != 13)
														{
															if (num20 == 993)
															{
																goto IL_1189;
															}
															goto case 1;
														}
														LOKaIYtu9oM2nUFtser.Ywpt277SVw(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingHatch.points), list3, brush3, pen);
														num19 = 3;
														goto IL_1185;
													case 1:
														if (!flag9)
														{
															num18 = 4;
															continue;
														}
														goto case 0;
													case 5:
														list3.Add(aYLfVRfQyn6PteZlIWh.TPcflr8JVA(current3));
														num19 = 13;
														goto IL_1185;
													case 0:
														current3 = enumerator3.Current;
														num19 = 5;
														goto IL_1185;
													case 2:
													case 3:
														{
															flag9 = enumerator3.MoveNext();
															num18 = 7;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
															{
																num18 = 1;
															}
															continue;
														}
														IL_1185:
														num20 = num19;
														goto IL_1189;
														IL_1189:
														num18 = num20;
														continue;
													}
													break;
												}
											}
											finally
											{
												((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
												int num21 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
												{
													num21 = 0;
												}
												while (true)
												{
													switch (num21)
													{
													default:
														if (num22 == 988)
														{
															num21 = num22;
															continue;
														}
														break;
													case 0:
														break;
													}
													break;
												}
											}
											goto IL_0ba7;
										case 48:
										case 62:
											if (type != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Rebar_Type1)
											{
												num6 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
												{
													num6 = 88;
												}
												continue;
											}
											goto case 91;
										case 114:
											goto IL_131b;
										case 0:
										case 9:
											LOKaIYtu9oM2nUFtser.odEtbW9ZFb(drawingContext, aYLfVRfQyn6PteZlIWh.TPcflr8JVA(cSTR_DrawingHatch.points), brush3, pen);
											num6 = 35;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
											{
												num6 = 47;
											}
											continue;
										case 103:
											if (flag8)
											{
												num6 = 48;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
												{
													num6 = 78;
												}
												continue;
											}
											goto case 15;
										case 41:
											if (type <= kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Stirrup_C)
											{
												num6 = 108;
												continue;
											}
											goto case 57;
										case 69:
											brush = XhJNSGtj1TtWp9LaZ7d.S9vt30Ya7n(cSTR_DrawingPolygon.fill_brush_byInput, new decimal(value));
											num6 = 93;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
											{
												num6 = 42;
											}
											continue;
										case 31:
											flag6 = cSTR_DrawingHatch.fill_brush == kcs_common.clsSYS_TYPE.ENUM_Color.byInput;
											num6 = 95;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
											{
												num6 = 98;
											}
											continue;
										case 94:
											flag5 = current.stroke_color == kcs_common.clsSYS_TYPE.ENUM_Color.byInput;
											num6 = 85;
											continue;
										case 15:
											brush3 = XhJNSGtj1TtWp9LaZ7d.YXGtkRsRkm(cSTR_DrawingHatch.fill_brush, new decimal(value3));
											num6 = 31;
											continue;
										case 91:
											cSTR_DrawingStructureElement_Rebar = (clsSYS_TYPE.cSTR_DrawingStructureElement_Rebar)current;
											num6 = 103;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
											{
												num6 = 84;
											}
											continue;
										case 105:
											goto IL_147a;
										case 22:
											value2 = WqYmSrtM3p1AKwt0bv0.SYS_Config_BrushOpacity;
											num6 = 106;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
											{
												num6 = 97;
											}
											continue;
										case 65:
											flag = cSTR_DrawingCircle.fill_brush == kcs_common.clsSYS_TYPE.ENUM_Color.byInput;
											num6 = 49;
											continue;
										case 25:
											if (!flag3)
											{
												num6 = 71;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
												{
													num6 = 125;
												}
												continue;
											}
											goto case 47;
										case 57:
											if (type != kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType.Rebar_Node)
											{
												num6 = 30;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
												{
													num6 = 62;
												}
												continue;
											}
											goto case 82;
										case 61:
											if (flag2)
											{
												num6 = 46;
												continue;
											}
											goto case 100;
										case 46:
											value = cSTR_DrawingPolygon.opacity;
											num6 = 100;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
											{
												num6 = 84;
											}
											continue;
										case 49:
											if (flag)
											{
												num10 = 79;
												goto IL_01a4;
											}
											goto case 80;
										case 109:
											num9 = 0;
											goto IL_1599;
										case 72:
											num8 = 0;
											goto IL_15a6;
										case 76:
											num7 = 1;
											break;
										case 71:
											goto end_IL_01ac;
											IL_0a0e:
											num6 = 28;
											continue;
											IL_01a4:
											num16 = num10;
											goto IL_01a8;
											IL_01a8:
											num6 = num16;
											continue;
											IL_1599:
											flag7 = (byte)num9 != 0;
											num6 = 64;
											continue;
											IL_15a6:
											flag17 = (byte)num8 != 0;
											num6 = 18;
											continue;
											IL_147a:
											cSTR_DrawingStructureElement_Stirrup_Round = (clsSYS_TYPE.cSTR_DrawingStructureElement_Stirrup_Round)current;
											num6 = 68;
											continue;
											IL_131b:
											cSTR_DrawingStructureElement_Stirrup_C = (clsSYS_TYPE.cSTR_DrawingStructureElement_Stirrup_C)current;
											num6 = 60;
											continue;
											IL_0c37:
											cSTR_DrawingLeader = (clsSYS_TYPE.cSTR_DrawingLeader)current;
											num6 = 19;
											continue;
											IL_0ba7:
											flag3 = enumerator.MoveNext();
											num6 = 25;
											continue;
											IL_0582:
											cSTR_DrawingPolygon = (clsSYS_TYPE.cSTR_DrawingPolygon)current;
											num6 = 58;
											continue;
											IL_0e9f:
											cSTR_DrawingHatch = (clsSYS_TYPE.cSTR_DrawingHatch)current;
											num6 = 40;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
											{
												num6 = 26;
											}
											continue;
											IL_0c04:
											cSTR_DrawingPolyline = (clsSYS_TYPE.cSTR_DrawingPolyline)current;
											num6 = 6;
											continue;
											IL_0a53:
											cSTR_DrawingText = (clsSYS_TYPE.cSTR_DrawingText)current;
											num6 = 92;
											continue;
											IL_0a29:
											cSTR_DrawingCircle = (clsSYS_TYPE.cSTR_DrawingCircle)current;
											num6 = 22;
											continue;
										}
										flag16 = (byte)num7 != 0;
										num6 = 14;
										continue;
										end_IL_01ac:
										break;
									}
								}
								finally
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									int num23 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
									{
										num23 = 6;
									}
									while (true)
									{
										switch (num23)
										{
										default:
											if (num24 == 988)
											{
												num23 = num24;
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
								{
									List<kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType> list = SYS_ViewportObjectData.Select([SpecialName] (clsSYS_TYPE.cSTR_DrawingObject x) =>
									{
										int num27 = 2;
										kcs_common.clsSYS_TYPE.ENUM_DrawingObjectType type2 = default;
										while (true)
										{
											int num28 = num27;
											while (true)
											{
												switch (num28)
												{
												default:
													if (num27 == 990)
													{
														break;
													}
													goto case 2;
												case 2:
													type2 = x.type;
													num28 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
													{
														num28 = 0;
													}
													continue;
												case 0:
												case 1:
													return type2;
												}
												break;
											}
										}
									}).Distinct().ToList();
									num5 = 12;
									goto IL_008b;
								}
								IL_008b:
								num4 = num5;
								continue;
							}
							mcuZIkTYo7TDdXqt9SVr.DwUTAOlWLtI(drawingContext, mcuZIkTYo7TDdXqt9SVr.OBqTYImfTsN);
							num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
							{
								num4 = 12;
							}
						}
					}
					finally
					{
						if (drawingContext != null)
						{
							int num25 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num25 = 1;
							}
							while (true)
							{
								switch (num25)
								{
								default:
									if (num26 == 989)
									{
										num25 = num26;
										continue;
									}
									break;
								case 1:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(drawingContext, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num25 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
									{
										num25 = 1;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
					}
				case 0:
					drawingContext = gBQKsFTRl2hUq2pPNwH4.DwUTAOlWLtI(this, gBQKsFTRl2hUq2pPNwH4.IA8TRWdoBJ9);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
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

	static KCS_DrawingVisual()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool WpZGUOweBOLlSTXXRCQR()
	{
		return MRtPmmweCwhLCdImemwU == null;
	}

	internal static KCS_DrawingVisual I7CvgiwebiBPWcE17I0E()
	{
		return MRtPmmweCwhLCdImemwU;
	}
}
