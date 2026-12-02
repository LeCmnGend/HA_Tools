using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using kcs_drawingvisual;

namespace kcs_common_wpf;

public class KCS_GridEditor_Service
{
	public delegate void Edit_DoneEventHandler(kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config _khungten_config);

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Grid, decimal> _0024I25_002D1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Grid, decimal> _0024I26_002D1;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Grid, string> _0024I26_002D2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Grid, decimal> _0024I29_002D2;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Point, decimal> _0024I34_002D3;

		public static Func<kcs_common.clsSYS_TYPE.cSTR_Point, decimal> _0024I34_002D4;

		private static _Closure_0024__ GOJjrqwujJnd70Dk7bx8;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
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
			int num = 3;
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
								goto IL_004a;
							default:
								goto end_IL_0010;
							}
							break;
						case 3:
							goto end_IL_0010;
						case 2:
							return;
						case 1:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 7;
							}
							continue;
						case 0:
							{
								_0024I = new _Closure_0024__();
								num3 = 2;
								continue;
							}
							IL_004a:
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 10;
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
		internal decimal _Lambda_0024__25_002D1(kcs_common.clsSYS_TYPE.cSTR_Grid x)
		{
			int num = 1;
			decimal ordinate = default;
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
						ordinate = x.ordinate;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						return ordinate;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal decimal _Lambda_0024__26_002D1(kcs_common.clsSYS_TYPE.cSTR_Grid x)
		{
			int num = 1;
			decimal ordinate = default;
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
						ordinate = x.ordinate;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						return ordinate;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__26_002D2(kcs_common.clsSYS_TYPE.cSTR_Grid x)
		{
			int num = 1;
			string label = default;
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
						return label;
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
					label = x.label;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		[SpecialName]
		internal decimal _Lambda_0024__29_002D2(kcs_common.clsSYS_TYPE.cSTR_Grid x)
		{
			int num = 1;
			decimal ordinate = default;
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
						ordinate = x.ordinate;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0084;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0084;
					IL_0084:
					return ordinate;
				}
			}
		}

		[SpecialName]
		internal decimal _Lambda_0024__34_002D3(kcs_common.clsSYS_TYPE.cSTR_Point x)
		{
			int num = 2;
			decimal y = default;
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
						return y;
					case 2:
						y = x.Y;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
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
		internal decimal _Lambda_0024__34_002D4(kcs_common.clsSYS_TYPE.cSTR_Point x)
		{
			int num = 2;
			decimal x2 = default;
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
						return x2;
					case 2:
						x2 = x.X;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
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

		internal static bool JwaroEwu5tEr6gNscgDj()
		{
			return GOJjrqwujJnd70Dk7bx8 == null;
		}

		internal static _Closure_0024__ R6WT04wuHUBWJInC0Str()
		{
			return GOJjrqwujJnd70Dk7bx8;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__25_002D0
	{
		public kcs_common.clsSYS_TYPE.cSTR_Grid _0024VB_0024Local_xobject;

		internal static _Closure_0024__25_002D0 oWLSYawuNM5dsxr01KLQ;

		public _Closure_0024__25_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = (x.dir == _0024VB_0024Local_xobject.dir) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.ordinate, _0024VB_0024Local_xobject.ordinate, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) < 0);
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_00b0;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00b0;
					IL_00b0:
					return result;
				}
			}
		}

		static _Closure_0024__25_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool QbQf2kwu1y7bweKpqakH()
		{
			return oWLSYawuNM5dsxr01KLQ == null;
		}

		internal static _Closure_0024__25_002D0 hfH4eAwuZShUuj8nrQMU()
		{
			return oWLSYawuNM5dsxr01KLQ;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__26_002D0
	{
		public kcs_common.clsSYS_TYPE.ENUM_Direction _0024VB_0024Local_dir;

		public int _0024VB_0024Local_ordinate;

		private static _Closure_0024__26_002D0 TTmWwKwuxFegIXxWsSH0;

		public _Closure_0024__26_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = (x.dir == _0024VB_0024Local_dir) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.ordinate, new decimal(_0024VB_0024Local_ordinate), M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0) & (P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.label, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0);
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_00a1;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00a1;
					IL_00a1:
					return result;
				}
			}
		}

		static _Closure_0024__26_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool bahdLTwu49BF0PjjBQZ1()
		{
			return TTmWwKwuxFegIXxWsSH0 == null;
		}

		internal static _Closure_0024__26_002D0 wuBZOXwu7eBtd4EE7WPG()
		{
			return TTmWwKwuxFegIXxWsSH0;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__27_002D0
	{
		public int _0024VB_0024Local_id;

		private static _Closure_0024__27_002D0 cQS8oPwuywP1LW785JAP;

		public _Closure_0024__27_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
					result = x.id == _0024VB_0024Local_id;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
					{
						num2 = 7;
					}
				}
			}
		}

		static _Closure_0024__27_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool YioHi1wuikKy41QUhpti()
		{
			return cQS8oPwuywP1LW785JAP == null;
		}

		internal static _Closure_0024__27_002D0 WEtsU3wurmRFNQy6BAr9()
		{
			return cQS8oPwuywP1LW785JAP;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__28_002D0
	{
		public string _0024VB_0024Local_label;

		internal static _Closure_0024__28_002D0 YKTnnYwukCHtfYRSGfPT;

		public _Closure_0024__28_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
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
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.label, _0024VB_0024Local_label, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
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

		static _Closure_0024__28_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool M9B9lawu30fKthC12U1O()
		{
			return YKTnnYwukCHtfYRSGfPT == null;
		}

		internal static _Closure_0024__28_002D0 w9tU9LwuuXCcVWwfxRIW()
		{
			return YKTnnYwukCHtfYRSGfPT;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__29_002D0
	{
		public int _0024VB_0024Local_id;

		public kcs_common.clsSYS_TYPE.cSTR_Grid _0024VB_0024Local_xobject;

		private static _Closure_0024__29_002D0 eY8VogwuCl3Rj91RetDp;

		public _Closure_0024__29_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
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
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = x.id == _0024VB_0024Local_id;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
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
		internal bool _Lambda_0024__1(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
					result = (x.dir == _0024VB_0024Local_xobject.dir) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.ordinate, _0024VB_0024Local_xobject.ordinate, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0);
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
					{
						num2 = 1;
					}
				}
			}
		}

		static _Closure_0024__29_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool nh2gqCwuBx4dO2m4qoFK()
		{
			return eY8VogwuCl3Rj91RetDp == null;
		}

		internal static _Closure_0024__29_002D0 XgOSYTwubixrc5lkn1cg()
		{
			return eY8VogwuCl3Rj91RetDp;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__30_002D0
	{
		public int _0024VB_0024Local_id;

		internal static _Closure_0024__30_002D0 jZ4ngYwu2KeWxYISjfpc;

		public _Closure_0024__30_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = x.id == _0024VB_0024Local_id;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num2 = 1;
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

		static _Closure_0024__30_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool LPFvrGwuK9mDB6HCW3EX()
		{
			return jZ4ngYwu2KeWxYISjfpc == null;
		}

		internal static _Closure_0024__30_002D0 GqxHNIwupIprZN3tB4OT()
		{
			return jZ4ngYwu2KeWxYISjfpc;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__34_002D0
	{
		public kcs_common.clsSYS_TYPE.cSTR_Grid _0024VB_0024Local_xline;

		public _Closure_0024__34_002D1 _0024VB_0024NonLocal__0024VB_0024Closure_2;

		public Func<kcs_common.clsSYS_TYPE.cSTR_Grid, bool> _0024I0;

		public Func<kcs_common.clsSYS_TYPE.cSTR_Grid, kcs_common.clsSYS_TYPE.cSTR_Point> _0024I1;

		private static _Closure_0024__34_002D0 Bcm9sdwuVnr93GlQHmHW;

		public _Closure_0024__34_002D0(_Closure_0024__34_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
			{
				num = 2;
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
				case 1:
					return;
				case 0:
					if (arg0 == null)
					{
						num = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num = 1;
						}
						continue;
					}
					break;
				case 3:
					break;
				case 2:
					return;
				}
				_0024VB_0024Local_xline = arg0._0024VB_0024Local_xline;
				num = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
				{
					num = 9;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = (x.id != _0024VB_0024Local_xline.id) & _0024VB_0024Local_xline.Get_Line(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_all_line).Check_GiaoNhau(x.Get_Line(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_all_line));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num2 = 7;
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
		internal kcs_common.clsSYS_TYPE.cSTR_Point _Lambda_0024__1(kcs_common.clsSYS_TYPE.cSTR_Grid x)
		{
			int num = 1;
			kcs_common.clsSYS_TYPE.cSTR_Point result = default;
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
					result = Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(_0024VB_0024Local_xline.Get_Line(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_all_line), x.Get_Line(_0024VB_0024NonLocal__0024VB_0024Closure_2._0024VB_0024Local_all_line));
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		static _Closure_0024__34_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool zc3M4Jwunl4juEprUHKH()
		{
			return Bcm9sdwuVnr93GlQHmHW == null;
		}

		internal static _Closure_0024__34_002D0 qtmpcHwu05ifxIFW3gZP()
		{
			return Bcm9sdwuVnr93GlQHmHW;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__34_002D1
	{
		public List<kcs_common.clsSYS_TYPE.cSTR_Grid> _0024VB_0024Local_all_line;

		internal static _Closure_0024__34_002D1 YoLSrlwucrDSrmf12Wf0;

		public _Closure_0024__34_002D1(_Closure_0024__34_002D1 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
			{
				num = 0;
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
				case 1:
					return;
				case 3:
					_0024VB_0024Local_all_line = arg0._0024VB_0024Local_all_line;
					num = 2;
					break;
				case 2:
					return;
				case 0:
					if (arg0 == null)
					{
						num = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num = 1;
						}
						break;
					}
					goto case 3;
				}
			}
		}

		static _Closure_0024__34_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool qVsDwXwuExMPRF2mhD3g()
		{
			return YoLSrlwucrDSrmf12Wf0 == null;
		}

		internal static _Closure_0024__34_002D1 sdLDCxwuDjSKdRrcRk3b()
		{
			return YoLSrlwucrDSrmf12Wf0;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__34_002D2
	{
		public kcs_common.clsSYS_TYPE.cSTR_Point _0024VB_0024Local_xpoint;

		private static _Closure_0024__34_002D2 f2dv4EwuRBkGYRsnkttw;

		public _Closure_0024__34_002D2(_Closure_0024__34_002D2 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
			{
				num = 4;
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
					_0024VB_0024Local_xpoint = arg0._0024VB_0024Local_xpoint;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
					{
						num = 1;
					}
					continue;
				case 0:
					return;
				case 2:
					break;
				}
				if (arg0 == null)
				{
					break;
				}
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
				{
					num = 7;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__2(kcs_common.clsSYS_TYPE.cSTR_Point x)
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
					result = x.Check_Equals(_0024VB_0024Local_xpoint);
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
					{
						num2 = 0;
					}
				}
			}
		}

		static _Closure_0024__34_002D2()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool vVGZ6pwuYwBCbEKbl2oF()
		{
			return f2dv4EwuRBkGYRsnkttw == null;
		}

		internal static _Closure_0024__34_002D2 pyDKRQwumRqeeqf9fD6m()
		{
			return f2dv4EwuRBkGYRsnkttw;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__35_002D0
	{
		public int _0024VB_0024Local_grid_id;

		internal static _Closure_0024__35_002D0 DsF5O2wutCrlpc4o1qat;

		public _Closure_0024__35_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(kcs_common.clsSYS_TYPE.cSTR_Grid x)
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
						result = x.id == _0024VB_0024Local_grid_id;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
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

		static _Closure_0024__35_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool sX8o4dwuq1qp4DwpZcMn()
		{
			return DsF5O2wutCrlpc4o1qat == null;
		}

		internal static _Closure_0024__35_002D0 quMULvwufhYxpH5Wca0H()
		{
			return DsF5O2wutCrlpc4o1qat;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Edit_DoneEventHandler Edit_DoneEvent;

	private static KCS_GridEditor_Service cgcA3JwyEsGwmfNOubJv;

	public static KCS_Database<kcs_common.clsSYS_TYPE.cSTR_Grid> grid_system { get; set; }

	public static kcs_common.clsSYS_TYPE.cSTR_GetKhungTen_Config khungten_config { get; set; }

	public static int draw_scale { get; set; }

	public static event Edit_DoneEventHandler Edit_Done
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Edit_DoneEventHandler edit_DoneEventHandler = default;
			Edit_DoneEventHandler value2 = default;
			Edit_DoneEventHandler edit_DoneEventHandler2 = default;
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
							edit_DoneEventHandler = Interlocked.CompareExchange(ref Edit_DoneEvent, value2, edit_DoneEventHandler2);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
							{
								num3 = 0;
							}
							continue;
						case 3:
							value2 = (Edit_DoneEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(edit_DoneEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num = 11;
							break;
						case 0:
							if ((object)edit_DoneEventHandler == edit_DoneEventHandler2)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
								{
									num3 = 8;
								}
								continue;
							}
							goto case 1;
						case 4:
							return;
						case 2:
							edit_DoneEventHandler = Edit_DoneEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							edit_DoneEventHandler2 = edit_DoneEventHandler;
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
		[CompilerGenerated]
		remove
		{
			int num = 4;
			Edit_DoneEventHandler edit_DoneEventHandler2 = default;
			Edit_DoneEventHandler edit_DoneEventHandler = default;
			Edit_DoneEventHandler value2 = default;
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
								goto end_IL_0014;
							}
							if ((object)edit_DoneEventHandler2 == edit_DoneEventHandler)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
								{
									num3 = 6;
								}
								continue;
							}
							goto case 3;
						case 4:
							edit_DoneEventHandler2 = Edit_DoneEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							edit_DoneEventHandler = edit_DoneEventHandler2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
							{
								num3 = 9;
							}
							continue;
						case 0:
							value2 = (Edit_DoneEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(edit_DoneEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 2;
							continue;
						case 2:
							break;
						case 1:
							return;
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
				edit_DoneEventHandler2 = Interlocked.CompareExchange(ref Edit_DoneEvent, value2, edit_DoneEventHandler);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
				{
					num = 4;
				}
			}
		}
	}

	static KCS_GridEditor_Service()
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
							goto case 3;
						}
						return;
					case 3:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						break;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 3;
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
			grid_system = new KCS_Database<kcs_common.clsSYS_TYPE.cSTR_Grid>();
			num = 10;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
			{
				num = 3;
			}
		}
	}

	public KCS_GridEditor_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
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

	public static void Set_GridData(List<kcs_common.clsSYS_TYPE.cSTR_Grid> _grid_system)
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
					case 3:
						break;
					case 1:
						return;
					case 4:
						if (flag)
						{
							return;
						}
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
						{
							num3 = 12;
						}
						continue;
					case 5:
						flag = _grid_system == null;
						num3 = 4;
						continue;
					case 0:
					case 2:
						grid_system = new KCS_Database<kcs_common.clsSYS_TYPE.cSTR_Grid>();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f != 0)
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
			grid_system.AddRange(_grid_system);
			num = 8;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
			{
				num = 12;
			}
		}
	}

	public static void Create_UniformGridSystem(int X_Num, int X_Space, int Y_Num, int Y_Space)
	{
		int num = 4;
		checked
		{
			string label2 = default;
			string label = default;
			int num8 = default;
			int num4 = default;
			int num6 = default;
			kcs_common.clsSYS_TYPE.cSTR_Grid item = default;
			kcs_common.clsSYS_TYPE.cSTR_Grid item2 = default;
			bool flag = default;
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
							if (num2 != 34)
							{
								if (num2 == 1015)
								{
									goto end_IL_0014;
								}
								goto case 21;
							}
							label2 = kcs_common.clsFunc.AutoLabel_Grid(grid_system.Last().label);
							num3 = 27;
							continue;
						case 5:
							label = kcs_common.clsFunc.AutoLabel_Grid(grid_system.Last().label);
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
							{
								num3 = 26;
							}
							continue;
						case 1:
							num8++;
							num3 = 10;
							continue;
						case 9:
							num4 = 0;
							num3 = 19;
							continue;
						case 4:
							grid_system = new KCS_Database<kcs_common.clsSYS_TYPE.cSTR_Grid>();
							num = 3;
							break;
						case 25:
							grid_system.Add(new kcs_common.clsSYS_TYPE.cSTR_Grid
							{
								dir = kcs_common.clsSYS_TYPE.ENUM_Direction.Y,
								ordinate = 0m,
								label = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116D3402 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f)
							});
							num = 24;
							break;
						case 22:
							num4 += X_Space;
							num = 34;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
							{
								num = 33;
							}
							break;
						case 13:
							num6 = Y_Num - 1;
							num3 = 2;
							continue;
						case 7:
							grid_system.Add(item);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 26;
							}
							continue;
						case 12:
						case 14:
							num4 += Y_Space;
							num3 = 5;
							continue;
						case 6:
							return;
						case 15:
							return;
						case 11:
							num8 = 1;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 24;
							}
							continue;
						case 20:
							grid_system.Add(item2);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 1;
							}
							continue;
						case 21:
							if (flag)
							{
								return;
							}
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 17;
							}
							continue;
						case 27:
							item2 = new kcs_common.clsSYS_TYPE.cSTR_Grid
							{
								dir = kcs_common.clsSYS_TYPE.ENUM_Direction.X,
								ordinate = new decimal(num4),
								label = label2
							};
							num3 = 20;
							continue;
						case 17:
						case 23:
							grid_system.Add(new kcs_common.clsSYS_TYPE.cSTR_Grid
							{
								dir = kcs_common.clsSYS_TYPE.ENUM_Direction.X,
								ordinate = 0m,
								label = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(unchecked(-1104043270) ^ -1237216810 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8)
							});
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 28;
							}
							continue;
						case 16:
							num5++;
							num3 = 8;
							continue;
						case 2:
							num5 = 1;
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num3 = 4;
							}
							continue;
						case 0:
						case 10:
							if (num8 > num7)
							{
								num = 25;
								break;
							}
							goto case 22;
						case 19:
							num7 = X_Num - 1;
							num3 = 11;
							continue;
						case 3:
							flag = (X_Num < 2) | (Y_Num < 2);
							num3 = 21;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
							{
								num3 = 26;
							}
							continue;
						case 26:
							item = new kcs_common.clsSYS_TYPE.cSTR_Grid
							{
								dir = kcs_common.clsSYS_TYPE.ENUM_Direction.Y,
								ordinate = new decimal(num4),
								label = label
							};
							num3 = 7;
							continue;
						case 8:
						case 18:
							if (num5 > num6)
							{
								return;
							}
							num3 = 12;
							continue;
						case 24:
							num4 = 0;
							num3 = 13;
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

	public static void Open_Editor(bool isTopMost = false)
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
				KCS_WindowManager.Show<vGrid_Editor>(isTopMost);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
				{
					num2 = 1;
				}
			}
		}
	}

	public static bool Open_Editor_AsDialog()
	{
		int num = 3;
		bool value = default;
		vGrid_Editor vGrid_Editor2 = default;
		bool? flag = default;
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
						if (num2 != 10 && num2 == 991)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 1:
						return value;
					case 3:
						vGrid_Editor2 = new vGrid_Editor();
						num3 = 2;
						continue;
					case 0:
						break;
					case 2:
						flag = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vGrid_Editor2, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 9;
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
			value = flag.Value;
			num = 10;
		}
	}

	public static void RaiseEvent_EditDone()
	{
		int num = 2;
		Edit_DoneEventHandler edit_DoneEvent = default;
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
						if (edit_DoneEvent == null)
						{
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num3 = 1;
							}
							continue;
						}
						goto case 3;
					case 1:
						return;
					case 2:
						break;
					case 0:
						return;
					case 3:
						edit_DoneEvent(khungten_config);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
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
			edit_DoneEvent = Edit_DoneEvent;
			num = 2;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
			{
				num = 10;
			}
		}
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Grid Select_by_ID(int id)
	{
		int num = 2;
		kcs_common.clsSYS_TYPE.cSTR_Grid result = default;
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
				result = grid_system.Select_by_ID(id);
				num2 = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
				{
					num2 = 7;
				}
			}
		}
	}

	public static int Get_Space(int id)
	{
		int num = 4;
		int result = default;
		_Closure_0024__25_002D0 obj = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid = default;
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
						if (num2 != 15 && num2 == 996)
						{
							goto end_IL_0014;
						}
						goto case 1;
					case 6:
						result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(obj._0024VB_0024Local_xobject.ordinate, cSTR_Grid.ordinate, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num = 8;
						}
						break;
					case 5:
						result = 0;
						num3 = 8;
						continue;
					case 3:
						obj._0024VB_0024Local_xobject = Select_by_ID(id);
						num = 7;
						break;
					case 4:
						obj = new _Closure_0024__25_002D0();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num3 = 7;
						}
						continue;
					case 0:
						flag = cSTR_Grid != null;
						num = 2;
						break;
					case 2:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 5;
					case 1:
					case 8:
						return result;
					case 7:
						cSTR_Grid = grid_system.Where(obj._Lambda_0024__0).OrderByDescending((_Closure_0024__._0024I25_002D1 == null) ? (_Closure_0024__._0024I25_002D1 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Grid x) =>
						{
							int num4 = 1;
							decimal ordinate = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										if (num4 == 990)
										{
											break;
										}
										goto case 1;
									case 1:
										ordinate = x.ordinate;
										num5 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
										{
											num5 = 0;
										}
										continue;
									case 0:
									case 2:
										return ordinate;
									}
									break;
								}
							}
						}) : _Closure_0024__._0024I25_002D1).FirstOrDefault();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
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

	public static List<string> Get_Grid_Label_List(kcs_common.clsSYS_TYPE.ENUM_Direction dir, int ordinate = -99999999)
	{
		int num = 4;
		List<string> list = default;
		_Closure_0024__26_002D0 obj = default;
		List<string> result = default;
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
							goto case 1;
						}
						list = grid_system.Where(obj._Lambda_0024__0).OrderBy((_Closure_0024__._0024I26_002D1 == null) ? (_Closure_0024__._0024I26_002D1 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Grid x) =>
						{
							int num4 = 1;
							decimal ordinate2 = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										if (num4 == 990)
										{
											break;
										}
										goto case 1;
									case 1:
										ordinate2 = x.ordinate;
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
										{
											num5 = 0;
										}
										continue;
									case 0:
									case 2:
										return ordinate2;
									}
									break;
								}
							}
						}) : _Closure_0024__._0024I26_002D1).Select([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Grid x) =>
						{
							int num4 = 1;
							string label = default;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									switch (num5)
									{
									default:
										goto IL_0025;
									case 0:
									case 2:
										return label;
									case 1:
										break;
									}
									goto IL_003b;
									IL_0025:
									if (num4 == 990)
									{
										break;
									}
									goto IL_003b;
									IL_003b:
									label = x.label;
									num5 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
									{
										num5 = 0;
									}
								}
							}
						})
							.ToList();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 6;
						}
						continue;
					case 1:
					case 5:
						return result;
					case 3:
						obj._0024VB_0024Local_dir = dir;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
						{
							num3 = 6;
						}
						continue;
					case 4:
						obj = new _Closure_0024__26_002D0();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						result = list;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 1;
						}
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
			obj._0024VB_0024Local_ordinate = ordinate;
			num = 12;
		}
	}

	public static string Get_Grid_Label_by_ID(int id)
	{
		int num = 7;
		bool flag = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid = default;
		_Closure_0024__27_002D0 obj = default;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						goto case 2;
					case 4:
						if (!flag)
						{
							num3 = 9;
							continue;
						}
						break;
					case 0:
						flag = cSTR_Grid != null;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
						{
							num3 = 4;
						}
						continue;
					case 6:
						obj._0024VB_0024Local_id = id;
						num3 = 3;
						continue;
					case 3:
						cSTR_Grid = grid_system.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
					case 5:
						return result;
					case 1:
						break;
					case 8:
					case 9:
						result = "";
						num3 = 2;
						continue;
					case 7:
						obj = new _Closure_0024__27_002D0();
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
			result = cSTR_Grid.label;
			num = 16;
		}
	}

	public static int Get_Grid_ID_by_Label(string label)
	{
		int num = 4;
		bool flag = default;
		int result = default;
		_Closure_0024__28_002D0 obj = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid = default;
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
						goto case 0;
					case 9:
						if (!flag)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 7;
					case 0:
					case 2:
						return result;
					case 4:
						obj = new _Closure_0024__28_002D0();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 16;
						}
						continue;
					case 7:
						result = cSTR_Grid.id;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num3 = 11;
						}
						continue;
					case 8:
						flag = cSTR_Grid != null;
						num = 9;
						break;
					case 3:
						obj._0024VB_0024Local_label = label;
						num3 = 6;
						continue;
					case 6:
						cSTR_Grid = grid_system.Where(obj._Lambda_0024__0).FirstOrDefault();
						num3 = 8;
						continue;
					case 1:
					case 5:
						result = 0;
						num = 16;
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

	public static int Get_Grid_NextID(int id)
	{
		int num = 7;
		_Closure_0024__29_002D0 obj = default;
		int result = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid = default;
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
						if (num2 != 17)
						{
							if (num2 == 998)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						obj._0024VB_0024Local_xobject = grid_system.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 4;
						continue;
					case 1:
						result = cSTR_Grid.id;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num3 = 8;
						}
						continue;
					case 2:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 7:
						obj = new _Closure_0024__29_002D0();
						num3 = 6;
						continue;
					case 9:
						flag = cSTR_Grid != null;
						num3 = 2;
						continue;
					case 6:
						break;
					case 3:
					case 5:
					case 8:
						return result;
					case 0:
					case 10:
						result = 0;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 5;
						}
						continue;
					case 4:
						cSTR_Grid = grid_system.Where(obj._Lambda_0024__1).OrderBy([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Grid x) =>
						{
							int num4 = 1;
							decimal ordinate = default;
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
										ordinate = x.ordinate;
										num5 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
										{
											num5 = 0;
										}
										continue;
									case 0:
									case 2:
										break;
									}
									goto IL_0084;
									IL_0025:
									if (num4 == 990)
									{
										break;
									}
									goto IL_0084;
									IL_0084:
									return ordinate;
								}
							}
						}).FirstOrDefault();
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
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
			obj._0024VB_0024Local_id = id;
			num = 17;
		}
	}

	public static decimal Get_Grid_Ordinate_by_ID(int id)
	{
		int num = 4;
		decimal result = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid = default;
		bool flag = default;
		_Closure_0024__30_002D0 obj = default;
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
							goto case 5;
						}
						result = cSTR_Grid.ordinate;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 8;
						}
						break;
					case 5:
					case 6:
					case 8:
						return result;
					case 2:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 0;
					case 1:
						flag = cSTR_Grid != null;
						num3 = 2;
						break;
					case 4:
						obj = new _Closure_0024__30_002D0();
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 3;
						}
						break;
					case 7:
						cSTR_Grid = grid_system.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 1;
						}
						break;
					case 0:
						result = 0m;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num3 = 0;
						}
						break;
					case 3:
						obj._0024VB_0024Local_id = id;
						num3 = 7;
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 15;
		}
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Line Get_Bounds_asLine(int draw_scale = 0)
	{
		int num = 1;
		kcs_common.clsSYS_TYPE.cSTR_Line bounds_asLine = default;
		kcs_drawingvisual.clsSYS_TYPE.KCS_DrawingObjectData kCS_DrawingObjectData = default;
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
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 5;
						}
						bounds_asLine = kCS_DrawingObjectData.Get_Bounds_asLine();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
					case 4:
						return bounds_asLine;
					case 3:
						break;
					case 1:
						flag = draw_scale == 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						break;
					case 5:
						draw_scale = kcs_common.clsSYS_TYPE.SYS_Detailing_Config.DrawScale_Plan;
						num3 = 3;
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
			kCS_DrawingObjectData = clsFunc_Render.Render_Grid(draw_scale, isForSelect: false, null, grid_system);
			num = 12;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
			{
				num = 12;
			}
		}
	}

	public static kcs_drawingvisual.clsSYS_TYPE.KCS_DrawingObjectData Render_Grid(int draw_scale = 0, bool isForSelect = false, List<kcs_common.clsSYS_TYPE.cSTR_Point> add_list = null)
	{
		int num = 2;
		bool flag = default;
		kcs_drawingvisual.clsSYS_TYPE.KCS_DrawingObjectData result = default;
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
							goto case 0;
						}
						if (flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						break;
					case 3:
						draw_scale = kcs_common.clsSYS_TYPE.SYS_Detailing_Config.DrawScale_Plan;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 1;
						}
						continue;
					case 0:
					case 4:
						return result;
					case 2:
						goto end_IL_0010;
					case 1:
						break;
					}
					result = clsFunc_Render.Render_Grid(draw_scale, isForSelect, add_list, grid_system.ToList());
					num3 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
					{
						num3 = 0;
					}
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			flag = draw_scale == 0;
			num = 11;
		}
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Get_MappingValue(List<kcs_common.clsSYS_TYPE.cSTR_Line> grid_lines)
	{
		int num = 1;
		kcs_common.clsSYS_TYPE.cSTR_Point result = default;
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
					result = Helper_Math.Return_Mapping_value(grid_system.ToList(), grid_lines);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
					{
						num2 = 0;
					}
					continue;
				case 0:
				case 2:
					break;
				}
				goto IL_008e;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_008e;
				IL_008e:
				return result;
			}
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Point> Get_IntersectionPoints()
	{
		int num = 2;
		List<kcs_common.clsSYS_TYPE.cSTR_Point> result = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Point> list = default;
		_Closure_0024__34_002D1 obj3 = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Grid>.Enumerator enumerator = default;
		int num6 = default;
		_Closure_0024__34_002D0 obj = default;
		bool flag = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Point>.Enumerator enumerator2 = default;
		int num8 = default;
		_Closure_0024__34_002D2 obj2 = default;
		bool flag3 = default;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		bool flag2 = default;
		int num10 = default;
		int num12 = default;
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
						goto case 5;
					case 4:
						result = list;
						num = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
						{
							num = 13;
						}
						break;
					case 1:
						obj3._0024VB_0024Local_all_line = grid_system.ToList();
						num = 3;
						break;
					case 2:
						obj3 = new _Closure_0024__34_002D1(obj3);
						num3 = 1;
						continue;
					case 5:
						return result;
					case 0:
						try
						{
							enumerator = grid_system.ToList().GetEnumerator();
							int num4 = 6;
							while (true)
							{
								int num5;
								switch (num4)
								{
								default:
									if (num6 != 14)
									{
										if (num6 != 994)
										{
											break;
										}
										goto IL_00e4;
									}
									goto end_IL_00e8;
								case 0:
									obj._0024VB_0024Local_xline = enumerator.Current;
									num5 = 2;
									goto IL_00e0;
								case 5:
								case 6:
									flag = enumerator.MoveNext();
									num4 = 4;
									continue;
								case 1:
									obj._0024VB_0024NonLocal__0024VB_0024Closure_2 = obj3;
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num4 = 0;
									}
									continue;
								case 2:
									try
									{
										enumerator2 = grid_system.Where(obj._Lambda_0024__0).Select(obj._Lambda_0024__1).ToList()
											.GetEnumerator();
										int num7 = 4;
										while (true)
										{
											switch (num7)
											{
											default:
												if (num8 != 16)
												{
													if (num8 == 996)
													{
														goto IL_023d;
													}
													goto case 7;
												}
												obj2._0024VB_0024Local_xpoint = enumerator2.Current;
												num7 = 2;
												continue;
											case 7:
												flag3 = cSTR_Point == null;
												num7 = 3;
												continue;
											case 4:
											case 6:
												flag2 = enumerator2.MoveNext();
												num7 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
												{
													num7 = 3;
												}
												continue;
											case 0:
												if (!flag2)
												{
													num7 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
													{
														num7 = 5;
													}
													continue;
												}
												goto case 8;
											case 3:
												if (flag3)
												{
													num7 = 5;
													continue;
												}
												goto case 4;
											case 5:
												list.Add(obj2._0024VB_0024Local_xpoint);
												num7 = 4;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
												{
													num7 = 6;
												}
												continue;
											case 8:
												obj2 = new _Closure_0024__34_002D2(obj2);
												num8 = 16;
												goto IL_023d;
											case 2:
												cSTR_Point = list.FirstOrDefault(obj2._Lambda_0024__2);
												num7 = 7;
												continue;
											case 1:
												break;
												IL_023d:
												num7 = num8;
												continue;
											}
											break;
										}
									}
									finally
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										int num9 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
										{
											num9 = 3;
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
									goto case 5;
								case 4:
									if (flag)
									{
										break;
									}
									num5 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
									{
										num5 = 4;
									}
									goto IL_00e0;
								case 3:
									break;
									IL_00e0:
									num6 = num5;
									goto IL_00e4;
									IL_00e4:
									num4 = num6;
									continue;
								}
								obj = new _Closure_0024__34_002D0(obj);
								num4 = 1;
								continue;
								end_IL_00e8:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num11 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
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
						goto case 6;
					case 3:
						list = new List<kcs_common.clsSYS_TYPE.cSTR_Point>();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 8;
						}
						continue;
					case 6:
						list = list.OrderBy([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Point x) =>
						{
							int num13 = 2;
							decimal y = default;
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
										return y;
									case 2:
										y = x.Y;
										num14 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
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
						}).ThenBy((_Closure_0024__._0024I34_002D4 == null) ? (_Closure_0024__._0024I34_002D4 = [SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Point x) =>
						{
							int num13 = 2;
							decimal x2 = default;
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
										return x2;
									case 2:
										x2 = x.X;
										num14 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
										{
											num14 = 5;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}) : _Closure_0024__._0024I34_002D4).ToList();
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

	public static void Offset_Grid(int grid_id, int offset_value)
	{
		int num = 15;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid2 = default;
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = default;
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = default;
		_Closure_0024__35_002D0 obj = default;
		kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid = default;
		List<kcs_common.clsSYS_TYPE.cSTR_Grid> gridLines = default;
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
						if (num2 != 26)
						{
							if (num2 == 1007)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						return;
					case 7:
					{
						kcs_common.clsSYS_TYPE.cSTR_Grid cSTR_Grid3;
						(cSTR_Grid3 = cSTR_Grid2).ordinate = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Grid3.ordinate, new decimal(offset_value), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
						num3 = 4;
						continue;
					}
					case 11:
						cSTR_Grid2.x2 = cSTR_Line.X2;
						num = 10;
						break;
					case 10:
						cSTR_Grid2.y1 = cSTR_Line.Y1;
						num3 = 19;
						continue;
					case 16:
						cSTR_Grid2.id = 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num3 = 26;
						}
						continue;
					case 8:
						cSTR_Line = Helper_Math.Return_Offset_Line(cSTR_Line2, new decimal(offset_value));
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 3;
						}
						continue;
					case 15:
						obj = new _Closure_0024__35_002D0();
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
						{
							num3 = 24;
						}
						continue;
					case 13:
						cSTR_Line2 = cSTR_Grid.Get_Line(gridLines);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						cSTR_Line2.Chuan_Hoa_Phuong_Chieu();
						num3 = 17;
						continue;
					case 2:
						grid_system.Add(cSTR_Grid2);
						num = 26;
						break;
					case 4:
						cSTR_Grid2.x1 = cSTR_Line.X1;
						num3 = 11;
						continue;
					case 9:
						flag = cSTR_Grid.dir == kcs_common.clsSYS_TYPE.ENUM_Direction.Y;
						num3 = 6;
						continue;
					case 17:
						cSTR_Line = Helper_Math.Return_Offset_Line(cSTR_Line2, new decimal(checked(-offset_value)));
						num3 = 9;
						continue;
					case 12:
						gridLines = grid_system.ToList();
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 18;
						}
						continue;
					case 19:
						cSTR_Grid2.y2 = cSTR_Line.Y2;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 2;
						}
						continue;
					case 3:
					case 5:
						cSTR_Grid2 = clsFunc_JSON.JSON_Make_Copy(cSTR_Grid);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 26;
						}
						continue;
					case 14:
						obj._0024VB_0024Local_grid_id = grid_id;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 21;
						}
						continue;
					case 6:
						if (!flag)
						{
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto case 8;
					case 0:
						cSTR_Grid2.label = "";
						num3 = 7;
						continue;
					case 18:
						cSTR_Grid = grid_system.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 13;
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

	internal static bool oUO4I2wyDrxoCEo7lIs7()
	{
		return cgcA3JwyEsGwmfNOubJv == null;
	}

	internal static KCS_GridEditor_Service zBgpITwyRvM1ZeXqe27R()
	{
		return cgcA3JwyEsGwmfNOubJv;
	}
}
