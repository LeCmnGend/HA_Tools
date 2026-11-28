using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using AoIBWWlDJbaf7LijnA;
using Microsoft.VisualBasic.CompilerServices;
using QC02_Plugin;
using UWxvxUSU2ZrCqT9K8B;
using kcs_common;

namespace EQL_2026;

[StandardModule]
internal sealed class molFunc
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure$__
	{
		public static readonly _Closure$__ $I;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I0-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I0-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I0-2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, int> $I0-3;

		public static Func<int, int> $I0-4;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I0-5;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, int> $I0-6;

		public static Func<int, int> $I0-7;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I5-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I5-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I5-2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I5-3;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Story_byMass, int> $I8-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I8-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I8-2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I8-3;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I8-5;

		private static _Closure$__ Akyxr4M9sjNJyyeJA17j;

		public _Closure$__()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 1;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 == 0)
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

		static _Closure$__()
		{
			int num = 3;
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
								$I = new _Closure$__();
								num3 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto end_IL_0014;
						case 3:
							oMu6jVbdhHEH79DDhU.n8kD0qL3P();
							num3 = 2;
							continue;
						case 0:
							return;
						case 2:
							oMu6jVbdhHEH79DDhU.u1hOixwpQ();
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
							{
								num3 = 10;
							}
							continue;
						case 1:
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
				gttro5yuWySr2hbdEM.kAA5ah4jrN0();
				num = 10;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
				{
					num = 2;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__0-0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode)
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
						goto case 0;
					case 0:
						num3 = ((mode.mode_id == 1) ? 1 : 0);
						break;
					case 1:
						if (mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X)
						{
							num2 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
							{
								num2 = 2;
							}
							continue;
						}
						num3 = 0;
						break;
					case 2:
					case 3:
						return result;
					}
					result = (byte)num3 != 0;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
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
		internal bool _Lambda$__0-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode)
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
						num3 = ((mode.mode_id == 1) ? 1 : 0);
						break;
					case 1:
						if (mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y)
						{
							num2 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
							{
								num2 = 0;
							}
							continue;
						}
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 3;
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__0-2(kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode)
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
					result = mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 != 0)
					{
						num2 = 2;
					}
				}
			}
		}

		[SpecialName]
		internal int _Lambda$__0-3(kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode)
		{
			int num = 2;
			int mode_id = default;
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
						return mode_id;
					case 2:
						mode_id = mode.mode_id;
						num2 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 == 0)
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
		internal int _Lambda$__0-4(int id)
		{
			int num = 2;
			int result = default;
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
						result = id;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_007f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_007f;
					IL_007f:
					return result;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__0-5(kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode)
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
					goto IL_003b;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_003b;
					IL_003b:
					result = mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
					{
						num2 = 2;
					}
				}
			}
		}

		[SpecialName]
		internal int _Lambda$__0-6(kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode)
		{
			int num = 2;
			int mode_id = default;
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
						return mode_id;
					case 2:
						mode_id = mode.mode_id;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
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

		[SpecialName]
		internal int _Lambda$__0-7(int id)
		{
			int num = 2;
			int result = default;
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
						result = id;
						num2 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_007f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_007f;
					IL_007f:
					return result;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__5-0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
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
		internal bool _Lambda$__5-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
					result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
					{
						num2 = 7;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__5-2(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0063;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0063;
					IL_0063:
					return result;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__5-3(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
							break;
						}
						goto case 2;
					case 2:
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						return result;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal int _Lambda$__8-0(kcs_common.clsSYS_TYPE.cSTR_Story_byMass x)
		{
			int num = 1;
			int id = default;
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
						return id;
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
					id = x.id;
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
					{
						num2 = 1;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__8-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
					goto IL_003b;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_003b;
					IL_003b:
					result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
					num2 = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
					{
						num2 = 1;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__8-2(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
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
		internal bool _Lambda$__8-3(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 == 0)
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
		internal bool _Lambda$__8-5(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
						{
							num2 = 3;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		internal static bool Dl2fXHM9YfR6GHgpaCH2()
		{
			return Akyxr4M9sjNJyyeJA17j == null;
		}

		internal static _Closure$__ JyIGtPM9tyMRTfFhfi0o()
		{
			return Akyxr4M9sjNJyyeJA17j;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__5-0
	{
		public int $VB$Local_i;

		internal static _Closure$__5-0 d4VwDjM9ifsTL5l23pIs;

		public _Closure$__5-0(_Closure$__5-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
			{
				num = 8;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 991)
					{
						return;
					}
					goto IL_004e;
				case 2:
					return;
				case 3:
					return;
				case 1:
					break;
				case 0:
					{
						if (arg0 != null)
						{
							break;
						}
						num2 = 2;
						goto IL_004e;
					}
					IL_004e:
					num = num2;
					continue;
				}
				$VB$Local_i = arg0.$VB$Local_i;
				num = 3;
			}
		}

		[SpecialName]
		internal bool _Lambda$__4(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.mode_id == $VB$Local_i;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef != 0)
						{
							num2 = 5;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0068;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0068;
					IL_0068:
					return result;
				}
			}
		}

		static _Closure$__5-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool QJygLSM9xIZKAgmHWA2e()
		{
			return d4VwDjM9ifsTL5l23pIs == null;
		}

		internal static _Closure$__5-0 CASvQiM9OLC549cucIF2()
		{
			return d4VwDjM9ifsTL5l23pIs;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__5-1
	{
		public int $VB$Local_i;

		internal static _Closure$__5-1 M3CE5qM9AkMLnviglAWo;

		public _Closure$__5-1(_Closure$__5-1 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 1;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 != 0)
			{
				num = 4;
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
						continue;
					}
					return;
				case 0:
					return;
				case 3:
					return;
				case 1:
					if (arg0 == null)
					{
						num = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
						{
							num = 3;
						}
						continue;
					}
					break;
				case 2:
					break;
				}
				$VB$Local_i = arg0.$VB$Local_i;
				num = 0;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a != 0)
				{
					num = 0;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__5(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.mode_id == $VB$Local_i;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f != 0)
						{
							num2 = 2;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure$__5-1()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool p3PQdLM9Io4jR5Pa8jaR()
		{
			return M3CE5qM9AkMLnviglAWo == null;
		}

		internal static _Closure$__5-1 j9bTU2M9rhwfHY7lE3eV()
		{
			return M3CE5qM9AkMLnviglAWo;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-0
	{
		public kcs_common.clsSYS_TYPE.cSTR_Mode_Info $VB$Local_xMode;

		private static _Closure$__8-0 vS2JQnM9eLIOkdurZPtX;

		public _Closure$__8-0(_Closure$__8-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
			{
				num = 5;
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
						break;
					}
					goto case 1;
				case 0:
					if (arg0 != null)
					{
						num = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 != 0)
						{
							num = 3;
						}
						break;
					}
					return;
				case 1:
					$VB$Local_xMode = arg0.$VB$Local_xMode;
					num = 2;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 == 0)
					{
						num = 1;
					}
					break;
				case 2:
					return;
				}
			}
		}

		static _Closure$__8-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool ab6kgTM9hXSZLqPm6rb0()
		{
			return vS2JQnM9eLIOkdurZPtX == null;
		}

		internal static _Closure$__8-0 x5gFpRM9VT9wIyG1Ybi7()
		{
			return vS2JQnM9eLIOkdurZPtX;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-1
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_xStory;

		public _Closure$__8-0 $VB$NonLocal_$VB$Closure_2;

		private static _Closure$__8-1 qmWtdsM9JXswBln0EtN1;

		public _Closure$__8-1(_Closure$__8-1 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 3;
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
				case 2:
					$VB$Local_xStory = arg0.$VB$Local_xStory;
					num = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
					{
						num = 8;
					}
					break;
				case 0:
					return;
				case 1:
					return;
				case 3:
					if (arg0 == null)
					{
						num = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f == 0)
						{
							num = 1;
						}
						break;
					}
					goto case 2;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__4(kcs_common.clsSYS_TYPE.cSTR_Building_Mode x)
		{
			int num = 2;
			bool result = default;
			while (true)
			{
				int num2 = num;
				int num4;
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
							goto case 3;
						case 1:
							if (x.mode_id == $VB$NonLocal_$VB$Closure_2.$VB$Local_xMode.mode_id)
							{
								num3 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto IL_00eb;
						case 0:
							num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(x.story, $VB$Local_xStory.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
							break;
						case 3:
							return result;
						case 2:
							{
								if (x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X)
								{
									num3 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
									{
										num3 = 9;
									}
									continue;
								}
								goto IL_00eb;
							}
							IL_00eb:
							num4 = 0;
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
				result = (byte)num4 != 0;
				num = 10;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 == 0)
				{
					num = 1;
				}
			}
		}

		static _Closure$__8-1()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool CynPhWM9vJ7bSP9tDdPq()
		{
			return qmWtdsM9JXswBln0EtN1 == null;
		}

		internal static _Closure$__8-1 isbiExM9nKcWDkHlYKcX()
		{
			return qmWtdsM9JXswBln0EtN1;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-2
	{
		public kcs_common.clsSYS_TYPE.cSTR_Mode_Info $VB$Local_xMode;

		private static _Closure$__8-2 l3SBtFM9SPNO5rNlLKfX;

		public _Closure$__8-2(_Closure$__8-2 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
			{
				num = 5;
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
				case 1:
					$VB$Local_xMode = arg0.$VB$Local_xMode;
					num = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
					{
						num = 2;
					}
					continue;
				case 0:
					break;
				case 2:
					return;
				}
				if (arg0 != null)
				{
					num = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c != 0)
					{
						num = 7;
					}
					continue;
				}
				break;
			}
		}

		static _Closure$__8-2()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool HqpcMyM9bpVjauroGYKc()
		{
			return l3SBtFM9SPNO5rNlLKfX == null;
		}

		internal static _Closure$__8-2 oJNwqEM9kxxVa7eO2die()
		{
			return l3SBtFM9SPNO5rNlLKfX;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__8-3
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_xStory;

		public _Closure$__8-2 $VB$NonLocal_$VB$Closure_3;

		private static _Closure$__8-3 BaJsLmM90LsfV4MvaGnU;

		public _Closure$__8-3(_Closure$__8-3 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 1;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
			{
				num = 5;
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
						break;
					}
					return;
				case 0:
					$VB$Local_xStory = arg0.$VB$Local_xStory;
					num = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f == 0)
					{
						num = 2;
					}
					break;
				case 2:
					return;
				case 1:
					if (arg0 == null)
					{
						return;
					}
					num = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
					{
						num = 5;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__6(kcs_common.clsSYS_TYPE.cSTR_Building_Mode x)
		{
			int num = 2;
			bool result = default;
			while (true)
			{
				int num2 = num;
				int num4;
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
							goto case 0;
						case 1:
							if (x.mode_id == $VB$NonLocal_$VB$Closure_3.$VB$Local_xMode.mode_id)
							{
								num3 = 3;
								continue;
							}
							goto IL_00eb;
						case 2:
							if (x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y)
							{
								num3 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc == 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto IL_00eb;
						case 0:
							return result;
						case 3:
							{
								num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(x.story, $VB$Local_xStory.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
								break;
							}
							IL_00eb:
							num4 = 0;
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
				result = (byte)num4 != 0;
				num = 3;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b != 0)
				{
					num = 10;
				}
			}
		}

		static _Closure$__8-3()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool x4EbLDM94E1hY0cPl9jV()
		{
			return BaJsLmM90LsfV4MvaGnU == null;
		}

		internal static _Closure$__8-3 bBND2HM9PVPJNYm3vxX2()
		{
			return BaJsLmM90LsfV4MvaGnU;
		}
	}

	private static molFunc qlOvZGM8crp45pOX6REA;

	public static bool Has_Copy_Data()
	{
		int num = 21;
		int[] array2 = default;
		bool result = default;
		bool flag5 = default;
		bool flag = default;
		bool flag2 = default;
		int[] array = default;
		bool flag4 = default;
		clsSYS_TYPE.ENUM_PHUONGPHAPTINH k_Method_ID = default;
		bool flag3 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					int num7;
					int num5;
					int num9;
					int num6;
					int num4;
					int num8;
					switch (num3)
					{
					default:
						if (num2 != 54)
						{
							if (num2 == 1035)
							{
								goto end_IL_0014;
							}
							goto case 19;
						}
						if (array2.Length != 0)
						{
							num3 = 44;
							continue;
						}
						goto case 45;
					case 19:
						if (molSYS_VAR.List_Gia_Tri_Pho != null)
						{
							num3 = 48;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f != 0)
							{
								num3 = 26;
							}
							continue;
						}
						num7 = 0;
						goto IL_054f;
					case 29:
						goto IL_0133;
					case 43:
						result = false;
						num3 = 20;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4c649538d6744a898af83b379297d154 == 0)
						{
							num3 = 47;
						}
						continue;
					case 25:
						result = false;
						num3 = 35;
						continue;
					case 8:
						result = false;
						num3 = 52;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
						{
							num3 = 13;
						}
						continue;
					case 5:
					case 36:
						if (!array2.SequenceEqual(F90FttR9YQGngLVDPVR.a2IMAhKXy5(1, array2.Length, F90FttR9YQGngLVDPVR.MExRup5WxH)))
						{
							num = 6;
							break;
						}
						goto case 3;
					case 0:
						if (flag5)
						{
							num = 14;
							break;
						}
						goto case 15;
					case 42:
						if (flag)
						{
							num3 = 8;
							continue;
						}
						goto case 4;
					case 18:
					case 31:
						result = false;
						num = 30;
						break;
					case 27:
						if (!flag2)
						{
							num3 = 36;
							continue;
						}
						goto case 9;
					case 33:
						if (!Copy_Loads_Contain_Indices(molSYS_VAR.List_Load_X, array2))
						{
							num3 = 22;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 7;
					case 26:
						num7 = ((molSYS_VAR.List_Gia_Tri_Pho.Count >= 41) ? 1 : 0);
						goto IL_054f;
					case 3:
						num5 = ((!array.SequenceEqual(F90FttR9YQGngLVDPVR.a2IMAhKXy5(1, array.Length, F90FttR9YQGngLVDPVR.MExRup5WxH))) ? 1 : 0);
						goto IL_07b0;
					case 11:
						goto IL_0318;
					case 41:
						if (flag4)
						{
							num3 = 25;
							continue;
						}
						goto case 38;
					case 20:
						switch (k_Method_ID)
						{
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO:
							break;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG:
							goto IL_0133;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG:
							goto IL_0318;
						default:
							goto IL_037a;
						}
						goto case 19;
					case 17:
					case 24:
						if (Copy_Loads_Contain_Indices(molSYS_VAR.List_Load_X, new int[1] { 1 }))
						{
							num3 = 46;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b == 0)
							{
								num3 = 21;
							}
							continue;
						}
						num9 = 0;
						goto IL_0631;
					case 46:
						num9 = (Copy_Loads_Contain_Indices(molSYS_VAR.List_Load_Y, new int[1] { 1 }) ? 1 : 0);
						goto IL_0631;
					case 14:
						result = false;
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 != 0)
						{
							num3 = 37;
						}
						continue;
					case 45:
						num6 = ((array.Length == 0) ? 1 : 0);
						goto IL_07a3;
					case 1:
					case 12:
					case 13:
					case 28:
					case 30:
					case 32:
					case 35:
					case 37:
					case 39:
					case 47:
						return result;
					case 21:
						k_Method_ID = molSYS_VAR.SYS_General.K_Method_ID;
						num3 = 20;
						continue;
					case 15:
						if (array2.Length == 0)
						{
							num3 = 34;
							continue;
						}
						goto case 33;
					case 22:
						num4 = (Copy_Loads_Contain_Indices(molSYS_VAR.List_Load_Y, array) ? 1 : 0);
						goto IL_07dd;
					case 7:
					case 34:
						if (array.Length != 0)
						{
							num3 = 18;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
							{
								num3 = 22;
							}
							continue;
						}
						num4 = 1;
						goto IL_07dd;
					case 9:
						result = false;
						num3 = 28;
						continue;
					case 16:
						if (!flag3)
						{
							num3 = 24;
							continue;
						}
						goto case 43;
					case 4:
						if (!kcs_common.clsSYS_TYPE.Data_Mode_Info.Any((_Closure$__.$I0-0 == null) ? (_Closure$__.$I0-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode) =>
						{
							int num10 = 1;
							bool result2 = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									int num12;
									switch (num11)
									{
									default:
										if (num10 == 991)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
										num12 = ((mode.mode_id == 1) ? 1 : 0);
										break;
									case 1:
										if (mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X)
										{
											num11 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
											{
												num11 = 2;
											}
											continue;
										}
										num12 = 0;
										break;
									case 2:
									case 3:
										return result2;
									}
									result2 = (byte)num12 != 0;
									num11 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
									{
										num11 = 2;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure$__.$I0-0))
						{
							num3 = 40;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 23;
					case 23:
						num8 = ((!kcs_common.clsSYS_TYPE.Data_Mode_Info.Any([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode) =>
						{
							int num10 = 1;
							bool result2 = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									int num12;
									switch (num11)
									{
									default:
										if (num10 == 991)
										{
											goto end_IL_0014;
										}
										goto case 2;
									case 2:
									case 3:
										return result2;
									case 0:
										num12 = ((mode.mode_id == 1) ? 1 : 0);
										break;
									case 1:
										if (mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y)
										{
											num11 = 4;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
											{
												num11 = 0;
											}
											continue;
										}
										num12 = 0;
										break;
									}
									result2 = (byte)num12 != 0;
									num11 = 3;
									continue;
									end_IL_0014:
									break;
								}
							}
						})) ? 1 : 0);
						goto IL_060f;
					case 10:
						num8 = 1;
						goto IL_060f;
					case 38:
						array2 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I0-2 == null) ? (_Closure$__.$I0-2 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode) =>
						{
							int num10 = 1;
							bool result2 = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									switch (num11)
									{
									default:
										goto IL_0025;
									case 0:
									case 2:
										return result2;
									case 1:
										break;
									}
									goto IL_005f;
									IL_0025:
									if (num10 == 990)
									{
										break;
									}
									goto IL_005f;
									IL_005f:
									result2 = mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
									num11 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 != 0)
									{
										num11 = 2;
									}
								}
							}
						}) : _Closure$__.$I0-2).Select([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode) =>
						{
							int num10 = 2;
							int mode_id = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									switch (num11)
									{
									default:
										if (num10 == 990)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 1:
										return mode_id;
									case 2:
										mode_id = mode.mode_id;
										num11 = 7;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 == 0)
										{
											num11 = 1;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}).OrderBy([SpecialName] (int id) =>
						{
							int num10 = 2;
							int result2 = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									switch (num11)
									{
									default:
										goto IL_0025;
									case 2:
										result2 = id;
										num11 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 == 0)
										{
											num11 = 1;
										}
										continue;
									case 0:
									case 1:
										break;
									}
									goto IL_007f;
									IL_0025:
									if (num10 == 990)
									{
										break;
									}
									goto IL_007f;
									IL_007f:
									return result2;
								}
							}
						})
							.ToArray();
						num3 = 40;
						continue;
					case 40:
						array = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode) =>
						{
							int num10 = 2;
							bool result2 = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									switch (num11)
									{
									default:
										goto IL_0025;
									case 0:
									case 1:
										return result2;
									case 2:
										break;
									}
									goto IL_003b;
									IL_0025:
									if (num10 == 990)
									{
										break;
									}
									goto IL_003b;
									IL_003b:
									result2 = mode.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
									num11 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
									{
										num11 = 2;
									}
								}
							}
						}).Select((_Closure$__.$I0-6 == null) ? (_Closure$__.$I0-6 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info mode) =>
						{
							int num10 = 2;
							int mode_id = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									switch (num11)
									{
									default:
										if (num10 == 990)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 1:
										return mode_id;
									case 2:
										mode_id = mode.mode_id;
										num11 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
										{
											num11 = 4;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure$__.$I0-6).OrderBy([SpecialName] (int id) =>
						{
							int num10 = 2;
							int result2 = default;
							while (true)
							{
								int num11 = num10;
								while (true)
								{
									switch (num11)
									{
									default:
										goto IL_0025;
									case 2:
										result2 = id;
										num11 = 2;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
										{
											num11 = 1;
										}
										continue;
									case 0:
									case 1:
										break;
									}
									goto IL_007f;
									IL_0025:
									if (num10 == 990)
									{
										break;
									}
									goto IL_007f;
									IL_007f:
									return result2;
								}
							}
						})
							.ToArray();
						num = 36;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
						{
							num = 54;
						}
						break;
					case 44:
						num6 = 0;
						goto IL_07a3;
					case 6:
						num5 = 1;
						goto IL_07b0;
					case 2:
						{
							num4 = 0;
							goto IL_07dd;
						}
						IL_054f:
						result = (byte)num7 != 0;
						num3 = 15;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
						{
							num3 = 1;
						}
						continue;
						IL_0318:
						flag = kcs_common.clsSYS_TYPE.Data_Story_byMass.Count == 0;
						num3 = 42;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 == 0)
						{
							num3 = 5;
						}
						continue;
						IL_0133:
						flag4 = kcs_common.clsSYS_TYPE.Data_Story_byMass.Count == 0;
						num3 = 41;
						continue;
						IL_07dd:
						result = (byte)num4 != 0;
						num3 = 32;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d == 0)
						{
							num3 = 42;
						}
						continue;
						IL_0631:
						result = (byte)num9 != 0;
						num = 39;
						break;
						IL_037a:
						num3 = 31;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
						{
							num3 = 36;
						}
						continue;
						IL_07a3:
						flag2 = (byte)num6 != 0;
						num3 = 27;
						continue;
						IL_060f:
						flag3 = (byte)num8 != 0;
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
						{
							num3 = 16;
						}
						continue;
						IL_07b0:
						flag5 = (byte)num5 != 0;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d3355a915c364373bd13d10898bc1442 != 0)
						{
							num3 = 42;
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

	private static bool Copy_Loads_Contain_Indices(decimal[,] loads, IEnumerable<int> modeIds)
	{
		int num = 1;
		IEnumerator<int> enumerator2 = default;
		int num11 = default;
		bool flag4 = default;
		int current2 = default;
		bool flag3 = default;
		bool result = default;
		int num14 = default;
		bool flag5 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator = default;
		int num5 = default;
		kcs_common.clsSYS_TYPE.cSTR_Story_byMass current = default;
		bool flag = default;
		bool flag2 = default;
		int num8 = default;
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
							goto case 8;
						}
						try
						{
							enumerator2 = modeIds.GetEnumerator();
							int num9 = 2;
							while (true)
							{
								int num10;
								int num12;
								switch (num9)
								{
								default:
									if (num11 != 16)
									{
										if (num11 == 996)
										{
											goto IL_032b;
										}
										goto case 5;
									}
									goto IL_00ab;
								case 1:
									if (flag4)
									{
										num10 = 7;
										goto IL_0327;
									}
									goto case 2;
								case 5:
									num12 = ((current2 > gLYCViYR4sddsx43TrW.a2IMAhKXy5(loads, 0, gLYCViYR4sddsx43TrW.wkdYsgVQ4C)) ? 1 : 0);
									break;
								case 8:
									if (current2 >= xxGs9SYFeXJtLSCsiRj.a2IMAhKXy5(loads, 0, xxGs9SYFeXJtLSCsiRj.lXZYl5rP0N))
									{
										num9 = 5;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 != 0)
										{
											num9 = 2;
										}
										continue;
									}
									num12 = 1;
									break;
								case 4:
									current2 = enumerator2.Current;
									num9 = 8;
									continue;
								case 0:
									if (!flag3)
									{
										num10 = 16;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
										{
											num10 = 6;
										}
										goto IL_0327;
									}
									goto case 4;
								case 6:
									goto end_IL_032f;
								case 2:
								case 3:
									flag3 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator2, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
									num9 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 != 0)
									{
										num9 = 8;
									}
									continue;
								case 7:
									{
										result = false;
										num9 = 6;
										continue;
									}
									IL_032b:
									num9 = num11;
									continue;
									IL_0327:
									num11 = num10;
									goto IL_032b;
								}
								flag4 = (byte)num12 != 0;
								num9 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 == 0)
								{
									num9 = 1;
								}
								continue;
								end_IL_032f:
								break;
							}
						}
						finally
						{
							if (enumerator2 != null)
							{
								int num13 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 == 0)
								{
									num13 = 6;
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
										bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator2, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
										num13 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e83583ff7cc54e158aa39b5aee0d65ef != 0)
										{
											num13 = 7;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 5;
					case 5:
					case 6:
					case 9:
						return result;
					case 1:
						flag5 = loads == null;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						num = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e516bbfb2f25495cb6d36a86f09c66f7 != 0)
						{
							num = 12;
						}
						break;
					case 3:
						goto IL_00ab;
					case 0:
						if (flag5)
						{
							num3 = 8;
							continue;
						}
						goto case 4;
					case 2:
						result = true;
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b54b739adae4174a8cf6b2b83a2955c == 0)
						{
							num3 = 9;
						}
						continue;
					case 7:
						try
						{
							enumerator = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
							int num4 = 2;
							while (true)
							{
								int num6;
								switch (num4)
								{
								case 6:
									goto end_IL_0117;
								default:
									if (num5 != 17)
									{
										if (num5 == 997)
										{
											goto IL_0113;
										}
										goto case 8;
									}
									num6 = 1;
									break;
								case 8:
									current = enumerator.Current;
									num4 = 15;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
									{
										num4 = 1;
									}
									continue;
								case 0:
									goto end_IL_00ea;
								case 7:
									if (!flag)
									{
										num4 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 == 0)
										{
											num4 = 6;
										}
										continue;
									}
									goto case 8;
								case 4:
									if (flag2)
									{
										num4 = 5;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
										{
											num4 = 17;
										}
										continue;
									}
									goto case 2;
								case 2:
								case 9:
									flag = enumerator.MoveNext();
									num4 = 7;
									continue;
								case 1:
									if (current.id < xxGs9SYFeXJtLSCsiRj.a2IMAhKXy5(loads, 1, xxGs9SYFeXJtLSCsiRj.lXZYl5rP0N))
									{
										num5 = 17;
										goto IL_0113;
									}
									goto case 3;
								case 3:
									num6 = ((current.id > gLYCViYR4sddsx43TrW.a2IMAhKXy5(loads, 1, gLYCViYR4sddsx43TrW.wkdYsgVQ4C)) ? 1 : 0);
									break;
								case 5:
									{
										result = false;
										num4 = 13;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 != 0)
										{
											num4 = 0;
										}
										continue;
									}
									IL_0113:
									num4 = num5;
									continue;
								}
								flag2 = (byte)num6 != 0;
								num4 = 4;
								continue;
								end_IL_0117:
								break;
							}
							goto case 2;
							end_IL_00ea:;
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d == 0)
							{
								num7 = 3;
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
						goto case 5;
					case 8:
						{
							result = false;
							num3 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						IL_00ab:
						num = 7;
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

	public static bool Copy_Value()
	{
		int num = 3;
		clsSYS_TYPE.ENUM_PHUONGPHAPTINH k_Method_ID = default;
		bool flag = default;
		bool result = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						switch (k_Method_ID)
						{
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO:
							goto IL_00d4;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG:
							goto IL_0130;
						case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG:
							goto IL_017e;
						}
						num3 = 11;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e == 0)
						{
							num3 = 1;
						}
						continue;
					case 6:
						break;
					case 0:
						goto IL_00d4;
					case 2:
						if (flag)
						{
							num3 = 11;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 != 0)
							{
								num3 = 20;
							}
							continue;
						}
						break;
					case 8:
						goto IL_0130;
					case 4:
					case 5:
					case 9:
					case 10:
					case 12:
					case 13:
						return result;
					case 14:
						goto IL_017e;
					case 1:
					case 7:
						result = false;
						num3 = 13;
						continue;
					case 11:
						result = false;
						num3 = 12;
						continue;
					case 3:
						{
							flag = !Has_Copy_Data();
							num3 = 2;
							continue;
						}
						IL_00d4:
						result = Copy_01_Gia_Tri_Pho();
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
						{
							num3 = 9;
						}
						continue;
						IL_017e:
						result = Copy_02_Tinh_Luc();
						num3 = 5;
						continue;
						IL_0130:
						result = Copy_03_Phan_Tich_Pho();
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f == 0)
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
			k_Method_ID = molSYS_VAR.SYS_General.K_Method_ID;
			num = 21;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
			{
				num = 12;
			}
		}
	}

	private static bool Copy_01_Gia_Tri_Pho()
	{
		int num = 4;
		int num4 = default;
		string text2 = default;
		string text3 = default;
		bool flag = default;
		int num5 = default;
		int num8 = default;
		bool result = default;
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
					goto case 4;
				case 4:
					num2 = 3;
					continue;
				case 3:
					try
					{
						string text = "";
						int num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e != 0)
						{
							num3 = 8;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 != 19)
								{
									if (num4 == 999)
									{
										goto IL_0081;
									}
									goto case 0;
								}
								q1AijbYGZXFHO2ulmyY.a2IMAhKXy5(text, q1AijbYGZXFHO2ulmyY.e5uYfwoFWh);
								num3 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
								{
									num3 = 19;
								}
								continue;
							case 6:
								text = GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[5]
								{
									text,
									text2,
									oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4268724C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76),
									text3,
									oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B3ADB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5)
								}, GNQEZxlksBaXHGNPb3E.NIol0wL48A);
								num3 = 3;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e == 0)
								{
									num3 = 3;
								}
								continue;
							case 9:
								if (!flag)
								{
									num3 = 11;
									continue;
								}
								goto case 6;
							case 8:
								num5 = 0;
								num3 = 10;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 != 0)
								{
									num3 = 3;
								}
								continue;
							case 4:
								if (num5 > 40)
								{
									int num6 = 19;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b == 0)
									{
										num6 = 19;
									}
									num4 = num6;
									goto IL_0081;
								}
								goto case 10;
							case 1:
								text3 = TEXT_Quote_Num(Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molSYS_VAR.List_Gia_Tri_Pho[num5], 4, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc), Pf9rIcMBbvHGPriA89K.yJLMTNDbFC));
								num3 = 7;
								continue;
							case 10:
								text2 = TEXT_Quote_Num((double)num5 / 10.0);
								num3 = 13;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
								{
									num3 = 1;
								}
								continue;
							case 0:
							case 3:
								num5 = checked(num5 + 1);
								num3 = 4;
								continue;
							case 7:
								flag = num5 != 40;
								num3 = 9;
								continue;
							case 5:
							case 11:
								text = f2USGHwITfZZJ8vWLts.a2IMAhKXy5(text, text2, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0C2B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), text3, f2USGHwITfZZJ8vWLts.SJGwre6AZg);
								num3 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b == 0)
								{
									num3 = 4;
								}
								continue;
							case 2:
								break;
								IL_0081:
								num3 = num4;
								continue;
							}
							break;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num7 = 2;
						while (true)
						{
							switch (num7)
							{
							default:
								if (num8 == 990)
								{
									num7 = num8;
									continue;
								}
								break;
							case 2:
								result = false;
								num7 = 5;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 == 0)
								{
									num7 = 1;
								}
								continue;
							case 1:
								break;
							case 0:
								goto end_IL_031e;
							}
							aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
							num7 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d3355a915c364373bd13d10898bc1442 == 0)
							{
								num7 = 0;
							}
							continue;
							end_IL_031e:
							break;
						}
						goto case 0;
					}
					break;
				case 0:
				case 1:
					return result;
				case 2:
					break;
				}
				result = true;
				num2 = 3;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 != 0)
				{
					num2 = 1;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private static bool Copy_02_Tinh_Luc()
	{
		int num = 3;
		bool result = default;
		int num8 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator = default;
		int num5 = default;
		bool flag2 = default;
		bool flag = default;
		kcs_common.clsSYS_TYPE.cSTR_Story_byMass current = default;
		int num7 = default;
		int num10 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_002d;
				case 1:
				case 4:
					return result;
				case 0:
					result = true;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b == 0)
					{
						num2 = 1;
					}
					continue;
				case 2:
					try
					{
						string text = oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB1A27 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3);
						int num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num8 == 990)
								{
									num3 = num8;
									continue;
								}
								goto end_IL_00da;
							case 1:
								break;
							case 0:
								try
								{
									enumerator = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
									int num4 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
									{
										num4 = 1;
									}
									while (true)
									{
										switch (num4)
										{
										default:
											if (num5 != 17)
											{
												if (num5 == 997)
												{
													goto IL_0153;
												}
												goto case 1;
											}
											if (!flag2)
											{
												num4 = 7;
												continue;
											}
											break;
										case 5:
											if (!flag)
											{
												num4 = 1;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b == 0)
												{
													num4 = 2;
												}
												continue;
											}
											goto case 4;
										case 4:
											text = GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[7]
											{
												text,
												hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(current.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9),
												oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B95910 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572),
												MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.List_Load_X[1, current.id], MO5HVKMERKeUG4WwCdm.KAmMgMqNcw),
												oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA5B45 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147),
												MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.List_Load_Y[1, current.id], MO5HVKMERKeUG4WwCdm.KAmMgMqNcw),
												oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2E4B8 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394)
											}, GNQEZxlksBaXHGNPb3E.NIol0wL48A);
											num4 = 16;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b == 0)
											{
												num4 = 3;
											}
											continue;
										case 1:
										case 3:
										case 9:
											flag2 = enumerator.MoveNext();
											num5 = 17;
											goto IL_0153;
										case 2:
										case 6:
											text = GNQEZxlksBaXHGNPb3E.a2IMAhKXy5(new string[6]
											{
												text,
												hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(current.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9),
												oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096AEF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285),
												MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.List_Load_X[1, current.id], MO5HVKMERKeUG4WwCdm.KAmMgMqNcw),
												oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2361AC3D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8),
												MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.List_Load_Y[1, current.id], MO5HVKMERKeUG4WwCdm.KAmMgMqNcw)
											}, GNQEZxlksBaXHGNPb3E.NIol0wL48A);
											num4 = 9;
											continue;
										case 0:
											flag = current.id != kcs_common.clsSYS_TYPE.Data_Story_byMass.Count;
											num4 = 5;
											continue;
										case 8:
											break;
										case 7:
											goto end_IL_0157;
											IL_0153:
											num4 = num5;
											continue;
										}
										current = enumerator.Current;
										num4 = 13;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394 != 0)
										{
											num4 = 0;
										}
										continue;
										end_IL_0157:
										break;
									}
								}
								finally
								{
									((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									int num6 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 != 0)
									{
										num6 = 3;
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
							case 2:
								goto end_IL_00da;
							}
							q1AijbYGZXFHO2ulmyY.a2IMAhKXy5(text, q1AijbYGZXFHO2ulmyY.e5uYfwoFWh);
							num3 = 2;
							continue;
							end_IL_00da:
							break;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num9 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
						{
							num9 = 0;
						}
						while (true)
						{
							switch (num9)
							{
							case 1:
								goto end_IL_04da;
							default:
								if (num10 != 990)
								{
									break;
								}
								goto IL_04d6;
							case 2:
								break;
							case 0:
								{
									result = false;
									num10 = 2;
									goto IL_04d6;
								}
								IL_04d6:
								num9 = num10;
								continue;
							}
							aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
							num9 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 == 0)
							{
								num9 = 7;
							}
							continue;
							end_IL_04da:
							break;
						}
						goto case 1;
					}
					goto case 0;
				case 3:
					break;
				}
				goto IL_0559;
				IL_002d:
				if (num == 992)
				{
					break;
				}
				goto IL_0559;
				IL_0559:
				num2 = 2;
			}
		}
	}

	private static bool Copy_03_Phan_Tich_Pho()
	{
		int num = 4;
		checked
		{
			bool result = default;
			int num9 = default;
			double num7 = default;
			bool flag4 = default;
			decimal mass_Ratio2 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info> source2 = default;
			_Closure$__5-0 obj = default;
			bool flag = default;
			int num6 = default;
			int num10 = default;
			_Closure$__5-1 obj2 = default;
			int num8 = default;
			int count = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator = default;
			int num16 = default;
			int num14 = default;
			bool flag2 = default;
			int num15 = default;
			kcs_common.clsSYS_TYPE.cSTR_Story_byMass current = default;
			int num19 = default;
			int num11 = default;
			int num28 = default;
			int num12 = default;
			int count2 = default;
			int num20 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator2 = default;
			bool flag3 = default;
			int num25 = default;
			kcs_common.clsSYS_TYPE.cSTR_Story_byMass current2 = default;
			int num24 = default;
			int num27 = default;
			decimal mass_Ratio = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info> source = default;
			int num30 = default;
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
						goto case 3;
					case 2:
						result = true;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f == 0)
						{
							num2 = 5;
						}
						continue;
					case 4:
						num2 = 3;
						continue;
					case 3:
						try
						{
							string text = "";
							int num3 = 19;
							while (true)
							{
								IL_008b:
								int num4 = num3;
								while (true)
								{
									IL_008f:
									int num5 = num4;
									while (true)
									{
										switch (num5)
										{
										default:
											if (num4 != 62)
											{
												if (num4 == 1042)
												{
													goto IL_008f;
												}
												goto case 12;
											}
											num9++;
											num5 = 34;
											continue;
										case 30:
										case 32:
											num7 = 0.0;
											num5 = 46;
											continue;
										case 44:
											flag4 = num7 > 90.0;
											num5 = 43;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f != 0)
											{
												num5 = 50;
											}
											continue;
										case 49:
											mass_Ratio2 = source2.Where(obj._Lambda$__4).First().Mass_Ratio;
											num5 = 20;
											continue;
										case 20:
											num7 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(mass_Ratio2, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
											num5 = 44;
											continue;
										case 2:
											flag = num7 > 90.0;
											num5 = 26;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 != 0)
											{
												num5 = 38;
											}
											continue;
										case 3:
											num6 = obj.$VB$Local_i;
											num5 = 60;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
											{
												num5 = 32;
											}
											continue;
										case 51:
											num10 = 1;
											num5 = 35;
											continue;
										case 26:
											if (flag)
											{
												num5 = 16;
												continue;
											}
											goto case 8;
										case 37:
											text = f2USGHwITfZZJ8vWLts.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E673A85 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb), xak9MowRHD75kFysc8E.a2IMAhKXy5(num10, xak9MowRHD75kFysc8E.cwywsn5Tfk), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C4A787 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910), f2USGHwITfZZJ8vWLts.SJGwre6AZg);
											num5 = 54;
											continue;
										case 5:
										{
											_Closure$__5-1 obj4 = obj2;
											num8 = count;
											obj4.$VB$Local_i = 1;
											num5 = 4;
											continue;
										}
										case 23:
											text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC79E4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
											num5 = 12;
											continue;
										case 42:
											try
											{
												enumerator = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
												int num13 = 5;
												while (true)
												{
													int num17;
													switch (num13)
													{
													default:
														if (num16 != 18)
														{
															if (num16 == 998)
															{
																goto IL_03a7;
															}
															goto case 6;
														}
														num14++;
														num13 = 8;
														continue;
													case 1:
													case 5:
														flag2 = enumerator.MoveNext();
														num17 = 6;
														goto IL_03a3;
													case 9:
														num15 = num6;
														num13 = 2;
														continue;
													case 2:
														num14 = 1;
														num13 = 3;
														continue;
													case 6:
														if (!flag2)
														{
															num13 = 4;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 != 0)
															{
																num13 = 14;
															}
															continue;
														}
														goto case 10;
													case 10:
														current = enumerator.Current;
														num13 = 7;
														continue;
													case 3:
													case 8:
														if (num14 > num15)
														{
															num13 = 13;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
															{
																num13 = 1;
															}
															continue;
														}
														goto case 0;
													case 7:
														text = f2USGHwITfZZJ8vWLts.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A0628 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(current.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C94EF9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7), f2USGHwITfZZJ8vWLts.SJGwre6AZg);
														num13 = 9;
														continue;
													case 0:
														text = Niq57rMycE4JFdwxcJa.a2IMAhKXy5(text, MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.List_Load_X[num14, current.id], MO5HVKMERKeUG4WwCdm.KAmMgMqNcw), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096AEF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285), Niq57rMycE4JFdwxcJa.LEeM75EXwO);
														num17 = 18;
														goto IL_03a3;
													case 4:
														break;
														IL_03a7:
														num13 = num16;
														continue;
														IL_03a3:
														num16 = num17;
														goto IL_03a7;
													}
													break;
												}
											}
											finally
											{
												((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
												int num18 = 0;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 != 0)
												{
													num18 = 6;
												}
												while (true)
												{
													switch (num18)
													{
													default:
														if (num19 == 988)
														{
															num18 = num19;
															continue;
														}
														break;
													case 0:
														break;
													}
													break;
												}
											}
											goto case 41;
										case 11:
											obj = new _Closure$__5-0(obj);
											num3 = 39;
											break;
										case 9:
											num5 = 42;
											continue;
										case 46:
											obj2 = new _Closure$__5-1(obj2);
											num5 = 5;
											continue;
										case 8:
											obj2.$VB$Local_i++;
											num5 = 13;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a != 0)
											{
												num5 = 12;
											}
											continue;
										case 10:
										case 35:
											if (num10 > num11)
											{
												num5 = 0;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67cb5d0ea6764f43a985cc04a6fbfc1e != 0)
												{
													num5 = 57;
												}
												continue;
											}
											goto case 37;
										case 4:
										case 13:
											if (obj2.$VB$Local_i > num8)
											{
												num5 = 29;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 != 0)
												{
													num5 = 17;
												}
												continue;
											}
											goto case 28;
										case 21:
											num7 = 0.0;
											num5 = 11;
											continue;
										case 17:
											text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x8668FB5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
											num5 = 36;
											continue;
										case 31:
											text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BFB2F98 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
											num5 = 48;
											continue;
										case 43:
											if (!flag4)
											{
												num5 = 22;
												continue;
											}
											goto case 3;
										case 12:
											num28 = num6;
											num5 = 15;
											continue;
										case 34:
										case 53:
											if (num9 > num28)
											{
												num5 = 9;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c != 0)
												{
													num5 = 24;
												}
												continue;
											}
											goto case 38;
										case 24:
										case 25:
											if (obj.$VB$Local_i > num12)
											{
												num5 = 30;
												continue;
											}
											goto case 49;
										case 7:
											q1AijbYGZXFHO2ulmyY.a2IMAhKXy5(text, q1AijbYGZXFHO2ulmyY.e5uYfwoFWh);
											num5 = 31;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 != 0)
											{
												num5 = 14;
											}
											continue;
										case 47:
											num6 = count2;
											num5 = 45;
											continue;
										case 45:
											num20 = count;
											num3 = 21;
											break;
										case 33:
											try
											{
												enumerator2 = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
												int num21 = 4;
												while (true)
												{
													IL_0821:
													int num22 = num21;
													while (true)
													{
														IL_0825:
														int num23 = num22;
														while (true)
														{
															switch (num23)
															{
															default:
																if (num22 != 18)
																{
																	if (num22 == 998)
																	{
																		goto IL_0825;
																	}
																}
																else if (!flag3)
																{
																	num23 = 0;
																	if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 == 0)
																	{
																		num23 = 13;
																	}
																	continue;
																}
																goto case 6;
															case 4:
															case 9:
																break;
															case 5:
																num25++;
																num23 = 1;
																if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
																{
																	num23 = 4;
																}
																continue;
															case 2:
																text = Niq57rMycE4JFdwxcJa.a2IMAhKXy5(text, MO5HVKMERKeUG4WwCdm.a2IMAhKXy5(molSYS_VAR.List_Load_Y[num25, current2.id], MO5HVKMERKeUG4WwCdm.KAmMgMqNcw), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F957AC1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), Niq57rMycE4JFdwxcJa.LEeM75EXwO);
																num23 = 5;
																continue;
															case 3:
																num25 = 1;
																num23 = 10;
																continue;
															case 1:
															case 10:
																if (num25 > num24)
																{
																	num23 = 15;
																	if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f == 0)
																	{
																		num23 = 9;
																	}
																	continue;
																}
																goto case 2;
															case 8:
																text = f2USGHwITfZZJ8vWLts.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA6DB5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(current2.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x543629F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73), f2USGHwITfZZJ8vWLts.SJGwre6AZg);
																num23 = 17;
																if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 != 0)
																{
																	num23 = 7;
																}
																continue;
															case 6:
																current2 = enumerator2.Current;
																num23 = 8;
																continue;
															case 7:
																num24 = num20;
																num23 = 3;
																continue;
															case 0:
																goto end_IL_0825;
															}
															break;
														}
														flag3 = enumerator2.MoveNext();
														num21 = 18;
														goto IL_0821;
														continue;
														end_IL_0825:
														break;
													}
													break;
												}
											}
											finally
											{
												((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
												int num26 = 0;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
												{
													num26 = 6;
												}
												while (true)
												{
													switch (num26)
													{
													default:
														if (num27 == 988)
														{
															num26 = num27;
															continue;
														}
														break;
													case 0:
														break;
													}
													break;
												}
											}
											goto case 7;
										case 36:
											text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4386A36 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
											num5 = 27;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
											{
												num5 = 31;
											}
											continue;
										case 38:
											text = f2USGHwITfZZJ8vWLts.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9D6EF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba), xak9MowRHD75kFysc8E.a2IMAhKXy5(num9, xak9MowRHD75kFysc8E.cwywsn5Tfk), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D248 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), f2USGHwITfZZJ8vWLts.SJGwre6AZg);
											num3 = 62;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
											{
												num3 = 54;
											}
											break;
										case 52:
											num11 = num20;
											num5 = 51;
											continue;
										case 6:
										case 22:
											obj.$VB$Local_i++;
											num5 = 14;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c == 0)
											{
												num5 = 25;
											}
											continue;
										case 1:
											num7 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(mass_Ratio, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
											num5 = 2;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
											{
												num5 = 5;
											}
											continue;
										case 16:
											num20 = obj2.$VB$Local_i;
											num5 = 53;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 != 0)
											{
												num5 = 50;
											}
											continue;
										case 28:
											mass_Ratio = source.Where(obj2._Lambda$__5).First().Mass_Ratio;
											num5 = 54;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
											{
												num5 = 1;
											}
											continue;
										case 15:
											num9 = 1;
											num5 = 53;
											continue;
										case 39:
										{
											_Closure$__5-0 obj3 = obj;
											num12 = count2;
											obj3.$VB$Local_i = 1;
											num5 = 24;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 == 0)
											{
												num5 = 58;
											}
											continue;
										}
										case 0:
											num5 = 33;
											continue;
										case 29:
										case 50:
											text = oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B41433 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865);
											num5 = 23;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
											{
												num5 = 18;
											}
											continue;
										case 48:
											text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB15A1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
											num5 = 52;
											continue;
										case 41:
											text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4386A36 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
											num5 = 17;
											continue;
										case 54:
											num10++;
											num5 = 10;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
											{
												num5 = 52;
											}
											continue;
										case 19:
											count2 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
											{
												int num31 = 1;
												bool result2 = default;
												while (true)
												{
													int num32 = num31;
													while (true)
													{
														switch (num32)
														{
														default:
															if (num31 == 990)
															{
																break;
															}
															goto case 1;
														case 1:
															result2 = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
															num32 = 5;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
															{
																num32 = 0;
															}
															continue;
														case 0:
														case 2:
															return result2;
														}
														break;
													}
												}
											}).ToList().Count;
											num3 = 18;
											break;
										case 18:
											count = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I5-1 == null) ? (_Closure$__.$I5-1 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
											{
												int num31 = 2;
												bool result2 = default;
												while (true)
												{
													int num32 = num31;
													while (true)
													{
														switch (num32)
														{
														default:
															goto IL_0025;
														case 0:
														case 1:
															return result2;
														case 2:
															break;
														}
														goto IL_005f;
														IL_0025:
														if (num31 == 990)
														{
															break;
														}
														goto IL_005f;
														IL_005f:
														result2 = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
														num32 = 1;
														if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc == 0)
														{
															num32 = 7;
														}
													}
												}
											}) : _Closure$__.$I5-1).ToList().Count;
											num5 = 27;
											continue;
										case 27:
											source2 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I5-2 == null) ? (_Closure$__.$I5-2 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
											{
												int num31 = 1;
												bool result2 = default;
												while (true)
												{
													int num32 = num31;
													while (true)
													{
														switch (num32)
														{
														default:
															goto IL_0025;
														case 1:
															result2 = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
															num32 = 5;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
															{
																num32 = 0;
															}
															continue;
														case 0:
														case 2:
															break;
														}
														goto IL_0063;
														IL_0025:
														if (num31 == 990)
														{
															break;
														}
														goto IL_0063;
														IL_0063:
														return result2;
													}
												}
											}) : _Closure$__.$I5-2).ToList();
											num5 = 40;
											continue;
										case 40:
											source = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
											{
												int num31 = 2;
												bool result2 = default;
												while (true)
												{
													int num32 = num31;
													while (true)
													{
														switch (num32)
														{
														default:
															if (num31 == 990)
															{
																break;
															}
															goto case 2;
														case 2:
															result2 = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
															num32 = 3;
															if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
															{
																num32 = 1;
															}
															continue;
														case 0:
														case 1:
															return result2;
														}
														break;
													}
												}
											}).ToList();
											num5 = 47;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
											{
												num5 = 22;
											}
											continue;
										case 14:
											goto end_IL_0093;
										}
										goto IL_008b;
										continue;
										end_IL_0093:
										break;
									}
									break;
								}
								break;
							}
						}
						catch (Exception ex)
						{
							ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
							Exception ex2 = ex;
							int num29 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
							{
								num29 = 1;
							}
							while (true)
							{
								switch (num29)
								{
								default:
									if (num30 == 990)
									{
										num29 = num30;
										continue;
									}
									break;
								case 0:
									aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
									num29 = 2;
									continue;
								case 1:
									break;
								case 2:
									goto end_IL_0014_2;
								}
								result = false;
								num29 = 7;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae == 0)
								{
									num29 = 0;
								}
							}
						}
						goto case 2;
					case 0:
					case 1:
						break;
						end_IL_0014_2:
						break;
					}
					return result;
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

	public static string TEXT_Quote_Num(double Num)
	{
		int num = 7;
		int num4 = default;
		bool flag = default;
		string text = default;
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
						if (num2 != 24)
						{
							if (num2 == 1005)
							{
								goto end_IL_0014;
							}
							goto IL_01c9;
						}
						goto case 1;
					case 10:
						switch (num4)
						{
						case 5:
							goto IL_0186;
						case 4:
							goto IL_01c9;
						case 2:
							goto IL_0271;
						case 3:
							goto IL_0280;
						case 1:
							goto IL_0326;
						}
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 == 0)
						{
							num3 = 13;
						}
						continue;
					case 6:
						flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(mrnv2TYmf6C1QJMJAko.a2IMAhKXy5(text, 1, mrnv2TYmf6C1QJMJAko.MCfY8LgnAH), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC4B3C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f == 0)
						{
							num3 = 5;
						}
						continue;
					case 7:
						text = hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cUD6XpYEgMvBdq2fh0m.a2IMAhKXy5(Num, cUD6XpYEgMvBdq2fh0m.TXBYgsHaXM), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9);
						num = 6;
						break;
					case 5:
						if (!flag)
						{
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 3;
					case 9:
						goto IL_0186;
					case 4:
						goto IL_01c9;
					case 1:
						num4 = x43J7aYcZxpk2FpIdl0.a2IMAhKXy5(text, x43J7aYcZxpk2FpIdl0.uCQY1nKU8N);
						num3 = 10;
						continue;
					case 8:
					case 16:
						return result;
					case 2:
					case 12:
					case 13:
					case 14:
					case 15:
					case 17:
						goto IL_0271;
					case 11:
						goto IL_0280;
					case 3:
						text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA511B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), text, XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num = 24;
						break;
					case 0:
						goto IL_0326;
						IL_0186:
						text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F95709F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num3 = 2;
						continue;
						IL_0326:
						text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C4392 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num3 = 12;
						continue;
						IL_0280:
						text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB15DD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num3 = 23;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 != 0)
						{
							num3 = 17;
						}
						continue;
						IL_01c9:
						text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50ACBE7E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num = 15;
						break;
						IL_0271:
						result = text;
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
		}
	}

	public static void Return_Tham_So_Bieu_Dien_Pho(kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN Loai_Nen_Dat_ID)
	{
		int num = 15;
		molFile_QC02.ENUM_LOAIPHO eNUM_LOAIPHO = default;
		kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN eNUM_LOAIDATNEN2 = default;
		kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN eNUM_LOAIDATNEN = default;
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
						if (num2 != 69)
						{
							goto end_IL_0014;
						}
						if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_1)
						{
							num3 = 11;
							continue;
						}
						goto case 51;
					case 53:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.6;
						num3 = 38;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 == 0)
						{
							num3 = 48;
						}
						continue;
					case 54:
						return;
					case 2:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.5;
						num3 = 37;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 != 0)
						{
							num3 = 26;
						}
						continue;
					case 0:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.6;
						num3 = 20;
						continue;
					case 46:
						return;
					case 30:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.15;
						num3 = 49;
						continue;
					case 5:
						goto IL_0209;
					case 14:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.4;
						num = 29;
						break;
					case 38:
						goto IL_024f;
					case 43:
						goto IL_0268;
					case 42:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.25;
						num3 = 8;
						continue;
					case 3:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.25;
						num3 = 18;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
						{
							num3 = 34;
						}
						continue;
					case 1:
						return;
					case 10:
						return;
					case 13:
						return;
					case 24:
						return;
					case 52:
						return;
					case 55:
						return;
					case 17:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.15;
						num3 = 60;
						continue;
					case 59:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.8;
						num3 = 56;
						continue;
					case 26:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 2.0;
						num3 = 54;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b != 0)
						{
							num3 = 6;
						}
						continue;
					case 35:
						return;
					case 58:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.1;
						num3 = 42;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 == 0)
						{
							num3 = 19;
						}
						continue;
					case 40:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 1.2;
						num3 = 62;
						continue;
					case 31:
						return;
					case 23:
						goto IL_03bf;
					case 36:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 2.0;
						num3 = 52;
						continue;
					case 60:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.2;
						num3 = 50;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 != 0)
						{
							num3 = 0;
						}
						continue;
					case 28:
						goto IL_041d;
					case 15:
						eNUM_LOAIPHO = molFile_QC02.Return_LoaiPho_by_TinhThanh_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID);
						num = 69;
						break;
					case 27:
						switch (eNUM_LOAIDATNEN2)
						{
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_C:
							break;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_D:
							goto IL_041d;
						default:
							goto IL_0474;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_A:
							goto IL_05de;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_E:
							goto IL_067b;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_B:
							goto IL_0826;
						}
						goto case 17;
					case 32:
						switch (eNUM_LOAIDATNEN)
						{
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_E:
							break;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_D:
							goto IL_0209;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_A:
							goto IL_024f;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_B:
							goto IL_0268;
						case kcs_common.clsSYS_TYPE.ENUM_LOAIDATNEN.DAT_C:
							goto IL_03bf;
						default:
							goto IL_049b;
						}
						goto case 53;
					case 49:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.5;
						num3 = 36;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 != 0)
						{
							num3 = 8;
						}
						continue;
					case 7:
						return;
					case 9:
						return;
					case 18:
						return;
					case 61:
						return;
					case 62:
						return;
					case 8:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 1.2;
						num = 31;
						break;
					case 12:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.2;
						num3 = 59;
						continue;
					case 33:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.05;
						num3 = 41;
						continue;
					case 57:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.15;
						num3 = 14;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c1c6c8655874170a742ddf61d43490e != 0)
						{
							num3 = 37;
						}
						continue;
					case 16:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.25;
						num3 = 19;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a == 0)
						{
							num3 = 45;
						}
						continue;
					case 37:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.3;
						num3 = 50;
						continue;
					case 25:
						goto IL_05de;
					case 51:
						eNUM_LOAIDATNEN2 = Loai_Nen_Dat_ID;
						num3 = 27;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
						{
							num3 = 1;
						}
						continue;
					case 34:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 1.2;
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d != 0)
						{
							num3 = 59;
						}
						continue;
					case 22:
						goto IL_067b;
					case 6:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.1;
						num3 = 37;
						continue;
					case 19:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 1.2;
						num3 = 68;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 == 0)
						{
							num3 = 61;
						}
						continue;
					case 48:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.05;
						num3 = 3;
						continue;
					case 50:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 1.2;
						num3 = 18;
						continue;
					case 41:
						molSYS_VAR.SYS_DATA_PARAMETER_TC = 0.25;
						num3 = 40;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239 == 0)
						{
							num3 = 66;
						}
						continue;
					case 47:
						eNUM_LOAIDATNEN = Loai_Nen_Dat_ID;
						num3 = 32;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b != 0)
						{
							num3 = 59;
						}
						continue;
					case 29:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 2.0;
						num = 24;
						break;
					case 11:
					case 21:
						if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_2)
						{
							num3 = 46;
							continue;
						}
						goto case 47;
					case 39:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.05;
						num3 = 16;
						continue;
					case 44:
						goto IL_0826;
					case 20:
						molSYS_VAR.SYS_DATA_PARAMETER_TD = 2.0;
						num3 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 != 0)
						{
							num3 = 13;
						}
						continue;
					case 4:
						return;
					case 45:
						molSYS_VAR.SYS_DATA_PARAMETER_TB = 0.15;
						num3 = 36;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 != 0)
						{
							num3 = 2;
						}
						continue;
					case 56:
						{
							molSYS_VAR.SYS_DATA_PARAMETER_TD = 2.0;
							num3 = 55;
							continue;
						}
						IL_0268:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.35;
						num3 = 39;
						continue;
						IL_024f:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.0;
						num3 = 33;
						continue;
						IL_0209:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.8;
						num3 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394 == 0)
						{
							num3 = 57;
						}
						continue;
						IL_049b:
						num3 = 35;
						continue;
						IL_0826:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.2;
						num3 = 30;
						continue;
						IL_067b:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.4;
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
						{
							num3 = 45;
						}
						continue;
						IL_05de:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.0;
						num = 57;
						break;
						IL_0474:
						num3 = 10;
						continue;
						IL_041d:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.35;
						num3 = 12;
						continue;
						IL_03bf:
						molSYS_VAR.SYS_DATA_PARAMETER_S = 1.5;
						num3 = 58;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 1050)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public static void Pass_Data_to_List()
	{
		int num = 8;
		List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info>.Enumerator enumerator4 = default;
		int num27 = default;
		double num28 = default;
		_Closure$__8-2 obj3 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator5 = default;
		int num33 = default;
		_Closure$__8-3 obj4 = default;
		double num31 = default;
		double num29 = default;
		bool flag6 = default;
		int num35 = default;
		bool flag5 = default;
		double num16 = default;
		int num37 = default;
		int count2 = default;
		int num5 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info>.Enumerator enumerator = default;
		int num17 = default;
		double num13 = default;
		bool flag2 = default;
		_Closure$__8-0 obj = default;
		double num12 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator2 = default;
		int num11 = default;
		_Closure$__8-1 obj2 = default;
		double num9 = default;
		bool flag3 = default;
		int num15 = default;
		int num19 = default;
		bool flag = default;
		int count = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator3 = default;
		int num22 = default;
		kcs_common.clsSYS_TYPE.cSTR_Story_byMass current = default;
		bool flag4 = default;
		int num24 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						try
						{
							enumerator4 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I8-5 == null) ? (_Closure$__.$I8-5 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
							{
								int num38 = 1;
								bool result = default;
								while (true)
								{
									int num39 = num38;
									while (true)
									{
										switch (num39)
										{
										default:
											if (num38 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 2:
											return result;
										case 1:
											result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num39 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
											{
												num39 = 3;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure$__.$I8-5).ToList().GetEnumerator();
							int num25 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398 == 0)
							{
								num25 = 1;
							}
							while (true)
							{
								int num26;
								switch (num25)
								{
								case 2:
									return;
								default:
									if (num27 != 16)
									{
										if (num27 != 996)
										{
											break;
										}
										goto IL_068e;
									}
									num28 = 0.0;
									num26 = 6;
									goto IL_068a;
								case 5:
									obj3 = new _Closure$__8-2(obj3);
									num25 = 3;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d == 0)
									{
										num25 = 1;
									}
									continue;
								case 1:
									try
									{
										enumerator5 = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
										int num30 = 5;
										while (true)
										{
											int num32;
											switch (num30)
											{
											default:
												if (num33 != 16)
												{
													if (num33 == 996)
													{
														goto IL_072e;
													}
													goto case 3;
												}
												num28 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(obj4.$VB$Local_xStory.Mass, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC) * num31;
												num30 = 7;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a == 0)
												{
													num30 = 7;
												}
												continue;
											case 8:
												obj4.$VB$NonLocal_$VB$Closure_3 = obj3;
												num30 = 3;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
												{
													num30 = 0;
												}
												continue;
											case 7:
												num29 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(obj4.$VB$Local_xStory.Mass, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC) * kg7sZvRXBg5NCWsQeMy.a2IMAhKXy5(num31, 2.0, kg7sZvRXBg5NCWsQeMy.qTMRjkVCLX);
												num30 = 6;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_edd4e2176d4848c0a1ef66ee0bd153a2 != 0)
												{
													num30 = 2;
												}
												continue;
											case 0:
												obj4.$VB$Local_xStory = enumerator5.Current;
												num32 = 2;
												goto IL_072a;
											case 2:
												num31 = Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(kcs_common.clsSYS_TYPE.Data_Building_Mode.Where(obj4._Lambda$__6).First().u, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
												num32 = 11;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556 != 0)
												{
													num32 = 16;
												}
												goto IL_072a;
											case 5:
											case 6:
												flag6 = enumerator5.MoveNext();
												num30 = 3;
												continue;
											case 4:
												obj4 = new _Closure$__8-3(obj4);
												num30 = 8;
												continue;
											case 3:
												if (!flag6)
												{
													num30 = 9;
													if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398 != 0)
													{
														num30 = 1;
													}
													continue;
												}
												goto case 4;
											case 1:
												break;
												IL_072e:
												num30 = num33;
												continue;
												IL_072a:
												num33 = num32;
												goto IL_072e;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
										int num34 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
										{
											num34 = 1;
										}
										while (true)
										{
											switch (num34)
											{
											default:
												if (num35 == 988)
												{
													num34 = num35;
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
								case 6:
									num29 = 0.0;
									num25 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
									{
										num25 = 6;
									}
									continue;
								case 8:
									if (!flag5)
									{
										num25 = 2;
										continue;
									}
									goto case 5;
								case 3:
									obj3.$VB$Local_xMode = enumerator4.Current;
									num26 = 16;
									goto IL_068a;
								case 0:
								case 4:
									flag5 = enumerator4.MoveNext();
									num25 = 8;
									continue;
								case 7:
									break;
									IL_068a:
									num27 = num26;
									goto IL_068e;
									IL_068e:
									num25 = num27;
									continue;
								}
								obj3.$VB$Local_xMode.Mass_Ratio = new decimal(kg7sZvRXBg5NCWsQeMy.a2IMAhKXy5(num28, 2.0, kg7sZvRXBg5NCWsQeMy.qTMRjkVCLX) / num29 / num16 * 100.0);
								num25 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b61ab3c28a4400d8bbbbf5e85402711 != 0)
								{
									num25 = 16;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
							int num36 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 != 0)
							{
								num36 = 3;
							}
							while (true)
							{
								switch (num36)
								{
								default:
									if (num37 == 988)
									{
										num36 = num37;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
					case 12:
						molSYS_VAR.List_Load_X = checked(new decimal[count2 + 1, num5 + 1]);
						num3 = 19;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c == 0)
						{
							num3 = 9;
						}
						continue;
					case 2:
						try
						{
							enumerator = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
							{
								int num38 = 1;
								bool result = default;
								while (true)
								{
									int num39 = num38;
									while (true)
									{
										switch (num39)
										{
										default:
											if (num38 == 990)
											{
												break;
											}
											goto case 1;
										case 1:
											result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
											num39 = 5;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 == 0)
											{
												num39 = 0;
											}
											continue;
										case 0:
										case 2:
											return result;
										}
										break;
									}
								}
							}).ToList().GetEnumerator();
							int num6 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 != 0)
							{
								num6 = 1;
							}
							while (true)
							{
								int num7;
								switch (num6)
								{
								default:
									if (num17 != 16)
									{
										if (num17 == 996)
										{
											goto IL_011d;
										}
										goto case 4;
									}
									num13 = 0.0;
									num6 = 3;
									continue;
								case 2:
								case 6:
									flag2 = enumerator.MoveNext();
									num6 = 16;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55668c2deeea46a4b83d17b48b2b82e0 != 0)
									{
										num6 = 0;
									}
									continue;
								case 8:
									obj.$VB$Local_xMode.Mass_Ratio = new decimal(kg7sZvRXBg5NCWsQeMy.a2IMAhKXy5(num13, 2.0, kg7sZvRXBg5NCWsQeMy.qTMRjkVCLX) / num12 / num16 * 100.0);
									num7 = 6;
									goto IL_0119;
								case 3:
									num12 = 0.0;
									num6 = 4;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
									{
										num6 = 3;
									}
									continue;
								case 0:
									if (!flag2)
									{
										num6 = 5;
										continue;
									}
									break;
								case 4:
									try
									{
										enumerator2 = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
										int num8 = 6;
										while (true)
										{
											switch (num8)
											{
											default:
												if (num11 != 16)
												{
													if (num11 == 996)
													{
														goto IL_023a;
													}
													goto case 0;
												}
												obj2.$VB$Local_xStory = enumerator2.Current;
												num8 = 9;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1b383844e0d14de78f5fdc9953ffb536 == 0)
												{
													num8 = 2;
												}
												continue;
											case 2:
												num9 = Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(kcs_common.clsSYS_TYPE.Data_Building_Mode.Where(obj2._Lambda$__4).First().u, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
												num8 = 2;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
												{
													num8 = 5;
												}
												continue;
											case 5:
												num13 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(obj2.$VB$Local_xStory.Mass, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC) * num9;
												num8 = 4;
												continue;
											case 4:
												num12 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(obj2.$VB$Local_xStory.Mass, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC) * kg7sZvRXBg5NCWsQeMy.a2IMAhKXy5(num9, 2.0, kg7sZvRXBg5NCWsQeMy.qTMRjkVCLX);
												num8 = 3;
												continue;
											case 0:
												obj2 = new _Closure$__8-1(obj2);
												num8 = 8;
												continue;
											case 1:
												if (!flag3)
												{
													num8 = 7;
													continue;
												}
												goto case 0;
											case 8:
											{
												obj2.$VB$NonLocal_$VB$Closure_2 = obj;
												int num10 = 9;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
												{
													num10 = 16;
												}
												num11 = num10;
												goto IL_023a;
											}
											case 3:
											case 6:
												flag3 = enumerator2.MoveNext();
												num8 = 1;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a7bdd8476e62492491219ccc9fb0d106 != 0)
												{
													num8 = 11;
												}
												continue;
											case 7:
												break;
												IL_023a:
												num8 = num11;
												continue;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										int num14 = 6;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e != 0)
										{
											num14 = 0;
										}
										while (true)
										{
											switch (num14)
											{
											default:
												if (num15 == 988)
												{
													num14 = num15;
													continue;
												}
												break;
											case 0:
												break;
											}
											break;
										}
									}
									goto case 8;
								case 7:
									break;
								case 1:
									obj.$VB$Local_xMode = enumerator.Current;
									num7 = 16;
									goto IL_0119;
								case 5:
									goto end_IL_0121;
									IL_0119:
									num17 = num7;
									goto IL_011d;
									IL_011d:
									num6 = num17;
									continue;
								}
								obj = new _Closure$__8-0(obj);
								num6 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 != 0)
								{
									num6 = 9;
								}
								continue;
								end_IL_0121:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num18 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 == 0)
							{
								num18 = 5;
							}
							while (true)
							{
								switch (num18)
								{
								default:
									if (num19 == 988)
									{
										num18 = num19;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 4;
					case 15:
						num3 = 2;
						continue;
					case 11:
						return;
					case 6:
						return;
					case 1:
						if (flag)
						{
							num3 = 11;
							continue;
						}
						goto case 16;
					case 9:
						molSYS_VAR.List_Load_Y = checked(new decimal[count + 1, num5 + 1]);
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 == 0)
						{
							num3 = 13;
						}
						continue;
					case 5:
						if (kcs_common.clsSYS_TYPE.Data_Mode_Info.Count == 0)
						{
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 7;
					case 8:
						if (kcs_common.clsSYS_TYPE.Data_Story_byMass.Count != 0)
						{
							num3 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 5;
					case 4:
						num = 22;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6 != 0)
						{
							num = 23;
						}
						break;
					case 13:
						num16 = 0.0;
						num3 = 14;
						continue;
					case 0:
						num4 = ((kcs_common.clsSYS_TYPE.Data_Building_Mode.Count == 0) ? 1 : 0);
						goto IL_0cd1;
					case 14:
						try
						{
							enumerator3 = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
							int num20 = 4;
							while (true)
							{
								switch (num20)
								{
								default:
									if (num22 == 12)
									{
										break;
									}
									if (num22 == 992)
									{
										goto IL_0b6c;
									}
									goto case 0;
								case 0:
									current = enumerator3.Current;
									num20 = 2;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a63616457d04493a090743e6cd984d2 != 0)
									{
										num20 = 10;
									}
									continue;
								case 1:
									if (!flag4)
									{
										num20 = 3;
										continue;
									}
									goto case 0;
								case 2:
								{
									num16 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(current.Mass, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
									int num21 = 12;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 != 0)
									{
										num21 = 4;
									}
									num22 = num21;
									goto IL_0b6c;
								}
								case 4:
									break;
								case 3:
									goto end_IL_0b70;
									IL_0b6c:
									num20 = num22;
									continue;
								}
								flag4 = enumerator3.MoveNext();
								num20 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a63616457d04493a090743e6cd984d2 == 0)
								{
									num20 = 1;
								}
								continue;
								end_IL_0b70:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							int num23 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
							{
								num23 = 0;
							}
							while (true)
							{
								switch (num23)
								{
								default:
									if (num24 == 988)
									{
										num23 = num24;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 15;
					case 7:
						num4 = 0;
						goto IL_0cd1;
					case 16:
						num5 = kcs_common.clsSYS_TYPE.Data_Story_byMass.Max((_Closure$__.$I8-0 == null) ? (_Closure$__.$I8-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Story_byMass x) =>
						{
							int num38 = 1;
							int id = default;
							while (true)
							{
								int num39 = num38;
								while (true)
								{
									switch (num39)
									{
									default:
										goto IL_0025;
									case 0:
									case 2:
										return id;
									case 1:
										break;
									}
									goto IL_003b;
									IL_0025:
									if (num38 == 990)
									{
										break;
									}
									goto IL_003b;
									IL_003b:
									id = x.id;
									num39 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
									{
										num39 = 1;
									}
								}
							}
						}) : _Closure$__.$I8-0);
						num3 = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_14fffb796ed445d891da1d47b6e54eff != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						count2 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
						{
							int num38 = 2;
							bool result = default;
							while (true)
							{
								int num39 = num38;
								while (true)
								{
									switch (num39)
									{
									default:
										goto IL_0025;
									case 0:
									case 1:
										return result;
									case 2:
										break;
									}
									goto IL_003b;
									IL_0025:
									if (num38 == 990)
									{
										break;
									}
									goto IL_003b;
									IL_003b:
									result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
									num39 = 3;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
									{
										num39 = 1;
									}
								}
							}
						}).ToList().Count;
						num3 = 10;
						continue;
					case 10:
						{
							count = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I8-2 == null) ? (_Closure$__.$I8-2 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info x) =>
							{
								int num38 = 1;
								bool result = default;
								while (true)
								{
									int num39 = num38;
									while (true)
									{
										switch (num39)
										{
										default:
											if (num38 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 2:
											return result;
										case 1:
											result = x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num39 = 7;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
											{
												num39 = 0;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure$__.$I8-2).ToList().Count;
							num3 = 12;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f == 0)
							{
								num3 = 4;
							}
							continue;
						}
						IL_0cd1:
						flag = (byte)num4 != 0;
						num = 1;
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

	static molFunc()
	{
		oMu6jVbdhHEH79DDhU.n8kD0qL3P();
	}

	internal static bool qrhQQ0M81KroeylVRkdr()
	{
		return qlOvZGM8crp45pOX6REA == null;
	}

	internal static molFunc AELtHpM8Kjs7eDoFe8cc()
	{
		return qlOvZGM8crp45pOX6REA;
	}
}
