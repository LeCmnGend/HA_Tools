using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vStart_Page : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_17_ShowEventNotification : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_imageSource;

		internal string _0024VB_0024Local_targetUrl;

		internal vStart_Page _0024VB_0024Me;

		internal Uri _0024VB_0024ResumableLocal_imageUri_00240;

		internal Uri _0024VB_0024ResumableLocal_displayUri_00241;

		internal string _0024VB_0024ResumableLocal_imageFileName_00242;

		internal char[] _0024S3;

		internal int _0024S4;

		internal char _0024VB_0024ResumableLocal_invalidCharacter_00245;

		internal string _0024VB_0024ResumableLocal_cachedImagePath_00246;

		internal byte[] _0024VB_0024ResumableLocal_imageData_00247;

		internal string _0024VB_0024ResumableLocal_temporaryPath_00248;

		internal Exception _0024VB_0024ResumableLocal_ex_00249;

		internal BitmapImage _0024VB_0024ResumableLocal_bitmap_002410;

		internal Exception _0024VB_0024ResumableLocal_ex_002411;

		internal TaskAwaiter<byte[]> _0024A0;

		internal static VB_0024StateMachine_17_ShowEventNotification hmI491wBl0np7RCRr7wc;

		public VB_0024StateMachine_17_ShowEventNotification()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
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

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = 3;
			int num4 = default;
			int num6 = default;
			bool flag3 = default;
			bool flag4 = default;
			bool flag2 = default;
			int num17 = default;
			TaskAwaiter<byte[]> awaiter = default;
			bool flag6 = default;
			bool flag5 = default;
			bool flag8 = default;
			bool flag7 = default;
			int num19 = default;
			bool flag = default;
			int num11 = default;
			int num13 = default;
			int num22 = default;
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
							case 991:
								break;
							default:
								goto end_IL_0010;
							case 10:
								goto IL_1219;
							}
							break;
						case 0:
							return;
						case 3:
							num4 = _0024State;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							goto end_IL_0010;
						case 2:
							{
								try
								{
									int num5;
									if (num4 != -3)
									{
										num5 = 12;
										goto IL_00ae;
									}
									goto IL_1046;
									IL_1046:
									num5 = 16;
									goto IL_00ae;
									IL_00ae:
									while (true)
									{
										int num8;
										int num9;
										int num7;
										switch (num5)
										{
										default:
											if (num6 != 41)
											{
												if (num6 == 1021)
												{
													goto IL_00aa;
												}
												goto case 8;
											}
											LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(_0024VB_0024Me.EventNotificationPopup, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
											num5 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
											{
												num5 = 41;
											}
											continue;
										case 32:
											if (!oFWnPRTEQhivt5xcFt2w.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, oFWnPRTEQhivt5xcFt2w.E3cTEGJqVGX))
											{
												num5 = 24;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
												{
													num5 = 8;
												}
												continue;
											}
											goto case 20;
										case 17:
											throw new ArgumentException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE1D498 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EB8D71 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb));
										case 10:
											if (!oFWnPRTEQhivt5xcFt2w.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, oFWnPRTEQhivt5xcFt2w.E3cTEGJqVGX))
											{
												num5 = 27;
												continue;
											}
											goto case 11;
										case 29:
											throw new ArgumentException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111A4890 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5FF6C9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638));
										case 25:
											if (!flag3)
											{
												num8 = 21;
												goto IL_00a6;
											}
											goto case 3;
										case 14:
											if (!flag4)
											{
												num5 = 10;
												continue;
											}
											goto case 17;
										case 28:
											if (flag2)
											{
												num5 = 13;
												continue;
											}
											goto case 5;
										case 16:
											checked
											{
												try
												{
													int num15;
													if (num4 != -3)
													{
														num15 = 41;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
														{
															num15 = 19;
														}
														goto IL_02c3;
													}
													goto IL_056d;
													IL_02c3:
													while (true)
													{
														int num16;
														switch (num15)
														{
														case 7:
															return;
														case 40:
															return;
														default:
															if (num17 != 50)
															{
																if (num17 == 1030)
																{
																	goto IL_02bf;
																}
																goto case 33;
															}
															goto case 13;
														case 16:
															_0024S4++;
															num15 = 22;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
															{
																num15 = 20;
															}
															continue;
														case 31:
															_0024VB_0024ResumableLocal_invalidCharacter_00245 = _0024S3[_0024S4];
															num15 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
															{
																num15 = 32;
															}
															continue;
														case 11:
															awaiter = fBkMGJTDTPtubcFQahcs.DwUTAOlWLtI(eventImageHttpClient, _0024VB_0024ResumableLocal_imageUri_00240, fBkMGJTDTPtubcFQahcs.BhKTDwA0F1t).GetAwaiter();
															num15 = 10;
															continue;
														case 3:
														case 17:
															Dar63tTDoOVeTlWUn3kx.DwUTAOlWLtI(_0024VB_0024ResumableLocal_temporaryPath_00248, _0024VB_0024ResumableLocal_cachedImagePath_00246, Dar63tTDoOVeTlWUn3kx.jjPTDIZ0paN);
															num16 = 50;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
															{
																num16 = 32;
															}
															goto IL_02bb;
														case 27:
															Yjme4RTInFMImwasPMXS.DwUTAOlWLtI(_0024VB_0024ResumableLocal_temporaryPath_00248, Yjme4RTInFMImwasPMXS.A9STI0gwuAY);
															num15 = 13;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
															{
																num15 = 44;
															}
															continue;
														case 23:
															if (flag6)
															{
																num15 = 2;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
																{
																	num15 = 45;
																}
																continue;
															}
															_0024S3 = FmgadrTEPanh0XmRvS9O.DwUTAOlWLtI(FmgadrTEPanh0XmRvS9O.oQiTESZpIki);
															num15 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
															{
																num15 = 36;
															}
															continue;
														case 26:
															if (!flag5)
															{
																num15 = 29;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
																{
																	num15 = 29;
																}
																continue;
															}
															goto case 31;
														case 33:
															_0024VB_0024ResumableLocal_cachedImagePath_00246 = OWDLj6TEoC0aRlTJDjSj.DwUTAOlWLtI(_0024VB_0024Me.EventImageCacheFolder, _0024VB_0024ResumableLocal_imageFileName_00242, OWDLj6TEoC0aRlTJDjSj.qGJTEIBseYV);
															num16 = 41;
															goto IL_02bb;
														case 9:
														case 30:
															break;
														case 41:
															flag8 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_cachedImagePath_00246, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
															num15 = 18;
															continue;
														case 20:
															A0APdCTk7HHBbPjMirxC.DwUTAOlWLtI(_0024VB_0024ResumableLocal_temporaryPath_00248, _0024VB_0024ResumableLocal_imageData_00247, A0APdCTk7HHBbPjMirxC.TKqTkyhNIJl);
															num16 = 39;
															goto IL_02bb;
														case 18:
															if (flag8)
															{
																num15 = 45;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
																{
																	num15 = 11;
																}
																continue;
															}
															goto case 13;
														case 0:
															_0024S4 = 0;
															num15 = 37;
															continue;
														case 10:
															if (!awaiter.IsCompleted)
															{
																num15 = 24;
																continue;
															}
															goto case 8;
														case 32:
															_0024VB_0024ResumableLocal_imageFileName_00242 = xuxFtjTEzpn31MjGCWof.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageFileName_00242, _0024VB_0024ResumableLocal_invalidCharacter_00245, '_', xuxFtjTEzpn31MjGCWof.xo4TDASqJmk);
															num16 = 16;
															goto IL_02bb;
														case 24:
															num4 = (_0024State = 0);
															num15 = 25;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
															{
																num15 = 36;
															}
															continue;
														case 19:
														case 21:
															if (num4 != 0)
															{
																num16 = 34;
																goto IL_02bb;
															}
															goto case 5;
														case 8:
														case 36:
														{
															byte[] result = awaiter.GetResult();
															awaiter = default;
															_0024VB_0024ResumableLocal_imageData_00247 = result;
															num15 = 32;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
															{
																num15 = 42;
															}
															continue;
														}
														case 2:
															throw new InvalidOperationException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x871A25A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8));
														case 28:
															if (!flag7)
															{
																num16 = 3;
																goto IL_02bb;
															}
															goto case 27;
														case 1:
														case 34:
														case 35:
															_0024VB_0024ResumableLocal_imageFileName_00242 = yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(x1vfkWTElbLs5ohWCCQW.DwUTAOlWLtI(fV7dbyTEJibtJeTo6oFS.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, fV7dbyTEJibtJeTo6oFS.P4ITEFkb6gn), x1vfkWTElbLs5ohWCCQW.h9UTEWtjTdf), yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o);
															num15 = 4;
															continue;
														case 25:
															_0024A0 = awaiter;
															num15 = 6;
															continue;
														case 6:
														{
															ref AsyncVoidMethodBuilder reference = ref _0024Builder;
															VB_0024StateMachine_17_ShowEventNotification stateMachine = this;
															reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
															num15 = 40;
															continue;
														}
														case 29:
															c0deAGT51CIG1Ss2mObL.DwUTAOlWLtI(_0024VB_0024Me.EventImageCacheFolder, c0deAGT51CIG1Ss2mObL.wGJT5Z7CSBv);
															num15 = 33;
															continue;
														case 39:
															flag7 = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_cachedImagePath_00246, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
															num15 = 28;
															continue;
														case 14:
															_0024A0 = default;
															num15 = 8;
															continue;
														case 5:
														case 12:
															num4 = (_0024State = -1);
															num15 = 15;
															continue;
														case 4:
															flag6 = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageFileName_00242, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
															num15 = 23;
															continue;
														case 13:
															_0024VB_0024ResumableLocal_displayUri_00241 = new Uri(_0024VB_0024ResumableLocal_cachedImagePath_00246, UriKind.Absolute);
															num15 = 38;
															continue;
														case 42:
															_0024VB_0024ResumableLocal_temporaryPath_00248 = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(_0024VB_0024ResumableLocal_cachedImagePath_00246, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E904F1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
															num15 = 20;
															continue;
														case 22:
														case 37:
															flag5 = _0024S4 < _0024S3.Length;
															num15 = 26;
															continue;
														case 15:
															awaiter = _0024A0;
															num15 = 14;
															continue;
														case 38:
															goto end_IL_02c3;
															IL_02bf:
															num15 = num17;
															continue;
															IL_02bb:
															num17 = num16;
															goto IL_02bf;
														}
														goto IL_056d;
														continue;
														end_IL_02c3:
														break;
													}
													goto end_IL_0289;
													IL_056d:
													num4 = (_0024State = -1);
													num15 = 7;
													goto IL_02c3;
													end_IL_0289:;
												}
												catch (Exception ex3)
												{
													Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
													Exception ex4 = ex3;
													int num18 = 3;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
													{
														num18 = 1;
													}
													while (true)
													{
														switch (num18)
														{
														default:
															if (num19 != 11)
															{
																if (num19 == 991)
																{
																	goto IL_0949;
																}
																goto case 3;
															}
															_0024VB_0024Me.HideEventNotification();
															num18 = 2;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
															{
																num18 = 2;
															}
															continue;
														case 3:
															OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
															num18 = 1;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
															{
																num18 = 0;
															}
															continue;
														case 1:
														{
															_0024VB_0024ResumableLocal_ex_00249 = ex4;
															int num20 = 11;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
															{
																num20 = 1;
															}
															num19 = num20;
															goto IL_0949;
														}
														case 2:
															clsFunc.WPF_MsgBox_Thongbao(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FAF9B6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_00249, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5));
															num18 = 6;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
															{
																num18 = 3;
															}
															continue;
														case 0:
															break;
															IL_0949:
															num18 = num19;
															continue;
														}
														break;
													}
													goto end_IL_00ae;
												}
												goto case 5;
											}
										case 8:
										case 19:
											flag = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024Local_imageSource, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
											num5 = 16;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
											{
												num5 = 9;
											}
											continue;
										case 33:
											flag4 = !Bo81B3TEHn5au1e50vVM.DwUTAOlWLtI(_0024VB_0024Local_imageSource, UriKind.RelativeOrAbsolute, ref _0024VB_0024ResumableLocal_imageUri_00240, Bo81B3TEHn5au1e50vVM.okdTEN6NVw6);
											num5 = 14;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
											{
												num5 = 40;
											}
											continue;
										case 6:
											_0024VB_0024Me.eventNotificationUrl = _0024VB_0024Local_targetUrl;
											num5 = 15;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
											{
												num5 = 21;
											}
											continue;
										case 20:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeHttp, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
											{
												num5 = 18;
												continue;
											}
											goto case 31;
										case 12:
										case 30:
											if (num4 != 0)
											{
												goto case 8;
											}
											num5 = 15;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
											{
												num5 = 7;
											}
											continue;
										case 5:
											_0024VB_0024ResumableLocal_bitmap_002410 = new BitmapImage();
											num5 = 2;
											continue;
										case 22:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeHttps, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num8 = 4;
												goto IL_00a6;
											}
											goto case 27;
										case 2:
											try
											{
												weddDOTE2N34l1JyDjkS.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bitmap_002410, weddDOTE2N34l1JyDjkS.lRvTEKFu3dO);
												int num10 = 2;
												while (true)
												{
													switch (num10)
													{
													default:
														if (num11 != 10)
														{
															if (num11 != 990)
															{
																break;
															}
															goto IL_0c46;
														}
														Of6XWUTDhLmVYS7MJLAT.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bitmap_002410, _0024VB_0024ResumableLocal_displayUri_00241, Of6XWUTDhLmVYS7MJLAT.IpnTD9LXHd2);
														num10 = 7;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
														{
															num10 = 0;
														}
														continue;
													case 2:
														SiG9bjTEpJM1uFc0Blk4.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bitmap_002410, BitmapCacheOption.OnLoad, SiG9bjTEpJM1uFc0Blk4.w4ATEVQXviM);
														num11 = 10;
														goto IL_0c46;
													case 0:
														break;
													case 1:
														goto end_IL_0c4a;
														IL_0c46:
														num10 = num11;
														continue;
													}
													Y69Ey8TED6MXBrdLui0O.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bitmap_002410, Y69Ey8TED6MXBrdLui0O.rsNTERqihtZ);
													num10 = 7;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
													{
														num10 = 1;
													}
													continue;
													end_IL_0c4a:
													break;
												}
											}
											catch (Exception ex)
											{
												Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
												Exception ex2 = ex;
												int num12 = 2;
												while (true)
												{
													switch (num12)
													{
													default:
														if (num13 != 11)
														{
															if (num13 == 991)
															{
																goto IL_0d29;
															}
															goto case 3;
														}
														OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
														num12 = 1;
														continue;
													case 0:
														_0024VB_0024Me.HideEventNotification();
														num12 = 9;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
														{
															num12 = 3;
														}
														continue;
													case 3:
													{
														clsFunc.WPF_MsgBox_Thongbao(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F621C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ex_002411, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5));
														int num14 = 11;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
														{
															num14 = 2;
														}
														num13 = num14;
														goto IL_0d29;
													}
													case 2:
														_0024VB_0024ResumableLocal_ex_002411 = ex2;
														num12 = 0;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
														{
															num12 = 8;
														}
														continue;
													case 1:
														break;
														IL_0d29:
														num12 = num13;
														continue;
													}
													break;
												}
												goto end_IL_00ae;
											}
											goto case 26;
										case 26:
											XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(_0024VB_0024Me.EventNotificationImage, _0024VB_0024ResumableLocal_bitmap_002410, XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
											num5 = 23;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
											{
												num5 = 6;
											}
											continue;
										case 4:
											num9 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeFile, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) ? 1 : 0);
											goto IL_10a1;
										case 3:
											throw new ArgumentException(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFCFAE7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE8016E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da));
										case 21:
											_0024VB_0024ResumableLocal_displayUri_00241 = _0024VB_0024ResumableLocal_imageUri_00240;
											num5 = 22;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
											{
												num5 = 32;
											}
											continue;
										case 31:
											num7 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeHttps, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
											goto IL_10b9;
										case 23:
											MYM5gJTIkZagRp8YAoXZ.DwUTAOlWLtI(_0024VB_0024Me.EventNotificationLinkButton, !jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024Local_targetUrl, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM), MYM5gJTIkZagRp8YAoXZ.dbvTI3W1S3B);
											num8 = 41;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
											{
												num8 = 19;
											}
											goto IL_00a6;
										case 1:
										case 7:
										case 13:
											break;
										case 11:
											if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(_0024VB_0024ResumableLocal_imageUri_00240, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeHttp, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
											{
												num8 = 22;
												goto IL_00a6;
											}
											goto case 27;
										case 9:
											if (!flag)
											{
												_0024VB_0024ResumableLocal_imageUri_00240 = null;
												num5 = 33;
											}
											else
											{
												num5 = 29;
											}
											continue;
										case 27:
											num9 = 0;
											goto IL_10a1;
										case 18:
											num7 = 1;
											goto IL_10b9;
										case 24:
											num7 = 0;
											goto IL_10b9;
										case 15:
											G3VjTATD1or8aDRlG79Z.DwUTAOlWLtI(_0024VB_0024Me.EventNotificationLinkButton, jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(_0024VB_0024Local_targetUrl, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM) ? sVkND0TDHn59Q9Krsd3F.DwUTAOlWLtI(sVkND0TDHn59Q9Krsd3F.r3FTDNie6uD) : XeihQ6TDj3crdvQOK0cR.DwUTAOlWLtI(XeihQ6TDj3crdvQOK0cR.hZLTD5xwTs9), G3VjTATD1or8aDRlG79Z.GGKTDZE9iNq);
											num5 = 23;
											continue;
										case 0:
											goto end_IL_00ae;
											IL_00aa:
											num5 = num6;
											continue;
											IL_10b9:
											flag2 = (byte)num7 != 0;
											num5 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
											{
												num5 = 28;
											}
											continue;
											IL_00a6:
											num6 = num8;
											goto IL_00aa;
											IL_10a1:
											flag3 = (byte)num9 != 0;
											num5 = 25;
											continue;
										}
										goto IL_1046;
										continue;
										end_IL_00ae:
										break;
									}
								}
								catch (Exception ex5)
								{
									Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
									Exception ex6 = ex5;
									int num21 = 2;
									while (true)
									{
										switch (num21)
										{
										case 1:
											return;
										default:
											switch (num22)
											{
											default:
												return;
											case 990:
												break;
											case 10:
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num21 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
												{
													num21 = 5;
												}
												goto end_IL_1156;
											}
											goto IL_1152;
										case 0:
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex6, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											num22 = 10;
											goto IL_1152;
										case 2:
											{
												_0024State = -2;
												num21 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
												{
													num21 = 1;
												}
												break;
											}
											IL_1152:
											num21 = num22;
											break;
											end_IL_1156:
											break;
										}
									}
								}
								goto end_IL_0010;
							}
							IL_1219:
							WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num4 = (_0024State = -2);
				num = 10;
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_17_ShowEventNotification()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool DNLxViwBW5LhvYvAGvld()
		{
			return hmI491wBl0np7RCRr7wc == null;
		}

		internal static VB_0024StateMachine_17_ShowEventNotification mvZKvmwBPf8e1N4ITrIV()
		{
			return hmI491wBl0np7RCRr7wc;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_8_frm_loaded : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal object _0024VB_0024Local_sender;

		internal RoutedEventArgs _0024VB_0024Local_e;

		internal vStart_Page _0024VB_0024Me;

		internal Exception _0024VB_0024ResumableLocal_ex_00240;

		internal List<KCS_StartPage_Service.cSTR_LastFile_Unit> _0024VB_0024ResumableLocal_xlist_00241;

		internal int _0024S2;

		internal int _0024VB_0024ResumableLocal_i_00243;

		internal KCS_StartPage_Service.cSTR_LastFile_Unit _0024VB_0024ResumableLocal_xobject_00244;

		internal ctrUnit_LastFile _0024VB_0024ResumableLocal_objLastFile_00245;

		internal clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object _0024VB_0024ResumableLocal_xobject_event_00246;

		internal TaskAwaiter<clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object> _0024A0;

		private static VB_0024StateMachine_8_frm_loaded MGGnWEwBS3HB1TXYlsGO;

		public VB_0024StateMachine_8_frm_loaded()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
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

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = 3;
			checked
			{
				int num7 = default;
				bool flag = default;
				TaskAwaiter<clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object> awaiter = default;
				int num9 = default;
				int num11 = default;
				int num4 = default;
				int num14 = default;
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
								case 991:
									goto end_IL_0014;
								case 10:
									return;
								}
								goto end_IL_0010;
							case 1:
								goto end_IL_0010;
							case 2:
								try
								{
									int num5;
									if (num4 != 0)
									{
										num5 = 20;
										goto IL_0088;
									}
									goto IL_03e6;
									IL_03e6:
									num4 = (_0024State = -1);
									num5 = 26;
									goto IL_0088;
									IL_0088:
									while (true)
									{
										Func<clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object> function;
										switch (num5)
										{
										default:
											if (num7 != 39)
											{
												if (num7 == 1019)
												{
													goto IL_0084;
												}
												goto case 22;
											}
											goto case 29;
										case 22:
											_0024VB_0024ResumableLocal_xobject_00244 = _0024VB_0024ResumableLocal_xlist_00241[_0024VB_0024ResumableLocal_i_00243];
											num5 = 9;
											continue;
										case 27:
											if (_Closure_0024__._0024I8_002D1 != null)
											{
												num5 = 3;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
												{
													num5 = 0;
												}
												continue;
											}
											function = (_Closure_0024__._0024I8_002D1 = [SpecialName] () =>
											{
												int num15 = 2;
												clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_Event_Info = default;
												while (true)
												{
													int num16 = num15;
													while (true)
													{
														switch (num16)
														{
														default:
															goto IL_0025;
														case 0:
														case 1:
															return kCS_Event_Info;
														case 2:
															break;
														}
														goto IL_005f;
														IL_0025:
														if (num15 == 990)
														{
															break;
														}
														goto IL_005f;
														IL_005f:
														kCS_Event_Info = kcs_common.clsFunc.Get_KCS_Event_Info();
														num16 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
														{
															num16 = 5;
														}
													}
												}
											});
											goto IL_06eb;
										case 16:
											_0024VB_0024ResumableLocal_objLastFile_00245.LastProject_Clicked += _0024VB_0024Me.Event_LastFile_Click;
											num5 = 8;
											continue;
										case 8:
											IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024Me.gridLastFile, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), _0024VB_0024ResumableLocal_objLastFile_00245, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
											num5 = 24;
											continue;
										case 2:
											goto end_IL_0088;
										case 29:
											if (_0024VB_0024ResumableLocal_i_00243 > _0024S2)
											{
												num5 = 27;
												continue;
											}
											goto case 22;
										case 6:
											if (!flag)
											{
												num5 = 8;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
												{
													num5 = 2;
												}
												continue;
											}
											goto case 5;
										case 21:
										case 23:
										case 28:
										{
											clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object result = awaiter.GetResult();
											awaiter = default;
											_0024VB_0024ResumableLocal_xobject_event_00246 = result;
											num5 = 14;
											continue;
										}
										case 19:
											try
											{
												XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(_0024VB_0024Me.imgMain, new BitmapImage(new Uri(KCS_StartPage_Service.soft_image, UriKind.Relative)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
												int num8 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
												{
													num8 = 2;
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
												int num10 = 7;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
												{
													num10 = 0;
												}
												while (true)
												{
													switch (num10)
													{
													default:
														if (num11 == 990)
														{
															num10 = num11;
															continue;
														}
														break;
													case 0:
														_0024VB_0024ResumableLocal_ex_00240 = ex2;
														num10 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
														{
															num10 = 2;
														}
														continue;
													case 2:
														break;
													case 1:
														goto end_IL_0342;
													}
													OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
													num10 = 7;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
													{
														num10 = 1;
													}
													continue;
													end_IL_0342:
													break;
												}
											}
											goto case 1;
										case 7:
											num5 = 19;
											continue;
										case 12:
										case 25:
											break;
										case 3:
											_0024A0 = default;
											num5 = 21;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
											{
												num5 = 8;
											}
											continue;
										case 31:
											num4 = (_0024State = 0);
											num5 = 4;
											continue;
										case 30:
										{
											ref AsyncVoidMethodBuilder reference = ref _0024Builder;
											VB_0024StateMachine_8_frm_loaded stateMachine = this;
											reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
											num5 = 18;
											continue;
										}
										case 9:
											_0024VB_0024ResumableLocal_objLastFile_00245 = new ctrUnit_LastFile(_0024VB_0024ResumableLocal_xobject_00244.local_path, _0024VB_0024ResumableLocal_xobject_00244.updated_at, _0024VB_0024ResumableLocal_xobject_00244.preview_path);
											num5 = 16;
											continue;
										case 15:
											RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(_0024VB_0024Me.lblSoftName_2, KCS_StartPage_Service.soft_name2, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
											num5 = 7;
											continue;
										case 18:
											return;
										case 0:
											function = _Closure_0024__._0024I8_002D1;
											goto IL_06eb;
										case 11:
											if (awaiter.IsCompleted)
											{
												num5 = 23;
												continue;
											}
											goto case 31;
										case 5:
											_0024VB_0024Me.ShowEventNotification(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_xobject_event_00246.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C7CA03 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e)), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP), N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(_0024VB_0024ResumableLocal_xobject_event_00246.Get_Value_by_Tag(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E7847A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9)), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
											num5 = 10;
											continue;
										case 17:
										case 20:
											RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(_0024VB_0024Me.lblSoftName_1, KCS_StartPage_Service.soft_name1, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
											num5 = 15;
											continue;
										case 4:
											_0024A0 = awaiter;
											num5 = 30;
											continue;
										case 24:
										{
											_0024VB_0024ResumableLocal_i_00243++;
											int num6 = 36;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
											{
												num6 = 39;
											}
											num7 = num6;
											goto IL_0084;
										}
										case 26:
											awaiter = _0024A0;
											num5 = 3;
											continue;
										case 14:
											flag = _0024VB_0024ResumableLocal_xobject_event_00246 != null;
											num5 = 12;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
											{
												num5 = 6;
											}
											continue;
										case 13:
											_0024S2 = zBJRm7Tui4fIckCGvCA0.DwUTAOlWLtI(3, _0024VB_0024ResumableLocal_xlist_00241.Count - 1, zBJRm7Tui4fIckCGvCA0.BGsTurDxHg3);
											_0024VB_0024ResumableLocal_i_00243 = 0;
											num5 = 29;
											continue;
										case 1:
											_0024VB_0024ResumableLocal_xlist_00241 = KCS_StartPage_Service.last_project.OrderByDescending((_Closure_0024__._0024I8_002D0 == null) ? (_Closure_0024__._0024I8_002D0 = [SpecialName] (KCS_StartPage_Service.cSTR_LastFile_Unit x) =>
											{
												int num15 = 1;
												DateTime updated_at = default;
												while (true)
												{
													int num16 = num15;
													while (true)
													{
														switch (num16)
														{
														default:
															if (num15 == 990)
															{
																goto end_IL_0014;
															}
															goto case 0;
														case 0:
														case 2:
															return updated_at;
														case 1:
															updated_at = x.updated_at;
															num16 = 5;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
															{
																num16 = 0;
															}
															break;
														}
														continue;
														end_IL_0014:
														break;
													}
												}
											}) : _Closure_0024__._0024I8_002D0).ToList();
											num5 = 13;
											continue;
										case 10:
											goto end_IL_0088;
											IL_0084:
											num5 = num7;
											continue;
											IL_06eb:
											awaiter = Task.Run(function).GetAwaiter();
											num5 = 35;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
											{
												num5 = 11;
											}
											continue;
										}
										goto IL_03e6;
										continue;
										end_IL_0088:
										break;
									}
								}
								catch (Exception ex3)
								{
									Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
									Exception ex4 = ex3;
									int num12 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
									{
										num12 = 0;
									}
									while (true)
									{
										switch (num12)
										{
										default:
											switch (num14)
											{
											case 990:
												break;
											default:
												return;
											case 10:
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num12 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
												{
													num12 = 1;
												}
												goto end_IL_075c;
											}
											goto IL_0758;
										case 0:
											_0024State = -2;
											num12 = 2;
											break;
										case 2:
										{
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex4, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											int num13 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
											{
												num13 = 3;
											}
											num14 = num13;
											goto IL_0758;
										}
										case 1:
											return;
											IL_0758:
											num12 = num14;
											break;
											end_IL_075c:
											break;
										}
									}
								}
								goto case 0;
							case 3:
								num4 = _0024State;
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
								{
									num3 = 2;
								}
								continue;
							case 0:
								{
									num4 = (_0024State = -2);
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
									{
										num3 = 7;
									}
									continue;
								}
								end_IL_0014:
								break;
							}
							break;
						}
						continue;
						end_IL_0010:
						break;
					}
					WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
					num = 10;
				}
			}
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_8_frm_loaded()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool WdkaObwBznWcprQjqA6E()
		{
			return MGGnWEwBS3HB1TXYlsGO == null;
		}

		internal static VB_0024StateMachine_8_frm_loaded inq46JwbA3B6RNdYg70h()
		{
			return MGGnWEwBS3HB1TXYlsGO;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<KCS_StartPage_Service.cSTR_LastFile_Unit, DateTime> _0024I8_002D0;

		public static Func<clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object> _0024I8_002D1;

		internal static _Closure_0024__ cP5JXUwbTk3QDyW4unKJ;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							_0024I = new _Closure_0024__();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
							{
								num3 = 3;
							}
							continue;
						case 0:
							return;
						case 3:
							break;
						case 1:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 3;
							continue;
						case 2:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 1;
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
				Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
				{
					num = 10;
				}
			}
		}

		[SpecialName]
		internal DateTime _Lambda_0024__8_002D0(KCS_StartPage_Service.cSTR_LastFile_Unit x)
		{
			int num = 1;
			DateTime updated_at = default;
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
						return updated_at;
					case 1:
						updated_at = x.updated_at;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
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

		[SpecialName]
		internal clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object _Lambda_0024__8_002D1()
		{
			int num = 2;
			clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_Event_Info = default;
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
						return kCS_Event_Info;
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
					kCS_Event_Info = kcs_common.clsFunc.Get_KCS_Event_Info();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
					{
						num2 = 5;
					}
				}
			}
		}

		internal static bool Jk1le7wbwBaFZvbVk4A6()
		{
			return cP5JXUwbTk3QDyW4unKJ == null;
		}

		internal static _Closure_0024__ GjXHQwwboKp75bcZBkjL()
		{
			return cP5JXUwbTk3QDyW4unKJ;
		}
	}

	public clsSYS_TYPE.ENUM_StartMode xresult;

	public string last_project;

	private string eventNotificationUrl;

	private string EventImageCacheFolder;

	private static readonly HttpClient eventImageHttpClient;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblSoftName_1")]
	[CompilerGenerated]
	private TextBlock _lblSoftName_1;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblSoftName_2")]
	private TextBlock _lblSoftName_2;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borContent")]
	private Border _borContent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridContent")]
	[CompilerGenerated]
	private Grid _gridContent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridLastFile")]
	private UniformGrid _gridLastFile;

	[CompilerGenerated]
	[AccessedThroughProperty("imgMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Image _imgMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("EventNotificationPopup")]
	private Grid _EventNotificationPopup;

	[AccessedThroughProperty("EventNotificationLinkButton")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button _EventNotificationLinkButton;

	[AccessedThroughProperty("EventNotificationImage")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Image _EventNotificationImage;

	internal static vStart_Page YEwvT1wk5uv3LqgbjD2v;

	internal virtual TextBlock lblSoftName_1
	{
		[CompilerGenerated]
		get
		{
			return _lblSoftName_1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_lblSoftName_1 = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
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

	internal virtual TextBlock lblSoftName_2
	{
		[CompilerGenerated]
		get
		{
			return _lblSoftName_2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_lblSoftName_2 = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	internal virtual Border borContent
	{
		[CompilerGenerated]
		get
		{
			return _borContent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_borContent = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
					{
						num2 = 6;
					}
				}
			}
		}
	}

	internal virtual Grid gridContent
	{
		[CompilerGenerated]
		get
		{
			return _gridContent;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_gridContent = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
					{
						num2 = 4;
					}
				}
			}
		}
	}

	internal virtual UniformGrid gridLastFile
	{
		[CompilerGenerated]
		get
		{
			return _gridLastFile;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					case 1:
						_gridLastFile = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num2 = 6;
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
	}

	internal virtual Image imgMain
	{
		[CompilerGenerated]
		get
		{
			return _imgMain;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_imgMain = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual Grid EventNotificationPopup
	{
		[CompilerGenerated]
		get
		{
			return _EventNotificationPopup;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_EventNotificationPopup = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
					{
						num2 = 2;
					}
				}
			}
		}
	}

	internal virtual Button EventNotificationLinkButton
	{
		[CompilerGenerated]
		get
		{
			return _EventNotificationLinkButton;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					case 1:
						_EventNotificationLinkButton = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num2 = 0;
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
	}

	internal virtual Image EventNotificationImage
	{
		[CompilerGenerated]
		get
		{
			return _EventNotificationImage;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
					_EventNotificationImage = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	static vStart_Page()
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
					{
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						HttpClient httpClient = new HttpClient();
						eVwQcTTETNWjqNVSeAZx.DwUTAOlWLtI(httpClient, dFF1D6TnQ3PLUvXghspg.DwUTAOlWLtI(30.0, dFF1D6TnQ3PLUvXghspg.JnQTnGc2aXV), eVwQcTTETNWjqNVSeAZx.kcWTEwypbCh);
						eventImageHttpClient = httpClient;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 3;
						}
						continue;
					}
					case 3:
						break;
					case 2:
						return;
					case 0:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 6;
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
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
			{
				num = 10;
			}
		}
	}

	public vStart_Page()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 10;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
		{
			num = 1;
		}
		int num2 = default;
		clsLocator clsLocator2 = default;
		string path = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num2 != 12)
				{
					if (num2 == 992)
					{
						goto IL_004f;
					}
					goto case 0;
				}
				return;
			case 0:
			{
				InitializeComponent();
				int num3 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
				{
					num3 = 12;
				}
				num2 = num3;
				goto IL_004f;
			}
			case 1:
				EventImageCacheFolder = OWDLj6TEoC0aRlTJDjSj.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E8729 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7C8B1E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), OWDLj6TEoC0aRlTJDjSj.qGJTEIBseYV);
				num = 2;
				break;
			case 4:
				clsLocator2.InstallLocator(path);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
				{
					num = 0;
				}
				break;
			case 3:
				path = soKFDCT5j8ojtNm6sblQ.DwUTAOlWLtI(w81AG0T5MqEGeliLh7o0.DwUTAOlWLtI(UGjIcCTTovumRA87aXb0.DwUTAOlWLtI(UGjIcCTTovumRA87aXb0.FoQTTID0bvx), w81AG0T5MqEGeliLh7o0.TiyT5vi7hyX), soKFDCT5j8ojtNm6sblQ.rWMT55v0djS);
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
				{
					num = 0;
				}
				break;
			case 2:
				{
					clsLocator2 = new clsLocator();
					num = 3;
					break;
				}
				IL_004f:
				num = num2;
				break;
			}
		}
	}

	private void noD3Gutj1c(object P_0, MouseButtonEventArgs P_1)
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
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 12)
						{
							goto end_IL_0014;
						}
						num4 = 1;
						goto IL_0118;
					case 0:
						return;
					case 5:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						if (u4wUqeTEh6ko4VR7Xmf9.DwUTAOlWLtI(EventNotificationPopup, u4wUqeTEh6ko4VR7Xmf9.qWETE9Ca4C8) != Visibility.Visible)
						{
							break;
						}
						goto case 1;
					case 4:
						if (XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left)
						{
							num3 = 3;
							continue;
						}
						num4 = 0;
						goto IL_0118;
					case 2:
						if (!flag)
						{
							return;
						}
						num3 = 5;
						continue;
					case 1:
						{
							num4 = ((!Sgemd9TEjeXdmiVJ2JFB.DwUTAOlWLtI(EventNotificationPopup, Sgemd9TEjeXdmiVJ2JFB.bvdTE5Zo0qK)) ? 1 : 0);
							goto IL_0118;
						}
						IL_0118:
						flag = (byte)num4 != 0;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 2;
						}
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 993)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
			{
				num = 7;
			}
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_8_frm_loaded))]
	private void d613JpXZI1(object P_0, RoutedEventArgs P_1)
	{
		int num = 1;
		VB_0024StateMachine_8_frm_loaded stateMachine = default;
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
							goto case 1;
						}
						stateMachine._0024VB_0024Me = this;
						num3 = 4;
						continue;
					case 0:
						stateMachine._0024State = -1;
						num = 2;
						break;
					case 3:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 6;
						continue;
					case 6:
						return;
					case 4:
						stateMachine._0024VB_0024Local_sender = P_0;
						num3 = 5;
						continue;
					case 5:
						stateMachine._0024VB_0024Local_e = P_1;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						stateMachine = new VB_0024StateMachine_8_frm_loaded();
						num = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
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

	private void ABu3FLRbrv(object P_0, KeyEventArgs P_1)
	{
		int num = 5;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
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
						num4 = ((u4wUqeTEh6ko4VR7Xmf9.DwUTAOlWLtI(EventNotificationPopup, u4wUqeTEh6ko4VR7Xmf9.qWETE9Ca4C8) == Visibility.Visible) ? 1 : 0);
						goto IL_0117;
					case 4:
						HideEventNotification();
						num = 2;
						break;
					case 2:
						q3pYKgTV63DCgh4cr3dZ.DwUTAOlWLtI(P_1, true, q3pYKgTV63DCgh4cr3dZ.YWcTVO8y9Hg);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						return;
					case 3:
						return;
					case 5:
						if (Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Escape)
						{
							num = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num = 12;
							}
							break;
						}
						num4 = 0;
						goto IL_0117;
					case 1:
						{
							if (!flag)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
								{
									num3 = 3;
								}
								continue;
							}
							goto case 4;
						}
						IL_0117:
						flag = (byte)num4 != 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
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

	public void Event_LastFile_Click(string _last_project)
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 0:
						last_project = _last_project;
						num3 = 2;
						continue;
					case 1:
						xresult = clsSYS_TYPE.ENUM_StartMode.OPEN_FILE_LAST;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 0;
						}
						continue;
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
			OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
			num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
			{
				num = 9;
			}
		}
	}

	private void oBG3le0fHB(object P_0, RoutedEventArgs P_1)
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
				OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, false, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void W7U3WBfsO1(object P_0, RoutedEventArgs P_1)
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
					OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
					{
						num2 = 2;
					}
					continue;
				case 2:
					return;
				case 1:
					xresult = clsSYS_TYPE.ENUM_StartMode.NEW;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
					{
						num2 = 0;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void kmf3PqWAua(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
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
					goto case 2;
				case 2:
					xresult = clsSYS_TYPE.ENUM_StartMode.OPEN_PROJECT;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
					{
						num2 = 0;
					}
					break;
				case 0:
					return;
				case 1:
					OOuT6YTwPiPliIyoq0Un.DwUTAOlWLtI(this, true, OOuT6YTwPiPliIyoq0Un.LPPTwSYxv1v);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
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

	private void gIg3SCB71b(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(KCS_StartPage_Service.link_exanple, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) ? 1 : 0);
						goto IL_014d;
					case 2:
						if (KCS_StartPage_Service.link_exanple != null)
						{
							break;
						}
						num4 = 0;
						goto IL_014d;
					case 3:
						return;
					case 4:
						return;
					case 5:
						if (flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 0:
						Helper_Func.Process_GoLink(KCS_StartPage_Service.link_exanple);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						{
							clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A0512E0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb));
							num3 = 4;
							continue;
						}
						IL_014d:
						flag = (byte)num4 != 0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
						{
							num3 = 12;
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
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
			{
				num = 0;
			}
		}
	}

	private void CJY3z2L5Zy(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 13)
						{
							goto end_IL_0014;
						}
						goto case 6;
					case 1:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(KCS_StartPage_Service.link_help, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) ? 1 : 0);
						break;
					case 5:
						return;
					case 0:
						return;
					case 4:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 3:
						Helper_Func.Process_GoLink(KCS_StartPage_Service.link_help);
						num3 = 5;
						continue;
					case 2:
						if (KCS_StartPage_Service.link_help != null)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
							{
								num3 = 1;
							}
							continue;
						}
						num4 = 0;
						break;
					case 6:
						clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A68D365 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
						{
							num3 = 0;
						}
						continue;
					}
					flag = (byte)num4 != 0;
					num3 = 12;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
					{
						num3 = 4;
					}
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 13;
		}
	}

	private void AeiuAXrCuv(object P_0, RoutedEventArgs P_1)
	{
		int num = 6;
		bool flag = default;
		bool flag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						if (flag)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 2;
					case 2:
						if (KCS_StartPage_Service.info_author != null)
						{
							num3 = 5;
							continue;
						}
						num4 = 1;
						goto IL_0189;
					case 3:
						return;
					case 8:
						return;
					case 4:
						if (!flag2)
						{
							num = 7;
							break;
						}
						goto case 0;
					case 5:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(KCS_StartPage_Service.info_author, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_0189;
					case 0:
						KCS_StartPage_Service.info_author = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5FE70F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						flag = KCS_StartPage_Service.info_lisence == null;
						num = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num = 7;
						}
						break;
					case 1:
					case 7:
						{
							clsFunc.WPF_Show_About_Dialog(KCS_StartPage_Service.info_lisence, KCS_StartPage_Service.info_author, KCS_StartPage_Service.info_author_support);
							num3 = 3;
							continue;
						}
						IL_0189:
						flag2 = (byte)num4 != 0;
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

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_17_ShowEventNotification))]
	public void ShowEventNotification(string imageSource, string targetUrl = null)
	{
		int num = 2;
		VB_0024StateMachine_17_ShowEventNotification stateMachine = default;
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
						if (num2 == 13)
						{
							stateMachine._0024VB_0024Local_imageSource = imageSource;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto end_IL_0014;
					case 6:
						stateMachine._0024State = -1;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 8;
						}
						continue;
					case 2:
						stateMachine = new VB_0024StateMachine_17_ShowEventNotification();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						stateMachine._0024VB_0024Local_targetUrl = targetUrl;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 13;
						}
						continue;
					case 1:
						break;
					case 5:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 4;
						continue;
					case 3:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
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
			while (num2 == 994);
			stateMachine._0024VB_0024Me = this;
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
			{
				num = 1;
			}
		}
	}

	public void HideEventNotification()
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						eventNotificationUrl = null;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						break;
					case 2:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(EventNotificationPopup, Visibility.Collapsed, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 1;
						continue;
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
			XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(EventNotificationImage, null, XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
			{
				num = 9;
			}
		}
	}

	private void D75uTkPcQ0(object P_0, RoutedEventArgs P_1)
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
				HideEventNotification();
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void gMJuwSjIUU(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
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
					q3pYKgTV63DCgh4cr3dZ.DwUTAOlWLtI(P_1, true, q3pYKgTV63DCgh4cr3dZ.YWcTVO8y9Hg);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
					{
						num2 = 0;
					}
					break;
				case 2:
					thFuoBobSY();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
					{
						num2 = 4;
					}
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void thFuoBobSY()
	{
		int num = 3;
		Uri uri = default;
		bool flag2 = default;
		bool flag = default;
		int num6 = default;
		int num8 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 6;
						}
						num4 = 1;
						goto IL_03a5;
					case 8:
						return;
					case 11:
					case 12:
						num3 = 6;
						continue;
					case 5:
						if (!Bo81B3TEHn5au1e50vVM.DwUTAOlWLtI(eventNotificationUrl, UriKind.Absolute, ref uri, Bo81B3TEHn5au1e50vVM.okdTEN6NVw6))
						{
							num = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num = 22;
							}
							break;
						}
						goto case 13;
					case 7:
						if (!flag2)
						{
							num3 = 12;
							continue;
						}
						goto case 4;
					case 0:
					case 1:
						uri = null;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 5;
						}
						continue;
					case 15:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(uri, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeHttps, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0) ? 1 : 0);
						goto IL_03a5;
					case 14:
						return;
					case 3:
						flag = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI(eventNotificationUrl, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
						num = 2;
						break;
					case 13:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(lTYcLBTE13mxgf73Nx1M.DwUTAOlWLtI(uri, lTYcLBTE13mxgf73Nx1M.T3aTEZ7kKaF), Uri.UriSchemeHttp, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num = 9;
							break;
						}
						goto case 15;
					case 6:
						try
						{
							ProcessStartInfo processStartInfo = new ProcessStartInfo(FerL1ITVgM5fXoyA9UoD.DwUTAOlWLtI(uri, FerL1ITVgM5fXoyA9UoD.tkqTVdCsBsR));
							a6svTpTV8BRwfnsnfnDK.DwUTAOlWLtI(processStartInfo, true, a6svTpTV8BRwfnsnfnDK.totTVUr5myj);
							G1svx2TVL3eadZUF7bCh.DwUTAOlWLtI(processStartInfo, G1svx2TVL3eadZUF7bCh.JcJTVXSxZyy);
							int num5 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								case 0:
									return;
								}
								if (num6 == 988)
								{
									num5 = num6;
									continue;
								}
								return;
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num7 = 0;
							}
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										num7 = num8;
										break;
									}
									return;
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num7 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
									{
										num7 = 2;
									}
									break;
								case 0:
									clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1449A586 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118));
									num7 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
									{
										num7 = 1;
									}
									break;
								case 2:
									return;
								}
							}
						}
					case 10:
						return;
					case 4:
						clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7300AFF8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0));
						num3 = 8;
						continue;
					case 2:
						if (flag)
						{
							return;
						}
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 16;
						}
						continue;
					case 9:
						{
							num4 = 0;
							goto IL_03a5;
						}
						IL_03a5:
						flag2 = (byte)num4 != 0;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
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
		}
	}

	internal static bool aNvrKnwkHsB2QGbkSOvV()
	{
		return YEwvT1wk5uv3LqgbjD2v == null;
	}

	internal static vStart_Page eDAFsiwkN76YTGpgfjr0()
	{
		return YEwvT1wk5uv3LqgbjD2v;
	}
}
