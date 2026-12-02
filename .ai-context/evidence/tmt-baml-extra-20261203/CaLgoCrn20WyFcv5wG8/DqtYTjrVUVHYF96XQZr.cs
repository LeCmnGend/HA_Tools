using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media.Imaging;
using System.Xml.Linq;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;

namespace CaLgoCrn20WyFcv5wG8;

[StandardModule]
internal sealed class DqtYTjrVUVHYF96XQZr
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<(int Width, int Height)> _0024Builder;

		internal string _0024VB_0024Local_url;

		internal HttpClient _0024VB_0024ResumableLocal_http_00240;

		internal byte[] _0024VB_0024ResumableLocal_bytes_00241;

		internal MemoryStream _0024VB_0024ResumableLocal_ms_00242;

		internal BitmapImage _0024VB_0024ResumableLocal_bmp_00243;

		internal TaskAwaiter<byte[]> _0024A0;

		internal static VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync CiUUZQw36yIF9qPiynCe;

		public VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
			{
				num = 6;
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
			int num15 = default;
			int num7 = default;
			TaskAwaiter<byte[]> awaiter = default;
			int num10 = default;
			(int, int) result2 = default;
			int num12 = default;
			int num13 = default;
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
								goto case 3;
							}
							return;
						case 2:
							try
							{
								int num5;
								if (num4 != -3)
								{
									num5 = 2;
									goto IL_0070;
								}
								goto IL_00c1;
								IL_00c1:
								num5 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
								{
									num5 = 1;
								}
								goto IL_0070;
								IL_0070:
								while (true)
								{
									switch (num5)
									{
									default:
										if (num15 == 14 || num15 != 994)
										{
											break;
										}
										goto IL_006c;
									case 0:
									case 3:
										break;
									case 2:
									case 4:
										if (num4 == 0)
										{
											num15 = 14;
											goto IL_006c;
										}
										goto case 5;
									case 5:
									case 6:
										_0024VB_0024ResumableLocal_http_00240 = new HttpClient();
										num5 = 3;
										continue;
									case 1:
										{
											try
											{
												int num6;
												if (num4 != -3)
												{
													num6 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
													{
														num6 = 13;
													}
													goto IL_0186;
												}
												goto IL_035a;
												IL_0186:
												while (true)
												{
													int num8;
													switch (num6)
													{
													default:
													{
														if (num7 != 28)
														{
															if (num7 == 1008)
															{
																goto IL_0182;
															}
															goto case 0;
														}
														ref AsyncTaskMethodBuilder<(int Width, int Height)> reference = ref _0024Builder;
														VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync stateMachine = this;
														reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
														num6 = 16;
														continue;
													}
													case 11:
														_0024VB_0024ResumableLocal_ms_00242 = new MemoryStream(_0024VB_0024ResumableLocal_bytes_00241);
														num6 = 8;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
														{
															num6 = 0;
														}
														continue;
													case 16:
														return;
													case 3:
														if (awaiter.IsCompleted)
														{
															num8 = 12;
															goto IL_017e;
														}
														goto case 6;
													case 4:
														_0024A0 = default;
														num6 = 23;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
														{
															num6 = 8;
														}
														continue;
													case 2:
														return;
													case 1:
													case 7:
														num4 = (_0024State = -1);
														num6 = 10;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
														{
															num6 = 26;
														}
														continue;
													case 15:
													case 18:
														break;
													case 17:
														_0024A0 = awaiter;
														num8 = 28;
														goto IL_017e;
													case 10:
														awaiter = _0024A0;
														num6 = 4;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
														{
															num6 = 4;
														}
														continue;
													case 5:
													case 9:
													case 19:
														awaiter = ofIEWuTkxlMmQ7vnmplk.DwUTAOlWLtI(_0024VB_0024ResumableLocal_http_00240, _0024VB_0024Local_url, ofIEWuTkxlMmQ7vnmplk.XcQTk41nj7Y).GetAwaiter();
														num6 = 3;
														continue;
													case 13:
													case 14:
														if (num4 == 0)
														{
															goto case 1;
														}
														num6 = 19;
														continue;
													case 6:
														num4 = (_0024State = 0);
														num6 = 17;
														continue;
													case 8:
													case 12:
													case 20:
													{
														byte[] result = awaiter.GetResult();
														awaiter = default;
														_0024VB_0024ResumableLocal_bytes_00241 = result;
														num6 = 12;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
														{
															num6 = 11;
														}
														continue;
													}
													case 0:
														{
															try
															{
																_0024VB_0024ResumableLocal_bmp_00243 = new BitmapImage();
																int num9 = 6;
																while (true)
																{
																	switch (num9)
																	{
																	default:
																		if (num10 != 14)
																		{
																			if (num10 == 994)
																			{
																				goto IL_0488;
																			}
																			goto case 3;
																		}
																		result2 = (EUCUeGT2PBrMHm0iCToq.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, EUCUeGT2PBrMHm0iCToq.s8LT2S1sm32), qlsY1XT2zemuAWZ0dMd4.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, qlsY1XT2zemuAWZ0dMd4.ysJTKAkD31n));
																		num9 = 8;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
																		{
																			num9 = 0;
																		}
																		continue;
																	case 5:
																		PSCQYLTEYTMYVRMrWNit.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, PSCQYLTEYTMYVRMrWNit.dkxTEmWktJy);
																		num10 = 14;
																		goto IL_0488;
																	case 2:
																		xPIVj2TEcuFf1MdrstmW.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, _0024VB_0024ResumableLocal_ms_00242, xPIVj2TEcuFf1MdrstmW.zg5TEEdi3kt);
																		num9 = 1;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
																		{
																			num9 = 10;
																		}
																		continue;
																	case 3:
																		SiG9bjTEpJM1uFc0Blk4.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, BitmapCacheOption.OnLoad, SiG9bjTEpJM1uFc0Blk4.w4ATEVQXviM);
																		num9 = 4;
																		continue;
																	case 6:
																		weddDOTE2N34l1JyDjkS.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, weddDOTE2N34l1JyDjkS.lRvTEKFu3dO);
																		num9 = 3;
																		continue;
																	case 4:
																		B2aZSmTEnOlPLVkeO9QD.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, BitmapCreateOptions.IgnoreColorProfile, B2aZSmTEnOlPLVkeO9QD.y7CTE0P3JEt);
																		num9 = 2;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
																		{
																			num9 = 13;
																		}
																		continue;
																	case 1:
																		Y69Ey8TED6MXBrdLui0O.DwUTAOlWLtI(_0024VB_0024ResumableLocal_bmp_00243, Y69Ey8TED6MXBrdLui0O.rsNTERqihtZ);
																		num9 = 5;
																		continue;
																	case 0:
																		break;
																		IL_0488:
																		num9 = num10;
																		continue;
																	}
																	break;
																}
															}
															finally
															{
																if (num4 < 0)
																{
																	int num11 = 1;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
																	{
																		num11 = 6;
																	}
																	while (true)
																	{
																		switch (num11)
																		{
																		default:
																			if (num12 == 992)
																			{
																				num11 = num12;
																				continue;
																			}
																			goto end_IL_0626;
																		case 4:
																			goto end_IL_0626;
																		case 1:
																			if (_0024VB_0024ResumableLocal_ms_00242 == null)
																			{
																				num11 = 10;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
																				{
																					num11 = 4;
																				}
																				continue;
																			}
																			break;
																		case 0:
																			break;
																		case 2:
																			goto end_IL_0626;
																		case 3:
																			goto end_IL_0626;
																		}
																		cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_ms_00242, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																		num11 = 2;
																		continue;
																		end_IL_0626:
																		break;
																	}
																}
															}
															goto end_IL_0186;
														}
														IL_017e:
														num7 = num8;
														goto IL_0182;
														IL_0182:
														num6 = num7;
														continue;
													}
													goto IL_035a;
													continue;
													end_IL_0186:
													break;
												}
												goto end_IL_014c;
												IL_035a:
												num4 = (_0024State = -1);
												num6 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
												{
													num6 = 24;
												}
												goto IL_0186;
												end_IL_014c:;
											}
											finally
											{
												if (num4 >= 0)
												{
													num13 = 4;
													goto IL_06ec;
												}
												goto IL_0794;
												IL_0794:
												int num14;
												if (_0024VB_0024ResumableLocal_http_00240 != null)
												{
													num14 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
													{
														num14 = 0;
													}
													goto IL_06f0;
												}
												goto end_IL_06cc;
												IL_06ec:
												num14 = num13;
												goto IL_06f0;
												IL_06f0:
												while (true)
												{
													switch (num14)
													{
													case 4:
														goto end_IL_06cc;
													case 1:
														cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_http_00240, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
														num14 = 8;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
														{
															num14 = 0;
														}
														continue;
													case 0:
														goto end_IL_06cc;
													case 3:
														goto IL_0794;
													case 2:
														goto end_IL_06cc;
													}
													break;
												}
												if (num13 == 992)
												{
													goto IL_06ec;
												}
												end_IL_06cc:;
											}
											goto end_IL_0070;
										}
										IL_006c:
										num5 = num15;
										continue;
									}
									goto IL_00c1;
									continue;
									end_IL_0070:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception exception = ex;
								int num16 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num16 = 10;
								}
								while (true)
								{
									switch (num16)
									{
									default:
										if (num17 != 10)
										{
											if (num17 == 990)
											{
												goto IL_07fa;
											}
											goto case 1;
										}
										_0024Builder.SetException(exception);
										num16 = 2;
										break;
									case 1:
										_0024State = -2;
										num17 = 10;
										goto IL_07fa;
									case 2:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num16 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
										{
											num16 = 8;
										}
										break;
									case 0:
										return;
										IL_07fa:
										num16 = num17;
										break;
									}
								}
							}
							goto case 1;
						case 3:
							num4 = _0024State;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							break;
						case 1:
							num4 = (_0024State = -2);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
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
				_0024Builder.SetResult(result2);
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
				{
					num = 7;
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

		static VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool g237Wmw3O6kXwRjvcvcE()
		{
			return CiUUZQw36yIF9qPiynCe == null;
		}

		internal static VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync CMnoaXw3QBGBSOJrmAEl()
		{
			return CiUUZQw36yIF9qPiynCe;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<XAttribute, bool> _0024I5_002D0;

		internal static _Closure_0024__ QaPPhyw3GrSenXNXrDse;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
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
						case 3:
							return;
						case 1:
							_0024I = new _Closure_0024__();
							num3 = 3;
							continue;
						case 0:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							goto end_IL_0010;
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
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 9;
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
		internal bool _Lambda_0024__5_002D0(XAttribute a)
		{
			int num = 2;
			bool result = default;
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
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(ijsQTYTVuE3HHuPLs46b.DwUTAOlWLtI(YmhG7ATEtfKqYnL5Eof8.DwUTAOlWLtI(a, YmhG7ATEtfKqYnL5Eof8.P6jTEqJNxLW), ijsQTYTVuE3HHuPLs46b.RXFTVCcXB69), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755ADCC6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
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

		internal static bool u4AnsJw3JxCKO0Ukv3Ka()
		{
			return QaPPhyw3GrSenXNXrDse == null;
		}

		internal static _Closure_0024__ G1DUy4w3FdyvELNjZWIX()
		{
			return QaPPhyw3GrSenXNXrDse;
		}
	}

	internal static DqtYTjrVUVHYF96XQZr XK9CTkwy44h6owFUp4gY;

	public static string rQFr0c2vWL(object P_0)
	{
		int num = 1;
		string result = default;
		int num4 = default;
		bool flag2 = default;
		int num7 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					if (num == 992)
					{
						goto end_IL_0014;
					}
					goto case 1;
				case 3:
					result = null;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
					{
						num2 = 4;
					}
					continue;
				case 0:
					try
					{
						bool flag = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(P_0, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2D47D51B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
						int num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 14;
						}
						while (true)
						{
							int num5;
							switch (num3)
							{
							case 3:
								break;
							default:
								if (num4 != 14 && num4 == 994)
								{
									goto IL_00c0;
								}
								goto end_IL_0064;
							case 4:
								if (flag2)
								{
									num3 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
									{
										num3 = 0;
									}
									continue;
								}
								break;
							case 0:
								result = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(KDQN7wTVo7sWouiIWqd0.DwUTAOlWLtI(P_0, new string[1] { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2854A97E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0) }, StringSplitOptions.None, KDQN7wTVo7sWouiIWqd0.xnyTVIE8s16)[1], new char[1] { '?' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu)[0];
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
								{
									num3 = 6;
								}
								continue;
							case 1:
								result = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(KDQN7wTVo7sWouiIWqd0.DwUTAOlWLtI(P_0, new string[1] { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9A5495 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54) }, StringSplitOptions.None, KDQN7wTVo7sWouiIWqd0.xnyTVIE8s16)[1], new char[1] { '&' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu)[0];
								num5 = 14;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
								{
									num5 = 8;
								}
								goto IL_00bc;
							case 6:
								goto end_IL_0064;
							case 2:
								flag2 = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(P_0, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EBB503 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
								num5 = 4;
								goto IL_00bc;
							case 5:
								{
									if (flag)
									{
										num3 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
										{
											num3 = 1;
										}
										continue;
									}
									goto case 2;
								}
								IL_00c0:
								num3 = num4;
								continue;
								IL_00bc:
								num4 = num5;
								goto IL_00c0;
							}
							break;
						}
						goto case 3;
						end_IL_0064:;
					}
					catch (Exception ex)
					{
						Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
						int num6 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num6 = 1;
						}
						while (true)
						{
							switch (num6)
							{
							case 0:
								goto end_IL_02bc;
							default:
								if (num7 == 989)
								{
									num6 = num7;
									continue;
								}
								break;
							case 1:
								break;
							}
							OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
							num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
							{
								num6 = 6;
							}
							continue;
							end_IL_02bc:
							break;
						}
						goto case 3;
					}
					break;
				case 1:
					num2 = 9;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
				case 4:
					break;
				}
				return result;
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static string aYCrcAVUES(object P_0)
	{
		int num = 1;
		FlowDocument flowDocument = default;
		TextRange textRange = default;
		MemoryStream memoryStream = default;
		int num5 = default;
		string result = default;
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
						switch (num2)
						{
						case 992:
							break;
						default:
							goto end_IL_0010;
						case 11:
							goto IL_022c;
						}
						break;
					case 1:
						flowDocument = new FlowDocument();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						goto end_IL_0010;
					case 0:
						ogklCDTVhxoxOwd20FE8.DwUTAOlWLtI(flowDocument, ogklCDTVhxoxOwd20FE8.iE6TV9gfEC3).Add(new Paragraph(new Run((string)P_0)));
						num3 = 4;
						continue;
					case 2:
						try
						{
							xUAXafTVjiKDtqk7fQtj.DwUTAOlWLtI(textRange, memoryStream, DataFormats.Xaml, xUAXafTVjiKDtqk7fQtj.DGpTV5rxbAk);
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num4 = 4;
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
								case 1:
									result = aWW3t0TZlKcMUdyF9H61.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ), RnBrKTTTn7XSu1FBw1fX.DwUTAOlWLtI(memoryStream, RnBrKTTTn7XSu1FBw1fX.PxZTT0ObbFq), aWW3t0TZlKcMUdyF9H61.TWeTZWKrJa2);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
									{
										num4 = 1;
									}
									continue;
								case 0:
									break;
								}
								break;
							}
						}
						finally
						{
							int num6;
							if (memoryStream == null)
							{
								num6 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
								{
									num6 = 1;
								}
								goto IL_01aa;
							}
							goto IL_01f2;
							IL_01aa:
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										goto IL_01a6;
									}
									goto end_IL_01aa;
								case 2:
									goto end_IL_01aa;
								case 0:
									break;
								case 1:
									goto end_IL_01aa;
								}
								goto IL_01f2;
								IL_01a6:
								num6 = num7;
								continue;
								end_IL_01aa:
								break;
							}
							goto end_IL_0171;
							IL_01f2:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(memoryStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num6 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
							{
								num6 = 1;
							}
							goto IL_01aa;
							end_IL_0171:;
						}
						goto case 3;
					case 3:
						{
							return result;
						}
						IL_022c:
						memoryStream = new MemoryStream();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 2;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			textRange = new TextRange(ojeuOcTpQtQlI0ZCI9E4.DwUTAOlWLtI(flowDocument, ojeuOcTpQtQlI0ZCI9E4.KVFTpG5RtJu), de9JcBTpJ3TCAXia9Dgi.DwUTAOlWLtI(flowDocument, de9JcBTpJ3TCAXia9Dgi.PQfTpFD9GqW));
			num = 11;
		}
	}

	public static string Q90rEmnED1(object P_0)
	{
		int num = 2;
		TextRange textRange = default;
		string result = default;
		MemoryStream memoryStream = default;
		int num4 = default;
		int num6 = default;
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
					goto case 3;
				case 2:
					textRange = new TextRange(ojeuOcTpQtQlI0ZCI9E4.DwUTAOlWLtI(XJFMwNTVHdrU17m1OdCX.DwUTAOlWLtI(P_0, XJFMwNTVHdrU17m1OdCX.I4jTVNaLJOy), ojeuOcTpQtQlI0ZCI9E4.KVFTpG5RtJu), de9JcBTpJ3TCAXia9Dgi.DwUTAOlWLtI(XJFMwNTVHdrU17m1OdCX.DwUTAOlWLtI(P_0, XJFMwNTVHdrU17m1OdCX.I4jTVNaLJOy), de9JcBTpJ3TCAXia9Dgi.PQfTpFD9GqW));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
					{
						num2 = 1;
					}
					break;
				case 0:
					return result;
				case 3:
					try
					{
						xUAXafTVjiKDtqk7fQtj.DwUTAOlWLtI(textRange, memoryStream, DataFormats.Xaml, xUAXafTVjiKDtqk7fQtj.DGpTV5rxbAk);
						int num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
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
								result = aWW3t0TZlKcMUdyF9H61.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ), RnBrKTTTn7XSu1FBw1fX.DwUTAOlWLtI(memoryStream, RnBrKTTTn7XSu1FBw1fX.PxZTT0ObbFq), aWW3t0TZlKcMUdyF9H61.TWeTZWKrJa2);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
								{
									num3 = 1;
								}
								continue;
							case 1:
								break;
							}
							break;
						}
					}
					finally
					{
						if (memoryStream != null)
						{
							int num5 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num5 = 4;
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
								case 0:
									break;
								case 1:
									goto end_IL_0175;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(memoryStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num5 = 2;
								}
								continue;
								end_IL_0175:
								break;
							}
						}
					}
					goto case 0;
				case 1:
					memoryStream = new MemoryStream();
					num2 = 3;
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public static void rsWrDgYTpK(object P_0, object P_1)
	{
		int num = 5;
		MemoryStream memoryStream = default;
		TextRange textRange = default;
		FlowDocument flowDocument = default;
		int num5 = default;
		int num7 = default;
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
						if (num2 != 14)
						{
							if (num2 == 995)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						memoryStream = new MemoryStream(TbPadyT5t7tc8uJHYFaa.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ), (string)P_1, TbPadyT5t7tc8uJHYFaa.rReT5qtYElc));
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
						textRange = new TextRange(ojeuOcTpQtQlI0ZCI9E4.DwUTAOlWLtI(flowDocument, ojeuOcTpQtQlI0ZCI9E4.KVFTpG5RtJu), de9JcBTpJ3TCAXia9Dgi.DwUTAOlWLtI(flowDocument, de9JcBTpJ3TCAXia9Dgi.PQfTpFD9GqW));
						num = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num = 14;
						}
						break;
					case 1:
					case 6:
						OXav3OTV1kahxUhlpeUP.DwUTAOlWLtI(P_0, flowDocument, OXav3OTV1kahxUhlpeUP.E4STVZXgghC);
						num = 7;
						break;
					case 2:
						try
						{
							NCo3UATpl2o16cDaQPAG.DwUTAOlWLtI(textRange, memoryStream, DataFormats.Xaml, NCo3UATpl2o16cDaQPAG.DgLTpWg7Zeo);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num4 = 4;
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
						finally
						{
							if (memoryStream != null)
							{
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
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
									case 0:
										break;
									case 1:
										goto end_IL_019c;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(memoryStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
									{
										num6 = 4;
									}
									continue;
									end_IL_019c:
									break;
								}
							}
						}
						goto case 1;
					case 7:
						return;
					case 5:
						flowDocument = new FlowDocument();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
						{
							num3 = 7;
						}
						continue;
					case 0:
						if (!flag)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 3;
					case 4:
						flag = !NuSrOaTI75W0kaGGQeND.DwUTAOlWLtI((string)P_1, NuSrOaTI75W0kaGGQeND.zcgTIyQ66Ng);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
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
		}
	}

	public static string sPRrRkEKoM(object P_0)
	{
		int num = 1;
		IEnumerator<XNode> enumerator = default;
		XDocument xDocument = default;
		int num5 = default;
		XNode current = default;
		StringBuilder stringBuilder = default;
		bool flag2 = default;
		int num7 = default;
		bool flag = default;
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
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						try
						{
							enumerator = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(WErQmmTV7tDY4g3QdUJh.DwUTAOlWLtI(xDocument, WErQmmTV7tDY4g3QdUJh.SetTVyeTPqT), VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num4 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_00cf;
										}
										goto case 2;
									}
									xMurY6VKU4(current, stringBuilder);
									num4 = 4;
									continue;
								case 3:
									if (!flag2)
									{
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
										{
											num4 = 0;
										}
										continue;
									}
									goto case 0;
								case 2:
								case 4:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 3;
									continue;
								case 0:
									current = enumerator.Current;
									num5 = 12;
									goto IL_00cf;
								case 1:
									break;
									IL_00cf:
									num4 = num5;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num6 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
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
										goto end_IL_01d4;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
									{
										num6 = 1;
									}
									continue;
									end_IL_01d4:
									break;
								}
							}
						}
						goto case 3;
					case 8:
						break;
					case 1:
						flag = jib1rxTHkvn5Wp73CXKY.DwUTAOlWLtI((string)P_0, jib1rxTHkvn5Wp73CXKY.dA3TH3bjJMM);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 2;
						}
						continue;
					case 7:
						xDocument = m0OndmTVx9VTatAlBP5k.DwUTAOlWLtI((string)P_0, m0OndmTVx9VTatAlBP5k.CoCTV47XKvK);
						num3 = 8;
						continue;
					case 2:
					case 5:
					case 6:
						return result;
					case 4:
						result = "";
						num3 = 5;
						continue;
					case 0:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						goto case 7;
					case 3:
						result = x31ys6TNxxJZmopfgNa4.DwUTAOlWLtI(stringBuilder, x31ys6TNxxJZmopfgNa4.LQCTN4o4hwn);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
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
				continue;
				end_IL_0010:
				break;
			}
			stringBuilder = new StringBuilder();
			num = 15;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
			{
				num = 5;
			}
		}
	}

	private static void xMurY6VKU4(object P_0, object P_1)
	{
		int num = 74;
		IEnumerator<XNode> enumerator7 = default;
		XElement xElement = default;
		int num34 = default;
		XNode current7 = default;
		bool flag10 = default;
		int num36 = default;
		bool flag = default;
		string text = default;
		uint num5 = default;
		IEnumerator<XNode> enumerator8 = default;
		int num38 = default;
		bool flag11 = default;
		XNode current8 = default;
		int num40 = default;
		IEnumerator<XNode> enumerator = default;
		int num7 = default;
		XNode current = default;
		bool flag2 = default;
		int num10 = default;
		bool flag8 = default;
		XAttribute xAttribute = default;
		IEnumerator<XNode> enumerator6 = default;
		XNode current6 = default;
		bool flag9 = default;
		int num32 = default;
		IEnumerator<XNode> enumerator5 = default;
		int num25 = default;
		bool flag7 = default;
		XNode current5 = default;
		int num27 = default;
		IEnumerator<XElement> enumerator4 = default;
		int num21 = default;
		bool flag6 = default;
		XElement current4 = default;
		int num23 = default;
		bool flag5 = default;
		IEnumerator<XNode> enumerator3 = default;
		int num16 = default;
		XNode current3 = default;
		bool flag4 = default;
		int num19 = default;
		IEnumerator<XNode> enumerator2 = default;
		int num12 = default;
		XNode current2 = default;
		bool flag3 = default;
		int num14 = default;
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
						if (num2 != 103)
						{
							if (num2 == 1084)
							{
								goto end_IL_0014;
							}
							goto case 31;
						}
						goto case 2;
					case 47:
						try
						{
							enumerator7 = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num33 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num33 = 7;
							}
							while (true)
							{
								switch (num33)
								{
								default:
									if (num34 == 12)
									{
										goto case 1;
									}
									if (num34 == 992)
									{
										goto IL_01ff;
									}
									goto case 4;
								case 3:
									current7 = enumerator7.Current;
									num33 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
									{
										num33 = 10;
									}
									continue;
								case 0:
									xMurY6VKU4(current7, P_1);
									num34 = 12;
									goto IL_01ff;
								case 1:
									flag10 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator7, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num33 = 4;
									continue;
								case 4:
									if (!flag10)
									{
										num33 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
										{
											num33 = 3;
										}
										continue;
									}
									goto case 3;
								case 2:
									break;
									IL_01ff:
									num33 = num34;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator7 != null)
							{
								int num35 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
								{
									num35 = 1;
								}
								while (true)
								{
									switch (num35)
									{
									default:
										if (num36 == 989)
										{
											num35 = num36;
											continue;
										}
										break;
									case 1:
										break;
									case 0:
										goto end_IL_0303;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator7, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num35 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num35 = 0;
									}
									continue;
									end_IL_0303:
									break;
								}
							}
						}
						goto case 19;
					case 62:
					case 87:
						flag = P_0 is XText;
						num3 = 81;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 93;
						}
						continue;
					case 68:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F27A72E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 24;
							continue;
						}
						goto case 59;
					case 30:
						if (num5 != 2377171085u)
						{
							num3 = 78;
							continue;
						}
						goto case 34;
					case 2:
					case 8:
					case 23:
					case 24:
					case 40:
					case 50:
					case 61:
					case 66:
					case 69:
					case 75:
					case 77:
					case 80:
					case 82:
						num3 = 15;
						continue;
					case 41:
						return;
					case 52:
						try
						{
							enumerator8 = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num37 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num37 = 4;
							}
							while (true)
							{
								switch (num37)
								{
								default:
									if (num38 != 12)
									{
										if (num38 == 992)
										{
											goto IL_04ad;
										}
										goto case 0;
									}
									goto case 4;
								case 0:
									if (!flag11)
									{
										num37 = 3;
										continue;
									}
									break;
								case 1:
									xMurY6VKU4(current8, P_1);
									num38 = 12;
									goto IL_04ad;
								case 4:
									flag11 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator8, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num37 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
									{
										num37 = 5;
									}
									continue;
								case 2:
									break;
								case 3:
									goto end_IL_04b1;
									IL_04ad:
									num37 = num38;
									continue;
								}
								current8 = enumerator8.Current;
								num37 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
								{
									num37 = 1;
								}
								continue;
								end_IL_04b1:
								break;
							}
						}
						finally
						{
							int num39;
							if (enumerator8 == null)
							{
								num39 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
								{
									num39 = 2;
								}
								goto IL_05c6;
							}
							goto IL_060e;
							IL_05c6:
							while (true)
							{
								switch (num39)
								{
								default:
									if (num40 == 990)
									{
										goto IL_05c2;
									}
									goto end_IL_05c6;
								case 2:
									goto end_IL_05c6;
								case 0:
									break;
								case 1:
									goto end_IL_05c6;
								}
								goto IL_060e;
								IL_05c2:
								num39 = num40;
								continue;
								end_IL_05c6:
								break;
							}
							goto end_IL_058e;
							IL_060e:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator8, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num39 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num39 = 1;
							}
							goto IL_05c6;
							end_IL_058e:;
						}
						goto case 28;
					case 33:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8719A60 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							goto case 2;
						}
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 17;
						}
						continue;
					case 26:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B8C982 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 56;
						continue;
					case 53:
						return;
					case 91:
						num5 = _003CPrivateImplementationDetails_003E_007B6B7B14D3_002DAED5_002D125A_002D8930_002DD1D00661B6EB_007D.ComputeStringHash(text);
						num3 = 83;
						continue;
					case 10:
					case 36:
						if (num5 <= 2371348074u)
						{
							num3 = 38;
							continue;
						}
						goto case 30;
					case 5:
						return;
					case 21:
						return;
					case 25:
						return;
					case 46:
						return;
					case 56:
						return;
					case 63:
						return;
					case 90:
						return;
					case 92:
						return;
					case 95:
						return;
					case 11:
					case 57:
						if (num5 != 2171296205u)
						{
							num3 = 61;
							continue;
						}
						goto case 29;
					case 32:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9A5633 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 90;
						continue;
					case 17:
					case 18:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3F27A7B0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 5;
						continue;
					case 79:
						try
						{
							enumerator = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num6 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num6 = 4;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 != 12)
									{
										if (num7 == 992)
										{
											goto IL_084d;
										}
										goto case 4;
									}
									xMurY6VKU4(current, P_1);
									num6 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num6 = 1;
									}
									continue;
								case 4:
									if (!flag2)
									{
										num6 = 2;
										continue;
									}
									goto case 0;
								case 1:
								case 3:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num6 = 4;
									continue;
								case 0:
								{
									current = enumerator.Current;
									int num8 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
									{
										num8 = 12;
									}
									num7 = num8;
									goto IL_084d;
								}
								case 2:
									break;
									IL_084d:
									num6 = num7;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator != null)
							{
								int num9 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
								{
									num9 = 6;
								}
								while (true)
								{
									switch (num9)
									{
									default:
										if (num10 == 989)
										{
											num9 = num10;
											continue;
										}
										break;
									case 0:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num9 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num9 = 0;
										}
										continue;
									case 1:
										break;
									}
									break;
								}
							}
						}
						goto case 54;
					case 93:
						if (flag)
						{
							num3 = 35;
							continue;
						}
						return;
					case 35:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, zvuMOjTV240H6ZMcqyE4.DwUTAOlWLtI(Boq9IQTVDAJ35B7od4CX.DwUTAOlWLtI((XText)P_0, Boq9IQTVDAJ35B7od4CX.JqETVRnZI5n), zvuMOjTV240H6ZMcqyE4.zcmTVKplcXS), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 4;
						continue;
					case 43:
					case 64:
						if (num5 != 2371348074u)
						{
							num3 = 75;
							continue;
						}
						goto case 49;
					case 94:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -786492957 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 46;
						}
						continue;
					case 72:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2FAC140 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 80;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
							{
								num3 = 28;
							}
							continue;
						}
						goto case 22;
					case 9:
					case 39:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x8719AE6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 84;
						continue;
					case 70:
					case 81:
						if (num5 != 1314851130)
						{
							num3 = 95;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
							{
								num3 = 69;
							}
							continue;
						}
						goto case 33;
					case 73:
						if (!flag8)
						{
							num3 = 87;
							continue;
						}
						goto case 55;
					case 0:
						if (num5 != 1165397398)
						{
							num3 = 38;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
							{
								num3 = 70;
							}
							continue;
						}
						goto case 72;
					case 13:
					case 88:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, zvuMOjTV240H6ZMcqyE4.DwUTAOlWLtI(uOrBRcTVBnUaHcul0ZcA.DwUTAOlWLtI(xElement, uOrBRcTVBnUaHcul0ZcA.csaTVbnTpV3), zvuMOjTV240H6ZMcqyE4.zcmTVKplcXS), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 53;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 51;
						}
						continue;
					case 1:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6CFCC1E5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 52;
						continue;
					case 29:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359D0FAF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							goto case 2;
						}
						num3 = 85;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 45;
						}
						continue;
					case 55:
						xElement = (XElement)P_0;
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 86;
						}
						continue;
					case 7:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68899F3C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 47;
						continue;
					case 45:
						num4 = ((!NuSrOaTI75W0kaGGQeND.DwUTAOlWLtI(FaqIjrTVn6cj28FP5D8W.DwUTAOlWLtI(xAttribute, FaqIjrTVn6cj28FP5D8W.GV3TV08jiTI), NuSrOaTI75W0kaGGQeND.zcgTIyQ66Ng)) ? 1 : 0);
						goto IL_1c64;
					case 16:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E93CC1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 71;
						}
						continue;
					case 20:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6F9C8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 63;
						continue;
					case 22:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6E07E1 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 51;
						continue;
					case 15:
						try
						{
							enumerator6 = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num28 = 1;
							while (true)
							{
								int num29 = num28;
								while (true)
								{
									int num30 = num29;
									while (true)
									{
										switch (num30)
										{
										case 0:
											return;
										default:
											if (num29 == 12)
											{
												xMurY6VKU4(current6, P_1);
												num28 = 2;
												break;
											}
											goto end_IL_0e79;
										case 3:
											if (!flag9)
											{
												num30 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
												{
													num30 = 5;
												}
												continue;
											}
											goto case 4;
										case 4:
											current6 = enumerator6.Current;
											num28 = 12;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
											{
												num28 = 12;
											}
											break;
										case 1:
										case 2:
											flag9 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator6, CDI77RTwBtuq553njJLC.U5aTwby20NG);
											num30 = 3;
											continue;
										}
										goto end_IL_0e75;
										continue;
										end_IL_0e79:
										break;
									}
									if (num29 != 992)
									{
										return;
									}
									continue;
									end_IL_0e75:
									break;
								}
							}
						}
						finally
						{
							int num31;
							if (enumerator6 == null)
							{
								num31 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
								{
									num31 = 8;
								}
								goto IL_0f79;
							}
							goto IL_0fac;
							IL_0f79:
							while (true)
							{
								switch (num31)
								{
								default:
									if (num32 == 990)
									{
										goto IL_0f75;
									}
									break;
								case 1:
									goto end_IL_0f79;
								case 2:
									break;
								case 0:
									goto end_IL_0f79;
								}
								goto IL_0fac;
								IL_0f75:
								num31 = num32;
								continue;
								end_IL_0f79:
								break;
							}
							goto end_IL_0f41;
							IL_0fac:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator6, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num31 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
							{
								num31 = 3;
							}
							goto IL_0f79;
							end_IL_0f41:;
						}
					case 74:
						flag8 = P_0 is XElement;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 73;
						}
						continue;
					case 28:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165CC677 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 95;
						continue;
					case 31:
					case 65:
						if (num5 != 3282865434u)
						{
							num = 89;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num = 103;
							}
							break;
						}
						goto case 12;
					case 42:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B8C8C2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 66;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
							{
								num3 = 33;
							}
							continue;
						}
						goto case 7;
					case 14:
					case 78:
						if (num5 != 2592407839u)
						{
							num3 = 65;
							continue;
						}
						goto case 76;
					case 84:
						try
						{
							enumerator5 = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num24 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num24 = 11;
							}
							while (true)
							{
								switch (num24)
								{
								default:
									if (num25 != 12)
									{
										if (num25 == 992)
										{
											goto IL_1140;
										}
										goto case 4;
									}
									goto end_IL_1144;
								case 1:
									if (!flag7)
									{
										num25 = 12;
										goto IL_1140;
									}
									goto case 4;
								case 0:
									xMurY6VKU4(current5, P_1);
									num24 = 2;
									break;
								case 4:
									current5 = enumerator5.Current;
									num24 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
									{
										num24 = 0;
									}
									break;
								case 2:
								case 3:
									{
										flag7 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator5, CDI77RTwBtuq553njJLC.U5aTwby20NG);
										num24 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
										{
											num24 = 1;
										}
										break;
									}
									IL_1140:
									num24 = num25;
									break;
								}
								continue;
								end_IL_1144:
								break;
							}
						}
						finally
						{
							int num26;
							if (enumerator5 == null)
							{
								num26 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
								{
									num26 = 5;
								}
								goto IL_1259;
							}
							goto IL_127d;
							IL_1259:
							while (true)
							{
								switch (num26)
								{
								default:
									if (num27 == 990)
									{
										goto IL_1255;
									}
									goto end_IL_1259;
								case 1:
									break;
								case 0:
									goto end_IL_1259;
								case 2:
									goto end_IL_1259;
								}
								goto IL_127d;
								IL_1255:
								num26 = num27;
								continue;
								end_IL_1259:
								break;
							}
							goto end_IL_1221;
							IL_127d:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator5, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num26 = 2;
							goto IL_1259;
							end_IL_1221:;
						}
						goto case 20;
					case 49:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABB2277 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0)
						{
							num3 = 88;
							continue;
						}
						goto case 2;
					case 3:
						try
						{
							enumerator4 = V0VLKDTVcaVlM5IK8ffH.DwUTAOlWLtI(xElement, V0VLKDTVcaVlM5IK8ffH.c0STVED3SDD).GetEnumerator();
							int num20 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num20 = 0;
							}
							while (true)
							{
								switch (num20)
								{
								default:
									if (num21 != 12)
									{
										if (num21 == 992)
										{
											goto IL_133b;
										}
										goto case 0;
									}
									if (!flag6)
									{
										num20 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
										{
											num20 = 7;
										}
										continue;
									}
									break;
								case 4:
									xMurY6VKU4(current4, P_1);
									num20 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
									{
										num20 = 7;
									}
									continue;
								case 0:
								case 2:
									flag6 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator4, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num21 = 12;
									goto IL_133b;
								case 3:
									break;
								case 1:
									goto end_IL_133f;
									IL_133b:
									num20 = num21;
									continue;
								}
								current4 = enumerator4.Current;
								num20 = 4;
								continue;
								end_IL_133f:
								break;
							}
						}
						finally
						{
							int num22;
							if (enumerator4 == null)
							{
								num22 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
								{
									num22 = 8;
								}
								goto IL_143f;
							}
							goto IL_1487;
							IL_143f:
							while (true)
							{
								switch (num22)
								{
								default:
									if (num23 == 990)
									{
										goto IL_143b;
									}
									goto end_IL_143f;
								case 1:
									goto end_IL_143f;
								case 0:
									break;
								case 2:
									goto end_IL_143f;
								}
								goto IL_1487;
								IL_143b:
								num22 = num23;
								continue;
								end_IL_143f:
								break;
							}
							goto end_IL_1407;
							IL_1487:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator4, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num22 = 2;
							goto IL_143f;
							end_IL_1407:;
						}
						goto case 94;
					case 4:
						return;
					case 96:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x33562F5A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf), zvuMOjTV240H6ZMcqyE4.DwUTAOlWLtI(FaqIjrTVn6cj28FP5D8W.DwUTAOlWLtI(xAttribute, FaqIjrTVn6cj28FP5D8W.GV3TV08jiTI), zvuMOjTV240H6ZMcqyE4.zcmTVKplcXS), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E8A03D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 1;
						}
						continue;
					case 12:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A053ADA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							num3 = 50;
							continue;
						}
						goto case 60;
					case 54:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6E07AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 25;
						continue;
					case 27:
						if (flag5)
						{
							num3 = 96;
							continue;
						}
						goto case 1;
					case 44:
						try
						{
							enumerator3 = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num15 = 4;
							while (true)
							{
								switch (num15)
								{
								default:
									if (num16 != 12)
									{
										if (num16 == 992)
										{
											goto IL_167b;
										}
										goto case 2;
									}
									xMurY6VKU4(current3, P_1);
									num15 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num15 = 5;
									}
									continue;
								case 0:
									if (!flag4)
									{
										num15 = 1;
										continue;
									}
									goto case 2;
								case 2:
								{
									current3 = enumerator3.Current;
									int num17 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
									{
										num17 = 3;
									}
									num16 = num17;
									goto IL_167b;
								}
								case 3:
								case 4:
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num15 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
									{
										num15 = 11;
									}
									continue;
								case 1:
									break;
									IL_167b:
									num15 = num16;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num18;
							if (enumerator3 == null)
							{
								num18 = 2;
								goto IL_177f;
							}
							goto IL_17a3;
							IL_17a3:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num18 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num18 = 0;
							}
							goto IL_177f;
							IL_177f:
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 == 990)
									{
										goto IL_177b;
									}
									goto end_IL_177f;
								case 1:
									break;
								case 2:
									goto end_IL_177f;
								case 0:
									goto end_IL_177f;
								}
								goto IL_17a3;
								IL_177b:
								num18 = num19;
								continue;
								end_IL_177f:
								break;
							}
						}
						goto case 32;
					case 51:
						try
						{
							enumerator2 = VFCcv8TViF9Yj5yrymOH.DwUTAOlWLtI(xElement, VFCcv8TViF9Yj5yrymOH.gDYTVr0ukbI).GetEnumerator();
							int num11 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num11 = 5;
							}
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 != 12)
									{
										if (num12 != 992)
										{
											break;
										}
										goto IL_183f;
									}
									goto end_IL_1843;
								case 3:
									xMurY6VKU4(current2, P_1);
									num11 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num11 = 1;
									}
									continue;
								case 2:
									current2 = enumerator2.Current;
									num11 = 3;
									continue;
								case 4:
									if (!flag3)
									{
										num12 = 12;
										goto IL_183f;
									}
									goto case 2;
								case 0:
								case 1:
									break;
									IL_183f:
									num11 = num12;
									continue;
								}
								flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num11 = 4;
								continue;
								end_IL_1843:
								break;
							}
						}
						finally
						{
							if (enumerator2 != null)
							{
								int num13 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
								{
									num13 = 4;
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
									case 1:
										break;
									case 0:
										goto end_IL_1943;
									}
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num13 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num13 = 0;
									}
									continue;
									end_IL_1943:
									break;
								}
							}
						}
						goto case 26;
					case 60:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1A45D7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 44;
						continue;
					case 19:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB79F2E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num = 92;
						break;
					case 58:
						if (num5 <= 1314851130)
						{
							num3 = 73;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 48;
					case 76:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EBB4ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							goto case 2;
						}
						num3 = 89;
						continue;
					case 59:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3133755F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num = 3;
						break;
					case 83:
						if (num5 > 2171296205u)
						{
							num = 36;
							break;
						}
						goto case 58;
					case 34:
						if (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x16E7BF2A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0)
						{
							goto case 2;
						}
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 79;
						}
						continue;
					case 86:
						text = ijsQTYTVuE3HHuPLs46b.DwUTAOlWLtI(Oh75XUTVk9RUquYikaIh.DwUTAOlWLtI(xElement, Oh75XUTVk9RUquYikaIh.JbaTV3JGyJL), ijsQTYTVuE3HHuPLs46b.RXFTVCcXB69);
						num3 = 98;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 91;
						}
						continue;
					case 67:
					case 89:
						mtna7uTN1IgjBR6dEc91.DwUTAOlWLtI(P_1, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E17D93 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), mtna7uTN1IgjBR6dEc91.PsfTNZMbrFf);
						num3 = 89;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 79;
						}
						continue;
					case 38:
						if (num5 != 2368288673u)
						{
							num3 = 64;
							continue;
						}
						goto case 68;
					case 71:
						if (xAttribute == null)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
							{
								num3 = 37;
							}
							continue;
						}
						goto case 45;
					case 48:
						if (num5 != 1385410265)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 91;
							}
							continue;
						}
						goto case 42;
					case 6:
					case 85:
						xAttribute = DLCUoRTVpKfijQRI65mG.DwUTAOlWLtI(xElement, DLCUoRTVpKfijQRI65mG.OcYTVVjkwqO).FirstOrDefault((_Closure_0024__._0024I5_002D0 == null) ? (_Closure_0024__._0024I5_002D0 = [SpecialName] (XAttribute a) =>
						{
							int num41 = 2;
							bool result = default;
							while (true)
							{
								int num42 = num41;
								while (true)
								{
									switch (num42)
									{
									default:
										if (num41 == 990)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 1:
										return result;
									case 2:
										result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(ijsQTYTVuE3HHuPLs46b.DwUTAOlWLtI(YmhG7ATEtfKqYnL5Eof8.DwUTAOlWLtI(a, YmhG7ATEtfKqYnL5Eof8.P6jTEqJNxLW), ijsQTYTVuE3HHuPLs46b.RXFTVCcXB69), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755ADCC6 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num42 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
										{
											num42 = 1;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I5_002D0);
						num3 = 16;
						continue;
					case 37:
						{
							num4 = 0;
							goto IL_1c64;
						}
						IL_1c64:
						flag5 = (byte)num4 != 0;
						num3 = 27;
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
	[AsyncStateMachine(typeof(VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync))]
	public static Task<(int, int)> DVlrm16ai1(object P_0)
	{
		int num = 2;
		VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync stateMachine = default;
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
							goto IL_006d;
						}
						break;
					case 0:
						return stateMachine._0024Builder.Task;
					case 1:
						goto end_IL_0010;
					case 3:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
						stateMachine._0024Builder = AsyncTaskMethodBuilder<(int, int)>.Create();
						num3 = 3;
						continue;
					case 2:
						{
							stateMachine = new VB_0024StateMachine_6_Get_ImageSizeFromUrlAsync();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						IL_006d:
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
			stateMachine._0024VB_0024Local_url = (string)P_0;
			num = 11;
		}
	}

	static DqtYTjrVUVHYF96XQZr()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool PX0uXBwy7H2Bf9VopFoX()
	{
		return XK9CTkwy44h6owFUp4gY == null;
	}

	internal static DqtYTjrVUVHYF96XQZr cIHB5kwyyCBygD9IjNrI()
	{
		return XK9CTkwy44h6owFUp4gY;
	}
}
