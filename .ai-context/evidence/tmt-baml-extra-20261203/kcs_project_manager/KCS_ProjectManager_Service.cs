using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using BipiwBsCPeGs0G6JUFA;
using CYJNnyMJ6nK08TNYbtw;
using PuSLf1srVwdKYRWRtX1;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using rPMJH5sDbvGuO94AGZy;

namespace kcs_project_manager;

public class KCS_ProjectManager_Service
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_8_Set_byFile : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<molFunc_PM.cSTR_ProjectInfo> _0024Builder;

		internal string _0024VB_0024Local_file_name;

		internal bool _0024VB_0024Local_isWith_LoadData;

		internal TaskAwaiter _0024A0;

		internal static VB_0024StateMachine_8_Set_byFile uxxd1xwLQibZK7CGuMF0;

		public VB_0024StateMachine_8_Set_byFile()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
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
			int num = 3;
			int num6 = default;
			TaskAwaiter awaiter = default;
			bool flag2 = default;
			bool flag = default;
			molFunc_PM.cSTR_ProjectInfo result = default;
			int num4 = default;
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
								goto case 3;
							}
							return;
						case 2:
							try
							{
								int num5;
								if (num4 != 0)
								{
									num5 = 12;
									goto IL_006e;
								}
								goto IL_0248;
								IL_006a:
								num5 = num6;
								goto IL_006e;
								IL_006e:
								while (true)
								{
									Action action;
									switch (num5)
									{
									case 2:
									case 24:
										molFunc_PM.Get_ProjectGroup_List();
										num5 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
										{
											num5 = 34;
										}
										continue;
									case 11:
										_0024A0 = awaiter;
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
										{
											num5 = 8;
										}
										continue;
									case 27:
										if (flag2)
										{
											goto IL_0160;
										}
										goto case 6;
									case 23:
										if (!flag)
										{
											num5 = 2;
											continue;
										}
										goto case 26;
									case 9:
										clsSYS_TYPE.SYS_KSM_Project_Info = molFunc_PM.Get_ProjectInfo_byFile(_0024VB_0024Local_file_name);
										num5 = 7;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
										{
											num5 = 32;
										}
										continue;
									case 12:
									case 16:
										hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.GIiMghCLSS();
										num5 = 28;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
										{
											num5 = 0;
										}
										continue;
									case 13:
									case 14:
										IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
										num5 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
										{
											num5 = 20;
										}
										continue;
									case 25:
										if (_Closure_0024__._0024I8_002D0 != null)
										{
											num5 = 30;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
											{
												num5 = 18;
											}
											continue;
										}
										action = (_Closure_0024__._0024I8_002D0 = [SpecialName] () =>
										{
											int num10 = 1;
											do
											{
												int num11 = num10;
												while (true)
												{
													switch (num11)
													{
													case 0:
														return;
													case 1:
														QxqLOksuASKi56J8Lvj.dQ6sbPq49D(metadata_file);
														num11 = 0;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
														{
															num11 = 4;
														}
														continue;
													}
													break;
												}
											}
											while (num10 == 989);
										});
										goto IL_0464;
									case 17:
										return;
									case 5:
									case 21:
										goto end_IL_006e;
									case 7:
										clsSYS_TYPE.KSM_Reset_Data();
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
										{
											num5 = 14;
										}
										continue;
									case 4:
										goto IL_0280;
									case 22:
										if (!APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
										{
											num5 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
											{
												num5 = 34;
											}
											continue;
										}
										goto case 13;
									case 28:
										result = null;
										num5 = 15;
										continue;
									case 19:
										metadata_file = clsSYS_TYPE.SYS_KSM_Project_Info.Find_MetaData_File();
										num5 = 25;
										continue;
									case 20:
										_0024A0 = default;
										num5 = 14;
										continue;
									case 15:
										goto end_IL_004b;
									case 3:
										awaiter = default;
										num5 = 6;
										continue;
									case 1:
										flag2 = (clsSYS_TYPE.SYS_KSM_Project_Info != null) & _0024VB_0024Local_isWith_LoadData;
										num5 = 27;
										continue;
									case 0:
										flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
										num5 = 18;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
										{
											num5 = 23;
										}
										continue;
									case 8:
									{
										ref AsyncTaskMethodBuilder<molFunc_PM.cSTR_ProjectInfo> reference = ref _0024Builder;
										VB_0024StateMachine_8_Set_byFile stateMachine = this;
										reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										num5 = 17;
										continue;
									}
									case 18:
										action = _Closure_0024__._0024I8_002D0;
										goto IL_0464;
									case 6:
										result = clsFunc_JSON.JSON_Make_Copy(clsSYS_TYPE.SYS_KSM_Project_Info);
										num5 = 10;
										continue;
									case 26:
										clsSYS_TYPE.SYS_KSM_Project_Info = null;
										num5 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
										{
											num5 = 28;
										}
										continue;
									case 10:
										goto end_IL_004b;
										IL_0464:
										awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI(action, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
										num5 = 22;
										continue;
									}
									if (num6 == 36)
									{
										awaiter = _0024A0;
										num5 = 20;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
										{
											num5 = 31;
										}
										continue;
									}
									goto IL_00f5;
									continue;
									end_IL_006e:
									break;
								}
								goto IL_0248;
								IL_0248:
								num4 = (_0024State = -1);
								int num7 = 36;
								goto IL_0066;
								IL_00f5:
								if (num6 == 1016)
								{
									goto IL_006a;
								}
								goto IL_0248;
								IL_0160:
								num7 = 19;
								goto IL_0066;
								IL_0066:
								num6 = num7;
								goto IL_006a;
								IL_0280:
								num4 = (_0024State = 0);
								num7 = 11;
								goto IL_0066;
								end_IL_004b:;
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception exception = ex;
								int num8 = 2;
								while (true)
								{
									switch (num8)
									{
									default:
										if (num9 != 10)
										{
											if (num9 == 990)
											{
												goto IL_04ae;
											}
											goto case 1;
										}
										return;
									case 0:
										_0024Builder.SetException(exception);
										num8 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
										{
											num8 = 4;
										}
										break;
									case 2:
										_0024State = -2;
										num8 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
										{
											num8 = 8;
										}
										break;
									case 1:
										{
											OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
											num9 = 10;
											goto IL_04ae;
										}
										IL_04ae:
										num8 = num9;
										break;
									}
								}
							}
							goto case 1;
						case 1:
							num4 = (_0024State = -2);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							num4 = _0024State;
							num3 = 2;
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
				_0024Builder.SetResult(result);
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

		static VB_0024StateMachine_8_Set_byFile()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Sp1oQKwLGSnmwIIOp8q1()
		{
			return uxxd1xwLQibZK7CGuMF0 == null;
		}

		internal static VB_0024StateMachine_8_Set_byFile T5yr7kwLJq74TvE7gQ8d()
		{
			return uxxd1xwLQibZK7CGuMF0;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_9_Save_Data : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal TaskAwaiter _0024A0;

		private static VB_0024StateMachine_9_Save_Data LbaHNhwLF3rBkFb3oPE2;

		public VB_0024StateMachine_9_Save_Data()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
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
			int num = 1;
			bool flag_isDoing_Save = default;
			int num6 = default;
			bool flag_isPending_Save = default;
			TaskAwaiter awaiter = default;
			int num4 = default;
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
								goto end_IL_0014;
							}
							try
							{
								int num5;
								if (num4 == 0)
								{
									num5 = 15;
									goto IL_00f0;
								}
								goto IL_0182;
								IL_0182:
								flag_isDoing_Save = Flag_isDoing_Save;
								num5 = 26;
								goto IL_00f0;
								IL_00f0:
								while (true)
								{
									int num7;
									Action action;
									switch (num5)
									{
									case 1:
										return;
									default:
										if (num6 != 34)
										{
											if (num6 == 1014)
											{
												goto IL_00ec;
											}
											goto case 11;
										}
										Flag_isPending_Save = true;
										num7 = 25;
										goto IL_00e8;
									case 10:
									case 22:
										break;
									case 6:
										flag_isPending_Save = Flag_isPending_Save;
										num5 = 19;
										continue;
									case 8:
										if (_Closure_0024__._0024I9_002D0 == null)
										{
											num5 = 7;
											continue;
										}
										goto case 9;
									case 19:
										if (flag_isPending_Save)
										{
											num5 = 29;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
											{
												num5 = 11;
											}
											continue;
										}
										goto end_IL_00f0;
									case 21:
										awaiter = default;
										num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
										{
											num5 = 34;
										}
										continue;
									case 23:
										Flag_isPending_Save = false;
										num5 = 8;
										continue;
									case 0:
										num4 = (_0024State = 0);
										num7 = 18;
										goto IL_00e8;
									case 16:
										if (!APllTpTHcotlstgFLXom.DwUTAOlWLtI(ref awaiter, APllTpTHcotlstgFLXom.VsHTHExDqtl))
										{
											num5 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
											{
												num5 = 9;
											}
											continue;
										}
										goto case 3;
									case 4:
										_0024A0 = default;
										num5 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
										{
											num5 = 34;
										}
										continue;
									case 3:
									case 13:
										IWO64HTHDY5EiqDPfJfT.DwUTAOlWLtI(ref awaiter, IWO64HTHDY5EiqDPfJfT.iV4THRL3kRu);
										num5 = 21;
										continue;
									case 26:
										if (flag_isDoing_Save)
										{
											num7 = 34;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
											{
												num7 = 32;
											}
											goto IL_00e8;
										}
										goto case 11;
									case 18:
										_0024A0 = awaiter;
										num5 = 2;
										continue;
									case 25:
										goto end_IL_00f0;
									case 12:
										Flag_isDoing_Save = false;
										num5 = 23;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
										{
											num5 = 6;
										}
										continue;
									case 9:
										action = _Closure_0024__._0024I9_002D0;
										goto IL_048e;
									case 11:
									case 14:
										Flag_isDoing_Save = true;
										num5 = 23;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
										{
											num5 = 24;
										}
										continue;
									case 5:
										awaiter = _0024A0;
										num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
										{
											num5 = 4;
										}
										continue;
									case 2:
									{
										ref AsyncVoidMethodBuilder reference = ref _0024Builder;
										VB_0024StateMachine_9_Save_Data stateMachine = this;
										reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
										{
											num5 = 21;
										}
										continue;
									}
									case 15:
									case 20:
									case 24:
										num4 = (_0024State = -1);
										num5 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
										{
											num5 = 29;
										}
										continue;
									case 7:
										action = (_Closure_0024__._0024I9_002D0 = [SpecialName] () =>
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
													case 0:
														return;
													case 1:
														break;
													}
													goto IL_0036;
													IL_0021:
													if (num10 == 989)
													{
														break;
													}
													goto IL_0036;
													IL_0036:
													QxqLOksuASKi56J8Lvj.xoCsBY0yPa(metadata_file);
													num11 = 0;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
													{
														num11 = 2;
													}
												}
											}
										});
										goto IL_048e;
									case 17:
										goto end_IL_00f0;
										IL_00e8:
										num6 = num7;
										goto IL_00ec;
										IL_00ec:
										num5 = num6;
										continue;
										IL_048e:
										awaiter = kLqbYCTHnGSTaxqoy6uG.DwUTAOlWLtI(GN9v7gTVfChordAS3ZVv.DwUTAOlWLtI(action, GN9v7gTVfChordAS3ZVv.fDcTVsjwVlb), kLqbYCTHnGSTaxqoy6uG.PglTH0opAUB);
										num5 = 16;
										continue;
									}
									goto IL_0182;
									continue;
									end_IL_00f0:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num8 = 2;
								while (true)
								{
									switch (num8)
									{
									default:
										if (num9 == 10)
										{
											return;
										}
										if (num9 == 990)
										{
											goto IL_04d8;
										}
										goto case 0;
									case 0:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num9 = 10;
										goto IL_04d8;
									case 2:
										_0024State = -2;
										num8 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num8 = 1;
										}
										break;
									case 1:
										{
											CUOInSTHgacMP81uUDK9.DwUTAOlWLtI(ref _0024Builder, ex2, CUOInSTHgacMP81uUDK9.dIPTHdMLOQi);
											num8 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
											{
												num8 = 3;
											}
											break;
										}
										IL_04d8:
										num8 = num9;
										break;
									}
								}
							}
							goto case 2;
						case 1:
							break;
						case 0:
							return;
						case 3:
							WAjgZBTH6BTvAamPk5t0.DwUTAOlWLtI(ref _0024Builder, WAjgZBTH6BTvAamPk5t0.sTuTHOOuBiy);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							num4 = (_0024State = -2);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					if (num2 != 991)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
				}
				num4 = _0024State;
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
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

		static VB_0024StateMachine_9_Save_Data()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool uhqMwLwLlqxw45fD6GYr()
		{
			return LbaHNhwLF3rBkFb3oPE2 == null;
		}

		internal static VB_0024StateMachine_9_Save_Data FiLYT7wLWmyR28AHSCNA()
		{
			return LbaHNhwLF3rBkFb3oPE2;
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Action _0024I8_002D0;

		public static Action _0024I9_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I11_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, DateTime> _0024I11_002D1;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I12_002D0;

		public static Func<string, bool> _0024I13_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I14_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I15_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I16_002D0;

		public static Func<molFunc_PM.cSTR_ProjectFolder, bool> _0024I17_002D0;

		private static _Closure_0024__ pilFtewLP4mIo9AQgOr2;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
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
							return;
						case 2:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							break;
						case 1:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num3 = 3;
							}
							continue;
						case 0:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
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
				_0024I = new _Closure_0024__();
				num = 10;
			}
		}

		[SpecialName]
		internal void _Lambda_0024__8_002D0()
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
						QxqLOksuASKi56J8Lvj.dQ6sbPq49D(metadata_file);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num2 = 4;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}

		[SpecialName]
		internal void _Lambda_0024__9_002D0()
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
					QxqLOksuASKi56J8Lvj.xoCsBY0yPa(metadata_file);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
					{
						num2 = 2;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__11_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 3;
			bool result = default;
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
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 1;
						case 3:
							if (x.xdata == null)
							{
								goto end_IL_0010;
							}
							goto case 0;
						case 0:
							num4 = (((x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectFolder) | (x.xdata.type == molFunc_PM.ENUM_FolderType.None)) ? 1 : 0);
							break;
						case 1:
						case 4:
							return result;
						case 2:
							num4 = 0;
							break;
						}
						result = (byte)num4 != 0;
						num3 = 4;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 2;
			}
		}

		[SpecialName]
		internal DateTime _Lambda_0024__11_002D1(molFunc_PM.cSTR_ProjectFolder x)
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
						goto IL_0025;
					case 1:
						updated_at = x.xdata.updated_at;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0089;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0089;
					IL_0089:
					return updated_at;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__12_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 1;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 991)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 2:
					case 3:
						return result;
					case 0:
						num3 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.DESCIPLINE_ARC) ? 1 : 0);
						break;
					case 1:
						if (x.xdata != null)
						{
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
							{
								num2 = 7;
							}
							continue;
						}
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
					{
						num2 = 2;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__13_002D0(string x)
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
						result = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(KiRbgQTrutXMIXntl5rW.DwUTAOlWLtI(x, KiRbgQTrutXMIXntl5rW.kv0TrC61e7G), LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB7FF88 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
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
		internal bool _Lambda_0024__14_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 1;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 991)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 2:
					case 3:
						return result;
					case 0:
						num3 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.DESCIPLINE_FOLDER_STR_CAD) ? 1 : 0);
						break;
					case 1:
						if (x.xdata != null)
						{
							num2 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
							{
								num2 = 0;
							}
							continue;
						}
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
					{
						num2 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__15_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 4;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 2:
						num3 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.FuntionFolder_XREF) ? 1 : 0);
						break;
					case 4:
						if (x.xdata == null)
						{
							num2 = 3;
							continue;
						}
						goto case 2;
					case 0:
					case 1:
						return result;
					case 3:
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
					{
						num2 = 1;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__16_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 4;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 4:
						if (x.xdata == null)
						{
							num2 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
							{
								num2 = 2;
							}
							continue;
						}
						goto case 1;
					case 0:
					case 2:
						return result;
					case 1:
						num3 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.DESCIPLINE_FOLDER_STR_ETABS) ? 1 : 0);
						break;
					case 3:
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
					{
						num2 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__17_002D0(molFunc_PM.cSTR_ProjectFolder x)
		{
			int num = 2;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3;
					switch (num2)
					{
					default:
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 2:
						if (x.xdata == null)
						{
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
							{
								num2 = 1;
							}
							continue;
						}
						goto case 3;
					case 0:
					case 4:
						return result;
					case 3:
						num3 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.FuntionFolder_XREF) ? 1 : 0);
						break;
					case 1:
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
					{
						num2 = 1;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		internal static bool A5drQiwLS6Lm9HnGAGrJ()
		{
			return pilFtewLP4mIo9AQgOr2 == null;
		}

		internal static _Closure_0024__ IYA819wLz5mqlAnMmBHk()
		{
			return pilFtewLP4mIo9AQgOr2;
		}
	}

	public static string metadata_file;

	private static string _Open_Project;

	private static bool Flag_isDoing_Save;

	private static bool Flag_isPending_Save;

	private static KCS_ProjectManager_Service CcuuEGw8Gyq226SOARbv;

	public static string Open_Project
	{
		get
		{
			int num = 2;
			string open_Project = default;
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
						return open_Project;
					case 2:
						open_Project = _Open_Project;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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
					_Open_Project = value;
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public KCS_ProjectManager_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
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

	[AsyncStateMachine(typeof(VB_0024StateMachine_8_Set_byFile))]
	[DebuggerStepThrough]
	public static Task<molFunc_PM.cSTR_ProjectInfo> Set_byFile(string file_name, bool isWith_LoadData = true)
	{
		int num = 1;
		VB_0024StateMachine_8_Set_byFile stateMachine = default;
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
						if (num2 == 12)
						{
							stateMachine._0024VB_0024Local_isWith_LoadData = isWith_LoadData;
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto end_IL_0014;
					case 3:
						return stateMachine._0024Builder.Task;
					case 4:
						stateMachine._0024State = -1;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						stateMachine = new VB_0024StateMachine_8_Set_byFile();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
						{
							num3 = 6;
						}
						continue;
					case 5:
						stateMachine._0024Builder.Start(ref stateMachine);
						num3 = 3;
						continue;
					case 2:
						stateMachine._0024Builder = AsyncTaskMethodBuilder<molFunc_PM.cSTR_ProjectInfo>.Create();
						num3 = 5;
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
			while (num2 == 993);
			stateMachine._0024VB_0024Local_file_name = file_name;
			num = 3;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
			{
				num = 12;
			}
		}
	}

	[AsyncStateMachine(typeof(VB_0024StateMachine_9_Save_Data))]
	[DebuggerStepThrough]
	public static void Save_Data()
	{
		int num = 3;
		VB_0024StateMachine_9_Save_Data stateMachine = default;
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
					case 2:
						stateMachine._0024State = -1;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						goto end_IL_0010;
					case 3:
						stateMachine = new VB_0024StateMachine_9_Save_Data();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						break;
					}
					goto IL_00b0;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00b0;
					IL_00b0:
					stateMachine._0024Builder = P87iJmTwT3gDMTa9e47p.DwUTAOlWLtI(P87iJmTwT3gDMTa9e47p.AvATwwmtFJW);
					num3 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
					{
						num3 = 0;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			stateMachine._0024Builder.Start(ref stateMachine);
			num = 10;
		}
	}

	public static void ProjectManager_Start_FileWatcherService()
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
					switch (num3)
					{
					case 7:
						molFunc_PM.Get_ProjectGroup_List();
						num3 = 6;
						continue;
					case 4:
						if (flag)
						{
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 7;
					case 2:
						molFunc_PM.SYS_PM_FileWatcher.File_Changed += molFunc_PM.Event_FileChanged;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 5;
						}
						continue;
					case 1:
						return;
					case 3:
						return;
					case 5:
						goto end_IL_0010;
					case 0:
						molFunc_PM.SYS_PM_FileWatcher.Start();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 11;
						}
						continue;
					case 6:
						molFunc_PM.SYS_PM_FileWatcher = new SmartFolderWatcher(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 14;
						}
						continue;
					}
					switch (num2)
					{
					case 995:
						break;
					default:
						return;
					case 14:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 4;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.GIiMghCLSS();
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
			{
				num = 12;
			}
		}
	}

	public static List<molFunc_PM.cSTR_ProjectFolder> Get_Project_List()
	{
		int num = 7;
		List<molFunc_PM.cSTR_ProjectFolder> result = default;
		bool flag = default;
		List<molFunc_PM.cSTR_ProjectFolder> list = default;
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
							goto case 7;
						}
						goto case 0;
					case 7:
						hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.GIiMghCLSS();
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
					case 4:
						return result;
					case 2:
						break;
					case 5:
						if (flag)
						{
							num3 = 8;
							continue;
						}
						goto case 3;
					case 3:
						molFunc_PM.Get_ProjectGroup_List();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num3 = 1;
						}
						continue;
					case 8:
						result = new List<molFunc_PM.cSTR_ProjectFolder>();
						num3 = 4;
						continue;
					case 6:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(hSe58ZsEnpEA2NYeDPw.SYS_Program_Config.PM_WorkingFolder, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 5;
						continue;
					case 1:
						list = molFunc_PM.Data_ProjectFolders.Where([SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 3;
							bool result2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									int num6 = num5;
									while (true)
									{
										int num7;
										switch (num6)
										{
										default:
											if (num5 == 992)
											{
												goto end_IL_0014;
											}
											goto case 1;
										case 3:
											if (x.xdata == null)
											{
												goto end_IL_0010;
											}
											goto case 0;
										case 0:
											num7 = (((x.xdata.type == molFunc_PM.ENUM_FolderType.ProjectFolder) | (x.xdata.type == molFunc_PM.ENUM_FolderType.None)) ? 1 : 0);
											break;
										case 1:
										case 4:
											return result2;
										case 2:
											num7 = 0;
											break;
										}
										result2 = (byte)num7 != 0;
										num6 = 4;
										continue;
										end_IL_0014:
										break;
									}
									continue;
									end_IL_0010:
									break;
								}
								num4 = 2;
							}
						}).OrderByDescending([SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 1;
							DateTime updated_at = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										goto IL_0025;
									case 1:
										updated_at = x.xdata.updated_at;
										num5 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num5 = 0;
										}
										continue;
									case 0:
									case 2:
										break;
									}
									goto IL_0089;
									IL_0025:
									if (num4 == 990)
									{
										break;
									}
									goto IL_0089;
									IL_0089:
									return updated_at;
								}
							}
						}).ToList();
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
			result = list;
			num = 15;
		}
	}

	public static string Get_Folder_ARC()
	{
		int num = 1;
		bool flag = default;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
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
						if (num2 != 14 && num2 == 995)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 0:
						flag = cSTR_ProjectFolder != null;
						num3 = 7;
						continue;
					case 2:
					case 5:
						break;
					case 3:
					case 6:
						return result;
					case 7:
						if (!flag)
						{
							num3 = 5;
							continue;
						}
						goto case 4;
					case 4:
						result = cSTR_ProjectFolder.local_path;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
						{
							num3 = 9;
						}
						continue;
					case 1:
						cSTR_ProjectFolder = clsSYS_TYPE.SYS_KSM_Project_Info.folder_list.FirstOrDefault([SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 1;
							bool result2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									int num6;
									switch (num5)
									{
									default:
										if (num4 == 991)
										{
											goto end_IL_0014;
										}
										goto case 2;
									case 2:
									case 3:
										return result2;
									case 0:
										num6 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.DESCIPLINE_ARC) ? 1 : 0);
										break;
									case 1:
										if (x.xdata != null)
										{
											num5 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
											{
												num5 = 7;
											}
											continue;
										}
										num6 = 0;
										break;
									}
									result2 = (byte)num6 != 0;
									num5 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
									{
										num5 = 2;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						});
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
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
			result = "";
			num = 14;
		}
	}

	public static string Find_ARC_file()
	{
		int num = 12;
		string folder_ARC = default;
		string result = default;
		bool flag2 = default;
		string text = default;
		List<string> source = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						num4 = 1;
						goto IL_0202;
					case 12:
						folder_ARC = Get_Folder_ARC();
						num3 = 11;
						continue;
					case 3:
						result = "";
						num3 = 7;
						continue;
					case 11:
						if (folder_ARC == null)
						{
							num = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
							{
								num = 9;
							}
							break;
						}
						goto case 8;
					case 14:
						if (flag2)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 9;
					case 8:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(folder_ARC, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_0202;
					case 0:
					case 2:
					case 5:
					case 7:
						return result;
					case 13:
						result = text;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						flag2 = text != null;
						num3 = 14;
						continue;
					case 10:
						source = Helper_Func.Get_Files_in_Folder(folder_ARC);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 6;
						}
						continue;
					case 9:
						result = "";
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto case 10;
					case 6:
						{
							text = source.FirstOrDefault((_Closure_0024__._0024I13_002D0 == null) ? (_Closure_0024__._0024I13_002D0 = [SpecialName] (string x) =>
							{
								int num5 = 1;
								bool result2 = default;
								while (true)
								{
									int num6 = num5;
									while (true)
									{
										switch (num6)
										{
										default:
											if (num5 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 2:
											return result2;
										case 1:
											result2 = hm5Lf8T91J0nf8l4PiTu.DwUTAOlWLtI(LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(KiRbgQTrutXMIXntl5rW.DwUTAOlWLtI(x, KiRbgQTrutXMIXntl5rW.kv0TrC61e7G), LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB7FF88 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), hm5Lf8T91J0nf8l4PiTu.W2jT9ZTw5Ba);
											num6 = 2;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
											{
												num6 = 0;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure_0024__._0024I13_002D0);
							num = 4;
							break;
						}
						IL_0202:
						flag = (byte)num4 != 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 18;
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

	public static string Get_Folder_STR_CAD()
	{
		int num = 5;
		string result = default;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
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
							goto case 2;
						}
						result = cSTR_ProjectFolder.local_path;
						num3 = 6;
						continue;
					case 0:
						if (flag)
						{
							num = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
							{
								num = 13;
							}
							break;
						}
						goto case 1;
					case 2:
					case 3:
					case 6:
						return result;
					case 4:
						flag = cSTR_ProjectFolder != null;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 8;
						}
						continue;
					case 1:
						result = "";
						num = 3;
						break;
					case 5:
						cSTR_ProjectFolder = clsSYS_TYPE.SYS_KSM_Project_Info.folder_list.FirstOrDefault((_Closure_0024__._0024I14_002D0 == null) ? (_Closure_0024__._0024I14_002D0 = [SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 1;
							bool result2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									int num6;
									switch (num5)
									{
									default:
										if (num4 == 991)
										{
											goto end_IL_0014;
										}
										goto case 1;
									case 2:
									case 3:
										return result2;
									case 0:
										num6 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.DESCIPLINE_FOLDER_STR_CAD) ? 1 : 0);
										break;
									case 1:
										if (x.xdata != null)
										{
											num5 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
											{
												num5 = 0;
											}
											continue;
										}
										num6 = 0;
										break;
									}
									result2 = (byte)num6 != 0;
									num5 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num5 = 0;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I14_002D0);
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

	public static string Get_Folder_STR_CAD_XREF()
	{
		int num = 4;
		bool flag = default;
		string result = default;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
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
							goto case 2;
						}
						if (flag)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 7;
							}
							continue;
						}
						goto case 0;
					case 1:
						result = cSTR_ProjectFolder.local_path;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 6;
						}
						continue;
					case 0:
						result = "";
						num3 = 2;
						continue;
					case 2:
					case 5:
					case 6:
						return result;
					case 3:
						break;
					case 4:
						cSTR_ProjectFolder = clsSYS_TYPE.SYS_KSM_Project_Info.folder_list.FirstOrDefault((_Closure_0024__._0024I15_002D0 == null) ? (_Closure_0024__._0024I15_002D0 = [SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 4;
							bool result2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									int num6;
									switch (num5)
									{
									default:
										if (num4 == 992)
										{
											goto end_IL_0014;
										}
										goto case 3;
									case 2:
										num6 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.FuntionFolder_XREF) ? 1 : 0);
										break;
									case 4:
										if (x.xdata == null)
										{
											num5 = 3;
											continue;
										}
										goto case 2;
									case 0:
									case 1:
										return result2;
									case 3:
										num6 = 0;
										break;
									}
									result2 = (byte)num6 != 0;
									num5 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
									{
										num5 = 1;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I15_002D0);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 3;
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
			flag = cSTR_ProjectFolder != null;
			num = 13;
		}
	}

	public static string Get_Folder_STR_Etabs()
	{
		int num = 5;
		bool flag = default;
		string result = default;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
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
							goto IL_0043;
						}
						if (flag)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 4:
						goto end_IL_0010;
					case 1:
						result = "";
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
					case 3:
					case 6:
						return result;
					case 0:
						result = cSTR_ProjectFolder.local_path;
						num3 = 3;
						continue;
					case 5:
						break;
					}
					goto IL_00fd;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_00fd;
					IL_00fd:
					cSTR_ProjectFolder = clsSYS_TYPE.SYS_KSM_Project_Info.folder_list.FirstOrDefault((_Closure_0024__._0024I16_002D0 == null) ? (_Closure_0024__._0024I16_002D0 = [SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
					{
						int num4 = 4;
						bool result2 = default;
						while (true)
						{
							int num5 = num4;
							while (true)
							{
								int num6;
								switch (num5)
								{
								default:
									if (num4 == 992)
									{
										goto end_IL_0014;
									}
									goto case 3;
								case 4:
									if (x.xdata == null)
									{
										num5 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
										{
											num5 = 2;
										}
										continue;
									}
									goto case 1;
								case 0:
								case 2:
									return result2;
								case 1:
									num6 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.DESCIPLINE_FOLDER_STR_ETABS) ? 1 : 0);
									break;
								case 3:
									num6 = 0;
									break;
								}
								result2 = (byte)num6 != 0;
								num5 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
								{
									num5 = 0;
								}
								continue;
								end_IL_0014:
								break;
							}
						}
					}) : _Closure_0024__._0024I16_002D0);
					num3 = 4;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = cSTR_ProjectFolder != null;
			num = 13;
		}
	}

	public static string Get_PreviewImage_Filename()
	{
		int num = 5;
		bool flag = default;
		string result = default;
		molFunc_PM.cSTR_ProjectFolder cSTR_ProjectFolder = default;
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
							goto case 0;
						}
						if (!flag)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 3;
					case 1:
					case 6:
						result = "";
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
					case 2:
					case 7:
						return result;
					case 3:
						result = OWDLj6TEoC0aRlTJDjSj.DwUTAOlWLtI(cSTR_ProjectFolder.local_path, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2195419F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad), OWDLj6TEoC0aRlTJDjSj.qGJTEIBseYV);
						num3 = 7;
						continue;
					case 4:
						break;
					case 5:
						cSTR_ProjectFolder = clsSYS_TYPE.SYS_KSM_Project_Info.folder_list.FirstOrDefault((_Closure_0024__._0024I17_002D0 == null) ? (_Closure_0024__._0024I17_002D0 = [SpecialName] (molFunc_PM.cSTR_ProjectFolder x) =>
						{
							int num4 = 2;
							bool result2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									int num6;
									switch (num5)
									{
									default:
										if (num4 == 992)
										{
											goto end_IL_0014;
										}
										goto case 2;
									case 2:
										if (x.xdata == null)
										{
											num5 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
											{
												num5 = 1;
											}
											continue;
										}
										goto case 3;
									case 0:
									case 4:
										return result2;
									case 3:
										num6 = ((x.xdata.type == molFunc_PM.ENUM_FolderType.FuntionFolder_XREF) ? 1 : 0);
										break;
									case 1:
										num6 = 0;
										break;
									}
									result2 = (byte)num6 != 0;
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
									{
										num5 = 1;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I17_002D0);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 4;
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
			flag = cSTR_ProjectFolder != null;
			num = 14;
		}
	}

	public static bool Check_ProjectFolder(string local_path)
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
					result = gdkHsOsimrAkVfIHjIQ.UYlskId0lZ(local_path);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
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

	public static bool Fix_ProjectFolder(string local_path)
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
				case 0:
				case 1:
					return result;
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
				result = gdkHsOsimrAkVfIHjIQ.DJws3AIhRb(local_path);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public static bool Check_Layer_Setting()
	{
		int num = 21;
		bool result = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag3 = default;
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
					int num5;
					int num4;
					int num7;
					int num6;
					switch (num3)
					{
					default:
						if (num2 != 36)
						{
							if (num2 == 1017)
							{
								goto end_IL_0014;
							}
							goto case 14;
						}
						result = false;
						num3 = 8;
						continue;
					case 11:
					case 24:
						result = true;
						num3 = 26;
						continue;
					case 1:
						num5 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(clsSYS_TYPE.SYS_KSM_Layer_Wall_ARC, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_03dd;
					case 15:
						result = false;
						num3 = 2;
						continue;
					case 20:
						if (flag4)
						{
							goto end_IL_0010;
						}
						goto case 23;
					case 17:
						num4 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(clsSYS_TYPE.SYS_KSM_Layer_Column_ARC, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_03bb;
					case 9:
						if (clsSYS_TYPE.SYS_KSM_Layer_Door_ARC != null)
						{
							num3 = 6;
							continue;
						}
						num7 = 1;
						break;
					case 21:
						flag4 = clsSYS_TYPE.SYS_KSM_Project_Info == null;
						num3 = 20;
						continue;
					case 12:
						if (clsSYS_TYPE.SYS_KSM_Layer_Wall_ARC == null)
						{
							num3 = 14;
							continue;
						}
						goto case 1;
					case 25:
						result = false;
						num3 = 5;
						continue;
					case 10:
					case 16:
						if (clsSYS_TYPE.SYS_KSM_Layer_Column_ARC == null)
						{
							num3 = 22;
							continue;
						}
						goto case 17;
					case 23:
						if (clsSYS_TYPE.SYS_KSM_Layer_Axis_ARC != null)
						{
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num3 = 3;
							}
							continue;
						}
						num6 = 1;
						goto IL_03ae;
					case 3:
						if (!flag5)
						{
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num3 = 23;
							}
							continue;
						}
						goto case 25;
					case 29:
						result = false;
						num3 = 4;
						continue;
					case 0:
					case 2:
					case 4:
					case 5:
					case 8:
					case 26:
					case 28:
						return result;
					case 13:
						if (flag3)
						{
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 12;
					case 27:
						if (flag2)
						{
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 15;
							}
							continue;
						}
						goto case 9;
					case 6:
						num7 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(clsSYS_TYPE.SYS_KSM_Layer_Door_ARC, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						break;
					case 19:
						num6 = ((P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(clsSYS_TYPE.SYS_KSM_Layer_Axis_ARC, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0) ? 1 : 0);
						goto IL_03ae;
					case 7:
						if (!flag)
						{
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 28;
							}
							continue;
						}
						goto case 29;
					case 18:
						result = false;
						num3 = 28;
						continue;
					case 22:
						num4 = 1;
						goto IL_03bb;
					case 14:
						{
							num5 = 1;
							goto IL_03dd;
						}
						IL_03bb:
						flag3 = (byte)num4 != 0;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 13;
						}
						continue;
						IL_03dd:
						flag2 = (byte)num5 != 0;
						num3 = 27;
						continue;
						IL_03ae:
						flag = (byte)num6 != 0;
						num3 = 7;
						continue;
					}
					flag5 = (byte)num7 != 0;
					num3 = 3;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 36;
		}
	}

	static KCS_ProjectManager_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool T1pRgfw8Jejm9RlIjyOl()
	{
		return CcuuEGw8Gyq226SOARbv == null;
	}

	internal static KCS_ProjectManager_Service ynNtZnw8FG4Y5SUcTcJd()
	{
		return CcuuEGw8Gyq226SOARbv;
	}
}
