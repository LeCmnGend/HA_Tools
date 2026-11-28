using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using AoIBWWlDJbaf7LijnA;
using ETABSv1;
using KcsEtabsModal;
using UWxvxUSU2ZrCqT9K8B;

namespace EQL_2026;

internal sealed class EqlEtabsImport
{
	private sealed class DisplayOutputOptions
	{
		private bool UserBaseLocation;

		private double BaseX;

		private double BaseY;

		private double BaseZ;

		internal bool AllModes;

		private int StartMode;

		private int EndMode;

		private bool AllBucklingModes;

		private int StartBuckling;

		private int EndBuckling;

		private int MultistepStatic;

		private int NonlinearStatic;

		private int ModalHistory;

		private int DirectHistory;

		private int Combo;

		internal static DisplayOutputOptions XhdMpRMKGilAsn6wsC78;

		public DisplayOutputOptions()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 3;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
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

		internal static DisplayOutputOptions Read(cSapModel model)
		{
			int num = 1;
			DisplayOutputOptions result = default;
			DisplayOutputOptions displayOutputOptions = default;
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
								goto IL_012c;
							}
							break;
						case 2:
						case 3:
							return result;
						case 1:
							displayOutputOptions = new DisplayOutputOptions();
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 != 0)
							{
								num3 = 3;
							}
							continue;
						case 0:
							goto end_IL_0010;
							IL_012c:
							result = displayOutputOptions;
							num3 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				ModalSourceCatalog.Check(VNrwQQIYnl4KaB33n4o.a2IMAhKXy5(MUjfKSRiPopM9qNiyBd.a2IMAhKXy5(model, MUjfKSRiPopM9qNiyBd.DPmRxMFpkB), ref displayOutputOptions.UserBaseLocation, ref displayOutputOptions.BaseX, ref displayOutputOptions.BaseY, ref displayOutputOptions.BaseZ, ref displayOutputOptions.AllModes, ref displayOutputOptions.StartMode, ref displayOutputOptions.EndMode, ref displayOutputOptions.AllBucklingModes, ref displayOutputOptions.StartBuckling, ref displayOutputOptions.EndBuckling, ref displayOutputOptions.MultistepStatic, ref displayOutputOptions.NonlinearStatic, ref displayOutputOptions.ModalHistory, ref displayOutputOptions.DirectHistory, ref displayOutputOptions.Combo, VNrwQQIYnl4KaB33n4o.GbWItmW79f), oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-1358951997) ^ 0x3144F361 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc));
				num = 10;
			}
		}

		internal void Apply(cSapModel model, bool includeAllModes)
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
					goto IL_0036;
					IL_0021:
					if (num == 989)
					{
						break;
					}
					goto IL_0036;
					IL_0036:
					ModalSourceCatalog.Check(o5MrSGIiKk20iuSE2qZ.a2IMAhKXy5(MUjfKSRiPopM9qNiyBd.a2IMAhKXy5(model, MUjfKSRiPopM9qNiyBd.DPmRxMFpkB), UserBaseLocation, BaseX, BaseY, BaseZ, includeAllModes, StartMode, EndMode, AllBucklingModes, StartBuckling, EndBuckling, MultistepStatic, NonlinearStatic, ModalHistory, DirectHistory, Combo, o5MrSGIiKk20iuSE2qZ.X4QIxqxL3V), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857C76D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a));
					num2 = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		static DisplayOutputOptions()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool iQVUSwMKfojL81VGGAGC()
		{
			return XhdMpRMKGilAsn6wsC78 == null;
		}

		internal static DisplayOutputOptions aCK4xJMKEDTfdWp7ipyd()
		{
			return XhdMpRMKGilAsn6wsC78;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__1-0
	{
		public TaskCompletionSource<EqlMdbModel> $VB$Local_completion;

		public Window $VB$Local_owner;

		public Func<ModalSourceCatalog, ModalSourceChoice> $I1;

		private static _Closure$__1-0 kZxTA3MKgRuFK9HFINSh;

		public _Closure$__1-0()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d == 0)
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
		internal void _Lambda$__0()
		{
			int num = 2;
			int num4 = default;
			bool flag = default;
			cOAPI cOAPI2 = default;
			int num7 = default;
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
						num2 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
						return;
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
						cHelper cHelper2 = new Helper();
						int num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 == 0)
						{
							num3 = 6;
						}
						while (true)
						{
							int num5;
							switch (num3)
							{
							case 0:
								return;
							default:
								if (num4 != 12)
								{
									if (num4 == 992)
									{
										goto IL_0090;
									}
									goto case 4;
								}
								flag = cOAPI2 == null;
								num3 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a == 0)
								{
									num3 = 5;
								}
								break;
							case 1:
								if (!flag)
								{
									num5 = 3;
									goto IL_008c;
								}
								goto case 2;
							case 4:
								cOAPI2 = WWO2lpIOdX6MSnlAdWP.a2IMAhKXy5(cHelper2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857C7AF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a), WWO2lpIOdX6MSnlAdWP.bqWIAGvyAH);
								num5 = 12;
								goto IL_008c;
							case 2:
								throw new InvalidOperationException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB058C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc));
							case 3:
								{
									$VB$Local_completion.SetResult(ReadModel(xLsN00IIlS0ZA6p5NdD.a2IMAhKXy5(cOAPI2, xLsN00IIlS0ZA6p5NdD.S4PIrkTZpB), [SpecialName] (ModalSourceCatalog catalog) =>
									{
										int num8 = 2;
										ModalSourceChoice result = default;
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
														goto end_IL_0014;
													}
													goto case 0;
												case 0:
												case 1:
													return result;
												case 2:
													result = ModalSourcePicker.SelectSource(catalog, $VB$Local_owner);
													num9 = 0;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 != 0)
													{
														num9 = 1;
													}
													break;
												}
												continue;
												end_IL_0014:
												break;
											}
										}
									}));
									num3 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
									{
										num3 = 7;
									}
									break;
								}
								IL_0090:
								num3 = num4;
								break;
								IL_008c:
								num4 = num5;
								goto IL_0090;
							}
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num6 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 != 0)
						{
							num6 = 0;
						}
						while (true)
						{
							switch (num6)
							{
							case 2:
								return;
							default:
								if (num7 != 10)
								{
									if (num7 == 990)
									{
										goto IL_0231;
									}
									goto case 0;
								}
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num6 = 2;
								break;
							case 0:
								LogFailure(ex2);
								num6 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
								{
									num6 = 7;
								}
								break;
							case 1:
								{
									$VB$Local_completion.SetException(ex2);
									num7 = 10;
									goto IL_0231;
								}
								IL_0231:
								num6 = num7;
								break;
							}
						}
					}
				}
			}
		}

		[SpecialName]
		internal ModalSourceChoice _Lambda$__1(ModalSourceCatalog catalog)
		{
			int num = 2;
			ModalSourceChoice result = default;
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
						result = ModalSourcePicker.SelectSource(catalog, $VB$Local_owner);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 != 0)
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

		static _Closure$__1-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool DVdxXKMKmOlXGGuwnYQg()
		{
			return kZxTA3MKgRuFK9HFINSh == null;
		}

		internal static _Closure$__1-0 ajK6aPMK8ltGagGon4gq()
		{
			return kZxTA3MKgRuFK9HFINSh;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__5-0
	{
		public DataColumn $VB$Local_column;

		private static _Closure$__5-0 KWNM10MKcNubwEV7L7o9;

		public _Closure$__5-0(_Closure$__5-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 8;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 != 0)
			{
				num = 1;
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
				case 2:
					$VB$Local_column = arg0.$VB$Local_column;
					num = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f == 0)
					{
						num = 6;
					}
					continue;
				case 1:
					break;
				case 0:
					return;
				}
				if (arg0 != null)
				{
					num = 2;
					continue;
				}
				break;
			}
		}

		[SpecialName]
		internal bool _Lambda$__0(string field)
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
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return result;
					case 1:
						result = cI0ZbCwkwGagGoDHF7K.a2IMAhKXy5(field, aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5($VB$Local_column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86), StringComparison.OrdinalIgnoreCase, cI0ZbCwkwGagGoDHF7K.kmnw0hDXbk);
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f == 0)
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

		static _Closure$__5-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool h3MFJRMK1KyDbSHFPxTF()
		{
			return KWNM10MKcNubwEV7L7o9 == null;
		}

		internal static _Closure$__5-0 ssbD0UMKKttiHsXkIgLJ()
		{
			return KWNM10MKcNubwEV7L7o9;
		}
	}

	private static EqlEtabsImport IMuesTM8hZyrJfqH0NWe;

	public EqlEtabsImport()
	{
		oMu6jVbdhHEH79DDhU.u1hOixwpQ();
		gttro5yuWySr2hbdEM.kAA5ah4jrN0();
		base..ctor();
		int num = 0;
		if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 != 0)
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

	internal static Task<EqlMdbModel> ReadAsync(Window owner)
	{
		int num = 1;
		_Closure$__1-0 obj = default;
		Thread thread = default;
		Task<EqlMdbModel> task = default;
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
						if (num2 == 15)
						{
							obj.$VB$Local_owner = owner;
							num3 = 7;
							continue;
						}
						goto end_IL_0014;
					case 0:
						N81Eb4l2N29WOJQsafj.a2IMAhKXy5(thread, true, N81Eb4l2N29WOJQsafj.vaLld3kRta);
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1 == 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
					case 6:
						return task;
					case 1:
						break;
					case 4:
						task = obj.$VB$Local_completion.Task;
						num3 = 6;
						continue;
					case 8:
						J4l6lLlDVvA5fYfNlTE.a2IMAhKXy5(thread, J4l6lLlDVvA5fYfNlTE.JLulqiCNqD);
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 == 0)
						{
							num3 = 4;
						}
						continue;
					case 7:
						obj.$VB$Local_completion = new TaskCompletionSource<EqlMdbModel>(TaskCreationOptions.RunContinuationsAsynchronously);
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 != 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						q9FdFOl3dlYnAZgIRQA.a2IMAhKXy5(thread, ApartmentState.STA, q9FdFOl3dlYnAZgIRQA.sx1lHyddts);
						num3 = 8;
						continue;
					case 3:
						thread = new Thread(obj._Lambda$__0);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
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
			while (num2 == 996);
			obj = new _Closure$__1-0();
			num = 15;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b == 0)
			{
				num = 4;
			}
		}
	}

	private static void LogFailure(Exception failure)
	{
		int num = 1;
		int num5 = default;
		string text3 = default;
		int num7 = default;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					return;
				case 0:
					try
					{
						string text = CtGjhLlBnq6rDOcopB9.a2IMAhKXy5(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x206328FF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C94F27 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458C18C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e), CtGjhLlBnq6rDOcopB9.pxglTkMoHh);
						int num3 = 2;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num5 == 10)
								{
									return;
								}
								if (num5 == 990)
								{
									goto IL_00b9;
								}
								goto case 1;
							case 2:
								e3Xtd3lygZ3pVEyT9Lb.a2IMAhKXy5(text, e3Xtd3lygZ3pVEyT9Lb.Qc9l7oAOdG);
								num3 = 10;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 != 0)
								{
									num3 = 0;
								}
								break;
							case 1:
							{
								string text4 = text3;
								string[] array = new string[5];
								DateTime dateTime = ESUypIRwMnFrjHAX4FT.a2IMAhKXy5(ESUypIRwMnFrjHAX4FT.oKyR5X7pYg);
								array[0] = uwvpLQRoVnQd7DNcgBj.a2IMAhKXy5(ref dateTime, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8D365 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f), ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), uwvpLQRoVnQd7DNcgBj.wphRMu2tkC);
								array[1] = sSk568Rp1At6qOBqpMa.a2IMAhKXy5(sSk568Rp1At6qOBqpMa.QWyRWCLj62);
								array[2] = DcWdnHMmfdYmJAv2aI9.a2IMAhKXy5(failure, DcWdnHMmfdYmJAv2aI9.R3rM88hdKp);
								array[3] = sSk568Rp1At6qOBqpMa.a2IMAhKXy5(sSk568Rp1At6qOBqpMa.QWyRWCLj62);
								array[4] = sSk568Rp1At6qOBqpMa.a2IMAhKXy5(sSk568Rp1At6qOBqpMa.QWyRWCLj62);
								WbwobFRFncnNsURoIXi.a2IMAhKXy5(text4, GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(array, GNQEZxlksBaXHGNPb3E.NIol0wL48A), WbwobFRFncnNsURoIXi.YfBRl9foqh);
								int num4 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 != 0)
								{
									num4 = 10;
								}
								num5 = num4;
								goto IL_00b9;
							}
							case 0:
								{
									string text2 = oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D35ED ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239);
									DateTime dateTime = oWQyRBlQxaCfJT9Zfms.a2IMAhKXy5(oWQyRBlQxaCfJT9Zfms.zMjlzvOgDI);
									text3 = A2bEXtwE6DWhs5NkKsa.a2IMAhKXy5(text, Niq57rMycE4JFdwxcJa.a2IMAhKXy5(text2, uwvpLQRoVnQd7DNcgBj.a2IMAhKXy5(ref dateTime, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406E122 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), uwvpLQRoVnQd7DNcgBj.wphRMu2tkC), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC7E08 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111), Niq57rMycE4JFdwxcJa.LEeM75EXwO), A2bEXtwE6DWhs5NkKsa.bbZwg2aM7T);
									num3 = 1;
									break;
								}
								IL_00b9:
								num3 = num5;
								break;
							}
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						int num6 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f != 0)
						{
							num6 = 0;
						}
						while (true)
						{
							switch (num6)
							{
							case 1:
								return;
							default:
								if (num7 != 989)
								{
									return;
								}
								num6 = num7;
								break;
							case 0:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num6 = 4;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
								{
									num6 = 1;
								}
								break;
							}
						}
					}
				case 1:
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae != 0)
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

	internal static EqlMdbModel ReadModel(cSapModel model, Func<ModalSourceCatalog, ModalSourceChoice> choose)
	{
		int num = 20;
		bool flag6 = default;
		string text2 = default;
		EqlMdbModel result = default;
		DisplayOutputOptions displayOutputOptions = default;
		string[] array2 = default;
		ModalSourceCatalog modalSourceCatalog = default;
		ModalSourceChoice modalSourceChoice = default;
		bool flag = default;
		int num4 = default;
		bool flag5 = default;
		int num9 = default;
		bool flag4 = default;
		EqlMdbModel eqlMdbModel = default;
		string text = default;
		string[] array3 = default;
		int num7 = default;
		DataTable dataTable2 = default;
		DataTable dataTable = default;
		DataSet dataSet = default;
		bool flag3 = default;
		bool flag2 = default;
		int num12 = default;
		eUnits eUnits2 = default;
		int num14 = default;
		int num16 = default;
		int num18 = default;
		int num20 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num5;
					string[] array;
					switch (num3)
					{
					default:
						if (num2 != 31)
						{
							if (num2 == 1012)
							{
								goto end_IL_0014;
							}
							goto case 18;
						}
						if (!flag6)
						{
							text2 = kqECnsRYHlyZd0TyNds.a2IMAhKXy5(model, true, kqECnsRYHlyZd0TyNds.HvcRt5I3Pe);
							num3 = 23;
							continue;
						}
						num3 = 10;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
						{
							num3 = 2;
						}
						continue;
					case 6:
						result = null;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 != 0)
						{
							num3 = 13;
						}
						continue;
					case 20:
						break;
					case 14:
						displayOutputOptions = DisplayOutputOptions.Read(model);
						num3 = 8;
						continue;
					case 4:
						array2 = null;
						num3 = 12;
						continue;
					case 1:
						modalSourceCatalog.Validate(modalSourceChoice);
						num3 = 4;
						continue;
					case 24:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 1;
					case 2:
						if (num4 > 0)
						{
							num3 = 18;
							continue;
						}
						num5 = 0;
						goto IL_0bb5;
					case 0:
					case 22:
						return result;
					case 23:
						modalSourceCatalog = ModalSourceCatalog.Read(model);
						num3 = 13;
						continue;
					case 5:
						if (num4 < 0)
						{
							num3 = 7;
							continue;
						}
						goto case 2;
					case 11:
						num5 = ((array2.Length < num4) ? 1 : 0);
						goto IL_0bb5;
					case 16:
						if (!flag5)
						{
							num3 = 19;
							continue;
						}
						goto case 9;
					case 10:
						throw new InvalidOperationException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E671A11 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb));
					case 12:
						ModalSourceCatalog.Check(egGPpYROOnSB0Uiq3NX.a2IMAhKXy5(MUjfKSRiPopM9qNiyBd.a2IMAhKXy5(model, MUjfKSRiPopM9qNiyBd.DPmRxMFpkB), ref num4, ref array2, egGPpYROOnSB0Uiq3NX.pONRAqeMcx), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA7F71 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147));
						num3 = 5;
						continue;
					case 8:
						try
						{
							ModalSourceCatalog.Check(k9owXnRe8H9usjt5Nud.a2IMAhKXy5(model, eUnits.N_mm_C, k9owXnRe8H9usjt5Nud.FmwRhNTv8E), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F955D1F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02));
							int num6 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 != 0)
							{
								num6 = 3;
							}
							while (true)
							{
								int num10;
								int num8;
								switch (num6)
								{
								default:
									switch (num9)
									{
									case 1013:
										break;
									default:
										goto end_IL_029b;
									case 33:
										displayOutputOptions.Apply(model, includeAllModes: true);
										num6 = 22;
										continue;
									}
									goto IL_0297;
								case 0:
									if (flag4)
									{
										num6 = 27;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 == 0)
										{
											num6 = 1;
										}
										continue;
									}
									result = eqlMdbModel;
									num6 = 19;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
									{
										num6 = 18;
									}
									continue;
								case 24:
									num10 = ((!cI0ZbCwkwGagGoDHF7K.a2IMAhKXy5(text2, kqECnsRYHlyZd0TyNds.a2IMAhKXy5(model, true, kqECnsRYHlyZd0TyNds.HvcRt5I3Pe), StringComparison.OrdinalIgnoreCase, cI0ZbCwkwGagGoDHF7K.kmnw0hDXbk)) ? 1 : 0);
									break;
								case 23:
									text = array3[num7];
									num6 = 12;
									continue;
								case 25:
									Jq5XCCRv0qZ5ikOs0hQ.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable2, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406DE42 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), Jq5XCCRv0qZ5ikOs0hQ.hLNRna9Gbe);
									num6 = 15;
									continue;
								case 6:
									ConvertUnits(model, dataTable);
									num8 = 16;
									goto IL_0293;
								case 5:
									num7 = 0;
									num6 = 7;
									continue;
								case 14:
									dataTable = modalSourceCatalog.FilterMass(dataTable, modalSourceChoice);
									num6 = 6;
									continue;
								case 1:
									throw new InvalidOperationException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67F362 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162));
								case 2:
									Dqeq9klwAJGj29fl3o2.a2IMAhKXy5(zaRFIkloKdgtt0TsNxs.a2IMAhKXy5(dataSet, zaRFIkloKdgtt0TsNxs.H6OlMduwff), dataTable2, Dqeq9klwAJGj29fl3o2.IqWl5J8xRK);
									num6 = 21;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 == 0)
									{
										num6 = 18;
									}
									continue;
								case 15:
									FtqE6iRSMJi42Ci6QHj.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(dataTable2, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), new object[2]
									{
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x36C6F6E9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x270532A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4)
									}, FtqE6iRSMJi42Ci6QHj.IGeRbtrSM9);
									num6 = 2;
									continue;
								case 3:
									dataTable2 = new DataTable(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D0625 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239));
									num6 = 14;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d3355a915c364373bd13d10898bc1442 == 0)
									{
										num6 = 13;
									}
									continue;
								case 20:
									if (!flag3)
									{
										num6 = 11;
										continue;
									}
									goto case 23;
								case 10:
									if (bqu84pRRPGL2hT9QHOb.a2IMAhKXy5(model, bqu84pRRPGL2hT9QHOb.cDIRsw6eff))
									{
										num6 = 24;
										continue;
									}
									num10 = 1;
									break;
								case 8:
								{
									cDatabaseTables cDatabaseTables2 = MUjfKSRiPopM9qNiyBd.a2IMAhKXy5(model, MUjfKSRiPopM9qNiyBd.DPmRxMFpkB);
									string[] array4 = new string[1] { modalSourceChoice.ModalCase };
									ModalSourceCatalog.Check(LEbAJERV3UsvPRaIIcM.a2IMAhKXy5(cDatabaseTables2, ref array4, LEbAJERV3UsvPRaIIcM.j6KRJsnfA0), XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458C314 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e), modalSourceChoice.ModalCase, XCx3NZM3KfruNCufhWY.WN8MHSm39V));
									num8 = 33;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 != 0)
									{
										num8 = 16;
									}
									goto IL_0293;
								}
								case 4:
									num7 = checked(num7 + 1);
									num6 = 9;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 != 0)
									{
										num6 = 13;
									}
									continue;
								case 11:
									eqlMdbModel = EqlMdbReader.Read(dataSet, modalSourceChoice.ModalCase);
									num6 = 10;
									continue;
								case 7:
								case 9:
									flag3 = num7 < array3.Length;
									num6 = 20;
									continue;
								case 19:
									flag2 = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x36C6C823 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
									num6 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 != 0)
									{
										num6 = 17;
									}
									continue;
								case 21:
									array3 = new string[6]
									{
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA8826E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D091B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A5C5F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8EE2D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C2FA311 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a),
										oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8EEAF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f)
									};
									num6 = 5;
									continue;
								case 22:
									dataSet = new DataSet();
									num6 = 3;
									continue;
								case 13:
									Jq5XCCRv0qZ5ikOs0hQ.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(dataTable2, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42685556 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), Jq5XCCRv0qZ5ikOs0hQ.hLNRna9Gbe);
									num6 = 8;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 == 0)
									{
										num6 = 25;
									}
									continue;
								case 16:
									Dqeq9klwAJGj29fl3o2.a2IMAhKXy5(zaRFIkloKdgtt0TsNxs.a2IMAhKXy5(dataSet, zaRFIkloKdgtt0TsNxs.H6OlMduwff), dataTable, Dqeq9klwAJGj29fl3o2.IqWl5J8xRK);
									num6 = 4;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
									{
										num6 = 8;
									}
									continue;
								case 17:
									if (flag2)
									{
										num6 = 14;
										continue;
									}
									goto case 6;
								case 12:
									dataTable = ModalSourceCatalog.ReadTable(model, text);
									num6 = 19;
									continue;
								case 18:
									goto end_IL_029b;
									IL_0293:
									num9 = num8;
									goto IL_0297;
									IL_0297:
									num6 = num9;
									continue;
								}
								flag4 = (byte)num10 != 0;
								num6 = 7;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f != 0)
								{
									num6 = 0;
								}
								continue;
								end_IL_029b:
								break;
							}
						}
						finally
						{
							int num11 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 == 0)
							{
								num11 = 0;
							}
							while (true)
							{
								switch (num11)
								{
								default:
									if (num12 == 989)
									{
										goto IL_0888;
									}
									break;
								case 0:
									break;
								case 1:
									goto end_IL_088c;
								}
								try
								{
									ModalSourceCatalog.Check(k9owXnRe8H9usjt5Nud.a2IMAhKXy5(model, eUnits2, k9owXnRe8H9usjt5Nud.FmwRhNTv8E), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59BEBE2F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f));
									int num13 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 != 0)
									{
										num13 = 0;
									}
									while (true)
									{
										switch (num13)
										{
										default:
											if (num14 == 988)
											{
												num13 = num14;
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
									int num15 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 != 0)
									{
										num15 = 5;
									}
									while (true)
									{
										switch (num15)
										{
										default:
											if (num16 == 989)
											{
												goto IL_095d;
											}
											break;
										case 1:
											break;
										case 0:
											goto end_IL_0961;
										}
										try
										{
											cDatabaseTables cDatabaseTables3 = MUjfKSRiPopM9qNiyBd.a2IMAhKXy5(model, MUjfKSRiPopM9qNiyBd.DPmRxMFpkB);
											string[] array4 = ((array2.Length == 0) ? new string[1] { "" } : array2);
											ModalSourceCatalog.Check(LEbAJERV3UsvPRaIIcM.a2IMAhKXy5(cDatabaseTables3, ref array4, LEbAJERV3UsvPRaIIcM.j6KRJsnfA0), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C48163 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910));
											int num17 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
											{
												num17 = 6;
											}
											while (true)
											{
												switch (num17)
												{
												default:
													if (num18 == 988)
													{
														num17 = num18;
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
											displayOutputOptions.Apply(model, displayOutputOptions.AllModes);
											int num19 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
											{
												num19 = 0;
											}
											while (true)
											{
												switch (num19)
												{
												default:
													if (num20 == 988)
													{
														num19 = num20;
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
										IL_095d:
										num15 = num16;
										continue;
										end_IL_0961:
										break;
									}
								}
								break;
								IL_0888:
								num11 = num12;
								continue;
								end_IL_088c:
								break;
							}
						}
						goto case 0;
					case 18:
						if (array2 == null)
						{
							num3 = 15;
							continue;
						}
						goto case 11;
					case 17:
						flag = modalSourceChoice == null;
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 != 0)
						{
							num3 = 24;
						}
						continue;
					case 3:
						eUnits2 = KlYOyWRIakNk5S6vh8g.a2IMAhKXy5(model, KlYOyWRIakNk5S6vh8g.HeGRrmvPGV);
						num3 = 14;
						continue;
					case 13:
						modalSourceChoice = choose(modalSourceCatalog);
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 != 0)
						{
							num3 = 0;
						}
						continue;
					case 15:
						num5 = 1;
						goto IL_0bb5;
					case 7:
						num5 = 1;
						goto IL_0bb5;
					case 9:
						throw new InvalidOperationException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033D184 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8));
					case 19:
						array = array2;
						if (array != null)
						{
							goto IL_0c06;
						}
						num3 = 21;
						continue;
					case 21:
						{
							array = new string[0];
							goto IL_0c06;
						}
						IL_0c06:
						array2 = array.Take(num4).ToArray();
						num3 = 3;
						continue;
						IL_0bb5:
						flag5 = (byte)num5 != 0;
						num3 = 16;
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
			flag6 = !bqu84pRRPGL2hT9QHOb.a2IMAhKXy5(model, bqu84pRRPGL2hT9QHOb.cDIRsw6eff);
			num = 31;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
			{
				num = 7;
			}
		}
	}

	private static void ConvertUnits(cSapModel model, DataTable table)
	{
		int num = 32;
		string[] array2 = default;
		int num17 = default;
		string[] source2 = default;
		string[] array = default;
		string text = default;
		string[] array4 = default;
		bool flag7 = default;
		string[] source = default;
		bool[] array5 = default;
		int num20 = default;
		string[] array3 = default;
		IEnumerator enumerator = default;
		int num7 = default;
		IEnumerator enumerator2 = default;
		int num12 = default;
		bool flag6 = default;
		DataRow dataRow = default;
		bool flag5 = default;
		_Closure$__5-0 obj = default;
		decimal num11 = default;
		decimal num8 = default;
		int num15 = default;
		int num9 = default;
		bool flag2 = default;
		bool flag4 = default;
		bool flag3 = default;
		bool flag = default;
		int num19 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num21;
					switch (num3)
					{
					default:
						if (num2 != 43)
						{
							if (num2 == 1024)
							{
								goto end_IL_0014;
							}
							goto case 24;
						}
						goto case 1;
					case 21:
						if (array2 != null)
						{
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
							{
								num3 = 30;
							}
							continue;
						}
						goto case 2;
					case 1:
					case 10:
					case 12:
					case 16:
					case 29:
						array2 = null;
						num3 = 7;
						continue;
					case 18:
						if (array2.Length < num17)
						{
							num3 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 != 0)
							{
								num3 = 37;
							}
							continue;
						}
						goto case 25;
					case 36:
						source2 = new string[2]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857B4B5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D889B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c)
						};
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8 == 0)
						{
							num3 = 39;
						}
						continue;
					case 17:
						return;
					case 11:
						source2 = new string[2]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52094A7D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9F265 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba)
						};
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f == 0)
						{
							num3 = 16;
						}
						continue;
					case 24:
						array = null;
						num3 = 26;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
						{
							num3 = 26;
						}
						continue;
					case 5:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C46481 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 39;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
							{
								num3 = 17;
							}
							continue;
						}
						goto case 11;
					case 23:
						source2 = new string[4]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9CEDD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3F9BC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2CE60 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA4719 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147)
						};
						num3 = 17;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
						{
							num3 = 12;
						}
						continue;
					case 8:
						return;
					case 9:
						return;
					case 20:
						throw new InvalidOperationException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A63DF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8), NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(table, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws), oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-1358951997) ^ 0x2A5D2F25 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 30:
						if (array == null)
						{
							num = 19;
							break;
						}
						goto case 18;
					case 14:
						if (num17 >= 1)
						{
							num3 = 21;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
							{
								num3 = 21;
							}
							continue;
						}
						goto case 2;
					case 34:
						array4 = null;
						num3 = 24;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
						{
							num3 = 42;
						}
						continue;
					case 13:
						text = NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(table, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws);
						num3 = 33;
						continue;
					case 6:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x48AD5FD3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 4;
							continue;
						}
						goto case 23;
					case 32:
						source2 = new string[0];
						num3 = 31;
						continue;
					case 3:
						source2 = new string[4]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4384636 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D8EA7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC5B48 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C4BDC1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910)
						};
						num = 10;
						break;
					case 35:
						num3 = (flag7 ? 20 : 22);
						continue;
					case 33:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-2002623033 ^ -2134586746 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 15;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec != 0)
							{
								num3 = 24;
							}
							continue;
						}
						goto case 3;
					case 0:
						source = new string[2]
						{
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B4667 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74),
							oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54338975 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951)
						};
						num = 39;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 != 0)
						{
							num = 43;
						}
						break;
					case 28:
						source2 = new string[1] { oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42686F52 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76) };
						num3 = 29;
						continue;
					case 26:
						array5 = null;
						num3 = 27;
						continue;
					case 15:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC58F6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 28;
					case 27:
						ModalSourceCatalog.Check(UAVDhRRkXH3dMFDunnf.a2IMAhKXy5(MUjfKSRiPopM9qNiyBd.a2IMAhKXy5(model, MUjfKSRiPopM9qNiyBd.DPmRxMFpkB), NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(table, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws), ref num20, ref num17, ref array2, ref array3, ref array4, ref array, ref array5, UAVDhRRkXH3dMFDunnf.j4IR04de9S), XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x76396E8F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(table, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
						num3 = 14;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
						{
							num3 = 10;
						}
						continue;
					case 31:
						source = new string[0];
						num3 = 13;
						continue;
					case 7:
						array3 = null;
						num3 = 34;
						continue;
					case 22:
						try
						{
							enumerator = npSoSrR46wEPdXEfXM4.a2IMAhKXy5(rQJorklGxE4S1jHN2vA.a2IMAhKXy5(table, rQJorklGxE4S1jHN2vA.rrTlf9kKB9), npSoSrR46wEPdXEfXM4.wSvRPnbKr5);
							int num4 = 17;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 == 0)
							{
								num4 = 16;
							}
							while (true)
							{
								int num5;
								int num16;
								int num6;
								switch (num4)
								{
								case 13:
									return;
								default:
									if (num7 != 25)
									{
										if (num7 == 1005)
										{
											goto IL_07ac;
										}
										goto case 16;
									}
									try
									{
										enumerator2 = naMcdGlvxqRY7nliVU6.a2IMAhKXy5(nMlBLnlpJ44dLuQYgVp.a2IMAhKXy5(table, nMlBLnlpJ44dLuQYgVp.VVslWkqUFn), naMcdGlvxqRY7nliVU6.LiWlnJyP3X);
										int num10 = 3;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_33c333503f094b9294e15880938ece83 == 0)
										{
											num10 = 3;
										}
										while (true)
										{
											switch (num10)
											{
											default:
												if (num12 != 14)
												{
													if (num12 != 994)
													{
														break;
													}
													goto IL_09a2;
												}
												if (!flag6)
												{
													num10 = 2;
													continue;
												}
												goto case 0;
											case 0:
												dataRow = (DataRow)rJkIPJlSg8vNi5GGgtf.a2IMAhKXy5(enumerator2, rJkIPJlSg8vNi5GGgtf.Iahlbe6aFS);
												num10 = 4;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1 != 0)
												{
													num10 = 5;
												}
												continue;
											case 1:
											case 3:
												flag6 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator2, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
												num12 = 14;
												goto IL_09a2;
											case 4:
											{
												if (flag5)
												{
													num10 = 6;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 != 0)
													{
														num10 = 4;
													}
													continue;
												}
												DataRow dataRow2 = dataRow;
												DataColumn dataColumn = obj.$VB$Local_column;
												decimal num13 = vM8cijlY1EsPtI8mWn2.a2IMAhKXy5(num11, num8, vM8cijlY1EsPtI8mWn2.kJ7lthJvZy);
												EvUcIYREPfjmU2F7OKu.a2IMAhKXy5(dataRow2, dataColumn, pEM7IZRGa3KZvVGQpHR.a2IMAhKXy5(ref num13, ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), pEM7IZRGa3KZvVGQpHR.Dd0RfglMbs), EvUcIYREPfjmU2F7OKu.vUcRggL0Zo);
												num10 = 13;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e != 0)
												{
													num10 = 1;
												}
												continue;
											}
											case 6:
												throw new InvalidOperationException(GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[5]
												{
													oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42685BD2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76),
													NCjiOelC3LPLjxvXN2y.a2IMAhKXy5(table, NCjiOelC3LPLjxvXN2y.fIDlaVe3Ws),
													oMu6jVbdhHEH79DDhU.iX38Xvt6D(-577369487 ^ -1489710231 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394),
													aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5(obj.$VB$Local_column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86),
													oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4268791C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76)
												}, GNQEZxlksBaXHGNPb3E.NIol0wL48A));
											case 5:
												flag5 = !nHehK9l9QopFaQZutoF.a2IMAhKXy5(ODpjQ7pcGe5LmP9NU7Y.a2IMAhKXy5(pIOjIbRC7gLEn0BXpHL.a2IMAhKXy5(dataRow, obj.$VB$Local_column, pIOjIbRC7gLEn0BXpHL.sJHRamm9Ch), ODpjQ7pcGe5LmP9NU7Y.eRcp1P3JCM), NumberStyles.Float, ryk8GnwZxICNhaGkur5.a2IMAhKXy5(ryk8GnwZxICNhaGkur5.xhnwLnhEjE), ref num11, nHehK9l9QopFaQZutoF.sFUlu3Vn91);
												num10 = 4;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
												{
													num10 = 9;
												}
												continue;
											case 2:
												break;
												IL_09a2:
												num10 = num12;
												continue;
											}
											break;
										}
									}
									finally
									{
										int num14;
										if (!(enumerator2 is IDisposable))
										{
											num14 = 3;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910 != 0)
											{
												num14 = 2;
											}
											goto IL_0c1e;
										}
										goto IL_0c66;
										IL_0c1e:
										while (true)
										{
											switch (num14)
											{
											default:
												if (num15 == 990)
												{
													goto IL_0c1a;
												}
												goto end_IL_0c1e;
											case 2:
												goto end_IL_0c1e;
											case 0:
												break;
											case 1:
												goto end_IL_0c1e;
											}
											goto IL_0c66;
											IL_0c1a:
											num14 = num15;
											continue;
											end_IL_0c1e:
											break;
										}
										goto end_IL_0be1;
										IL_0c66:
										bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator2 as IDisposable, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
										num14 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 == 0)
										{
											num14 = 4;
										}
										goto IL_0c1e;
										end_IL_0be1:;
									}
									goto case 9;
								case 0:
									num5 = ((num9 >= num17) ? 1 : 0);
									goto IL_0e23;
								case 16:
									if (num9 < 0)
									{
										num4 = 6;
										continue;
									}
									goto case 0;
								case 15:
									if (!flag2)
									{
										num4 = 19;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 == 0)
										{
											num4 = 4;
										}
										continue;
									}
									goto case 11;
								case 8:
									num16 = ((!source2.Contains(aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5(obj.$VB$Local_column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86), FoURObweibLOH6Ue0E5.a2IMAhKXy5(FoURObweibLOH6Ue0E5.QW5whv2Fxc))) ? 1 : 0);
									break;
								case 3:
									if (!flag4)
									{
										num4 = 19;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 != 0)
										{
											num4 = 8;
										}
										continue;
									}
									num16 = 0;
									break;
								case 5:
									num9 = Array.FindIndex(array2, obj._Lambda$__0);
									num4 = 10;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff != 0)
									{
										num4 = 16;
									}
									continue;
								case 14:
									obj = new _Closure$__5-0(obj);
									num4 = 12;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 != 0)
									{
										num4 = 19;
									}
									continue;
								case 11:
									throw new InvalidOperationException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-541948078) ^ 0x394110E0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5(obj.$VB$Local_column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13F1B6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
								case 4:
									num8 = UnitFactor(array[num9], flag4);
									num6 = 25;
									goto IL_07a8;
								case 9:
								case 10:
								case 17:
									flag3 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
									num4 = 3;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 != 0)
									{
										num4 = 7;
									}
									continue;
								case 2:
									flag4 = source.Contains(aOEUEbR66hQ8iJsRTqn.a2IMAhKXy5(obj.$VB$Local_column, aOEUEbR66hQ8iJsRTqn.MO4RUxpG86), FoURObweibLOH6Ue0E5.a2IMAhKXy5(FoURObweibLOH6Ue0E5.QW5whv2Fxc));
									num4 = 22;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 != 0)
									{
										num4 = 3;
									}
									continue;
								case 12:
									obj.$VB$Local_column = (DataColumn)rJkIPJlSg8vNi5GGgtf.a2IMAhKXy5(enumerator, rJkIPJlSg8vNi5GGgtf.Iahlbe6aFS);
									num4 = 2;
									continue;
								case 7:
									if (!flag3)
									{
										num4 = 13;
										continue;
									}
									goto case 14;
								case 1:
									if (flag)
									{
										num4 = 7;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
										{
											num4 = 9;
										}
										continue;
									}
									goto case 5;
								case 6:
									{
										num5 = 1;
										goto IL_0e23;
									}
									IL_0e23:
									flag2 = (byte)num5 != 0;
									num6 = 15;
									goto IL_07a8;
									IL_07a8:
									num7 = num6;
									goto IL_07ac;
									IL_07ac:
									num4 = num7;
									continue;
								}
								flag = (byte)num16 != 0;
								num4 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d != 0)
								{
									num4 = 11;
								}
							}
						}
						finally
						{
							int num18;
							if (!(enumerator is IDisposable))
							{
								num18 = 2;
								goto IL_0e5c;
							}
							goto IL_0ea4;
							IL_0ea4:
							bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator as IDisposable, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
							num18 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 == 0)
							{
								num18 = 0;
							}
							goto IL_0e5c;
							IL_0e5c:
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 == 990)
									{
										goto IL_0e58;
									}
									goto end_IL_0e5c;
								case 2:
									goto end_IL_0e5c;
								case 1:
									break;
								case 0:
									goto end_IL_0e5c;
								}
								goto IL_0ea4;
								IL_0e58:
								num18 = num19;
								continue;
								end_IL_0e5c:
								break;
							}
						}
					case 4:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7639515F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 5;
							continue;
						}
						goto case 36;
					case 25:
						num21 = ((array.Length < num17) ? 1 : 0);
						goto IL_0f3f;
					case 2:
					case 19:
						{
							num21 = 1;
							goto IL_0f3f;
						}
						IL_0f3f:
						flag7 = (byte)num21 != 0;
						num3 = 24;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
						{
							num3 = 35;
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

	internal static decimal UnitFactor(string unit, bool mass)
	{
		int num = 12;
		uint num4 = default;
		decimal result = default;
		string text2 = default;
		decimal num5 = default;
		bool flag = default;
		Match match = default;
		string text3 = default;
		bool flag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					string text;
					switch (num3)
					{
					default:
						if (num2 != 193)
						{
							if (num2 == 1174)
							{
								goto end_IL_0014;
							}
							goto case 144;
						}
						goto case 24;
					case 5:
						if (num4 > 1079910103)
						{
							num3 = 168;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a != 0)
							{
								num3 = 103;
							}
							continue;
						}
						goto case 80;
					case 38:
					case 50:
						result = 304.8m;
						num3 = 130;
						continue;
					case 94:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42685AD2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 42;
							continue;
						}
						goto case 22;
					case 13:
					case 165:
						num5 = 4.4482216152605m;
						num = 149;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 != 0)
						{
							num = 193;
						}
						break;
					case 159:
						if (num4 != 2685287677u)
						{
							num3 = 9;
							continue;
						}
						goto case 94;
					case 148:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1481754531 ^ -982861968 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 177;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
							{
								num3 = 17;
							}
							continue;
						}
						goto case 0;
					case 99:
						if (num4 != 2635123838u)
						{
							num3 = 139;
							continue;
						}
						goto case 102;
					case 103:
					case 152:
						if (num4 != 1094514636)
						{
							num3 = 107;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 186;
					case 22:
					case 177:
						result = 1000m;
						num3 = 23;
						continue;
					case 57:
						flag = GIybUiFvIVD66AWXAWM.a2IMAhKXy5(match, GIybUiFvIVD66AWXAWM.PlQFnv5NAX);
						num3 = 79;
						continue;
					case 74:
					case 179:
						if (num4 <= 2635123838u)
						{
							num3 = 135;
							continue;
						}
						goto case 83;
					case 56:
					case 125:
						result = 25.4m;
						num3 = 73;
						continue;
					case 157:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC73CA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 60;
							continue;
						}
						goto case 84;
					case 178:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2705D60 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 0;
						}
						num3 = 84;
						continue;
					case 9:
					case 54:
						if (num4 != 2949539571u)
						{
							num3 = 166;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 == 0)
							{
								num3 = 58;
							}
							continue;
						}
						goto case 118;
					case 72:
					case 185:
						if (num4 != 1863304003)
						{
							num3 = 168;
							continue;
						}
						goto case 40;
					case 64:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B27FB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 == 0)
							{
								num3 = 125;
							}
							continue;
						}
						goto case 132;
					case 40:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42685A7E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 79;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 != 0)
							{
								num3 = 61;
							}
							continue;
						}
						goto case 66;
					case 6:
					case 171:
						if (num4 != 1683393524)
						{
							num = 90;
							break;
						}
						goto case 93;
					case 80:
						if (num4 != 994393375)
						{
							num3 = 107;
							continue;
						}
						goto case 145;
					case 138:
						if (num4 <= 962466770)
						{
							num3 = 111;
							continue;
						}
						goto case 150;
					case 184:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BFB3F56 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 66;
							continue;
						}
						goto case 30;
					case 2:
					case 18:
						if (num4 != 1194444875)
						{
							num3 = 121;
							continue;
						}
						goto case 49;
					case 67:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1687883299 ^ -1565526846 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 41;
							continue;
						}
						goto case 0;
					case 59:
					case 142:
						result = 0.00045359237m;
						num3 = 82;
						continue;
					case 92:
					case 182:
						if (num4 != 4044111267u)
						{
							num3 = 134;
							continue;
						}
						goto case 31;
					case 84:
					case 124:
					case 129:
						result = 0.001m;
						num3 = 101;
						continue;
					case 46:
						flag2 = mass;
						num3 = 176;
						continue;
					case 140:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB07D5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num = 50;
							break;
						}
						goto case 4;
					case 34:
					case 45:
						result = 10m;
						num3 = 21;
						continue;
					case 136:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033DD68 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 36;
							continue;
						}
						goto case 108;
					case 160:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560ADDA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num = 45;
							break;
						}
						goto case 163;
					case 83:
						if (num4 > 2949539571u)
						{
							num3 = 131;
							continue;
						}
						goto case 159;
					case 7:
					case 19:
					case 41:
					case 48:
					case 52:
					case 167:
						result = 1m;
						num3 = 181;
						continue;
					case 150:
						if (num4 <= 1245513207)
						{
							num3 = 170;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 == 0)
							{
								num3 = 140;
							}
							continue;
						}
						goto case 15;
					case 102:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67FDDA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 166;
							continue;
						}
						goto case 10;
					case 77:
					case 109:
						if (num4 != 2635123838u)
						{
							num3 = 137;
							continue;
						}
						goto case 128;
					case 139:
					case 149:
						if (num4 != 3589360456u)
						{
							num3 = 88;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
							{
								num3 = 99;
							}
							continue;
						}
						goto case 174;
					case 88:
					case 91:
						if (num4 != 3943445553u)
						{
							num3 = 39;
							continue;
						}
						goto case 65;
					case 114:
						throw new InvalidOperationException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-2002623033 ^ -680478167 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e), unit, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C7124 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 4:
					case 28:
						throw new InvalidOperationException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x20632655 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), unit, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-(-1358951997) ^ 0x2A5D2F25 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 21:
					case 23:
					case 55:
					case 73:
					case 82:
					case 89:
					case 101:
					case 116:
					case 130:
					case 147:
					case 181:
						return result;
					case 78:
					case 169:
						if (num4 != 863668281)
						{
							num3 = 23;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d != 0)
							{
								num3 = 151;
							}
							continue;
						}
						goto case 157;
					case 68:
					case 127:
						if (num4 != 1575263292)
						{
							num3 = 110;
							continue;
						}
						goto case 122;
					case 93:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50ACAE7E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 0;
						}
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
						{
							num3 = 52;
						}
						continue;
					case 170:
						if (num4 != 1006510402)
						{
							num3 = 25;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 67;
					case 51:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1A28FF22 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num = 59;
							break;
						}
						goto case 0;
					case 15:
						if (num4 != 1348788556)
						{
							num3 = 68;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 != 0)
							{
								num3 = 98;
							}
							continue;
						}
						goto case 178;
					case 16:
						if (num4 != 1500596680)
						{
							num3 = 113;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e == 0)
							{
								num3 = 48;
							}
							continue;
						}
						goto case 161;
					case 118:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A6CB1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 19;
							continue;
						}
						goto case 0;
					case 135:
						if (num4 <= 1683393524)
						{
							num3 = 112;
							continue;
						}
						goto case 115;
					case 112:
						if (num4 != 1627278420)
						{
							num = 6;
							break;
						}
						goto case 148;
					case 163:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA8BFB0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 71;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e != 0)
							{
								num3 = 30;
							}
							continue;
						}
						goto case 64;
					case 62:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x8669005 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 0;
						}
						num3 = 52;
						continue;
					case 75:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB06C00 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 104;
							continue;
						}
						goto case 13;
					case 85:
					case 156:
						num5 = 1m;
						num3 = 119;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
						{
							num3 = 44;
						}
						continue;
					case 113:
					case 120:
						if (num4 != 1761064171)
						{
							num3 = 185;
							continue;
						}
						goto case 29;
					case 98:
						text3 = psf1pfW9ooWiff2bOIq.a2IMAhKXy5(UBGd05RKVCEid4f75Pi.a2IMAhKXy5(lg1FhZWcUi3jGxRHHRr.a2IMAhKXy5(match, lg1FhZWcUi3jGxRHHRr.XnNW1Unvtm), 1, UBGd05RKVCEid4f75Pi.CSdRNqB1Xt), psf1pfW9ooWiff2bOIq.TbiWu5rs2F);
						num3 = 81;
						continue;
					case 65:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2FA74 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 30;
						}
						num3 = 85;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 != 0)
						{
							num3 = 92;
						}
						continue;
					case 96:
					case 151:
						if (num4 != 962466770)
						{
							num3 = 155;
							continue;
						}
						goto case 51;
					case 186:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67FC06 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 34;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba != 0)
							{
								num3 = 123;
							}
							continue;
						}
						goto case 141;
					case 29:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42685A2E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
						{
							num3 = 146;
							continue;
						}
						goto case 30;
					case 14:
					case 121:
						if (num4 != 1245513207)
						{
							num3 = 106;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
							{
								num3 = 191;
							}
							continue;
						}
						goto case 184;
					case 30:
					case 33:
					case 39:
					case 43:
					case 61:
					case 69:
					case 95:
					case 100:
					case 104:
					case 105:
					case 106:
					case 123:
					case 126:
					case 162:
					case 166:
					case 168:
						throw new InvalidOperationException(Niq57rMycE4JFdwxcJa.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1303764169 ^ -1326908390 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7), unit, oMu6jVbdhHEH79DDhU.iX38Xvt6D(-1284400863 ^ -687006175 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35), Niq57rMycE4JFdwxcJa.LEeM75EXwO));
					case 24:
					case 27:
					case 87:
					case 119:
					case 158:
						result = nYCZUYl4aG8lmqOFhCQ.a2IMAhKXy5(num5, UnitFactor(psf1pfW9ooWiff2bOIq.a2IMAhKXy5(UBGd05RKVCEid4f75Pi.a2IMAhKXy5(lg1FhZWcUi3jGxRHHRr.a2IMAhKXy5(match, lg1FhZWcUi3jGxRHHRr.XnNW1Unvtm), 2, UBGd05RKVCEid4f75Pi.CSdRNqB1Xt), psf1pfW9ooWiff2bOIq.TbiWu5rs2F), mass: false), nYCZUYl4aG8lmqOFhCQ.oTQlPLHgUA);
						num3 = 55;
						continue;
					case 115:
						if (num4 != 2319682767u)
						{
							num3 = 77;
							continue;
						}
						goto case 143;
					case 132:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13D10E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 140;
							continue;
						}
						goto case 56;
					case 44:
						if (num4 <= 1245513207)
						{
							num = 5;
							break;
						}
						goto case 37;
					case 141:
						num5 = 1000m;
						num3 = 80;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
						{
							num3 = 27;
						}
						continue;
					case 144:
						if (num4 > 1575263292)
						{
							num3 = 179;
							continue;
						}
						goto case 138;
					case 145:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E6716FD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 30;
						}
						num3 = 172;
						continue;
					case 47:
						num4 = <PrivateImplementationDetails>.ComputeStringHash(text2);
						num3 = 144;
						continue;
					case 174:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C48FF3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 33;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556 == 0)
							{
								num3 = 161;
							}
							continue;
						}
						goto case 1;
					case 1:
					case 146:
						num5 = 4448.2216152605m;
						num3 = 24;
						continue;
					case 108:
						result = 0.000001m;
						num3 = 89;
						continue;
					case 143:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F03B751 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 70;
							continue;
						}
						goto case 7;
					case 31:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C6730 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num3 = 86;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d == 0)
							{
								num3 = 17;
							}
							continue;
						}
						goto case 7;
					case 175:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9FB9F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 0;
						}
						num3 = 129;
						continue;
					case 20:
					case 107:
						if (num4 != 1079910103)
						{
							num3 = 126;
							continue;
						}
						goto case 75;
					case 81:
						num4 = <PrivateImplementationDetails>.ComputeStringHash(text3);
						num3 = 93;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
						{
							num3 = 44;
						}
						continue;
					case 8:
					case 25:
						if (num4 != 1245513207)
						{
							num3 = 180;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
							{
								num3 = 14;
							}
							continue;
						}
						goto case 175;
					case 49:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F955291 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 30;
						}
						num3 = 165;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c != 0)
						{
							num3 = 37;
						}
						continue;
					case 66:
					case 183:
						num5 = 9.80665m;
						num3 = 158;
						continue;
					case 161:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text3, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A6DD3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 30;
						}
						num3 = 63;
						continue;
					case 0:
					case 3:
					case 17:
					case 32:
					case 36:
					case 42:
					case 53:
					case 58:
					case 60:
					case 70:
					case 86:
					case 90:
					case 97:
					case 110:
					case 133:
					case 134:
					case 137:
					case 153:
					case 154:
					case 155:
					case 164:
					case 173:
					case 180:
						match = MxL0otRct2JRqxjosXV.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C52C0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), MxL0otRct2JRqxjosXV.KW3R1Xu9fQ);
						num3 = 57;
						continue;
					case 26:
					case 117:
						result = 1m;
						num = 147;
						break;
					case 10:
					case 63:
					case 172:
						num5 = 9806.65m;
						num = 87;
						break;
					case 176:
						if (!flag2)
						{
							if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27214438 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0)
							{
								num3 = 26;
								continue;
							}
							goto case 160;
						}
						num3 = 47;
						continue;
					case 111:
						if (num4 != 762218161)
						{
							num3 = 169;
							continue;
						}
						goto case 62;
					case 122:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033DCF2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							num = 53;
							break;
						}
						goto case 7;
					case 76:
					case 131:
						if (num4 != 3792446982u)
						{
							num3 = 182;
							continue;
						}
						goto case 136;
					case 128:
						if (vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB4320 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0)
						{
							goto case 0;
						}
						num3 = 48;
						continue;
					case 79:
						if (flag)
						{
							num = 98;
							break;
						}
						goto case 114;
					case 35:
					case 71:
						result = 1000m;
						num3 = 116;
						continue;
					case 37:
						if (num4 <= 1863304003)
						{
							num3 = 16;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 != 0)
							{
								num3 = 106;
							}
							continue;
						}
						goto case 99;
					case 12:
						text = unit;
						if (text != null)
						{
							goto IL_1af5;
						}
						num3 = 11;
						continue;
					case 11:
						{
							text = "";
							goto IL_1af5;
						}
						IL_1af5:
						text2 = wr7iGZpQInuO5778J14.a2IMAhKXy5(wr7iGZpQInuO5778J14.a2IMAhKXy5(wr7iGZpQInuO5778J14.a2IMAhKXy5(wr7iGZpQInuO5778J14.a2IMAhKXy5(wr7iGZpQInuO5778J14.a2IMAhKXy5(wr7iGZpQInuO5778J14.a2IMAhKXy5(F0aBvYRm5VsomjjxH7V.a2IMAhKXy5(hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(text, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), F0aBvYRm5VsomjjxH7V.sB9R8bAfAV), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5433BC5B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951), "", wr7iGZpQInuO5778J14.NHgpzDtkv3), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA7281 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF5622 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e), wr7iGZpQInuO5778J14.NHgpzDtkv3), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4F66 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), "", wr7iGZpQInuO5778J14.NHgpzDtkv3), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x20631DC7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), "", wr7iGZpQInuO5778J14.NHgpzDtkv3), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x438751E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d), "", wr7iGZpQInuO5778J14.NHgpzDtkv3), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7639617F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x236185D5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8), wr7iGZpQInuO5778J14.NHgpzDtkv3);
						num3 = 46;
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

	static EqlEtabsImport()
	{
		oMu6jVbdhHEH79DDhU.n8kD0qL3P();
	}

	internal static bool zwfG2GM8VA1aoYK7FjV3()
	{
		return IMuesTM8hZyrJfqH0NWe == null;
	}

	internal static EqlEtabsImport eOgGWFM8JPOq9CLGfoya()
	{
		return IMuesTM8hZyrJfqH0NWe;
	}
}
