using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using AoIBWWlDJbaf7LijnA;
using Microsoft.VisualBasic.CompilerServices;
using QC02_Plugin;
using UWxvxUSU2ZrCqT9K8B;
using kcs_common;
using kcs_common_wpf;

namespace EQL_2026;

[StandardModule]
internal sealed class molFunc_File
{
	public enum ExportResult
	{
		Success,
		Cancel,
		Failed
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure$__
	{
		public static readonly _Closure$__ $I;

		public static Func<string, bool> $I2-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I11-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Story_byMass, int> $I11-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I11-3;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Story_byMass, int> $I13-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I13-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I13-2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I13-5;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I13-6;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I15-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I15-1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I16-0;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Mode_Info, bool> $I16-1;

		internal static _Closure$__ eqB4BYM1suefPl0SlgRm;

		public _Closure$__()
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398 == 0)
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
			int num = 2;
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
								gttro5yuWySr2hbdEM.kAA5ah4jrN0();
								num3 = 3;
								continue;
							}
							goto end_IL_0014;
						case 1:
							break;
						case 0:
							return;
						case 2:
							oMu6jVbdhHEH79DDhU.n8kD0qL3P();
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 != 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							$I = new _Closure$__();
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec != 0)
							{
								num3 = 6;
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
				oMu6jVbdhHEH79DDhU.u1hOixwpQ();
				num = 10;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 == 0)
				{
					num = 1;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__2-0(string fieldName)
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
						result = cI0ZbCwkwGagGoDHF7K.a2IMAhKXy5(fieldName, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x206367AF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), StringComparison.OrdinalIgnoreCase, cI0ZbCwkwGagGoDHF7K.kmnw0hDXbk);
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_00ab;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00ab;
					IL_00ab:
					return result;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__11-0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f != 0)
						{
							num2 = 1;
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

		[SpecialName]
		internal int _Lambda$__11-1(kcs_common.clsSYS_TYPE.cSTR_Story_byMass x)
		{
			int num = 1;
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
							break;
						}
						goto case 1;
					case 1:
						level = x.level;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 2:
						return level;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__11-3(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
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
		internal int _Lambda$__13-0(kcs_common.clsSYS_TYPE.cSTR_Story_byMass x)
		{
			int num = 1;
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
							break;
						}
						goto case 1;
					case 1:
						level = x.level;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						return level;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__13-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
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
		internal bool _Lambda$__13-2(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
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
		internal bool _Lambda$__13-5(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 6;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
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

		[SpecialName]
		internal bool _Lambda$__13-6(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b != 0)
						{
							num2 = 1;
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

		[SpecialName]
		internal bool _Lambda$__15-0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 != 0)
						{
							num2 = 5;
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
		internal bool _Lambda$__15-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 == 0)
						{
							num2 = 1;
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

		[SpecialName]
		internal bool _Lambda$__16-0(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 == 0)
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
		internal bool _Lambda$__16-1(kcs_common.clsSYS_TYPE.cSTR_Mode_Info X)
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
						result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b != 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 1:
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

		internal static bool qbGLYdM1YrWA9E0DepG8()
		{
			return eqB4BYM1suefPl0SlgRm == null;
		}

		internal static _Closure$__ K2xHYTM1tEcxerDdq0LJ()
		{
			return eqB4BYM1suefPl0SlgRm;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__11-0
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_xStory;

		internal static _Closure$__11-0 bLkhb1M1i75JbPYWeYdZ;

		public _Closure$__11-0(_Closure$__11-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 != 0)
			{
				num = 7;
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
						num = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b == 0)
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
				$VB$Local_xStory = arg0.$VB$Local_xStory;
				num = 2;
			}
		}

		[SpecialName]
		internal bool _Lambda$__2(kcs_common.clsSYS_TYPE.cSTR_Building_Mode x)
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(x.story, $VB$Local_xStory.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
							goto IL_00dd;
						case 3:
							if (x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X)
							{
								num = 2;
								break;
							}
							goto IL_00dc;
						case 2:
							if (x.mode_id == 1)
							{
								num = 6;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 == 0)
								{
									num = 10;
								}
								break;
							}
							goto IL_00dc;
						case 0:
						case 1:
							{
								return result;
							}
							IL_00dd:
							result = (byte)num4 != 0;
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e == 0)
							{
								num3 = 10;
							}
							continue;
							IL_00dc:
							num4 = 0;
							goto IL_00dd;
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

		static _Closure$__11-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool mOhGlXM1xr1gvvTr1Syj()
		{
			return bLkhb1M1i75JbPYWeYdZ == null;
		}

		internal static _Closure$__11-0 SjPTkLM1OTNcOOGLO2NK()
		{
			return bLkhb1M1i75JbPYWeYdZ;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__11-1
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_xStory;

		private static _Closure$__11-1 ocHNX3M1A1kOGMYCA6KB;

		public _Closure$__11-1(_Closure$__11-1 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
			{
				num = 8;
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
				case 1:
					$VB$Local_xStory = arg0.$VB$Local_xStory;
					num = 5;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 != 0)
					{
						num = 2;
					}
					break;
				case 0:
					if (arg0 != null)
					{
						num = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
						{
							num = 1;
						}
						break;
					}
					return;
				case 2:
					return;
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
							if (num2 != 10 && num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						case 1:
							if (x.mode_id == 1)
							{
								num3 = 8;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 != 0)
								{
									num3 = 3;
								}
								break;
							}
							goto IL_00f1;
						case 3:
							num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(x.story, $VB$Local_xStory.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
							goto end_IL_0010;
						case 0:
							return result;
						case 2:
							{
								if (x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y)
								{
									num3 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 == 0)
									{
										num3 = 0;
									}
									break;
								}
								goto IL_00f1;
							}
							IL_00f1:
							num4 = 0;
							goto end_IL_0010;
						}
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
			}
		}

		static _Closure$__11-1()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool ukQlgnM1IsxShCPZZYYJ()
		{
			return ocHNX3M1A1kOGMYCA6KB == null;
		}

		internal static _Closure$__11-1 geoINxM1rO8oTtnUGmAn()
		{
			return ocHNX3M1A1kOGMYCA6KB;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__13-0
	{
		public int $VB$Local_i;

		private static _Closure$__13-0 vWeOHqM1etCpe3Rey67s;

		public _Closure$__13-0(_Closure$__13-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 == 0)
			{
				num = 2;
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
				case 2:
					return;
				case 1:
					$VB$Local_i = arg0.$VB$Local_i;
					num = 2;
					break;
				case 0:
					if (arg0 == null)
					{
						return;
					}
					num = 4;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 != 0)
					{
						num = 1;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__3(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.mode_id == $VB$Local_i;
						num2 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_008c;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008c;
					IL_008c:
					return result;
				}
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
						num2 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_008c;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008c;
					IL_008c:
					return result;
				}
			}
		}

		static _Closure$__13-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool KEj4S6M1hXqW9Y8NMDmB()
		{
			return vWeOHqM1etCpe3Rey67s == null;
		}

		internal static _Closure$__13-0 DEJN52M1V2qECaSDnyKq()
		{
			return vWeOHqM1etCpe3Rey67s;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__13-1
	{
		public int $VB$Local_i;

		private static _Closure$__13-1 OwCKAKM1JxXtMiI8YPU7;

		public _Closure$__13-1(_Closure$__13-1 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b != 0)
			{
				num = 8;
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
					goto case 2;
				case 2:
					$VB$Local_i = arg0.$VB$Local_i;
					num = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
					{
						num = 1;
					}
					break;
				case 1:
					return;
				case 0:
					if (arg0 == null)
					{
						return;
					}
					num = 2;
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__7(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.mode_id == $VB$Local_i;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_008c;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008c;
					IL_008c:
					return result;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__8(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_008c;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_008c;
					IL_008c:
					return result;
				}
			}
		}

		static _Closure$__13-1()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool AVl0U2M1vOcSyCRcWvqk()
		{
			return OwCKAKM1JxXtMiI8YPU7 == null;
		}

		internal static _Closure$__13-1 dE8TL9M1nwJ2Qqdrl9CC()
		{
			return OwCKAKM1JxXtMiI8YPU7;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__13-2
	{
		public int $VB$Local_i;

		private static _Closure$__13-2 mMQgnSM1SIb0AMmtrZP2;

		public _Closure$__13-2(_Closure$__13-2 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 3;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b == 0)
			{
				num = 3;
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
				case 3:
					if (arg0 == null)
					{
						num = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 != 0)
						{
							num = 2;
						}
						continue;
					}
					break;
				case 0:
					return;
				case 1:
					return;
				case 2:
					break;
				}
				$VB$Local_i = arg0.$VB$Local_i;
				num = 4;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
				{
					num = 1;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__9(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 != 0)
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
		internal bool _Lambda$__10(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.mode_id == $VB$Local_i;
						num2 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a != 0)
						{
							num2 = 7;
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

		static _Closure$__13-2()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool xfjWeeM1bblupyMkZ6h8()
		{
			return mMQgnSM1SIb0AMmtrZP2 == null;
		}

		internal static _Closure$__13-2 DA9YgXM1kIrKEn6CweKE()
		{
			return mMQgnSM1SIb0AMmtrZP2;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__13-3
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_xStory;

		public _Closure$__13-2 $VB$NonLocal_$VB$Closure_2;

		private static _Closure$__13-3 qNdb3WM10djUUio3SSlP;

		public _Closure$__13-3(_Closure$__13-3 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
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
				case 1:
					return;
				case 2:
					if (arg0 == null)
					{
						return;
					}
					num = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
					{
						num = 5;
					}
					break;
				case 0:
					$VB$Local_xStory = arg0.$VB$Local_xStory;
					num = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 != 0)
					{
						num = 3;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__11(kcs_common.clsSYS_TYPE.cSTR_Building_Mode x)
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
							if (num2 != 10 && num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 3;
						case 2:
							if (x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X)
							{
								num3 = 10;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 == 0)
								{
									num3 = 1;
								}
								break;
							}
							goto IL_00fb;
						case 3:
							return result;
						case 0:
							num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(x.story, $VB$Local_xStory.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
							goto end_IL_0010;
						case 1:
							{
								if (x.mode_id == $VB$NonLocal_$VB$Closure_2.$VB$Local_i)
								{
									num3 = 4;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f != 0)
									{
										num3 = 0;
									}
									break;
								}
								goto IL_00fb;
							}
							IL_00fb:
							num4 = 0;
							goto end_IL_0010;
						}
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
			}
		}

		static _Closure$__13-3()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool M6seSTM14NOC3VFroym3()
		{
			return qNdb3WM10djUUio3SSlP == null;
		}

		internal static _Closure$__13-3 Yd6vJFM1PwLhmlPqFZoh()
		{
			return qNdb3WM10djUUio3SSlP;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__13-4
	{
		public int $VB$Local_i;

		internal static _Closure$__13-4 NkJdWAM16qx6EdSYFbYt;

		public _Closure$__13-4(_Closure$__13-4 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
			{
				num = 6;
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
					goto case 0;
				case 1:
					return;
				case 3:
					$VB$Local_i = arg0.$VB$Local_i;
					num = 3;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 != 0)
					{
						num = 2;
					}
					break;
				case 2:
					return;
				case 0:
					if (arg0 == null)
					{
						num = 3;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 != 0)
						{
							num = 1;
						}
						break;
					}
					goto case 3;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__12(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951 != 0)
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

		static _Closure$__13-4()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool NKYgqSM1UavWPaUl7KQK()
		{
			return NkJdWAM16qx6EdSYFbYt == null;
		}

		internal static _Closure$__13-4 J1SeYIM1CnLBh6c4p0If()
		{
			return NkJdWAM16qx6EdSYFbYt;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__13-5
	{
		public kcs_common.clsSYS_TYPE.cSTR_Story_byMass $VB$Local_xStory;

		public _Closure$__13-4 $VB$NonLocal_$VB$Closure_3;

		internal static _Closure$__13-5 VhRk8sM1aciXE7cp2gRM;

		public _Closure$__13-5(_Closure$__13-5 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 2;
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
					break;
				case 0:
					return;
				case 1:
					return;
				case 2:
					if (arg0 == null)
					{
						num = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94fa2cc9265c4d5c91982a219a65b119 == 0)
						{
							num = 1;
						}
						continue;
					}
					break;
				case 3:
					break;
				}
				$VB$Local_xStory = arg0.$VB$Local_xStory;
				num = 0;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 == 0)
				{
					num = 6;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__13(kcs_common.clsSYS_TYPE.cSTR_Building_Mode x)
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							if (x.mode_id == $VB$NonLocal_$VB$Closure_3.$VB$Local_i)
							{
								num3 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
								{
									num3 = 6;
								}
								continue;
							}
							goto IL_00e6;
						case 3:
							if (x.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y)
							{
								break;
							}
							goto IL_00e6;
						case 0:
						case 2:
							return result;
						case 1:
							{
								num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(x.story, $VB$Local_xStory.label, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
								goto IL_00e7;
							}
							IL_00e6:
							num4 = 0;
							goto IL_00e7;
							IL_00e7:
							result = (byte)num4 != 0;
							num3 = 10;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 != 0)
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
				num = 4;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 != 0)
				{
					num = 10;
				}
			}
		}

		static _Closure$__13-5()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool KCeGhWM1GXq25mblSANn()
		{
			return VhRk8sM1aciXE7cp2gRM == null;
		}

		internal static _Closure$__13-5 CO2mDZM1fMvDbFUR4wIr()
		{
			return VhRk8sM1aciXE7cp2gRM;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__15-0
	{
		public int $VB$Local_i;

		internal static _Closure$__15-0 WAI4A4M1EL4nWYdRybMh;

		public _Closure$__15-0(_Closure$__15-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 3;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
			{
				num = 3;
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
					goto case 0;
				case 0:
					$VB$Local_i = arg0.$VB$Local_i;
					num = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 != 0)
					{
						num = 4;
					}
					break;
				case 1:
					return;
				case 2:
					return;
				case 3:
					if (arg0 == null)
					{
						num = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 != 0)
						{
							num = 4;
						}
						break;
					}
					goto case 0;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__2(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 != 0)
						{
							num2 = 3;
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

		static _Closure$__15-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool cLuegfM1gSOwuXb2H5Hk()
		{
			return WAI4A4M1EL4nWYdRybMh == null;
		}

		internal static _Closure$__15-0 AILaDIM1mTNx4wQgbhn8()
		{
			return WAI4A4M1EL4nWYdRybMh;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure$__16-0
	{
		public int $VB$Local_i;

		private static _Closure$__16-0 gRWaX0M180m5KGr0h1F0;

		public _Closure$__16-0(_Closure$__16-0 arg0)
		{
			oMu6jVbdhHEH79DDhU.u1hOixwpQ();
			gttro5yuWySr2hbdEM.kAA5ah4jrN0();
			base..ctor();
			int num = 8;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 != 0)
			{
				num = 2;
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
					$VB$Local_i = arg0.$VB$Local_i;
					num = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 != 0)
					{
						num = 4;
					}
					break;
				case 1:
					return;
				case 2:
					if (arg0 == null)
					{
						return;
					}
					num = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba == 0)
					{
						num = 0;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda$__2(kcs_common.clsSYS_TYPE.cSTR_Mode_Info x)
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
						result = x.mode_id == $VB$Local_i;
						num2 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394 == 0)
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

		static _Closure$__16-0()
		{
			oMu6jVbdhHEH79DDhU.n8kD0qL3P();
		}

		internal static bool mGXad1M1cubvoxboM2KA()
		{
			return gRWaX0M180m5KGr0h1F0 == null;
		}

		internal static _Closure$__16-0 DtB8r0M11N0hixNMhNg6()
		{
			return gRWaX0M180m5KGr0h1F0;
		}
	}

	internal static molFunc_File cbr0iXM8Mykdf2yXR6Xb;

	public static bool Project_Open()
	{
		int num = 6;
		bool flag = default;
		string text = default;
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
						if (num2 != 13)
						{
							if (num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, "", false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
						num3 = 3;
						continue;
					case 6:
						break;
					case 2:
						result = false;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
						{
							num3 = 10;
						}
						continue;
					case 5:
						result = Project_Open_Ex(text);
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a == 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 1:
					case 4:
						return result;
					case 3:
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 5;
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
			text = kcs_common.clsFunc.Get_Open_File_Dialog(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC403C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857A9C3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a));
			num = 13;
		}
	}

	public static bool Project_Open_Ex(string File_Name)
	{
		int num = 4;
		bool flag5 = default;
		Helper_File.KCS_File_Object kCS_File_Object = default;
		bool result = default;
		List<string>.Enumerator enumerator = default;
		int num5 = default;
		bool flag2 = default;
		string current = default;
		bool flag3 = default;
		string text = default;
		bool flag4 = default;
		string text2 = default;
		int num8 = default;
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
						if (num2 != 23)
						{
							if (num2 == 1004)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						flag5 = !kCS_File_Object.Load();
						num3 = 16;
						continue;
					case 9:
						result = false;
						num3 = 11;
						continue;
					case 7:
						num3 = 15;
						continue;
					case 15:
						try
						{
							enumerator = kCS_File_Object.xlist.ToList().GetEnumerator();
							int num4 = 4;
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 38)
									{
										if (num5 == 1018)
										{
											goto IL_00d1;
										}
										goto case 3;
									}
									if (flag2)
									{
										num4 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
										{
											num4 = 19;
										}
										continue;
									}
									goto case 28;
								case 16:
									kcs_common.clsSYS_TYPE.Data_Story_byMass.Add(clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>(current));
									num4 = 29;
									continue;
								case 9:
									if (!flag2)
									{
										num4 = 11;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 != 0)
										{
											num4 = 3;
										}
										continue;
									}
									goto case 14;
								case 12:
									if (!flag3)
									{
										num4 = 21;
										continue;
									}
									goto case 0;
								case 11:
								case 15:
									flag2 = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB044CC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
									num4 = 24;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
									{
										num4 = 14;
									}
									continue;
								case 27:
									if (flag2)
									{
										num4 = 18;
										continue;
									}
									goto case 3;
								case 3:
								case 4:
								case 7:
								case 8:
								case 10:
								case 22:
								case 29:
									flag3 = enumerator.MoveNext();
									num4 = 12;
									continue;
								case 6:
									if (flag4)
									{
										num4 = 13;
										continue;
									}
									goto case 5;
								case 14:
									kcs_common.clsSYS_TYPE.SYS_Design_Config = clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.STR_Design_Config>(current);
									num6 = 7;
									goto IL_00cd;
								case 25:
									flag4 = kCS_File_Object.Check_TableName(current);
									num4 = 6;
									continue;
								case 2:
								case 23:
									flag2 = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, kcs_common.clsSYS_TYPE.Data_Mode_Info.Tablename, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
									num6 = 38;
									goto IL_00cd;
								case 19:
									kcs_common.clsSYS_TYPE.Data_Mode_Info.Add(clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Mode_Info>(current));
									num4 = 30;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
									{
										num4 = 22;
									}
									continue;
								case 5:
									text = text2;
									num4 = 17;
									continue;
								case 20:
									molSYS_VAR.SYS_General = Project_General_Info_From_JSON(current);
									num4 = 3;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
									{
										num4 = 9;
									}
									continue;
								case 13:
									text2 = kCS_File_Object.Get_TableName(current);
									num4 = 25;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02 != 0)
									{
										num4 = 8;
									}
									continue;
								case 17:
									flag2 = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A305E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
									num4 = 19;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
									{
										num4 = 9;
									}
									continue;
								case 26:
									if (!flag2)
									{
										num4 = 2;
										continue;
									}
									goto case 16;
								case 18:
									kcs_common.clsSYS_TYPE.Data_Building_Mode.Add(clsFunc_JSON.JSON_Convert_StringToClass<kcs_common.clsSYS_TYPE.cSTR_Building_Mode>(current));
									num4 = 16;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
									{
										num4 = 10;
									}
									continue;
								case 0:
									current = enumerator.Current;
									num4 = 21;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147 != 0)
									{
										num4 = 25;
									}
									continue;
								case 24:
									if (!flag2)
									{
										num4 = 30;
										continue;
									}
									goto case 20;
								case 28:
									flag2 = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, kcs_common.clsSYS_TYPE.Data_Building_Mode.Tablename, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
									num4 = 34;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c == 0)
									{
										num4 = 27;
									}
									continue;
								case 1:
								case 30:
									flag2 = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, kcs_common.clsSYS_TYPE.Data_Story_byMass.Tablename, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
									num4 = 26;
									continue;
								case 21:
									break;
									IL_00d1:
									num4 = num5;
									continue;
									IL_00cd:
									num5 = num6;
									goto IL_00d1;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
							{
								num7 = 4;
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
						goto case 8;
					case 12:
						goto end_IL_0010;
					case 5:
						result = false;
						num3 = 23;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 != 0)
						{
							num3 = 14;
						}
						continue;
					case 6:
						molFunc_CSI.Clear_Data_CSI();
						num3 = 7;
						continue;
					case 10:
						kcs_common.clsSYS_VAR.SYS_File_Project = File_Name;
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b60e4da72d1a4e7c8c828c8a979a382a == 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						flag = !wmYvH5MXdeqm7mHdN1n.a2IMAhKXy5(File_Name, wmYvH5MXdeqm7mHdN1n.DoGMjE3U4B);
						num3 = 3;
						continue;
					case 16:
						if (flag5)
						{
							num3 = 9;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67cb5d0ea6764f43a985cc04a6fbfc1e == 0)
							{
								num3 = 9;
							}
							continue;
						}
						break;
					case 0:
						result = true;
						num3 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
						{
							num3 = 18;
						}
						continue;
					case 3:
						if (flag)
						{
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto end_IL_0010;
					case 1:
					case 2:
					case 11:
					case 14:
						return result;
					case 8:
						molFunc.Pass_Data_to_List();
						num3 = 10;
						continue;
					case 13:
						break;
					}
					text2 = "";
					num3 = 6;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 != 0)
					{
						num3 = 11;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			kCS_File_Object = new Helper_File.KCS_File_Object(File_Name);
			num = 23;
		}
	}

	public static clsSYS_TYPE.STR_GENERAL_INFO Project_General_Info_From_JSON(string xText)
	{
		int num = 7;
		clsSYS_TYPE.STR_GENERAL_INFO sTR_GENERAL_INFO = default;
		Dictionary<string, object> dictionary = default;
		clsSYS_TYPE.STR_GENERAL_INFO result = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						goto case 8;
					case 7:
						sTR_GENERAL_INFO = clsFunc_JSON.JSON_Convert_StringToClass<clsSYS_TYPE.STR_GENERAL_INFO>(xText);
						num3 = 6;
						continue;
					case 6:
						dictionary = clsFunc_JSON.JSON_Convert_StringToClass<Dictionary<string, object>>(xText);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
					case 4:
						return result;
					case 0:
						if (dictionary == null)
						{
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto case 9;
					case 5:
						if (!flag)
						{
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 == 0)
							{
								num3 = 14;
							}
							continue;
						}
						break;
					case 3:
						break;
					case 8:
						result = sTR_GENERAL_INFO;
						num3 = 1;
						continue;
					case 9:
						num4 = ((!dictionary.Keys.Any((_Closure$__.$I2-0 == null) ? (_Closure$__.$I2-0 = [SpecialName] (string fieldName) =>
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
										goto IL_0025;
									case 1:
										result2 = cI0ZbCwkwGagGoDHF7K.a2IMAhKXy5(fieldName, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x206367AF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), StringComparison.OrdinalIgnoreCase, cI0ZbCwkwGagGoDHF7K.kmnw0hDXbk);
										num6 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_412fb95ee2a4497c999dbb37319dd133 != 0)
										{
											num6 = 3;
										}
										continue;
									case 0:
									case 2:
										break;
									}
									goto IL_00ab;
									IL_0025:
									if (num5 == 990)
									{
										break;
									}
									goto IL_00ab;
									IL_00ab:
									return result2;
								}
							}
						}) : _Closure$__.$I2-0)) ? 1 : 0);
						goto IL_01ad;
					case 2:
						{
							num4 = 0;
							goto IL_01ad;
						}
						IL_01ad:
						flag = (byte)num4 != 0;
						num3 = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d != 0)
						{
							num3 = 5;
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
			sTR_GENERAL_INFO.I_Deudantheomatbang = true;
			num = 11;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 == 0)
			{
				num = 16;
			}
		}
	}

	public static bool Project_Save()
	{
		int num = 1;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						if (flag)
						{
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto case 2;
					case 2:
						result = Project_Save_As();
						num3 = 5;
						continue;
					case 1:
						break;
					case 0:
					case 4:
					case 5:
						return result;
					case 3:
						result = Project_Save_Ex(kcs_common.clsSYS_VAR.SYS_File_Project);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6 == 0)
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
			flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(kcs_common.clsSYS_VAR.SYS_File_Project, molSYS_VAR.SYS_PATH_PROJECT_CONFIG, false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) != 0;
			num = 0;
			if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 != 0)
			{
				num = 12;
			}
		}
	}

	public static bool Project_Save_As()
	{
		int num = 3;
		bool result = default;
		bool flag2 = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						goto case 4;
					case 12:
						result = false;
						num3 = 14;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 == 0)
						{
							num3 = 13;
						}
						continue;
					case 9:
						flag2 = !Project_Save_Ex(text);
						num3 = 8;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e306c584a5494ba5a54ede7ceadbc1c8 != 0)
						{
							num3 = 12;
						}
						continue;
					case 4:
						result = true;
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						text = kcs_common.clsFunc.Get_Save_File_Dialog(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF7EA6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D28C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394));
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063 == 0)
						{
							num3 = 13;
						}
						continue;
					case 8:
						if (!flag2)
						{
							num = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d != 0)
							{
								num = 20;
							}
							break;
						}
						goto case 10;
					case 1:
						kcs_common.clsSYS_TYPE.SYS_Design_Config.Save();
						num = 6;
						break;
					case 10:
						result = false;
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_bb3caa27be0b4e91a58cc9d67f6ce8d7 != 0)
						{
							num3 = 13;
						}
						continue;
					case 2:
						flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, "", false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
						num3 = 11;
						continue;
					case 6:
						kcs_common.clsSYS_VAR.SYS_File_Project = text;
						num3 = 9;
						continue;
					case 11:
						if (flag)
						{
							num3 = 12;
							continue;
						}
						goto case 1;
					case 0:
					case 5:
					case 7:
					case 13:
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

	public static bool Project_Save_Ex(string File_Name)
	{
		int num = 10;
		Helper_File.KCS_File_Object kCS_File_Object = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info>.Enumerator enumerator3 = default;
		int num18 = default;
		bool flag4 = default;
		string xText3 = default;
		kcs_common.clsSYS_TYPE.cSTR_Mode_Info current3 = default;
		int num20 = default;
		bool flag2 = default;
		bool result = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator2 = default;
		int num14 = default;
		string xText2 = default;
		kcs_common.clsSYS_TYPE.cSTR_Story_byMass current2 = default;
		bool flag3 = default;
		int num16 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Building_Mode>.Enumerator enumerator = default;
		int num10 = default;
		kcs_common.clsSYS_TYPE.cSTR_Building_Mode current = default;
		string xText = default;
		bool flag = default;
		int num12 = default;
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
						if (num2 != 26)
						{
							if (num2 == 1007)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						num = 14;
						break;
					case 15:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_JSON(kcs_common.clsSYS_TYPE.SYS_Design_Config));
						num = 6;
						break;
					case 14:
						try
						{
							enumerator3 = kcs_common.clsSYS_TYPE.Data_Mode_Info.ToList().GetEnumerator();
							int num17 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 != 0)
							{
								num17 = 1;
							}
							while (true)
							{
								switch (num17)
								{
								default:
									if (num18 != 13)
									{
										if (num18 == 993)
										{
											goto IL_00ea;
										}
										goto case 1;
									}
									goto end_IL_00ee;
								case 5:
									if (flag4)
									{
										break;
									}
									num18 = 13;
									goto IL_00ea;
								case 4:
									kCS_File_Object.Add_Row(xText3);
									num17 = 2;
									continue;
								case 1:
								case 2:
									flag4 = enumerator3.MoveNext();
									num17 = 5;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 == 0)
									{
										num17 = 12;
									}
									continue;
								case 3:
									xText3 = clsFunc_JSON.JSON_Convert_Class_to_JSON(current3);
									num17 = 4;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d == 0)
									{
										num17 = 10;
									}
									continue;
								case 0:
									break;
									IL_00ea:
									num17 = num18;
									continue;
								}
								current3 = enumerator3.Current;
								num17 = 3;
								continue;
								end_IL_00ee:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							int num19 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55668c2deeea46a4b83d17b48b2b82e0 == 0)
							{
								num19 = 1;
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
						goto case 16;
					case 10:
						flag2 = wmYvH5MXdeqm7mHdN1n.a2IMAhKXy5(File_Name, wmYvH5MXdeqm7mHdN1n.DoGMjE3U4B);
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
						{
							num3 = 21;
						}
						continue;
					case 16:
						kCS_File_Object.Add_TableName(kcs_common.clsSYS_TYPE.Data_Building_Mode.Tablename);
						num3 = 13;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						kCS_File_Object.Add_TableName(kcs_common.clsSYS_TYPE.Data_Mode_Info.Tablename);
						num = 26;
						break;
					case 11:
						result = true;
						num3 = 3;
						continue;
					case 9:
						if (flag2)
						{
							num3 = 17;
							continue;
						}
						goto case 2;
					case 13:
						try
						{
							enumerator2 = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
							int num13 = 7;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
							{
								num13 = 1;
							}
							while (true)
							{
								switch (num13)
								{
								default:
									if (num14 != 13)
									{
										if (num14 == 993)
										{
											goto IL_0319;
										}
										goto case 4;
									}
									goto end_IL_031d;
								case 2:
									xText2 = clsFunc_JSON.JSON_Convert_Class_to_JSON(current2);
									num13 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_14fffb796ed445d891da1d47b6e54eff != 0)
									{
										num13 = 8;
									}
									break;
								case 4:
									current2 = enumerator2.Current;
									num13 = 2;
									break;
								case 0:
									kCS_File_Object.Add_Row(xText2);
									num13 = 3;
									break;
								case 1:
								case 3:
									flag3 = enumerator2.MoveNext();
									num13 = 5;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865 == 0)
									{
										num13 = 2;
									}
									break;
								case 5:
									{
										if (!flag3)
										{
											num14 = 13;
											goto IL_0319;
										}
										goto case 4;
									}
									IL_0319:
									num13 = num14;
									break;
								}
								continue;
								end_IL_031d:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							int num15 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 != 0)
							{
								num15 = 1;
							}
							while (true)
							{
								switch (num15)
								{
								default:
									if (num16 == 988)
									{
										num15 = num16;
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
					case 6:
						kCS_File_Object.Add_TableName(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x356086BC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8));
						num3 = 7;
						continue;
					case 7:
						kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_JSON(molSYS_VAR.SYS_General));
						num3 = 23;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 == 0)
						{
							num3 = 5;
						}
						continue;
					case 18:
						kCS_File_Object.Save();
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
					case 3:
						return result;
					case 12:
						try
						{
							enumerator = kcs_common.clsSYS_TYPE.Data_Building_Mode.ToList().GetEnumerator();
							int num8 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 != 0)
							{
								num8 = 12;
							}
							while (true)
							{
								int num9;
								switch (num8)
								{
								default:
									if (num10 != 13)
									{
										if (num10 == 993)
										{
											goto IL_053f;
										}
										goto case 2;
									}
									goto end_IL_0543;
								case 3:
									current = enumerator.Current;
									num8 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
									{
										num8 = 4;
									}
									break;
								case 0:
									xText = clsFunc_JSON.JSON_Convert_Class_to_JSON(current);
									num8 = 5;
									break;
								case 5:
									kCS_File_Object.Add_Row(xText);
									num9 = 4;
									goto IL_053b;
								case 2:
									if (!flag)
									{
										num9 = 13;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d3355a915c364373bd13d10898bc1442 != 0)
										{
											num9 = 7;
										}
										goto IL_053b;
									}
									goto case 3;
								case 1:
								case 4:
									{
										flag = enumerator.MoveNext();
										num8 = 2;
										break;
									}
									IL_053b:
									num10 = num9;
									goto IL_053f;
									IL_053f:
									num8 = num10;
									break;
								}
								continue;
								end_IL_0543:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num11 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a3d4f0fea2d7489187312f773a1e509c != 0)
							{
								num11 = 2;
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
						goto case 18;
					case 19:
						num = 13;
						break;
					case 5:
						kCS_File_Object.Add_TableName(kcs_common.clsSYS_TYPE.Data_Story_byMass.Tablename);
						num3 = 14;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 != 0)
						{
							num3 = 19;
						}
						continue;
					case 8:
						kCS_File_Object.Add_TableName(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A305E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f));
						num = 15;
						break;
					case 2:
						kCS_File_Object = new Helper_File.KCS_File_Object(File_Name);
						num = 8;
						break;
					case 17:
						try
						{
							v71HhCM2mibrbSSh7PU.a2IMAhKXy5(File_Name, v71HhCM2mibrbSSh7PU.SOOMdMiWIA);
							int num4 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 == 0)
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
						catch (Exception ex)
						{
							ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
							Exception ex2 = ex;
							int num6 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
							{
								num6 = 1;
							}
							while (true)
							{
								switch (num6)
								{
								case 0:
									break;
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									goto case 2;
								case 2:
									aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
									num6 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387 == 0)
									{
										num6 = 4;
									}
									continue;
								case 1:
									result = false;
									num6 = 2;
									continue;
								}
								break;
							}
							goto case 0;
						}
						goto case 2;
					case 1:
						num3 = 12;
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

	public static ExportResult Export_to_File()
	{
		int num = 3;
		int num6 = default;
		ExportResult result = default;
		bool flag2 = default;
		string select_Path = default;
		bool flag = default;
		int num8 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				default:
					goto IL_002d;
				case 2:
					try
					{
						clsSYS_TYPE.ENUM_PHUONGPHAPTINH k_Method_ID = molSYS_VAR.SYS_General.K_Method_ID;
						int num3 = 18;
						while (true)
						{
							int num4;
							switch (num3)
							{
							default:
								if (num6 != 26)
								{
									if (num6 == 1006)
									{
										goto IL_0067;
									}
									goto IL_025b;
								}
								result = ExportResult.Success;
								num3 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
								{
									num3 = 1;
								}
								continue;
							case 10:
								if (flag2)
								{
									num3 = 8;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
									{
										num3 = 8;
									}
									continue;
								}
								goto case 11;
							case 14:
								goto end_IL_006b;
							case 15:
								select_Path = kcs_common.clsFunc.Get_Select_Path();
								num3 = 5;
								continue;
							case 8:
								result = ExportResult.Cancel;
								num3 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7 != 0)
								{
									num3 = 14;
								}
								continue;
							case 1:
								goto end_IL_006b;
							case 12:
								if (flag)
								{
									int num5 = 26;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 != 0)
									{
										num5 = 26;
									}
									num6 = num5;
									goto IL_0067;
								}
								goto case 0;
							case 16:
								goto end_IL_006b;
							case 0:
								result = ExportResult.Failed;
								num3 = 16;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 == 0)
								{
									num3 = 16;
								}
								continue;
							case 5:
								if (select_Path == null)
								{
									num3 = 9;
									continue;
								}
								goto case 3;
							case 17:
								goto end_IL_006b;
							case 3:
								num4 = ((vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(select_Path, "", false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0) ? 1 : 0);
								break;
							case 13:
								goto IL_0249;
							case 4:
								goto IL_025b;
							case 11:
								flag = (Export_01_Gia_Tri_Pho_TXT(select_Path) == ExportResult.Success) & (Export_01_Gia_Tri_Pho(select_Path) == ExportResult.Success);
								num3 = 23;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 == 0)
								{
									num3 = 12;
								}
								continue;
							case 18:
								switch (k_Method_ID)
								{
								case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.GIA_TRI_PHO:
									break;
								case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.PHAN_TICH_PHO_PHAN_UNG:
									goto IL_0249;
								case clsSYS_TYPE.ENUM_PHUONGPHAPTINH.TINH_LUC_NGANG_TUONG_DUONG:
									goto IL_025b;
								default:
									goto IL_02d8;
								}
								goto case 15;
							case 6:
								goto end_IL_006b;
							case 9:
								num4 = 1;
								break;
							case 2:
							case 7:
								goto IL_03e5;
								IL_02d8:
								num3 = 2;
								continue;
								IL_0249:
								result = Export_03_Phan_Tich_Pho();
								num3 = 6;
								continue;
								IL_0067:
								num3 = num6;
								continue;
								IL_025b:
								result = Export_02_Tinh_Luc_Ngang();
								num3 = 17;
								continue;
							}
							flag2 = (byte)num4 != 0;
							num3 = 10;
							continue;
							end_IL_006b:
							break;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num7 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_4021cc0e7f5d4d6dac5a6743da9c132d == 0)
						{
							num7 = 1;
						}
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
								goto case 1;
							case 1:
								result = ExportResult.Failed;
								num7 = 2;
								continue;
							case 2:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num7 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f != 0)
								{
									num7 = 7;
								}
								continue;
							case 0:
								break;
							}
							break;
						}
					}
					goto case 1;
				case 0:
					goto IL_03e5;
				case 1:
				case 4:
					return result;
				case 3:
					break;
					IL_03e5:
					result = ExportResult.Success;
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc == 0)
					{
						num2 = 3;
					}
					continue;
				}
				goto IL_040b;
				IL_002d:
				if (num == 992)
				{
					break;
				}
				goto IL_040b;
				IL_040b:
				num2 = 2;
				if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	private static ExportResult Export_01_Gia_Tri_Pho_TXT(string dpath)
	{
		int num = 3;
		ExportResult result = default;
		int num10 = default;
		int num7 = default;
		StreamWriter streamWriter = default;
		string text = default;
		string text2 = default;
		int num9 = default;
		int num12 = default;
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
				case 0:
					result = ExportResult.Success;
					num2 = 4;
					break;
				case 2:
					try
					{
						string path = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(dpath, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866B993 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						int num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5bbeb146c5f64295a6992e07dad8c234 != 0)
						{
							num3 = 0;
						}
						while (true)
						{
							switch (num3)
							{
							default:
								if (num10 == 990)
								{
									num3 = num10;
									continue;
								}
								break;
							case 1:
								try
								{
									int num4 = 0;
									int num5 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
									{
										num5 = 9;
									}
									while (true)
									{
										int num6;
										switch (num5)
										{
										default:
											if (num7 != 12)
											{
												if (num7 == 992)
												{
													goto IL_0104;
												}
												goto case 0;
											}
											gEu3JaMQuDj4g5G6hH0.a2IMAhKXy5(streamWriter, Niq57rMycE4JFdwxcJa.a2IMAhKXy5(text, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50AC8770 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d), text2, Niq57rMycE4JFdwxcJa.LEeM75EXwO), gEu3JaMQuDj4g5G6hH0.lteMzmqkNu);
											num5 = 2;
											continue;
										case 0:
											text = molFunc.TEXT_Quote_Num((double)num4 / 10.0);
											num5 = 4;
											continue;
										case 2:
											num4 = checked(num4 + 1);
											num5 = 4;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_94137e5579974d488acf7d4fa8aa92f0 == 0)
											{
												num5 = 1;
											}
											continue;
										case 4:
											text2 = molFunc.TEXT_Quote_Num(Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molSYS_VAR.List_Gia_Tri_Pho[num4], 4, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc), Pf9rIcMBbvHGPriA89K.yJLMTNDbFC));
											num6 = 4;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 != 0)
											{
												num6 = 12;
											}
											goto IL_0100;
										case 1:
											if (num4 > 100)
											{
												num6 = 3;
												goto IL_0100;
											}
											goto case 0;
										case 3:
											break;
											IL_0104:
											num5 = num7;
											continue;
											IL_0100:
											num7 = num6;
											goto IL_0104;
										}
										break;
									}
								}
								finally
								{
									int num8;
									if (streamWriter == null)
									{
										num8 = 2;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
										{
											num8 = 1;
										}
										goto IL_025d;
									}
									goto IL_0281;
									IL_025d:
									while (true)
									{
										switch (num8)
										{
										default:
											if (num9 == 990)
											{
												goto IL_0259;
											}
											goto end_IL_025d;
										case 2:
											break;
										case 1:
											goto end_IL_025d;
										case 0:
											goto end_IL_025d;
										}
										goto IL_0281;
										IL_0259:
										num8 = num9;
										continue;
										end_IL_025d:
										break;
									}
									goto end_IL_0224;
									IL_0281:
									bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(streamWriter, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
									num8 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 != 0)
									{
										num8 = 5;
									}
									goto IL_025d;
									end_IL_0224:;
								}
								goto end_IL_00af;
							case 0:
								break;
							case 2:
								goto end_IL_00af;
							}
							streamWriter = new StreamWriter(path);
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 == 0)
							{
								num3 = 1;
							}
							continue;
							end_IL_00af:
							break;
						}
					}
					catch (Exception ex)
					{
						ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
						Exception ex2 = ex;
						int num11 = 1;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
						{
							num11 = 0;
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
								goto case 0;
							case 0:
								result = ExportResult.Failed;
								num11 = 1;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_37c1431ac69645beb68b4ce9f64b92a5 != 0)
								{
									num11 = 5;
								}
								continue;
							case 1:
								aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
								num11 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
								{
									num11 = 7;
								}
								continue;
							case 2:
								break;
							}
							break;
						}
						goto case 1;
					}
					goto case 0;
				case 1:
				case 4:
					return result;
				case 3:
					num2 = 2;
					break;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private static ExportResult Export_01_Gia_Tri_Pho(string dpath)
	{
		int num = 6;
		ExportResult result = default;
		string text = default;
		string sYS_File_GIA_TRI_PHO = default;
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
							result = ExportResult.Success;
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto IL_0043;
					case 1:
					case 2:
						return result;
					case 0:
						goto end_IL_0010;
					case 5:
						text = XCx3NZM3KfruNCufhWY.a2IMAhKXy5(dpath, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C98208C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), XCx3NZM3KfruNCufhWY.WN8MHSm39V);
						num3 = 4;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 == 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
						kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x647C8C62 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35));
						num3 = 9;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041 != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						try
						{
							EqlExcelWorkbook.Export(sYS_File_GIA_TRI_PHO, text, Export_01_Gia_Tri_Pho_Ex);
							int num4 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc != 0)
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
						catch (Exception ex)
						{
							ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
							Exception ex2 = ex;
							int num6 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 != 0)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								case 1:
									break;
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									break;
								case 2:
									aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
									num6 = 1;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
									{
										num6 = 0;
									}
									continue;
								case 0:
									result = ExportResult.Failed;
									num6 = 5;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
									{
										num6 = 2;
									}
									continue;
								}
								break;
							}
							goto case 1;
						}
						goto case 3;
					case 6:
						break;
					}
					goto IL_0241;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_0241;
					IL_0241:
					sYS_File_GIA_TRI_PHO = molSYS_VAR.SYS_File_GIA_TRI_PHO;
					num3 = 5;
				}
				continue;
				end_IL_0010:
				break;
			}
			Helper_Func.Show_File_in_Explore(text);
			num = 13;
		}
	}

	private static void Export_01_Gia_Tri_Pho_Ex(EqlExcelWorkbook excel_object)
	{
		int num = 32;
		checked
		{
			int num4 = default;
			molFile_QC02.ENUM_LOAIPHO eNUM_LOAIPHO = default;
			int num6 = default;
			int num5 = default;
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
							if (num2 != 60)
							{
								if (num2 == 1041)
								{
									goto end_IL_0014;
								}
								goto case 10;
							}
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560859C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), num4 + 41 - 21, molSYS_VAR.List_Gia_Tri_Pho[100]);
							num3 = 44;
							continue;
						case 38:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C78F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), num4, molSYS_VAR.SYS_General.Return_Ag());
							num = 16;
							break;
						case 1:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0EDB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5));
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e == 0)
							{
								num3 = 26;
							}
							continue;
						case 27:
						case 34:
							if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_2)
							{
								num3 = 23;
								continue;
							}
							goto case 22;
						case 44:
							return;
						case 10:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866BB99 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4));
							num3 = 46;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239 != 0)
							{
								num3 = 5;
							}
							continue;
						case 41:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866BAC1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), num4, molFile_QC02.Return_QuanHuyen_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.QuanHuyen_ID));
							num3 = 30;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
							{
								num3 = 59;
							}
							continue;
						case 30:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B95ABE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572));
							num = 19;
							break;
						case 24:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC509DD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846), num4 + num6 - 21, molSYS_VAR.List_Gia_Tri_Pho[num6]);
							num3 = 49;
							continue;
						case 48:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC508F1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846));
							num3 = 27;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
							{
								num3 = 38;
							}
							continue;
						case 22:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B95A94 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572), num4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D198 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394));
							num3 = 46;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
							{
								num3 = 1;
							}
							continue;
						case 15:
						case 23:
						case 39:
						case 46:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37CC0A4F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81));
							num3 = 50;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02 != 0)
							{
								num3 = 18;
							}
							continue;
						case 53:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA897EE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b), num4, kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(molSYS_VAR.SYS_General.F_DacDiemKetCau_ID));
							num3 = 43;
							continue;
						case 25:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A325E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), num4, molSYS_VAR.SYS_DATA_PARAMETER_S);
							num3 = 10;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a103df5f23084bee91990aeb0194f533 != 0)
							{
								num3 = 51;
							}
							continue;
						case 19:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C982316 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), num4, kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(molSYS_VAR.SYS_General.C_LoaiNenDat_ID));
							num3 = 17;
							continue;
						case 9:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E673C4F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb));
							num3 = 2;
							continue;
						case 12:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B42197 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865), num4, clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(molSYS_VAR.SYS_General.E_CapDeo_ID));
							num3 = 35;
							continue;
						case 40:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2F7E2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e), num4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC5962 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111));
							num3 = 59;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 != 0)
							{
								num3 = 39;
							}
							continue;
						case 21:
							if (num5 > 20)
							{
								num3 = 52;
								continue;
							}
							goto case 28;
						case 29:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560843C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8));
							num3 = 7;
							continue;
						case 35:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC4358 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5));
							num3 = 53;
							continue;
						case 13:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2F78D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7));
							num3 = 12;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 != 0)
							{
								num3 = 5;
							}
							continue;
						case 26:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x35608484 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8));
							num3 = 14;
							continue;
						case 47:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2361AF47 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8));
							num3 = 8;
							continue;
						case 7:
							num5 = 0;
							num3 = 28;
							continue;
						case 33:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC4364 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc));
							num = 4;
							break;
						case 50:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C47E9B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272));
							num3 = 34;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 == 0)
							{
								num3 = 6;
							}
							continue;
						case 5:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB046EE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), num4, molSYS_VAR.SYS_DATA_PARAMETER_TB);
							num3 = 31;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
							{
								num3 = 9;
							}
							continue;
						case 52:
							num6 = 21;
							num3 = 24;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 == 0)
							{
								num3 = 3;
							}
							continue;
						case 17:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1857AB09 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_542d3ac68f3d4952ba7ad9a9b017747a));
							num = 3;
							break;
						case 49:
							num6++;
							num3 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e516bbfb2f25495cb6d36a86f09c66f7 == 0)
							{
								num3 = 51;
							}
							continue;
						case 42:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB6942 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc), num4, molFile_QC02.Return_TinhThanh_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID));
							num3 = 45;
							continue;
						case 8:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560849E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), num4, molSYS_VAR.SYS_General.Return_AgRo());
							num3 = 26;
							continue;
						case 31:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0C53 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5));
							num3 = 59;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec == 0)
							{
								num3 = 42;
							}
							continue;
						case 51:
							if (num6 > 40)
							{
								num = 60;
								break;
							}
							goto case 24;
						case 11:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C47EF9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272), num4, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59BE9B9D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f), clsSYS_TYPE.Return_GAMMA_Text_by_ID(molSYS_VAR.SYS_General.D_Gamma_ID), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 13;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_afea9faff258423984c03390ec9c5b83 != 0)
							{
								num3 = 46;
							}
							continue;
						case 6:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x62C4A403 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910), num4, molSYS_VAR.SYS_General.G_Kw);
							num3 = 37;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 == 0)
							{
								num3 = 47;
							}
							continue;
						case 0:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x321AD41 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556), num4, molSYS_VAR.SYS_DATA_PARAMETER_TD);
							num3 = 33;
							continue;
						case 14:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C2FB8AD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a), num4, molSYS_VAR.SYS_General.Return_AgR());
							num3 = 48;
							continue;
						case 37:
							num5++;
							num3 = 21;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b != 0)
							{
								num3 = 38;
							}
							continue;
						case 20:
							if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_1)
							{
								num3 = 27;
								continue;
							}
							goto case 40;
						case 2:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F957847 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), num4, molSYS_VAR.SYS_DATA_PARAMETER_TC);
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb == 0)
							{
								num3 = 16;
							}
							continue;
						case 32:
							excel_object.Get_Key_List(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x35608658 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x543629AC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73));
							num3 = 31;
							continue;
						case 36:
							Export_Tinh_Deu_Dan(num4, excel_object);
							num3 = 50;
							continue;
						case 3:
							eNUM_LOAIPHO = molFile_QC02.Return_LoaiPho_by_TinhThanh_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID);
							num3 = 20;
							continue;
						case 16:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B95BA6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572));
							num3 = 25;
							continue;
						case 45:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1A28D424 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f));
							num3 = 41;
							continue;
						case 18:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x76394B2D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), num4, molSYS_VAR.SYS_General.Gamma());
							num = 11;
							break;
						case 4:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C78F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), num4, molSYS_VAR.SYS_General.He_So_Ung_Xu());
							num3 = 29;
							continue;
						case 43:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3E6BA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387));
							num3 = 36;
							continue;
						case 28:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50AC8540 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d), num4 + num5, molSYS_VAR.List_Gia_Tri_Pho[num5]);
							num3 = 37;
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
	}

	private static ExportResult Export_02_Tinh_Luc_Ngang()
	{
		int num = 10;
		string sYS_File_TINH_LUC_NGANG = default;
		string text = default;
		int num5 = default;
		int num7 = default;
		ExportResult result = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						sYS_File_TINH_LUC_NGANG = molSYS_VAR.SYS_File_TINH_LUC_NGANG;
						num3 = 12;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5471f14101f5445fbfa95043d395d85c == 0)
						{
							num3 = 0;
						}
						continue;
					case 9:
						Helper_Func.Show_File_in_Explore(text);
						num3 = 12;
						continue;
					case 6:
						try
						{
							EqlExcelWorkbook.Export(sYS_File_TINH_LUC_NGANG, text, Export_02_Tinh_Luc_Ngang_Ex);
							int num4 = 0;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f == 0)
							{
								num4 = 2;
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
						catch (Exception ex)
						{
							ahfdJnMCMFSCiJKSA5o.a2IMAhKXy5(ex, ahfdJnMCMFSCiJKSA5o.K2mMaKMaDG);
							Exception ex2 = ex;
							int num6 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									break;
								case 2:
									aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
									num6 = 2;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8ee95593b2424788b47a9f3cd62deb3f == 0)
									{
										num6 = 1;
									}
									continue;
								case 0:
									break;
								case 1:
									goto end_IL_012c;
								}
								result = ExportResult.Failed;
								num6 = 7;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 == 0)
								{
									num6 = 2;
								}
								continue;
								end_IL_012c:
								break;
							}
							goto case 2;
						}
						goto case 8;
					case 0:
						text = kcs_common.clsFunc.Get_Save_File_Dialog(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA89624 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C47FA9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB68AA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc));
						num3 = 16;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						result = ExportResult.Cancel;
						num3 = 2;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
						{
							num3 = 18;
						}
						continue;
					case 1:
						flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, "", false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
						num3 = 3;
						continue;
					case 8:
						kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4385CF4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d));
						num = 9;
						break;
					case 12:
						result = ExportResult.Success;
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_75825a1123d44ff9880a1c310c7332c0 != 0)
						{
							num3 = 20;
						}
						continue;
					case 2:
					case 5:
					case 7:
						return result;
					case 10:
						text = "";
						num = 20;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c == 0)
						{
							num = 18;
						}
						break;
					case 11:
					case 13:
						num3 = 6;
						continue;
					case 3:
						if (!flag)
						{
							num3 = 13;
							continue;
						}
						goto case 4;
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

	private static void Export_02_Tinh_Luc_Ngang_Ex(EqlExcelWorkbook excel_object)
	{
		int num = 20;
		checked
		{
			int num4 = default;
			double num17 = default;
			double num11 = default;
			molFile_QC02.ENUM_LOAIPHO eNUM_LOAIPHO = default;
			int firstRow = default;
			int lastRow = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator = default;
			int num8 = default;
			bool flag = default;
			int num6 = default;
			kcs_common.clsSYS_TYPE.cSTR_Story_byMass current = default;
			int num10 = default;
			IEnumerator<kcs_common.clsSYS_TYPE.cSTR_Story_byMass> enumerator3 = default;
			IEnumerable<kcs_common.clsSYS_TYPE.cSTR_Story_byMass> enumerable = default;
			int num21 = default;
			decimal u2 = default;
			_Closure$__11-1 obj2 = default;
			bool flag3 = default;
			int num23 = default;
			double num16 = default;
			double num18 = default;
			int lastRow2 = default;
			kcs_common.clsSYS_TYPE.cSTR_Mode_Info cSTR_Mode_Info2 = default;
			int firstRow2 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator2 = default;
			int num13 = default;
			_Closure$__11-0 obj = default;
			decimal u = default;
			bool flag2 = default;
			int num15 = default;
			kcs_common.clsSYS_TYPE.cSTR_Mode_Info cSTR_Mode_Info = default;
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
							if (num2 != 89)
							{
								if (num2 == 1070)
								{
									goto end_IL_0014;
								}
								goto case 45;
							}
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B42701 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865), 1, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B426AF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865));
							num3 = 52;
							continue;
						case 33:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x48AD43AB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314));
							num = 58;
							break;
						case 42:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB2F53 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3));
							num3 = 44;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76 == 0)
							{
								num3 = 59;
							}
							continue;
						case 38:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1A28D50E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f));
							num3 = 63;
							continue;
						case 71:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866BBC3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), num4, molSYS_VAR.SYS_General.Return_AgR());
							num = 38;
							break;
						case 25:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54339013 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951));
							num3 = 11;
							continue;
						case 12:
							num17 = molFunc_TinhToan.Return_Tinh_Toan_Pho_Thiet_Ke(num11);
							num3 = 70;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 == 0)
							{
								num3 = 3;
							}
							continue;
						case 19:
							excel_object.Get_Key_List(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC413A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC4032 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5));
							num3 = 78;
							continue;
						case 4:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B42197 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865), num4, molFile_QC02.Return_TinhThanh_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID));
							num3 = 55;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae != 0)
							{
								num3 = 88;
							}
							continue;
						case 64:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x78B427CD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6cfd6be1ac264d5983517ff5154e5865));
							num3 = 67;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_33c333503f094b9294e15880938ece83 != 0)
							{
								num3 = 84;
							}
							continue;
						case 21:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F95785D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02));
							num3 = 71;
							continue;
						case 47:
							num3 = 78;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910 != 0)
							{
								num3 = 61;
							}
							continue;
						case 82:
							return;
						case 5:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x647C8F78 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35));
							num = 77;
							break;
						case 31:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5CC50937 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846));
							num3 = 34;
							continue;
						case 56:
							excel_object.Set_Current_WorkSheet(2);
							num3 = 46;
							continue;
						case 41:
							if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_1)
							{
								num3 = 7;
								continue;
							}
							goto case 35;
						case 20:
							excel_object.Set_Current_WorkSheet(1);
							num3 = 19;
							continue;
						case 8:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096869 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285), num4, molSYS_VAR.SYS_General.He_So_Ung_Xu());
							num = 25;
							break;
						case 48:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB047D2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b));
							num3 = 66;
							continue;
						case 76:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB6840 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc), num4, molSYS_VAR.SYS_DATA_PARAMETER_TB);
							num3 = 43;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 == 0)
							{
								num3 = 59;
							}
							continue;
						case 37:
							excel_object.Hide_Range(firstRow, lastRow);
							num3 = 81;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3 != 0)
							{
								num3 = 56;
							}
							continue;
						case 61:
							try
							{
								enumerator = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
								int num5 = 7;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
								{
									num5 = 9;
								}
								while (true)
								{
									int num7;
									switch (num5)
									{
									case 5:
										return;
									default:
										if (num8 != 15)
										{
											if (num8 == 995)
											{
												goto IL_062b;
											}
										}
										else if (!flag)
										{
											num7 = 5;
											goto IL_0627;
										}
										goto case 1;
									case 0:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2F656 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e), num6 + 1, QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molKCS_Ext_Convert.KCS_mm_to_m(current.YCM), 3, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc));
										num5 = 3;
										break;
									case 1:
										current = enumerator.Current;
										num5 = 6;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
										{
											num5 = 13;
										}
										break;
									case 2:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F957FD3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), num6 + 1, QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molKCS_Ext_Convert.KCS_mm_to_m(current.XCM), 3, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc));
										num5 = 13;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162 != 0)
										{
											num5 = 0;
										}
										break;
									case 3:
										num6++;
										num5 = 4;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 == 0)
										{
											num5 = 14;
										}
										break;
									case 4:
									case 7:
										flag = enumerator.MoveNext();
										num7 = 15;
										goto IL_0627;
									case 6:
										{
											excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406C12C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), num6 + 1, hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(current.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9));
											num5 = 2;
											break;
										}
										IL_062b:
										num5 = num8;
										break;
										IL_0627:
										num8 = num7;
										goto IL_062b;
									}
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num9 = 2;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b37988ddd25348448561dc633c641c52 == 0)
								{
									num9 = 0;
								}
								while (true)
								{
									switch (num9)
									{
									default:
										if (num10 == 988)
										{
											num9 = num10;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
						case 45:
							num6 = 0;
							num3 = 3;
							continue;
						case 2:
						case 14:
						case 53:
						case 80:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0FCB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5));
							num3 = 62;
							continue;
						case 49:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA5EE9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147));
							num3 = 27;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 != 0)
							{
								num3 = 49;
							}
							continue;
						case 70:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F957FE9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02));
							num3 = 43;
							continue;
						case 22:
							try
							{
								enumerator3 = enumerable.GetEnumerator();
								int num19 = 3;
								while (true)
								{
									switch (num19)
									{
									default:
										if (num21 != 18)
										{
											if (num21 != 998)
											{
												break;
											}
											goto IL_0937;
										}
										u2 = kcs_common.clsSYS_TYPE.Data_Building_Mode.Where(obj2._Lambda$__4).First().u;
										num19 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f == 0)
										{
											num19 = 3;
										}
										continue;
									case 8:
										num6++;
										num19 = 11;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 != 0)
										{
											num19 = 7;
										}
										continue;
									case 6:
										obj2 = new _Closure$__11-1(obj2);
										num19 = 4;
										continue;
									case 2:
									{
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27216A48 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), num4 + num6, obj2.$VB$Local_xStory.Mass);
										int num20 = 18;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 != 0)
										{
											num20 = 2;
										}
										num21 = num20;
										goto IL_0937;
									}
									case 1:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C78F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), num4 + num6, u2);
										num19 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
										{
											num19 = 0;
										}
										continue;
									case 10:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA5E57 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147), num4 + num6, obj2.$VB$Local_xStory.label);
										num19 = 2;
										continue;
									case 9:
										if (!flag3)
										{
											num19 = 5;
											continue;
										}
										goto case 6;
									case 3:
									case 7:
										flag3 = zYM1mhwwowlkWMwtJyb.a2IMAhKXy5(enumerator3, zYM1mhwwowlkWMwtJyb.jqKw5smkOV);
										num19 = 9;
										continue;
									case 4:
										obj2.$VB$Local_xStory = enumerator3.Current;
										num19 = 10;
										continue;
									case 0:
										break;
									case 5:
										goto end_IL_093b;
										IL_0937:
										num19 = num21;
										continue;
									}
									excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6FB3E6F6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_923d79ee7015433cb891f259df2e6387), num4 + num6, molSYS_VAR.List_Load_Y[1, obj2.$VB$Local_xStory.id]);
									num19 = 8;
									continue;
									end_IL_093b:
									break;
								}
							}
							finally
							{
								if (enumerator3 != null)
								{
									int num22 = 0;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4 == 0)
									{
										num22 = 7;
									}
									while (true)
									{
										switch (num22)
										{
										default:
											if (num23 == 989)
											{
												num22 = num23;
												continue;
											}
											break;
										case 0:
											break;
										case 1:
											goto end_IL_0bca;
										}
										bMGivKwoMtiCo7Sxhhv.a2IMAhKXy5(enumerator3, bMGivKwoMtiCo7Sxhhv.FpewMLvYT4);
										num22 = 5;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e516bbfb2f25495cb6d36a86f09c66f7 == 0)
										{
											num22 = 1;
										}
										continue;
										end_IL_0bca:
										break;
									}
								}
							}
							goto case 73;
						case 54:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x270779C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4), num4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458E73A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e));
							num3 = 2;
							continue;
						case 40:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C47965 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272), 1, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC45D4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc));
							num = 89;
							break;
						case 1:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406C73A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), num4, molSYS_VAR.SYS_DATA_PARAMETER_TC);
							num3 = 50;
							continue;
						case 11:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2F623 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7), num4, molSYS_VAR.SYS_DATA_LAMDA_X);
							num3 = 68;
							continue;
						case 66:
							eNUM_LOAIPHO = molFile_QC02.Return_LoaiPho_by_TinhThanh_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID);
							num3 = 34;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_21bed68c0002435fb65b58aacd1f19d5 == 0)
							{
								num3 = 41;
							}
							continue;
						case 74:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x20630F27 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398), num4, molSYS_VAR.SYS_DATA_PARAMETER_TD);
							num3 = 85;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 == 0)
							{
								num3 = 57;
							}
							continue;
						case 35:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4DAA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), num4, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x48AD45DB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_02a69bbd1a4e4f0eaaa18150c7535314));
							num3 = 80;
							continue;
						case 32:
							num16 = molFunc_TinhToan.Return_Tinh_Toan_Pho_Thiet_Ke(num18);
							num3 = 49;
							continue;
						case 78:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096A97 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285));
							num3 = 4;
							continue;
						case 67:
							lastRow2 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A4061 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8));
							num = 60;
							break;
						case 52:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC5892 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111), 1, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37CC0D61 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81));
							num3 = 47;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1742c1afb37b430aa0b0be238f8c0c66 != 0)
							{
								num3 = 43;
							}
							continue;
						case 18:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x202D15A1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_654cdb41185e4b38b04079f7e9ca8239));
							num3 = 40;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
							{
								num3 = 0;
							}
							continue;
						case 17:
							num18 = Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(cSTR_Mode_Info2.period, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
							num3 = 32;
							continue;
						case 72:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B5FF9 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74));
							num3 = 67;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398 != 0)
							{
								num3 = 69;
							}
							continue;
						case 44:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x50AC85F6 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8af411ee5dde433481c130fc196fad5d), num4, molSYS_VAR.SYS_General.Return_AgRo());
							num3 = 68;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_43fcd0acff5f407b8a6902bd157cd1d7 == 0)
							{
								num3 = 21;
							}
							continue;
						case 39:
							firstRow2 = num4 + kcs_common.clsSYS_TYPE.Data_Story_byMass.Count;
							num = 9;
							break;
						case 79:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9D049 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba), num4, molSYS_VAR.SYS_DATA_PARAMETER_S);
							num3 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b == 0)
							{
								num3 = 46;
							}
							continue;
						case 13:
							Export_Tinh_Deu_Dan(num4, excel_object);
							num3 = 31;
							continue;
						case 28:
							Check_Excel_Table_Capacity(num4, lastRow);
							num3 = 24;
							continue;
						case 27:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27071A2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4), num4, num18);
							num3 = 33;
							continue;
						case 26:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB2F25 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), num4, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37CC0AA5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81), clsSYS_TYPE.Return_GAMMA_Text_by_ID(molSYS_VAR.SYS_General.D_Gamma_ID), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 38;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
							{
								num3 = 5;
							}
							continue;
						case 6:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x321AD1B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556));
							num3 = 76;
							continue;
						case 10:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37EA58EB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c79a434f27f744b69c31a90d4e07d147));
							num3 = 75;
							continue;
						case 43:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C7FCE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), num4, num11);
							num3 = 18;
							continue;
						case 24:
							num6 = 0;
							num = 22;
							break;
						case 23:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-577369487) ^ -1727247194 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8));
							num3 = 13;
							continue;
						case 46:
							num6 = 1;
							num3 = 40;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572 == 0)
							{
								num3 = 15;
							}
							continue;
						case 57:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8F5C5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f));
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5da19d49f2824fb9abc69b0ba18b61ec != 0)
							{
								num3 = 44;
							}
							continue;
						case 0:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033F05C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8), num4, num17);
							num3 = 72;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e == 0)
							{
								num3 = 9;
							}
							continue;
						case 36:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x321AC43 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556), num4, kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(molSYS_VAR.SYS_General.F_DacDiemKetCau_ID));
							num3 = 23;
							continue;
						case 15:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13F962 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d), num4, molFile_QC02.Return_QuanHuyen_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.QuanHuyen_ID));
							num3 = 10;
							continue;
						case 73:
							firstRow = num4 + kcs_common.clsSYS_TYPE.Data_Story_byMass.Count;
							num3 = 37;
							continue;
						case 59:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D0A2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394));
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 == 0)
							{
								num3 = 50;
							}
							continue;
						case 16:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A326E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f));
							num3 = 79;
							continue;
						case 9:
							excel_object.Hide_Range(firstRow2, lastRow2);
							num3 = 65;
							continue;
						case 77:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A4613 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8), num4, clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(molSYS_VAR.SYS_General.E_CapDeo_ID));
							num3 = 51;
							continue;
						case 58:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D9139 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c), num4, num16);
							num3 = 64;
							continue;
						case 69:
							lastRow = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2A2F1D1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7));
							num3 = 28;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 != 0)
							{
								num3 = 10;
							}
							continue;
						case 50:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x647C8EA0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35));
							num3 = 74;
							continue;
						case 34:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560859C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), num4, molSYS_VAR.SYS_General.G_Kw);
							num3 = 42;
							continue;
						case 3:
							try
							{
								enumerator2 = enumerable.ToList().GetEnumerator();
								int num12 = 10;
								while (true)
								{
									switch (num12)
									{
									default:
										if (num13 != 18)
										{
											if (num13 == 998)
											{
												goto IL_154a;
											}
											goto case 1;
										}
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0991 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5), num4 + num6, obj.$VB$Local_xStory.Mass);
										num12 = 10;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b == 0)
										{
											num12 = 0;
										}
										continue;
									case 0:
										u = kcs_common.clsSYS_TYPE.Data_Building_Mode.Where(obj._Lambda$__2).First().u;
										num12 = 3;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_266248575c474cabb56d8b77e954773c == 0)
										{
											num12 = 7;
										}
										continue;
									case 1:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54339699 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951), num4 + num6, molSYS_VAR.List_Load_X[1, obj.$VB$Local_xStory.id]);
										num12 = 3;
										continue;
									case 6:
									case 10:
										flag2 = enumerator2.MoveNext();
										num12 = 3;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55668c2deeea46a4b83d17b48b2b82e0 != 0)
										{
											num12 = 8;
										}
										continue;
									case 2:
										obj.$VB$Local_xStory = enumerator2.Current;
										num12 = 5;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 == 0)
										{
											num12 = 3;
										}
										continue;
									case 4:
										obj = new _Closure$__11-0(obj);
										num12 = 12;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 == 0)
										{
											num12 = 2;
										}
										continue;
									case 7:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB2EAF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), num4 + num6, u);
										num12 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f == 0)
										{
											num12 = 1;
										}
										continue;
									case 3:
										num6++;
										num12 = 6;
										continue;
									case 5:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27216AE0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), num4 + num6, obj.$VB$Local_xStory.label);
										num13 = 18;
										goto IL_154a;
									case 8:
										if (!flag2)
										{
											num12 = 13;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc != 0)
											{
												num12 = 9;
											}
											continue;
										}
										goto case 4;
									case 9:
										break;
										IL_154a:
										num12 = num13;
										continue;
									}
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								int num14 = 4;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6b694450cc17421e811a4f79b28fbfd1 == 0)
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
							goto case 39;
						case 63:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54339713 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951), num4, molSYS_VAR.SYS_General.Return_Ag());
							num3 = 16;
							continue;
						case 55:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB047EA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b));
							num = 15;
							break;
						case 7:
						case 81:
							if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_2)
							{
								num3 = 14;
								continue;
							}
							goto case 54;
						case 30:
							num11 = Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(cSTR_Mode_Info.period, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
							num3 = 12;
							continue;
						case 51:
							num4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4D1A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d));
							num3 = 36;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e == 0)
							{
								num3 = 6;
							}
							continue;
						case 62:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C94D7D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7), num4, molSYS_VAR.SYS_General.Gamma());
							num = 26;
							break;
						case 60:
							Check_Excel_Table_Capacity(num4, lastRow2);
							num3 = 30;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 == 0)
							{
								num3 = 29;
							}
							continue;
						case 75:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5DB047EC ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b), num4, kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(molSYS_VAR.SYS_General.C_LoaiNenDat_ID));
							num3 = 48;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f40f2ee60d0640699790e519e463f371 != 0)
							{
								num3 = 6;
							}
							continue;
						case 68:
							cSTR_Mode_Info2 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num24 = 2;
								bool result = default;
								while (true)
								{
									int num25 = num24;
									while (true)
									{
										switch (num25)
										{
										default:
											goto IL_0025;
										case 2:
											result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
											num25 = 7;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f != 0)
											{
												num25 = 1;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0087;
										IL_0025:
										if (num24 == 990)
										{
											break;
										}
										goto IL_0087;
										IL_0087:
										return result;
									}
								}
							}).ToList().First();
							num3 = 17;
							continue;
						case 29:
							enumerable = kcs_common.clsSYS_TYPE.Data_Story_byMass.OrderByDescending((_Closure$__.$I11-1 == null) ? (_Closure$__.$I11-1 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Story_byMass x) =>
							{
								int num24 = 1;
								int level = default;
								while (true)
								{
									int num25 = num24;
									while (true)
									{
										switch (num25)
										{
										default:
											if (num24 == 990)
											{
												break;
											}
											goto case 1;
										case 1:
											level = x.level;
											num25 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
											{
												num25 = 4;
											}
											continue;
										case 0:
										case 2:
											return level;
										}
										break;
									}
								}
							}) : _Closure$__.$I11-1);
							num3 = 45;
							continue;
						case 65:
							cSTR_Mode_Info = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num24 = 2;
								bool result = default;
								while (true)
								{
									int num25 = num24;
									while (true)
									{
										switch (num25)
										{
										default:
											goto IL_0025;
										case 2:
											result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num25 = 7;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 != 0)
											{
												num25 = 1;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0063;
										IL_0025:
										if (num24 == 990)
										{
											break;
										}
										goto IL_0063;
										IL_0063:
										return result;
									}
								}
							}).ToList().First();
							num3 = 30;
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
	}

	private static ExportResult Export_03_Phan_Tich_Pho()
	{
		int num = 6;
		ExportResult result = default;
		string text = default;
		bool flag = default;
		string sYS_File_PHAN_TICH_PHO = default;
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
						if (num2 != 20)
						{
							if (num2 == 1001)
							{
								goto end_IL_0014;
							}
							goto case 8;
						}
						goto case 2;
					case 2:
					case 10:
						return result;
					case 4:
					case 12:
						num3 = 9;
						continue;
					case 6:
						text = "";
						num3 = 5;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f == 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						text = kcs_common.clsFunc.Get_Save_File_Dialog(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F039CE7 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866BB19 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13F88A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d));
						num3 = 7;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 == 0)
						{
							num3 = 15;
						}
						continue;
					case 7:
						flag = vdZNFuMZgUWnsnQ0VPi.a2IMAhKXy5(text, "", false, vdZNFuMZgUWnsnQ0VPi.YKFMLbRL8o) == 0;
						num3 = 20;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
						{
							num3 = 11;
						}
						continue;
					case 8:
						Helper_Func.Show_File_in_Explore(text);
						num3 = 0;
						if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 == 0)
						{
							num3 = 19;
						}
						continue;
					case 5:
						sYS_File_PHAN_TICH_PHO = molSYS_VAR.SYS_File_PHAN_TICH_PHO;
						num3 = 3;
						continue;
					case 0:
						goto end_IL_0010;
					case 11:
						if (!flag)
						{
							num3 = 4;
							continue;
						}
						goto case 13;
					case 9:
						try
						{
							EqlExcelWorkbook.Export(sYS_File_PHAN_TICH_PHO, text, Export_03_Phan_Tich_Pho_Ex);
							int num4 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 != 0)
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
								case 1:
									break;
								default:
									if (num7 == 990)
									{
										num6 = num7;
										continue;
									}
									goto case 0;
								case 0:
									result = ExportResult.Failed;
									num6 = 2;
									continue;
								case 2:
									aSgqwaMGsm1RaBDXUwT.a2IMAhKXy5(aSgqwaMGsm1RaBDXUwT.PcGMfyeWap);
									num6 = 8;
									if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae == 0)
									{
										num6 = 1;
									}
									continue;
								}
								break;
							}
							goto case 2;
						}
						break;
					case 13:
						result = ExportResult.Cancel;
						num3 = 2;
						continue;
					case 1:
						break;
					}
					kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A45A5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8));
					num3 = 8;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = ExportResult.Success;
			num = 20;
		}
	}

	private static void Export_03_Phan_Tich_Pho_Ex(EqlExcelWorkbook excel_object)
	{
		int num = 72;
		checked
		{
			int num5 = default;
			int lastRow3 = default;
			int firstRow = default;
			int lastRow = default;
			double num13 = default;
			_Closure$__13-4 obj = default;
			int num11 = default;
			_Closure$__13-1 obj5 = default;
			int num10 = default;
			int count = default;
			_Closure$__13-2 obj2 = default;
			int lastRow2 = default;
			bool flag7 = default;
			int num25 = default;
			molFile_QC02.ENUM_LOAIPHO eNUM_LOAIPHO = default;
			int num9 = default;
			_Closure$__13-0 obj3 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info> source3 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator3 = default;
			int num33 = default;
			int num20 = default;
			bool flag6 = default;
			kcs_common.clsSYS_TYPE.cSTR_Story_byMass current = default;
			int num35 = default;
			int num7 = default;
			int num4 = default;
			bool flag2 = default;
			int firstRow4 = default;
			int count2 = default;
			bool flag = default;
			int firstRow2 = default;
			int num6 = default;
			IEnumerable<kcs_common.clsSYS_TYPE.cSTR_Story_byMass> source2 = default;
			double num21 = default;
			decimal period = default;
			int num36 = default;
			int firstRow5 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info> source = default;
			double num30 = default;
			int num24 = default;
			int num12 = default;
			int num17 = default;
			int lastRow5 = default;
			bool flag5 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator2 = default;
			int num27 = default;
			_Closure$__13-3 obj9 = default;
			decimal u2 = default;
			bool flag4 = default;
			int num29 = default;
			int lastRow4 = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Story_byMass>.Enumerator enumerator = default;
			int num16 = default;
			bool flag3 = default;
			_Closure$__13-5 obj8 = default;
			decimal u = default;
			int num19 = default;
			int firstRow3 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						int num22;
						switch (num3)
						{
						default:
							if (num2 != 145)
							{
								if (num2 == 1126)
								{
									goto end_IL_0014;
								}
								goto case 97;
							}
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x647C8FD4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35), num5, molFile_QC02.Return_TinhThanh_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID));
							num3 = 110;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
							{
								num3 = 128;
							}
							continue;
						case 37:
							lastRow3 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A37C4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f)) + 1;
							num3 = 138;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 == 0)
							{
								num3 = 10;
							}
							continue;
						case 1:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27216D74 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), num5, molSYS_VAR.SYS_DATA_PARAMETER_S);
							num3 = 18;
							continue;
						case 15:
							excel_object.Hide_Range(firstRow, lastRow);
							num3 = 30;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
							{
								num3 = 4;
							}
							continue;
						case 93:
							num13 = 0.0;
							num3 = 81;
							continue;
						case 98:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC434A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), 1, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x42687682 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76));
							num3 = 132;
							continue;
						case 88:
							num5 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C2FBD0F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref obj.$VB$Local_i, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 117;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6311a989405e498db2a770e107dfd326 == 0)
							{
								num3 = 90;
							}
							continue;
						case 55:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-1481754531) ^ -1744674729 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111));
							num3 = 83;
							continue;
						case 19:
						case 82:
						case 119:
						case 136:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC438C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5));
							num3 = 35;
							continue;
						case 129:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8F017 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f));
							num3 = 22;
							continue;
						case 22:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x406C638 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f38bb77b0d0142a394e80370db1355b1), num5, num11);
							num3 = 134;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e32f1fc70efe46889191597da513d700 == 0)
							{
								num3 = 43;
							}
							continue;
						case 111:
						{
							_Closure$__13-1 obj4 = obj5;
							num10 = mcN8urwFkgXBsNdojWG.a2IMAhKXy5(count, 15, mcN8urwFkgXBsNdojWG.x9qwlbl60j);
							obj4.$VB$Local_i = 1;
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f != 0)
							{
								num3 = 57;
							}
							continue;
						}
						case 43:
							obj2 = new _Closure$__13-2(obj2);
							num3 = 115;
							continue;
						case 118:
							lastRow2 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4972 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref obj.$VB$Local_i, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 65;
							continue;
						case 128:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5209696D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285));
							num3 = 105;
							continue;
						case 52:
							if (!flag7)
							{
								num3 = 30;
								continue;
							}
							goto case 5;
						case 67:
							num25 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A373C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref obj2.$VB$Local_i, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 97;
							continue;
						case 24:
							obj5 = new _Closure$__13-1(obj5);
							num3 = 111;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b != 0)
							{
								num3 = 114;
							}
							continue;
						case 85:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033F6EA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8), num5, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3BA89760 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b), clsSYS_TYPE.Return_GAMMA_Text_by_ID(molSYS_VAR.SYS_General.D_Gamma_ID), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num = 47;
							break;
						case 122:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x35608660 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8));
							num = 145;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 == 0)
							{
								num = 142;
							}
							break;
						case 13:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67D7B8 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162), num5, clsSYS_TYPE.Return_CAPDODEO_Text_by_ID(molSYS_VAR.SYS_General.E_CapDeo_ID));
							num3 = 123;
							continue;
						case 44:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC42FE ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), num5, kcs_common.clsSYS_TYPE.Return_DACDIEMKETCAU_Text_by_ID(molSYS_VAR.SYS_General.F_DacDiemKetCau_ID));
							num3 = 31;
							continue;
						case 137:
							return;
						case 68:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x36C6D251 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24), num5, kcs_common.clsSYS_TYPE.Return_LOAIDATNEN_Text_by_ID(molSYS_VAR.SYS_General.C_LoaiNenDat_ID));
							num3 = 4;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 != 0)
							{
								num3 = 74;
							}
							continue;
						case 26:
							if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_1)
							{
								num3 = 131;
								continue;
							}
							goto case 92;
						case 70:
							Check_Excel_Table_Capacity(num25, lastRow);
							num3 = 79;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
							{
								num3 = 117;
							}
							continue;
						case 40:
							obj.$VB$Local_i++;
							num3 = 2;
							continue;
						case 60:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x76394DBB ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09a053cee5894480b61e164087000041), num9 + obj3.$VB$Local_i - 1, source3.Where(obj3._Lambda$__3).First().period);
							num = 69;
							break;
						case 46:
							try
							{
								enumerator3 = kcs_common.clsSYS_TYPE.Data_Story_byMass.ToList().GetEnumerator();
								int num31 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8 != 0)
								{
									num31 = 1;
								}
								while (true)
								{
									int num32;
									switch (num31)
									{
									default:
										if (num33 == 15)
										{
											return;
										}
										if (num33 != 995)
										{
											break;
										}
										goto IL_088d;
									case 7:
										num20++;
										num31 = 4;
										continue;
									case 2:
										if (!flag6)
										{
											num32 = 15;
											goto IL_0889;
										}
										goto case 6;
									case 6:
										current = enumerator3.Current;
										num31 = 5;
										continue;
									case 5:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3F2A3448 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f), num20 + 1, hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(current.label, hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9));
										num31 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_64938abc6b0747f2a89ae1b5e8ec1499 != 0)
										{
											num31 = 11;
										}
										continue;
									case 0:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27216AE0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2), num20 + 1, QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molKCS_Ext_Convert.KCS_mm_to_m(current.XCM), 3, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc));
										num31 = 3;
										continue;
									case 3:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9D0FF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba), num20 + 1, QnjONaMD2oX4lgLnIy1.a2IMAhKXy5(molKCS_Ext_Convert.KCS_mm_to_m(current.YCM), 3, QnjONaMD2oX4lgLnIy1.xUKMqWGxnc));
										num32 = 7;
										goto IL_0889;
									case 1:
									case 4:
										break;
										IL_088d:
										num31 = num33;
										continue;
										IL_0889:
										num33 = num32;
										goto IL_088d;
									}
									flag6 = enumerator3.MoveNext();
									num31 = 2;
								}
							}
							finally
							{
								((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
								int num34 = 4;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a7bdd8476e62492491219ccc9fb0d106 == 0)
								{
									num34 = 0;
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
						case 132:
							num3 = 46;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a != 0)
							{
								num3 = 75;
							}
							continue;
						case 133:
							if (num7 <= 15)
							{
								num3 = 64;
								continue;
							}
							num22 = 1;
							goto IL_2769;
						case 84:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A477D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8));
							num3 = 48;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
							{
								num3 = 100;
							}
							continue;
						case 127:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x256C78F2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff), num5, molSYS_VAR.SYS_General.Return_AgRo());
							num3 = 95;
							continue;
						case 14:
						{
							_Closure$__13-4 obj7 = obj;
							num4 = num11;
							obj7.$VB$Local_i = 1;
							num3 = 28;
							continue;
						}
						case 104:
							num13 = 0.0;
							num3 = 58;
							continue;
						case 63:
							flag2 = num11 < 15;
							num3 = 7;
							continue;
						case 27:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8F45F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f), num5, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x36C6D205 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24));
							num3 = 116;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 != 0)
							{
								num3 = 119;
							}
							continue;
						case 108:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D9635 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c));
							num3 = 11;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_01a39da6d6234183903e24404b50ff93 == 0)
							{
								num3 = 1;
							}
							continue;
						case 48:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4CA8 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), num5, molSYS_VAR.SYS_DATA_PARAMETER_TC);
							num = 120;
							break;
						case 101:
							firstRow4 = num9 + s51yVawYTJ5sQKRqFwm.a2IMAhKXy5(count2, count, s51yVawYTJ5sQKRqFwm.eJhwtRffb7);
							num3 = 78;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 == 0)
							{
								num3 = 107;
							}
							continue;
						case 102:
							if (flag)
							{
								num3 = 83;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b == 0)
								{
									num3 = 101;
								}
								continue;
							}
							goto case 45;
						case 97:
							lastRow = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D9373 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref obj2.$VB$Local_i, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 70;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b != 0)
							{
								num3 = 64;
							}
							continue;
						case 0:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C982214 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), num5, molSYS_VAR.SYS_General.Return_AgR());
							num3 = 55;
							continue;
						case 62:
							firstRow2 = num6 + source2.Count();
							num3 = 38;
							continue;
						case 2:
						case 28:
							if (obj.$VB$Local_i > num4)
							{
								num3 = 63;
								continue;
							}
							goto case 88;
						case 16:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF7C8E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e));
							num = 91;
							break;
						case 3:
						case 53:
							if (obj5.$VB$Local_i > num10)
							{
								num3 = 42;
								continue;
							}
							goto case 113;
						case 73:
							num6 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x60B95E20 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1c85998cf6154dcc9ae7714457b48572), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref obj.$VB$Local_i, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num = 118;
							break;
						case 113:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9D049 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba), num9 + obj5.$VB$Local_i - 1, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x866BD65 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_438397c4c13e469d8e9284cbc0925be4), xak9MowRHD75kFysc8E.a2IMAhKXy5(obj5.$VB$Local_i, xak9MowRHD75kFysc8E.cwywsn5Tfk), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num = 32;
							break;
						case 69:
							num21 = Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(source3.Where(obj3._Lambda$__4).First().Mass_Ratio, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
							num = 57;
							break;
						case 54:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x27071A2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4), num5, period);
							num3 = 69;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 != 0)
							{
								num3 = 20;
							}
							continue;
						case 42:
							flag = s51yVawYTJ5sQKRqFwm.a2IMAhKXy5(count2, count, s51yVawYTJ5sQKRqFwm.eJhwtRffb7) < 15;
							num3 = 102;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a == 0)
							{
								num3 = 31;
							}
							continue;
						case 4:
							obj2.$VB$Local_i++;
							num3 = 89;
							continue;
						case 124:
							flag7 = num7 < 15;
							num3 = 52;
							continue;
						case 121:
							num5 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096D37 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285), hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref obj2.$VB$Local_i, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 96;
							continue;
						case 45:
							num7 = Return_Mode_Limit_X();
							num3 = 43;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51 != 0)
							{
								num3 = 23;
							}
							continue;
						case 105:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C982316 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6), num5, molFile_QC02.Return_QuanHuyen_Label_by_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.QuanHuyen_ID));
							num3 = 66;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8388acb74f9246a6a712ab3e081058f6 != 0)
							{
								num3 = 110;
							}
							continue;
						case 115:
						{
							_Closure$__13-2 obj10 = obj2;
							num36 = num7;
							obj10.$VB$Local_i = 1;
							num3 = 133;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
							{
								num3 = 49;
							}
							continue;
						}
						case 96:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F957F7B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), num5, source3.Where(obj2._Lambda$__9).First().period);
							num3 = 116;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89b54afde62c49ef8668b01576eaee0b != 0)
							{
								num3 = 67;
							}
							continue;
						case 65:
							Check_Excel_Table_Capacity(num6, lastRow2);
							num3 = 50;
							continue;
						case 18:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7B13F83A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_83afcf83167f4b21a52c8dfb0b67367d));
							num3 = 109;
							continue;
						case 71:
							excel_object.Get_Key_List(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4268720C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5FD2F438 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e));
							num3 = 122;
							continue;
						case 112:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4B3C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), 1, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x37CC0D13 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81));
							num3 = 98;
							continue;
						case 106:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-1303764169) ^ -924256785 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), num9 + obj3.$VB$Local_i - 1, XCx3NZM3KfruNCufhWY.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3FAC5E82 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111), xak9MowRHD75kFysc8E.a2IMAhKXy5(obj3.$VB$Local_i, xak9MowRHD75kFysc8E.cwywsn5Tfk), XCx3NZM3KfruNCufhWY.WN8MHSm39V));
							num3 = 60;
							continue;
						case 34:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-1481754531) ^ -76859756 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846), 1, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5E0D902D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1def323183e1423981730eef514abc0c));
							num3 = 112;
							continue;
						case 94:
							obj5.$VB$Local_i++;
							num3 = 53;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8fae69bb48264f849d9c31fd4df2989f != 0)
							{
								num3 = 120;
							}
							continue;
						case 91:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7F039D2D ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_89d60ce94234429f9b84e9139496c063), num5, molSYS_VAR.SYS_General.G_Kw);
							num3 = 77;
							continue;
						case 41:
						{
							string text2 = oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x385291C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51);
							int num8 = num11 + 1;
							firstRow5 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text2, hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref num8, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V)) - 1;
							num = 100;
							break;
						}
						case 72:
							excel_object.Set_Current_WorkSheet(1);
							num3 = 71;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 == 0)
							{
								num3 = 124;
							}
							continue;
						case 32:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1A28D422 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f), num9 + obj5.$VB$Local_i - 1, source.Where(obj5._Lambda$__7).First().period);
							num3 = 118;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 == 0)
							{
								num3 = 8;
							}
							continue;
						case 8:
							num30 = Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(source.Where(obj5._Lambda$__8).First().Mass_Ratio, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
							num3 = 91;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e072410bf60c4cac9be6a9a3dee5bd0b == 0)
							{
								num3 = 39;
							}
							continue;
						case 117:
							num24 = 1;
							num3 = 87;
							continue;
						case 90:
							period = source.Where(obj._Lambda$__12).First().period;
							num3 = 54;
							continue;
						case 11:
						case 80:
							if (obj3.$VB$Local_i > num12)
							{
								num3 = 57;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fc3e359f329e4c488e7c2640cbf74e4a != 0)
								{
									num3 = 93;
								}
								continue;
							}
							goto case 106;
						case 50:
							num17 = 1;
							num3 = 10;
							continue;
						case 47:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0F03 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5));
							num = 13;
							break;
						case 92:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x57C8F45F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fd481fd2908a406cb19d32969bd32d3f), num5, oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-2002623033) ^ -1463719002 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398));
							num3 = 82;
							continue;
						case 57:
							num13 += num21;
							num3 = 17;
							continue;
						case 49:
						case 89:
							if (obj2.$VB$Local_i > num36)
							{
								num3 = 124;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 121;
						case 56:
							lastRow5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5433919B ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0cec58a8b38741c8a902061676e45951));
							num = 104;
							break;
						case 35:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560859C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), num5, molSYS_VAR.SYS_General.Gamma());
							num3 = 25;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_2990e3031b054af3a75b41dd5a8cf846 != 0)
							{
								num3 = 85;
							}
							continue;
						case 107:
							excel_object.Hide_Range(firstRow4, lastRow5);
							num3 = 5;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9b5794dd1dd046a89132681b412df2f4 != 0)
							{
								num3 = 45;
							}
							continue;
						case 51:
							if (!flag5)
							{
								num3 = 25;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 == 0)
								{
									num3 = 83;
								}
								continue;
							}
							goto case 99;
						case 99:
							throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x206309ED ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_93f7a42e9c8f45c5a7e39d7929ad4398));
						case 25:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB68E2 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc));
							num3 = 8;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24 != 0)
							{
								num3 = 125;
							}
							continue;
						case 30:
						case 59:
							obj = new _Closure$__13-4(obj);
							num = 14;
							break;
						case 95:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1A28D53A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f));
							num3 = 100;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 == 0)
							{
								num3 = 0;
							}
							continue;
						case 74:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x143B0F91 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5));
							num3 = 42;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285 != 0)
							{
								num3 = 6;
							}
							continue;
						case 64:
							num22 = ((num11 > 15) ? 1 : 0);
							goto IL_2769;
						case 33:
						case 131:
							if (eNUM_LOAIPHO != molFile_QC02.ENUM_LOAIPHO.Loai_2)
							{
								num3 = 19;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 == 0)
								{
									num3 = 103;
								}
								continue;
							}
							goto case 27;
						case 126:
							firstRow = num25 + source2.Count();
							num3 = 15;
							continue;
						case 75:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x190C4D22 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_731e1d22e74c408ab14bc2200127637d), num9 + obj5.$VB$Local_i - 1, num30);
							num3 = 21;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73 == 0)
							{
								num3 = 77;
							}
							continue;
						case 20:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-(-1358951997)) ^ 0x53DE5C40 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c6ab011f0c3e4c3a9a38042f8a20a556), num5 + 1, molFunc_TinhToan.Return_Tinh_Toan_Pho_Thiet_Ke(Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(period, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC)));
							num3 = 73;
							continue;
						case 79:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x61BB6840 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a6e0eaab819b4c69956cd4b98f27f7cc), num5, molSYS_VAR.SYS_DATA_PARAMETER_TD);
							num3 = 66;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_56157d04da3845d19c8f556c82ee3a1b != 0)
							{
								num3 = 32;
							}
							continue;
						case 39:
							num13 += num30;
							num3 = 75;
							continue;
						case 110:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1F9D161 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a7e93f140e34f2f9bb4d953918927ba));
							num3 = 68;
							continue;
						case 134:
							obj3 = new _Closure$__13-0(obj3);
							num3 = 36;
							continue;
						case 87:
							try
							{
								enumerator2 = source2.ToList().GetEnumerator();
								int num23 = 9;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e1365de87204464bacf07d3d8e66ce5 == 0)
								{
									num23 = 4;
								}
								while (true)
								{
									int num26;
									switch (num23)
									{
									default:
										if (num27 != 19)
										{
											if (num27 == 999)
											{
												goto IL_19f0;
											}
											goto case 9;
										}
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3852A0E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51), num25 + num24 - 1, molSYS_VAR.List_Load_X[obj9.$VB$NonLocal_$VB$Closure_2.$VB$Local_i, obj9.$VB$Local_xStory.id]);
										num23 = 8;
										continue;
									case 9:
										u2 = kcs_common.clsSYS_TYPE.Data_Building_Mode.Where(obj9._Lambda$__11).First().u;
										num23 = 0;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_88133d26fb6c422abd68ff449fd28910 == 0)
										{
											num23 = 19;
										}
										continue;
									case 3:
										obj9.$VB$Local_xStory = enumerator2.Current;
										num23 = 9;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7adcbeb817fa4929853fb37f8f592444 == 0)
										{
											num23 = 1;
										}
										continue;
									case 1:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x4F957FD3 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02), num25 + num24 - 1, obj9.$VB$Local_xStory.label);
										num23 = 14;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_92152a77b07a4a0ab56f5c69b2c26222 == 0)
										{
											num23 = 10;
										}
										continue;
									case 11:
										obj9.$VB$NonLocal_$VB$Closure_2 = obj2;
										num26 = 3;
										goto IL_19ec;
									case 10:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2361A987 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8), num25 + num24 - 1, obj9.$VB$Local_xStory.Mass);
										num23 = 9;
										continue;
									case 5:
										if (!flag4)
										{
											num23 = 2;
											continue;
										}
										goto case 6;
									case 0:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x426870CA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f720be6496ab4650b10ce0700c26aa76), num25 + num24 - 1, u2);
										num26 = 19;
										goto IL_19ec;
									case 6:
										obj9 = new _Closure$__13-3(obj9);
										num23 = 14;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0e9df7fe458843499d5917e26bbfb230 == 0)
										{
											num23 = 11;
										}
										continue;
									case 4:
									case 7:
										flag4 = enumerator2.MoveNext();
										num23 = 5;
										continue;
									case 8:
										num24++;
										num23 = 14;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b == 0)
										{
											num23 = 7;
										}
										continue;
									case 2:
										break;
										IL_19ec:
										num27 = num26;
										goto IL_19f0;
										IL_19f0:
										num23 = num27;
										continue;
									}
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								int num28 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b == 0)
								{
									num28 = 6;
								}
								while (true)
								{
									switch (num28)
									{
									default:
										if (num29 == 988)
										{
											num28 = num29;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 126;
						case 12:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B5F1F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74), num9 + obj3.$VB$Local_i - 1, num13);
							num3 = 79;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_39a7700ff60d4b8d94cfd3ef07b35e35 != 0)
							{
								num3 = 135;
							}
							continue;
						case 21:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D67E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394), num9 + obj5.$VB$Local_i - 1, num13);
							num3 = 94;
							continue;
						case 9:
							Export_Tinh_Deu_Dan(num5, excel_object);
							num3 = 16;
							continue;
						case 7:
							if (flag2)
							{
								num3 = 41;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_213f36eb594e4b0eaeb59469e8e5a111 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 61;
						case 78:
							excel_object.Hide_Range(firstRow5, lastRow4);
							num3 = 16;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f7b3e1bdfdc742e5a8a88966a22c2600 == 0)
							{
								num3 = 61;
							}
							continue;
						case 6:
							eNUM_LOAIPHO = molFile_QC02.Return_LoaiPho_by_TinhThanh_ID(kcs_common.clsSYS_TYPE.SYS_Design_Config.Building_Location.TinhThanh_ID);
							num3 = 26;
							continue;
						case 17:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B5895 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74), num9 + obj3.$VB$Local_i - 1, num21);
							num3 = 12;
							continue;
						case 29:
							num20 = 1;
							num3 = 34;
							continue;
						case 86:
							num9 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3852AE0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51));
							num3 = 56;
							continue;
						case 61:
							excel_object.Set_Current_WorkSheet(2);
							num3 = 29;
							continue;
						case 10:
							try
							{
								enumerator = source2.ToList().GetEnumerator();
								int num14 = 7;
								while (true)
								{
									int num15;
									switch (num14)
									{
									default:
										if (num16 != 19)
										{
											if (num16 == 999)
											{
												goto IL_1ef8;
											}
											goto case 1;
										}
										if (!flag3)
										{
											num14 = 9;
											continue;
										}
										goto case 2;
									case 4:
										obj8.$VB$Local_xStory = enumerator.Current;
										num14 = 12;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_90c834698b324b3b90fd024759a1054b == 0)
										{
											num14 = 0;
										}
										continue;
									case 3:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3852A0E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51), num6 + num17 - 1, molSYS_VAR.List_Load_Y[obj8.$VB$NonLocal_$VB$Closure_3.$VB$Local_i, obj8.$VB$Local_xStory.id]);
										num14 = 10;
										continue;
									case 0:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x449A4085 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_46389cbced914d8aac0382eb8f9566b8), num6 + num17 - 1, obj8.$VB$Local_xStory.label);
										num14 = 6;
										continue;
									case 2:
										obj8 = new _Closure$__13-5(obj8);
										num14 = 1;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_327032f8671f495893e5d2c8f584669f == 0)
										{
											num14 = 14;
										}
										continue;
									case 5:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x72EF7D66 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_67ebf6c3f98547d1b456e89c60c8296e), num6 + num17 - 1, u);
										num14 = 3;
										continue;
									case 8:
										u = kcs_common.clsSYS_TYPE.Data_Building_Mode.Where(obj8._Lambda$__13).First().u;
										num14 = 9;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e != 0)
										{
											num14 = 5;
										}
										continue;
									case 10:
										num17++;
										num15 = 11;
										goto IL_1ef4;
									case 1:
										obj8.$VB$NonLocal_$VB$Closure_3 = obj;
										num14 = 4;
										continue;
									case 6:
										excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-1481754531) ^ -173582584 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285), num6 + num17 - 1, obj8.$VB$Local_xStory.Mass);
										num14 = 8;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_62d71b52078f49ffbcc8ebcdff5e0e81 == 0)
										{
											num14 = 9;
										}
										continue;
									case 7:
									case 11:
										flag3 = enumerator.MoveNext();
										num15 = 19;
										if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_381ce62cb14c42989d04430588000eb5 == 0)
										{
											num15 = 15;
										}
										goto IL_1ef4;
									case 9:
										break;
										IL_1ef4:
										num16 = num15;
										goto IL_1ef8;
										IL_1ef8:
										num14 = num16;
										continue;
									}
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num18 = 0;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e9bd07a0a41c49f5839ecb9b9e9a0320 == 0)
								{
									num18 = 0;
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
							goto case 62;
						case 109:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67D6BA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162), num5, molSYS_VAR.SYS_DATA_PARAMETER_TB);
							num = 84;
							break;
						case 116:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x2361A987 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_7440e618adae4984bf67af7e1ce1acd8), num5 + 1, molFunc_TinhToan.Return_Tinh_Toan_Pho_Thiet_Ke(Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(source3.Where(obj2._Lambda$__10).First().period, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC)));
							num3 = 114;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 == 0)
							{
								num3 = 67;
							}
							continue;
						case 123:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3852D0C ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51));
							num3 = 44;
							continue;
						case 38:
							excel_object.Hide_Range(firstRow2, lastRow2);
							num3 = 83;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_60c27996954b47b3b7fee9a886c389f7 != 0)
							{
								num3 = 40;
							}
							continue;
						case 83:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x5C67D6BA ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_09e685c7661a4b979c0e96f1c3bca162), num5, molSYS_VAR.SYS_General.Return_Ag());
							num3 = 108;
							continue;
						case 120:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x521B5855 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74));
							num3 = 101;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b == 0)
							{
								num3 = 79;
							}
							continue;
						case 66:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1458E6F4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_85137e03914d4dd5bf2d9ef114cdf75e));
							num3 = 76;
							continue;
						case 31:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x7AA2D108 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_ca35b23a1907459f88d853b297d9f394));
							num3 = 9;
							continue;
						case 125:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x54362A76 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_385c5aa80f8b4cf2b213f554b2cf9d73), num5, num7);
							num3 = 129;
							continue;
						case 36:
						{
							_Closure$__13-0 obj6 = obj3;
							num12 = mcN8urwFkgXBsNdojWG.a2IMAhKXy5(count2, 15, mcN8urwFkgXBsNdojWG.x9qwlbl60j);
							obj6.$VB$Local_i = 1;
							num3 = 11;
							continue;
						}
						case 5:
						{
							string text = oMu6jVbdhHEH79DDhU.iX38Xvt6D(unchecked(-1284400863) ^ -1453766305 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9cbfc521bbeb4f5cbf98424c07bee62f);
							int num8 = num7 + 1;
							firstRow3 = excel_object.Find_Key(XCx3NZM3KfruNCufhWY.a2IMAhKXy5(text, hIAvwCwpxAjaN1kAUUo.a2IMAhKXy5(cYdPCLwiyavIgNhbOIw.a2IMAhKXy5(ref num8, cYdPCLwiyavIgNhbOIw.DqSwx8IMBl), hIAvwCwpxAjaN1kAUUo.uaJwWPoxc9), XCx3NZM3KfruNCufhWY.WN8MHSm39V)) - 1;
							num3 = 37;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b4dec0fece9d45a0a21461b8fd92feff == 0)
							{
								num3 = 98;
							}
							continue;
						}
						case 23:
							num11 = Return_Mode_Limit_Y();
							num = 133;
							break;
						case 100:
							lastRow4 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E6739CD ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb)) + 1;
							num = 78;
							break;
						case 77:
							num5 = excel_object.Find_Key(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x59C47E8F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272));
							num3 = 63;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8 != 0)
							{
								num3 = 127;
							}
							continue;
						case 138:
							excel_object.Hide_Range(firstRow3, lastRow3);
							num3 = 59;
							continue;
						case 76:
							excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3560849E ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8), num5, molSYS_VAR.SYS_General.He_So_Ung_Xu());
							num3 = 114;
							continue;
						case 135:
							obj3.$VB$Local_i++;
							num3 = 80;
							continue;
						case 114:
							source2 = kcs_common.clsSYS_TYPE.Data_Story_byMass.OrderByDescending((_Closure$__.$I13-0 == null) ? (_Closure$__.$I13-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Story_byMass x) =>
							{
								int num37 = 1;
								int level = default;
								while (true)
								{
									int num38 = num37;
									while (true)
									{
										switch (num38)
										{
										default:
											if (num37 == 990)
											{
												break;
											}
											goto case 1;
										case 1:
											level = x.level;
											num38 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26a067d292ad47349478af341ffeae74 == 0)
											{
												num38 = 0;
											}
											continue;
										case 0:
										case 2:
											return level;
										}
										break;
									}
								}
							}) : _Closure$__.$I13-0);
							num3 = 86;
							continue;
						case 58:
							count2 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I13-1 == null) ? (_Closure$__.$I13-1 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num37 = 2;
								bool result = default;
								while (true)
								{
									int num38 = num37;
									while (true)
									{
										switch (num38)
										{
										default:
											if (num37 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 1:
											return result;
										case 2:
											result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
											num38 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
											{
												num38 = 1;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure$__.$I13-1).ToList().Count;
							num3 = 103;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_26d23ec0038b40e0a064a0c5ed4238b2 == 0)
							{
								num3 = 42;
							}
							continue;
						case 103:
							source3 = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num37 = 2;
								bool result = default;
								while (true)
								{
									int num38 = num37;
									while (true)
									{
										switch (num38)
										{
										default:
											if (num37 == 990)
											{
												break;
											}
											goto case 2;
										case 2:
											result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
											num38 = 4;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_8476d5bd7b7a4f95b9278cbf5abf9d5a == 0)
											{
												num38 = 1;
											}
											continue;
										case 0:
										case 1:
											return result;
										}
										break;
									}
								}
							}).ToList();
							num3 = 134;
							continue;
						case 81:
							count = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num37 = 1;
								bool result = default;
								while (true)
								{
									int num38 = num37;
									while (true)
									{
										switch (num38)
										{
										default:
											goto IL_0025;
										case 1:
											result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num38 = 6;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb != 0)
											{
												num38 = 0;
											}
											continue;
										case 0:
										case 2:
											break;
										}
										goto IL_0087;
										IL_0025:
										if (num37 == 990)
										{
											break;
										}
										goto IL_0087;
										IL_0087:
										return result;
									}
								}
							}).ToList().Count;
							num3 = 130;
							continue;
						case 130:
							{
								source = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
								{
									int num37 = 2;
									bool result = default;
									while (true)
									{
										int num38 = num37;
										while (true)
										{
											switch (num38)
											{
											default:
												goto IL_0025;
											case 2:
												result = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
												num38 = 1;
												if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6a73301656144423a78d04d66bec819b != 0)
												{
													num38 = 1;
												}
												continue;
											case 0:
											case 1:
												break;
											}
											goto IL_0087;
											IL_0025:
											if (num37 == 990)
											{
												break;
											}
											goto IL_0087;
											IL_0087:
											return result;
										}
									}
								}).ToList();
								num3 = 24;
								continue;
							}
							IL_2769:
							flag5 = unchecked((byte)num22) != 0;
							num3 = 49;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b != 0)
							{
								num3 = 51;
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
	}

	private static void Check_Excel_Table_Capacity(int firstRow, int lastRow)
	{
		int num = 4;
		int num5 = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						return;
					case 4:
						num5 = checked(lastRow - firstRow + 1);
						num3 = 3;
						continue;
					case 1:
						num4 = ((kcs_common.clsSYS_TYPE.Data_Story_byMass.Count > num5) ? 1 : 0);
						break;
					case 3:
						if (num5 < 0)
						{
							num3 = 2;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_042e491122d848bea53d26f0829f4793 != 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 1;
					case 5:
						throw new InvalidDataException(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096D9F ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285));
					case 0:
						if (!flag)
						{
							goto end_IL_0010;
						}
						goto case 5;
					case 2:
						num4 = 1;
						break;
					}
					flag = (byte)num4 != 0;
					num3 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d == 0)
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
			num = 12;
		}
	}

	public static int Return_Mode_Limit_X()
	{
		int num = 11;
		checked
		{
			double num4 = default;
			decimal mass_Ratio = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info> source = default;
			_Closure$__15-0 obj2 = default;
			int num6 = default;
			int count = default;
			bool flag = default;
			int num5 = default;
			int result = default;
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
							if (num2 != 28 && num2 == 1009)
							{
								goto end_IL_0014;
							}
							goto case 18;
						case 21:
							num4 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(mass_Ratio, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
							num3 = 21;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_0fbfba3f9bdd4d2c8c4f46af63a0d024 == 0)
							{
								num3 = 12;
							}
							continue;
						case 17:
							mass_Ratio = source.Where(obj2._Lambda$__2).First().Mass_Ratio;
							num3 = 21;
							continue;
						case 6:
							num6 = count;
							num3 = 4;
							continue;
						case 13:
						case 20:
							obj2.$VB$Local_i++;
							num = 28;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1b383844e0d14de78f5fdc9953ffb536 != 0)
							{
								num = 21;
							}
							break;
						case 0:
							if (!flag)
							{
								num3 = 8;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e35f85127ba7437ea90d0fda1f236a3d != 0)
								{
									num3 = 13;
								}
								continue;
							}
							goto case 9;
						case 8:
						{
							_Closure$__15-0 obj = obj2;
							num5 = count;
							obj.$VB$Local_i = 1;
							num3 = 18;
							continue;
						}
						case 4:
							num4 = 0.0;
							num3 = 5;
							continue;
						case 3:
						case 7:
						case 16:
							result = num6;
							num = 2;
							break;
						case 18:
							if (obj2.$VB$Local_i > num5)
							{
								num3 = 7;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_1412cd9ee91b49159eadee5aaf0cc73e != 0)
								{
									num3 = 16;
								}
								continue;
							}
							goto case 17;
						case 15:
							flag = num4 >= 90.0;
							num3 = 11;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f21f4009ffbd4c8aa6f13452e147a6a5 != 0)
							{
								num3 = 0;
							}
							continue;
						case 19:
							num6 = obj2.$VB$Local_i - 1;
							num = 3;
							break;
						case 1:
							if (flag2)
							{
								num3 = 19;
								if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_cb31d6d2ec0d4f619d837f290e71af02 == 0)
								{
									num3 = 7;
								}
								continue;
							}
							goto case 15;
						case 2:
						case 14:
							return result;
						case 5:
							obj2 = new _Closure$__15-0(obj2);
							num = 8;
							break;
						case 12:
							flag2 = qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(mass_Ratio, 5m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0;
							num3 = 22;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_246328409f6a4d9abcf76087939a00ae == 0)
							{
								num3 = 1;
							}
							continue;
						case 9:
							num6 = obj2.$VB$Local_i;
							num3 = 7;
							continue;
						case 11:
							count = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I15-0 == null) ? (_Closure$__.$I15-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num7 = 1;
								bool result2 = default;
								while (true)
								{
									int num8 = num7;
									while (true)
									{
										switch (num8)
										{
										default:
											if (num7 == 990)
											{
												goto end_IL_0014;
											}
											goto case 0;
										case 0:
										case 2:
											return result2;
										case 1:
											result2 = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
											num8 = 0;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5e0c81ae8a9647dcb11a784af88818d1 != 0)
											{
												num8 = 5;
											}
											break;
										}
										continue;
										end_IL_0014:
										break;
									}
								}
							}) : _Closure$__.$I15-0).ToList().Count;
							num3 = 10;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_80f316b832c549deb3b96f2039c33127 != 0)
							{
								num3 = 2;
							}
							continue;
						case 10:
							source = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I15-1 == null) ? (_Closure$__.$I15-1 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num7 = 2;
								bool result2 = default;
								while (true)
								{
									int num8 = num7;
									while (true)
									{
										switch (num8)
										{
										default:
											goto IL_0025;
										case 2:
											result2 = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.X;
											num8 = 1;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_fe3d6d5eb03f4f5f86823afbaa74dd08 == 0)
											{
												num8 = 1;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0087;
										IL_0025:
										if (num7 == 990)
										{
											break;
										}
										goto IL_0087;
										IL_0087:
										return result2;
									}
								}
							}) : _Closure$__.$I15-1).ToList();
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
	}

	public static int Return_Mode_Limit_Y()
	{
		int num = 7;
		checked
		{
			_Closure$__16-0 obj = default;
			double num5 = default;
			int result = default;
			int num4 = default;
			int num6 = default;
			int count = default;
			decimal mass_Ratio = default;
			List<kcs_common.clsSYS_TYPE.cSTR_Mode_Info> source = default;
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
								goto case 3;
							}
							goto case 13;
						case 8:
							obj.$VB$Local_i++;
							num = 11;
							break;
						case 15:
							obj = new _Closure$__16-0(obj);
							num3 = 21;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_55783360ae41487fb01511bfb5db5b2f == 0)
							{
								num3 = 21;
							}
							continue;
						case 0:
							num5 = 0.0;
							num3 = 15;
							continue;
						case 3:
						case 12:
						case 18:
							result = num4;
							num3 = 20;
							continue;
						case 21:
						{
							_Closure$__16-0 obj2 = obj;
							num6 = count;
							obj2.$VB$Local_i = 1;
							num3 = 1;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						case 16:
							num5 += Pf9rIcMBbvHGPriA89K.a2IMAhKXy5(mass_Ratio, Pf9rIcMBbvHGPriA89K.yJLMTNDbFC);
							num3 = 9;
							continue;
						case 14:
							mass_Ratio = source.Where(obj._Lambda$__2).First().Mass_Ratio;
							num3 = 16;
							continue;
						case 5:
							if (!flag2)
							{
								num = 28;
								break;
							}
							goto case 2;
						case 2:
							num4 = obj.$VB$Local_i - 1;
							num3 = 3;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_5a63616457d04493a090743e6cd984d2 != 0)
							{
								num3 = 4;
							}
							continue;
						case 10:
						case 20:
							return result;
						case 17:
							if (flag)
							{
								num = 4;
								break;
							}
							goto case 8;
						case 19:
							num4 = count;
							num3 = 20;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_b01903c93ddd45e3b820a98d3d5d110b == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
						case 11:
							if (obj.$VB$Local_i > num6)
							{
								num3 = 18;
								continue;
							}
							goto case 14;
						case 13:
							flag = num5 >= 90.0;
							num3 = 18;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_6faf29c64c974880a2c8f27709b908a8 != 0)
							{
								num3 = 17;
							}
							continue;
						case 9:
							flag2 = qgeFBnwOMjUiYwnybUD.a2IMAhKXy5(mass_Ratio, 5m, qgeFBnwOMjUiYwnybUD.zQdwA9oUix) <= 0;
							num = 5;
							break;
						case 4:
							num4 = obj.$VB$Local_i;
							num3 = 12;
							continue;
						case 7:
							count = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where((_Closure$__.$I16-0 == null) ? (_Closure$__.$I16-0 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num7 = 2;
								bool result2 = default;
								while (true)
								{
									int num8 = num7;
									while (true)
									{
										switch (num8)
										{
										default:
											if (num7 == 990)
											{
												break;
											}
											goto case 2;
										case 2:
											result2 = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num8 = 1;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_178f8207b4514341a032bc8eb1342574 == 0)
											{
												num8 = 1;
											}
											continue;
										case 0:
										case 1:
											return result2;
										}
										break;
									}
								}
							}) : _Closure$__.$I16-0).ToList().Count;
							num3 = 6;
							if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f1614d7c7e6749d589af05c07d84a272 == 0)
							{
								num3 = 18;
							}
							continue;
						case 6:
							source = kcs_common.clsSYS_TYPE.Data_Mode_Info.Where([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Mode_Info X) =>
							{
								int num7 = 2;
								bool result2 = default;
								while (true)
								{
									int num8 = num7;
									while (true)
									{
										switch (num8)
										{
										default:
											goto IL_0025;
										case 2:
											result2 = X.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
											num8 = 1;
											if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9ec34aa28b824097bb04b97a72cf786b != 0)
											{
												num8 = 4;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0063;
										IL_0025:
										if (num7 == 990)
										{
											break;
										}
										goto IL_0063;
										IL_0063:
										return result2;
									}
								}
							}).ToList();
							num = 19;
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
	}

	private static void Export_Tinh_Deu_Dan(int rowId, EqlExcelWorkbook excel_object)
	{
		int num = 2;
		do
		{
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 2:
					excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x39CB2993 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_a8cbbfb863c64346bfaf20e80aac45e3), rowId, oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x356080E4 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_e979f86d24b443c484d18afa8f7064e8));
					num2 = 1;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_97762fe2c96f485ab539132782a3e7b9 != 0)
					{
						num2 = 6;
					}
					continue;
				case 0:
					return;
				case 1:
					excel_object.Set_Cell_Value(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x1E673D21 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_03b4931334c542ab859cc953c92738bb), rowId, TEXT_TINH_DEU_DAN());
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
		while (num == 990);
	}

	public static string TEXT_TINH_DEU_DAN()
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
					result = f2USGHwITfZZJ8vWLts.a2IMAhKXy5(oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3852838 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_652718453af2435f971874d64c44ff51), molSYS_VAR.SYS_General.H_Deudantheomatdung ? oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x3C948DF ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_f5b24db77c604927b4c6791f398aa5b7) : oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x58FC476A ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_c488a9f5b85240449ebf47ef709126fc), oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x52096CD1 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_9f98c0f835634307bd118b6568f50285), molSYS_VAR.SYS_General.I_Deudantheomatbang ? oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x6033F3C0 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_727a9d69a74141748dd8c564832171c8) : oMu6jVbdhHEH79DDhU.iX38Xvt6D(0x36C6D7C5 ^ <Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_d19c230c6e664b5881dacee9acefaa24), f2USGHwITfZZJ8vWLts.SJGwre6AZg);
					num2 = 0;
					if (<Module>{5626c224-45ba-481a-b58f-5864a4bd6459}.m_c6c4e3589b104f709d0630edfe2613d6.m_527f6d67963c43779929473f7536040b == 0)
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

	static molFunc_File()
	{
		oMu6jVbdhHEH79DDhU.n8kD0qL3P();
	}

	internal static bool ulJYIOM8wFpAswK2XVg9()
	{
		return cbr0iXM8Mykdf2yXR6Xb == null;
	}

	internal static molFunc_File tkt2qRM857LKl7ssAumQ()
	{
		return cbr0iXM8Mykdf2yXR6Xb;
	}
}
