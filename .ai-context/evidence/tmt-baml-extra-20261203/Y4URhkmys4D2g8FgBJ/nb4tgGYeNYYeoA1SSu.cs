using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using TMT_2023;
using TMT_2023.KCSLibrary;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace Y4URhkmys4D2g8FgBJ;

[StandardModule]
internal sealed class nb4tgGYeNYYeoA1SSu
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_4_NamePipe_StartNamedPipeServer : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_PipeName;

		internal NamedPipeServerStream _0024VB_0024ResumableLocal_pipeServer_00240;

		internal StreamWriter _0024VB_0024ResumableLocal_writer_00241;

		internal string _0024VB_0024ResumableLocal_PipeName_for_Query_00242;

		internal clsFunc_NamePipes.cSTR_NamePipeMessage _0024VB_0024ResumableLocal_xQuery_00243;

		internal string _0024VB_0024ResumableLocal_xText_00244;

		internal Exception _0024VB_0024ResumableLocal_ex_00245;

		internal TaskAwaiter _0024A0;

		internal TaskAwaiter<clsFunc_NamePipes.cSTR_NamePipeMessage> _0024A1;

		internal static VB_0024StateMachine_4_NamePipe_StartNamedPipeServer d25BQeTgBSujGQqs0XvL;

		public VB_0024StateMachine_4_NamePipe_StartNamedPipeServer()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
			{
				num = 2;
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
			int num = 1;
			int num3 = default;
			int num18 = default;
			bool flag2 = default;
			int num12 = default;
			TaskAwaiter awaiter3 = default;
			TaskAwaiter awaiter = default;
			TaskAwaiter<clsFunc_NamePipes.cSTR_NamePipeMessage> awaiter2 = default;
			int num8 = default;
			int num10 = default;
			int num14 = default;
			bool flag = default;
			int num17 = default;
			int num22 = default;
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
						try
						{
							int num4;
							if ((uint)(num3 - -4) <= 1u)
							{
								num4 = 5;
								goto IL_0060;
							}
							goto IL_00cd;
							IL_016f:
							num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
							{
								num4 = 0;
							}
							goto IL_0060;
							IL_0060:
							while (true)
							{
								switch (num4)
								{
								default:
									if (num18 != 21)
									{
										if (num18 == 1001)
										{
											goto IL_005c;
										}
										goto case 7;
									}
									goto case 3;
								case 2:
								case 9:
									break;
								case 8:
								case 12:
								case 13:
								{
									bool flag3 = true;
									num4 = 21;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
									{
										num4 = 7;
									}
									continue;
								}
								case 4:
								case 5:
								case 6:
									goto IL_016f;
								case 3:
									flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_0024VB_0024Local_PipeName, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
									num4 = 10;
									continue;
								case 7:
								case 11:
									_0024VB_0024ResumableLocal_pipeServer_00240 = new NamedPipeServerStream(clsFunc_NamePipes.SYS_NamePipes_PipeName, PipeDirection.Out, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
									num4 = 4;
									continue;
								case 10:
									if (!flag2)
									{
										num4 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
										{
											num4 = 13;
										}
										continue;
									}
									goto case 1;
								case 0:
									try
									{
										int num5;
										switch (num3)
										{
										default:
											num5 = 2;
											goto IL_025f;
										case 0:
											num3 = (_0024State = -1);
											num5 = 17;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
											{
												num5 = 13;
											}
											goto IL_025f;
										case -2:
										case -1:
											goto IL_0355;
										case -3:
											goto IL_043c;
										case -4:
										case 1:
										case 2:
											goto IL_04fd;
											IL_025f:
											while (true)
											{
												int num11;
												switch (num5)
												{
												default:
													if (num12 != 29)
													{
														if (num12 != 1009)
														{
															return;
														}
														goto IL_025b;
													}
													goto IL_04fd;
												case 3:
												case 6:
													break;
												case 16:
												{
													ref AsyncVoidMethodBuilder reference3 = ref _0024Builder;
													VB_0024StateMachine_4_NamePipe_StartNamedPipeServer stateMachine = this;
													reference3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
													num5 = 14;
													continue;
												}
												case 2:
												case 9:
												case 20:
													goto IL_0355;
												case 18:
													awaiter3 = default;
													num5 = 10;
													continue;
												case 1:
												case 12:
													IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter3, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
													num5 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
													{
														num5 = 18;
													}
													continue;
												case 0:
													if (!APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter3, APllTpTHcotlstgFLXom.VsHTHExDqtl))
													{
														num5 = 4;
														continue;
													}
													goto case 1;
												case 14:
													return;
												case 8:
												case 15:
													goto IL_043c;
												case 11:
													return;
												case 13:
													awaiter3 = _0024A0;
													num5 = 17;
													continue;
												case 10:
													_0024VB_0024ResumableLocal_writer_00241 = new StreamWriter(_0024VB_0024ResumableLocal_pipeServer_00240, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
													num11 = 9;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
													{
														num11 = 29;
													}
													goto IL_0257;
												case 17:
													_0024A0 = default;
													num11 = 12;
													goto IL_0257;
												case 7:
													_0024A0 = awaiter3;
													num5 = 6;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
													{
														num5 = 16;
													}
													continue;
												case 4:
													num3 = (_0024State = 0);
													num5 = 7;
													continue;
												case 19:
													goto IL_04fd;
												case 5:
													try
													{
														int num6;
														if (num3 != -4)
														{
															num6 = 15;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
															{
																num6 = 6;
															}
															goto IL_0558;
														}
														goto IL_09a2;
														IL_09a2:
														num3 = (_0024State = -1);
														int num7 = 11;
														goto IL_0550;
														IL_08f9:
														IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
														num7 = 19;
														goto IL_0550;
														IL_0558:
														while (true)
														{
															switch (num6)
															{
															case 18:
																return;
															case 28:
																if (APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
																{
																	num6 = 27;
																	continue;
																}
																goto case 30;
															case 12:
															case 22:
															case 25:
																goto end_IL_0558;
															case 38:
																goto IL_0696;
															case 19:
																awaiter = default;
																num6 = 21;
																continue;
															case 9:
															case 17:
																goto IL_06bd;
															case 30:
																num3 = (_0024State = 2);
																num6 = 29;
																continue;
															case 3:
															{
																ref AsyncVoidMethodBuilder reference2 = ref _0024Builder;
																VB_0024StateMachine_4_NamePipe_StartNamedPipeServer stateMachine = this;
																reference2.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
																num6 = 36;
																continue;
															}
															case 11:
																return;
															case 8:
																awaiter = _0024A0;
																num6 = 0;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
																{
																	num6 = 27;
																}
																continue;
															case 35:
																if (awaiter2.IsCompleted)
																{
																	num6 = 14;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
																	{
																		num6 = 18;
																	}
																	continue;
																}
																goto IL_0696;
															case 15:
																awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(DITehiTHtosm6vaS01qU.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00241, _0024VB_0024ResumableLocal_xText_00244, DITehiTHtosm6vaS01qU.UXvTHqXOF1v), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
																num6 = 42;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
																{
																	num6 = 28;
																}
																continue;
															case 0:
																goto IL_07e3;
															case 1:
															case 31:
																goto IL_07f9;
															case 26:
																_0024VB_0024ResumableLocal_PipeName_for_Query_00242 = clsFunc_NamePipes.Get_NamePipes_PipeName_for_Query();
																num6 = 37;
																continue;
															case 14:
															case 20:
															case 32:
															{
																clsFunc_NamePipes.cSTR_NamePipeMessage result = awaiter2.GetResult();
																awaiter2 = default;
																_0024VB_0024ResumableLocal_xQuery_00243 = result;
																num6 = 5;
																continue;
															}
															case 37:
																awaiter2 = clsFunc_NamePipes.NamePipe_CallPipe(_0024VB_0024ResumableLocal_PipeName_for_Query_00242).GetAwaiter();
																num6 = 35;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
																{
																	num6 = 23;
																}
																continue;
															case 24:
															{
																ref AsyncVoidMethodBuilder reference = ref _0024Builder;
																VB_0024StateMachine_4_NamePipe_StartNamedPipeServer stateMachine = this;
																reference.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
																num6 = 18;
																continue;
															}
															case 6:
															case 34:
																if (num3 == 1)
																{
																	goto IL_07f9;
																}
																num6 = 17;
																continue;
															case 29:
																_0024A0 = awaiter;
																num6 = 3;
																continue;
															case 36:
																return;
															case 7:
															case 27:
															case 33:
																goto IL_08f9;
															case 2:
																_0024A1 = default;
																num6 = 32;
																continue;
															case 10:
															case 23:
																goto IL_0967;
															case 13:
																_0024A1 = awaiter2;
																num6 = 24;
																continue;
															case 4:
															case 16:
																goto IL_09a2;
															case 5:
																_0024VB_0024ResumableLocal_xText_00244 = T8AqWlsvT(_0024VB_0024ResumableLocal_xQuery_00243.message);
																num6 = 15;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
																{
																	num6 = 14;
																}
																continue;
															case 21:
																goto end_IL_051e;
															}
															if (num8 != 46)
															{
																if (num8 == 1026)
																{
																	goto IL_0554;
																}
																goto IL_06bd;
															}
															awaiter2 = _0024A1;
															num6 = 2;
															continue;
															IL_06bd:
															if (num3 != 2)
															{
																num6 = 22;
																continue;
															}
															goto IL_0967;
															IL_0967:
															num3 = (_0024State = -1);
															num6 = 8;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
															{
																num6 = 32;
															}
															continue;
															end_IL_0558:
															break;
														}
														hABpbuTHYlcnUZ5ca8kt.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00241, true, hABpbuTHYlcnUZ5ca8kt.IgPTHmYxJ0b);
														num7 = 26;
														goto IL_0550;
														IL_07e3:
														_0024A0 = default;
														num7 = 33;
														goto IL_0550;
														IL_0550:
														num8 = num7;
														goto IL_0554;
														IL_0696:
														num3 = (_0024State = 1);
														num7 = 13;
														goto IL_0550;
														IL_0554:
														num6 = num8;
														goto IL_0558;
														IL_07f9:
														num3 = (_0024State = -1);
														num7 = 46;
														goto IL_0550;
														end_IL_051e:;
													}
													finally
													{
														if (num3 < 0)
														{
															int num9 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
															{
																num9 = 1;
															}
															while (true)
															{
																switch (num9)
																{
																default:
																	if (num10 == 992)
																	{
																		num9 = num10;
																		continue;
																	}
																	break;
																case 2:
																	break;
																case 3:
																	break;
																case 4:
																	cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00241, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																	num9 = 2;
																	continue;
																case 1:
																	if (_0024VB_0024ResumableLocal_writer_00241 == null)
																	{
																		num9 = 3;
																		continue;
																	}
																	goto case 4;
																case 0:
																	break;
																}
																break;
															}
														}
													}
													goto end_IL_0222;
												case 21:
													goto end_IL_0222;
													IL_0257:
													num12 = num11;
													goto IL_025b;
													IL_025b:
													num5 = num12;
													continue;
												}
												break;
											}
											goto case 0;
											IL_043c:
											num3 = (_0024State = -1);
											num5 = 11;
											goto IL_025f;
											IL_0355:
											awaiter3 = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(COWRvsTHpYtf9P2y08Vn.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, COWRvsTHpYtf9P2y08Vn.KwLTHVTm7yc), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
											num5 = 22;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
											{
												num5 = 0;
											}
											goto IL_025f;
											IL_04fd:
											num5 = 21;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
											{
												num5 = 5;
											}
											goto IL_025f;
											end_IL_0222:
											break;
										}
									}
									catch (Exception ex)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex2 = ex;
										int num13 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
										{
											num13 = 0;
										}
										while (true)
										{
											switch (num13)
											{
											default:
												if (num14 == 990)
												{
													num13 = num14;
													continue;
												}
												break;
											case 0:
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num13 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
												{
													num13 = 2;
												}
												continue;
											case 1:
												break;
											case 2:
												goto end_IL_0b4f;
											}
											_0024VB_0024ResumableLocal_ex_00245 = ex2;
											num13 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
											{
												num13 = 0;
											}
											continue;
											end_IL_0b4f:
											break;
										}
									}
									finally
									{
										int num15;
										if (num3 >= 0)
										{
											num15 = 4;
											goto IL_0c3f;
										}
										goto IL_0cd1;
										IL_0cd1:
										flag = yD8i1eTHf44YrqNZfyHT.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, yD8i1eTHf44YrqNZfyHT.af7THs2v5uP);
										num15 = 3;
										goto IL_0c3f;
										IL_0c3f:
										while (true)
										{
											int num16;
											switch (num15)
											{
											default:
												if (num17 != 13)
												{
													if (num17 == 993)
													{
														goto IL_0c3b;
													}
													goto case 5;
												}
												goto end_IL_0c3f;
											case 5:
												sgXfATTHa3W9jaLX6LPY.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, sgXfATTHa3W9jaLX6LPY.I5cTHet1CnM);
												num15 = 12;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
												{
													num15 = 0;
												}
												continue;
											case 1:
												break;
											case 3:
												if (flag)
												{
													num16 = 5;
													goto IL_0c37;
												}
												goto case 0;
											case 0:
												K7sPRQTHMgy0biPKuvbQ.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, K7sPRQTHMgy0biPKuvbQ.AbXTHvfLDGl);
												num16 = 13;
												goto IL_0c37;
											case 4:
												goto end_IL_0c3f;
											case 2:
												goto end_IL_0c3f;
												IL_0c37:
												num17 = num16;
												goto IL_0c3b;
												IL_0c3b:
												num15 = num17;
												continue;
											}
											goto IL_0cd1;
											continue;
											end_IL_0c3f:
											break;
										}
									}
									goto case 8;
								case 1:
									clsFunc_NamePipes.SYS_NamePipes_PipeName = _0024VB_0024Local_PipeName;
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
									{
										num4 = 8;
									}
									continue;
								}
								break;
							}
							goto IL_00cd;
							IL_005c:
							num4 = num18;
							goto IL_0060;
							IL_00cd:
							if ((uint)num3 > 2u)
							{
								int num19 = 21;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
								{
									num19 = 4;
								}
								num18 = num19;
								goto IL_005c;
							}
							goto IL_016f;
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num20 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
							{
								num20 = 0;
							}
							while (true)
							{
								switch (num20)
								{
								default:
									switch (num22)
									{
									case 990:
										break;
									default:
										return;
									case 10:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num20 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
										{
											num20 = 1;
										}
										goto end_IL_0db8;
									}
									goto IL_0db4;
								case 0:
									_0024State = -2;
									num20 = 2;
									break;
								case 2:
								{
									CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex4, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
									int num21 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
									{
										num21 = 7;
									}
									num22 = num21;
									goto IL_0db4;
								}
								case 1:
									return;
									IL_0db4:
									num20 = num22;
									break;
									end_IL_0db8:
									break;
								}
							}
						}
					case 2:
						return;
					case 1:
						break;
					}
					goto IL_0e7c;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0e7c;
					IL_0e7c:
					num3 = _0024State;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
					{
						num2 = 2;
					}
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

		static VB_0024StateMachine_4_NamePipe_StartNamedPipeServer()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool uIGtfSTgbP5iSTYtx274()
		{
			return d25BQeTgBSujGQqs0XvL == null;
		}

		internal static VB_0024StateMachine_4_NamePipe_StartNamedPipeServer Dr3YO8Tg2cpTCmUlP8AH()
		{
			return d25BQeTgBSujGQqs0XvL;
		}
	}

	private static vmLopCauTaoTuong DcLopCauTaoTuong;

	private static string SYS_TEXT_Soft_REG_Name_KCS_LAT;

	public static string SYS_FILE_PATH_vSETTING;

	internal static nb4tgGYeNYYeoA1SSu XFPDlvTehb8D5u47r3J0;

	static nb4tgGYeNYYeoA1SSu()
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						return;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 8;
						}
						continue;
					case 3:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 3;
						continue;
					case 2:
						DcLopCauTaoTuong = vmLopCauTaoTuong.DcLopCauTaoTuong;
						num3 = 5;
						continue;
					case 5:
						SYS_TEXT_Soft_REG_Name_KCS_LAT = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C6AB01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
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
			SYS_FILE_PATH_vSETTING = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(TMT_2023.Helper_Func.Get_Config_Folder(SYS_TEXT_Soft_REG_Name_KCS_LAT), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA35C5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
			num = 12;
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_4_NamePipe_StartNamedPipeServer))]
	public static void KC5teyvGp(string P_0 = "")
	{
		int num = 1;
		VB_0024StateMachine_4_NamePipe_StartNamedPipeServer stateMachine = default;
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
					case 2:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 3;
						continue;
					case 4:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						stateMachine = new VB_0024StateMachine_4_NamePipe_StartNamedPipeServer();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						return;
					case 0:
						goto end_IL_0010;
					}
					switch (num2)
					{
					case 992:
						break;
					default:
						return;
					case 11:
						stateMachine._0024State = -1;
						num3 = 4;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			stateMachine._0024VB_0024Local_PipeName = P_0;
			num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
			{
				num = 11;
			}
		}
	}

	private static string T8AqWlsvT(object P_0)
	{
		int num = 21;
		checked
		{
			bool flag4 = default;
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = default;
			bool flag2 = default;
			int num37 = default;
			ArrayList arrayList10 = default;
			int num39 = default;
			bool flag3 = default;
			int num31 = default;
			ArrayList arrayList8 = default;
			int num33 = default;
			int num29 = default;
			ArrayList arrayList7 = default;
			int num32 = default;
			ArrayList arrayList9 = default;
			string text19 = default;
			string xText2 = default;
			int num28 = default;
			string materialName2 = default;
			string weight2 = default;
			string unit2 = default;
			string reliability2 = default;
			string chieuday2 = default;
			int num35 = default;
			string result = default;
			int num22 = default;
			ArrayList arrayList6 = default;
			int num21 = default;
			int num19 = default;
			decimal num20 = default;
			int num26 = default;
			bool flag = default;
			int num15 = default;
			ArrayList arrayList5 = default;
			int num17 = default;
			int num8 = default;
			int num10 = default;
			ArrayList arrayList4 = default;
			string materialName = default;
			string weight = default;
			string unit = default;
			string reliability = default;
			string chieuday = default;
			int num9 = default;
			ArrayList arrayList2 = default;
			ArrayList arrayList3 = default;
			int num11 = default;
			string text7 = default;
			string xText = default;
			int num13 = default;
			while (true)
			{
				int num2 = num;
				object obj3;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						object obj;
						object obj2;
						switch (num3)
						{
						default:
							if (num2 != 33)
							{
								if (num2 == 1014)
								{
									goto end_IL_0014;
								}
								goto case 24;
							}
							if (flag4)
							{
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num3 = 9;
								}
								continue;
							}
							goto case 10;
						case 21:
							kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object((string)P_0);
							num3 = 20;
							continue;
						case 12:
							num3 = 17;
							continue;
						case 0:
							if (flag2)
							{
								num3 = 16;
								continue;
							}
							goto case 6;
						case 6:
						{
							vmMain dcMain5 = vmMain.DcMain;
							if (dcMain5 == null)
							{
								num3 = 22;
								continue;
							}
							obj = dcMain5.ListSlab;
							break;
						}
						case 18:
						{
							vmMain dcMain6 = vmMain.DcMain;
							if (dcMain6 == null)
							{
								num3 = 22;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
								{
									num3 = 1;
								}
								continue;
							}
							obj3 = dcMain6.ListStory;
							goto end_IL_0010;
						}
						case 9:
							vmMain.DcMain.ListStory.Clear();
							num3 = 10;
							continue;
						case 23:
							try
							{
								clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value kCS_DATA_Tag_Value5 = (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(kCS_DATA_Tag_Object.value_array, 4, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								int num36 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
								{
									num36 = 0;
								}
								while (true)
								{
									switch (num36)
									{
									default:
										if (num37 == 990)
										{
											num36 = num37;
											continue;
										}
										break;
									case 1:
										SKMerYqfr(arrayList10);
										num36 = 2;
										continue;
									case 0:
										arrayList10 = clsKCS_DATA_Tag_v2.DataTag_UniversalString_to_Array(kCS_DATA_Tag_Value5.data_value);
										num36 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
										{
											num36 = 1;
										}
										continue;
									case 2:
										break;
									}
									break;
								}
							}
							catch (Exception ex9)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex9, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex10 = ex9;
								int num38 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
								{
									num38 = 1;
								}
								while (true)
								{
									switch (num38)
									{
									default:
										if (num39 == 989)
										{
											num38 = num39;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_0248;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num38 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
									{
										num38 = 7;
									}
									continue;
									end_IL_0248:
									break;
								}
							}
							goto case 25;
						case 4:
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 23;
							}
							continue;
						case 13:
							vmMain.DcMain.ListSlab.Clear();
							num3 = 14;
							continue;
						case 5:
							if (flag3)
							{
								num3 = 18;
								continue;
							}
							goto case 25;
						case 17:
							try
							{
								clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value kCS_DATA_Tag_Value4 = (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(kCS_DATA_Tag_Object.value_array, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								int num27 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
								{
									num27 = 18;
								}
								while (true)
								{
									int num30;
									switch (num27)
									{
									default:
										if (num31 != 30)
										{
											if (num31 == 1010)
											{
												goto IL_0333;
											}
											goto case 2;
										}
										arrayList8 = new ArrayList();
										num27 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
										{
											num27 = 14;
										}
										continue;
									case 17:
										num33++;
										num27 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
										{
											num27 = 18;
										}
										continue;
									case 14:
										num29 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList7, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
										num27 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
										{
											num27 = 4;
										}
										continue;
									case 19:
										num32 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList9, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
										num27 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
										{
											num27 = 7;
										}
										continue;
									case 13:
										Bl8frjruw(text19, arrayList8, 50m);
										num27 = 17;
										continue;
									case 1:
										arrayList7 = clsKCS_DATA_Tag_v2.DataTag_String_to_Array(xText2);
										num30 = 20;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
										{
											num30 = 30;
										}
										goto IL_032f;
									case 10:
										arrayList9 = clsKCS_DATA_Tag_v2.DataTag_UniversalString_to_Array(kCS_DATA_Tag_Value4.data_value);
										num27 = 19;
										continue;
									case 6:
									case 18:
										if (num33 > num32)
										{
											num27 = 12;
											continue;
										}
										goto case 5;
									case 8:
									case 15:
										if (num28 <= num29)
										{
											num27 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
											{
												num27 = 27;
											}
											continue;
										}
										goto case 13;
									case 4:
										num28 = 0;
										num27 = 8;
										continue;
									case 20:
										num28 += 5;
										num27 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
										{
											num27 = 15;
										}
										continue;
									case 11:
										AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList8, new VB_AnonymousType_0<string, string, string, string, string>(materialName2, weight2, unit2, reliability2, chieuday2), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
										num27 = 20;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
										{
											num27 = 5;
										}
										continue;
									case 7:
										num33 = 0;
										num30 = 6;
										goto IL_032f;
									case 5:
									{
										Type type17 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text18 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B0867 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15);
										ArrayList arrayList;
										int num7;
										object[] array35 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList9, num7 = num33, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(unchecked(-1975460400) ^ -1654773313 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c)
										};
										object[] array2 = array35;
										bool[] array36 = new bool[2] { true, false };
										bool[] array4 = array36;
										object obj20 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type17, text18, array35, null, null, array36, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										text19 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj20, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num27 = 16;
										continue;
									}
									case 16:
									{
										Type type18 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text20 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2115495 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b);
										ArrayList arrayList;
										int num7;
										object[] array37 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList9, num7 = num33, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5080DF38 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3)
										};
										object[] array2 = array37;
										bool[] array38 = new bool[2] { true, false };
										bool[] array4 = array38;
										object obj21 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type18, text20, array37, null, null, array38, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										xText2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj21, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num27 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
										{
											num27 = 1;
										}
										continue;
									}
									case 0:
									case 22:
									{
										Type type16 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text17 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5CE2CB80 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de);
										ArrayList arrayList;
										int num7;
										object[] array33 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList7, num7 = num28, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBD720 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27)
										};
										object[] array2 = array33;
										bool[] array34 = new bool[2] { true, false };
										bool[] array4 = array34;
										object obj19 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type16, text17, array33, null, null, array34, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										materialName2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj19, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num27 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
										{
											num27 = 25;
										}
										continue;
									}
									case 3:
									{
										Type type15 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text16 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E872E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
										ArrayList arrayList;
										int num7;
										object[] array31 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList7, num7 = num28 + 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997125F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc)
										};
										object[] array2 = array31;
										bool[] array32 = new bool[2] { true, false };
										bool[] array4 = array32;
										object obj18 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type15, text16, array31, null, null, array32, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										unit2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj18, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num27 = 9;
										continue;
									}
									case 9:
									{
										Type type14 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text15 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0FBE3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379);
										ArrayList arrayList;
										int num7;
										object[] array29 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList7, num7 = num28 + 2, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0A4D6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea)
										};
										object[] array2 = array29;
										bool[] array30 = new bool[2] { true, false };
										bool[] array4 = array30;
										object obj17 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type14, text15, array29, null, null, array30, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										weight2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj17, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num30 = 2;
										goto IL_032f;
									}
									case 2:
									{
										Type type19 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text21 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E872E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
										ArrayList arrayList;
										int num7;
										object[] array39 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList7, num7 = num28 + 3, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E0127 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b)
										};
										object[] array2 = array39;
										bool[] array40 = new bool[2] { true, false };
										bool[] array4 = array40;
										object obj22 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type19, text21, array39, null, null, array40, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										reliability2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj22, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num27 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
										{
											num27 = 21;
										}
										continue;
									}
									case 21:
									{
										Type type13 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text14 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE4E1D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808);
										ArrayList arrayList;
										int num7;
										object[] array27 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList7, num7 = num28 + 4, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B56BDC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870)
										};
										object[] array2 = array27;
										bool[] array28 = new bool[2] { true, false };
										bool[] array4 = array28;
										object obj16 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type13, text14, array27, null, null, array28, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										chieuday2 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj16, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num27 = 11;
										continue;
									}
									case 12:
										break;
										IL_0333:
										num27 = num31;
										continue;
										IL_032f:
										num31 = num30;
										goto IL_0333;
									}
									break;
								}
							}
							catch (Exception ex7)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex7, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex8 = ex7;
								int num34 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
								{
									num34 = 1;
								}
								while (true)
								{
									switch (num34)
									{
									default:
										if (num35 == 989)
										{
											num34 = num35;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_0c05;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num34 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
									{
										num34 = 0;
									}
									continue;
									end_IL_0c05:
									break;
								}
							}
							goto case 11;
						case 24:
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 17;
							}
							continue;
						case 16:
							vmMain.DcMain.ListWall.Clear();
							num3 = 6;
							continue;
						case 14:
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num3 = 8;
							}
							continue;
						case 2:
						case 19:
							return result;
						case 26:
							try
							{
								clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value kCS_DATA_Tag_Value3 = (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(kCS_DATA_Tag_Object.value_array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								int num18 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
								{
									num18 = 4;
								}
								while (true)
								{
									switch (num18)
									{
									default:
										if (num22 != 16)
										{
											if (num22 != 996)
											{
												break;
											}
											goto IL_0d03;
										}
										goto case 4;
									case 6:
										arrayList6 = clsKCS_DATA_Tag_v2.DataTag_UniversalString_to_Array(kCS_DATA_Tag_Value3.data_value);
										num18 = 5;
										continue;
									case 5:
										num21 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList6, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
										num18 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
										{
											num18 = 13;
										}
										continue;
									case 1:
										num19 = 0;
										num18 = 4;
										continue;
									case 4:
										if (num19 > num21)
										{
											num18 = 14;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
											{
												num18 = 0;
											}
											continue;
										}
										goto case 7;
									case 3:
									{
										num19++;
										int num23 = 16;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
										{
											num23 = 8;
										}
										num22 = num23;
										goto IL_0d03;
									}
									case 2:
										A5esMl444(num20, 0.8m);
										num18 = 3;
										continue;
									case 7:
									{
										Type type12 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text13 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7DEDF0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea);
										ArrayList arrayList;
										int num7;
										object[] array25 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList6, num7 = num19, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26EEAE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321)
										};
										object[] array2 = array25;
										bool[] array26 = new bool[2] { true, false };
										bool[] array4 = array26;
										object obj15 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type12, text13, array25, null, null, array26, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										int num24 = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(obj15, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
										num18 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
										{
											num18 = 8;
										}
										continue;
									}
									case 8:
									{
										Type type11 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text12 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31373312 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b);
										ArrayList arrayList;
										int num7;
										object[] array23 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList6, num7 = num19, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D8CB3 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc)
										};
										object[] array2 = array23;
										bool[] array24 = new bool[2] { true, false };
										bool[] array4 = array24;
										object obj14 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type11, text12, array23, null, null, array24, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										num20 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(obj14, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
										num18 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
										{
											num18 = 2;
										}
										continue;
									}
									case 0:
										break;
										IL_0d03:
										num18 = num22;
										continue;
									}
									break;
								}
							}
							catch (Exception ex5)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex6 = ex5;
								int num25 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
								{
									num25 = 6;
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
									case 0:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num25 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
										{
											num25 = 1;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
							goto case 4;
						case 20:
							flag3 = kCS_DATA_Tag_Object.value_array != null;
							num3 = 5;
							continue;
						case 15:
							if (flag)
							{
								num3 = 13;
								continue;
							}
							goto case 14;
						case 8:
							try
							{
								clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value kCS_DATA_Tag_Value2 = (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(kCS_DATA_Tag_Object.value_array, 3, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								int num14 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
								{
									num14 = 0;
								}
								while (true)
								{
									switch (num14)
									{
									default:
									{
										if (num15 != 11)
										{
											if (num15 == 991)
											{
												goto IL_10f9;
											}
											goto case 2;
										}
										vmMain dcMain2 = vmMain.DcMain;
										Type type9 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text10 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79536D13 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f);
										ArrayList arrayList;
										object[] array19 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList5, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E0185 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b)
										};
										object[] array2 = array19;
										bool[] array20 = new bool[2] { true, false };
										bool[] array4 = array20;
										object obj12 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type9, text10, array19, null, null, array20, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, 0, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										dcMain2.TinhID = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(obj12, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
										num14 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
										{
											num14 = 1;
										}
										continue;
									}
									case 2:
										arrayList5 = clsKCS_DATA_Tag_v2.DataTag_UniversalString_to_Array(kCS_DATA_Tag_Value2.data_value);
										num15 = 11;
										goto IL_10f9;
									case 1:
									{
										vmMain dcMain3 = vmMain.DcMain;
										Type type10 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text11 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(unchecked(-1454830204) ^ -1633075691 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105);
										ArrayList arrayList;
										object[] array21 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList5, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31323F01 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c)
										};
										object[] array2 = array21;
										bool[] array22 = new bool[2] { true, false };
										bool[] array4 = array22;
										object obj13 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type10, text11, array21, null, null, array22, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, 0, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										dcMain3.HuyenID = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(obj13, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
										num14 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
										{
											num14 = 1;
										}
										continue;
									}
									case 3:
									{
										vmMain dcMain = vmMain.DcMain;
										Type type8 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
										string text9 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448C39A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118);
										ArrayList arrayList;
										object[] array17 = new object[2]
										{
											zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList5, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
											DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E0346D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105)
										};
										object[] array2 = array17;
										bool[] array18 = new bool[2] { true, false };
										bool[] array4 = array18;
										object obj11 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type8, text9, array17, null, null, array18, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
										if (array4[0])
										{
											Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, 0, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
										}
										dcMain.KhuVuc = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj11, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
										num14 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
										{
											num14 = 1;
										}
										continue;
									}
									case 0:
										break;
										IL_10f9:
										num14 = num15;
										continue;
									}
									break;
								}
							}
							catch (Exception ex3)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex4 = ex3;
								int num16 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
								{
									num16 = 3;
								}
								while (true)
								{
									switch (num16)
									{
									default:
										if (num17 == 989)
										{
											num16 = num17;
											continue;
										}
										break;
									case 0:
										break;
									case 1:
										goto end_IL_1453;
									}
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num16 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
									{
										num16 = 1;
									}
									continue;
									end_IL_1453:
									break;
								}
							}
							goto case 24;
						case 11:
							num3 = 26;
							continue;
						case 25:
							result = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E87437 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 2;
							}
							continue;
						case 7:
							try
							{
								clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value kCS_DATA_Tag_Value = (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(kCS_DATA_Tag_Object.value_array, 2, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
								int num4 = 20;
								while (true)
								{
									IL_1540:
									int num5 = num4;
									while (true)
									{
										IL_1544:
										int num6 = num5;
										while (true)
										{
											switch (num6)
											{
											default:
												if (num5 != 30)
												{
													if (num5 == 1010)
													{
														goto IL_1544;
													}
													goto case 0;
												}
												num8 += 5;
												num6 = 17;
												continue;
											case 16:
												num10 = 0;
												num6 = 14;
												continue;
											case 3:
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList4, new VB_AnonymousType_0<string, string, string, string, string>(materialName, weight, unit, reliability, chieuday), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num4 = 30;
												break;
											case 1:
												num9 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList2, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
												num6 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
												{
													num6 = 4;
												}
												continue;
											case 4:
												num8 = 0;
												num6 = 13;
												continue;
											case 18:
												num10++;
												num6 = 22;
												continue;
											case 11:
												arrayList4 = new ArrayList();
												num6 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
												{
													num6 = 1;
												}
												continue;
											case 13:
											case 17:
												if (num8 <= num9)
												{
													num6 = 6;
													continue;
												}
												goto case 12;
											case 20:
												arrayList3 = clsKCS_DATA_Tag_v2.DataTag_UniversalString_to_Array(kCS_DATA_Tag_Value.data_value);
												num6 = 9;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
												{
													num6 = 1;
												}
												continue;
											case 9:
												num11 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList3, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
												num6 = 16;
												continue;
											case 12:
												GTiaNs9aF(text7, arrayList4);
												num4 = 18;
												break;
											case 15:
												arrayList2 = clsKCS_DATA_Tag_v2.DataTag_String_to_Array(xText);
												num6 = 11;
												continue;
											case 14:
											case 22:
												if (num10 > num11)
												{
													num6 = 10;
													continue;
												}
												goto case 19;
											case 19:
											{
												Type type7 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text8 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E872E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477);
												ArrayList arrayList;
												int num7;
												object[] array15 = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList3, num7 = num10, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F7B038 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122)
												};
												object[] array2 = array15;
												bool[] array16 = new bool[2] { true, false };
												bool[] array4 = array16;
												object obj10 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type7, text8, array15, null, null, array16, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												text7 = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj10, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
												{
													num6 = 0;
												}
												continue;
											}
											case 0:
											{
												Type type2 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0A38A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
												ArrayList arrayList;
												int num7;
												object[] array5 = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList3, num7 = num10, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9B1C0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54)
												};
												object[] array2 = array5;
												bool[] array6 = new bool[2] { true, false };
												bool[] array4 = array6;
												object obj5 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type2, text2, array5, null, null, array6, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												xText = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj5, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 15;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
												{
													num6 = 26;
												}
												continue;
											}
											case 6:
											case 7:
											{
												Type type6 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text6 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5E81B1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638);
												ArrayList arrayList;
												int num7;
												object[] array13 = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList2, num7 = num8, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE49A9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808)
												};
												object[] array2 = array13;
												bool[] array14 = new bool[2] { true, false };
												bool[] array4 = array14;
												object obj9 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type6, text6, array13, null, null, array14, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												materialName = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj9, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 21;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
												{
													num6 = 18;
												}
												continue;
											}
											case 21:
											{
												Type type5 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text5 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165D8B9D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc);
												ArrayList arrayList;
												int num7;
												object[] array11 = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList2, num7 = num8 + 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A16F8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d)
												};
												object[] array2 = array11;
												bool[] array12 = new bool[2] { true, false };
												bool[] array4 = array12;
												object obj8 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type5, text5, array11, null, null, array12, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												unit = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj8, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 5;
												continue;
											}
											case 5:
											{
												Type type4 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text4 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA35BD ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b);
												ArrayList arrayList;
												int num7;
												object[] array9 = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList2, num7 = num8 + 2, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B6E246 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30)
												};
												object[] array2 = array9;
												bool[] array10 = new bool[2] { true, false };
												bool[] array4 = array10;
												object obj7 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type4, text4, array9, null, null, array10, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												weight = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj7, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 8;
												continue;
											}
											case 8:
											{
												Type type3 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A047470 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb);
												ArrayList arrayList;
												int num7;
												object[] array7 = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList2, num7 = num8 + 3, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EAFD7D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb)
												};
												object[] array2 = array7;
												bool[] array8 = new bool[2] { true, false };
												bool[] array4 = array8;
												object obj6 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type3, text3, array7, null, null, array8, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												reliability = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj6, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 2;
												continue;
											}
											case 2:
											{
												Type type = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
												string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7301C9AA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0);
												ArrayList arrayList;
												int num7;
												object[] array = new object[2]
												{
													zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = arrayList2, num7 = num8 + 4, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
													DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1B0F1F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15)
												};
												object[] array2 = array;
												bool[] array3 = new bool[2] { true, false };
												bool[] array4 = array3;
												object obj4 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
												if (array4[0])
												{
													Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num7, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
												}
												chieuday = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj4, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
												num6 = 3;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
												{
													num6 = 7;
												}
												continue;
											}
											case 10:
												goto end_IL_1548;
											}
											goto IL_1540;
											continue;
											end_IL_1548:
											break;
										}
										break;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num12 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
								{
									num12 = 1;
								}
								while (true)
								{
									switch (num12)
									{
									default:
										if (num13 == 989)
										{
											num12 = num13;
											continue;
										}
										break;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num12 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
										{
											num12 = 2;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 12;
						case 1:
							obj3 = null;
							goto end_IL_0010;
						case 10:
						{
							vmMain dcMain4 = vmMain.DcMain;
							if (dcMain4 == null)
							{
								num3 = 3;
								continue;
							}
							obj2 = dcMain4.ListWall;
							goto IL_1e6b;
						}
						case 3:
							obj2 = null;
							goto IL_1e6b;
						case 22:
							{
								obj = null;
								break;
							}
							IL_1e6b:
							flag2 = obj2 != null;
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						flag = obj != null;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 15;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				flag4 = obj3 != null;
				num = 33;
			}
		}
	}

	public static void Bl8frjruw(object P_0, object P_1, decimal P_2)
	{
		int num = 8;
		PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoTuong> observableRangeCollection = default;
		bool flag = default;
		mol_SYS_Type.Wall item = default;
		IEnumerator enumerator = default;
		int num5 = default;
		mol_SYS_Type.Material vatLieu = default;
		object obj = default;
		mol_SYS_Type.VatLieuCauTaoTuong item2 = default;
		bool flag2 = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						vmHieuChinhTuong.DcHieuChinhTuong.ListVatLieuCauTao = observableRangeCollection;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 15;
						}
						continue;
					case 7:
						if (!flag)
						{
							num = 5;
							break;
						}
						goto case 3;
					case 2:
						item = new mol_SYS_Type.Wall((string)P_0, observableRangeCollection);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(P_1, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
							{
								num4 = 7;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 14)
									{
										if (num5 == 994)
										{
											goto IL_010e;
										}
										goto case 3;
									}
									vatLieu = new mol_SYS_Type.Material(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA0FD17 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP), nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1260093629 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb), N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A0472E8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP), nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A16EA6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb));
									num4 = 3;
									continue;
								case 0:
									observableRangeCollection.Add(item2);
									num4 = 4;
									continue;
								case 3:
									item2 = new mol_SYS_Type.VatLieuCauTaoTuong(vatLieu, N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE9716E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
									{
										num4 = 5;
									}
									continue;
								case 2:
									if (!flag2)
									{
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
										{
											num4 = 5;
										}
										continue;
									}
									goto case 1;
								case 4:
								case 6:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 2;
									continue;
								case 1:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num5 = 14;
									goto IL_010e;
								case 5:
									break;
									IL_010e:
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
								int num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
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
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
										{
											num6 = 2;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 2;
					case 3:
						vmMain.DcMain.ListWall = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Wall>();
						num3 = 4;
						continue;
					case 8:
						flag = vmMain.DcMain.ListWall == null;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 7;
						}
						continue;
					case 6:
						return;
					case 4:
					case 5:
						observableRangeCollection = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoTuong>();
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						vmMain.DcMain.ListWall.Add(item);
						num = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
						{
							num = 15;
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

	public static void A5esMl444(decimal P_0, decimal P_1)
	{
		int num = 4;
		mol_SYS_Type.Story item = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					object obj;
					switch (num3)
					{
					default:
						if (num2 == 12)
						{
							goto IL_00c5;
						}
						if (num2 == 993)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 0:
						goto end_IL_0010;
					case 2:
						vmMain.DcMain.ListStory.Add(item);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						if (flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto IL_00c5;
					case 1:
						return;
					case 4:
					{
						vmMain dcMain = vmMain.DcMain;
						if (dcMain == null)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						obj = dcMain.ListStory;
						break;
					}
					case 3:
						{
							obj = null;
							break;
						}
						IL_00c5:
						item = new mol_SYS_Type.Story(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P_0, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P_1, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 2;
						}
						continue;
					}
					flag = obj == null;
					num3 = 11;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
					{
						num3 = 5;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			vmMain.DcMain.ListStory = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Story>();
			num = 12;
		}
	}

	public static void GTiaNs9aF(object P_0, object P_1)
	{
		int num = 1;
		mol_SYS_Type.Slab item = default;
		PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoSan> observableRangeCollection = default;
		bool flag = default;
		IEnumerator enumerator = default;
		int num5 = default;
		mol_SYS_Type.VatLieuCauTaoSan item2 = default;
		mol_SYS_Type.Material vatLieu = default;
		object obj = default;
		bool flag3 = default;
		int num8 = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						goto case 3;
					case 4:
					case 12:
						item = new mol_SYS_Type.Slab((string)P_0, observableRangeCollection);
						num3 = 11;
						continue;
					case 8:
						vmMain.DcMain.ListSlab = vmMain.DcMain.ListSlab;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						flag = P_1 == null;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num3 = 0;
						}
						continue;
					case 10:
						vmMain.DcMain.ListSlab = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.Slab>();
						num = 9;
						break;
					case 2:
						return;
					case 6:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(P_1, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num4 = 7;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 14)
									{
										if (num5 == 994)
										{
											goto IL_0157;
										}
										goto case 6;
									}
									item2 = new mol_SYS_Type.VatLieuCauTaoSan(vatLieu, N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D469D1D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
									num4 = 2;
									continue;
								case 1:
								case 5:
									flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
									{
										num4 = 10;
									}
									continue;
								case 6:
									if (!flag3)
									{
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
										{
											num4 = 14;
										}
										continue;
									}
									goto case 4;
								case 3:
									vatLieu = new mol_SYS_Type.Material(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEA7E8E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP), nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBD67C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb), N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448C502 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP), nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1448C516 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb));
									num6 = 14;
									goto IL_0153;
								case 2:
									observableRangeCollection.Add(item2);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
									{
										num4 = 12;
									}
									continue;
								case 4:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num6 = 3;
									goto IL_0153;
								case 0:
									break;
									IL_0157:
									num4 = num5;
									continue;
									IL_0153:
									num5 = num6;
									goto IL_0157;
								}
								break;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
								{
									num7 = 3;
								}
								goto IL_03f4;
							}
							goto IL_0418;
							IL_03f4:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_03f0;
									}
									break;
								case 0:
									break;
								case 2:
									goto end_IL_03f4;
								case 1:
									goto end_IL_03f4;
								}
								goto IL_0418;
								IL_03f0:
								num7 = num8;
								continue;
								end_IL_03f4:
								break;
							}
							goto end_IL_03b7;
							IL_0418:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num7 = 1;
							}
							goto IL_03f4;
							end_IL_03b7:;
						}
						goto case 4;
					case 11:
						flag2 = vmMain.DcMain.ListSlab == null;
						num3 = 7;
						continue;
					case 3:
						observableRangeCollection = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.VatLieuCauTaoSan>();
						num3 = 6;
						continue;
					case 0:
						if (flag)
						{
							goto case 4;
						}
						num = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num = 19;
						}
						break;
					case 7:
						if (!flag2)
						{
							num3 = 5;
							continue;
						}
						goto case 10;
					case 5:
					case 9:
						vmMain.DcMain.ListSlab.Add(item);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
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

	public static void SKMerYqfr(object P_0)
	{
		int num = 18;
		checked
		{
			mol_SYS_Type.LiveLoad item = default;
			mol_SYS_Type.LiveLoad liveLoad2 = default;
			int num5 = default;
			int num6 = default;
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
							if (num2 != 26)
							{
								if (num2 == 1007)
								{
									goto end_IL_0014;
								}
								goto case 7;
							}
							item = liveLoad2;
							num3 = 14;
							continue;
						case 1:
						case 15:
							if (num5 > num6)
							{
								num3 = 5;
								continue;
							}
							goto case 13;
						case 5:
							return;
						case 13:
							liveLoad2 = new mol_SYS_Type.LiveLoad();
							num3 = 6;
							continue;
						case 14:
							vmMain.DcMain.ListLiveLoad.Add(item);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 23;
							}
							continue;
						case 8:
							num5 = 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
							{
								num3 = 14;
							}
							continue;
						case 0:
							num5++;
							num3 = 15;
							continue;
						case 2:
							vmMain.DcMain.ListLiveLoad.Clear();
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
							{
								num3 = 19;
							}
							continue;
						case 18:
							flag = vmMain.DcMain.ListLiveLoad == null;
							num = 17;
							break;
						case 4:
							vmMain.DcMain.ListLiveLoad = new PropertyChangedBase.ObservableRangeCollection<mol_SYS_Type.LiveLoad>();
							num3 = 2;
							continue;
						case 11:
							num6 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(P_0, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1;
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num3 = 8;
							}
							continue;
						case 17:
							if (flag)
							{
								num3 = 4;
								continue;
							}
							goto case 2;
						case 6:
						{
							mol_SYS_Type.LiveLoad liveLoad3 = liveLoad2;
							Type type2 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text2 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6EE0A38A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea);
							ArrayList arrayList;
							int num4;
							object[] array5 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359C4781 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c)
							};
							object[] array2 = array5;
							bool[] array6 = new bool[2] { true, false };
							bool[] array4 = array6;
							object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type2, text2, array5, null, null, array6, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad3.ID = qaOFMITT1HBka5oL4OEA.DwUTAOlWLtI(obj2, qaOFMITT1HBka5oL4OEA.uutTTZ4ABwv);
							num3 = 16;
							continue;
						}
						case 16:
						{
							mol_SYS_Type.LiveLoad liveLoad9 = liveLoad2;
							Type type8 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text8 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B3F14 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
							ArrayList arrayList;
							int num4;
							object[] array17 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6D7CA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f)
							};
							object[] array2 = array17;
							bool[] array18 = new bool[2] { true, false };
							bool[] array4 = array18;
							object obj8 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type8, text8, array17, null, null, array18, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad9.TenKhuVuc = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj8, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num3 = 7;
							continue;
						}
						case 7:
						{
							mol_SYS_Type.LiveLoad liveLoad8 = liveLoad2;
							Type type7 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text7 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D06256 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763);
							ArrayList arrayList;
							int num4;
							object[] array15 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB6D720 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f)
							};
							object[] array2 = array15;
							bool[] array16 = new bool[2] { true, false };
							bool[] array4 = array16;
							object obj7 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type7, text7, array15, null, null, array16, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad8.PhanLoai = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj7, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num = 19;
							break;
						}
						case 19:
						{
							mol_SYS_Type.LiveLoad liveLoad7 = liveLoad2;
							Type type6 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text6 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x171EF37B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c);
							ArrayList arrayList;
							int num4;
							object[] array13 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E9A8B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911)
							};
							object[] array2 = array13;
							bool[] array14 = new bool[2] { true, false };
							bool[] array4 = array14;
							object obj6 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type6, text6, array13, null, null, array14, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad7.TaiPhanBoTieuChuan = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(obj6, nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num3 = 9;
							continue;
						}
						case 9:
						{
							mol_SYS_Type.LiveLoad liveLoad6 = liveLoad2;
							Type type5 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text5 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47207DB4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7);
							ArrayList arrayList;
							int num4;
							object[] array11 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211528D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b)
							};
							object[] array2 = array11;
							bool[] array12 = new bool[2] { true, false };
							bool[] array4 = array12;
							object obj5 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type5, text5, array11, null, null, array12, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad6.HSDoTinCay = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(obj5, nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num3 = 3;
							continue;
						}
						case 3:
						{
							mol_SYS_Type.LiveLoad liveLoad5 = liveLoad2;
							Type type4 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text4 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABA6CA9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449);
							ArrayList arrayList;
							int num4;
							object[] array9 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDBD6A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27)
							};
							object[] array2 = array9;
							bool[] array10 = new bool[2] { true, false };
							bool[] array4 = array10;
							object obj4 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type4, text4, array9, null, null, array10, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad5.PhanDaiHan = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(obj4, nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num3 = 10;
							continue;
						}
						case 10:
						{
							mol_SYS_Type.LiveLoad liveLoad4 = liveLoad2;
							Type type3 = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F26E988 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321);
							ArrayList arrayList;
							int num4;
							object[] array7 = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x74BA3395 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b)
							};
							object[] array2 = array7;
							bool[] array8 = new bool[2] { true, false };
							bool[] array4 = array8;
							object obj3 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type3, text3, array7, null, null, array8, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad4.TaiPhanBoTinhToan = nVfV3ZTwuug4uLJWA4gh.DwUTAOlWLtI(obj3, nVfV3ZTwuug4uLJWA4gh.r0lTwCqB1xb);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
							{
								num3 = 12;
							}
							continue;
						}
						case 12:
						{
							mol_SYS_Type.LiveLoad liveLoad = liveLoad2;
							Type type = kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(clsKCS_DATA_Tag_v2).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln);
							string text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1540A67D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566);
							ArrayList arrayList;
							int num4;
							object[] array = new object[2]
							{
								zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList = (ArrayList)P_0, num4 = num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp),
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111B3AE2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290)
							};
							object[] array2 = array;
							bool[] array3 = new bool[2] { true, false };
							bool[] array4 = array3;
							object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(null, type, text, array, null, null, array3, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (array4[0])
							{
								Yrj7lpTwjRfe7n1G3wya.DwUTAOlWLtI(arrayList, num4, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(array2[0], BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), Yrj7lpTwjRfe7n1G3wya.yu2Tw5QAQJ2);
							}
							liveLoad.KyHieuKhuVuc = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(obj, N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
							num = 26;
							break;
						}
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
	}

	internal static bool uBEGNnTe99dlEd6vIsQA()
	{
		return XFPDlvTehb8D5u47r3J0 == null;
	}

	internal static nb4tgGYeNYYeoA1SSu ocnrxFTejOtyHD1KChAM()
	{
		return XFPDlvTehb8D5u47r3J0;
	}
}
