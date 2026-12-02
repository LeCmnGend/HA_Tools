using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class KCS_StoryEditor_Service
{
	public delegate void Edit_DoneEventHandler();

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I17_002D1;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I20_002D1;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I21_002D1;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I22_002D0;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, string> _0024I22_002D2;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, string> _0024I23_002D2;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I24_002D1;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I24_002D2;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I25_002D0;

		public static Func<clsSYS_TYPE.cSTR_Story_byLevel, int> _0024I26_002D0;

		internal static _Closure_0024__ Dap1t2wCwjS3BLYOkR2S;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 3;
							continue;
						case 0:
							_0024I = new _Closure_0024__();
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
							{
								num3 = 2;
							}
							continue;
						case 1:
							break;
						case 2:
							return;
						case 3:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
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
				DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
				{
					num = 2;
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__17_002D1(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num2 = 6;
						}
						continue;
					case 0:
					case 1:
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
					return level;
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__20_002D1(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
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

		[SpecialName]
		internal int _Lambda_0024__21_002D1(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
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
		internal int _Lambda_0024__22_002D0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 1:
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
					return level;
				}
			}
		}

		[SpecialName]
		internal string _Lambda_0024__22_002D2(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return label;
					case 1:
						label = x.label;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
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
		internal string _Lambda_0024__23_002D2(clsSYS_TYPE.cSTR_Story_byLevel x)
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
					case 1:
						label = x.label;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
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
					return label;
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__24_002D1(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num2 = 6;
						}
						continue;
					case 0:
					case 1:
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
					return level;
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__24_002D2(clsSYS_TYPE.cSTR_Story_byLevel x)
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__25_002D0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						goto IL_0025;
					case 0:
					case 2:
						return level;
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
					level = x.level;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
					{
						num2 = 3;
					}
				}
			}
		}

		[SpecialName]
		internal int _Lambda_0024__26_002D0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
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

		internal static bool IJVOJEwCoTf9lqTvTImm()
		{
			return Dap1t2wCwjS3BLYOkR2S == null;
		}

		internal static _Closure_0024__ WS1nOawCIA7xMmwyTieU()
		{
			return Dap1t2wCwjS3BLYOkR2S;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__14_002D0
	{
		public int _0024VB_0024Local_id;

		private static _Closure_0024__14_002D0 xQ1MHmwCh59YtDAnlSwO;

		public _Closure_0024__14_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = x.id == _0024VB_0024Local_id;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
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

		static _Closure_0024__14_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool WYk6wswC9uEMKx4YMEft()
		{
			return xQ1MHmwCh59YtDAnlSwO == null;
		}

		internal static _Closure_0024__14_002D0 G9EmcswCjHD1RRgUqlo3()
		{
			return xQ1MHmwCh59YtDAnlSwO;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__15_002D0
	{
		public string _0024VB_0024Local_label;

		internal static _Closure_0024__15_002D0 Iudc91wC5QMsOgSWK6vQ;

		public _Closure_0024__15_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 3;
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

		[SpecialName]
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
					result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.label, _0024VB_0024Local_label, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		static _Closure_0024__15_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool B2bsyswCH2vfYsls0lLX()
		{
			return Iudc91wC5QMsOgSWK6vQ == null;
		}

		internal static _Closure_0024__15_002D0 aB9KIWwCNdcnLyFe3AQ8()
		{
			return Iudc91wC5QMsOgSWK6vQ;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__17_002D0
	{
		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_xobject;

		private static _Closure_0024__17_002D0 VqpUwvwC1BHpvWRUy8Ol;

		public _Closure_0024__17_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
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
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = x.level > _0024VB_0024Local_xobject.level;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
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

		static _Closure_0024__17_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool jJ5qC2wCZbiPF9tkCfNf()
		{
			return VqpUwvwC1BHpvWRUy8Ol == null;
		}

		internal static _Closure_0024__17_002D0 iVQ9NNwCxIRq0ykxgaZd()
		{
			return VqpUwvwC1BHpvWRUy8Ol;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__19_002D0
	{
		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_xobject;

		public Func<clsSYS_TYPE.cSTR_Story_byLevel, bool> _0024I0;

		private static _Closure_0024__19_002D0 sQcOKUwC4oXeyRdF6bXM;

		public _Closure_0024__19_002D0(_Closure_0024__19_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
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
						break;
					}
					return;
				case 1:
					if (arg0 != null)
					{
						num = 2;
						break;
					}
					return;
				case 2:
					_0024VB_0024Local_xobject = arg0._0024VB_0024Local_xobject;
					num = 8;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
					{
						num = 0;
					}
					break;
				case 0:
					return;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = x.level > _0024VB_0024Local_xobject.level;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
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
					return result;
				}
			}
		}

		static _Closure_0024__19_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Y6HHeRwC7y4Ry4G11RrJ()
		{
			return sQcOKUwC4oXeyRdF6bXM == null;
		}

		internal static _Closure_0024__19_002D0 bg71YjwCyU0r9iSPgXlB()
		{
			return sQcOKUwC4oXeyRdF6bXM;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__20_002D0
	{
		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_xobject;

		private static _Closure_0024__20_002D0 lYDPLwwCiwr03kmnhnln;

		public _Closure_0024__20_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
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
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = x.level < _0024VB_0024Local_xobject.level;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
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

		static _Closure_0024__20_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool svvaN9wCrqWfN33fN1vo()
		{
			return lYDPLwwCiwr03kmnhnln == null;
		}

		internal static _Closure_0024__20_002D0 ntA01CwCksooIgsMlZrx()
		{
			return lYDPLwwCiwr03kmnhnln;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__21_002D0
	{
		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_xobject;

		internal static _Closure_0024__21_002D0 YsMKj1wC3829DQfZ8QXl;

		public _Closure_0024__21_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 != 0)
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
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = x.level > _0024VB_0024Local_xobject.level;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0091;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0091;
					IL_0091:
					return result;
				}
			}
		}

		static _Closure_0024__21_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool NxqqbgwCuNN3R4cTWtxQ()
		{
			return YsMKj1wC3829DQfZ8QXl == null;
		}

		internal static _Closure_0024__21_002D0 cwAV9XwCCXU0e4dBIOSo()
		{
			return YsMKj1wC3829DQfZ8QXl;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__22_002D0
	{
		public decimal _0024VB_0024Local_max_level;

		internal static _Closure_0024__22_002D0 HxyYoHwCBUccLoiAZP4Q;

		public _Closure_0024__22_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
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
		internal bool _Lambda_0024__1(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(new decimal(x.level), _0024VB_0024Local_max_level, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) < 0;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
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
					return result;
				}
			}
		}

		static _Closure_0024__22_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool oco2C3wCbriayDeAOyux()
		{
			return HxyYoHwCBUccLoiAZP4Q == null;
		}

		internal static _Closure_0024__22_002D0 ktVjGhwC2ZaFQnPfaYUm()
		{
			return HxyYoHwCBUccLoiAZP4Q;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__23_002D0
	{
		public string _0024VB_0024Local_base_level;

		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_xobject;

		internal static _Closure_0024__23_002D0 Hiqx8lwCKAF1cWeslkt2;

		public _Closure_0024__23_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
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
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(x.label, _0024VB_0024Local_base_level, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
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
		internal bool _Lambda_0024__1(clsSYS_TYPE.cSTR_Story_byLevel x)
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
					result = x.level > _0024VB_0024Local_xobject.level;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
					{
						num2 = 0;
					}
				}
			}
		}

		static _Closure_0024__23_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool CbdAduwCp46OlqmSweMU()
		{
			return Hiqx8lwCKAF1cWeslkt2 == null;
		}

		internal static _Closure_0024__23_002D0 hlKey4wCVqyR5OTsJTxL()
		{
			return Hiqx8lwCKAF1cWeslkt2;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__24_002D0
	{
		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_base_level;

		public clsSYS_TYPE.cSTR_Story_byLevel _0024VB_0024Local_top_level;

		private static _Closure_0024__24_002D0 Jl1qE3wCnCD1uf6Aog2f;

		public _Closure_0024__24_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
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
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_Story_byLevel x)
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
					result = (x.level >= _0024VB_0024Local_base_level.level) & (x.level < _0024VB_0024Local_top_level.level);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
					{
						num2 = 3;
					}
				}
			}
		}

		static _Closure_0024__24_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool goN6tUwC0Q6b9EXv6sMR()
		{
			return Jl1qE3wCnCD1uf6Aog2f == null;
		}

		internal static _Closure_0024__24_002D0 ViEOyRwCc2rIsFH9y3KZ()
		{
			return Jl1qE3wCnCD1uf6Aog2f;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Edit_DoneEventHandler Edit_DoneEvent;

	internal static KCS_StoryEditor_Service f4WPcxwyvreU7DNuxgVf;

	public static List<clsSYS_TYPE.cSTR_Story_byLevel> story_data { get; set; }

	public static event Edit_DoneEventHandler Edit_Done
	{
		[CompilerGenerated]
		add
		{
			int num = 3;
			Edit_DoneEventHandler value2 = default;
			Edit_DoneEventHandler edit_DoneEventHandler2 = default;
			Edit_DoneEventHandler edit_DoneEventHandler = default;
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
								goto case 1;
							}
							value2 = (Edit_DoneEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(edit_DoneEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							continue;
						case 4:
							edit_DoneEventHandler = Interlocked.CompareExchange(ref Edit_DoneEvent, value2, edit_DoneEventHandler2);
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							return;
						case 2:
							break;
						case 3:
							edit_DoneEventHandler = Edit_DoneEvent;
							num3 = 2;
							continue;
						case 1:
							if ((object)edit_DoneEventHandler == edit_DoneEventHandler2)
							{
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
								{
									num3 = 0;
								}
								continue;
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
				edit_DoneEventHandler2 = edit_DoneEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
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
								goto case 1;
							}
							edit_DoneEventHandler = Interlocked.CompareExchange(ref Edit_DoneEvent, value2, edit_DoneEventHandler2);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							edit_DoneEventHandler = Edit_DoneEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							break;
						case 1:
							edit_DoneEventHandler2 = edit_DoneEventHandler;
							num3 = 3;
							continue;
						case 4:
							return;
						case 0:
							if ((object)edit_DoneEventHandler == edit_DoneEventHandler2)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 1;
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
				value2 = (Edit_DoneEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(edit_DoneEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 11;
			}
		}
	}

	static KCS_StoryEditor_Service()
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num3 = 2;
						continue;
					case 0:
						story_data = new List<clsSYS_TYPE.cSTR_Story_byLevel>();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 9;
						}
						continue;
					case 3:
						break;
					case 2:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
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
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
			{
				num = 10;
			}
		}
	}

	public KCS_StoryEditor_Service()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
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

	public static void Set_StoryData(List<clsSYS_TYPE.cSTR_Story_byLevel> _story_data)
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
					story_data = _story_data;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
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

	public static void Open_Editor(bool isTopMost = false)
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
					KCS_WindowManager.Show<vStory_Editor_v2>(isTopMost);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
					{
						num2 = 6;
					}
					continue;
				}
				break;
			}
		}
		while (num == 989);
	}

	public static void RaiseEvent_EditDone()
	{
		int num = 1;
		Edit_DoneEventHandler edit_DoneEvent = default;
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 0:
						if (edit_DoneEvent != null)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 2;
							}
							continue;
						}
						return;
					case 2:
						break;
					case 1:
						edit_DoneEvent = Edit_DoneEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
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
			edit_DoneEvent();
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
			{
				num = 9;
			}
		}
	}

	public static clsSYS_TYPE.cSTR_Story_byLevel Select_by_ID(int id)
	{
		int num = 2;
		_Closure_0024__14_002D0 obj = default;
		clsSYS_TYPE.cSTR_Story_byLevel result = default;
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
							break;
						}
						goto IL_0037;
					case 2:
						obj = new _Closure_0024__14_002D0();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num3 = 5;
						}
						continue;
					case 1:
						obj._0024VB_0024Local_id = id;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						goto end_IL_0010;
					case 3:
						break;
					}
					goto IL_00bb;
					IL_0037:
					if (num2 == 991)
					{
						break;
					}
					goto IL_00bb;
					IL_00bb:
					return result;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = story_data.FirstOrDefault(obj._Lambda_0024__0);
			num = 10;
		}
	}

	public static clsSYS_TYPE.cSTR_Story_byLevel Select_by_Label(string label)
	{
		int num = 3;
		_Closure_0024__15_002D0 obj = default;
		clsSYS_TYPE.cSTR_Story_byLevel result = default;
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
						obj._0024VB_0024Local_label = label;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						result = story_data.FirstOrDefault(obj._Lambda_0024__0);
						num = 2;
						break;
					case 0:
					case 2:
						return result;
					case 3:
						obj = new _Closure_0024__15_002D0();
						num = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num = 3;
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

	public static int Get_StoryLevel(int level_id)
	{
		int num = 5;
		bool flag = default;
		int result = default;
		clsSYS_TYPE.cSTR_Story_byLevel cSTR_Story_byLevel = default;
		decimal num4 = default;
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
						if (flag)
						{
							num3 = 2;
							continue;
						}
						goto case 3;
					case 0:
					case 1:
						return result;
					case 5:
						cSTR_Story_byLevel = Select_by_ID(level_id);
						num3 = 4;
						continue;
					case 3:
						result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(num4, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						num4 = new decimal(cSTR_Story_byLevel.level);
						num3 = 3;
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
			flag = cSTR_Story_byLevel != null;
			num = 12;
		}
	}

	public static int Get_TopLevel(int level_id)
	{
		int num = 2;
		bool flag = default;
		clsSYS_TYPE.cSTR_Story_byLevel cSTR_Story_byLevel = default;
		int level = default;
		_Closure_0024__17_002D0 obj = default;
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
						goto case 4;
					case 7:
						flag = cSTR_Story_byLevel != null;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						level = obj._0024VB_0024Local_xobject.level;
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
						{
							num3 = 3;
						}
						continue;
					case 2:
						obj = new _Closure_0024__17_002D0();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 16;
						}
						continue;
					case 0:
					case 3:
					case 6:
						return level;
					case 5:
						level = cSTR_Story_byLevel.level;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						obj._0024VB_0024Local_xobject = Select_by_ID(level_id);
						num3 = 8;
						continue;
					case 9:
						if (!flag)
						{
							break;
						}
						goto case 5;
					case 8:
						cSTR_Story_byLevel = story_data.Where(obj._Lambda_0024__0).OrderBy([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
						{
							int num4 = 2;
							int level2 = default;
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
										level2 = x.level;
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num5 = 6;
										}
										continue;
									case 0:
									case 1:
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
									return level2;
								}
							}
						}).FirstOrDefault();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
						{
							num3 = 12;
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
			num = 16;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
			{
				num = 5;
			}
		}
	}

	public static int Get_StoryHeight(int level_id)
	{
		int num = 1;
		int result = default;
		int num4 = default;
		clsSYS_TYPE.cSTR_Story_byLevel cSTR_Story_byLevel = default;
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
							result = num4;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 5;
							}
							continue;
						}
						goto end_IL_0014;
					case 1:
						cSTR_Story_byLevel = Select_by_ID(level_id);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
					case 3:
						return result;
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
			while (num2 == 991);
			num4 = checked(Get_TopLevel(level_id) - cSTR_Story_byLevel.level);
			num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
			{
				num = 10;
			}
		}
	}

	public static void Set_StoryHeight(int level_id, decimal new_height)
	{
		int num = 1;
		decimal num6 = default;
		_Closure_0024__19_002D0 obj = default;
		List<clsSYS_TYPE.cSTR_Story_byLevel>.Enumerator enumerator = default;
		int num5 = default;
		bool flag = default;
		int num8 = default;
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
							num6 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(new_height, new decimal(Get_StoryHeight(level_id)), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
							num3 = 2;
							continue;
						}
						goto end_IL_0014;
					case 0:
						break;
					case 3:
						return;
					case 1:
						obj = new _Closure_0024__19_002D0(obj);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						try
						{
							enumerator = story_data.Where(obj._Lambda_0024__0).ToList().GetEnumerator();
							int num4 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num4 = 5;
							}
							while (true)
							{
								switch (num4)
								{
								case 2:
									return;
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_013c;
										}
										goto case 3;
									}
									if (!flag)
									{
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
										{
											num4 = 2;
										}
										break;
									}
									goto case 4;
								case 0:
								case 1:
									flag = enumerator.MoveNext();
									num5 = 12;
									goto IL_013c;
								case 4:
									obj._0024VB_0024Local_xobject = enumerator.Current;
									num4 = 3;
									break;
								case 3:
									{
										clsSYS_TYPE.cSTR_Story_byLevel cSTR_Story_byLevel;
										(cSTR_Story_byLevel = obj._0024VB_0024Local_xobject).level = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(new decimal(cSTR_Story_byLevel.level), num6, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
										{
											num4 = 9;
										}
										break;
									}
									IL_013c:
									num4 = num5;
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
							{
								num7 = 5;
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
			obj._0024VB_0024Local_xobject = Select_by_ID(level_id);
			num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
			{
				num = 10;
			}
		}
	}

	public static clsSYS_TYPE.cSTR_Story_byLevel Get_PreLevel(int level_id)
	{
		int num = 1;
		clsSYS_TYPE.cSTR_Story_byLevel result = default;
		_Closure_0024__20_002D0 obj = default;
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
						result = story_data.Where(obj._Lambda_0024__0).OrderByDescending([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
						{
							int num4 = 2;
							int level = default;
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
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 1:
										return level;
									case 2:
										level = x.level;
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
										{
											num5 = 2;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}).FirstOrDefault();
						num3 = 3;
						continue;
					case 2:
					case 3:
						return result;
					case 0:
						break;
					case 1:
						obj = new _Closure_0024__20_002D0();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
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
			obj._0024VB_0024Local_xobject = Select_by_ID(level_id);
			num = 10;
		}
	}

	public static clsSYS_TYPE.cSTR_Story_byLevel Get_NextLevel(int level_id)
	{
		int num = 3;
		clsSYS_TYPE.cSTR_Story_byLevel result = default;
		_Closure_0024__21_002D0 obj = default;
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
						goto case 0;
					case 0:
						return result;
					case 3:
						obj = new _Closure_0024__21_002D0();
						num3 = 2;
						continue;
					case 2:
						obj._0024VB_0024Local_xobject = Select_by_ID(level_id);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 1;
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
			result = story_data.Where(obj._Lambda_0024__0).OrderBy((_Closure_0024__._0024I21_002D1 == null) ? (_Closure_0024__._0024I21_002D1 = [SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
			{
				int num4 = 2;
				int level = default;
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
								goto end_IL_0014;
							}
							goto case 0;
						case 0:
						case 1:
							return level;
						case 2:
							level = x.level;
							num5 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
							{
								num5 = 1;
							}
							break;
						}
						continue;
						end_IL_0014:
						break;
					}
				}
			}) : _Closure_0024__._0024I21_002D1).FirstOrDefault();
			num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
			{
				num = 10;
			}
		}
	}

	public static List<string> Get_BaseLevel_LabelList()
	{
		int num = 2;
		_Closure_0024__22_002D0 obj = default;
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
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						obj._0024VB_0024Local_max_level = new decimal(story_data.Max((_Closure_0024__._0024I22_002D0 == null) ? (_Closure_0024__._0024I22_002D0 = [SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
						{
							int num4 = 2;
							int level = default;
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
										level = x.level;
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
										{
											num5 = 0;
										}
										continue;
									case 0:
									case 1:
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
									return level;
								}
							}
						}) : _Closure_0024__._0024I22_002D0));
						num3 = 3;
						continue;
					case 0:
					case 1:
						return result;
					case 2:
						break;
					case 3:
						result = story_data.Where(obj._Lambda_0024__1).Select([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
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
										if (num4 == 990)
										{
											goto end_IL_0014;
										}
										goto case 0;
									case 0:
									case 2:
										return label;
									case 1:
										label = x.label;
										num5 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
										{
											num5 = 0;
										}
										break;
									}
									continue;
									end_IL_0014:
									break;
								}
							}
						}).ToList();
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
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
			obj = new _Closure_0024__22_002D0();
			num = 10;
		}
	}

	public static List<string> Get_TopLevel_LabelList(string base_level)
	{
		int num = 4;
		_Closure_0024__23_002D0 obj = default;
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
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						obj._0024VB_0024Local_base_level = base_level;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 10;
						}
						continue;
					case 0:
						obj._0024VB_0024Local_xobject = story_data.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 3;
						continue;
					case 1:
					case 2:
						return result;
					case 4:
						break;
					case 3:
						result = story_data.Where(obj._Lambda_0024__1).Select([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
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
									case 1:
										label = x.label;
										num5 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num5 = 0;
										}
										continue;
									case 0:
									case 2:
										break;
									}
									goto IL_0060;
									IL_0025:
									if (num4 == 990)
									{
										break;
									}
									goto IL_0060;
									IL_0060:
									return label;
								}
							}
						}).ToList();
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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
			obj = new _Closure_0024__23_002D0();
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
			{
				num = 3;
			}
		}
	}

	public static List<int> Get_Story_IDList(int base_level_id, int top_level_id)
	{
		int num = 4;
		_Closure_0024__24_002D0 obj = default;
		List<int> result = default;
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
							goto case 1;
						}
						obj._0024VB_0024Local_top_level = Select_by_ID(top_level_id);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						break;
					case 4:
						obj = new _Closure_0024__24_002D0();
						num3 = 3;
						continue;
					case 1:
					case 2:
						return result;
					case 0:
						result = story_data.Where(obj._Lambda_0024__0).OrderBy([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
						{
							int num4 = 2;
							int level = default;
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
										level = x.level;
										num5 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
										{
											num5 = 6;
										}
										continue;
									case 0:
									case 1:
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
									return level;
								}
							}
						}).Select([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
						{
							int num4 = 1;
							int id = default;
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
										return id;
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
									id = x.id;
									num5 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
									{
										num5 = 0;
									}
								}
							}
						})
							.ToList();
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
			obj._0024VB_0024Local_base_level = Select_by_ID(base_level_id);
			num = 11;
		}
	}

	public static clsSYS_TYPE.cSTR_Story_byLevel Get_First_Level()
	{
		int num = 2;
		clsSYS_TYPE.cSTR_Story_byLevel result = default;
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
					result = story_data.OrderBy((_Closure_0024__._0024I25_002D0 == null) ? (_Closure_0024__._0024I25_002D0 = [SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
					{
						int num3 = 1;
						int level = default;
						while (true)
						{
							int num4 = num3;
							while (true)
							{
								switch (num4)
								{
								default:
									goto IL_0025;
								case 0:
								case 2:
									return level;
								case 1:
									break;
								}
								goto IL_005f;
								IL_0025:
								if (num3 == 990)
								{
									break;
								}
								goto IL_005f;
								IL_005f:
								level = x.level;
								num4 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
								{
									num4 = 3;
								}
							}
						}
					}) : _Closure_0024__._0024I25_002D0).FirstOrDefault();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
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

	public static clsSYS_TYPE.cSTR_Story_byLevel Get_Last_Level()
	{
		int num = 2;
		clsSYS_TYPE.cSTR_Story_byLevel result = default;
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
					result = story_data.OrderByDescending([SpecialName] (clsSYS_TYPE.cSTR_Story_byLevel x) =>
					{
						int num3 = 2;
						int level = default;
						while (true)
						{
							int num4 = num3;
							while (true)
							{
								switch (num4)
								{
								default:
									if (num3 == 990)
									{
										goto end_IL_0014;
									}
									goto case 0;
								case 0:
								case 1:
									return level;
								case 2:
									level = x.level;
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num4 = 5;
									}
									break;
								}
								continue;
								end_IL_0014:
								break;
							}
						}
					}).FirstOrDefault();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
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

	internal static bool N3s8qWwyg8bd5vmP2DZg()
	{
		return f4WPcxwyvreU7DNuxgVf == null;
	}

	internal static KCS_StoryEditor_Service TWup76wydSF7VONimWer()
	{
		return f4WPcxwyvreU7DNuxgVf;
	}
}
