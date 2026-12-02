using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using FireSharp;
using FireSharp.Config;
using FireSharp.Interfaces;
using FireSharp.Response;
using b3vSW1gwF4lElEDwdse;

namespace kcs_common;

public class clsFirebase_KCM
{
	public class KCS_CustomerManager_Signal_Data
	{
		private static KCS_CustomerManager_Signal_Data vlwu3aw5lyN0W2cNtVAU;

		public string anfa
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
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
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

		public string beta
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num2 = 5;
						}
					}
				}
			}
		}

		public string gamma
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
						case 1:
							field = value;
							num2 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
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

		public KCS_CustomerManager_Signal_Data()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
			{
				num = 4;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 10)
					{
						if (num2 == 990)
						{
							goto IL_004e;
						}
						goto case 1;
					}
					beta = "";
					num = 9;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
					{
						num = 1;
					}
					break;
				case 0:
					anfa = "";
					num2 = 10;
					goto IL_004e;
				case 2:
					return;
				case 1:
					{
						gamma = "";
						num = 2;
						break;
					}
					IL_004e:
					num = num2;
					break;
				}
			}
		}

		static KCS_CustomerManager_Signal_Data()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool UD2p7sw5Wo1lHrOR3FLV()
		{
			return vlwu3aw5lyN0W2cNtVAU == null;
		}

		internal static KCS_CustomerManager_Signal_Data p0xTdlw5Px44AVAqyjRX()
		{
			return vlwu3aw5lyN0W2cNtVAU;
		}
	}

	private static FirebaseConfig fcon;

	private static IFirebaseClient client;

	internal static clsFirebase_KCM zMbxq8TQOL4E98k9lSHb;

	static clsFirebase_KCM()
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
						return;
					case 3:
					{
						FirebaseConfig firebaseConfig = new FirebaseConfig();
						AnUB4iTkPJT5hAs3LuEa.DwUTAOlWLtI(firebaseConfig, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x3CEC8603 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea), AnUB4iTkPJT5hAs3LuEa.shETkSmx9T2);
						DrqWj5Tkzte2LHKR5eY2.DwUTAOlWLtI(firebaseConfig, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x688873FC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0), DrqWj5Tkzte2LHKR5eY2.q47T3AbVq3d);
						fcon = firebaseConfig;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 2;
						}
						continue;
					}
					case 1:
						client = new FirebaseClient(fcon);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 3;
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
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e != 0)
			{
				num = 5;
			}
		}
	}

	public clsFirebase_KCM()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 1;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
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

	public static void FireBase_KCM_Pusher(string anfa, string user_passcode, string xTime)
	{
		int num = 1;
		KCS_CustomerManager_Signal_Data data = default;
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
				{
					SetResponse setResponse = client.Set(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1BA8B9 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), data);
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
					{
						num2 = 1;
					}
					continue;
				}
				case 1:
					break;
				case 2:
					return;
				}
				goto IL_0086;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0086;
				IL_0086:
				data = new KCS_CustomerManager_Signal_Data
				{
					anfa = anfa,
					beta = user_passcode,
					gamma = xTime
				};
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	internal static bool NCZ0USTQQGXKYhRLWeiT()
	{
		return zMbxq8TQOL4E98k9lSHb == null;
	}

	internal static clsFirebase_KCM m42vECTQGCdgtZkvrnhS()
	{
		return zMbxq8TQOL4E98k9lSHb;
	}
}
