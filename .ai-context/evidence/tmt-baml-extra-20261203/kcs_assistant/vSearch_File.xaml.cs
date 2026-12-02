using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CYJNnyMJ6nK08TNYbtw;
using EQHmSvDcxMdHyS38ooN;
using Microsoft.VisualBasic.CompilerServices;
using V8hvI4DRvgTgXVda8tR;
using b3vSW1gwF4lElEDwdse;
using iaQDWrDKofO3yHmUsCB;
using kcs_common;
using kcs_common_openai;
using kcs_common_wpf;
using kcs_lisence;
using oTVDVuDM29sPpDxnxfn;

namespace kcs_assistant;

[DesignerGenerated]
public partial class vSearch_File : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_13_Add_FileSearch_Log : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_search_string;

		internal string _0024VB_0024Local_local_path;

		internal vSearch_File _0024VB_0024Me;

		internal _Closure_0024__13_002D0 _0024VB_0024ResumableLocal__0024VB_0024Closure__00240;

		internal wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 _0024VB_0024ResumableLocal_xlog_00241;

		internal wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 _0024S2;

		internal wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 _0024S3;

		internal TaskAwaiter _0024A0;

		private static VB_0024StateMachine_13_Add_FileSearch_Log dPnIU2wqH0YV1OJQpKqV;

		public VB_0024StateMachine_13_Add_FileSearch_Log()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
			{
				num = 4;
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
			int num6 = default;
			wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 gq55H5m291TKiUO4rK = default;
			int num4 = default;
			TaskAwaiter awaiter = default;
			bool flag = default;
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
						default:
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
							}
							else
							{
								try
								{
									int num5;
									if (num4 == 0)
									{
										num5 = 31;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
										{
											num5 = 24;
										}
										goto IL_00f0;
									}
									goto IL_03c4;
									IL_00f0:
									while (true)
									{
										Action action;
										switch (num5)
										{
										case 2:
											return;
										default:
											if (num6 != 35)
											{
												if (num6 == 1015)
												{
													goto IL_00ec;
												}
												goto case 21;
											}
											num4 = (_0024State = 0);
											num5 = 3;
											continue;
										case 5:
											_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_local_path = _0024VB_0024Local_local_path;
											num5 = 14;
											continue;
										case 14:
											_0024VB_0024ResumableLocal_xlog_00241 = wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.FirstOrDefault([SpecialName] (wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x) =>
											{
												int num10 = 1;
												bool result = default;
												while (true)
												{
													int num11 = num10;
													while (true)
													{
														switch (num11)
														{
														default:
															goto IL_0025;
														case 1:
															result = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.search_string, _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_search_string, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.local_path, _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_local_path, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
															num11 = 2;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
															{
																num11 = 0;
															}
															continue;
														case 0:
														case 2:
															break;
														}
														goto IL_00b3;
														IL_0025:
														if (num10 == 990)
														{
															break;
														}
														goto IL_00b3;
														IL_00b3:
														return result;
													}
												}
											});
											num5 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
											{
												num5 = 22;
											}
											continue;
										case 13:
											gq55H5m291TKiUO4rK = (_0024S2 = _0024VB_0024ResumableLocal_xlog_00241);
											num5 = 10;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
											{
												num5 = 0;
											}
											continue;
										case 11:
										case 20:
										case 24:
											num4 = (_0024State = -1);
											num5 = 4;
											continue;
										case 3:
											_0024A0 = awaiter;
											num5 = 26;
											continue;
										case 9:
											wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.Add(_0024VB_0024ResumableLocal_xlog_00241);
											num5 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
											{
												num5 = 23;
											}
											continue;
										case 12:
											_0024A0 = default;
											num5 = 27;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
											{
												num5 = 31;
											}
											continue;
										case 16:
											action = _Closure_0024__._0024I13_002D1;
											goto IL_0536;
										case 22:
											flag = _0024VB_0024ResumableLocal_xlog_00241 != null;
											num5 = 6;
											continue;
										case 1:
										case 15:
											_0024S3 = new wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7();
											_0024S3.search_string = _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_search_string;
											_0024S3.local_path = _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_local_path;
											_0024S3.clicked_times = 1;
											_0024VB_0024ResumableLocal_xlog_00241 = _0024S3;
											num5 = 9;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
											{
												num5 = 25;
											}
											continue;
										case 0:
										case 27:
											IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
											num5 = 7;
											continue;
										case 26:
										{
											ref AsyncVoidMethodBuilder reference = ref _0024Builder;
											VB_0024StateMachine_13_Add_FileSearch_Log stateMachine = this;
											reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
											num5 = 2;
											continue;
										}
										case 17:
										case 25:
											break;
										case 19:
											if (!APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
											{
												int num7 = 35;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
												{
													num7 = 19;
												}
												num6 = num7;
												goto IL_00ec;
											}
											goto case 0;
										case 8:
										case 23:
											if (_Closure_0024__._0024I13_002D1 != null)
											{
												num5 = 16;
												continue;
											}
											action = (_Closure_0024__._0024I13_002D1 = [SpecialName] () =>
											{
												int num10 = 1;
												while (true)
												{
													int num11 = num10;
													while (true)
													{
														switch (num11)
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
														if (num10 == 989)
														{
															break;
														}
														goto IL_0034;
														IL_0034:
														ftCS9uD2UflYMNMWSIS.UDiDnqhhel();
														num11 = 0;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
														{
															num11 = 0;
														}
													}
												}
											});
											goto IL_0536;
										case 6:
											if (!flag)
											{
												num5 = 26;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
												{
													num5 = 15;
												}
												continue;
											}
											goto case 13;
										case 10:
											gq55H5m291TKiUO4rK.clicked_times = checked(_0024S2.clicked_times + 1);
											num5 = 8;
											continue;
										case 21:
											_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_search_string = _0024VB_0024Local_search_string;
											num5 = 5;
											continue;
										case 7:
											awaiter = default;
											num5 = 18;
											continue;
										case 4:
											awaiter = _0024A0;
											num5 = 12;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
											{
												num5 = 22;
											}
											continue;
										case 18:
											goto end_IL_00f0;
											IL_00ec:
											num5 = num6;
											continue;
											IL_0536:
											awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI(action, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
											num5 = 19;
											continue;
										}
										goto IL_03c4;
										continue;
										end_IL_00f0:
										break;
									}
									goto end_IL_00b8;
									IL_03c4:
									_0024VB_0024ResumableLocal__0024VB_0024Closure__00240 = new _Closure_0024__13_002D0();
									num5 = 21;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
									{
										num5 = 30;
									}
									goto IL_00f0;
									end_IL_00b8:;
								}
								catch (Exception ex)
								{
									Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
									Exception ex2 = ex;
									int num8 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num8 = 7;
									}
									while (true)
									{
										switch (num8)
										{
										default:
											if (num9 == 10)
											{
												return;
											}
											if (num9 != 990)
											{
												break;
											}
											goto IL_0595;
										case 1:
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex2, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											num8 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
											{
												num8 = 2;
											}
											continue;
										case 0:
											break;
										case 2:
											{
												OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
												num9 = 10;
												goto IL_0595;
											}
											IL_0595:
											num8 = num9;
											continue;
										}
										_0024State = -2;
										num8 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
										{
											num8 = 3;
										}
									}
								}
							}
							goto case 0;
						case 3:
							break;
						case 1:
							WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
							num3 = 2;
							continue;
						case 2:
							return;
						case 0:
							num4 = (_0024State = -2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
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
				num4 = _0024State;
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
				{
					num = 2;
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

		static VB_0024StateMachine_13_Add_FileSearch_Log()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool mMS5NQwqNWal70NsxOFf()
		{
			return dPnIU2wqH0YV1OJQpKqV == null;
		}

		internal static VB_0024StateMachine_13_Add_FileSearch_Log BDsDs5wq1COuQ7FrFsL8()
		{
			return dPnIU2wqH0YV1OJQpKqV;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_4_frm_loaded : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal object _0024VB_0024Local_sender;

		internal RoutedEventArgs _0024VB_0024Local_e;

		internal vSearch_File _0024VB_0024Me;

		internal TaskAwaiter _0024A0;

		internal static VB_0024StateMachine_4_frm_loaded sj5XiAwqZjBDGcBfhJyG;

		public VB_0024StateMachine_4_frm_loaded()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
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
			int num7 = default;
			TaskAwaiter awaiter = default;
			bool flag = default;
			int num4 = default;
			int num10 = default;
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
								goto case 2;
							}
							WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							return;
						case 2:
							try
							{
								int num5;
								if (num4 == 0)
								{
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
									{
										num5 = 5;
									}
									goto IL_0085;
								}
								goto IL_01b1;
								IL_0085:
								while (true)
								{
									Action action;
									int num6;
									switch (num5)
									{
									case 4:
										return;
									default:
										if (num7 != 29)
										{
											if (num7 == 1009)
											{
												goto IL_0081;
											}
											goto case 16;
										}
										goto case 11;
									case 2:
										action = _Closure_0024__._0024I4_002D0;
										goto IL_043c;
									case 21:
										awaiter = _0024A0;
										num6 = 8;
										goto IL_007d;
									case 7:
										if (_Closure_0024__._0024I4_002D0 != null)
										{
											num5 = 22;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
											{
												num5 = 2;
											}
											continue;
										}
										action = (_Closure_0024__._0024I4_002D0 = [SpecialName] () =>
										{
											int num11 = 1;
											while (true)
											{
												int num12 = num11;
												while (true)
												{
													switch (num12)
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
													if (num11 == 989)
													{
														break;
													}
													goto IL_0034;
													IL_0034:
													clsLisence.KCS_API_Soft_Counter();
													num12 = 6;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
													{
														num12 = 0;
													}
												}
											}
										});
										goto IL_043c;
									case 6:
										if (APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
										{
											num6 = 29;
											goto IL_007d;
										}
										goto case 16;
									case 1:
									case 19:
										break;
									case 14:
										awaiter = default;
										num5 = 20;
										continue;
									case 15:
										_0024VB_0024Me.E0YDGxQFxw(null, null);
										num5 = 24;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
										{
											num5 = 12;
										}
										continue;
									case 9:
										_0024A0 = awaiter;
										num6 = 17;
										goto IL_007d;
									case 20:
										flag = wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.Count == 0;
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
										{
											num5 = 0;
										}
										continue;
									case 10:
										kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C7BB19 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e));
										num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
										{
											num5 = 15;
										}
										continue;
									case 11:
									case 13:
										IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
										num5 = 14;
										continue;
									case 8:
										_0024A0 = default;
										num5 = 11;
										continue;
									case 16:
										num4 = (_0024State = 0);
										num5 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
										{
											num5 = 19;
										}
										continue;
									case 3:
									case 5:
									case 18:
										num4 = (_0024State = -1);
										num5 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
										{
											num5 = 18;
										}
										continue;
									case 0:
										if (flag)
										{
											num5 = 10;
											continue;
										}
										goto end_IL_0085;
									case 17:
									{
										ref AsyncVoidMethodBuilder reference = ref _0024Builder;
										VB_0024StateMachine_4_frm_loaded stateMachine = this;
										reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										num5 = 4;
										continue;
									}
									case 12:
										goto end_IL_0085;
										IL_043c:
										awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI(action, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
										num6 = 6;
										goto IL_007d;
										IL_007d:
										num7 = num6;
										goto IL_0081;
										IL_0081:
										num5 = num7;
										continue;
									}
									goto IL_01b1;
									continue;
									end_IL_0085:
									break;
								}
								goto end_IL_004d;
								IL_01b1:
								clsLisence.Set_REG_Name(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x755AA158 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536F0BF9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79527DE5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(0, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), 0, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9A0B0B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54));
								num5 = 29;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num5 = 7;
								}
								goto IL_0085;
								end_IL_004d:;
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num8 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
								{
									num8 = 7;
								}
								while (true)
								{
									int num9;
									switch (num8)
									{
									case 1:
										return;
									default:
										switch (num10)
										{
										default:
											return;
										case 990:
											break;
										case 10:
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num8 = 8;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
											{
												num8 = 1;
											}
											continue;
										}
										break;
									case 0:
										_0024State = -2;
										num9 = 2;
										goto IL_049a;
									case 2:
										{
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex2, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											num9 = 10;
											goto IL_049a;
										}
										IL_049a:
										num10 = num9;
										break;
									}
									num8 = num10;
								}
							}
							break;
						case 3:
							num4 = _0024State;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 2;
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
				num4 = (_0024State = -2);
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
				{
					num = 8;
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

		static VB_0024StateMachine_4_frm_loaded()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool snlZPDwqx2AUJ0QDO6Bk()
		{
			return sj5XiAwqZjBDGcBfhJyG == null;
		}

		internal static VB_0024StateMachine_4_frm_loaded Mw8LbBwq4hKLFwinBh4l()
		{
			return sj5XiAwqZjBDGcBfhJyG;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_9_Find_File_byAI : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_file_name;

		internal vSearch_File _0024VB_0024Me;

		internal _Closure_0024__9_002D0 _0024VB_0024ResumableLocal__0024VB_0024Closure__00240;

		internal List<string>.Enumerator _0024S1;

		internal _Closure_0024__9_002D1 _0024VB_0024ResumableLocal__0024VB_0024Closure__00242;

		internal string _0024VB_0024ResumableLocal_find_file_00243;

		internal TextBlock _0024VB_0024ResumableLocal_xtextbox_00244;

		internal TaskAwaiter _0024A0;

		internal static VB_0024StateMachine_9_Find_File_byAI flZvbuwq7jRhJSQtBVCN;

		public VB_0024StateMachine_9_Find_File_byAI()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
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
			int num7 = default;
			TaskAwaiter awaiter = default;
			int num10 = default;
			bool flag2 = default;
			bool flag = default;
			int num12 = default;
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
						switch (num3)
						{
						default:
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							return;
						case 3:
							num4 = _0024State;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 10;
							}
							continue;
						case 2:
							try
							{
								int num5;
								if (num4 == 0)
								{
									num5 = 19;
									goto IL_008d;
								}
								goto IL_076c;
								IL_076c:
								_0024VB_0024ResumableLocal__0024VB_0024Closure__00240 = new _Closure_0024__9_002D0(_0024VB_0024ResumableLocal__0024VB_0024Closure__00240);
								int num6 = 29;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
								{
									num6 = 8;
								}
								goto IL_0095;
								IL_008d:
								num7 = num5;
								goto IL_0091;
								IL_0091:
								num6 = num7;
								goto IL_0095;
								IL_0095:
								while (true)
								{
									switch (num6)
									{
									case 21:
										_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_files = new List<string>();
										num6 = 2;
										continue;
									case 27:
										IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024Me.stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), _0024VB_0024ResumableLocal_xtextbox_00244, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
										num6 = 9;
										continue;
									case 26:
										awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI([SpecialName] () =>
										{
											int num15 = 3;
											List<string>.Enumerator enumerator = default;
											int num20 = default;
											bool flag4 = default;
											string current = default;
											int num22 = default;
											kcs_common.clsSYS_TYPE.STR_OpenAI_Result response_SimpleMode = default;
											string user_query = default;
											List<string> xlist = default;
											while (true)
											{
												int num16 = num15;
												while (true)
												{
													int num17 = num16;
													while (true)
													{
														switch (num17)
														{
														default:
															if (num16 != 12)
															{
																if (num16 == 993)
																{
																	goto end_IL_0014;
																}
																goto case 5;
															}
															try
															{
																enumerator = wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.GetEnumerator();
																int num18 = 2;
																while (true)
																{
																	switch (num18)
																	{
																	default:
																		if (num20 == 12)
																		{
																			goto case 2;
																		}
																		if (num20 == 992)
																		{
																			goto IL_0117;
																		}
																		goto case 0;
																	case 2:
																		flag4 = enumerator.MoveNext();
																		num18 = 7;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
																		{
																			num18 = 0;
																		}
																		continue;
																	case 3:
																	{
																		_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_files = Helper_Func.Get_AllFiles(current);
																		int num19 = 4;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
																		{
																			num19 = 12;
																		}
																		num20 = num19;
																		goto IL_0117;
																	}
																	case 0:
																		if (!flag4)
																		{
																			num18 = 1;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
																			{
																				num18 = 0;
																			}
																			continue;
																		}
																		break;
																	case 4:
																		break;
																	case 1:
																		goto end_IL_011b;
																		IL_0117:
																		num18 = num20;
																		continue;
																	}
																	current = enumerator.Current;
																	num18 = 3;
																	continue;
																	end_IL_011b:
																	break;
																}
															}
															finally
															{
																((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
																int num21 = 5;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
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
															goto case 0;
														case 2:
															response_SimpleMode = KCS_OpenAI_Object.GetResponse_SimpleMode(PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E8B9CB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_file_name, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX), user_query, "", "", 10000);
															num17 = 4;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
															{
																num17 = 1;
															}
															continue;
														case 3:
															num15 = 12;
															break;
														case 5:
															user_query = clsFunc_JSON.JSON_Convert_List_to_String(xlist);
															num17 = 10;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
															{
																num17 = 2;
															}
															continue;
														case 1:
															return;
														case 4:
															_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_xlist = clsFunc_JSON.JSON_Convert_String_to_List<string>(response_SimpleMode.msg);
															num17 = 1;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
															{
																num17 = 8;
															}
															continue;
														case 0:
															xlist = _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_files.Select((_Closure_0024__._0024I9_002D1 == null) ? (_Closure_0024__._0024I9_002D1 = [SpecialName] (string x) =>
															{
																int num23 = 1;
																string result = default;
																while (true)
																{
																	int num24 = num23;
																	while (true)
																	{
																		switch (num24)
																		{
																		default:
																			if (num23 == 990)
																			{
																				goto end_IL_0014;
																			}
																			goto case 0;
																		case 0:
																		case 2:
																			return result;
																		case 1:
																			result = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(x, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu).Last();
																			num24 = 5;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
																			{
																				num24 = 0;
																			}
																			break;
																		}
																		continue;
																		end_IL_0014:
																		break;
																	}
																}
															}) : _Closure_0024__._0024I9_002D1).ToList();
															num15 = 5;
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
										}, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
										num6 = 17;
										continue;
									case 17:
										if (APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
										{
											num6 = 25;
											continue;
										}
										goto case 24;
									case 0:
										goto end_IL_0095;
									case 4:
										try
										{
											_0024S1 = _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_xlist.GetEnumerator();
											int num8 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
											{
												num8 = 6;
											}
											while (true)
											{
												int num9;
												switch (num8)
												{
												default:
													if (num10 == 17)
													{
														goto end_IL_0260;
													}
													if (num10 == 997)
													{
														goto IL_025c;
													}
													goto case 5;
												case 3:
													if (!flag2)
													{
														num9 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
														{
															num9 = 17;
														}
														goto IL_0258;
													}
													goto case 8;
												case 5:
													_0024VB_0024ResumableLocal__0024VB_0024Closure__00242._0024VB_0024Local_xfile = _0024S1.Current;
													num8 = 16;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
													{
														num8 = 9;
													}
													continue;
												case 1:
												case 6:
												case 7:
													flag2 = _0024S1.MoveNext();
													num9 = 3;
													goto IL_0258;
												case 4:
													flag = _0024VB_0024ResumableLocal_find_file_00243 != null;
													num8 = 2;
													continue;
												case 2:
													if (!flag)
													{
														num8 = 9;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
														{
															num8 = 7;
														}
														continue;
													}
													break;
												case 9:
													_0024VB_0024ResumableLocal_find_file_00243 = _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_files.FirstOrDefault([SpecialName] (string x) =>
													{
														int num15 = 1;
														bool result = default;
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
																case 2:
																	return result;
																case 1:
																	break;
																}
																goto IL_003b;
																IL_0025:
																if (num15 == 990)
																{
																	break;
																}
																goto IL_003b;
																IL_003b:
																result = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(x, _0024VB_0024ResumableLocal__0024VB_0024Closure__00242._0024VB_0024Local_xfile, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
																num16 = 0;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
																{
																	num16 = 1;
																}
															}
														}
													});
													num8 = 4;
													continue;
												case 8:
													_0024VB_0024ResumableLocal__0024VB_0024Closure__00242 = new _Closure_0024__9_002D1(_0024VB_0024ResumableLocal__0024VB_0024Closure__00242);
													num8 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
													{
														num8 = 5;
													}
													continue;
												case 0:
													break;
													IL_025c:
													num8 = num10;
													continue;
													IL_0258:
													num10 = num9;
													goto IL_025c;
												}
												IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024Me.stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), _0024VB_0024Me.Create_Button_withFilename(_0024VB_0024ResumableLocal_find_file_00243), IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
												num8 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
												{
													num8 = 11;
												}
												continue;
												end_IL_0260:
												break;
											}
										}
										finally
										{
											if (num4 < 0)
											{
												int num11 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
												{
													num11 = 7;
												}
												while (true)
												{
													switch (num11)
													{
													default:
														if (num12 == 990)
														{
															num11 = num12;
															continue;
														}
														break;
													case 1:
														break;
													case 0:
														((IDisposable)_0024S1/*cast due to constrained. prefix*/).Dispose();
														num11 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
														{
															num11 = 6;
														}
														continue;
													case 2:
														break;
													}
													break;
												}
											}
										}
										goto case 9;
									case 24:
										num4 = (_0024State = 0);
										num6 = 27;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
										{
											num6 = 1;
										}
										continue;
									case 2:
										LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(_0024VB_0024Me.gridTextGroup, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
										num6 = 12;
										continue;
									case 11:
										_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_xlist = new List<string>();
										num6 = 21;
										continue;
									case 14:
										if (flag3)
										{
											num6 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
											{
												num6 = 8;
											}
											continue;
										}
										goto case 32;
									case 22:
										_0024A0 = default;
										num6 = 5;
										continue;
									case 7:
										iQrLNZToxJ90GCSZdlDv.DwUTAOlWLtI(_0024VB_0024Me.txtMessage, iQrLNZToxJ90GCSZdlDv.bhQTo4xWCWY);
										num6 = 18;
										continue;
									case 23:
										LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(_0024VB_0024Me.gridTextGroup, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
										num6 = 7;
										continue;
									case 16:
									case 19:
									case 28:
										num4 = (_0024State = -1);
										num6 = 3;
										continue;
									case 8:
										_0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_file_name = _0024VB_0024Local_file_name;
										num6 = 11;
										continue;
									case 6:
									{
										ref AsyncVoidMethodBuilder reference = ref _0024Builder;
										VB_0024StateMachine_9_Find_File_byAI stateMachine = this;
										reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										num6 = 20;
										continue;
									}
									case 9:
									case 31:
										LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(_0024VB_0024Me.progressResponding, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
										num6 = 23;
										continue;
									case 3:
										awaiter = _0024A0;
										num6 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
										{
											num6 = 22;
										}
										continue;
									case 32:
										_0024VB_0024ResumableLocal_xtextbox_00244 = new TextBlock();
										num6 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
										{
											num6 = 5;
										}
										continue;
									case 20:
										return;
									case 5:
									case 10:
									case 25:
										IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
										{
											num6 = 2;
										}
										continue;
									case 1:
										_0024A0 = awaiter;
										num6 = 6;
										continue;
									case 29:
										flag3 = _0024VB_0024ResumableLocal__0024VB_0024Closure__00240._0024VB_0024Local_xlist.Count > 0;
										num6 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
										{
											num6 = 21;
										}
										continue;
									case 13:
									case 30:
										goto IL_076c;
									case 15:
										RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(_0024VB_0024ResumableLocal_xtextbox_00244, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116C1134 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
										num6 = 40;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
										{
											num6 = 27;
										}
										continue;
									case 12:
										LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(_0024VB_0024Me.progressResponding, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
										num6 = 26;
										continue;
									case 18:
										goto end_IL_0072;
									}
									switch (num7)
									{
									case 1020:
										break;
									default:
										goto end_IL_0072;
									case 40:
										zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024Me.stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
										num6 = 29;
										continue;
									}
									goto IL_0091;
									continue;
									end_IL_0095:
									break;
								}
								awaiter = default;
								num5 = 40;
								goto IL_008d;
								end_IL_0072:;
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num13 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
								{
									num13 = 0;
								}
								while (true)
								{
									switch (num13)
									{
									default:
										if (num14 != 10)
										{
											if (num14 == 990)
											{
												goto IL_0856;
											}
											goto case 0;
										}
										return;
									case 0:
										_0024State = -2;
										num13 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
										{
											num13 = 2;
										}
										break;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num14 = 10;
										goto IL_0856;
									case 2:
										{
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex2, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											num13 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
											{
												num13 = 9;
											}
											break;
										}
										IL_0856:
										num13 = num14;
										break;
									}
								}
							}
							goto case 1;
						case 1:
							num4 = (_0024State = -2);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 0;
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
				WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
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

		static VB_0024StateMachine_9_Find_File_byAI()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool AFuvppwqyxqxJpM2qgn8()
		{
			return flZvbuwq7jRhJSQtBVCN == null;
		}

		internal static VB_0024StateMachine_9_Find_File_byAI YhSaG9wqih05jGI3tYPa()
		{
			return flZvbuwq7jRhJSQtBVCN;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Action _0024I4_002D0;

		public static Func<string, string> _0024I9_002D1;

		public static Func<wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7, int> _0024I10_002D3;

		public static Action _0024I13_002D1;

		internal static _Closure_0024__ cP49GLwqrr4cesCHUTnX;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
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
							switch (num2)
							{
							case 991:
								break;
							case 10:
								goto IL_0098;
							default:
								goto end_IL_0010;
							}
							break;
						case 2:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							return;
						case 3:
							_0024I = new _Closure_0024__();
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							goto end_IL_0010;
							IL_0098:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 3;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
				num = 10;
			}
		}

		[SpecialName]
		internal void _Lambda_0024__4_002D0()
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
					clsLisence.KCS_API_Soft_Counter();
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__9_002D1(string x)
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return result;
					case 1:
						result = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(x, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu).Last();
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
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
		internal int _Lambda_0024__10_002D3(wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x)
		{
			int num = 1;
			int clicked_times = default;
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
						return clicked_times;
					case 1:
						clicked_times = x.clicked_times;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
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
		internal void _Lambda_0024__13_002D1()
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
					ftCS9uD2UflYMNMWSIS.UDiDnqhhel();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		internal static bool camTCbwqkrxwGAXQlb7M()
		{
			return cP49GLwqrr4cesCHUTnX == null;
		}

		internal static _Closure_0024__ wUBdLpwq3N64epDOd5VU()
		{
			return cP49GLwqrr4cesCHUTnX;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__10_002D0
	{
		public string _0024VB_0024Local_file_name;

		public List<string> _0024VB_0024Local_collected_list;

		public vSearch_File _0024VB_0024Me;

		public Func<wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7, bool> _0024I2;

		internal static _Closure_0024__10_002D0 W3d0UAwquJWOrDK4u7Jv;

		public _Closure_0024__10_002D0(_Closure_0024__10_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
			{
				num = 0;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num3 == 11 || num3 != 991)
					{
						return;
					}
					goto IL_004e;
				case 2:
					_0024VB_0024Local_file_name = arg0._0024VB_0024Local_file_name;
					num = 11;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
					{
						num = 1;
					}
					break;
				case 3:
					return;
				case 0:
					if (arg0 == null)
					{
						num = 3;
						break;
					}
					goto case 2;
				case 1:
					{
						_0024VB_0024Local_collected_list = arg0._0024VB_0024Local_collected_list;
						int num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num2 = 11;
						}
						num3 = num2;
						goto IL_004e;
					}
					IL_004e:
					num = num3;
					break;
				}
			}
		}

		[SpecialName]
		internal void _Lambda_0024__0()
		{
			int num = 4;
			List<SdD1peDDt52NrxhwEPL.PwwFTwm3ptj7PsFWs9L>.Enumerator enumerator2 = default;
			List<SdD1peDDt52NrxhwEPL.PwwFTwm3ptj7PsFWs9L> list = default;
			int num10 = default;
			_Closure_0024__10_002D2 obj2 = default;
			bool flag4 = default;
			bool flag3 = default;
			int num12 = default;
			List<wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7>.Enumerator enumerator = default;
			int num5 = default;
			bool flag = default;
			_Closure_0024__10_002D1 obj = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							try
							{
								enumerator2 = list.GetEnumerator();
								int num8 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
								{
									num8 = 7;
								}
								while (true)
								{
									int num9;
									switch (num8)
									{
									default:
										if (num10 != 18)
										{
											if (num10 != 998)
											{
												break;
											}
											goto IL_00a5;
										}
										obj2._0024VB_0024Local_xfile = enumerator2.Current;
										num8 = 13;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
										{
											num8 = 2;
										}
										continue;
									case 2:
										flag4 = !_0024VB_0024Local_collected_list.Contains(obj2._0024VB_0024Local_xfile.Path);
										num8 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
										{
											num8 = 7;
										}
										continue;
									case 4:
										obj2 = new _Closure_0024__10_002D2(obj2);
										num8 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
										{
											num8 = 5;
										}
										continue;
									case 9:
										if (!flag4)
										{
											num8 = 8;
											continue;
										}
										goto case 0;
									case 0:
										Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(_0024VB_0024Me, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV).Invoke(obj2._Lambda_0024__5);
										num8 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
										{
											num8 = 10;
										}
										continue;
									case 5:
										obj2._0024VB_0024NonLocal__0024VB_0024Closure_3 = this;
										num9 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num9 = 18;
										}
										goto IL_00a1;
									case 6:
										if (!flag3)
										{
											num8 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
											{
												num8 = 0;
											}
											continue;
										}
										goto case 4;
									case 3:
									case 7:
									case 8:
										break;
									case 10:
										_0024VB_0024Local_collected_list.Add(obj2._0024VB_0024Local_xfile.Path);
										num9 = 3;
										goto IL_00a1;
									case 1:
										return;
										IL_00a5:
										num8 = num10;
										continue;
										IL_00a1:
										num10 = num9;
										goto IL_00a5;
									}
									flag3 = enumerator2.MoveNext();
									num8 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
									{
										num8 = 6;
									}
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								int num11 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
								{
									num11 = 0;
								}
								while (true)
								{
									switch (num11)
									{
									default:
										if (num12 == 988)
										{
											num11 = num12;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
						case 3:
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 5;
							}
							continue;
						case 1:
							try
							{
								enumerator = wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.Where([SpecialName] (wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x) =>
								{
									int num13 = 1;
									bool result = default;
									while (true)
									{
										int num14 = num13;
										while (true)
										{
											switch (num14)
											{
											default:
												goto IL_0025;
											case 1:
												result = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(x.search_string, _0024VB_0024Local_file_name, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
												num14 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
												{
													num14 = 3;
												}
												continue;
											case 0:
											case 2:
												break;
											}
											goto IL_0070;
											IL_0025:
											if (num13 == 990)
											{
												break;
											}
											goto IL_0070;
											IL_0070:
											return result;
										}
									}
								}).OrderByDescending((_Closure_0024__._0024I10_002D3 == null) ? (_Closure_0024__._0024I10_002D3 = [SpecialName] (wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x) =>
								{
									int num13 = 1;
									int clicked_times = default;
									while (true)
									{
										int num14 = num13;
										while (true)
										{
											switch (num14)
											{
											default:
												if (num13 == 990)
												{
													goto end_IL_0014;
												}
												goto case 0;
											case 0:
											case 2:
												return clicked_times;
											case 1:
												clicked_times = x.clicked_times;
												num14 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
												{
													num14 = 0;
												}
												break;
											}
											continue;
											end_IL_0014:
											break;
										}
									}
								}) : _Closure_0024__._0024I10_002D3).Take(10)
									.ToList()
									.GetEnumerator();
								int num4 = 10;
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 != 18)
										{
											if (num5 != 998)
											{
												break;
											}
											goto IL_03c2;
										}
										flag = !_0024VB_0024Local_collected_list.Contains(obj._0024VB_0024Local_xfile.local_path);
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
										{
											num4 = 1;
										}
										continue;
									case 5:
									case 9:
									case 10:
										flag2 = enumerator.MoveNext();
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
										{
											num4 = 0;
										}
										continue;
									case 0:
										if (!flag2)
										{
											num4 = 6;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
											{
												num4 = 0;
											}
											continue;
										}
										goto case 2;
									case 1:
										if (!flag)
										{
											num4 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
											{
												num4 = 18;
											}
											continue;
										}
										goto case 8;
									case 7:
										obj._0024VB_0024NonLocal__0024VB_0024Closure_2 = this;
										num4 = 4;
										continue;
									case 8:
										Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(_0024VB_0024Me, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV).Invoke(obj._Lambda_0024__4);
										num4 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
										{
											num4 = 3;
										}
										continue;
									case 2:
										obj = new _Closure_0024__10_002D1(obj);
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
										{
											num4 = 0;
										}
										continue;
									case 3:
										break;
									case 4:
										obj._0024VB_0024Local_xfile = enumerator.Current;
										num5 = 18;
										goto IL_03c2;
									case 6:
										goto end_IL_03c6;
										IL_03c2:
										num4 = num5;
										continue;
									}
									_0024VB_0024Local_collected_list.Add(obj._0024VB_0024Local_xfile.local_path);
									num4 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
									{
										num4 = 9;
									}
									continue;
									end_IL_03c6:
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num6 = 6;
								}
								while (true)
								{
									switch (num6)
									{
									default:
										if (num7 == 988)
										{
											num6 = num7;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 2;
						case 2:
							list = SdD1peDDt52NrxhwEPL.xY3DaENmnZ(wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders, _0024VB_0024Local_file_name, 20);
							num = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
							{
								num = 11;
							}
							break;
						case 0:
							return;
						case 4:
							Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(_0024VB_0024Me, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV).Invoke([SpecialName] () =>
							{
								int num13 = 1;
								while (true)
								{
									int num14 = num13;
									while (true)
									{
										switch (num14)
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
										if (num13 == 989)
										{
											break;
										}
										goto IL_0034;
										IL_0034:
										zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024Me.stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
										num14 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
										{
											num14 = 2;
										}
									}
								}
							});
							num = 3;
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

		[SpecialName]
		internal bool _Lambda_0024__2(wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x)
		{
			int num = 1;
			bool result = default;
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
						result = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(x.search_string, _0024VB_0024Local_file_name, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0070;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0070;
					IL_0070:
					return result;
				}
			}
		}

		static _Closure_0024__10_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool nUkjNawqC06qf0rutZFk()
		{
			return W3d0UAwquJWOrDK4u7Jv == null;
		}

		internal static _Closure_0024__10_002D0 B2vR8ewqBfMaSWTDgI8n()
		{
			return W3d0UAwquJWOrDK4u7Jv;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__10_002D1
	{
		public wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 _0024VB_0024Local_xfile;

		public _Closure_0024__10_002D0 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		internal static _Closure_0024__10_002D1 dYjjXMwqbaJhPROwl59f;

		public _Closure_0024__10_002D1(_Closure_0024__10_002D1 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
			{
				num = 7;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 991)
					{
						num = num2;
						break;
					}
					return;
				case 0:
					_0024VB_0024Local_xfile = arg0._0024VB_0024Local_xfile;
					num = 2;
					break;
				case 3:
					if (arg0 == null)
					{
						num = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num = 2;
						}
						break;
					}
					goto case 0;
				case 1:
					return;
				case 2:
					return;
				}
			}
		}

		[SpecialName]
		internal void _Lambda_0024__4()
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
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Me.stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), _0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Me.Create_Button_withFilename(_0024VB_0024Local_xfile.local_path), IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
						{
							num2 = 5;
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

		static _Closure_0024__10_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool fZ51d9wq2Fq38Xfd2HcR()
		{
			return dYjjXMwqbaJhPROwl59f == null;
		}

		internal static _Closure_0024__10_002D1 X9Wr3QwqKm90wSl5QCPV()
		{
			return dYjjXMwqbaJhPROwl59f;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__10_002D2
	{
		public SdD1peDDt52NrxhwEPL.PwwFTwm3ptj7PsFWs9L _0024VB_0024Local_xfile;

		public _Closure_0024__10_002D0 _0024VB_0024NonLocal__0024VB_0024Closure_3;

		private static _Closure_0024__10_002D2 oSYu9Mwqp4Ec1tDgXIBy;

		public _Closure_0024__10_002D2(_Closure_0024__10_002D2 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
			{
				num = 0;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						continue;
					}
					break;
				case 0:
					if (arg0 != null)
					{
						num = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
						{
							num = 1;
						}
						continue;
					}
					return;
				case 2:
					return;
				case 1:
					break;
				}
				_0024VB_0024Local_xfile = arg0._0024VB_0024Local_xfile;
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
				{
					num = 7;
				}
			}
		}

		[SpecialName]
		internal void _Lambda_0024__5()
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
					IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(_0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Me.stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), _0024VB_0024NonLocal__0024VB_0024Closure_3._0024VB_0024Me.Create_Button_withFilename(_0024VB_0024Local_xfile.Path), IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		static _Closure_0024__10_002D2()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool DUPIMuwqVqBK7togODHm()
		{
			return oSYu9Mwqp4Ec1tDgXIBy == null;
		}

		internal static _Closure_0024__10_002D2 tSSmqswqnIcYu4U0bIbN()
		{
			return oSYu9Mwqp4Ec1tDgXIBy;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__12_002D0
	{
		public string _0024VB_0024Local_full_path;

		public vSearch_File _0024VB_0024Me;

		public Func<wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7, bool> _0024I1;

		public Func<wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7, bool> _0024I3;

		internal static _Closure_0024__12_002D0 Ieg60Ewq08ojR2dw9kda;

		public _Closure_0024__12_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
			{
				num = 5;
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
		[DebuggerHidden]
		internal void _Lambda_0024__R1(object a0, RoutedEventArgs a1)
		{
			_Lambda_0024__0();
		}

		[SpecialName]
		internal void _Lambda_0024__0()
		{
			int num = 2;
			bool flag = default;
			wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 item = default;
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
							if (num2 == 13)
							{
								if (flag)
								{
									num3 = 4;
									continue;
								}
								break;
							}
							goto end_IL_0014;
						case 2:
							goto end_IL_0010;
						case 1:
							return;
						case 3:
							wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.Remove(item);
							num3 = 6;
							continue;
						case 4:
							try
							{
								ProcessStartInfo processStartInfo = new ProcessStartInfo(_0024VB_0024Local_full_path);
								a6svTpTV8BRwfnsnfnDK.DwUTAOlWLtI(processStartInfo, true, a6svTpTV8BRwfnsnfnDK.totTVUr5myj);
								G1svx2TVL3eadZUF7bCh.DwUTAOlWLtI(processStartInfo, G1svx2TVL3eadZUF7bCh.JcJTVXSxZyy);
								int num4 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
								{
									num4 = 1;
								}
								while (true)
								{
									switch (num4)
									{
									case 0:
										return;
									default:
										if (num5 != 989)
										{
											return;
										}
										num4 = num5;
										break;
									case 1:
										_0024VB_0024Me.Add_FileSearch_Log(_0024VB_0024Me.Search_String, _0024VB_0024Local_full_path);
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
										{
											num4 = 0;
										}
										break;
									}
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
								{
									num6 = 1;
								}
								while (true)
								{
									switch (num6)
									{
									case 0:
										return;
									default:
										if (num7 != 990)
										{
											return;
										}
										num6 = num7;
										break;
									case 2:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
										{
											num6 = 8;
										}
										break;
									case 1:
										UZXISMTnu9deNxRDxwqj.DwUTAOlWLtI(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x31332F77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c), lBOWnFTTac9OIJ0eBoAR.DwUTAOlWLtI(ex2, lBOWnFTTac9OIJ0eBoAR.jhsTTeGUl3h), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), UZXISMTnu9deNxRDxwqj.PDLTnCfr8Vc);
										num6 = 2;
										break;
									}
								}
							}
						case 6:
							UZXISMTnu9deNxRDxwqj.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5F96E9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), UZXISMTnu9deNxRDxwqj.PDLTnCfr8Vc);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							return;
						case 5:
							break;
						}
						item = wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.FirstOrDefault([SpecialName] (wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x) =>
						{
							int num8 = 1;
							bool result = default;
							while (true)
							{
								int num9 = num8;
								while (true)
								{
									switch (num9)
									{
									default:
										if (num8 == 990)
										{
											break;
										}
										goto case 1;
									case 1:
										result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.local_path, _0024VB_0024Local_full_path, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num9 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num9 = 0;
										}
										continue;
									case 0:
									case 2:
										return result;
									}
									break;
								}
							}
						});
						num3 = 3;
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
				flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(_0024VB_0024Local_full_path, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
				num = 13;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__1(wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x)
		{
			int num = 1;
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
							break;
						}
						goto case 1;
					case 1:
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.local_path, _0024VB_0024Local_full_path, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num2 = 0;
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

		[SpecialName]
		[DebuggerHidden]
		internal void _Lambda_0024__R2(object a0, MouseButtonEventArgs a1)
		{
			_Lambda_0024__2();
		}

		[SpecialName]
		internal void _Lambda_0024__2()
		{
			int num = 3;
			bool flag = default;
			wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 item = default;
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
							case 995:
								goto end_IL_0014;
							case 14:
								return;
							}
							goto end_IL_0010;
						case 4:
							return;
						case 5:
							Helper_Func.Show_File_in_Explore(_0024VB_0024Local_full_path);
							num3 = 4;
							continue;
						case 2:
							if (!flag)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
								{
									num3 = 12;
								}
								continue;
							}
							goto case 5;
						case 7:
							wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.Remove(item);
							num3 = 6;
							continue;
						case 3:
							flag = gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(_0024VB_0024Local_full_path, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 12;
							}
							continue;
						case 6:
							goto end_IL_0010;
						case 0:
						case 1:
							{
								item = wcXB00DeQr4uDFtl3JC.Data_FileSearch_Log.FirstOrDefault([SpecialName] (wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x) =>
								{
									int num4 = 2;
									bool result = default;
									while (true)
									{
										int num5 = num4;
										while (true)
										{
											switch (num5)
											{
											default:
												goto IL_0025;
											case 2:
												result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.local_path, _0024VB_0024Local_full_path, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
												num5 = 6;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
												{
													num5 = 1;
												}
												continue;
											case 0:
											case 1:
												break;
											}
											goto IL_0074;
											IL_0025:
											if (num4 == 990)
											{
												break;
											}
											goto IL_0074;
											IL_0074:
											return result;
										}
									}
								});
								num3 = 7;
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
				UZXISMTnu9deNxRDxwqj.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1449D4C2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), UZXISMTnu9deNxRDxwqj.PDLTnCfr8Vc);
				num = 14;
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__3(wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x)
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
						goto IL_0025;
					case 2:
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.local_path, _0024VB_0024Local_full_path, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0074;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0074;
					IL_0074:
					return result;
				}
			}
		}

		static _Closure_0024__12_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool UiiZ2awqcpsqCegLs7mg()
		{
			return Ieg60Ewq08ojR2dw9kda == null;
		}

		internal static _Closure_0024__12_002D0 EHtkWkwqErMlQjxcW1a3()
		{
			return Ieg60Ewq08ojR2dw9kda;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__13_002D0
	{
		public string _0024VB_0024Local_search_string;

		public string _0024VB_0024Local_local_path;

		private static _Closure_0024__13_002D0 tFa1T0wqDws3eJ0uBiIH;

		public _Closure_0024__13_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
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
		internal bool _Lambda_0024__0(wcXB00DeQr4uDFtl3JC.gq55H5m291TKiUO4rK7 x)
		{
			int num = 1;
			bool result = default;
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
						result = (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.search_string, _0024VB_0024Local_search_string, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.local_path, _0024VB_0024Local_local_path, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_00b3;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00b3;
					IL_00b3:
					return result;
				}
			}
		}

		static _Closure_0024__13_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool zcxZaYwqRNIcUXD9qPOx()
		{
			return tFa1T0wqDws3eJ0uBiIH == null;
		}

		internal static _Closure_0024__13_002D0 lvaihcwqYpVADI3kIdBQ()
		{
			return tFa1T0wqDws3eJ0uBiIH;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__9_002D0
	{
		public List<string> _0024VB_0024Local_files;

		public string _0024VB_0024Local_file_name;

		public List<string> _0024VB_0024Local_xlist;

		private static _Closure_0024__9_002D0 HiYe8QwqmIS23u6c8brA;

		public _Closure_0024__9_002D0(_Closure_0024__9_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
			{
				num = 11;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					switch (num2)
					{
					case 992:
						break;
					default:
						return;
					case 12:
						_0024VB_0024Local_file_name = arg0._0024VB_0024Local_file_name;
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
						{
							num = 8;
						}
						goto end_IL_0052;
					}
					goto IL_004e;
				case 3:
					return;
				case 4:
					return;
				case 0:
					_0024VB_0024Local_xlist = arg0._0024VB_0024Local_xlist;
					num = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
					{
						num = 4;
					}
					break;
				case 2:
					_0024VB_0024Local_files = arg0._0024VB_0024Local_files;
					num2 = 12;
					goto IL_004e;
				case 1:
					{
						if (arg0 == null)
						{
							num = 3;
							break;
						}
						goto case 2;
					}
					IL_004e:
					num = num2;
					break;
					end_IL_0052:
					break;
				}
			}
		}

		[SpecialName]
		internal void _Lambda_0024__0()
		{
			int num = 3;
			List<string>.Enumerator enumerator = default;
			int num6 = default;
			bool flag = default;
			string current = default;
			int num8 = default;
			kcs_common.clsSYS_TYPE.STR_OpenAI_Result response_SimpleMode = default;
			string user_query = default;
			List<string> xlist = default;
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
								goto case 5;
							}
							try
							{
								enumerator = wcXB00DeQr4uDFtl3JC.SYS_Program_Config.FileSearch_Folders.GetEnumerator();
								int num4 = 2;
								while (true)
								{
									switch (num4)
									{
									default:
										if (num6 == 12)
										{
											goto case 2;
										}
										if (num6 == 992)
										{
											goto IL_0117;
										}
										goto case 0;
									case 2:
										flag = enumerator.MoveNext();
										num4 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
										{
											num4 = 0;
										}
										continue;
									case 3:
									{
										_0024VB_0024Local_files = Helper_Func.Get_AllFiles(current);
										int num5 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
										{
											num5 = 12;
										}
										num6 = num5;
										goto IL_0117;
									}
									case 0:
										if (!flag)
										{
											num4 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
											{
												num4 = 0;
											}
											continue;
										}
										break;
									case 4:
										break;
									case 1:
										goto end_IL_011b;
										IL_0117:
										num4 = num6;
										continue;
									}
									current = enumerator.Current;
									num4 = 3;
									continue;
									end_IL_011b:
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num7 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
								{
									num7 = 0;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 988)
										{
											num7 = num8;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 0;
						case 2:
							response_SimpleMode = KCS_OpenAI_Object.GetResponse_SimpleMode(PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x54E8B9CB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911), _0024VB_0024Local_file_name, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX), user_query, "", "", 10000);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							num = 12;
							break;
						case 5:
							user_query = clsFunc_JSON.JSON_Convert_List_to_String(xlist);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							return;
						case 4:
							_0024VB_0024Local_xlist = clsFunc_JSON.JSON_Convert_String_to_List<string>(response_SimpleMode.msg);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							xlist = _0024VB_0024Local_files.Select((_Closure_0024__._0024I9_002D1 == null) ? (_Closure_0024__._0024I9_002D1 = [SpecialName] (string x) =>
							{
								int num9 = 1;
								string result = default;
								while (true)
								{
									int num10 = num9;
									while (true)
									{
										switch (num10)
										{
										default:
											if (num9 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 2:
											return result;
										case 1:
											result = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(x, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu).Last();
											num10 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
											{
												num10 = 0;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure_0024__._0024I9_002D1).ToList();
							num = 5;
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

		static _Closure_0024__9_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool uPfre4wqtfB3gyd1ABau()
		{
			return HiYe8QwqmIS23u6c8brA == null;
		}

		internal static _Closure_0024__9_002D0 rhukkSwqqmlGrN7MQLVO()
		{
			return HiYe8QwqmIS23u6c8brA;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__9_002D1
	{
		public string _0024VB_0024Local_xfile;

		private static _Closure_0024__9_002D1 a3lj3hwqfbV9MWscVkSe;

		public _Closure_0024__9_002D1(_Closure_0024__9_002D1 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 2;
				case 2:
					if (arg0 != null)
					{
						num = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num = 5;
						}
						break;
					}
					return;
				case 0:
					return;
				case 1:
					_0024VB_0024Local_xfile = arg0._0024VB_0024Local_xfile;
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
					{
						num = 0;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__2(string x)
		{
			int num = 1;
			bool result = default;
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
					goto IL_003b;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_003b;
					IL_003b:
					result = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(x, _0024VB_0024Local_xfile, hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
					{
						num2 = 1;
					}
				}
			}
		}

		static _Closure_0024__9_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool YXpSXlwqs6cT373nOewq()
		{
			return a3lj3hwqfbV9MWscVkSe == null;
		}

		internal static _Closure_0024__9_002D1 Pm3nxnwqa7v9th4HDVJl()
		{
			return a3lj3hwqfbV9MWscVkSe;
		}
	}

	private string Search_String;

	private SyncObject_SearchFile sync_search_file_object;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border _borMain;

	[CompilerGenerated]
	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock _lblForm_Title;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridTextGroup")]
	private Grid _gridTextGroup;

	[AccessedThroughProperty("txtMessage")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox _txtMessage;

	[AccessedThroughProperty("progressResponding")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private ProgressBar _progressResponding;

	[CompilerGenerated]
	[AccessedThroughProperty("scrMessage")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ScrollViewer _scrMessage;

	[AccessedThroughProperty("stpResult")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private StackPanel _stpResult;

	private static vSearch_File BRWF5twmtVi1woQL27nd;

	internal virtual Border borMain
	{
		[CompilerGenerated]
		get
		{
			return _borMain;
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
					_borMain = value;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return _lblForm_Title;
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
					_lblForm_Title = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
					{
						num2 = 3;
					}
				}
			}
		}
	}

	internal virtual Grid gridTextGroup
	{
		[CompilerGenerated]
		get
		{
			return _gridTextGroup;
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
					_gridTextGroup = value;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBox txtMessage
	{
		[CompilerGenerated]
		get
		{
			return _txtMessage;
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
					_txtMessage = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual ProgressBar progressResponding
	{
		[CompilerGenerated]
		get
		{
			return _progressResponding;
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
					_progressResponding = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual ScrollViewer scrMessage
	{
		[CompilerGenerated]
		get
		{
			return _scrMessage;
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
					_scrMessage = value;
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual StackPanel stpResult
	{
		[CompilerGenerated]
		get
		{
			return _stpResult;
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
						_stpResult = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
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

	public vSearch_File()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 5;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
		{
			num = 3;
		}
		int num2 = default;
		MainWindow mainWindow = default;
		while (true)
		{
			switch (num)
			{
			default:
				switch (num2)
				{
				case 994:
					break;
				default:
					return;
				case 14:
					mainWindow = (MainWindow)kcs_common_wpf.clsFunc.WPF_Get_Window_byName(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x359D53ED ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c));
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
					{
						num = 4;
					}
					goto end_IL_0053;
				}
				goto IL_004f;
			case 4:
				FQM9iTTRiHGkbNq3TjUx.DwUTAOlWLtI(this, uGlJNmT5kb6VsjToDD9A.DwUTAOlWLtI(100.0, NFe18oT0zU62KSGJu4mm.DwUTAOlWLtI(mainWindow, NFe18oT0zU62KSGJu4mm.IsRTcArqIhL) - geNLKMTcaxUA4rwqLTCo.DwUTAOlWLtI(this, geNLKMTcaxUA4rwqLTCo.spvTceOI9GA) - 20.0, uGlJNmT5kb6VsjToDD9A.RCaT53yCDGu), FQM9iTTRiHGkbNq3TjUx.YfDTRr9k0YX);
				num = 3;
				break;
			case 6:
				sync_search_file_object = new SyncObject_SearchFile(DoAfter_SearchLocal);
				num2 = 14;
				goto IL_004f;
			case 3:
				BbZubhTRkVTXpTeFEhDN.DwUTAOlWLtI(this, uGlJNmT5kb6VsjToDD9A.DwUTAOlWLtI(100.0, NO0p0eTcTEDE2IEpAPhD.DwUTAOlWLtI(mainWindow, NO0p0eTcTEDE2IEpAPhD.AssTcwMCJWM) + Bu1MtqTKQm5clajkBf8d.DwUTAOlWLtI(mainWindow, Bu1MtqTKQm5clajkBf8d.mYjTKGW5Jw3) - GdOapSTc8qRM3NqKr7Ki.DwUTAOlWLtI(this, GdOapSTc8qRM3NqKr7Ki.ElfTcUQ81Ij), uGlJNmT5kb6VsjToDD9A.RCaT53yCDGu), BbZubhTRkVTXpTeFEhDN.DPFTR3l8ump);
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
				{
					num = 11;
				}
				break;
			case 5:
				Search_String = "";
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
				{
					num = 8;
				}
				break;
			case 0:
				return;
			case 2:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(progressResponding, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
				{
					num = 11;
				}
				break;
			case 1:
				{
					InitializeComponent();
					num = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
					{
						num = 7;
					}
					break;
				}
				IL_004f:
				num = num2;
				break;
				end_IL_0053:
				break;
			}
		}
	}

	private void O6FDXA8E5E(object P_0, MouseButtonEventArgs P_1)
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
					switch (num3)
					{
					default:
						if (num2 == 10)
						{
							return;
						}
						goto IL_0037;
					case 3:
						LuwaZSTh7Wwm2CoIsuyg.DwUTAOlWLtI(this, LuwaZSTh7Wwm2CoIsuyg.avpThyJ38Cf);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						break;
					case 1:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 3;
					case 0:
						return;
					}
					goto IL_0083;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_0083;
					IL_0083:
					flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
					num3 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
					{
						num3 = 1;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 10;
		}
	}

	[AsyncStateMachine(typeof(VB_0024StateMachine_4_frm_loaded))]
	[DebuggerStepThrough]
	private void viPD6fljyN(object P_0, RoutedEventArgs P_1)
	{
		int num = 6;
		VB_0024StateMachine_4_frm_loaded stateMachine = default;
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
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						stateMachine._0024VB_0024Local_sender = P_0;
						num3 = 3;
						continue;
					case 1:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 4;
						continue;
					case 2:
						stateMachine._0024State = -1;
						num3 = 5;
						continue;
					case 4:
						return;
					case 3:
						stateMachine._0024VB_0024Local_e = P_1;
						num3 = 2;
						continue;
					case 5:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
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
			stateMachine = new VB_0024StateMachine_4_frm_loaded();
			num = 13;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
			{
				num = 13;
			}
		}
	}

	private void IBrDOepws6(object P_0, TextChangedEventArgs P_1)
	{
		int num = 3;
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
							return;
						}
						goto end_IL_0014;
					case 1:
						return;
					case 3:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtMessage, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 2;
						continue;
					case 0:
						break;
					case 4:
						Search_String = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtMessage, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						if (!flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 4;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 992)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			sync_search_file_object.OnSignal(Search_String);
			num = 11;
		}
	}

	private void O4sDQHMLOs(object P_0, KeyEventArgs P_1)
	{
		int num = 1;
		bool flag2 = default;
		Key key = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num5;
					int num4;
					switch (num3)
					{
					default:
						if (num2 != 33)
						{
							if (num2 == 1014)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						goto case 20;
					case 3:
						return;
					case 12:
						return;
					case 14:
						return;
					case 17:
						return;
					case 23:
						return;
					case 0:
						num5 = (((HDnRhxTR2Nd5YhQO8qaN.DwUTAOlWLtI(taxCJ3TRBvu1WRhGcIN6.DwUTAOlWLtI(P_1, taxCJ3TRBvu1WRhGcIN6.OTxTRbBS4Ff), HDnRhxTR2Nd5YhQO8qaN.S0RTRKlwaLd) & ModifierKeys.Alt) == ModifierKeys.Alt) ? 1 : 0);
						goto IL_041d;
					case 11:
						q3pYKgTV63DCgh4cr3dZ.DwUTAOlWLtI(P_1, true, q3pYKgTV63DCgh4cr3dZ.YWcTVO8y9Hg);
						num3 = 10;
						continue;
					case 24:
						flag2 = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.Return;
						num3 = 18;
						continue;
					case 4:
						num4 = (((hR2fv2TIJw0tSPl0Tkoe.DwUTAOlWLtI(hR2fv2TIJw0tSPl0Tkoe.dbvTIFbwr6d) & ModifierKeys.Control) == ModifierKeys.Control) ? 1 : 0);
						goto IL_043f;
					case 2:
					case 22:
						key = Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH);
						num3 = 26;
						continue;
					case 8:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtMessage, "", x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num = 21;
						break;
					case 16:
						St3bBwTpL5SOTW2ljU60.DwUTAOlWLtI(txtMessage, NlVToLTIauPAOHk13aSE.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtMessage, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), NlVToLTIauPAOHk13aSE.jHJTIe6krDU), St3bBwTpL5SOTW2ljU60.vtZTpXGo2RQ);
						num3 = 17;
						continue;
					case 9:
						x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(txtMessage, "", x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
						num3 = 3;
						continue;
					case 6:
						if (flag4)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 2;
					case 7:
						if (flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 24;
					case 15:
						if (flag)
						{
							return;
						}
						num3 = 25;
						continue;
					case 26:
						if (key != Key.Escape)
						{
							num3 = 14;
							continue;
						}
						goto case 9;
					case 13:
						q3pYKgTV63DCgh4cr3dZ.DwUTAOlWLtI(P_1, true, q3pYKgTV63DCgh4cr3dZ.YWcTVO8y9Hg);
						num3 = 5;
						continue;
					case 21:
						Find_File_byAI(Search_String);
						num = 22;
						break;
					case 5:
						sq6de9TRndmkXm2Ch80r.DwUTAOlWLtI(txtMessage, oNJDvdTRpJXKQiJJDddw.DwUTAOlWLtI(oNJDvdTRpJXKQiJJDddw.v0uTRVAWsrM), sq6de9TRndmkXm2Ch80r.xbbTR0MsLcX);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 2;
						}
						continue;
					case 19:
					case 25:
						Search_String = kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtMessage, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 18;
						}
						continue;
					case 1:
						if (ixK7eTTRu58DxP2uiMcU.DwUTAOlWLtI(P_1, ixK7eTTRu58DxP2uiMcU.f4MTRCoO2sb) == Key.Return)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						num5 = 0;
						goto IL_041d;
					case 18:
						if (!flag2)
						{
							num = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
							{
								num = 33;
							}
							break;
						}
						goto case 11;
					case 10:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(JOH75jT9oeb7K9tAEm6k.DwUTAOlWLtI(kiL5HmTpccq5Knbc8oNB.DwUTAOlWLtI(txtMessage, kiL5HmTpccq5Knbc8oNB.Xk2TpE3BNPM), JOH75jT9oeb7K9tAEm6k.tV8T9IFNjgn), "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 8;
						}
						continue;
					case 20:
						{
							if (Lf3vyyToH1O9wRkKfGWO.DwUTAOlWLtI(P_1, Lf3vyyToH1O9wRkKfGWO.YOCToN9wZEH) == Key.V)
							{
								num3 = 4;
								continue;
							}
							num4 = 0;
							goto IL_043f;
						}
						IL_041d:
						flag3 = (byte)num5 != 0;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 31;
						}
						continue;
						IL_043f:
						flag4 = (byte)num4 != 0;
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

	private void E0YDGxQFxw(object P_0, RoutedEventArgs P_1)
	{
		int num = 2;
		vSetting_Folder vSetting_Folder2 = default;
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
				case 0:
					return;
				case 2:
					vSetting_Folder2 = new vSetting_Folder();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
					{
						num2 = 0;
					}
					break;
				case 1:
					jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vSetting_Folder2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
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

	private void LRoDJrU8on(object P_0, RoutedEventArgs P_1)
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
				I89wUpTwz1KZgMCxbrWX.DwUTAOlWLtI(this, I89wUpTwz1KZgMCxbrWX.W8dToA0yHv1);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
				{
					num2 = 6;
				}
			}
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_9_Find_File_byAI))]
	public void Find_File_byAI(string file_name)
	{
		int num = 4;
		VB_0024StateMachine_9_Find_File_byAI stateMachine = default;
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
							goto case 5;
						}
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 5;
						continue;
					case 0:
						stateMachine._0024VB_0024Local_file_name = file_name;
						num3 = 1;
						continue;
					case 5:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						stateMachine = new VB_0024StateMachine_9_Find_File_byAI();
						num3 = 3;
						continue;
					case 3:
						stateMachine._0024VB_0024Me = this;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						break;
					case 2:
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
			stateMachine._0024State = -1;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
			{
				num = 1;
			}
		}
	}

	public Task Find_File_byLog(string file_name)
	{
		int num = 3;
		_Closure_0024__10_002D0 obj = default;
		Task result = default;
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
							goto case 4;
						}
						obj._0024VB_0024Local_file_name = file_name;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						break;
					case 0:
						result = GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI(obj._Lambda_0024__0, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						obj = new _Closure_0024__10_002D0(obj);
						num3 = 2;
						continue;
					case 4:
					case 5:
						return result;
					case 1:
						obj._0024VB_0024Local_collected_list = new List<string>();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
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
			obj._0024VB_0024Me = this;
			num = 12;
		}
	}

	public void DoAfter_SearchLocal()
	{
		int num = 2;
		List<string>.Enumerator enumerator = default;
		int num4 = default;
		bool flag = default;
		string current = default;
		int num6 = default;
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
					return;
				case 3:
					try
					{
						enumerator = Oli7iXD0aE8SIYZWMlX.SYS_Collected_List.GetEnumerator();
						int num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num3 = 1;
						}
						while (true)
						{
							switch (num3)
							{
							case 2:
								return;
							default:
								if (num4 != 12)
								{
									if (num4 == 992)
									{
										goto IL_0077;
									}
									goto case 0;
								}
								if (!flag)
								{
									num3 = 2;
									continue;
								}
								break;
							case 4:
								IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Create_Button_withFilename(current), IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num3 = 5;
								}
								continue;
							case 0:
							case 1:
								flag = enumerator.MoveNext();
								num4 = 12;
								goto IL_0077;
							case 3:
								break;
								IL_0077:
								num3 = num4;
								continue;
							}
							current = enumerator.Current;
							num3 = 4;
						}
					}
					finally
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						int num5 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num5 = 1;
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 988)
								{
									num5 = num6;
									continue;
								}
								break;
							case 0:
								break;
							}
							break;
						}
					}
				case 2:
					zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(stpResult, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
					{
						num2 = 7;
					}
					continue;
				case 1:
					break;
				}
				goto IL_01f8;
				IL_0029:
				if (num == 991)
				{
					break;
				}
				goto IL_01f8;
				IL_01f8:
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
				{
					num2 = 6;
				}
			}
		}
	}

	public Button Create_Button_withFilename(string full_path)
	{
		int num = 5;
		Button button = default;
		StackPanel stackPanel = default;
		TextBlock textBlock2 = default;
		Button result = default;
		_Closure_0024__12_002D0 obj = default;
		TextBlock textBlock = default;
		Image image = default;
		string uriString = default;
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
						if (num2 != 29)
						{
							if (num2 == 1010)
							{
								goto end_IL_0014;
							}
							goto case 12;
						}
						kQwXdJThM87HuaAnbtTG.DwUTAOlWLtI(button, new Thickness(0.0, 0.0, 0.0, 5.0), kQwXdJThM87HuaAnbtTG.TX0Thv8nlGs);
						num3 = 12;
						continue;
					case 19:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(stackPanel, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), textBlock2, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 14;
						continue;
					case 9:
						result = button;
						num3 = 15;
						continue;
					case 8:
						tm5dJxTo20pZv15g7eqi.DwUTAOlWLtI(button, stackPanel, tm5dJxTo20pZv15g7eqi.mqbToK6q9Rj);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 4;
						}
						continue;
					case 16:
						vF181uThYNQRIQugR2mM.DwUTAOlWLtI(button, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
						num = 29;
						break;
					case 14:
						button = new Button();
						num3 = 13;
						continue;
					case 0:
						obj._0024VB_0024Local_full_path = full_path;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 7;
						}
						continue;
					case 6:
					{
						StackPanel stackPanel2 = new StackPanel();
						IrCvUCTRcVb606NWVRJy.DwUTAOlWLtI(stackPanel2, Orientation.Horizontal, IrCvUCTRcVb606NWVRJy.ACXTRE3xfIJ);
						stackPanel = stackPanel2;
						num3 = 3;
						continue;
					}
					case 10:
						pg1H4FTRDdk3q9UesA7h.DwUTAOlWLtI(button, obj._Lambda_0024__R2, pg1H4FTRDdk3q9UesA7h.JG9TRRXhEms);
						num3 = 9;
						continue;
					case 4:
						obj._0024VB_0024Me = this;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						textBlock2 = textBlock;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 1;
						}
						continue;
					case 20:
						itVmIWTojn0k7tEUeJai.DwUTAOlWLtI(button, obj._Lambda_0024__R1, itVmIWTojn0k7tEUeJai.RtJTo5mQdIO);
						num3 = 10;
						continue;
					case 5:
						obj = new _Closure_0024__12_002D0();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 4;
						}
						continue;
					case 18:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock, yJuPOoT4oRapJJU7OsZd.DwUTAOlWLtI(obj._0024VB_0024Local_full_path, yJuPOoT4oRapJJU7OsZd.CXqT4I75v4o), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 10;
						}
						continue;
					case 7:
						XUC5TOTBiyvB8KPsaEoT.DwUTAOlWLtI(image, new BitmapImage(new Uri(uriString, UriKind.RelativeOrAbsolute)), XUC5TOTBiyvB8KPsaEoT.LwjTBrO77J2);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 17;
						}
						continue;
					case 21:
					{
						Image image2 = new Image();
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(image2, 20.0, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(image2, 20.0, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						kQwXdJThM87HuaAnbtTG.DwUTAOlWLtI(image2, new Thickness(0.0, 0.0, 3.0, 0.0), kQwXdJThM87HuaAnbtTG.TX0Thv8nlGs);
						image = image2;
						num3 = 7;
						continue;
					}
					case 17:
						textBlock = new TextBlock();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 18;
						}
						continue;
					case 13:
						jTFvtjThJ1KmEGa3UZnh.DwUTAOlWLtI(button, (Style)sK25gCTh6iFWtssCqnRu.DwUTAOlWLtI(this, kcs_common_wpf.clsSYS_VAR.SYS_StyleName_Button_Primary, sK25gCTh6iFWtssCqnRu.i7UThOH1FOn), jTFvtjThJ1KmEGa3UZnh.RSBThFPA9g8);
						num3 = 8;
						continue;
					case 2:
						V4mKXuThQtmONJwBORYX.DwUTAOlWLtI(textBlock, (Brush)sK25gCTh6iFWtssCqnRu.DwUTAOlWLtI(this, kcs_common_wpf.clsSYS_VAR.SYS_StyleName_Color_White, sK25gCTh6iFWtssCqnRu.i7UThOH1FOn), V4mKXuThQtmONJwBORYX.OmKThG6usbE);
						num3 = 11;
						continue;
					case 3:
						uriString = kcs_common_wpf.clsFunc.WPF_Get_Ext_Image(KiRbgQTrutXMIXntl5rW.DwUTAOlWLtI(obj._0024VB_0024Local_full_path, KiRbgQTrutXMIXntl5rW.kv0TrC61e7G));
						num3 = 21;
						continue;
					case 1:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(stackPanel, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), image, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 19;
						}
						continue;
					case 12:
						sFPUXpTB8Hd7r40SvP38.DwUTAOlWLtI(button, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A4C68C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), sFPUXpTB8Hd7r40SvP38.hYRTBUIZbR9);
						num = 20;
						break;
					case 15:
					case 22:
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
		}
	}

	[AsyncStateMachine(typeof(VB_0024StateMachine_13_Add_FileSearch_Log))]
	[DebuggerStepThrough]
	public void Add_FileSearch_Log(string search_string, string local_path)
	{
		int num = 1;
		VB_0024StateMachine_13_Add_FileSearch_Log stateMachine = default;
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
					case 5:
						stateMachine._0024VB_0024Local_search_string = search_string;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 6;
						continue;
					case 3:
						goto end_IL_0010;
					case 1:
						stateMachine = new VB_0024StateMachine_13_Add_FileSearch_Log();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						stateMachine._0024VB_0024Me = this;
						num3 = 5;
						continue;
					case 2:
						stateMachine._0024VB_0024Local_local_path = local_path;
						num3 = 3;
						continue;
					case 6:
						return;
					}
					switch (num2)
					{
					case 994:
						break;
					default:
						return;
					case 13:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 4;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			stateMachine._0024State = -1;
			num = 13;
		}
	}

	private void iNsDFMc6yd(object P_0, RoutedEventArgs P_1)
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
				Helper_Func.Process_GoLink(wcXB00DeQr4uDFtl3JC.SYS_Link_Help);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
				{
					num2 = 6;
				}
			}
		}
	}

	static vSearch_File()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool yZvIHmwmqq6XttQrifs8()
	{
		return BRWF5twmtVi1woQL27nd == null;
	}

	internal static vSearch_File z0wDgCwmfLGuwO05EqBa()
	{
		return BRWF5twmtVi1woQL27nd;
	}
}
