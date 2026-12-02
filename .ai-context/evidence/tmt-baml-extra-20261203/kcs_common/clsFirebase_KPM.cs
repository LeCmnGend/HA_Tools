using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CYJNnyMJ6nK08TNYbtw;
using FireSharp;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsFirebase_KPM
{
	[CompilerGenerated]
	private sealed class VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<string> _0024Builder;

		internal int _0024VB_0024Local_workgroup_id;

		internal FirebaseResponse _0024VB_0024ResumableLocal_res_00240;

		internal TaskAwaiter<FirebaseResponse> _0024A0;

		internal static VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup oYAjxaw5SH25v9EwK3SR;

		public VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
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

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = 2;
			TaskAwaiter<FirebaseResponse> awaiter = default;
			int num6 = default;
			string result = default;
			int num4 = default;
			int num10 = default;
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
							if (num2 != 10)
							{
								goto end_IL_0014;
							}
							try
							{
								int num5;
								if (num4 == 0)
								{
									num5 = 14;
									goto IL_0098;
								}
								goto IL_0195;
								IL_0195:
								awaiter = AakGgiTuBs9sNrCR4q4I.DwUTAOlWLtI(client, yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9BBB77 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(_0024VB_0024Local_workgroup_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), AakGgiTuBs9sNrCR4q4I.KB9Tubipt5P).GetAwaiter();
								num5 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
								{
									num5 = 7;
								}
								goto IL_0098;
								IL_0098:
								while (true)
								{
									switch (num5)
									{
									default:
										switch (num6)
										{
										case 1003:
											break;
										default:
											goto end_IL_0098;
										case 23:
											_0024A0 = default;
											num5 = 13;
											continue;
										}
										goto IL_0094;
									case 1:
										_0024A0 = awaiter;
										num5 = 19;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
										{
											num5 = 4;
										}
										continue;
									case 4:
									{
										ref AsyncTaskMethodBuilder<string> reference = ref _0024Builder;
										VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup stateMachine = this;
										reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
										num5 = 6;
										continue;
									}
									case 9:
									{
										awaiter = _0024A0;
										int num7 = 23;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
										{
											num7 = 22;
										}
										num6 = num7;
										goto IL_0094;
									}
									case 3:
									case 10:
										break;
									case 5:
									case 11:
									case 13:
									{
										FirebaseResponse result2 = awaiter.GetResult();
										awaiter = default;
										_0024VB_0024ResumableLocal_res_00240 = result2;
										num5 = 16;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
										{
											num5 = 0;
										}
										continue;
									}
									case 6:
										return;
									case 0:
										result = bkCItZToukML3dOVjax4.DwUTAOlWLtI(sKdPs6Tu2jfuDP8SCyZr.DwUTAOlWLtI(_0024VB_0024ResumableLocal_res_00240, sKdPs6Tu2jfuDP8SCyZr.d0MTuKdnbfg), bkCItZToukML3dOVjax4.xQtToCFxBS8);
										num5 = 15;
										continue;
									case 8:
									case 12:
									case 14:
										num4 = (_0024State = -1);
										num5 = 9;
										continue;
									case 7:
										if (awaiter.IsCompleted)
										{
											num5 = 5;
											continue;
										}
										goto case 2;
									case 2:
										num4 = (_0024State = 0);
										num5 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
										{
											num5 = 1;
										}
										continue;
									case 15:
										goto end_IL_0098;
										IL_0094:
										num5 = num6;
										continue;
									}
									goto IL_0195;
									continue;
									end_IL_0098:
									break;
								}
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
										switch (num10)
										{
										case 990:
											break;
										default:
											return;
										case 10:
											_0024Builder.SetException(exception);
											num8 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
											{
												num8 = 9;
											}
											goto end_IL_0323;
										}
										goto IL_031f;
									case 2:
									{
										_0024State = -2;
										int num9 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
										{
											num9 = 4;
										}
										num10 = num9;
										goto IL_031f;
									}
									case 0:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num8 = 1;
										break;
									case 1:
										return;
										IL_031f:
										num8 = num10;
										break;
										end_IL_0323:
										break;
									}
								}
							}
							goto case 3;
						case 3:
							num4 = (_0024State = -2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 7;
							}
							continue;
						case 1:
							_0024Builder.SetResult(result);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 0;
							}
							continue;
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
				while (num2 == 991);
				num4 = _0024State;
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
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

		static VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool MxVwMAw5z9ZF8kBdn8yb()
		{
			return oYAjxaw5SH25v9EwK3SR == null;
		}

		internal static VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup McJWxNwHAhOG65Ws55Wx()
		{
			return oYAjxaw5SH25v9EwK3SR;
		}
	}

	private static FirebaseConfig fcon;

	private static IFirebaseClient client;

	internal static clsFirebase_KPM FkYK3VTQJeOSQAXQJFkr;

	static clsFirebase_KPM()
	{
		int num = 4;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						FirebaseConfig firebaseConfig = new FirebaseConfig();
						AnUB4iTkPJT5hAs3LuEa.DwUTAOlWLtI(firebaseConfig, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x13D1CD8E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), AnUB4iTkPJT5hAs3LuEa.shETkSmx9T2);
						DrqWj5Tkzte2LHKR5eY2.DwUTAOlWLtI(firebaseConfig, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211F613 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), DrqWj5Tkzte2LHKR5eY2.q47T3AbVq3d);
						fcon = firebaseConfig;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 0;
						}
						continue;
					}
					case 4:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num = 3;
						break;
					case 2:
						return;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num = 11;
						}
						break;
					case 0:
						client = new FirebaseClient(fcon);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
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
		}
	}

	public clsFirebase_KPM()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 4;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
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

	public static void FireBase_KPM_Pusher(int workgroup_id, string anfa, string user_passcode, string xTime)
	{
		int num = 1;
		KCS_ProjectManager_Signal_Data data = default;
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
					data = new KCS_ProjectManager_Signal_Data
					{
						anfa = anfa,
						beta = user_passcode,
						gamma = xTime
					};
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
					{
						num2 = 6;
					}
					continue;
				case 2:
					return;
				case 0:
					break;
				}
				goto IL_0078;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0078;
				IL_0078:
				SetResponse setResponse = client.Set(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997B51F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(workgroup_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), data);
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
				{
					num2 = 3;
				}
			}
		}
	}

	public static void FireBase_KPM_Pusher_forUser(int user_id, string anfa, string user_passcode, string xTime)
	{
		int num = 1;
		KCS_ProjectManager_Signal_Data data = default;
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
					return;
				case 1:
					data = new KCS_ProjectManager_Signal_Data
					{
						anfa = anfa,
						beta = user_passcode,
						gamma = xTime
					};
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
					break;
				}
				goto IL_0078;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0078;
				IL_0078:
				SetResponse setResponse = client.Set(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C60BF7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(user_id, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), data);
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
				{
					num2 = 5;
				}
			}
		}
	}

	[AsyncStateMachine(typeof(VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup))]
	[DebuggerStepThrough]
	public static Task<string> FireBase_KPM_GetData_WorkGroup(int workgroup_id)
	{
		int num = 3;
		VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup stateMachine = default;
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
							goto end_IL_0014;
						case 11:
							return stateMachine._0024Builder.Task;
						}
						goto end_IL_0010;
					case 1:
						stateMachine._0024Builder = AsyncTaskMethodBuilder<string>.Create();
						num3 = 4;
						continue;
					case 0:
						stateMachine._0024State = -1;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 8;
						}
						continue;
					case 2:
						stateMachine._0024VB_0024Local_workgroup_id = workgroup_id;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 11;
						}
						continue;
					case 4:
						goto end_IL_0010;
					case 3:
						{
							stateMachine = new VB_0024StateMachine_6_FireBase_KPM_GetData_WorkGroup();
							num3 = 2;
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
			stateMachine._0024Builder.Start(ref stateMachine);
			num = 11;
		}
	}

	internal static bool k1LbNLTQF49GTXjSdW6S()
	{
		return FkYK3VTQJeOSQAXQJFkr == null;
	}

	internal static clsFirebase_KPM HH82BCTQlm10TFxG8m12()
	{
		return FkYK3VTQJeOSQAXQJFkr;
	}
}
