using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using AoIBWWlDJbaf7LijnA;
using Microsoft.VisualBasic.CompilerServices;
using QC02_Plugin;
using UWxvxUSU2ZrCqT9K8B;
using kcs_common;
using kcs_common_wpf;
using kcs_lisence;
using kcs_login;

namespace EQL_2026;

[DesignerGenerated]
public class MainWindow : Window, IComponentConnector
{
	[CompilerGenerated]
	private sealed class VB$StateMachine_10_tbImportEtabs_Click : IAsyncStateMachine
	{
		public int $State;

		public AsyncVoidMethodBuilder $Builder;

		internal object $VB$Local_sender;

		internal RoutedEventArgs $VB$Local_e;

		internal MainWindow $VB$Me;

		internal TaskAwaiter<bool> $A0;

		internal static VB$StateMachine_10_tbImportEtabs_Click YF0tP4MNkjypOSM3Zpyi;

		public VB$StateMachine_10_tbImportEtabs_Click()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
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
			int num = 2;
			int num4 = default;
			int num6 = default;
			bool isImportingModel = default;
			int num10 = default;
			TaskAwaiter<bool> awaiter = default;
			bool flag = default;
			bool result = default;
			int num12 = default;
			int num15 = default;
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
						case 1:
							try
							{
								int num5;
								if (num4 != -3)
								{
									num5 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
									{
										num5 = 18;
									}
									goto IL_0085;
								}
								goto IL_0101;
								IL_0085:
								while (true)
								{
									int num7;
									switch (num5)
									{
									default:
										if (num6 != 19)
										{
											if (num6 == 999)
											{
												goto IL_0081;
											}
											goto case 7;
										}
										break;
									case 4:
										goto end_IL_0085;
									case 0:
									case 10:
										$VB$Me.SetModelImportBusy(isBusy: true);
										num7 = 3;
										goto IL_007d;
									case 3:
									case 5:
										break;
									case 7:
									case 8:
										isImportingModel = $VB$Me._isImportingModel;
										num5 = 6;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a == 0)
										{
											num5 = 11;
										}
										continue;
									case 11:
										try
										{
											int num8;
											if (num4 != -3)
											{
												num8 = 5;
												goto IL_01a1;
											}
											goto IL_0284;
											IL_0284:
											num4 = ($State = -1);
											num8 = 2;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
											{
												num8 = 1;
											}
											goto IL_01a1;
											IL_01a1:
											while (true)
											{
												int num9;
												switch (num8)
												{
												default:
													if (num10 != 32)
													{
														if (num10 == 1012)
														{
															goto IL_019d;
														}
														goto case 4;
													}
													return;
												case 1:
													return;
												case 14:
													$VB$Me.Relist_ListMode();
													num8 = 7;
													continue;
												case 21:
													awaiter = $A0;
													num8 = 9;
													continue;
												case 12:
													flag = result;
													num8 = 3;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 == 0)
													{
														num8 = 32;
													}
													continue;
												case 8:
												case 10:
													break;
												case 16:
												case 23:
												case 24:
													awaiter = molFunc_CSI.Model_Import_From_API_Etabs_SAP().GetAwaiter();
													num8 = 15;
													continue;
												case 5:
												case 13:
													if (num4 == 0)
													{
														num8 = 6;
														continue;
													}
													goto case 16;
												case 9:
													$A0 = default;
													num9 = 4;
													goto IL_0199;
												case 4:
												case 11:
													result = awaiter.GetResult();
													num8 = 0;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 != 0)
													{
														num8 = 2;
													}
													continue;
												case 3:
													if (flag)
													{
														num8 = 14;
														continue;
													}
													goto end_IL_01a1;
												case 22:
													$A0 = awaiter;
													num9 = 17;
													goto IL_0199;
												case 0:
													awaiter = default;
													num8 = 32;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a != 0)
													{
														num8 = 12;
													}
													continue;
												case 2:
													num4 = ($State = 0);
													num8 = 22;
													continue;
												case 7:
													$VB$Me.tbRun_Click(null, null);
													num8 = 18;
													continue;
												case 6:
												case 19:
												case 20:
													num4 = ($State = -1);
													num8 = 3;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_14fffb796ed445d891da1d47b6e54eff == 0)
													{
														num8 = 21;
													}
													continue;
												case 17:
												{
													ref AsyncVoidMethodBuilder reference = ref $Builder;
													VB$StateMachine_10_tbImportEtabs_Click stateMachine = this;
													reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
													num9 = 32;
													goto IL_0199;
												}
												case 15:
													if (!awaiter.IsCompleted)
													{
														num8 = 2;
														continue;
													}
													goto case 4;
												case 18:
													goto end_IL_01a1;
													IL_0199:
													num10 = num9;
													goto IL_019d;
													IL_019d:
													num8 = num10;
													continue;
												}
												goto IL_0284;
												continue;
												end_IL_01a1:
												break;
											}
										}
										finally
										{
											int num11;
											if (num4 >= 0)
											{
												num11 = 3;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e != 0)
												{
													num11 = 3;
												}
												goto IL_04b3;
											}
											goto IL_04ff;
											IL_04b3:
											while (true)
											{
												switch (num11)
												{
												default:
													if (num12 == 991)
													{
														goto IL_04af;
													}
													goto end_IL_04b3;
												case 3:
													goto end_IL_04b3;
												case 0:
													break;
												case 2:
													goto end_IL_04b3;
												case 1:
													goto end_IL_04b3;
												}
												goto IL_04ff;
												IL_04af:
												num11 = num12;
												continue;
												end_IL_04b3:
												break;
											}
											goto end_IL_047a;
											IL_04ff:
											$VB$Me.SetModelImportBusy(isBusy: false);
											num11 = 2;
											goto IL_04b3;
											end_IL_047a:;
										}
										goto end_IL_0085;
									case 1:
									case 9:
										if (num4 != 0)
										{
											goto case 7;
										}
										num7 = 7;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 == 0)
										{
											num7 = 19;
										}
										goto IL_007d;
									case 6:
										if (isImportingModel)
										{
											goto end_IL_0085;
										}
										num5 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 != 0)
										{
											num5 = 14;
										}
										continue;
									case 2:
										goto end_IL_0085;
										IL_007d:
										num6 = num7;
										goto IL_0081;
										IL_0081:
										num5 = num6;
										continue;
									}
									goto IL_0101;
									continue;
									end_IL_0085:
									break;
								}
								goto end_IL_004b;
								IL_0101:
								num5 = 11;
								goto IL_0085;
								end_IL_004b:;
							}
							catch (Exception ex)
							{
								ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
								Exception ex2 = ex;
								int num13 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b == 0)
								{
									num13 = 2;
								}
								while (true)
								{
									switch (num13)
									{
									default:
										if (num15 != 10)
										{
											if (num15 == 990)
											{
												goto IL_0605;
											}
											goto case 0;
										}
										HCreG3IeQLpcH8wWPPT.a2IMAhKXy5(ref $Builder, ex2, HCreG3IeQLpcH8wWPPT.xJvIhwF9cg);
										num13 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 != 0)
										{
											num13 = 5;
										}
										break;
									case 0:
										aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
										num13 = 9;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
										{
											num13 = 1;
										}
										break;
									case 2:
									{
										$State = -2;
										int num14 = 9;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c == 0)
										{
											num14 = 10;
										}
										num15 = num14;
										goto IL_0605;
									}
									case 1:
										return;
										IL_0605:
										num13 = num15;
										break;
									}
								}
							}
							goto end_IL_0010;
						case 2:
							num4 = $State;
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 != 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							return;
						case 0:
							goto end_IL_0010;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							LAr4deIV9I74BjQmvfj.a2IMAhKXy5(ref $Builder, LAr4deIV9I74BjQmvfj.cuvIJTxZ82);
							num3 = 3;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num4 = ($State = -2);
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

		static VB$StateMachine_10_tbImportEtabs_Click()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool P84EVFMN0BvfejKw4nZH()
		{
			return YF0tP4MNkjypOSM3Zpyi == null;
		}

		internal static VB$StateMachine_10_tbImportEtabs_Click Ov0oh2MN4r6YMirIMtWZ()
		{
			return YF0tP4MNkjypOSM3Zpyi;
		}
	}

	[CompilerGenerated]
	private sealed class VB$StateMachine_9_tbImportMDB_Click : IAsyncStateMachine
	{
		public int $State;

		public AsyncVoidMethodBuilder $Builder;

		internal object $VB$Local_sender;

		internal RoutedEventArgs $VB$Local_e;

		internal MainWindow $VB$Me;

		internal TaskAwaiter<bool> $A0;

		private static VB$StateMachine_9_tbImportMDB_Click agq6YkMNPhDdTroqDtjy;

		public VB$StateMachine_9_tbImportMDB_Click()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6 == 0)
			{
				num = 3;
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
			int num11 = default;
			bool isImportingModel = default;
			int num8 = default;
			bool flag2 = default;
			bool result = default;
			TaskAwaiter<bool> awaiter = default;
			bool flag = default;
			int num10 = default;
			int num13 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					IL_0010:
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						case 1:
							num4 = ($State = -2);
							num = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4c649538d6744a898af83b379297d154 == 0)
							{
								num = 10;
							}
							goto end_IL_0014;
						case 0:
							return;
						case 2:
							try
							{
								int num5;
								if (num4 != -3)
								{
									num5 = 17;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 == 0)
									{
										num5 = 1;
									}
									goto IL_00e0;
								}
								goto IL_018f;
								IL_00e0:
								while (true)
								{
									switch (num5)
									{
									default:
										if (num11 != 18)
										{
											if (num11 == 998)
											{
												goto IL_00dc;
											}
											goto case 1;
										}
										break;
									case 4:
									case 5:
										isImportingModel = $VB$Me._isImportingModel;
										num5 = 3;
										continue;
									case 1:
									case 7:
										if (num4 == 0)
										{
											num11 = 18;
											goto IL_00dc;
										}
										goto case 4;
									case 0:
									case 8:
										break;
									case 9:
										goto end_IL_00e0;
									case 3:
										if (isImportingModel)
										{
											num5 = 9;
											continue;
										}
										goto case 6;
									case 6:
										$VB$Me.SetModelImportBusy(isBusy: true);
										num5 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 != 0)
										{
											num5 = 18;
										}
										continue;
									case 2:
										try
										{
											int num6;
											if (num4 != -3)
											{
												num6 = 26;
												goto IL_022f;
											}
											goto IL_0641;
											IL_0641:
											num4 = ($State = -1);
											num6 = 9;
											goto IL_022f;
											IL_022f:
											while (true)
											{
												int num7;
												switch (num6)
												{
												case 9:
													return;
												default:
													if (num8 == 39)
													{
														return;
													}
													if (num8 == 1019)
													{
														goto IL_022b;
													}
													goto case 20;
												case 24:
												case 28:
												case 30:
													num4 = ($State = -1);
													num6 = 18;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 != 0)
													{
														num6 = 29;
													}
													continue;
												case 22:
													LkVxRfR27SBZbNjnF7h.a2IMAhKXy5($VB$Me.radMETHOD_Phan_Tich_Pho, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
													num6 = 16;
													continue;
												case 12:
													flag2 = molSYS_VAR.SYS_General.K_Method_ID == clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO;
													num6 = 38;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c == 0)
													{
														num6 = 8;
													}
													continue;
												case 0:
													goto end_IL_022f;
												case 20:
												case 31:
													result = awaiter.GetResult();
													num6 = 6;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a != 0)
													{
														num6 = 33;
													}
													continue;
												case 7:
												case 26:
													if (num4 == 0)
													{
														num6 = 28;
														continue;
													}
													goto case 5;
												case 25:
													$A0 = awaiter;
													num6 = 21;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 != 0)
													{
														num6 = 27;
													}
													continue;
												case 3:
												case 16:
													$VB$Me.Relist_ListMode();
													num7 = 13;
													goto IL_0227;
												case 8:
													if (!flag2)
													{
														num6 = 3;
														if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
														{
															num6 = 19;
														}
														continue;
													}
													goto case 22;
												case 4:
													num4 = ($State = 0);
													num6 = 25;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
													{
														num6 = 5;
													}
													continue;
												case 13:
													$VB$Me.tbRun_Click(null, null);
													num6 = 15;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
													{
														num6 = 37;
													}
													continue;
												case 19:
													flag = !result;
													num6 = 11;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc == 0)
													{
														num6 = 13;
													}
													continue;
												case 18:
													awaiter = $A0;
													num6 = 27;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
													{
														num6 = 2;
													}
													continue;
												case 14:
													fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5($VB$Me.data_tinhtoan, null, fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
													num6 = 12;
													continue;
												case 11:
													if (flag)
													{
														num6 = 0;
														if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 == 0)
														{
															num6 = 18;
														}
														continue;
													}
													goto case 10;
												case 10:
													$VB$Me._lastCalculatedMethod = null;
													num6 = 14;
													continue;
												case 6:
													awaiter = default;
													num6 = 19;
													continue;
												case 27:
												{
													ref AsyncVoidMethodBuilder reference = ref $Builder;
													VB$StateMachine_9_tbImportMDB_Click stateMachine = this;
													reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
													num7 = 39;
													goto IL_0227;
												}
												case 5:
												case 21:
												case 23:
													awaiter = molFunc_MDB.Model_Import_From_MDB($VB$Me).GetAwaiter();
													num6 = 34;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
													{
														num6 = 1;
													}
													continue;
												case 2:
													$A0 = default;
													num6 = 20;
													continue;
												case 1:
													if (!awaiter.IsCompleted)
													{
														num6 = 4;
														continue;
													}
													goto case 20;
												case 17:
												case 29:
													break;
												case 15:
													goto end_IL_022f;
													IL_022b:
													num6 = num8;
													continue;
													IL_0227:
													num8 = num7;
													goto IL_022b;
												}
												goto IL_0641;
												continue;
												end_IL_022f:
												break;
											}
										}
										finally
										{
											int num9;
											if (num4 >= 0)
											{
												num9 = 0;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
												{
													num9 = 9;
												}
												goto IL_06b8;
											}
											goto IL_06f0;
											IL_06b8:
											while (true)
											{
												switch (num9)
												{
												default:
													if (num10 == 991)
													{
														goto IL_06b4;
													}
													goto end_IL_06b8;
												case 2:
													goto end_IL_06b8;
												case 1:
													break;
												case 0:
													goto end_IL_06b8;
												case 3:
													goto end_IL_06b8;
												}
												goto IL_06f0;
												IL_06b4:
												num9 = num10;
												continue;
												end_IL_06b8:
												break;
											}
											goto end_IL_067f;
											IL_06f0:
											$VB$Me.SetModelImportBusy(isBusy: false);
											num9 = 2;
											goto IL_06b8;
											end_IL_067f:;
										}
										goto end_IL_00e0;
									case 10:
										goto end_IL_00e0;
										IL_00dc:
										num5 = num11;
										continue;
									}
									goto IL_018f;
									continue;
									end_IL_00e0:
									break;
								}
								goto end_IL_00a6;
								IL_018f:
								num5 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
								{
									num5 = 4;
								}
								goto IL_00e0;
								end_IL_00a6:;
							}
							catch (Exception ex)
							{
								ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
								Exception ex2 = ex;
								int num12 = 2;
								while (true)
								{
									switch (num12)
									{
									default:
										if (num13 == 10)
										{
											return;
										}
										if (num13 == 990)
										{
											goto IL_0770;
										}
										goto case 2;
									case 2:
										$State = -2;
										num12 = 1;
										break;
									case 0:
									{
										aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
										int num14 = 10;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 == 0)
										{
											num14 = 1;
										}
										num13 = num14;
										goto IL_0770;
									}
									case 1:
										{
											HCreG3IeQLpcH8wWPPT.a2IMAhKXy5(ref $Builder, ex2, HCreG3IeQLpcH8wWPPT.xJvIhwF9cg);
											num12 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 == 0)
											{
												num12 = 4;
											}
											break;
										}
										IL_0770:
										num12 = num13;
										break;
									}
								}
							}
							goto case 1;
						case 3:
							num4 = $State;
							num3 = 2;
							continue;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							LAr4deIV9I74BjQmvfj.a2IMAhKXy5(ref $Builder, LAr4deIV9I74BjQmvfj.cuvIJTxZ82);
							num3 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					break;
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

		static VB$StateMachine_9_tbImportMDB_Click()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool jUT50gMN6ue9emhbKXtS()
		{
			return agq6YkMNPhDdTroqDtjy == null;
		}

		internal static VB$StateMachine_9_tbImportMDB_Click U09qbaMNUWgr6Mrp5mSg()
		{
			return agq6YkMNPhDdTroqDtjy;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure$__
	{
		public static readonly _Closure$__ $I;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Story_byMass, int> $I41-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Story_byMass, int> $I41-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I42-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I42-1;

		private static _Closure$__ eFtU6gMNCFSKWKpl105q;

		public _Closure$__()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
			{
				num = 1;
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

		static _Closure$__()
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
						case 3:
							return;
						case 2:
							goto end_IL_0010;
						case 0:
							oMu6jVbdhHEH79DDhU.u1hOixwpQ();
							num3 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
							{
								num3 = 8;
							}
							continue;
						case 1:
							oMu6jVbdhHEH79DDhU.n8kD0qL3P();
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							$I = new _Closure$__();
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_14fffb796ed445d891da1d47b6e54eff == 0)
							{
								num3 = 3;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				gttro5yuWySr2hbdEM.kAA5ah4jrN0();
				num = 10;
			}
		}

		[SpecialName]
		internal int _Lambda$__41-0(kcs_common.clsSYS_TYPE.cSTR_Story_byMass x)
		{
			int num = 2;
			int level = default;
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
						return level;
					case 2:
						level = x.level;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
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

		[SpecialName]
		internal int _Lambda$__41-1(kcs_common.clsSYS_TYPE.cSTR_Story_byMass x)
		{
			int num = 2;
			int level = default;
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
						level = x.level;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0060;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0060;
					IL_0060:
					return level;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__42-0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_90c834698b324b3b90fd024759a1054b == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__42-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0087;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0087;
					IL_0087:
					return result;
				}
			}
		}

		internal static bool EyLJZsMNadpo3Pnfl8LH()
		{
			return eFtU6gMNCFSKWKpl105q == null;
		}

		internal static _Closure$__ H3SkCwMNGAHvfc7c6IXl()
		{
			return eFtU6gMNCFSKWKpl105q;
		}
	}

	private clsSYS_TYPE.ENUM_PHUONGPHAPTINH? _lastCalculatedMethod;

	private bool _isImportingModel;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("frmMain")]
	private MainWindow _frmMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border _borMain;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txt_Title")]
	private TextBlock _txt_Title;

	[CompilerGenerated]
	[AccessedThroughProperty("butImportMDB")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button _butImportMDB;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboTinhThanhPho")]
	private ComboBox _cboTinhThanhPho;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboQuanHuyen")]
	private ComboBox _cboQuanHuyen;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txt_loaipho")]
	private TextBox _txt_loaipho;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboLoaiNenDat")]
	private ComboBox _cboLoaiNenDat;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butSet_Agr")]
	private Button _butSet_Agr;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("cboGamma")]
	private ComboBox _cboGamma;

	[AccessedThroughProperty("txt_gamma")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox _txt_gamma;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("cboCapDeo")]
	private ComboBox _cboCapDeo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblDacDiemKetCau")]
	private TextBlock _lblDacDiemKetCau;

	[CompilerGenerated]
	[AccessedThroughProperty("cboDacDiemKetCau")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ComboBox _cboDacDiemKetCau;

	[CompilerGenerated]
	[AccessedThroughProperty("lblKw")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock _lblKw;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtKw")]
	[CompilerGenerated]
	private TextBox _txtKw;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkDeu_Dan_Theo_Mat_Dung")]
	private CheckBox _chkDeu_Dan_Theo_Mat_Dung;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkDeu_Dan_Theo_Mat_Bang")]
	private CheckBox _chkDeu_Dan_Theo_Mat_Bang;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("dataPARAMETER")]
	private DataGrid _dataPARAMETER;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("radMETHOD_Gia_Tri_Pho")]
	private RadioButton _radMETHOD_Gia_Tri_Pho;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("radMETHOD_Tinh_Luc")]
	private RadioButton _radMETHOD_Tinh_Luc;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("radMETHOD_Phan_Tich_Pho")]
	private RadioButton _radMETHOD_Phan_Tich_Pho;

	[AccessedThroughProperty("cboMode")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ComboBox _cboMode;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("data_tinhtoan")]
	[CompilerGenerated]
	private DataGrid _data_tinhtoan;

	private bool _contentLoaded;

	internal static MainWindow k0TpuQM8GwVAeLnaJgof;

	internal virtual MainWindow frmMain
	{
		[CompilerGenerated]
		get
		{
			return _frmMain;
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
					_frmMain = value;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
					{
						num2 = 4;
					}
				}
			}
		}
	}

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
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						_borMain = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
						{
							num2 = 4;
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

	internal virtual TextBlock txt_Title
	{
		[CompilerGenerated]
		get
		{
			return _txt_Title;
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
					_txt_Title = value;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
					{
						num2 = 4;
					}
				}
			}
		}
	}

	internal virtual Button butImportMDB
	{
		[CompilerGenerated]
		get
		{
			return _butImportMDB;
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
						_butImportMDB = value;
						num2 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 == 0)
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

	internal virtual ComboBox cboTinhThanhPho
	{
		[CompilerGenerated]
		get
		{
			return _cboTinhThanhPho;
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
						_cboTinhThanhPho = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
						{
							num2 = 3;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	internal virtual ComboBox cboQuanHuyen
	{
		[CompilerGenerated]
		get
		{
			return _cboQuanHuyen;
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
						_cboQuanHuyen = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e516bbfb2f25495cb6d36a86f09c66f7 != 0)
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

	internal virtual TextBox txt_loaipho
	{
		[CompilerGenerated]
		get
		{
			return _txt_loaipho;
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
						_txt_loaipho = value;
						num2 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e != 0)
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

	internal virtual ComboBox cboLoaiNenDat
	{
		[CompilerGenerated]
		get
		{
			return _cboLoaiNenDat;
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
					_cboLoaiNenDat = value;
					num2 = 5;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Button butSet_Agr
	{
		[CompilerGenerated]
		get
		{
			return _butSet_Agr;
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
					_butSet_Agr = value;
					num2 = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual ComboBox cboGamma
	{
		[CompilerGenerated]
		get
		{
			return _cboGamma;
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
						_cboGamma = value;
						num2 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1b383844e0d14de78f5fdc9953ffb536 == 0)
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

	internal virtual TextBox txt_gamma
	{
		[CompilerGenerated]
		get
		{
			return _txt_gamma;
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
						_txt_gamma = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff != 0)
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

	internal virtual ComboBox cboCapDeo
	{
		[CompilerGenerated]
		get
		{
			return _cboCapDeo;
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
						_cboCapDeo = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 != 0)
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

	internal virtual TextBlock lblDacDiemKetCau
	{
		[CompilerGenerated]
		get
		{
			return _lblDacDiemKetCau;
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
						_lblDacDiemKetCau = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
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
	}

	internal virtual ComboBox cboDacDiemKetCau
	{
		[CompilerGenerated]
		get
		{
			return _cboDacDiemKetCau;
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
					_cboDacDiemKetCau = value;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblKw
	{
		[CompilerGenerated]
		get
		{
			return _lblKw;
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
						_lblKw = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c != 0)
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

	internal virtual TextBox txtKw
	{
		[CompilerGenerated]
		get
		{
			return _txtKw;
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
					_txtKw = value;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual CheckBox chkDeu_Dan_Theo_Mat_Dung
	{
		[CompilerGenerated]
		get
		{
			return _chkDeu_Dan_Theo_Mat_Dung;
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
					_chkDeu_Dan_Theo_Mat_Dung = value;
					num2 = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual CheckBox chkDeu_Dan_Theo_Mat_Bang
	{
		[CompilerGenerated]
		get
		{
			return _chkDeu_Dan_Theo_Mat_Bang;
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
					_chkDeu_Dan_Theo_Mat_Bang = value;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
					{
						num2 = 6;
					}
				}
			}
		}
	}

	internal virtual DataGrid dataPARAMETER
	{
		[CompilerGenerated]
		get
		{
			return _dataPARAMETER;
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
					_dataPARAMETER = value;
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual RadioButton radMETHOD_Gia_Tri_Pho
	{
		[CompilerGenerated]
		get
		{
			return _radMETHOD_Gia_Tri_Pho;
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
					_radMETHOD_Gia_Tri_Pho = value;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual RadioButton radMETHOD_Tinh_Luc
	{
		[CompilerGenerated]
		get
		{
			return _radMETHOD_Tinh_Luc;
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
					_radMETHOD_Tinh_Luc = value;
					num2 = 6;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual RadioButton radMETHOD_Phan_Tich_Pho
	{
		[CompilerGenerated]
		get
		{
			return _radMETHOD_Phan_Tich_Pho;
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
					_radMETHOD_Phan_Tich_Pho = value;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual ComboBox cboMode
	{
		[CompilerGenerated]
		get
		{
			return _cboMode;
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
					_cboMode = value;
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a63616457d04493a090743e6cd984d2 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual DataGrid data_tinhtoan
	{
		[CompilerGenerated]
		get
		{
			return _data_tinhtoan;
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
						_data_tinhtoan = value;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 != 0)
						{
							num2 = 3;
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

	public MainWindow()
	{
		oMu6jVbdhHEH79DDhU.u1hOixwpQ();
		gttro5yuWySr2hbdEM.kAA5ah4jrN0();
		base..ctor();
		int num = 5;
		if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 == 0)
		{
			num = 14;
		}
		int num3 = default;
		bool flag = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 14)
				{
					if (num3 == 994)
					{
						goto IL_004f;
					}
					goto case 4;
				}
				flag = !clsLisence.KCS_Check_Lisence_Start();
				num = 2;
				break;
			case 4:
				mol_API.Khoi_Tao_API_Object();
				num = 3;
				break;
			case 5:
				kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
				num = 14;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
				{
					num = 6;
				}
				break;
			case 1:
				yJScAmsYCFjWg1xncWL.a2IMAhKXy5(this, yJScAmsYCFjWg1xncWL.RHxstY7oRb);
				num = 4;
				break;
			case 6:
				InitializeComponent();
				num = 11;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67cb5d0ea6764f43a985cc04a6fbfc1e == 0)
				{
					num = 0;
				}
				break;
			case 3:
				return;
			case 2:
				if (flag)
				{
					num = 1;
					break;
				}
				goto case 4;
			case 0:
				{
					clsLisence.Set_REG_Name(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC52671 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4385D18 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C962CD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x43870BE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d), 2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458C898 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e));
					int num2 = 14;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 == 0)
					{
						num2 = 6;
					}
					num3 = num2;
					goto IL_004f;
				}
				IL_004f:
				num = num3;
				break;
			}
		}
	}

	private void MainWindow_Loaded(object sender, RoutedEventArgs e)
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						clsLisence.KCS_API_Soft_Counter();
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 != 0)
						{
							num3 = 6;
						}
						continue;
					case 5:
						if (!flag)
						{
							num3 = 7;
							continue;
						}
						goto case 9;
					case 1:
						flag = !molFunc_File.Project_Open_Ex(kcs_common.clsSYS_VAR.SYS_File_Project);
						num3 = 5;
						continue;
					case 4:
						kcs_common.clsSYS_VAR.SYS_File_Project = molSYS_VAR.SYS_PATH_PROJECT_CONFIG;
						num3 = 3;
						continue;
					case 9:
						molSYS_VAR.SYS_General.Set_Default();
						num3 = 8;
						continue;
					case 3:
						Set_MainTitle();
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f == 0)
						{
							num3 = 13;
						}
						continue;
					case 7:
					case 8:
						kcs_common.clsSYS_TYPE.SYS_Design_Config.Load();
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						ShowData();
						num3 = 2;
						continue;
					case 6:
						return;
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
			kcs_common.clsSYS_VAR.SYS_Load_File_Status = false;
			num = 16;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
			{
				num = 15;
			}
		}
	}

	private void Border_MouseDown(object sender, MouseButtonEventArgs e)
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
						flag = GFWVSDRDgfjfEArqIQV.a2IMAhKXy5(e, GFWVSDRDgfjfEArqIQV.bqORqI4yXF) == MouseButton.Left;
						num3 = 2;
						continue;
					case 2:
						if (!flag)
						{
							break;
						}
						goto case 1;
					case 0:
						return;
					case 1:
						iKqGx7RB3sYOEUvjJ6d.a2IMAhKXy5(this, iKqGx7RB3sYOEUvjJ6d.omcRTcZRJW);
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_33c333503f094b9294e15880938ece83 == 0)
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
			num = 10;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910 == 0)
			{
				num = 5;
			}
		}
	}

	private void mnuFile_New_Click(object sender, RoutedEventArgs e)
	{
		int num = 3;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_0010:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 6:
						Set_MainTitle();
						num3 = 5;
						continue;
					case 7:
						goto end_IL_0014;
					case 1:
						goto IL_00b1;
					case 5:
						return;
					case 0:
						goto IL_00c3;
					case 4:
						ShowData();
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 == 0)
						{
							num3 = 7;
						}
						continue;
					case 2:
						molSYS_VAR.SYS_General.Set_Default();
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 == 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						_lastCalculatedMethod = null;
						num3 = 2;
						continue;
					}
					switch (num2)
					{
					case 995:
						break;
					default:
						return;
					case 14:
						kcs_common.clsSYS_VAR.SYS_File_Project = molSYS_VAR.SYS_PATH_PROJECT_CONFIG;
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 == 0)
						{
							num3 = 0;
						}
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(data_tinhtoan, null, fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
				num = 14;
				break;
				IL_00b1:
				molFunc_CSI.Clear_Data_CSI();
				num = 4;
				break;
				IL_00c3:
				ToastManager.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37CC2665 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastManager.ENUM_ToastType.Success, 26);
				num = 6;
				break;
			}
		}
	}

	private void mnuFile_Open_Click(object sender, RoutedEventArgs e)
	{
		int num = 2;
		int num4 = default;
		bool flag2 = default;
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
					return;
				case 2:
					num2 = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 == 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					break;
				}
				goto IL_005b;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_005b;
				IL_005b:
				try
				{
					bool flag = molFunc_File.Project_Open();
					int num3 = 6;
					while (true)
					{
						switch (num3)
						{
						case 1:
							return;
						case 3:
							return;
						case 10:
							return;
						default:
							switch (num4)
							{
							default:
								return;
							case 1000:
								break;
							case 20:
								Set_MainTitle();
								num3 = 12;
								continue;
							}
							goto IL_007b;
						case 11:
							ShowData_After_TinhToan();
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b != 0)
							{
								num3 = 3;
							}
							continue;
						case 4:
							Relist_ListMode();
							num3 = 8;
							continue;
						case 2:
							if (!flag2)
							{
								num3 = 10;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 == 0)
								{
									num3 = 3;
								}
								continue;
							}
							break;
						case 0:
							fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(data_tinhtoan, null, fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
							num3 = 9;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
							{
								num3 = 9;
							}
							continue;
						case 6:
							if (!flag)
							{
								num3 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a != 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 7;
						case 8:
							flag2 = molFunc_TinhToan.Tinh_Toan();
							num3 = 2;
							continue;
						case 12:
							ShowData();
							num3 = 4;
							continue;
						case 7:
							_lastCalculatedMethod = null;
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b != 0)
							{
								num3 = 7;
							}
							continue;
						case 9:
							ToastManager.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857875F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastManager.ENUM_ToastType.Success, 26);
							num4 = 20;
							goto IL_007b;
						case 5:
							break;
							IL_007b:
							num3 = num4;
							continue;
						}
						_lastCalculatedMethod = molSYS_VAR.SYS_General.K_Method_ID;
						num3 = 11;
					}
				}
				catch (Exception ex)
				{
					ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
					Exception ex2 = ex;
					int num5 = 2;
					while (true)
					{
						int num6 = num5;
						while (true)
						{
							switch (num6)
							{
							case 0:
								return;
							default:
								goto IL_02c0;
							case 1:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num6 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c != 0)
								{
									num6 = 4;
								}
								continue;
							case 2:
								break;
							}
							goto IL_02fd;
							IL_02c0:
							if (num5 == 990)
							{
								break;
							}
							goto IL_02fd;
							IL_02fd:
							ToastManager.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27214004 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), vi3obws6HIj2d4VhJ0f.a2IMAhKXy5(ex2, vi3obws6HIj2d4VhJ0f.TAvsUOe296), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastManager.ENUM_ToastType.Error, 26);
							num6 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
							{
								num6 = 1;
							}
						}
					}
				}
			}
		}
	}

	private void mnuFile_Save_Click(object sender, RoutedEventArgs e)
	{
		int num = 1;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						if (flag)
						{
							num3 = 3;
							continue;
						}
						return;
					case 0:
						return;
					case 1:
						break;
					case 3:
						ToastManager.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3CAE0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastManager.ENUM_ToastType.Success, 26);
						num3 = 2;
						continue;
					case 2:
						Set_MainTitle();
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 == 0)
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
			flag = molFunc_File.Project_Save();
			num = 5;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
			{
				num = 10;
			}
		}
	}

	private void mnuFile_SaveAs_Click(object sender, RoutedEventArgs e)
	{
		int num = 1;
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
						ToastManager.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-2002623033 ^ -1085795944 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastManager.ENUM_ToastType.Success, 26);
						num3 = 2;
						continue;
					case 0:
						if (!flag)
						{
							return;
						}
						num = 3;
						break;
					case 1:
						flag = molFunc_File.Project_Save_As();
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314 == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						Set_MainTitle();
						num = 10;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c != 0)
						{
							num = 6;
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

	[AsyncStateMachine(typeof(VB$StateMachine_9_tbImportMDB_Click))]
	[DebuggerStepThrough]
	private void tbImportMDB_Click(object sender, RoutedEventArgs e)
	{
		int num = 4;
		VB$StateMachine_9_tbImportMDB_Click stateMachine = default;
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
						case 994:
							break;
						default:
							goto end_IL_0010;
						case 13:
							goto IL_00bd;
						}
						break;
					case 5:
						goto end_IL_0010;
					case 6:
						stateMachine.$Builder.Start(ref stateMachine);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						return;
					case 3:
						stateMachine.$VB$Me = this;
						num3 = 12;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						stateMachine = new VB$StateMachine_9_tbImportMDB_Click();
						num3 = 3;
						continue;
					case 2:
						stateMachine.$VB$Local_e = e;
						num3 = 5;
						continue;
					case 1:
						{
							stateMachine.$VB$Local_sender = sender;
							num3 = 2;
							continue;
						}
						IL_00bd:
						stateMachine.$Builder = FKY3UvsCvN15EFUBbp9.a2IMAhKXy5(FKY3UvsCvN15EFUBbp9.AWssaA3vJF);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 != 0)
						{
							num3 = 6;
						}
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			stateMachine.$State = -1;
			num = 13;
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB$StateMachine_10_tbImportEtabs_Click))]
	private void tbImportEtabs_Click(object sender, RoutedEventArgs e)
	{
		int num = 2;
		VB$StateMachine_10_tbImportEtabs_Click stateMachine = default;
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
						case 994:
							break;
						case 13:
							goto IL_007d;
						default:
							goto end_IL_0010;
						}
						break;
					case 4:
						stateMachine.$VB$Local_e = e;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
						{
							num3 = 5;
						}
						continue;
					case 5:
						goto end_IL_0010;
					case 3:
						return;
					case 6:
						stateMachine.$Builder.Start(ref stateMachine);
						num3 = 3;
						continue;
					case 2:
						stateMachine = new VB$StateMachine_10_tbImportEtabs_Click();
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						stateMachine.$VB$Me = this;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						{
							stateMachine.$VB$Local_sender = sender;
							num3 = 4;
							continue;
						}
						IL_007d:
						stateMachine.$Builder = FKY3UvsCvN15EFUBbp9.a2IMAhKXy5(FKY3UvsCvN15EFUBbp9.AWssaA3vJF);
						num3 = 6;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			stateMachine.$State = -1;
			num = 13;
		}
	}

	private void SetModelImportBusy(bool isBusy)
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
					goto IL_0025;
				case 0:
					egmGO4sGe402YMJYTyt.a2IMAhKXy5(borMain, !isBusy, egmGO4sGe402YMJYTyt.kHisfsp0SE);
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 != 0)
					{
						num2 = 1;
					}
					continue;
				case 2:
					return;
				case 1:
					break;
				}
				goto IL_006d;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_006d;
				IL_006d:
				_isImportingModel = isBusy;
				num2 = 4;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void tbRun_Click(object sender, RoutedEventArgs e)
	{
		int num = 1;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 3:
						return;
					case 2:
						Run();
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						if (flag)
						{
							break;
						}
						goto case 2;
					case 1:
						flag = !Check_Input();
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 != 0)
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
			num = 2;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a7bdd8476e62492491219ccc9fb0d106 == 0)
			{
				num = 10;
			}
		}
	}

	public void Run()
	{
		int num = 1;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 9:
						_lastCalculatedMethod = molSYS_VAR.SYS_General.K_Method_ID;
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f != 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						_lastCalculatedMethod = null;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b == 0)
						{
							num3 = 13;
						}
						continue;
					case 5:
					case 7:
						break;
					case 0:
						flag = molFunc_TinhToan.Tinh_Toan();
						num3 = 8;
						continue;
					case 6:
						ShowData_After_TinhToan();
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 != 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						molFunc_File.Project_Save_Ex(molSYS_VAR.SYS_PATH_PROJECT_CONFIG);
						num3 = 3;
						continue;
					case 8:
						if (!flag)
						{
							num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b == 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 9;
					case 3:
						return;
					case 4:
						ToastService.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x18578797 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastService.ENUM_ToastType.Success, 26, 4);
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
			ToastService.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC6F30 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastService.ENUM_ToastType.Error, 26, 4);
			num = 16;
		}
	}

	private void butMinimize_Click(object sender, RoutedEventArgs e)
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
					aGIgADsE5qKL6sk4hYH.a2IMAhKXy5(this, WindowState.Minimized, aGIgADsE5qKL6sk4hYH.gy9sg1Y7dk);
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 != 0)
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

	private void butClose_Click(object sender, RoutedEventArgs e)
	{
		int num = 2;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 1:
					yJScAmsYCFjWg1xncWL.a2IMAhKXy5(this, yJScAmsYCFjWg1xncWL.RHxstY7oRb);
					num2 = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 == 0)
					{
						num2 = 0;
					}
					continue;
				case 2:
					molFunc_File.Project_Save_Ex(molSYS_VAR.SYS_PATH_PROJECT_CONFIG);
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 != 0)
					{
						num2 = 4;
					}
					continue;
				case 0:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void mnuHELP_HTU_Click(object sender, RoutedEventArgs e)
	{
		int num = 1;
		string sYS_File_HTU = default;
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
					if (num == 990)
					{
						goto end_IL_0014;
					}
					goto case 0;
				case 2:
					return;
				case 0:
					try
					{
						ay4eUasmkPLcauCjrmg.a2IMAhKXy5(sYS_File_HTU, ay4eUasmkPLcauCjrmg.UuMs813Ott);
						int num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 == 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 != 988)
							{
								return;
							}
							num3 = num4;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num5 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 == 0)
						{
							num5 = 0;
						}
						while (true)
						{
							switch (num5)
							{
							case 2:
								return;
							default:
								if (num6 != 990)
								{
									return;
								}
								num5 = num6;
								break;
							case 1:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num5 = 2;
								break;
							case 0:
								ToastManager.Show(this, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB035D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), ToastManager.ENUM_ToastType.Error);
								num5 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 != 0)
								{
									num5 = 8;
								}
								break;
							}
						}
					}
				case 1:
					sYS_File_HTU = molSYS_VAR.SYS_File_HTU;
					num2 = 6;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae == 0)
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

	private void mnuHELP_About_Click(object sender, RoutedEventArgs e)
	{
		int num = 1;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					return;
				case 1:
					clsLogin_Lisence.SYS_Login_Info_Lisence.Load();
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
					kcs_common_wpf.clsFunc.WPF_Show_About_Dialog(clsLogin_Lisence.SYS_Login_Info_Lisence.Get_LisenceInfo(), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C980E58 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), new List<string> { oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B40CFD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865) });
					num2 = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 != 0)
					{
						num2 = 2;
					}
					continue;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void butSet_Agr_Click(object sender, RoutedEventArgs e)
	{
		int num = 3;
		bool? flag2 = default;
		bool b_isRealValue = default;
		vSet_Agr vSet_Agr2 = default;
		bool valueOrDefault = default;
		bool a_isDefault = default;
		vSet_Agr vSet_Agr3 = default;
		bool? flag3 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					bool? flag;
					switch (num3)
					{
					default:
						if (num2 != 31)
						{
							if (num2 == 1012)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						flag2 = null;
						num3 = 25;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
						{
							num3 = 16;
						}
						continue;
					case 22:
						return;
					case 6:
					case 20:
						b_isRealValue = molSYS_VAR.SYS_General.L_TuyChonGiaToc.B_isRealValue;
						num3 = 19;
						continue;
					case 7:
					case 17:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(vSet_Agr2.radGiaTriQuyDoi, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 12;
						continue;
					case 8:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(vSet_Agr2.radRealValue, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c != 0)
						{
							num3 = 0;
						}
						continue;
					case 21:
						if (valueOrDefault)
						{
							return;
						}
						num3 = 10;
						continue;
					case 4:
					case 12:
						QoxakNR3owuiEGjKeyf.a2IMAhKXy5(vSet_Agr2.txtValue, MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.SYS_General.L_TuyChonGiaToc.C_Value, MO5HVKMERKeUG4WwCdm.KAmMgMqNcw), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
						num3 = 14;
						continue;
					case 5:
						return;
					case 18:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(vSet_Agr2.radUserValue, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 20;
						continue;
					case 23:
						if (a_isDefault)
						{
							num3 = 15;
							continue;
						}
						goto case 18;
					case 2:
						vSet_Agr2 = vSet_Agr3;
						num3 = 13;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 == 0)
						{
							num3 = 19;
						}
						continue;
					case 9:
						Relist_Parameter();
						num3 = 5;
						continue;
					case 19:
						if (!b_isRealValue)
						{
							num3 = 7;
							continue;
						}
						goto case 8;
					case 3:
						vSet_Agr3 = new vSet_Agr();
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
						{
							num3 = 13;
						}
						continue;
					case 10:
					case 24:
						ibOnbTscEk3dqJSIrJg.a2IMAhKXy5(butSet_Agr, molSYS_VAR.SYS_General.L_TuyChonGiaToc.Return_Text(), ibOnbTscEk3dqJSIrJg.IQ9s1pZWVx);
						num3 = 9;
						continue;
					case 1:
						if (flag3.HasValue)
						{
							flag = flag3 != true;
							break;
						}
						goto end_IL_0010;
					case 0:
						flag3 = CefRZwFQQWxfgKODKXS.a2IMAhKXy5(vSet_Agr3, CefRZwFQQWxfgKODKXS.gTJFz76Tsl);
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e == 0)
						{
							num3 = 0;
						}
						continue;
					case 14:
						vSet_Agr2 = null;
						num3 = 28;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						valueOrDefault = flag3 == true;
						num3 = 15;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 != 0)
						{
							num3 = 21;
						}
						continue;
					case 15:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(vSet_Agr2.radDefault, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 31;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
						{
							num3 = 6;
						}
						continue;
					case 16:
						flag = flag2;
						break;
					case 13:
						a_isDefault = molSYS_VAR.SYS_General.L_TuyChonGiaToc.A_isDefault;
						num3 = 23;
						continue;
					}
					flag3 = flag;
					num3 = 11;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 == 0)
					{
						num3 = 12;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 31;
		}
	}

	private void butInfo_GiaToc(object sender, RoutedEventArgs e)
	{
		int num = 1;
		int num4 = default;
		int num6 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 0:
					try
					{
						ay4eUasmkPLcauCjrmg.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406EB46 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), ay4eUasmkPLcauCjrmg.UuMs813Ott);
						int num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 == 988)
							{
								num3 = num4;
								continue;
							}
							return;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num5 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
						{
							num5 = 1;
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 989)
								{
									num5 = num6;
									break;
								}
								return;
							case 1:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num5 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 == 0)
								{
									num5 = 0;
								}
								break;
							case 0:
								return;
							}
						}
					}
				case 1:
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02 == 0)
					{
						num2 = 2;
					}
					continue;
				case 2:
					return;
				}
				break;
			}
		}
		while (num == 990);
	}

	private void chkDeu_Dan_Theo_Mat_Dung_CheckedChanged(object sender, RoutedEventArgs e)
	{
		int num = 1;
		bool sYS_Load_File_Status = default;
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
							goto case 2;
						}
						Relist_Parameter();
						num = 4;
						break;
					case 3:
						return;
					case 2:
						molSYS_VAR.SYS_General.H_Deudantheomatdung = NgH9PXRQkxdjqw663SU.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Dung, NgH9PXRQkxdjqw663SU.dD1Rz4GvXq).Value;
						num = 11;
						break;
					case 4:
						return;
					case 1:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4c649538d6744a898af83b379297d154 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (sYS_Load_File_Status)
						{
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 2;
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

	private void chkDeu_Dan_Theo_Mat_Bang_CheckedChanged(object sender, RoutedEventArgs e)
	{
		int num = 4;
		bool sYS_Load_File_Status = default;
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
						if (num2 == 12)
						{
							if (sYS_Load_File_Status)
							{
								return;
							}
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239 == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto IL_003f;
					case 5:
						Relist_Parameter();
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						return;
					case 4:
						goto end_IL_0010;
					case 0:
					case 3:
						break;
					case 1:
						return;
					}
					goto IL_00e2;
					IL_003f:
					if (num2 == 993)
					{
						break;
					}
					goto IL_00e2;
					IL_00e2:
					molSYS_VAR.SYS_General.I_Deudantheomatbang = NgH9PXRQkxdjqw663SU.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Bang, NgH9PXRQkxdjqw663SU.dD1Rz4GvXq) == true;
					num3 = 5;
				}
				continue;
				end_IL_0010:
				break;
			}
			sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
			num = 12;
		}
	}

	private void cboTinhThanhPho_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = 5;
		int num5 = default;
		int num8 = default;
		bool sYS_Load_File_Status = default;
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
						goto end_IL_0010;
					case 4:
						return;
					case 0:
						return;
					case 2:
					case 3:
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						try
						{
							kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID = molFile_QC02.Return_TinhThanh_ID_by_Label(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboTinhThanhPho, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM));
							int num4 = 3;
							while (true)
							{
								int num6;
								switch (num4)
								{
								case 1:
									return;
								default:
									if (num5 != 11)
									{
										if (num5 != 991)
										{
											return;
										}
										goto IL_0112;
									}
									kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboQuanHuyen, molFile_QC02.Return_List_Quan_Huyen(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID), molFile_QC02.Return_TinhThanh_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID));
									num6 = 2;
									goto IL_010e;
								case 2:
									kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID = kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID;
									num4 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
									{
										num4 = 4;
									}
									break;
								case 3:
									kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID = kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID;
									num6 = 11;
									goto IL_010e;
								case 0:
									{
										QoxakNR3owuiEGjKeyf.a2IMAhKXy5(txt_loaipho, xak9MowRHD75kFysc8E.a2IMAhKXy5((int)molFile_QC02.Return_LoaiPho_by_TinhThanh_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID), xak9MowRHD75kFysc8E.cwywsn5Tfk), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
										num4 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f != 0)
										{
											num4 = 11;
										}
										break;
									}
									IL_010e:
									num5 = num6;
									goto IL_0112;
									IL_0112:
									num4 = num5;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
							Exception ex2 = ex;
							int num7 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
							{
								num7 = 0;
							}
							while (true)
							{
								switch (num7)
								{
								case 1:
									return;
								default:
									if (num8 == 989)
									{
										num7 = num8;
										continue;
									}
									break;
								case 0:
									break;
								}
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num7 = 7;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 == 0)
								{
									num7 = 1;
								}
							}
						}
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						if (!sYS_Load_File_Status)
						{
							num3 = 2;
							continue;
						}
						return;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
			num = 12;
		}
	}

	private void cboQuanHuyen_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = 1;
		int quanHuyen_ID = default;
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
						if (num2 == 9)
						{
							return;
						}
						goto end_IL_0014;
					case 2:
						break;
					case 1:
						quanHuyen_ID = molFile_QC02.Return_QuanHuyen_ID_by_Label_TinhThanh(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboQuanHuyen, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM), ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboTinhThanhPho, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM));
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.QuanHuyen_ID = quanHuyen_ID;
						num3 = 2;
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
			while (num2 == 990);
			Relist_Parameter();
			num = 9;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
			{
				num = 7;
			}
		}
	}

	private void cboLoaiNenDat_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						if (!flag)
						{
							num3 = 6;
							continue;
						}
						return;
					case 5:
						molFunc.Return_Tham_So_Bieu_Dien_Pho(kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_ID_by_Text(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboLoaiNenDat, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM)));
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
					case 6:
						molSYS_VAR.SYS_General.C_LoaiNenDat_ID = kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_ID_by_Text(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboLoaiNenDat, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM));
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
						{
							num3 = 11;
						}
						continue;
					case 1:
						Relist_Parameter();
						num3 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						return;
					case 0:
						return;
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
			flag = mBcTyls9Q5Ted6LG2qa.a2IMAhKXy5(cboLoaiNenDat, mBcTyls9Q5Ted6LG2qa.PTtsuFwhDR) < 0;
			num = 13;
		}
	}

	private void butInfo_LoaiPho(object sender, RoutedEventArgs e)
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
					Helper_Func.Process_GoLink(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-794673654) ^ 0x1696DC5B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3));
					num2 = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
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

	private void butInfo_NenDat(object sender, RoutedEventArgs e)
	{
		int num = 2;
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
					if (num == 990)
					{
						break;
					}
					goto case 2;
				case 0:
					return;
				case 2:
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d != 0)
					{
						num2 = 1;
					}
					continue;
				case 1:
					try
					{
						ay4eUasmkPLcauCjrmg.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B6BBB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74), ay4eUasmkPLcauCjrmg.UuMs813Ott);
						int num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314 == 0)
						{
							num3 = 1;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 != 988)
							{
								return;
							}
							num3 = num4;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num5 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8 != 0)
						{
							num5 = 1;
						}
						while (true)
						{
							switch (num5)
							{
							case 0:
								return;
							default:
								if (num6 != 989)
								{
									return;
								}
								num5 = num6;
								break;
							case 1:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num5 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
								{
									num5 = 7;
								}
								break;
							}
						}
					}
				}
				break;
			}
		}
	}

	private void cboGamma_SelectionChanged(object sender, SelectionChangedEventArgs e)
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
						if (num2 == 13)
						{
							return;
						}
						goto end_IL_0014;
					case 1:
						break;
					case 4:
						return;
					case 3:
						flag = mBcTyls9Q5Ted6LG2qa.a2IMAhKXy5(cboGamma, mBcTyls9Q5Ted6LG2qa.PTtsuFwhDR) < 0;
						num3 = 2;
						continue;
					case 0:
					case 5:
						molSYS_VAR.SYS_General.D_Gamma_ID = clsSYS_TYPE.Return_GAMMA_ID_by_Text(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboGamma, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM));
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6 != 0)
						{
							num3 = 6;
						}
						continue;
					case 6:
						QoxakNR3owuiEGjKeyf.a2IMAhKXy5(txt_gamma, MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.SYS_General.Gamma(), MO5HVKMERKeUG4WwCdm.KAmMgMqNcw), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
						{
							num3 = 6;
						}
						continue;
					case 2:
						if (flag)
						{
							return;
						}
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 == 0)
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
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			Relist_Parameter();
			num = 11;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
			{
				num = 13;
			}
		}
	}

	private void butInfo_Gamma(object sender, RoutedEventArgs e)
	{
		int num = 1;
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
					goto IL_0025;
				case 0:
					try
					{
						ay4eUasmkPLcauCjrmg.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B969A2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572), ay4eUasmkPLcauCjrmg.UuMs813Ott);
						int num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c != 0)
						{
							num3 = 4;
						}
						while (true)
						{
							switch (num3)
							{
							case 0:
								return;
							}
							if (num4 == 988)
							{
								num3 = num4;
								continue;
							}
							return;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num5 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e516bbfb2f25495cb6d36a86f09c66f7 != 0)
						{
							num5 = 0;
						}
						while (true)
						{
							switch (num5)
							{
							default:
								if (num6 == 989)
								{
									num5 = num6;
									break;
								}
								return;
							case 0:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num5 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d == 0)
								{
									num5 = 3;
								}
								break;
							case 1:
								return;
							}
						}
					}
				case 1:
					break;
				case 2:
					return;
				}
				goto IL_015e;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_015e;
				IL_015e:
				num2 = 3;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void cboCapDeo_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = 14;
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
					switch (num3)
					{
					default:
						if (num2 != 28)
						{
							if (num2 == 1009)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Bang, false, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 6;
						continue;
					case 4:
					case 19:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(lblDacDiemKetCau, true, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 16;
						continue;
					case 11:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(lblKw, false, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 17;
						continue;
					case 8:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(lblDacDiemKetCau, false, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 20;
						continue;
					case 10:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Dung, false, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num = 28;
						break;
					case 3:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Bang, true, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 21;
						continue;
					case 16:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(cboDacDiemKetCau, true, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 7;
						continue;
					case 2:
					case 18:
						molSYS_VAR.SYS_General.E_CapDeo_ID = clsSYS_TYPE.Return_CAPDODEO_ID_by_Text(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboCapDeo, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM));
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(lblKw, true, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 == 0)
						{
							num3 = 11;
						}
						continue;
					case 9:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Dung, true, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num = 3;
						break;
					case 5:
						return;
					case 6:
						return;
					case 21:
						return;
					case 0:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(txtKw, true, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 9;
						continue;
					case 20:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(cboDacDiemKetCau, false, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec != 0)
						{
							num3 = 11;
						}
						continue;
					case 14:
						flag = mBcTyls9Q5Ted6LG2qa.a2IMAhKXy5(cboCapDeo, mBcTyls9Q5Ted6LG2qa.PTtsuFwhDR) < 0;
						num3 = 13;
						continue;
					case 15:
						if (!flag2)
						{
							num3 = 4;
							continue;
						}
						goto case 8;
					case 1:
						Relist_Parameter();
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
						{
							num3 = 12;
						}
						continue;
					case 12:
						flag2 = molSYS_VAR.SYS_General.E_CapDeo_ID == clsSYS_TYPE.ENUM_CAPDODEO.DCL;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff != 0)
						{
							num3 = 15;
						}
						continue;
					case 17:
						egmGO4sGe402YMJYTyt.a2IMAhKXy5(txtKw, false, egmGO4sGe402YMJYTyt.kHisfsp0SE);
						num3 = 26;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8 != 0)
						{
							num3 = 10;
						}
						continue;
					case 13:
						if (flag)
						{
							return;
						}
						num3 = 18;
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

	private void cboDacDiemKetCau_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = 10;
		bool flag = default;
		bool flag2 = default;
		bool sYS_Load_File_Status = default;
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
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						if (!flag)
						{
							num3 = 17;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 0;
					case 6:
						if (flag2)
						{
							num3 = 11;
							continue;
						}
						break;
					case 1:
						goto end_IL_0010;
					case 11:
						return;
					case 7:
						flag2 = mBcTyls9Q5Ted6LG2qa.a2IMAhKXy5(cboDacDiemKetCau, mBcTyls9Q5Ted6LG2qa.PTtsuFwhDR) < 0;
						num3 = 6;
						continue;
					case 3:
						return;
					case 9:
						if (sYS_Load_File_Status)
						{
							num3 = 3;
							continue;
						}
						goto case 7;
					case 2:
					case 4:
						Relist_Parameter();
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 == 0)
						{
							num3 = 8;
						}
						continue;
					case 8:
						return;
					case 0:
						QoxakNR3owuiEGjKeyf.a2IMAhKXy5(txtKw, xak9MowRHD75kFysc8E.a2IMAhKXy5(1, xak9MowRHD75kFysc8E.cwywsn5Tfk), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b != 0)
						{
							num3 = 10;
						}
						continue;
					case 10:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 18;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f != 0)
						{
							num3 = 9;
						}
						continue;
					case 5:
						break;
					}
					molSYS_VAR.SYS_General.F_DacDiemKetCau_ID = kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_ID_by_Text(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(WtOXGcsKpGFtigPZAEy.a2IMAhKXy5(cboDacDiemKetCau, WtOXGcsKpGFtigPZAEy.v3SsNMeChQ), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM));
					num3 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a != 0)
					{
						num3 = 13;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = molSYS_VAR.SYS_General.F_DacDiemKetCau_ID == kcs_common.clsSYS_TYPE.ENUM_DacDiemKetCau.HE_KHUNG;
			num = 18;
		}
	}

	private void txtKw_TextChanged(object sender, TextChangedEventArgs e)
	{
		int num = 3;
		int num6 = default;
		double g_Kw = default;
		int num8 = default;
		bool sYS_Load_File_Status = default;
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
						goto end_IL_0010;
					case 1:
						return;
					case 4:
						return;
					case 0:
					case 5:
						num3 = 2;
						continue;
					case 2:
						try
						{
							TextBox textBox = txtKw;
							int num4 = 3;
							while (true)
							{
								switch (num4)
								{
								case 0:
									return;
								default:
									if (num6 != 11)
									{
										if (num6 == 991)
										{
											goto IL_00de;
										}
										goto case 3;
									}
									Relist_Parameter();
									num4 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67cb5d0ea6764f43a985cc04a6fbfc1e != 0)
									{
										num4 = 8;
									}
									break;
								case 3:
									g_Kw = uAxx9RsZAs9yZqloxxP.a2IMAhKXy5(ybXirmRy5d89PoR24U9.a2IMAhKXy5(textBox, ybXirmRy5d89PoR24U9.E74R7YU84Q), uAxx9RsZAs9yZqloxxP.Dj0sL0qK3Q);
									num4 = 2;
									break;
								case 1:
									textBox = null;
									num4 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f == 0)
									{
										num4 = 9;
									}
									break;
								case 2:
									{
										molSYS_VAR.SYS_General.G_Kw = g_Kw;
										int num5 = 3;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 == 0)
										{
											num5 = 11;
										}
										num6 = num5;
										goto IL_00de;
									}
									IL_00de:
									num4 = num6;
									break;
								}
							}
						}
						catch (Exception ex)
						{
							ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
							Exception ex2 = ex;
							int num7 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 == 0)
							{
								num7 = 7;
							}
							while (true)
							{
								switch (num7)
								{
								case 0:
									return;
								default:
									if (num8 == 989)
									{
										num7 = num8;
										continue;
									}
									break;
								case 1:
									break;
								}
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num7 = 5;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 != 0)
								{
									num7 = 0;
								}
							}
						}
					}
					switch (num2)
					{
					case 993:
						break;
					default:
						return;
					case 12:
						if (!sYS_Load_File_Status)
						{
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						return;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
			num = 12;
		}
	}

	private void radMETHOD_Gia_Tri_Pho_CheckedChanged(object sender, RoutedEventArgs e)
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
					molSYS_VAR.SYS_General.K_Method_ID = clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 != 0)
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

	private void radMETHOD_Tinh_Luc_CheckedChanged(object sender, RoutedEventArgs e)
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
				molSYS_VAR.SYS_General.K_Method_ID = clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG;
				num2 = 5;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 == 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void radMETHOD_Phan_Tich_Pho_CheckedChanged(object sender, RoutedEventArgs e)
	{
		int num = 10;
		bool valueOrDefault = default;
		bool? flag2 = default;
		bool? flag3 = default;
		while (true)
		{
			int num2 = num;
			bool? flag;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 18)
						{
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 11;
						}
						valueOrDefault = flag2 == true;
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 != 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						return;
					case 8:
						return;
					case 11:
						if (!valueOrDefault)
						{
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 != 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 7;
					case 3:
					case 5:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Hidden, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e != 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
						flag = flag3;
						break;
					case 10:
						molSYS_VAR.SYS_General.K_Method_ID = clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG;
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						if (flag2.HasValue)
						{
							num3 = 2;
							continue;
						}
						goto case 6;
					case 7:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Visible, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 18;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						flag2 = NgH9PXRQkxdjqw663SU.a2IMAhKXy5(radMETHOD_Phan_Tich_Pho, NgH9PXRQkxdjqw663SU.dD1Rz4GvXq);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						flag3 = null;
						num3 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						flag = flag2 == true;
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
			flag2 = flag;
			num = 18;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
			{
				num = 16;
			}
		}
	}

	private void tbExportExcel_Click(object sender, RoutedEventArgs e)
	{
		int num = 13;
		molFunc_File.ExportResult exportResult = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag2 = default;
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
						if (num2 != 28)
						{
							if (num2 == 1009)
							{
								goto end_IL_0014;
							}
							goto case 16;
						}
						return;
					case 3:
					case 11:
						_lastCalculatedMethod = null;
						num3 = 4;
						continue;
					case 18:
						exportResult = molFunc_File.Export_to_File();
						num3 = 16;
						continue;
					case 6:
					case 9:
						_lastCalculatedMethod = molSYS_VAR.SYS_General.K_Method_ID;
						num3 = 8;
						continue;
					case 0:
						return;
					case 14:
						ToastService.Show(this, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0DA4D9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c), ToastService.ENUM_ToastType.Error, 26, 4);
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b54b739adae4174a8cf6b2b83a2955c == 0)
						{
							num3 = 7;
						}
						continue;
					case 13:
						flag3 = !Check_Input();
						num3 = 12;
						continue;
					case 4:
						flag4 = !molFunc_TinhToan.Tinh_Toan();
						num3 = 20;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556 == 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						ShowData_After_TinhToan();
						num3 = 18;
						continue;
					case 12:
						if (flag3)
						{
							return;
						}
						num3 = 3;
						continue;
					case 7:
						return;
					case 20:
						if (!flag4)
						{
							num = 9;
							break;
						}
						goto case 2;
					case 17:
						ToastService.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B6AD5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastService.ENUM_ToastType.Success, 26, 4);
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b54b739adae4174a8cf6b2b83a2955c == 0)
						{
							num3 = 19;
						}
						continue;
					case 19:
						return;
					case 21:
						return;
					case 5:
						if (flag2)
						{
							num = 17;
							break;
						}
						goto case 10;
					case 15:
						if (!flag)
						{
							num = 28;
							break;
						}
						goto case 1;
					case 2:
						fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(data_tinhtoan, null, fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
						num3 = 27;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1b383844e0d14de78f5fdc9953ffb536 == 0)
						{
							num3 = 14;
						}
						continue;
					case 1:
						ToastService.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B411AF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastService.ENUM_ToastType.Error, 26, 4);
						num3 = 21;
						continue;
					case 16:
						flag2 = exportResult == molFunc_File.ExportResult.Success;
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 != 0)
						{
							num3 = 5;
						}
						continue;
					case 10:
						flag = exportResult == molFunc_File.ExportResult.Failed;
						num3 = 15;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b != 0)
						{
							num3 = 13;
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

	private void tbCopy_Click(object sender, RoutedEventArgs e)
	{
		int num = 1;
		bool flag2 = default;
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
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						if (flag2)
						{
							num3 = 14;
							continue;
						}
						goto case 5;
					case 10:
						if (_lastCalculatedMethod.HasValue)
						{
							num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 != 0)
							{
								num3 = 19;
							}
							continue;
						}
						goto case 0;
					case 8:
						return;
					case 6:
						ToastService.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA6821 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastService.ENUM_ToastType.Success, 26, 4);
						num3 = 8;
						continue;
					case 9:
						return;
					case 5:
						flag = molFunc.Copy_Value();
						num3 = 12;
						continue;
					case 13:
						return;
					case 2:
					case 4:
						ToastService.Show(this, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C4950B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910), qniV3rs4hOUE6ZXXMET.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.a2IMAhKXy5(z0YvZssk3KHEqT8BeZw.MRDs04TL8x), qniV3rs4hOUE6ZXXMET.v5rsPgWAZh), XCx3NZM3KfruNCufhWY.WN8MHSm39V), ToastService.ENUM_ToastType.Error, 26, 4);
						num = 13;
						break;
					case 11:
						if (tch6ias31XIag0tKjby.a2IMAhKXy5(ux01EGs258hDyB4OyLw.a2IMAhKXy5(data_tinhtoan, ux01EGs258hDyB4OyLw.DTNsdgQ3SO), tch6ias31XIag0tKjby.OfqsHwrkmB) == 0)
						{
							num3 = 3;
							continue;
						}
						goto case 10;
					case 7:
						if (_lastCalculatedMethod.Value == molSYS_VAR.SYS_General.K_Method_ID)
						{
							num3 = 15;
							continue;
						}
						goto case 0;
					case 12:
						if (!flag)
						{
							num3 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 6;
					case 1:
						if (woEDtQsXid25pRNBUJ0.a2IMAhKXy5(data_tinhtoan, woEDtQsXid25pRNBUJ0.LhxsjcDdqO) == null)
						{
							num3 = 15;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 11;
					case 15:
						num4 = ((!molFunc.Has_Copy_Data()) ? 1 : 0);
						goto IL_02cf;
					case 14:
						ToastService.Show(this, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3219C27 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556), ToastService.ENUM_ToastType.Error, 26, 4);
						num3 = 9;
						continue;
					case 0:
					case 3:
						{
							num4 = 1;
							goto IL_02cf;
						}
						IL_02cf:
						flag2 = (byte)num4 != 0;
						num = 22;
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

	private void tbExportKSM_Click(object sender, RoutedEventArgs e)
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
					mol_API.Gui_Du_Lieu_Sang_KSM();
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
					{
						num2 = 3;
					}
					break;
				case 2:
					return;
				case 0:
					ToastService.Show(this, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C44F49 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272));
					num2 = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 != 0)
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

	private void cboMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		int num = 3;
		bool sYS_Load_File_Status = default;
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
							goto case 2;
						}
						break;
					case 1:
						return;
					case 4:
						return;
					case 3:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						if (sYS_Load_File_Status)
						{
							return;
						}
						goto end_IL_0010;
					case 0:
						break;
					}
					ShowData_After_TinhToan();
					num3 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e == 0)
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
			num = 11;
		}
	}

	public void ShowData()
	{
		int num = 1;
		int num5 = default;
		bool sYS_Load_File_Status = default;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						return;
					case 2:
						try
						{
							ShowData_Core();
							int num4 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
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
						finally
						{
							kcs_common.clsSYS_VAR.SYS_Load_File_Status = sYS_Load_File_Status;
							int num6 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
							{
								num6 = 0;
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
						break;
					case 1:
						sYS_Load_File_Status = kcs_common.clsSYS_VAR.SYS_Load_File_Status;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 == 0)
						{
							num3 = 5;
						}
						continue;
					case 0:
						kcs_common.clsSYS_VAR.SYS_Load_File_Status = true;
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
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
			Relist_Parameter();
			num = 10;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 != 0)
			{
				num = 6;
			}
		}
	}

	private void ShowData_Core()
	{
		int num = 22;
		List<string> list3 = default;
		List<string> list = default;
		clsSYS_TYPE.ENUM_PHUONGPHAPTINH k_Method_ID = default;
		List<string> list4 = default;
		List<string> list2 = default;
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
						if (num2 != 54)
						{
							if (num2 == 1035)
							{
								goto end_IL_0014;
							}
							goto IL_07e9;
						}
						return;
					case 33:
						list3.Add(clsSYS_TYPE.Return_GAMMA_Text_by_ID(clsSYS_TYPE.ENUM_CAPHAUQUACONGTRINH.C3_a));
						num3 = 46;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc == 0)
						{
							num3 = 32;
						}
						continue;
					case 40:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Visible, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 12;
						continue;
					case 1:
						list.Add(kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_B));
						num3 = 31;
						continue;
					case 3:
						ibOnbTscEk3dqJSIrJg.a2IMAhKXy5(butSet_Agr, molSYS_VAR.SYS_General.L_TuyChonGiaToc.Return_Text(), ibOnbTscEk3dqJSIrJg.IQ9s1pZWVx);
						num3 = 28;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
						{
							num3 = 38;
						}
						continue;
					case 47:
						k_Method_ID = molSYS_VAR.SYS_General.K_Method_ID;
						num3 = 13;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
						{
							num3 = 14;
						}
						continue;
					case 11:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Bang, molSYS_VAR.SYS_General.I_Deudantheomatbang, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67cb5d0ea6764f43a985cc04a6fbfc1e == 0)
						{
							num3 = 47;
						}
						continue;
					case 39:
						return;
					case 14:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Hidden, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 39;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec != 0)
						{
							num3 = 52;
						}
						continue;
					case 19:
						QoxakNR3owuiEGjKeyf.a2IMAhKXy5(txt_gamma, MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.SYS_General.Gamma(), MO5HVKMERKeUG4WwCdm.KAmMgMqNcw), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
						num3 = 42;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
						{
							num3 = 41;
						}
						continue;
					case 0:
						list4.Add(kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_DacDiemKetCau.HE_CON_LAC_NGUOC));
						num3 = 5;
						continue;
					case 32:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Hidden, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 35;
						continue;
					case 8:
						list4.Add(kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_DacDiemKetCau.HE_TUONG_KHONG_GHEP));
						num3 = 49;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 == 0)
						{
							num3 = 28;
						}
						continue;
					case 10:
						list3 = new List<string>();
						num = 23;
						break;
					case 28:
						list4.Add(kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_DacDiemKetCau.HE_DE_XOAN));
						num3 = 43;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 != 0)
						{
							num3 = 0;
						}
						continue;
					case 43:
						list2.Add(clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(clsSYS_TYPE.ENUM_CAPDODEO.DCL));
						num3 = 24;
						continue;
					case 7:
						molFile_QC02.File_Load_New_QC022022();
						num3 = 50;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 == 0)
						{
							num3 = 20;
						}
						continue;
					case 22:
						molFile_QC02.Define_Data_Table_QC02();
						num = 21;
						break;
					case 42:
						list2.Add(clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(clsSYS_TYPE.ENUM_CAPDODEO.DCM));
						num3 = 29;
						continue;
					case 29:
						list2.Add(clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(clsSYS_TYPE.ENUM_CAPDODEO.DCH));
						num3 = 43;
						continue;
					case 36:
						kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboQuanHuyen, molFile_QC02.Return_List_Quan_Huyen(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID), molFile_QC02.Return_QuanHuyen_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.QuanHuyen_ID));
						num3 = 10;
						continue;
					case 17:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Dung, molSYS_VAR.SYS_General.H_Deudantheomatdung, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 45;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
						{
							num3 = 11;
						}
						continue;
					case 44:
						kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboGamma, list3, clsSYS_TYPE.Return_GAMMA_Text_by_ID(molSYS_VAR.SYS_General.D_Gamma_ID));
						num3 = 19;
						continue;
					case 46:
						list3.Add(clsSYS_TYPE.Return_GAMMA_Text_by_ID(clsSYS_TYPE.ENUM_CAPHAUQUACONGTRINH.C3_b));
						num3 = 44;
						continue;
					case 41:
						list = new List<string>();
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
						{
							num3 = 8;
						}
						continue;
					case 45:
						list3.Add(clsSYS_TYPE.Return_GAMMA_Text_by_ID(clsSYS_TYPE.ENUM_CAPHAUQUACONGTRINH.C2));
						num3 = 38;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02 != 0)
						{
							num3 = 33;
						}
						continue;
					case 13:
						switch (k_Method_ID)
						{
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG:
							goto IL_04f8;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO:
							goto IL_05d5;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG:
							goto IL_07e9;
						}
						num = 54;
						break;
					case 37:
						goto IL_04f8;
					case 35:
						return;
					case 12:
						return;
					case 30:
						return;
					case 4:
						list.Add(kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_E));
						num3 = 34;
						continue;
					case 25:
						list4 = new List<string>();
						num3 = 18;
						continue;
					case 5:
						kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboDacDiemKetCau, list4, kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(molSYS_VAR.SYS_General.F_DacDiemKetCau_ID));
						num3 = 3;
						continue;
					case 27:
						list.Add(kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_D));
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c != 0)
						{
							num3 = 16;
						}
						continue;
					case 23:
						list3.Add(clsSYS_TYPE.Return_GAMMA_Text_by_ID(clsSYS_TYPE.ENUM_CAPHAUQUACONGTRINH.C1));
						num = 45;
						break;
					case 26:
						goto IL_05d5;
					case 38:
						QoxakNR3owuiEGjKeyf.a2IMAhKXy5(txtKw, yl4doGsDO88pb0e3BK4.a2IMAhKXy5(ref molSYS_VAR.SYS_General.G_Kw, yl4doGsDO88pb0e3BK4.Nr2sqK4mJx), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 == 0)
						{
							num3 = 21;
						}
						continue;
					case 18:
						list4.Add(kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_DacDiemKetCau.HE_KHUNG));
						num3 = 6;
						continue;
					case 21:
						molFile_QC02.CheckData();
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f == 0)
						{
							num3 = 24;
						}
						continue;
					case 34:
						kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboLoaiNenDat, list, kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(molSYS_VAR.SYS_General.C_LoaiNenDat_ID));
						num3 = 38;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 != 0)
						{
							num3 = 16;
						}
						continue;
					case 6:
						list4.Add(kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_DacDiemKetCau.HE_TUONG_GHEP));
						num3 = 8;
						continue;
					case 15:
						QoxakNR3owuiEGjKeyf.a2IMAhKXy5(txt_loaipho, xak9MowRHD75kFysc8E.a2IMAhKXy5((int)molFile_QC02.Return_LoaiPho_by_TinhThanh_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID), xak9MowRHD75kFysc8E.cwywsn5Tfk), QoxakNR3owuiEGjKeyf.PmdRHYaA8x);
						num = 36;
						break;
					case 16:
						list2 = new List<string>();
						num3 = 42;
						continue;
					case 20:
						kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboTinhThanhPho, molFile_QC02.Return_List_Tinh_Thanh(), molFile_QC02.Return_TinhThanh_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID));
						num3 = 15;
						continue;
					case 9:
						list.Add(kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_A));
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 == 0)
						{
							num3 = 39;
						}
						continue;
					case 24:
						kcs_common_wpf.clsFunc.WPF_Relist_Array_to_Combo(cboCapDeo, list2, clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(molSYS_VAR.SYS_General.E_CapDeo_ID));
						num3 = 25;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
						{
							num3 = 13;
						}
						continue;
					case 31:
						list.Add(kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_C));
						num3 = 27;
						continue;
					case 2:
						goto IL_07e9;
						IL_05d5:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(radMETHOD_Gia_Tri_Pho, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 == 0)
						{
							num3 = 14;
						}
						continue;
						IL_04f8:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(radMETHOD_Tinh_Luc, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 29;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 != 0)
						{
							num3 = 32;
						}
						continue;
						IL_07e9:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(radMETHOD_Phan_Tich_Pho, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 54;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
						{
							num3 = 40;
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

	public void ShowData_After_TinhToan()
	{
		int num = 37;
		checked
		{
			DataRow dataRow = default;
			clsSYS_TYPE.ENUM_PHUONGPHAPTINH k_Method_ID = default;
			kcs_common.clsSYS_TYPE.cSTR_Story_byMass cSTR_Story_byMass = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass> list2 = default;
			int num5 = default;
			int num7 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass> list = default;
			int num8 = default;
			DataTable dataTable = default;
			DataTable dataTable3 = default;
			DataTable dataTable2 = default;
			DataTable dataTable4 = default;
			DataTable dataTable5 = default;
			DataRow dataRow2 = default;
			int num4 = default;
			DataRow dataRow3 = default;
			kcs_common.clsSYS_TYPE.cSTR_Story_byMass cSTR_Story_byMass2 = default;
			bool flag2 = default;
			bool flag = default;
			DataTable dataTable6 = default;
			int num10 = default;
			int num9 = default;
			int num6 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					IL_0010:
					int num3 = num2;
					while (true)
					{
						int num11;
						switch (num3)
						{
						case 45:
							goto IL_0152;
						case 15:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x48AD7421 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314), DBNull.Value, Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 47;
							continue;
						case 37:
							k_Method_ID = molSYS_VAR.SYS_General.K_Method_ID;
							num3 = 23;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b == 0)
							{
								num3 = 36;
							}
							continue;
						case 5:
							return;
						case 44:
							cSTR_Story_byMass = list2[num5];
							num3 = 68;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
							{
								num3 = 0;
							}
							continue;
						case 40:
							num7 = list.Count - 1;
							num3 = 75;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
							{
								num3 = 54;
							}
							continue;
						case 23:
							num5++;
							num3 = 22;
							continue;
						case 2:
							goto IL_0297;
						case 7:
						case 22:
							if (num5 > num8)
							{
								num3 = 11;
								continue;
							}
							goto case 44;
						case 36:
							switch (k_Method_ID)
							{
							case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG:
								goto IL_0395;
							case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO:
								goto IL_0885;
							case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG:
								goto IL_0ae5;
							}
							num3 = 12;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 == 0)
							{
								num3 = 33;
							}
							continue;
						case 11:
							dataTable = null;
							num3 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 == 0)
							{
								num3 = 9;
							}
							continue;
						case 28:
						case 47:
							u5X76BYoXU9EDMoYnrW.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), dataRow, u5X76BYoXU9EDMoYnrW.v92YMlbyQX);
							num3 = 23;
							continue;
						case 1:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable3, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-577369487) ^ -2056619771 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(double).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 43;
							continue;
						case 29:
							goto IL_0395;
						case 57:
							dataTable3 = dataTable2;
							num3 = 19;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d3355a915c364373bd13d10898bc1442 != 0)
							{
								num3 = 2;
							}
							continue;
						case 21:
							goto IL_03cb;
						case 67:
							dataTable4 = dataTable5;
							num3 = 71;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 != 0)
							{
								num3 = 10;
							}
							continue;
						case 66:
							X3xqRJsQtWwERHe3eTK.a2IMAhKXy5(dataRow2, 1, QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molSYS_VAR.List_Gia_Tri_Pho[num4], 4, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc), X3xqRJsQtWwERHe3eTK.f4cszsbwu2);
							num3 = 61;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 == 0)
							{
								num3 = 33;
							}
							continue;
						case 50:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033C7F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cSTR_Story_byMass2.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 53;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
							{
								num3 = 27;
							}
							continue;
						case 3:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C981286 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cSTR_Story_byMass.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 45;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 == 0)
							{
								num3 = 35;
							}
							continue;
						case 68:
							dataRow = AbGGHKsyPYLtUpCHjXA.a2IMAhKXy5(dataTable, AbGGHKsyPYLtUpCHjXA.JnBs7SEqAV);
							num3 = 3;
							continue;
						case 35:
							if (flag2)
							{
								num3 = 62;
								continue;
							}
							goto case 17;
						case 63:
							return;
						case 51:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB0767C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(string).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 64;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 != 0)
							{
								num3 = 21;
							}
							continue;
						case 52:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable4, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D22AD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(double).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 18;
							continue;
						case 58:
							if (flag)
							{
								num3 = 41;
								continue;
							}
							goto case 15;
						case 30:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable4, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406F794 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(double).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 52;
							continue;
						case 24:
							dataTable = dataTable6;
							num3 = 20;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 == 0)
							{
								num3 = 51;
							}
							continue;
						case 60:
							dataRow2 = AbGGHKsyPYLtUpCHjXA.a2IMAhKXy5(dataTable2, AbGGHKsyPYLtUpCHjXA.JnBs7SEqAV);
							num3 = 25;
							continue;
						case 26:
							num11 = ((num10 <= gLYCViYR4sddsx43TrW.a2IMAhKXy5(molSYS_VAR.List_Load_Y, 0, gLYCViYR4sddsx43TrW.wkdYsgVQ4C)) ? 1 : 0);
							goto IL_0d86;
						case 12:
							return;
						case 41:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67E606 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162), molKCS_Ext_Decimal.KCS_Round(molSYS_VAR.List_Load_Y[num10, cSTR_Story_byMass.id], 2), Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 28;
							continue;
						case 14:
							num4 = 0;
							num3 = 65;
							continue;
						case 48:
							return;
						case 56:
							return;
						case 27:
							dataTable3 = null;
							num3 = 13;
							continue;
						case 17:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2C68D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7), DBNull.Value, Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 34;
							continue;
						case 9:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA697F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(double).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 8;
							continue;
						case 62:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9E0E7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba), molKCS_Ext_Decimal.KCS_Round(molSYS_VAR.List_Load_X[num10, cSTR_Story_byMass.id], 2), Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 55;
							continue;
						case 34:
						case 55:
							if (num10 >= xxGs9SYFeXJtLSCsiRj.a2IMAhKXy5(molSYS_VAR.List_Load_Y, 0, xxGs9SYFeXJtLSCsiRj.lXZYl5rP0N))
							{
								num3 = 26;
								continue;
							}
							num11 = 0;
							goto IL_0d86;
						case 16:
						case 65:
							if (num4 > num9)
							{
								num3 = 27;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
								{
									num3 = 19;
								}
								continue;
							}
							goto case 60;
						case 49:
							goto IL_0885;
						case 54:
							num6 = 0;
							num3 = 39;
							continue;
						case 32:
							fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(data_tinhtoan, anGKPDYwN5aMI6l0cdc.a2IMAhKXy5(dataTable5, anGKPDYwN5aMI6l0cdc.ThLY5eCkM4), fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 != 0)
							{
								num3 = 10;
							}
							continue;
						case 61:
							u5X76BYoXU9EDMoYnrW.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), dataRow2, u5X76BYoXU9EDMoYnrW.v92YMlbyQX);
							num3 = 69;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 == 0)
							{
								num3 = 18;
							}
							continue;
						case 10:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable4, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C981286 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(string).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 57;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 == 0)
							{
								num3 = 30;
							}
							continue;
						case 53:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13C8CE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d), molKCS_Ext_Decimal.KCS_Round(molSYS_VAR.List_Load_X[1, cSTR_Story_byMass2.id], 2), Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 46;
							continue;
						case 43:
							num9 = molSYS_VAR.List_Gia_Tri_Pho.Count - 1;
							num3 = 14;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
							{
								num3 = 22;
							}
							continue;
						case 69:
							goto IL_0a14;
						case 20:
							num8 = list2.Count - 1;
							num3 = 62;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
							{
								num3 = 0;
							}
							continue;
						case 39:
						case 59:
							if (num6 > num7)
							{
								goto IL_0a58;
							}
							goto case 31;
						case 4:
							u5X76BYoXU9EDMoYnrW.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable4, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), dataRow3, u5X76BYoXU9EDMoYnrW.v92YMlbyQX);
							num3 = 42;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b != 0)
							{
								num3 = 15;
							}
							continue;
						case 42:
							num6++;
							num3 = 59;
							continue;
						case 31:
							cSTR_Story_byMass2 = list[num6];
							num3 = 21;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 == 0)
							{
								num3 = 34;
							}
							continue;
						case 6:
							goto IL_0ae5;
						case 13:
							fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(data_tinhtoan, anGKPDYwN5aMI6l0cdc.a2IMAhKXy5(dataTable2, anGKPDYwN5aMI6l0cdc.ThLY5eCkM4), fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
							num3 = 63;
							continue;
						case 46:
							Uw0QjvYpaRvpxOWwNfP.a2IMAhKXy5(dataRow3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8C5E1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f), molKCS_Ext_Decimal.KCS_Round(molSYS_VAR.List_Load_Y[1, cSTR_Story_byMass2.id], 2), Uw0QjvYpaRvpxOWwNfP.Kt4YWYxDHZ);
							num3 = 4;
							continue;
						case 64:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F03AC81 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(double).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 9;
							continue;
						case 0:
							num5 = 0;
							num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 != 0)
							{
								num3 = 35;
							}
							continue;
						case 19:
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable3, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C981274 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(string).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 != 0)
							{
								num3 = 64;
							}
							continue;
						case 38:
							goto IL_0c6c;
						case 25:
							X3xqRJsQtWwERHe3eTK.a2IMAhKXy5(dataRow2, 0, (double)num4 / 10.0, X3xqRJsQtWwERHe3eTK.f4cszsbwu2);
							num3 = 66;
							continue;
						case 33:
							goto IL_0cb3;
						case 18:
							list = kcs_common.clsSYS_TYPE.Data_Story_byMass.OrderByDescending((_Closure$__.$I41-0 == null) ? (_Closure$__.$I41-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Story_byMass x) =>
							{
								int num13 = 2;
								int level = default;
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
										case 1:
											return level;
										case 2:
											level = x.level;
											num14 = 1;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
											{
												num14 = 1;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure$__.$I41-0).ToList();
							num3 = 9;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
							{
								num3 = 40;
							}
							continue;
						case 8:
							goto IL_0d33;
							IL_0885:
							dataTable2 = new DataTable();
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 == 0)
							{
								num3 = 57;
							}
							continue;
							IL_0395:
							dataTable5 = new DataTable();
							num3 = 67;
							continue;
							IL_0d86:
							flag = unchecked((byte)num11) != 0;
							num3 = 58;
							continue;
							IL_0ae5:
							dataTable6 = new DataTable();
							num3 = 24;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
							{
								num3 = 40;
							}
							continue;
						}
						switch (num2)
						{
						case 1057:
							break;
						default:
							return;
						case 76:
							dataTable4 = null;
							num3 = 32;
							continue;
						}
						goto IL_0010;
						IL_0d33:
						list2 = kcs_common.clsSYS_TYPE.Data_Story_byMass.OrderByDescending([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Story_byMass x) =>
						{
							int num13 = 2;
							int level = default;
							while (true)
							{
								int num14 = num13;
								while (true)
								{
									switch (num14)
									{
									default:
										goto IL_0025;
									case 2:
										level = x.level;
										num14 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
										{
											num14 = 3;
										}
										continue;
									case 0:
									case 1:
										break;
									}
									goto IL_0060;
									IL_0025:
									if (num13 == 990)
									{
										break;
									}
									goto IL_0060;
									IL_0060:
									return level;
								}
							}
						}).ToList();
						num = 38;
						break;
						IL_0d79:
						int num12;
						flag2 = unchecked((byte)num12) != 0;
						num = 35;
						break;
						IL_0297:
						fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(data_tinhtoan, anGKPDYwN5aMI6l0cdc.a2IMAhKXy5(dataTable6, anGKPDYwN5aMI6l0cdc.ThLY5eCkM4), fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
						num = 56;
						break;
						IL_0152:
						if (num10 >= xxGs9SYFeXJtLSCsiRj.a2IMAhKXy5(molSYS_VAR.List_Load_X, 0, xxGs9SYFeXJtLSCsiRj.lXZYl5rP0N))
						{
							num3 = 33;
							continue;
						}
						num12 = 0;
						goto IL_0d79;
						IL_0cb3:
						num12 = ((num10 <= gLYCViYR4sddsx43TrW.a2IMAhKXy5(molSYS_VAR.List_Load_X, 0, gLYCViYR4sddsx43TrW.wkdYsgVQ4C)) ? 1 : 0);
						goto IL_0d79;
						IL_0c6c:
						num10 = mBcTyls9Q5Ted6LG2qa.a2IMAhKXy5(cboMode, mBcTyls9Q5Ted6LG2qa.PTtsuFwhDR) + 1;
						num = 20;
						break;
						IL_0a58:
						num = 76;
						break;
						IL_0a14:
						num4++;
						num = 16;
						break;
						IL_03cb:
						dataRow3 = AbGGHKsyPYLtUpCHjXA.a2IMAhKXy5(dataTable4, AbGGHKsyPYLtUpCHjXA.JnBs7SEqAV);
						num = 50;
						break;
					}
					break;
				}
			}
		}
	}

	public void Relist_ListMode()
	{
		int num = 14;
		List<string> list = default;
		int num5 = default;
		int num7 = default;
		clsSYS_TYPE.ENUM_PHUONGPHAPTINH k_Method_ID = default;
		int num6 = default;
		int num4 = default;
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
							goto case 19;
						}
						skpBpZYYWe6xQtSoN9d.a2IMAhKXy5(cboMode, 0, skpBpZYYWe6xQtSoN9d.hC4Yt18T6A);
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						list.Add(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E673A85 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb), xak9MowRHD75kFysc8E.a2IMAhKXy5(num5, xak9MowRHD75kFysc8E.cwywsn5Tfk), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
						num3 = 15;
						continue;
					case 16:
						num5 = 1;
						num3 = 22;
						continue;
					case 0:
						return;
					case 10:
						return;
					case 12:
						return;
					case 20:
						return;
					case 21:
						return;
					case 18:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Hidden, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 10;
						continue;
					case 6:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(radMETHOD_Tinh_Luc, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num = 18;
						break;
					case 5:
					case 22:
						if (num5 > num7)
						{
							num3 = 19;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
							{
								num3 = 29;
							}
							continue;
						}
						goto case 2;
					case 9:
						goto IL_016c;
					case 15:
						num5 = checked(num5 + 1);
						num3 = 5;
						continue;
					case 4:
						list = new List<string>();
						num3 = 3;
						continue;
					case 19:
						fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(cboMode, list, fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
						num = 29;
						break;
					case 1:
						k_Method_ID = molSYS_VAR.SYS_General.K_Method_ID;
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 == 0)
						{
							num3 = 11;
						}
						continue;
					case 8:
						goto IL_0208;
					case 17:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Hidden, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 21;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 == 0)
						{
							num3 = 18;
						}
						continue;
					case 3:
						num7 = s51yVawYTJ5sQKRqFwm.a2IMAhKXy5(num6, num4, s51yVawYTJ5sQKRqFwm.eJhwtRffb7);
						num3 = 16;
						continue;
					case 7:
						cWWlJAF3Z8UCc85Z2Do.a2IMAhKXy5(cboMode, Visibility.Visible, cWWlJAF3Z8UCc85Z2Do.CUlFHbjWnj);
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						switch (k_Method_ID)
						{
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG:
							break;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG:
							goto IL_016c;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO:
							goto IL_0208;
						default:
							goto IL_031d;
						}
						goto case 6;
					case 14:
						num6 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I42-0 == null) ? (_Closure$__.$I42-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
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
										goto IL_0025;
									case 0:
									case 2:
										return result;
									case 1:
										break;
									}
									goto IL_005f;
									IL_0025:
									if (num8 == 990)
									{
										break;
									}
									goto IL_005f;
									IL_005f:
									result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
									num9 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_90c834698b324b3b90fd024759a1054b == 0)
									{
										num9 = 0;
									}
								}
							}
						}) : _Closure$__.$I42-0).Count();
						num3 = 13;
						continue;
					case 13:
						{
							num4 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
							{
								int num8 = 2;
								bool result = default;
								while (true)
								{
									int num9 = num8;
									while (true)
									{
										switch (num9)
										{
										default:
											goto IL_0025;
										case 2:
											result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num9 = 1;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
											{
												num9 = 3;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0087;
										IL_0025:
										if (num8 == 990)
										{
											break;
										}
										goto IL_0087;
										IL_0087:
										return result;
									}
								}
							}).Count();
							num3 = 4;
							continue;
						}
						IL_016c:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(radMETHOD_Phan_Tich_Pho, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 7;
						continue;
						IL_031d:
						num3 = 12;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
						{
							num3 = 21;
						}
						continue;
						IL_0208:
						LkVxRfR27SBZbNjnF7h.a2IMAhKXy5(radMETHOD_Gia_Tri_Pho, true, LkVxRfR27SBZbNjnF7h.YO2RdCgvjF);
						num3 = 17;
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

	public void Relist_Parameter()
	{
		int num = 2;
		DataTable dataTable2 = default;
		int num7 = default;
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
						DataTable dataTable = new DataTable();
						int num3 = 13;
						while (true)
						{
							int num4 = num3;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										if (num4 != 22)
										{
											if (num4 == 1002)
											{
												goto end_IL_005d;
											}
											goto case 13;
										}
										XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable2, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC53809 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(double).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
										num5 = 5;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d == 0)
										{
											num5 = 9;
										}
										continue;
									case 5:
										XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable2, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C495E5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(string).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
										num5 = 10;
										continue;
									case 11:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x236199FF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8),
											molSYS_VAR.SYS_General.Gamma(),
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2C153 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 2;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 == 0)
										{
											num5 = 4;
										}
										continue;
									case 4:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA6E49 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147),
											QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molSYS_VAR.SYS_General.Return_Ag(), 4, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc),
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C49249 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 9;
										continue;
									case 2:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B96C7C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572),
											molSYS_VAR.SYS_DATA_PARAMETER_TB,
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-794673654) ^ 0x2B5B2DA2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 11;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4c649538d6744a898af83b379297d154 == 0)
										{
											num5 = 0;
										}
										continue;
									case 9:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(-577369487 ^ -347017596 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24),
											molSYS_VAR.SYS_DATA_PARAMETER_S,
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C2F8FDD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 21;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
										{
											num5 = 2;
										}
										continue;
									case 3:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F954ECF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02),
											molSYS_VAR.SYS_General.He_So_Ung_Xu(),
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB0719E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 12;
										continue;
									case 13:
										dataTable2 = dataTable;
										num5 = 14;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
										{
											num5 = 4;
										}
										continue;
									case 1:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406F018 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1),
											QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molSYS_VAR.SYS_General.Return_AgR(), 4, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc),
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x48AD73D5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 11;
										continue;
									case 0:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x76397C33 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041),
											molSYS_VAR.SYS_DATA_PARAMETER_TC,
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458CD02 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 8;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 != 0)
										{
											num5 = 13;
										}
										continue;
									case 7:
										fEG3qIsSK2Qy1fV3k6h.a2IMAhKXy5(dataPARAMETER, anGKPDYwN5aMI6l0cdc.a2IMAhKXy5(dataTable, anGKPDYwN5aMI6l0cdc.ThLY5eCkM4), fEG3qIsSK2Qy1fV3k6h.UZYsbnLRDD);
										num5 = 6;
										continue;
									case 12:
										dataTable2 = null;
										num5 = 7;
										continue;
									case 8:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1303764169 ^ -428244382 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951),
											molSYS_VAR.SYS_DATA_PARAMETER_TD,
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033DC0E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 3;
										continue;
									case 10:
										FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[3]
										{
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50ACB502 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d),
											QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molSYS_VAR.SYS_General.Return_AgRo(), 4, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc),
											oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5436017C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73)
										}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
										num5 = 16;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
										{
											num5 = 1;
										}
										continue;
									case 14:
										break;
									case 6:
										return;
									}
									goto end_IL_0059;
									continue;
									end_IL_005d:
									break;
								}
								continue;
								end_IL_0059:
								break;
							}
							XD2WRqsBNul8x1b7Ik4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable2, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59BEAAD3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f), x5T4eLMVv2gKffg05ED.a2IMAhKXy5(typeof(string).TypeHandle, x5T4eLMVv2gKffg05ED.xnPMJITBSU), XD2WRqsBNul8x1b7Ik4.TnYsT1OAVO);
							num3 = 22;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num6 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_33c333503f094b9294e15880938ece83 == 0)
						{
							num6 = 0;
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
								return;
							}
							aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
							num6 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67cb5d0ea6764f43a985cc04a6fbfc1e != 0)
							{
								num6 = 7;
							}
						}
					}
				case 0:
					return;
				case 2:
					num2 = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 == 0)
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

	public bool Check_Input()
	{
		int num = 7;
		bool flag2 = default;
		bool flag = default;
		bool result = default;
		bool flag3 = default;
		bool flag4 = default;
		bool flag5 = default;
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
						if (num2 != 34)
						{
							if (num2 == 1015)
							{
								goto end_IL_0014;
							}
							goto case 16;
						}
						goto case 22;
					case 25:
						flag2 = kcs_common_wpf.clsFunc.WPF_MsgBox_Confirm(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E670AFF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb)) == kcs_common_wpf.clsFunc.ENUM_Dialog_Result.Cancel;
						num3 = 12;
						continue;
					case 5:
						flag = molSYS_VAR.SYS_General.G_Kw < 0.5;
						num3 = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						ToastManager.Show(this, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2C08D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7), ToastManager.ENUM_ToastType.Error, 26, 5);
						num = 8;
						break;
					case 0:
					case 13:
					case 14:
					case 15:
					case 17:
					case 21:
						return result;
					case 3:
						if (flag)
						{
							num3 = 25;
							continue;
						}
						goto case 1;
					case 20:
						if (!flag3)
						{
							num = 34;
							break;
						}
						goto case 9;
					case 7:
						flag4 = !qHxZaCsoO3sgXwml4G4.a2IMAhKXy5(ybXirmRy5d89PoR24U9.a2IMAhKXy5(txtKw, ybXirmRy5d89PoR24U9.E74R7YU84Q), qHxZaCsoO3sgXwml4G4.SSOsM0qKB6);
						num3 = 6;
						continue;
					case 19:
						if (!flag5)
						{
							num3 = 26;
							continue;
						}
						goto case 11;
					case 22:
						flag5 = kcs_common.clsSYS_TYPE.Data_Story_byMass.Count == 0;
						num3 = 19;
						continue;
					case 16:
						RDMx3aspwsfXxFsW2QL.a2IMAhKXy5(txtKw, RDMx3aspwsfXxFsW2QL.jLYsWruQ94);
						num3 = 22;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e != 0)
						{
							num3 = 23;
						}
						continue;
					case 6:
						if (flag4)
						{
							num3 = 20;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 10;
					case 23:
						result = false;
						num3 = 14;
						continue;
					case 11:
						ToastManager.Show(this, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B3BEF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), ToastManager.ENUM_ToastType.Error, 26, 5);
						num3 = 29;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
					case 24:
						flag3 = molSYS_VAR.SYS_General.K_Method_ID == clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO;
						num3 = 20;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b != 0)
						{
							num3 = 3;
						}
						continue;
					case 27:
						CigI8Mswcm8862TNhEC.a2IMAhKXy5(txtKw, CigI8Mswcm8862TNhEC.fE1s5HLuqq);
						num = 16;
						break;
					case 10:
						molSYS_VAR.SYS_General.G_Kw = uAxx9RsZAs9yZqloxxP.a2IMAhKXy5(ybXirmRy5d89PoR24U9.a2IMAhKXy5(txtKw, ybXirmRy5d89PoR24U9.E74R7YU84Q), uAxx9RsZAs9yZqloxxP.Dj0sL0qK3Q);
						num3 = 5;
						continue;
					case 12:
						if (!flag2)
						{
							num3 = 24;
							continue;
						}
						goto case 27;
					case 18:
					case 26:
						result = true;
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						result = false;
						num3 = 13;
						continue;
					case 8:
						result = false;
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec != 0)
						{
							num3 = 31;
						}
						continue;
					case 9:
						result = true;
						num3 = 12;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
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

	public void Set_MainTitle()
	{
		int num = 5;
		string text2 = default;
		string text = default;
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
						goto case 0;
					case 3:
					case 6:
						text2 = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, wYLqEJYONfiQ2Guq0HL.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x48AD7125 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC7730 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5), wYLqEJYONfiQ2Guq0HL.FvnYADJJPk), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num = 15;
						break;
					case 1:
						if (!flag)
						{
							num = 6;
							break;
						}
						goto case 7;
					case 2:
						return;
					case 4:
						text2 = "";
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
						{
							num3 = 10;
						}
						continue;
					case 7:
						text2 = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, wYLqEJYONfiQ2Guq0HL.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C7910 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), oMWCvgYiq8KdVk7edpV.a2IMAhKXy5(kcs_common.clsSYS_VAR.SYS_File_Project, oMWCvgYiq8KdVk7edpV.tHuYxDKxYn), wYLqEJYONfiQ2Guq0HL.FvnYADJJPk), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 == 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(kcs_common.clsSYS_VAR.SYS_File_Project, molSYS_VAR.SYS_PATH_PROJECT_CONFIG, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 != 0)
						{
							num3 = 7;
						}
						continue;
					case 5:
						text = oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-541948078) ^ 0x3415AB50 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e);
						num3 = 4;
						continue;
					case 0:
						K52fS1FZV78rwdyTBIR.a2IMAhKXy5(txt_Title, text2, K52fS1FZV78rwdyTBIR.xNYFL0QUaD);
						num3 = 2;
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

	private void cbo_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
	{
		int num = 4;
		checked
		{
			bool flag3 = default;
			int num4 = default;
			int num5 = default;
			bool flag2 = default;
			ComboBox comboBox = default;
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
							if (num2 != 24)
							{
								if (num2 == 1005)
								{
									goto end_IL_0014;
								}
								goto case 10;
							}
							G9RS1mYeajqbfj3A3cI.a2IMAhKXy5(e, true, G9RS1mYeajqbfj3A3cI.IjWYhbgclT);
							num3 = 17;
							continue;
						case 15:
							return;
						case 11:
						case 12:
							flag3 = xMxsTRYIEKpHlBeh1Fu.a2IMAhKXy5(e, xMxsTRYIEKpHlBeh1Fu.AN2YrDJsDn) < 0;
							num3 = 2;
							continue;
						case 10:
							num4 = s51yVawYTJ5sQKRqFwm.a2IMAhKXy5(0, num5 - 1, s51yVawYTJ5sQKRqFwm.eJhwtRffb7);
							num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b != 0)
							{
								num3 = 14;
							}
							continue;
						case 13:
							if (flag2)
							{
								num3 = 9;
								continue;
							}
							break;
						case 2:
							if (!flag3)
							{
								num3 = 15;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d == 0)
								{
									num3 = 6;
								}
								continue;
							}
							goto case 14;
						case 3:
							flag2 = tch6ias31XIag0tKjby.a2IMAhKXy5(ux01EGs258hDyB4OyLw.a2IMAhKXy5(comboBox, ux01EGs258hDyB4OyLw.DTNsdgQ3SO), tch6ias31XIag0tKjby.OfqsHwrkmB) == 0;
							num3 = 13;
							continue;
						case 9:
							return;
						case 16:
							return;
						case 17:
							return;
						case 14:
							num4 = mcN8urwFkgXBsNdojWG.a2IMAhKXy5(tch6ias31XIag0tKjby.a2IMAhKXy5(ux01EGs258hDyB4OyLw.a2IMAhKXy5(comboBox, ux01EGs258hDyB4OyLw.DTNsdgQ3SO), tch6ias31XIag0tKjby.OfqsHwrkmB) - 1, num5 + 1, mcN8urwFkgXBsNdojWG.x9qwlbl60j);
							num3 = 6;
							continue;
						case 8:
							flag = xMxsTRYIEKpHlBeh1Fu.a2IMAhKXy5(e, xMxsTRYIEKpHlBeh1Fu.AN2YrDJsDn) > 0;
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
							{
								num3 = 0;
							}
							continue;
						case 5:
						case 6:
						case 7:
							goto end_IL_0010;
						case 0:
							if (!flag)
							{
								num3 = 10;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
								{
									num3 = 11;
								}
								continue;
							}
							goto case 10;
						case 4:
							comboBox = (ComboBox)sender;
							num3 = 3;
							continue;
						case 1:
							break;
						}
						num5 = mBcTyls9Q5Ted6LG2qa.a2IMAhKXy5(comboBox, mBcTyls9Q5Ted6LG2qa.PTtsuFwhDR);
						num3 = 8;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				skpBpZYYWe6xQtSoN9d.a2IMAhKXy5(comboBox, num4, skpBpZYYWe6xQtSoN9d.hC4Yt18T6A);
				num = 24;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		int num = 3;
		bool contentLoaded = default;
		Uri uri = default;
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
							return;
						}
						goto end_IL_0014;
					case 3:
						contentLoaded = _contentLoaded;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 == 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						return;
					case 2:
						if (contentLoaded)
						{
							return;
						}
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
						{
							num3 = 8;
						}
						continue;
					case 6:
						break;
					case 5:
						uri = new Uri(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x32198A7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556), UriKind.Relative);
						num3 = 6;
						continue;
					case 1:
					case 4:
						_contentLoaded = true;
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 != 0)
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
				if (num2 != 994)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
			SlEvySsin7qba31JD6E.a2IMAhKXy5(this, uri, SlEvySsin7qba31JD6E.q12sxnRAwl);
			num = 13;
		}
	}

	void IComponentConnector.InitializeComponent()
	{
		//ILSpy generated this explicit interface implementation from .override directive in InitializeComponent
		this.InitializeComponent();
	}

	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void System_Windows_Markup_IComponentConnector_Connect(int connectionId, object target)
	{
		int num = 55;
		bool flag33 = default;
		bool flag45 = default;
		bool flag26 = default;
		bool flag35 = default;
		bool flag21 = default;
		bool flag13 = default;
		bool flag40 = default;
		bool flag15 = default;
		bool flag36 = default;
		bool flag17 = default;
		bool flag24 = default;
		bool flag2 = default;
		bool flag28 = default;
		bool flag42 = default;
		bool flag44 = default;
		bool flag38 = default;
		bool flag34 = default;
		bool flag23 = default;
		bool flag29 = default;
		bool flag25 = default;
		bool flag19 = default;
		bool flag8 = default;
		bool flag12 = default;
		bool flag6 = default;
		bool flag46 = default;
		bool flag22 = default;
		bool flag39 = default;
		bool flag5 = default;
		bool flag43 = default;
		bool flag32 = default;
		bool flag = default;
		bool flag20 = default;
		bool flag41 = default;
		bool flag37 = default;
		bool flag9 = default;
		bool flag30 = default;
		bool flag16 = default;
		bool flag31 = default;
		bool flag27 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag18 = default;
		bool flag10 = default;
		bool flag7 = default;
		bool flag14 = default;
		bool flag11 = default;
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
						if (num2 != 244)
						{
							goto end_IL_0014;
						}
						goto case 112;
					case 98:
					case 162:
						flag33 = connectionId == 44;
						num3 = 189;
						continue;
					case 198:
						if (!flag45)
						{
							num = 129;
							break;
						}
						goto case 195;
					case 180:
						if (!flag26)
						{
							num3 = 65;
							continue;
						}
						goto case 85;
					case 42:
						dataPARAMETER = (DataGrid)target;
						num = 63;
						break;
					case 228:
						if (flag35)
						{
							num3 = 36;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
							{
								num3 = 236;
							}
							continue;
						}
						goto case 163;
					case 163:
						flag21 = connectionId == 32;
						num3 = 61;
						continue;
					case 106:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboTinhThanhPho, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 87;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 != 0)
						{
							num3 = 209;
						}
						continue;
					case 29:
						if (!flag13)
						{
							num3 = 62;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
							{
								num3 = 89;
							}
							continue;
						}
						goto case 114;
					case 48:
						return;
					case 211:
						return;
					case 2:
						flag40 = connectionId == 29;
						num = 104;
						break;
					case 112:
						flag15 = connectionId == 15;
						num3 = 209;
						continue;
					case 92:
						return;
					case 6:
					case 158:
						flag36 = connectionId == 6;
						num3 = 121;
						continue;
					case 218:
						if (flag17)
						{
							num3 = 42;
							continue;
						}
						goto case 57;
					case 168:
						if (!flag24)
						{
							num = 244;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 != 0)
							{
								num = 88;
							}
							break;
						}
						goto case 184;
					case 40:
						return;
					case 18:
						sAv2y3Y6l0NXCeuOdHg.a2IMAhKXy5(radMETHOD_Phan_Tich_Pho, radMETHOD_Phan_Tich_Pho_CheckedChanged, sAv2y3Y6l0NXCeuOdHg.Hd3YU5q6qk);
						num3 = 35;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b == 0)
						{
							num3 = 184;
						}
						continue;
					case 166:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboQuanHuyen, cboQuanHuyen_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 195;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 == 0)
						{
							num3 = 94;
						}
						continue;
					case 94:
						return;
					case 234:
						if (flag2)
						{
							num3 = 115;
							continue;
						}
						goto case 226;
					case 17:
						return;
					case 38:
						lblKw = (TextBlock)target;
						num3 = 74;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 != 0)
						{
							num3 = 2;
						}
						continue;
					case 74:
						return;
					case 125:
						frmMain = (MainWindow)target;
						num3 = 110;
						continue;
					case 156:
						return;
					case 194:
						return;
					case 7:
						sAv2y3Y6l0NXCeuOdHg.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Bang, chkDeu_Dan_Theo_Mat_Bang_CheckedChanged, sAv2y3Y6l0NXCeuOdHg.Hd3YU5q6qk);
						num3 = 214;
						continue;
					case 143:
						flag28 = connectionId == 8;
						num3 = 150;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_14fffb796ed445d891da1d47b6e54eff == 0)
						{
							num3 = 58;
						}
						continue;
					case 185:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, mnuHELP_HTU_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 170;
						continue;
					case 229:
						if (flag42)
						{
							num3 = 178;
							continue;
						}
						goto case 143;
					case 101:
					case 138:
						flag44 = connectionId == 24;
						num3 = 44;
						continue;
					case 115:
						fJciI7sOdnbxSvaZkYm.a2IMAhKXy5((Border)target, Border_MouseDown, fJciI7sOdnbxSvaZkYm.UbAsAF2Hun);
						num = 208;
						break;
					case 122:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, butClose_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 193;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 != 0)
						{
							num3 = 188;
						}
						continue;
					case 102:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboGamma, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
						{
							num3 = 66;
						}
						continue;
					case 214:
						UG26ueYCfX2Ma2Esllf.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Bang, chkDeu_Dan_Theo_Mat_Bang_CheckedChanged, UG26ueYCfX2Ma2Esllf.K9lYauvmjg);
						num3 = 186;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 != 0)
						{
							num3 = 204;
						}
						continue;
					case 56:
					case 203:
						flag24 = connectionId == 14;
						num3 = 168;
						continue;
					case 182:
						radMETHOD_Phan_Tich_Pho = (RadioButton)target;
						num3 = 18;
						continue;
					case 39:
						return;
					case 165:
						chkDeu_Dan_Theo_Mat_Dung = (CheckBox)target;
						num3 = 90;
						continue;
					case 157:
						return;
					case 123:
					case 164:
						flag42 = connectionId == 7;
						num3 = 229;
						continue;
					case 188:
						return;
					case 110:
						SrLCKnYVvlA4NMrhvbm.a2IMAhKXy5(frmMain, MainWindow_Loaded, SrLCKnYVvlA4NMrhvbm.xPJYJQiEDo);
						num3 = 89;
						continue;
					case 111:
						radMETHOD_Tinh_Luc = (RadioButton)target;
						num3 = 4;
						continue;
					case 206:
					case 222:
						flag38 = connectionId == 46;
						num3 = 166;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 != 0)
						{
							num3 = 24;
						}
						continue;
					case 12:
						_contentLoaded = true;
						num3 = 171;
						continue;
					case 209:
						if (!flag15)
						{
							num3 = 99;
							continue;
						}
						goto case 132;
					case 207:
						return;
					case 191:
						if (!flag34)
						{
							num3 = 67;
							continue;
						}
						goto case 41;
					case 219:
						if (!flag23)
						{
							num3 = 113;
							continue;
						}
						goto case 120;
					case 50:
						if (flag29)
						{
							num3 = 169;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 == 0)
							{
								num3 = 196;
							}
							continue;
						}
						goto case 78;
					case 3:
						return;
					case 10:
						return;
					case 13:
						return;
					case 21:
						return;
					case 45:
						return;
					case 47:
						return;
					case 49:
						return;
					case 51:
						return;
					case 63:
						return;
					case 72:
						return;
					case 77:
						return;
					case 80:
						return;
					case 86:
						return;
					case 89:
						return;
					case 93:
						return;
					case 107:
						return;
					case 131:
						return;
					case 133:
						return;
					case 134:
						return;
					case 145:
						return;
					case 146:
						return;
					case 149:
						return;
					case 170:
						return;
					case 171:
						return;
					case 173:
						return;
					case 176:
						return;
					case 190:
						return;
					case 192:
						return;
					case 204:
						return;
					case 208:
						return;
					case 213:
						return;
					case 220:
						return;
					case 230:
						return;
					case 236:
						return;
					case 221:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, mnuFile_SaveAs_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 176;
						continue;
					case 82:
						if (flag25)
						{
							num = 144;
							break;
						}
						goto case 141;
					case 65:
					case 201:
						flag23 = connectionId == 35;
						num3 = 219;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 != 0)
						{
							num3 = 244;
						}
						continue;
					case 97:
						if (flag19)
						{
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 == 0)
							{
								num3 = 31;
							}
							continue;
						}
						goto case 159;
					case 137:
					case 225:
						flag8 = connectionId == 2;
						num3 = 91;
						continue;
					case 160:
						if (!flag12)
						{
							num3 = 6;
							continue;
						}
						goto case 118;
					case 84:
						UG26ueYCfX2Ma2Esllf.a2IMAhKXy5(radMETHOD_Tinh_Luc, radMETHOD_Tinh_Luc_CheckedChanged, UG26ueYCfX2Ma2Esllf.K9lYauvmjg);
						num3 = 104;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
						{
							num3 = 51;
						}
						continue;
					case 43:
						MxtlfbY4UQjAtVb9QO9.a2IMAhKXy5(txtKw, txtKw_TextChanged, MxtlfbY4UQjAtVb9QO9.YXDYPUHeMJ);
						num = 190;
						break;
					case 15:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, tbExportExcel_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 39;
						continue;
					case 95:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboQuanHuyen, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 166;
						continue;
					case 177:
						flag6 = connectionId == 45;
						num3 = 108;
						continue;
					case 127:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboDacDiemKetCau, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 24;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c == 0)
						{
							num3 = 31;
						}
						continue;
					case 104:
						if (!flag40)
						{
							num3 = 37;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 103;
					case 34:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, butClose_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 236;
						continue;
					case 121:
						if (!flag36)
						{
							num3 = 123;
							continue;
						}
						goto case 122;
					case 140:
						cboMode = (ComboBox)target;
						num3 = 122;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 == 0)
						{
							num3 = 68;
						}
						continue;
					case 46:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, butInfo_NenDat, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 107;
						continue;
					case 57:
						flag19 = connectionId == 42;
						num3 = 97;
						continue;
					case 210:
						if (!flag46)
						{
							num3 = 56;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
							{
								num3 = 234;
							}
							continue;
						}
						goto case 126;
					case 23:
						if (flag22)
						{
							num3 = 63;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 == 0)
							{
								num3 = 19;
							}
							continue;
						}
						goto case 183;
					case 31:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboDacDiemKetCau, cboDacDiemKetCau_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 10;
						continue;
					case 148:
						if (flag39)
						{
							num3 = 46;
							continue;
						}
						goto case 2;
					case 26:
						flag46 = connectionId == 13;
						num3 = 210;
						continue;
					case 189:
						if (flag33)
						{
							num = 182;
							break;
						}
						goto case 177;
					case 202:
						if (!flag5)
						{
							num3 = 25;
							continue;
						}
						goto case 96;
					case 88:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, tbExportKSM_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 80;
						continue;
					case 27:
					case 196:
						flag43 = connectionId == 19;
						num3 = 232;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef != 0)
						{
							num3 = 19;
						}
						continue;
					case 5:
						sAv2y3Y6l0NXCeuOdHg.a2IMAhKXy5(radMETHOD_Gia_Tri_Pho, radMETHOD_Gia_Tri_Pho_CheckedChanged, sAv2y3Y6l0NXCeuOdHg.Hd3YU5q6qk);
						num3 = 28;
						continue;
					case 64:
						if (!flag32)
						{
							num3 = 238;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 == 0)
							{
								num3 = 205;
							}
							continue;
						}
						goto case 32;
					case 4:
						sAv2y3Y6l0NXCeuOdHg.a2IMAhKXy5(radMETHOD_Tinh_Luc, radMETHOD_Tinh_Luc_CheckedChanged, sAv2y3Y6l0NXCeuOdHg.Hd3YU5q6qk);
						num3 = 84;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc == 0)
						{
							num3 = 195;
						}
						continue;
					case 44:
						if (flag44)
						{
							num3 = 100;
							continue;
						}
						goto case 197;
					case 100:
						cboQuanHuyen = (ComboBox)target;
						num3 = 95;
						continue;
					case 124:
						flag = connectionId == 11;
						num3 = 147;
						continue;
					case 232:
						if (flag43)
						{
							num3 = 174;
							continue;
						}
						goto case 11;
					case 11:
						flag20 = connectionId == 20;
						num3 = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 == 0)
						{
							num3 = 237;
						}
						continue;
					case 184:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, mnuFile_New_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 21;
						continue;
					case 35:
						UG26ueYCfX2Ma2Esllf.a2IMAhKXy5(radMETHOD_Phan_Tich_Pho, radMETHOD_Phan_Tich_Pho_CheckedChanged, UG26ueYCfX2Ma2Esllf.K9lYauvmjg);
						num3 = 157;
						continue;
					case 179:
						flag41 = connectionId == 18;
						num3 = 93;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 != 0)
						{
							num3 = 53;
						}
						continue;
					case 79:
					case 224:
						flag29 = connectionId == 21;
						num3 = 50;
						continue;
					case 32:
						butSet_Agr = (Button)target;
						num3 = 237;
						continue;
					case 136:
					case 172:
						flag37 = connectionId == 12;
						num3 = 70;
						continue;
					case 24:
						if (flag38)
						{
							num = 119;
							break;
						}
						goto case 12;
					case 108:
						if (!flag6)
						{
							num3 = 206;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 != 0)
							{
								num3 = 74;
							}
							continue;
						}
						goto case 140;
					case 66:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboGamma, cboGamma_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 87;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d != 0)
						{
							num3 = 131;
						}
						continue;
					case 159:
						flag9 = connectionId == 43;
						num3 = 130;
						continue;
					case 81:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboLoaiNenDat, cboLoaiNenDat_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 230;
						continue;
					case 155:
						borMain = (Border)target;
						num3 = 133;
						continue;
					case 22:
					case 200:
						flag30 = connectionId == 17;
						num3 = 37;
						continue;
					case 154:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, mnuFile_Save_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 207;
						continue;
					case 53:
						if (!flag41)
						{
							num = 27;
							break;
						}
						goto case 14;
					case 14:
						butImportMDB = (Button)target;
						num = 109;
						break;
					case 183:
						flag45 = connectionId == 27;
						num3 = 198;
						continue;
					case 8:
						radMETHOD_Gia_Tri_Pho = (RadioButton)target;
						num3 = 135;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
						{
							num3 = 5;
						}
						continue;
					case 195:
						cboLoaiNenDat = (ComboBox)target;
						num3 = 193;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb == 0)
						{
							num3 = 153;
						}
						continue;
					case 144:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, butInfo_Gamma, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 48;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 != 0)
						{
							num3 = 124;
						}
						continue;
					case 118:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, butMinimize_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 136;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 != 0)
						{
							num3 = 45;
						}
						continue;
					case 129:
					case 152:
						flag39 = connectionId == 28;
						num3 = 148;
						continue;
					case 70:
						if (flag37)
						{
							num3 = 185;
							continue;
						}
						goto case 26;
					case 1:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, tbImportEtabs_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 173;
						continue;
					case 217:
						flag34 = connectionId == 9;
						num3 = 191;
						continue;
					case 28:
						UG26ueYCfX2Ma2Esllf.a2IMAhKXy5(radMETHOD_Gia_Tri_Pho, radMETHOD_Gia_Tri_Pho_CheckedChanged, UG26ueYCfX2Ma2Esllf.K9lYauvmjg);
						num3 = 156;
						continue;
					case 231:
						chkDeu_Dan_Theo_Mat_Bang = (CheckBox)target;
						num3 = 185;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 == 0)
						{
							num3 = 7;
						}
						continue;
					case 33:
						if (!flag16)
						{
							num3 = 101;
							continue;
						}
						goto case 186;
					case 71:
						if (!flag31)
						{
							num3 = 22;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 != 0)
							{
								num3 = 95;
							}
							continue;
						}
						goto case 154;
					case 113:
					case 128:
						flag27 = connectionId == 36;
						num3 = 209;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 == 0)
						{
							num3 = 76;
						}
						continue;
					case 233:
						UG26ueYCfX2Ma2Esllf.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Dung, chkDeu_Dan_Theo_Mat_Dung_CheckedChanged, UG26ueYCfX2Ma2Esllf.K9lYauvmjg);
						num3 = 13;
						continue;
					case 141:
						flag26 = connectionId == 34;
						num3 = 180;
						continue;
					case 181:
					case 205:
						flag35 = connectionId == 31;
						num3 = 228;
						continue;
					case 9:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboMode, cboMode_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
						{
							num3 = 69;
						}
						continue;
					case 90:
						sAv2y3Y6l0NXCeuOdHg.a2IMAhKXy5(chkDeu_Dan_Theo_Mat_Dung, chkDeu_Dan_Theo_Mat_Dung_CheckedChanged, sAv2y3Y6l0NXCeuOdHg.Hd3YU5q6qk);
						num3 = 233;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_33c333503f094b9294e15880938ece83 != 0)
						{
							num3 = 3;
						}
						continue;
					case 96:
						txt_Title = (TextBlock)target;
						num3 = 194;
						continue;
					case 226:
						flag5 = connectionId == 4;
						num3 = 95;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 != 0)
						{
							num3 = 202;
						}
						continue;
					case 139:
					case 151:
						flag4 = connectionId == 40;
						num3 = 216;
						continue;
					case 150:
						txt_loaipho = (TextBox)target;
						num3 = 134;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b != 0)
						{
							num3 = 75;
						}
						continue;
					case 41:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, mnuFile_Save_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 92;
						continue;
					case 186:
						cboTinhThanhPho = (ComboBox)target;
						num3 = 106;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 == 0)
						{
							num3 = 114;
						}
						continue;
					case 114:
						txtKw = (TextBox)target;
						num3 = 43;
						continue;
					case 0:
					case 167:
						flag32 = connectionId == 30;
						num3 = 64;
						continue;
					case 68:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboMode, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 9;
						continue;
					case 237:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5(butSet_Agr, butSet_Agr_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 77;
						continue;
					case 99:
					case 117:
						flag31 = connectionId == 16;
						num3 = 171;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f != 0)
						{
							num3 = 71;
						}
						continue;
					case 178:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, mnuFile_New_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 49;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d == 0)
						{
							num3 = 95;
						}
						continue;
					case 187:
						flag25 = connectionId == 33;
						num3 = 82;
						continue;
					case 109:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5(butImportMDB, tbImportMDB_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 194;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 != 0)
						{
							num3 = 149;
						}
						continue;
					case 37:
						if (flag30)
						{
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 != 0)
							{
								num3 = 193;
							}
							continue;
						}
						goto case 179;
					case 58:
						if (flag28)
						{
							num3 = 59;
							continue;
						}
						goto case 217;
					case 76:
						if (!flag27)
						{
							num3 = 175;
							continue;
						}
						goto case 142;
					case 61:
						if (flag21)
						{
							num3 = 235;
							continue;
						}
						goto case 187;
					case 227:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboCapDeo, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 30;
						continue;
					case 169:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, tbCopy_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 182;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
						{
							num3 = 40;
						}
						continue;
					case 54:
						if (!flag3)
						{
							num3 = 137;
							continue;
						}
						goto case 125;
					case 67:
					case 105:
						flag18 = connectionId == 10;
						num3 = 75;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
						{
							num3 = 227;
						}
						continue;
					case 73:
					case 135:
						flag22 = connectionId == 26;
						num3 = 144;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
						{
							num3 = 23;
						}
						continue;
					case 20:
						if (!flag10)
						{
							num3 = 108;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 == 0)
							{
								num3 = 151;
							}
							continue;
						}
						goto case 165;
					case 119:
						data_tinhtoan = (DataGrid)target;
						num3 = 86;
						continue;
					case 69:
					case 175:
						flag7 = connectionId == 37;
						num3 = 212;
						continue;
					case 142:
						cboDacDiemKetCau = (ComboBox)target;
						num3 = 127;
						continue;
					case 16:
						if (!flag20)
						{
							num3 = 224;
							continue;
						}
						goto case 15;
					case 25:
					case 52:
						flag12 = connectionId == 5;
						num3 = 28;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 == 0)
						{
							num3 = 160;
						}
						continue;
					case 75:
						if (flag18)
						{
							num3 = 221;
							continue;
						}
						goto case 124;
					case 120:
						lblDacDiemKetCau = (TextBlock)target;
						num3 = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 == 0)
						{
							num3 = 211;
						}
						continue;
					case 60:
						flag17 = connectionId == 41;
						num3 = 218;
						continue;
					case 116:
						if (flag14)
						{
							num3 = 88;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 != 0)
							{
								num3 = 35;
							}
							continue;
						}
						goto case 83;
					case 197:
						flag11 = connectionId == 25;
						num3 = 161;
						continue;
					case 174:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, tbRun_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num = 146;
						break;
					case 126:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, mnuHELP_About_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 93;
						continue;
					case 30:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboCapDeo, cboCapDeo_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 220;
						continue;
					case 87:
						SkFCV2YkH4STRl7nNwT.a2IMAhKXy5(cboTinhThanhPho, cboTinhThanhPho_SelectionChanged, SkFCV2YkH4STRl7nNwT.Q2VY0w9oCQ);
						num3 = 213;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b != 0)
						{
							num3 = 188;
						}
						continue;
					case 153:
						flag13 = connectionId == 38;
						num3 = 29;
						continue;
					case 161:
						if (!flag11)
						{
							num = 135;
							break;
						}
						goto case 150;
					case 62:
					case 199:
						flag10 = connectionId == 39;
						num3 = 20;
						continue;
					case 130:
						if (!flag9)
						{
							num3 = 162;
							continue;
						}
						goto case 111;
					case 132:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, mnuFile_Open_Click, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num = 3;
						break;
					case 83:
						flag16 = connectionId == 23;
						num3 = 33;
						continue;
					case 235:
						txt_gamma = (TextBox)target;
						num3 = 192;
						continue;
					case 78:
						flag14 = connectionId == 22;
						num3 = 116;
						continue;
					case 91:
						if (!flag8)
						{
							num3 = 215;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef != 0)
							{
								num3 = 137;
							}
							continue;
						}
						goto case 155;
					case 103:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, butInfo_GiaToc, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 145;
						continue;
					case 212:
						if (flag7)
						{
							num3 = 94;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 == 0)
							{
								num3 = 38;
							}
							continue;
						}
						goto case 153;
					case 59:
						WY5tJSYvUKM1d1kS96U.a2IMAhKXy5((MenuItem)target, mnuFile_Open_Click, WY5tJSYvUKM1d1kS96U.WQ0Ynn3SwQ);
						num3 = 47;
						continue;
					case 193:
						qTlFWgYS4Pd0rNHJeRP.a2IMAhKXy5(cboLoaiNenDat, cbo_PreviewMouseWheel, qTlFWgYS4Pd0rNHJeRP.jwtYbTiPO7);
						num3 = 113;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef == 0)
						{
							num3 = 81;
						}
						continue;
					case 216:
						if (flag4)
						{
							num3 = 231;
							continue;
						}
						goto case 60;
					case 55:
						flag3 = connectionId == 1;
						num = 54;
						break;
					case 19:
						cdTUMIsIkl3PButKaBH.a2IMAhKXy5((Button)target, butInfo_LoaiPho, cdTUMIsIkl3PButKaBH.egksrT21F3);
						num3 = 72;
						continue;
					case 85:
						cboCapDeo = (ComboBox)target;
						num3 = 227;
						continue;
					case 215:
					case 223:
						flag2 = connectionId == 3;
						num3 = 234;
						continue;
					case 36:
						cboGamma = (ComboBox)target;
						num3 = 143;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b != 0)
						{
							num3 = 102;
						}
						continue;
					case 147:
						if (!flag)
						{
							num3 = 172;
							continue;
						}
						goto case 34;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 1225)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	void IComponentConnector.Connect(int connectionId, object target)
	{
		//ILSpy generated this explicit interface implementation from .override directive in System_Windows_Markup_IComponentConnector_Connect
		this.System_Windows_Markup_IComponentConnector_Connect(connectionId, target);
	}

	static MainWindow()
	{
		oMu6jVbdhHEH79DDhU.n8kD0qL3P();
	}

	internal static bool EGPB0tM8fyO00QnDd3Xj()
	{
		return k0TpuQM8GwVAeLnaJgof == null;
	}

	internal static MainWindow aK0T0VM8EQ5mKBLfaQnJ()
	{
		return k0TpuQM8GwVAeLnaJgof;
	}
}
