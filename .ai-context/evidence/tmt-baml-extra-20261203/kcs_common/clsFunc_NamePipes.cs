using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsFunc_NamePipes
{
	public class cSTR_NamePipeMessage
	{
		private static cSTR_NamePipeMessage hsDrabTlhKwSOSPM90uc;

		public bool status
		{
			get;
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
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num2 = 3;
						}
					}
				}
			}
		}

		public string message
		{
			get;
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
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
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

		public cSTR_NamePipeMessage()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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

		static cSTR_NamePipeMessage()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Nc2sqMTl9rxaSsQaFQUP()
		{
			return hsDrabTlhKwSOSPM90uc == null;
		}

		internal static cSTR_NamePipeMessage yyEiINTlj0hVhcUH9EjQ()
		{
			return hsDrabTlhKwSOSPM90uc;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_13_NamePipe_CallPipe : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<cSTR_NamePipeMessage> _0024Builder;

		internal string _0024VB_0024Local_PipeName;

		internal string _0024VB_0024Local_xQuery;

		internal cSTR_NamePipeMessage _0024VB_0024ResumableLocal_xobject_00240;

		internal NamedPipeClientStream _0024VB_0024ResumableLocal_pipeClient_00241;

		internal Exception _0024VB_0024ResumableLocal_ex_00242;

		internal StreamReader _0024VB_0024ResumableLocal_reader_00243;

		internal string _0024VB_0024ResumableLocal_data_00244;

		internal TaskAwaiter _0024A0;

		internal TaskAwaiter<string> _0024A1;

		internal static VB_0024StateMachine_13_NamePipe_CallPipe Q0hSSDTl5chhvnvipY2r;

		public VB_0024StateMachine_13_NamePipe_CallPipe()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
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
			cSTR_NamePipeMessage result2 = default;
			int num4 = default;
			int num6 = default;
			bool flag = default;
			int num14 = default;
			int num16 = default;
			TaskAwaiter awaiter2 = default;
			int num19 = default;
			int num10 = default;
			TaskAwaiter<string> awaiter = default;
			TaskAwaiter<string> taskAwaiter = default;
			bool flag2 = default;
			int num13 = default;
			int num22 = default;
			int num25 = default;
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
								_0024Builder.SetResult(result2);
								num3 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto IL_0037;
						case 0:
							goto end_IL_0010;
						case 1:
							return;
						case 2:
							try
							{
								int num5;
								if ((uint)(num4 - -4) <= 1u)
								{
									num5 = 13;
									goto IL_00b5;
								}
								goto IL_0de0;
								IL_0de0:
								if ((uint)num4 > 2u)
								{
									num5 = 7;
									goto IL_00b5;
								}
								goto IL_0169;
								IL_00b5:
								while (true)
								{
									int num7;
									switch (num5)
									{
									default:
										if (num6 != 21)
										{
											if (num6 == 1001)
											{
												goto IL_00b1;
											}
											goto case 9;
										}
										if (flag)
										{
											num5 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
											{
												num5 = 9;
											}
											continue;
										}
										break;
									case 1:
										break;
									case 2:
									case 6:
									case 13:
										goto end_IL_00b5;
									case 10:
										try
										{
											int num8;
											int num20;
											switch (num4)
											{
											default:
												num8 = 8;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
												{
													num8 = 1;
												}
												goto IL_01f0;
											case -4:
											case 1:
											case 2:
												num8 = 3;
												goto IL_01f0;
											case -3:
											case -2:
											case -1:
											case 0:
												goto IL_0c70;
												IL_01f0:
												while (true)
												{
													switch (num8)
													{
													default:
														if (num14 != 15)
														{
															if (num14 == 995)
															{
																goto IL_01ec;
															}
														}
														else
														{
															try
															{
																int num15;
																if (num4 != -3)
																{
																	num15 = 5;
																	goto IL_025f;
																}
																goto IL_03ab;
																IL_02ec:
																num15 = 10;
																goto IL_025f;
																IL_025f:
																num16 = num15;
																goto IL_0263;
																IL_0263:
																int num17 = num16;
																goto IL_0267;
																IL_0267:
																while (true)
																{
																	switch (num17)
																	{
																	case 4:
																		return;
																	case 9:
																		return;
																	default:
																		if (num16 != 29)
																		{
																			if (num16 == 1009)
																			{
																				goto IL_0263;
																			}
																			goto case 7;
																		}
																		goto case 13;
																	case 2:
																	case 5:
																		if (num4 == 0)
																		{
																			goto IL_02ec;
																		}
																		goto case 7;
																	case 21:
																		awaiter2 = _0024A0;
																		num17 = 8;
																		continue;
																	case 12:
																		break;
																	case 16:
																		goto IL_034f;
																	case 10:
																	case 17:
																	case 20:
																		num4 = (_0024State = -1);
																		num17 = 21;
																		continue;
																	case 3:
																	case 19:
																		goto IL_03ab;
																	case 6:
																		_0024A0 = awaiter2;
																		num17 = 1;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
																		{
																			num17 = 16;
																		}
																		continue;
																	case 1:
																	{
																		ref AsyncTaskMethodBuilder<cSTR_NamePipeMessage> reference2 = ref _0024Builder;
																		VB_0024StateMachine_13_NamePipe_CallPipe stateMachine = this;
																		reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
																		num17 = 4;
																		continue;
																	}
																	case 0:
																		awaiter2 = default;
																		num17 = 11;
																		continue;
																	case 8:
																		_0024A0 = default;
																		num17 = 13;
																		continue;
																	case 7:
																	case 15:
																	case 18:
																		awaiter2 = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(pBV7nuT3LIQtcMWymAlw.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeClient_00241, SYS_NamePipes_TimeOut, pBV7nuT3LIQtcMWymAlw.wRyT3XGiN5R), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
																		num17 = 16;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
																		{
																			num17 = 12;
																		}
																		continue;
																	case 13:
																	case 14:
																		IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter2, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
																		num17 = 5;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
																		{
																			num17 = 0;
																		}
																		continue;
																	case 11:
																		goto end_IL_0242;
																	}
																	break;
																}
																goto IL_0308;
																IL_0308:
																num4 = (_0024State = 0);
																num15 = 6;
																goto IL_025f;
																IL_034f:
																if (APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter2, APllTpTHcotlstgFLXom.VsHTHExDqtl))
																{
																	num15 = 29;
																	goto IL_025f;
																}
																goto IL_0308;
																IL_03ab:
																num4 = (_0024State = -1);
																num17 = 9;
																goto IL_0267;
																end_IL_0242:;
															}
															catch (Exception ex)
															{
																Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
																Exception ex2 = ex;
																int num18 = 11;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
																{
																	num18 = 0;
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
																				goto IL_054c;
																			}
																			goto case 3;
																		}
																		result2 = _0024VB_0024ResumableLocal_xobject_00240;
																		num18 = 3;
																		continue;
																	case 3:
																		OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																		num18 = 9;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
																		{
																			num18 = 2;
																		}
																		continue;
																	case 0:
																		_0024VB_0024ResumableLocal_ex_00242 = ex2;
																		num18 = 8;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
																		{
																			num18 = 1;
																		}
																		continue;
																	case 1:
																		_0024VB_0024ResumableLocal_xobject_00240.status = false;
																		num19 = 11;
																		goto IL_054c;
																	case 2:
																		break;
																		IL_054c:
																		num18 = num19;
																		continue;
																	}
																	break;
																}
																goto end_IL_008e;
															}
														}
														goto case 0;
													case 4:
													case 5:
														break;
													case 3:
														try
														{
															int num9;
															if (num4 != -4)
															{
																num9 = 29;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
																{
																	num9 = 25;
																}
																goto IL_065f;
															}
															goto IL_0808;
															IL_065f:
															while (true)
															{
																int num11;
																switch (num9)
																{
																case 1:
																	return;
																case 2:
																	return;
																default:
																	if (num10 != 41)
																	{
																		if (num10 == 1021)
																		{
																			goto IL_065b;
																		}
																		goto case 10;
																	}
																	goto case 14;
																case 8:
																case 22:
																	num4 = (_0024State = -1);
																	num9 = 28;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
																	{
																		num9 = 0;
																	}
																	continue;
																case 28:
																	_0024VB_0024ResumableLocal_xobject_00240.message = _0024VB_0024ResumableLocal_data_00244;
																	num9 = 17;
																	continue;
																case 15:
																	num4 = (_0024State = 1);
																	num9 = 5;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
																	{
																		num9 = 23;
																	}
																	continue;
																case 5:
																	_0024A1 = awaiter;
																	num9 = 19;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
																	{
																		num9 = 29;
																	}
																	continue;
																case 3:
																case 12:
																	break;
																case 23:
																case 32:
																	num4 = (_0024State = -1);
																	num9 = 9;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
																	{
																		num9 = 28;
																	}
																	continue;
																case 10:
																case 13:
																	if (num4 != 2)
																	{
																		num9 = 0;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
																		{
																			num9 = 20;
																		}
																		continue;
																	}
																	goto case 8;
																case 17:
																	result2 = _0024VB_0024ResumableLocal_xobject_00240;
																	num9 = 8;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
																	{
																		num9 = 18;
																	}
																	continue;
																case 19:
																{
																	ref AsyncTaskMethodBuilder<cSTR_NamePipeMessage> reference = ref _0024Builder;
																	VB_0024StateMachine_13_NamePipe_CallPipe stateMachine = this;
																	reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
																	num9 = 1;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
																	{
																		num9 = 38;
																	}
																	continue;
																}
																case 0:
																	taskAwaiter = _0024A1;
																	num9 = 7;
																	continue;
																case 7:
																	_0024A1 = default;
																	num9 = 11;
																	continue;
																case 14:
																{
																	string result = awaiter.GetResult();
																	awaiter = default;
																	_0024VB_0024ResumableLocal_data_00244 = result;
																	num9 = 24;
																	continue;
																}
																case 24:
																case 27:
																	flag2 = !NuSrOaTI75W0kaGGQeND.DwUTAOlWLtI(_0024VB_0024ResumableLocal_data_00244, NuSrOaTI75W0kaGGQeND.zcgTIyQ66Ng);
																	num9 = 16;
																	continue;
																case 30:
																	_0024VB_0024ResumableLocal_xobject_00240.status = true;
																	num9 = 28;
																	continue;
																case 33:
																	if (!awaiter.IsCompleted)
																	{
																		num11 = 15;
																		goto IL_0657;
																	}
																	goto case 14;
																case 9:
																	awaiter = _0024A1;
																	num11 = 31;
																	goto IL_0657;
																case 11:
																case 26:
																{
																	string result = taskAwaiter.GetResult();
																	taskAwaiter = default;
																	_0024VB_0024ResumableLocal_data_00244 = result;
																	num9 = 27;
																	continue;
																}
																case 31:
																	_0024A1 = default;
																	num11 = 41;
																	goto IL_0657;
																case 21:
																case 25:
																	if (num4 == 1)
																	{
																		goto case 23;
																	}
																	num9 = 30;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
																	{
																		num9 = 10;
																	}
																	continue;
																case 16:
																	if (!flag2)
																	{
																		num9 = 29;
																		continue;
																	}
																	goto case 30;
																case 18:
																	goto end_IL_065f;
																case 4:
																case 6:
																case 20:
																	awaiter = gQ85pJT36TF6HtDto0Qf.DwUTAOlWLtI(_0024VB_0024ResumableLocal_reader_00243, gQ85pJT36TF6HtDto0Qf.VwUT3OhEA2x).GetAwaiter();
																	num9 = 7;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
																	{
																		num9 = 33;
																	}
																	continue;
																case 29:
																	goto end_IL_019e;
																	IL_065b:
																	num9 = num10;
																	continue;
																	IL_0657:
																	num10 = num11;
																	goto IL_065b;
																}
																goto IL_0808;
																continue;
																end_IL_065f:
																break;
															}
															goto end_IL_0625;
															IL_0808:
															num4 = (_0024State = -1);
															num9 = 2;
															goto IL_065f;
															end_IL_0625:;
														}
														finally
														{
															int num12;
															if (num4 >= 0)
															{
																num12 = 4;
																goto IL_0b05;
															}
															goto IL_0b35;
															IL_0b85:
															cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_reader_00243, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
															num12 = 2;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
															{
																num12 = 3;
															}
															goto IL_0b05;
															IL_0b05:
															while (true)
															{
																switch (num12)
																{
																default:
																	if (num13 == 993)
																	{
																		num12 = num13;
																		continue;
																	}
																	goto end_IL_0ae1;
																case 1:
																	break;
																case 0:
																	goto end_IL_0ae1;
																case 2:
																	goto end_IL_0ae1;
																case 5:
																	goto IL_0b85;
																case 4:
																	goto end_IL_0ae1;
																case 3:
																	goto end_IL_0ae1;
																}
																break;
															}
															goto IL_0b35;
															IL_0b35:
															if (_0024VB_0024ResumableLocal_reader_00243 == null)
															{
																num12 = 4;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
																{
																	num12 = 0;
																}
																goto IL_0b05;
															}
															goto IL_0b85;
															end_IL_0ae1:;
														}
														goto end_IL_008e;
													case 0:
														_0024VB_0024ResumableLocal_reader_00243 = new StreamReader(_0024VB_0024ResumableLocal_pipeClient_00241, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
														num8 = 5;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
														{
															num8 = 0;
														}
														continue;
													case 1:
													case 2:
													case 7:
														goto IL_0c70;
													case 6:
														goto end_IL_019e;
													}
													break;
												}
												goto case -4;
												IL_0c70:
												num20 = 15;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
												{
													num20 = 11;
												}
												num14 = num20;
												goto IL_01ec;
												IL_01ec:
												num8 = num14;
												goto IL_01f0;
												end_IL_019e:
												break;
											}
										}
										finally
										{
											int num21;
											if (num4 >= 0)
											{
												num21 = 5;
												goto IL_0cb9;
											}
											goto IL_0d70;
											IL_0d41:
											cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeClient_00241, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
											num21 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
											{
												num21 = 3;
											}
											goto IL_0cb9;
											IL_0cb9:
											while (true)
											{
												switch (num21)
												{
												default:
													if (num22 == 993)
													{
														num21 = num22;
														continue;
													}
													break;
												case 0:
													break;
												case 1:
													break;
												case 5:
													break;
												case 3:
													goto IL_0d41;
												case 2:
													goto IL_0d70;
												case 4:
													break;
												}
												break;
											}
											goto end_IL_0c95;
											IL_0d70:
											if (_0024VB_0024ResumableLocal_pipeClient_00241 == null)
											{
												num21 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
												{
													num21 = 1;
												}
												goto IL_0cb9;
											}
											goto IL_0d41;
											end_IL_0c95:;
										}
										goto case 8;
									case 12:
										flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_0024VB_0024Local_PipeName, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num7 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
										{
											num7 = 21;
										}
										goto IL_00ad;
									case 4:
									case 5:
										goto IL_0de0;
									case 3:
									case 7:
										_0024VB_0024ResumableLocal_xobject_00240 = new cSTR_NamePipeMessage();
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
										{
											num5 = 8;
										}
										continue;
									case 8:
										result2 = _0024VB_0024ResumableLocal_xobject_00240;
										num7 = 11;
										goto IL_00ad;
									case 9:
										_0024VB_0024Local_PipeName = SYS_NamePipes_PipeName;
										num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
										{
											num5 = 1;
										}
										continue;
									case 0:
										SYS_NamePipes_Query = _0024VB_0024Local_xQuery;
										num5 = 12;
										continue;
									case 11:
										goto end_IL_008e;
										IL_00b1:
										num5 = num6;
										continue;
										IL_00ad:
										num6 = num7;
										goto IL_00b1;
									}
									_0024VB_0024ResumableLocal_pipeClient_00241 = new NamedPipeClientStream(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5B5EB955 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638), _0024VB_0024Local_PipeName, PipeDirection.In);
									num5 = 6;
									continue;
									end_IL_00b5:
									break;
								}
								goto IL_0169;
								IL_0169:
								num5 = 10;
								goto IL_00b5;
								end_IL_008e:;
							}
							catch (Exception ex3)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception exception = ex3;
								int num23 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
								{
									num23 = 1;
								}
								while (true)
								{
									int num24;
									switch (num23)
									{
									case 2:
										return;
									default:
										if (num25 != 10)
										{
											if (num25 == 990)
											{
												goto IL_0ef7;
											}
											goto case 0;
										}
										_0024Builder.SetException(exception);
										num23 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
										{
											num23 = 5;
										}
										break;
									case 1:
										_0024State = -2;
										num24 = 10;
										goto IL_0ef3;
									case 0:
										{
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num24 = 2;
											goto IL_0ef3;
										}
										IL_0ef7:
										num23 = num25;
										break;
										IL_0ef3:
										num25 = num24;
										goto IL_0ef7;
									}
								}
							}
							goto end_IL_0010;
						case 3:
							break;
						}
						goto IL_0fa4;
						IL_0037:
						if (num2 == 991)
						{
							break;
						}
						goto IL_0fa4;
						IL_0fa4:
						num4 = _0024State;
						num3 = 2;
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

		static VB_0024StateMachine_13_NamePipe_CallPipe()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool zwNroKTlH0f9CByHtLTK()
		{
			return Q0hSSDTl5chhvnvipY2r == null;
		}

		internal static VB_0024StateMachine_13_NamePipe_CallPipe CBDkOLTlNgGoCeya6suB()
		{
			return Q0hSSDTl5chhvnvipY2r;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_PipeName;

		internal string _0024VB_0024ResumableLocal_PipeName_for_Query_00240;

		internal NamedPipeServerStream _0024VB_0024ResumableLocal_pipeServer_00241;

		internal StreamWriter _0024VB_0024ResumableLocal_writer_00242;

		internal Exception _0024VB_0024ResumableLocal_ex_00243;

		internal Exception _0024VB_0024ResumableLocal_ex_00244;

		internal TaskAwaiter _0024A0;

		private static VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query Yq2FlUTl15j8cgOQY1IB;

		public VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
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
			int num4 = default;
			int num6 = default;
			int num8 = default;
			int num10 = default;
			TaskAwaiter awaiter = default;
			int num12 = default;
			TaskAwaiter awaiter2 = default;
			int num15 = default;
			int num18 = default;
			bool flag3 = default;
			int num24 = default;
			bool flag = default;
			bool flag2 = default;
			int num27 = default;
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
							if (num2 == 10)
							{
								return;
							}
							goto end_IL_0014;
						case 2:
							try
							{
								int num5;
								if ((uint)(num4 - -4) > 1u)
								{
									num5 = 2;
									goto IL_0072;
								}
								goto IL_0f51;
								IL_0f51:
								num5 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
								{
									num5 = 5;
								}
								goto IL_0072;
								IL_0072:
								while (true)
								{
									switch (num5)
									{
									default:
										if (num6 == 21)
										{
											goto IL_0e9c;
										}
										if (num6 == 1001)
										{
											goto IL_006e;
										}
										goto case 0;
									case 10:
										try
										{
											int num7;
											if ((uint)(num4 - -4) <= 1u)
											{
												num7 = 10;
												goto IL_00f8;
											}
											goto IL_018e;
											IL_00f4:
											num7 = num8;
											goto IL_00f8;
											IL_00f8:
											while (true)
											{
												switch (num7)
												{
												default:
													if (num8 != 18)
													{
														goto IL_0137;
													}
													goto case 4;
												case 1:
												case 7:
													AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_NamePiles_ExistServer, _0024VB_0024ResumableLocal_PipeName_for_Query_00240, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
													num7 = 3;
													continue;
												case 0:
												case 2:
													break;
												case 3:
													_0024VB_0024ResumableLocal_pipeServer_00241 = new NamedPipeServerStream(_0024VB_0024ResumableLocal_PipeName_for_Query_00240, PipeDirection.Out, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
													num7 = 5;
													continue;
												case 9:
													try
													{
														int num9;
														switch (num4)
														{
														default:
															num9 = 15;
															goto IL_024c;
														case -3:
															num4 = (_0024State = -1);
															num9 = 22;
															goto IL_024c;
														case -4:
														case 1:
															goto IL_08f5;
														case -2:
														case -1:
															goto IL_0978;
														case 0:
															goto IL_09c7;
															IL_024c:
															while (true)
															{
																switch (num9)
																{
																default:
																	if (num10 != 30)
																	{
																		if (num10 == 1010)
																		{
																			goto IL_0248;
																		}
																		goto IL_0978;
																	}
																	goto case 5;
																case 12:
																	return;
																case 16:
																	num4 = (_0024State = 0);
																	num9 = 6;
																	continue;
																case 4:
																	if (APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
																	{
																		num9 = 17;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
																		{
																			num9 = 21;
																		}
																		continue;
																	}
																	goto case 16;
																case 19:
																{
																	_0024A0 = default;
																	int num16 = 10;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
																	{
																		num16 = 30;
																	}
																	num10 = num16;
																	goto IL_0248;
																}
																case 9:
																{
																	ref AsyncVoidMethodBuilder reference2 = ref _0024Builder;
																	VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query stateMachine = this;
																	reference2.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
																	num9 = 12;
																	continue;
																}
																case 7:
																	_0024VB_0024ResumableLocal_writer_00242 = new StreamWriter(_0024VB_0024ResumableLocal_pipeServer_00241, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
																	num9 = 8;
																	continue;
																case 14:
																	try
																	{
																		int num11;
																		if (num4 != -4)
																		{
																			num11 = 12;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
																			{
																				num11 = 18;
																			}
																			goto IL_03ee;
																		}
																		goto IL_0610;
																		IL_03ee:
																		while (true)
																		{
																			switch (num11)
																			{
																			default:
																				if (num12 != 29)
																				{
																					if (num12 == 1009)
																					{
																						goto IL_03ea;
																					}
																					goto case 2;
																				}
																				_0024A0 = default;
																				num11 = 2;
																				continue;
																			case 16:
																				_0024A0 = awaiter2;
																				num11 = 10;
																				continue;
																			case 11:
																				awaiter2 = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(DITehiTHtosm6vaS01qU.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00242, SYS_NamePipes_Query, DITehiTHtosm6vaS01qU.UXvTHqXOF1v), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
																				num11 = 5;
																				continue;
																			case 0:
																				num4 = (_0024State = 1);
																				num11 = 5;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
																				{
																					num11 = 16;
																				}
																				continue;
																			case 19:
																				return;
																			case 9:
																			{
																				awaiter2 = _0024A0;
																				int num13 = 29;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
																				{
																					num13 = 13;
																				}
																				num12 = num13;
																				goto IL_03ea;
																			}
																			case 5:
																				if (APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter2, APllTpTHcotlstgFLXom.VsHTHExDqtl))
																				{
																					num11 = 12;
																					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
																					{
																						num11 = 8;
																					}
																					continue;
																				}
																				goto case 0;
																			case 1:
																			case 6:
																			case 17:
																				hABpbuTHYlcnUZ5ca8kt.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00242, true, hABpbuTHYlcnUZ5ca8kt.IgPTHmYxJ0b);
																				num11 = 11;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
																				{
																					num11 = 11;
																				}
																				continue;
																			case 13:
																				return;
																			case 2:
																			case 12:
																			case 14:
																				IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter2, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
																				num11 = 22;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
																				{
																					num11 = 8;
																				}
																				continue;
																			case 7:
																			case 20:
																				break;
																			case 3:
																			case 21:
																				num4 = (_0024State = -1);
																				num11 = 20;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
																				{
																					num11 = 9;
																				}
																				continue;
																			case 8:
																				awaiter2 = default;
																				num11 = 4;
																				continue;
																			case 15:
																			case 18:
																				if (num4 == 1)
																				{
																					goto case 3;
																				}
																				num11 = 17;
																				continue;
																			case 10:
																			{
																				ref AsyncVoidMethodBuilder reference = ref _0024Builder;
																				VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query stateMachine = this;
																				reference.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
																				num11 = 19;
																				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
																				{
																					num11 = 25;
																				}
																				continue;
																			}
																			case 4:
																				goto end_IL_03ee;
																				IL_03ea:
																				num11 = num12;
																				continue;
																			}
																			goto IL_0610;
																			continue;
																			end_IL_03ee:
																			break;
																		}
																		goto end_IL_03b4;
																		IL_0610:
																		num4 = (_0024State = -1);
																		num11 = 5;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
																		{
																			num11 = 13;
																		}
																		goto IL_03ee;
																		end_IL_03b4:;
																	}
																	finally
																	{
																		int num14;
																		if (num4 >= 0)
																		{
																			num14 = 2;
																			goto IL_0772;
																		}
																		goto IL_07eb;
																		IL_083a:
																		cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00242, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
																		num14 = 3;
																		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
																		{
																			num14 = 3;
																		}
																		goto IL_0772;
																		IL_0772:
																		while (true)
																		{
																			switch (num14)
																			{
																			default:
																				if (num15 == 993)
																				{
																					num14 = num15;
																					continue;
																				}
																				break;
																			case 2:
																				break;
																			case 1:
																				break;
																			case 3:
																				break;
																			case 5:
																				goto IL_07eb;
																			case 4:
																				goto IL_083a;
																			case 0:
																				break;
																			}
																			break;
																		}
																		goto end_IL_074e;
																		IL_07eb:
																		if (_0024VB_0024ResumableLocal_writer_00242 == null)
																		{
																			num14 = 0;
																			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
																			{
																				num14 = 1;
																			}
																			goto IL_0772;
																		}
																		goto IL_083a;
																		end_IL_074e:;
																	}
																	goto end_IL_0213;
																case 13:
																case 17:
																	break;
																case 5:
																case 21:
																	IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
																	num9 = 0;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
																	{
																		num9 = 27;
																	}
																	continue;
																case 3:
																case 8:
																	goto IL_08f5;
																case 22:
																	return;
																case 6:
																	_0024A0 = awaiter;
																	num9 = 9;
																	continue;
																case 10:
																case 15:
																case 20:
																	goto IL_0978;
																case 0:
																	awaiter = default;
																	num9 = 7;
																	continue;
																case 1:
																case 18:
																	goto IL_09c7;
																case 2:
																	awaiter = _0024A0;
																	num9 = 19;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
																	{
																		num9 = 10;
																	}
																	continue;
																case 11:
																	goto end_IL_0213;
																	IL_0248:
																	num9 = num10;
																	continue;
																}
																break;
															}
															goto case -3;
															IL_09c7:
															num4 = (_0024State = -1);
															num9 = 2;
															goto IL_024c;
															IL_08f5:
															num9 = 14;
															goto IL_024c;
															IL_0978:
															awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(COWRvsTHpYtf9P2y08Vn.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00241, COWRvsTHpYtf9P2y08Vn.KwLTHVTm7yc), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
															num9 = 27;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
															{
																num9 = 4;
															}
															goto IL_024c;
															end_IL_0213:
															break;
														}
													}
													catch (Exception ex)
													{
														Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
														Exception ex2 = ex;
														int num17 = 8;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
														{
															num17 = 2;
														}
														while (true)
														{
															switch (num17)
															{
															default:
																if (num18 == 990)
																{
																	num17 = num18;
																	continue;
																}
																goto case 2;
															case 2:
																_0024VB_0024ResumableLocal_ex_00243 = ex2;
																num17 = 7;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
																{
																	num17 = 0;
																}
																continue;
															case 0:
																OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
																num17 = 3;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
																{
																	num17 = 1;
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
														int num19;
														if (num4 >= 0)
														{
															num19 = 4;
															goto IL_0b2d;
														}
														goto IL_0c19;
														IL_0c19:
														flag3 = yD8i1eTHf44YrqNZfyHT.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00241, yD8i1eTHf44YrqNZfyHT.af7THs2v5uP);
														num19 = 12;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
														{
															num19 = 13;
														}
														goto IL_0b2d;
														IL_0b2d:
														int num20 = num19;
														while (true)
														{
															IL_0b31:
															int num21 = num20;
															while (true)
															{
																switch (num21)
																{
																case 0:
																	goto end_IL_0b35;
																case 1:
																	goto IL_0bc0;
																case 4:
																	goto end_IL_0b35;
																case 2:
																	sgXfATTHa3W9jaLX6LPY.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00241, sgXfATTHa3W9jaLX6LPY.I5cTHet1CnM);
																	num21 = 1;
																	continue;
																case 3:
																	goto IL_0c19;
																case 5:
																	goto end_IL_0b35;
																}
																switch (num20)
																{
																case 993:
																	break;
																default:
																	goto end_IL_0b35;
																case 13:
																	goto IL_0b98;
																}
																goto IL_0b31;
																IL_0bc0:
																K7sPRQTHMgy0biPKuvbQ.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00241, K7sPRQTHMgy0biPKuvbQ.AbXTHvfLDGl);
																num21 = 3;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
																{
																	num21 = 0;
																}
																continue;
																IL_0b98:
																if (flag3)
																{
																	num21 = 2;
																	if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
																	{
																		num21 = 3;
																	}
																	continue;
																}
																goto IL_0bc0;
																continue;
																end_IL_0b35:
																break;
															}
															break;
														}
													}
													goto case 4;
												case 4:
												case 6:
												{
													bool flag4 = true;
													num7 = 0;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
													{
														num7 = 1;
													}
													continue;
												}
												case 5:
												case 8:
												case 10:
													goto IL_0cc2;
												}
												break;
											}
											goto IL_018e;
											IL_018e:
											if ((uint)num4 > 1u)
											{
												int num22 = 17;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
												{
													num22 = 18;
												}
												num8 = num22;
												goto IL_00f4;
											}
											goto IL_0cc2;
											IL_0cc2:
											num7 = 9;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
											{
												num7 = 17;
											}
											goto IL_00f8;
											IL_0137:
											if (num8 == 998)
											{
												goto IL_00f4;
											}
											goto IL_0cc2;
										}
										catch (Exception ex3)
										{
											Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
											Exception ex4 = ex3;
											int num23 = 2;
											while (true)
											{
												switch (num23)
												{
												default:
													if (num24 != 10)
													{
														if (num24 == 990)
														{
															goto IL_0d0c;
														}
														goto case 2;
													}
													clsFunc.MsgBox_Thong_bao(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-1051328533) ^ 0x3CBBFD8A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b));
													num23 = 5;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
													{
														num23 = 1;
													}
													continue;
												case 1:
													OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
													num23 = 6;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
													{
														num23 = 0;
													}
													continue;
												case 2:
													_0024VB_0024ResumableLocal_ex_00244 = ex4;
													num24 = 10;
													goto IL_0d0c;
												case 0:
													break;
													IL_0d0c:
													num23 = num24;
													continue;
												}
												break;
											}
										}
										goto end_IL_0072;
									case 2:
									case 9:
										if ((uint)num4 > 1u)
										{
											num5 = 17;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
											{
												num5 = 0;
											}
											continue;
										}
										break;
									case 1:
									{
										SYS_NamePipes_PipeName = _0024VB_0024Local_PipeName;
										int num25 = 21;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
										{
											num25 = 2;
										}
										num6 = num25;
										goto IL_006e;
									}
									case 6:
										if (!flag)
										{
											num5 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
											{
												num5 = 19;
											}
											continue;
										}
										goto end_IL_0072;
									case 0:
									case 11:
										flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_0024VB_0024Local_PipeName, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
										num5 = 8;
										continue;
									case 8:
										if (flag2)
										{
											num5 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
											{
												num5 = 19;
											}
											continue;
										}
										goto IL_0e9c;
									case 5:
										flag = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_NamePiles_ExistServer, _0024VB_0024ResumableLocal_PipeName_for_Query_00240, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
										num5 = 6;
										continue;
									case 12:
										goto end_IL_0072;
									case 3:
									case 7:
									case 13:
										break;
									case 4:
										goto end_IL_0072;
										IL_006e:
										num5 = num6;
										continue;
										IL_0e9c:
										_0024VB_0024ResumableLocal_PipeName_for_Query_00240 = Get_NamePipes_PipeName_for_Query();
										num5 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num5 = 2;
										}
										continue;
									}
									goto IL_0f51;
									continue;
									end_IL_0072:
									break;
								}
							}
							catch (Exception ex5)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex5, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex6 = ex5;
								int num26 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
								{
									num26 = 1;
								}
								while (true)
								{
									switch (num26)
									{
									default:
										if (num27 != 10)
										{
											if (num27 == 990)
											{
												goto IL_0fb1;
											}
											goto case 0;
										}
										return;
									case 2:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num27 = 10;
										goto IL_0fb1;
									case 0:
										CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex6, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
										num26 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
										{
											num26 = 2;
										}
										break;
									case 1:
										{
											_0024State = -2;
											num26 = 8;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
											{
												num26 = 0;
											}
											break;
										}
										IL_0fb1:
										num26 = num27;
										break;
									}
								}
							}
							goto case 1;
						case 0:
							break;
						case 3:
							num4 = _0024State;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							num4 = (_0024State = -2);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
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
				while (num2 == 991);
				WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
				{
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

		static VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool TVM4QqTlZHvKI26Dv9NZ()
		{
			return Yq2FlUTl15j8cgOQY1IB == null;
		}

		internal static VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query Y7IfjhTlxHJejIsIYPIU()
		{
			return Yq2FlUTl15j8cgOQY1IB;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_15_NamePipe_StartNamedPipeServer : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_PipeName;

		internal clsFunc_NamePipes _0024VB_0024Me;

		internal NamedPipeServerStream _0024VB_0024ResumableLocal_pipeServer_00240;

		internal StreamWriter _0024VB_0024ResumableLocal_writer_00241;

		internal string _0024VB_0024ResumableLocal_PipeName_for_Query_00242;

		internal cSTR_NamePipeMessage _0024VB_0024ResumableLocal_xQuery_00243;

		internal string _0024VB_0024ResumableLocal_xText_00244;

		internal Exception _0024VB_0024ResumableLocal_ex_00245;

		internal TaskAwaiter _0024A0;

		internal TaskAwaiter<cSTR_NamePipeMessage> _0024A1;

		internal static VB_0024StateMachine_15_NamePipe_StartNamedPipeServer s5BNrMTl4CiYJjo2YPAe;

		public VB_0024StateMachine_15_NamePipe_StartNamedPipeServer()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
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
			int num3 = default;
			bool flag = default;
			int num6 = default;
			TaskAwaiter awaiter = default;
			int num8 = default;
			int num11 = default;
			TaskAwaiter awaiter2 = default;
			TaskAwaiter<cSTR_NamePipeMessage> awaiter3 = default;
			int num13 = default;
			int num16 = default;
			bool flag3 = default;
			int num18 = default;
			int num21 = default;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 2:
						num3 = _0024State;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num2 = 1;
						}
						continue;
					case 1:
						try
						{
							int num4;
							if ((uint)(num3 - -4) <= 1u)
							{
								num4 = 4;
								goto IL_007f;
							}
							goto IL_0d85;
							IL_0c84:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(_0024VB_0024Local_PipeName, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							int num5 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num5 = 6;
							}
							goto IL_0087;
							IL_007f:
							num6 = num4;
							goto IL_0083;
							IL_0083:
							num5 = num6;
							goto IL_0087;
							IL_0087:
							while (true)
							{
								switch (num5)
								{
								case 9:
									try
									{
										int num7;
										int num14;
										switch (num3)
										{
										default:
											num7 = 10;
											goto IL_0153;
										case -3:
											num3 = (_0024State = -1);
											num7 = 18;
											goto IL_0153;
										case -2:
										case -1:
											goto IL_01e5;
										case -4:
										case 1:
										case 2:
											goto IL_023d;
										case 0:
											goto IL_0313;
											IL_0153:
											while (true)
											{
												switch (num7)
												{
												case 7:
												case 21:
													goto end_IL_0153;
												case 4:
												case 5:
												case 10:
													goto IL_01e5;
												case 2:
												{
													ref AsyncVoidMethodBuilder reference = ref _0024Builder;
													VB_0024StateMachine_15_NamePipe_StartNamedPipeServer stateMachine = this;
													reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
													num7 = 15;
													continue;
												}
												case 3:
												case 12:
													goto IL_023d;
												case 6:
													num3 = (_0024State = 0);
													num7 = 13;
													continue;
												case 13:
													_0024A0 = awaiter;
													num7 = 2;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
													{
														num7 = 21;
													}
													continue;
												case 11:
												case 17:
													goto IL_0313;
												case 20:
													_0024VB_0024ResumableLocal_writer_00241 = new StreamWriter(_0024VB_0024ResumableLocal_pipeServer_00240, r1E9FaT9kmhfDtdipN26.DwUTAOlWLtI(r1E9FaT9kmhfDtdipN26.YM6T93yQ9GQ));
													num7 = 12;
													continue;
												case 9:
												case 14:
													IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
													num7 = 19;
													continue;
												case 16:
													goto IL_03ab;
												case 19:
													awaiter = default;
													num7 = 19;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
													{
														num7 = 20;
													}
													continue;
												case 15:
													return;
												case 8:
													awaiter = _0024A0;
													num7 = 16;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
													{
														num7 = 0;
													}
													continue;
												case 0:
													if (!APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
													{
														num7 = 6;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
														{
															num7 = 0;
														}
														continue;
													}
													goto case 9;
												case 18:
													return;
												case 1:
													goto end_IL_0116;
												}
												if (num8 != 29)
												{
													if (num8 == 1009)
													{
														goto IL_014f;
													}
													goto IL_03ab;
												}
												try
												{
													int num9;
													if (num3 != -4)
													{
														num9 = 23;
														goto IL_045b;
													}
													goto IL_061a;
													IL_061a:
													num3 = (_0024State = -1);
													num9 = 18;
													goto IL_045b;
													IL_045b:
													while (true)
													{
														int num10;
														switch (num9)
														{
														default:
															if (num11 != 44)
															{
																if (num11 == 1024)
																{
																	goto IL_0457;
																}
																goto case 8;
															}
															awaiter2 = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(DITehiTHtosm6vaS01qU.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00241, _0024VB_0024ResumableLocal_xText_00244, DITehiTHtosm6vaS01qU.UXvTHqXOF1v), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
															num9 = 15;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
															{
																num9 = 10;
															}
															continue;
														case 6:
														{
															ref AsyncVoidMethodBuilder reference3 = ref _0024Builder;
															VB_0024StateMachine_15_NamePipe_StartNamedPipeServer stateMachine = this;
															reference3.AwaitUnsafeOnCompleted(ref awaiter3, ref stateMachine);
															num9 = 4;
															continue;
														}
														case 4:
															return;
														case 0:
															_0024VB_0024ResumableLocal_PipeName_for_Query_00242 = Get_NamePipes_PipeName_for_Query();
															num9 = 26;
															continue;
														case 13:
															awaiter2 = _0024A0;
															num10 = 34;
															goto IL_0453;
														case 22:
														case 32:
														{
															cSTR_NamePipeMessage result = awaiter3.GetResult();
															awaiter3 = default;
															_0024VB_0024ResumableLocal_xQuery_00243 = result;
															num9 = 31;
															continue;
														}
														case 14:
														case 28:
															num3 = (_0024State = -1);
															num9 = 13;
															continue;
														case 1:
															num3 = (_0024State = 2);
															num9 = 5;
															continue;
														case 9:
														case 30:
															break;
														case 7:
														case 25:
														case 33:
															hABpbuTHYlcnUZ5ca8kt.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00241, true, hABpbuTHYlcnUZ5ca8kt.IgPTHmYxJ0b);
															num9 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
															{
																num9 = 11;
															}
															continue;
														case 29:
															num3 = (_0024State = 1);
															num9 = 16;
															continue;
														case 26:
															awaiter3 = NamePipe_CallPipe(_0024VB_0024ResumableLocal_PipeName_for_Query_00242).GetAwaiter();
															num9 = 24;
															continue;
														case 21:
															awaiter3 = _0024A1;
															num9 = 27;
															continue;
														case 2:
														case 11:
															if (num3 == 2)
															{
																goto case 14;
															}
															num9 = 22;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
															{
																num9 = 33;
															}
															continue;
														case 3:
														case 23:
															if (num3 == 1)
															{
																goto case 20;
															}
															num9 = 2;
															continue;
														case 16:
															_0024A1 = awaiter3;
															num9 = 6;
															continue;
														case 34:
															_0024A0 = default;
															num9 = 17;
															continue;
														case 31:
															_0024VB_0024ResumableLocal_xText_00244 = _0024VB_0024Me.ema11l9bd4(_0024VB_0024ResumableLocal_xQuery_00243.message);
															num10 = 44;
															goto IL_0453;
														case 15:
															if (!APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter2, APllTpTHcotlstgFLXom.VsHTHExDqtl))
															{
																num9 = 1;
																if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
																{
																	num9 = 14;
																}
																continue;
															}
															goto case 8;
														case 18:
															return;
														case 20:
														case 35:
															num3 = (_0024State = -1);
															num10 = 21;
															goto IL_0453;
														case 36:
															awaiter2 = default;
															num9 = 19;
															continue;
														case 27:
															_0024A1 = default;
															num9 = 32;
															continue;
														case 10:
															return;
														case 5:
															_0024A0 = awaiter2;
															num9 = 12;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
															{
																num9 = 5;
															}
															continue;
														case 8:
														case 17:
															IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter2, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
															num9 = 36;
															continue;
														case 24:
															if (!awaiter3.IsCompleted)
															{
																num9 = 29;
																continue;
															}
															goto case 22;
														case 12:
														{
															ref AsyncVoidMethodBuilder reference2 = ref _0024Builder;
															VB_0024StateMachine_15_NamePipe_StartNamedPipeServer stateMachine = this;
															reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
															num9 = 5;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
															{
																num9 = 10;
															}
															continue;
														}
														case 19:
															goto end_IL_045b;
															IL_0453:
															num11 = num10;
															goto IL_0457;
															IL_0457:
															num9 = num11;
															continue;
														}
														goto IL_061a;
														continue;
														end_IL_045b:
														break;
													}
												}
												finally
												{
													int num12;
													if (num3 >= 0)
													{
														num12 = 0;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
														{
															num12 = 2;
														}
														goto IL_095a;
													}
													goto IL_0996;
													IL_095a:
													while (true)
													{
														switch (num12)
														{
														default:
															if (num13 == 992)
															{
																num12 = num13;
																continue;
															}
															break;
														case 4:
															goto end_IL_095a;
														case 2:
															break;
														case 0:
															goto end_IL_095a;
														case 1:
															cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(_0024VB_0024ResumableLocal_writer_00241, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
															num12 = 4;
															continue;
														case 3:
															goto end_IL_095a;
														}
														goto IL_0996;
														continue;
														end_IL_095a:
														break;
													}
													goto end_IL_0921;
													IL_0996:
													if (_0024VB_0024ResumableLocal_writer_00241 != null)
													{
														num12 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
														{
															num12 = 1;
														}
														goto IL_095a;
													}
													end_IL_0921:;
												}
												goto end_IL_0116;
												IL_03ab:
												_0024A0 = default;
												num7 = 9;
												continue;
												end_IL_0153:
												break;
											}
											goto case -3;
											IL_0313:
											num3 = (_0024State = -1);
											num7 = 8;
											goto IL_0153;
											IL_023d:
											num14 = 20;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
											{
												num14 = 29;
											}
											num8 = num14;
											goto IL_014f;
											IL_014f:
											num7 = num8;
											goto IL_0153;
											IL_01e5:
											awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(COWRvsTHpYtf9P2y08Vn.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, COWRvsTHpYtf9P2y08Vn.KwLTHVTm7yc), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
											num7 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
											{
												num7 = 4;
											}
											goto IL_0153;
											end_IL_0116:
											break;
										}
									}
									catch (Exception ex)
									{
										Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
										Exception ex2 = ex;
										int num15 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
										{
											num15 = 0;
										}
										while (true)
										{
											switch (num15)
											{
											default:
												if (num16 == 990)
												{
													num15 = num16;
													continue;
												}
												break;
											case 0:
												_0024VB_0024ResumableLocal_ex_00245 = ex2;
												num15 = 6;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
												{
													num15 = 1;
												}
												continue;
											case 1:
												break;
											case 2:
												goto end_IL_0a8c;
											}
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num15 = 2;
											continue;
											end_IL_0a8c:
											break;
										}
									}
									finally
									{
										int num17;
										if (num3 >= 0)
										{
											num17 = 4;
											goto IL_0b67;
										}
										goto IL_0bc2;
										IL_0bc2:
										flag3 = yD8i1eTHf44YrqNZfyHT.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, yD8i1eTHf44YrqNZfyHT.af7THs2v5uP);
										num17 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num17 = 0;
										}
										goto IL_0b67;
										IL_0b67:
										while (true)
										{
											switch (num17)
											{
											default:
												if (num18 == 13)
												{
													goto IL_0ba7;
												}
												if (num18 == 993)
												{
													goto IL_0b63;
												}
												goto case 1;
											case 5:
												break;
											case 4:
												goto end_IL_0b67;
											case 1:
												sgXfATTHa3W9jaLX6LPY.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, sgXfATTHa3W9jaLX6LPY.I5cTHet1CnM);
												num18 = 13;
												goto IL_0b63;
											case 3:
												goto end_IL_0b67;
											case 0:
												if (flag3)
												{
													num17 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
													{
														num17 = 1;
													}
													continue;
												}
												goto IL_0ba7;
											case 2:
												goto end_IL_0b67;
												IL_0b63:
												num17 = num18;
												continue;
												IL_0ba7:
												K7sPRQTHMgy0biPKuvbQ.DwUTAOlWLtI(_0024VB_0024ResumableLocal_pipeServer_00240, K7sPRQTHMgy0biPKuvbQ.AbXTHvfLDGl);
												num17 = 3;
												continue;
											}
											goto IL_0bc2;
											continue;
											end_IL_0b67:
											break;
										}
									}
									goto case 0;
								case 6:
									if (flag)
									{
										goto IL_0c7a;
									}
									goto case 0;
								case 7:
								case 12:
									goto end_IL_0087;
								case 1:
								case 4:
								case 10:
								case 13:
									goto IL_0cdd;
								case 2:
								case 3:
									_0024VB_0024ResumableLocal_pipeServer_00240 = new NamedPipeServerStream(SYS_NamePipes_PipeName, PipeDirection.Out, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
									num5 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num5 = 10;
									}
									continue;
								case 0:
								case 5:
								{
									bool flag2 = true;
									num5 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
									{
										num5 = 2;
									}
									continue;
								}
								case 8:
								case 11:
									goto IL_0d85;
								}
								if (num6 != 21)
								{
									if (num6 == 1001)
									{
										goto IL_0083;
									}
									goto IL_0cdd;
								}
								SYS_NamePipes_PipeName = _0024VB_0024Local_PipeName;
								num5 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
								{
									num5 = 10;
								}
								continue;
								IL_0cdd:
								num5 = 9;
								continue;
								end_IL_0087:
								break;
							}
							goto IL_0c84;
							IL_0c7a:
							num4 = 21;
							goto IL_007f;
							IL_0d85:
							if ((uint)num3 <= 2u)
							{
								num5 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
								{
									num5 = 13;
								}
								goto IL_0087;
							}
							goto IL_0c84;
						}
						catch (Exception ex3)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex3, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex4 = ex3;
							int num19 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
							{
								num19 = 5;
							}
							while (true)
							{
								switch (num19)
								{
								default:
									if (num21 != 10)
									{
										if (num21 == 990)
										{
											goto IL_0e0f;
										}
										goto case 1;
									}
									CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex4, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
									num19 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
									{
										num19 = 1;
									}
									break;
								case 2:
								{
									_0024State = -2;
									int num20 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
									{
										num20 = 10;
									}
									num21 = num20;
									goto IL_0e0f;
								}
								case 1:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num19 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
									{
										num19 = 6;
									}
									break;
								case 0:
									return;
									IL_0e0f:
									num19 = num21;
									break;
								}
							}
						}
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 990);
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

		static VB_0024StateMachine_15_NamePipe_StartNamedPipeServer()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool toav6mTl7RhdKYMo4OTr()
		{
			return s5BNrMTl4CiYJjo2YPAe == null;
		}

		internal static VB_0024StateMachine_15_NamePipe_StartNamedPipeServer leqayPTlya4Mpsn64fk1()
		{
			return s5BNrMTl4CiYJjo2YPAe;
		}
	}

	public static int SYS_NamePipes_TimeOut;

	public static string SYS_NamePipes_Query;

	public static string SYS_NamePipes_PipeName;

	public static ArrayList SYS_NamePiles_ExistServer;

	public const string SYS_TEXT_NamePipes_PipeName_KCSInside_LisenceService = "KCS_Inside_LisenceService";

	public const string SYS_TEXT_NamePipes_PipeName_WDL_EtabsGEN = "KCS_WDL_EtabsGEN";

	public const string SYS_TEXT_NamePipes_PipeName_TMT_EtabsGEN = "KCS_TMT_EtabsGEN";

	public const int SYS_ID_NamePipes_ActionID_101_SoftCounter = 101;

	public const int SYS_ID_NamePipes_ActionID_111_CheckLisenceApiToken = 111;

	internal static clsFunc_NamePipes SslMxmTOlJf8pLRejG8K;

	static clsFunc_NamePipes()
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						return;
					case 4:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 3;
						}
						continue;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						SYS_NamePipes_TimeOut = 3000;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 4;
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
			SYS_NamePiles_ExistServer = new ArrayList();
			num = 11;
		}
	}

	public clsFunc_NamePipes()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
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

	public static string Get_NamePipes_PipeName_for_Query()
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
						break;
					}
					goto case 1;
				case 1:
					result = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(SYS_NamePipes_PipeName, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47E88E99 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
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

	[AsyncStateMachine(typeof(VB_0024StateMachine_13_NamePipe_CallPipe))]
	[DebuggerStepThrough]
	public static Task<cSTR_NamePipeMessage> NamePipe_CallPipe(string PipeName = "", string xQuery = "")
	{
		int num = 5;
		VB_0024StateMachine_13_NamePipe_CallPipe stateMachine = default;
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
							goto case 2;
						}
						stateMachine._0024VB_0024Local_xQuery = xQuery;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 8;
						}
						continue;
					case 1:
						return stateMachine._0024Builder.Task;
					case 0:
						stateMachine._0024State = -1;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 5;
						}
						continue;
					case 5:
						stateMachine = new VB_0024StateMachine_13_NamePipe_CallPipe();
						num3 = 4;
						continue;
					case 3:
						stateMachine._0024Builder = AsyncTaskMethodBuilder<cSTR_NamePipeMessage>.Create();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 8;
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
			stateMachine._0024VB_0024Local_PipeName = PipeName;
			num = 7;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
			{
				num = 12;
			}
		}
	}

	[AsyncStateMachine(typeof(VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query))]
	[DebuggerStepThrough]
	public static void NamePipe_StartNamedPipeServer_Query(string PipeName = "")
	{
		int num = 3;
		VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query stateMachine = default;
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
							stateMachine._0024VB_0024Local_PipeName = PipeName;
							num = 4;
							break;
						}
						goto end_IL_0014;
					case 2:
						return;
					case 1:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						stateMachine._0024State = -1;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						stateMachine = new VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query();
						num = 11;
						break;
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
		}
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_15_NamePipe_StartNamedPipeServer))]
	public void NamePipe_StartNamedPipeServer(string PipeName = "")
	{
		int num = 3;
		VB_0024StateMachine_15_NamePipe_StartNamedPipeServer stateMachine = default;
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
						stateMachine._0024State = -1;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 4;
						}
						continue;
					case 4:
						stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
						break;
					case 5:
						return;
					case 3:
						stateMachine = new VB_0024StateMachine_15_NamePipe_StartNamedPipeServer();
						num3 = 2;
						continue;
					case 1:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						stateMachine._0024VB_0024Me = this;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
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
			stateMachine._0024VB_0024Local_PipeName = PipeName;
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
			{
				num = 3;
			}
		}
	}

	private string ema11l9bd4(string P_0)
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
					result = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A69B32B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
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

	internal static bool Myq37CTOWleD8Et4pFTU()
	{
		return SslMxmTOlJf8pLRejG8K == null;
	}

	internal static clsFunc_NamePipes qqkjICTOPKmsyvmRJLNs()
	{
		return SslMxmTOlJf8pLRejG8K;
	}
}
