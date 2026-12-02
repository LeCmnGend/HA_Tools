using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using A5NQMUt5K5EtglnacD8;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using bVcR2gtfccxtxf7bc2x;
using hJEaEMfKuoslMnpJDOu;
using kcs_common;
using tM8L7pfGGtyQGV6LlaW;
using yro7GUtvli7Ixvvc2jB;

namespace kcs_drawingvisual;

[DesignerGenerated]
public partial class ctrDrawingVisual : UserControl, IComponentConnector
{
	public delegate void Object_SelectedEventHandler(List<kcs_common.clsSYS_TYPE.cSTR_DrawingObject_IndentifyData> selected_list, kcs_common.clsSYS_TYPE.ENUM_SelectMode select_mode, MouseButton mouse_button);

	public delegate void Mouse_PickedEventHandler(kcs_common.clsSYS_TYPE.cSTR_Point xpoint);

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<clsSYS_TYPE.cSTR_DrawingObject, kcs_common.clsSYS_TYPE.cSTR_DrawingObject_IndentifyData> _0024I65_002D0;

		internal static _Closure_0024__ DYHmoUwgNbVO0Z8wXWZa;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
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
						case 3:
							_0024I = new _Closure_0024__();
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
							{
								num3 = 8;
							}
							continue;
						case 1:
							DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							goto end_IL_0010;
						case 2:
							return;
						}
						switch (num2)
						{
						case 991:
							break;
						default:
							return;
						case 10:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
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
				DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
				num = 10;
			}
		}

		[SpecialName]
		internal kcs_common.clsSYS_TYPE.cSTR_DrawingObject_IndentifyData _Lambda_0024__65_002D0(clsSYS_TYPE.cSTR_DrawingObject x)
		{
			int num = 1;
			kcs_common.clsSYS_TYPE.cSTR_DrawingObject_IndentifyData indentify_data = default;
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
						indentify_data = x.indentify_data;
						num2 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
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
					return indentify_data;
				}
			}
		}

		internal static bool fO1Anvwg1KO38Pd25nRk()
		{
			return DYHmoUwgNbVO0Z8wXWZa == null;
		}

		internal static _Closure_0024__ WKScNBwgZjdChauJ33CJ()
		{
			return DYHmoUwgNbVO0Z8wXWZa;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__56_002D0
	{
		public List<kcs_common.clsSYS_TYPE.KCS_DrawingObjectType> _0024VB_0024Local_include_types;

		public List<kcs_common.clsSYS_TYPE.KCS_DrawingObjectType> _0024VB_0024Local_exclude_types;

		public Func<clsSYS_TYPE.cSTR_DrawingObject, bool> _0024I0;

		internal static _Closure_0024__56_002D0 yvueyLwgxijDr9RH82s6;

		public _Closure_0024__56_002D0(_Closure_0024__56_002D0 arg0)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
			{
				num = 0;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					switch (num3)
					{
					case 990:
						break;
					default:
						return;
					case 10:
						_0024VB_0024Local_include_types = arg0._0024VB_0024Local_include_types;
						num = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num = 0;
						}
						goto end_IL_0052;
					}
					goto IL_004e;
				case 0:
					_0024VB_0024Local_exclude_types = arg0._0024VB_0024Local_exclude_types;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
					{
						num = 2;
					}
					break;
				case 2:
					return;
				case 1:
					{
						if (arg0 == null)
						{
							return;
						}
						int num2 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num2 = 10;
						}
						num3 = num2;
						goto IL_004e;
					}
					IL_004e:
					num = num3;
					break;
					end_IL_0052:
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_DrawingObject x)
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
					result = _0024VB_0024Local_include_types.Contains((kcs_common.clsSYS_TYPE.KCS_DrawingObjectType)x.type);
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
					{
						num2 = 5;
					}
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__1(clsSYS_TYPE.cSTR_DrawingObject x)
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
						result = !_0024VB_0024Local_exclude_types.Contains((kcs_common.clsSYS_TYPE.KCS_DrawingObjectType)x.type);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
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

		static _Closure_0024__56_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool Du4UQZwg4RFDvis0qOaR()
		{
			return yvueyLwgxijDr9RH82s6 == null;
		}

		internal static _Closure_0024__56_002D0 LI2D00wg7KmfFIN14ceo()
		{
			return yvueyLwgxijDr9RH82s6;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__64_002D0
	{
		public clsSYS_TYPE.cSTR_DrawingObject _0024VB_0024Local_xobject;

		private static _Closure_0024__64_002D0 x7gpSuwgyGPd8e9yjyvx;

		public _Closure_0024__64_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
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

		[SpecialName]
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_DrawingObject x)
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
						if (num == 992)
						{
							goto end_IL_0014;
						}
						goto case 3;
					case 3:
						num3 = (x.indentify_data.Check_Indentify(_0024VB_0024Local_xobject.indentify_data) ? 1 : 0);
						break;
					case 2:
					case 4:
						return result;
					case 1:
						if (x.indentify_data == null)
						{
							num2 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
							{
								num2 = 0;
							}
							continue;
						}
						goto case 3;
					case 0:
						num3 = 0;
						break;
					}
					result = (byte)num3 != 0;
					num2 = 2;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
					{
						num2 = 3;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure_0024__64_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool an7SbVwgiCMje7DjfkL1()
		{
			return x7gpSuwgyGPd8e9yjyvx == null;
		}

		internal static _Closure_0024__64_002D0 gMQyKOwgruBSunHsLi7g()
		{
			return x7gpSuwgyGPd8e9yjyvx;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__64_002D1
	{
		public kcs_common.clsSYS_TYPE.cSTR_Point _0024VB_0024Local_P1;

		public ctrDrawingVisual _0024VB_0024Me;

		private static _Closure_0024__64_002D1 IvveOXwgkQSwZQQape56;

		public _Closure_0024__64_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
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
		internal bool _Lambda_0024__1(clsSYS_TYPE.cSTR_DrawingObject x)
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
						result = x.Check_Select(_0024VB_0024Local_P1, _0024VB_0024Me.SYS_Viewport.Get_SelectionTolerence());
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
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

		static _Closure_0024__64_002D1()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool KDUg5Dwg3Wim7NqstadR()
		{
			return IvveOXwgkQSwZQQape56 == null;
		}

		internal static _Closure_0024__64_002D1 l4cJRSwguSrpqlvNHsmg()
		{
			return IvveOXwgkQSwZQQape56;
		}
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Object_SelectedEventHandler Object_SelectedEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Mouse_PickedEventHandler Mouse_PickedEvent;

	public KCS_Viewport2D SYS_Viewport;

	public KCS_OverlayVisual SYS_OverlayVisual;

	public KCS_DrawingVisual SYS_DrawingVisual;

	public KCS_PreviewVisual SYS_PreviewVisual;

	public KCS_SnapVisual SYS_SnapVisual;

	public clsSYS_TYPE.KCS_DrawingObjectData SYS_DrawingObjectData;

	public List<clsSYS_TYPE.cSTR_DrawingObject> SYS_ViewportObjectData;

	public List<clsSYS_TYPE.cSTR_DrawingObject> SYS_PreviewObjectData;

	public List<clsSYS_TYPE.cSTR_DrawingObject> SYS_SnapObjectData;

	public clsSYS_TYPE.cSTR_DrawingSnapObject Snap_Object;

	private VisualHost host;

	private Point point_mouseDown;

	private Point point_mouseMove;

	private bool _config_isWithThickness;

	private int _config_DrawingScale;

	private bool _isShow_Coordinate;

	private double _config_ZoomFactor;

	private Func<List<kcs_common.clsSYS_TYPE.cSTR_Point>, kcs_common.clsSYS_TYPE.cSTR_Point, List<clsSYS_TYPE.cSTR_DrawingObject>> _render_object_func;

	private List<kcs_common.clsSYS_TYPE.cSTR_Point> _list_of_points;

	private bool isWith_Jig;

	private kcs_common.clsSYS_TYPE.ENUM_MouseEvent _Mouse_Event;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("mainGrid")]
	private Grid _mainGrid;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblCoordinate")]
	private TextBlock _lblCoordinate;

	private static ctrDrawingVisual OsF19dwese7GJ6h2cS3f;

	public bool config_isWithThickness
	{
		get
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
						result = _config_isWithThickness;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
						{
							num2 = 1;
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
					return result;
				}
			}
		}
		set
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
						SYS_Viewport.isWith_Thickness = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						return;
					case 2:
						_config_isWithThickness = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 990);
		}
	}

	public int config_DrawingScale
	{
		get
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
						result = _config_DrawingScale;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num2 = 7;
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
					return result;
				}
			}
		}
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
						_config_DrawingScale = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
						SYS_Viewport.DrawingScale = new decimal(value);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num2 = 4;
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
	}

	public kcs_common.clsSYS_TYPE.ENUM_MouseEvent Mouse_Event
	{
		get
		{
			int num = 2;
			kcs_common.clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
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
						mouse_Event = _Mouse_Event;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num2 = 1;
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
					return mouse_Event;
				}
			}
		}
		set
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
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							return;
						case 5:
							if (flag)
							{
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							break;
						case 0:
							return;
						case 3:
							_Mouse_Event = value;
							num3 = 2;
							continue;
						case 1:
							yl8cS5TY8f7KlashJ9Hq.DwUTAOlWLtI(this, wAyeBNTYgKPbOhV04bbb.DwUTAOlWLtI(wAyeBNTYgKPbOhV04bbb.IcUTYdi7gkh), yl8cS5TY8f7KlashJ9Hq.edYTYUnX9MG);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
							{
								num3 = 7;
							}
							continue;
						case 2:
							flag = _Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Pick;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
							{
								num3 = 9;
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
				yl8cS5TY8f7KlashJ9Hq.DwUTAOlWLtI(this, sVkND0TDHn59Q9Krsd3F.DwUTAOlWLtI(sVkND0TDHn59Q9Krsd3F.r3FTDNie6uD), yl8cS5TY8f7KlashJ9Hq.edYTYUnX9MG);
				num = 12;
			}
		}
	}

	public bool isMouseMovePreview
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
					field = value;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public bool isShow_Coordinate
	{
		get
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
					result = _isShow_Coordinate;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
					{
						num2 = 7;
					}
				}
			}
		}
		set
		{
			int num = 2;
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
						goto case 2;
					case 0:
						return;
					case 2:
						_isShow_Coordinate = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
						{
							num2 = 2;
						}
						break;
					case 1:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(lblCoordinate, (!value) ? Visibility.Hidden : Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num2 = 6;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

	public bool SnapMode_On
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public double config_ZoomFactor
	{
		get
		{
			int num = 2;
			double result = default;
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
						result = _config_ZoomFactor;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num2 = 3;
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
		set
		{
			int num = 2;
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
						_config_ZoomFactor = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
						return;
					case 1:
						break;
					}
					goto IL_0061;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0061;
					IL_0061:
					SYS_Viewport.ZoomFactor = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
					{
						num2 = 7;
					}
				}
			}
		}
	}

	internal virtual Grid mainGrid
	{
		[CompilerGenerated]
		get
		{
			return _mainGrid;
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
					_mainGrid = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
					{
						num2 = 5;
					}
				}
			}
		}
	}

	internal virtual TextBlock lblCoordinate
	{
		[CompilerGenerated]
		get
		{
			return _lblCoordinate;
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
					_lblCoordinate = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public event Object_SelectedEventHandler Object_Selected
	{
		[CompilerGenerated]
		add
		{
			int num = 3;
			Object_SelectedEventHandler object_SelectedEventHandler2 = default;
			Object_SelectedEventHandler object_SelectedEventHandler = default;
			Object_SelectedEventHandler value2 = default;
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
							goto IL_0091;
						case 4:
							if ((object)object_SelectedEventHandler2 == object_SelectedEventHandler)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto IL_0091;
						case 1:
							object_SelectedEventHandler2 = Interlocked.CompareExchange(ref Object_SelectedEvent, value2, object_SelectedEventHandler);
							num3 = 4;
							continue;
						case 0:
							return;
						case 2:
							value2 = (Object_SelectedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(object_SelectedEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
							{
								num3 = 11;
							}
							continue;
						case 3:
							break;
							IL_0091:
							object_SelectedEventHandler = object_SelectedEventHandler2;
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
				object_SelectedEventHandler2 = Object_SelectedEvent;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Object_SelectedEventHandler object_SelectedEventHandler = default;
			Object_SelectedEventHandler value2 = default;
			Object_SelectedEventHandler object_SelectedEventHandler2 = default;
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
							return;
						case 0:
							object_SelectedEventHandler = Interlocked.CompareExchange(ref Object_SelectedEvent, value2, object_SelectedEventHandler2);
							num = 3;
							break;
						case 4:
							value2 = (Object_SelectedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(object_SelectedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
							{
								num3 = 10;
							}
							continue;
						case 3:
							if ((object)object_SelectedEventHandler == object_SelectedEventHandler2)
							{
								num = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
								{
									num = 2;
								}
								break;
							}
							goto case 1;
						case 1:
							object_SelectedEventHandler2 = object_SelectedEventHandler;
							num3 = 4;
							continue;
						case 2:
							object_SelectedEventHandler = Object_SelectedEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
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
			}
		}
	}

	public event Mouse_PickedEventHandler Mouse_Picked
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Mouse_PickedEventHandler value2 = default;
			Mouse_PickedEventHandler mouse_PickedEventHandler2 = default;
			Mouse_PickedEventHandler mouse_PickedEventHandler = default;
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
							return;
						case 0:
							value2 = (Mouse_PickedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(mouse_PickedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							continue;
						case 4:
							mouse_PickedEventHandler = Interlocked.CompareExchange(ref Mouse_PickedEvent, value2, mouse_PickedEventHandler2);
							num3 = 3;
							continue;
						case 3:
							if ((object)mouse_PickedEventHandler == mouse_PickedEventHandler2)
							{
								break;
							}
							goto case 1;
						case 1:
							mouse_PickedEventHandler2 = mouse_PickedEventHandler;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							mouse_PickedEventHandler = Mouse_PickedEvent;
							num3 = 1;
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
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Mouse_PickedEventHandler value2 = default;
			Mouse_PickedEventHandler mouse_PickedEventHandler2 = default;
			Mouse_PickedEventHandler mouse_PickedEventHandler = default;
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
							value2 = (Mouse_PickedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(mouse_PickedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							if ((object)mouse_PickedEventHandler == mouse_PickedEventHandler2)
							{
								num3 = 4;
								continue;
							}
							break;
						case 4:
							return;
						case 3:
							mouse_PickedEventHandler = Mouse_PickedEvent;
							num3 = 2;
							continue;
						case 1:
							mouse_PickedEventHandler = Interlocked.CompareExchange(ref Mouse_PickedEvent, value2, mouse_PickedEventHandler2);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 11;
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
				mouse_PickedEventHandler2 = mouse_PickedEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
				{
					num = 4;
				}
			}
		}
	}

	public ctrDrawingVisual()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 8;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
		{
			num = 14;
		}
		int num3 = default;
		while (true)
		{
			switch (num)
			{
			default:
				if (num3 != 22)
				{
					if (num3 == 1002)
					{
						goto IL_004f;
					}
					goto case 0;
				}
				SYS_ViewportObjectData = new List<clsSYS_TYPE.cSTR_DrawingObject>();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
				{
					num = 2;
				}
				break;
			case 0:
				isShow_Coordinate = false;
				num = 9;
				break;
			case 5:
				SYS_OverlayVisual = new KCS_OverlayVisual();
				num = 13;
				break;
			case 13:
				SYS_DrawingVisual = new KCS_DrawingVisual(SYS_Viewport);
				num = 11;
				break;
			case 9:
				return;
			case 12:
				SYS_SnapObjectData = new List<clsSYS_TYPE.cSTR_DrawingObject>();
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
				{
					num = 19;
				}
				break;
			case 3:
				host = new VisualHost();
				num = 15;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
				{
					num = 6;
				}
				break;
			case 2:
				isMouseMovePreview = true;
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
				{
					num = 4;
				}
				break;
			case 10:
				SYS_PreviewObjectData = new List<clsSYS_TYPE.cSTR_DrawingObject>();
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
				{
					num = 12;
				}
				break;
			case 8:
				SYS_Viewport = new KCS_Viewport2D();
				num = 5;
				break;
			case 6:
				_list_of_points = new List<kcs_common.clsSYS_TYPE.cSTR_Point>();
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
				{
					num = 11;
				}
				break;
			case 14:
				config_isWithThickness = true;
				num = 19;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
				{
					num = 2;
				}
				break;
			case 1:
				InitializeComponent();
				num = 14;
				break;
			case 11:
				SYS_PreviewVisual = new KCS_PreviewVisual(SYS_Viewport);
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
				{
					num = 18;
				}
				break;
			case 7:
			{
				SYS_DrawingObjectData = new clsSYS_TYPE.KCS_DrawingObjectData();
				int num2 = 14;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
				{
					num2 = 22;
				}
				num3 = num2;
				goto IL_004f;
			}
			case 4:
				{
					SYS_SnapVisual = new KCS_SnapVisual(SYS_Viewport);
					num = 7;
					break;
				}
				IL_004f:
				num = num3;
				break;
			}
		}
	}

	private void NjbtTwLpt9(object P_0, RoutedEventArgs P_1)
	{
		int num = 9;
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
							goto case 4;
						}
						host.Add(SYS_SnapVisual);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						SYS_Viewport.DrawingScale = 50m;
						num3 = 6;
						continue;
					case 1:
						host.Add(SYS_OverlayVisual);
						num3 = 3;
						continue;
					case 9:
						WqYmSrtM3p1AKwt0bv0.SYS_Visual_DPI = new decimal(XhJNSGtj1TtWp9LaZ7d.k45t1ImQWs(SYS_DrawingVisual));
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 10;
						}
						continue;
					case 2:
						break;
					case 5:
						host.Add(SYS_DrawingVisual);
						num3 = 2;
						continue;
					case 3:
						return;
					case 8:
						flag = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(SYS_Viewport.DrawingScale, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) == 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						if (!flag)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 4;
					case 6:
					case 7:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainGrid, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), host, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 5;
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
			host.Add(SYS_PreviewVisual);
			num = 16;
		}
	}

	public void Set_DrawingObjectData(clsSYS_TYPE.KCS_DrawingObjectData drawingObjectData)
	{
		int num = 7;
		List<clsSYS_TYPE.cSTR_DrawingStructureElement_ConcreteColumn>.Enumerator enumerator2 = default;
		int num10 = default;
		bool flag2 = default;
		clsSYS_TYPE.KCS_DrawingObjectData items2 = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_ConcreteColumn current2 = default;
		int num13 = default;
		_Closure_0024__56_002D0 obj = default;
		List<clsSYS_TYPE.cSTR_DrawingLevelSymbol>.Enumerator enumerator4 = default;
		int num21 = default;
		bool flag4 = default;
		clsSYS_TYPE.KCS_DrawingObjectData items4 = default;
		clsSYS_TYPE.cSTR_DrawingLevelSymbol current4 = default;
		int num23 = default;
		List<clsSYS_TYPE.cSTR_DrawingObject>.Enumerator enumerator3 = default;
		int num15 = default;
		bool flag3 = default;
		clsSYS_TYPE.cSTR_DrawingObject current3 = default;
		clsSYS_TYPE.KCS_DrawingObjectData items3 = default;
		int num18 = default;
		List<clsSYS_TYPE.cSTR_DrawingStructureElement_STRIP>.Enumerator enumerator = default;
		int num6 = default;
		clsSYS_TYPE.KCS_DrawingObjectData items = default;
		bool flag = default;
		clsSYS_TYPE.cSTR_DrawingStructureElement_STRIP current = default;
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
						if (num2 != 27)
						{
							if (num2 == 1008)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						SYS_DrawingObjectData.Clear();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 0;
						}
						continue;
					case 2:
						hRut9unc1g(null, null);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 20;
						}
						continue;
					case 18:
						try
						{
							enumerator2 = drawingObjectData.OfType<clsSYS_TYPE.cSTR_DrawingStructureElement_ConcreteColumn>().ToList().GetEnumerator();
							int num9 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
							{
								num9 = 2;
							}
							while (true)
							{
								switch (num9)
								{
								default:
									if (num10 != 13)
									{
										if (num10 == 993)
										{
											goto IL_00f6;
										}
										goto case 2;
									}
									if (!flag2)
									{
										num9 = 9;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
										{
											num9 = 1;
										}
										continue;
									}
									goto case 5;
								case 3:
									items2 = clsFunc_Render.Render_Unit_ConcreteColumn(current2);
									num9 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
									{
										num9 = 0;
									}
									continue;
								case 5:
									current2 = enumerator2.Current;
									num9 = 3;
									continue;
								case 2:
								case 4:
								{
									flag2 = enumerator2.MoveNext();
									int num11 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
									{
										num11 = 10;
									}
									num10 = num11;
									goto IL_00f6;
								}
								case 0:
									SYS_DrawingObjectData.AddRange(items2);
									num9 = 2;
									continue;
								case 1:
									break;
									IL_00f6:
									num9 = num10;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							int num12 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num12 = 1;
							}
							while (true)
							{
								switch (num12)
								{
								default:
									if (num13 == 988)
									{
										num12 = num13;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 19;
					case 10:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Group);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 10;
						}
						continue;
					case 16:
						try
						{
							enumerator4 = drawingObjectData.OfType<clsSYS_TYPE.cSTR_DrawingLevelSymbol>().ToList().GetEnumerator();
							int num19 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num19 = 6;
							}
							while (true)
							{
								switch (num19)
								{
								default:
									if (num21 != 13)
									{
										if (num21 == 993)
										{
											goto IL_0301;
										}
										goto case 0;
									}
									goto end_IL_0305;
								case 0:
								case 1:
									flag4 = enumerator4.MoveNext();
									num19 = 4;
									break;
								case 3:
									SYS_DrawingObjectData.AddRange(items4);
									num19 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
									{
										num19 = 1;
									}
									break;
								case 5:
									current4 = enumerator4.Current;
									num19 = 2;
									break;
								case 4:
									if (!flag4)
									{
										int num20 = 13;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
										{
											num20 = 7;
										}
										num21 = num20;
										goto IL_0301;
									}
									goto case 5;
								case 2:
									{
										items4 = clsFunc_Render.Render_Unit_LevelSymbol(current4);
										num19 = 3;
										break;
									}
									IL_0301:
									num19 = num21;
									break;
								}
								continue;
								end_IL_0305:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
							int num22 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
							{
								num22 = 3;
							}
							while (true)
							{
								switch (num22)
								{
								default:
									if (num23 == 988)
									{
										num22 = num23;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 11;
					case 17:
						obj._0024VB_0024Local_exclude_types = new List<kcs_common.clsSYS_TYPE.KCS_DrawingObjectType>();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 3;
						}
						continue;
					case 8:
						num3 = 18;
						continue;
					case 12:
						try
						{
							enumerator3 = drawingObjectData.Where(obj._Lambda_0024__0).ToList().GetEnumerator();
							int num14 = 5;
							while (true)
							{
								switch (num14)
								{
								default:
									if (num15 != 13)
									{
										if (num15 == 993)
										{
											goto IL_04dc;
										}
										goto case 2;
									}
									if (!flag3)
									{
										num14 = 3;
										continue;
									}
									goto case 0;
								case 0:
									current3 = enumerator3.Current;
									num14 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
									{
										num14 = 13;
									}
									continue;
								case 4:
									items3 = clsFunc_Render.Render_Unit_Dimention(current3);
									num14 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
									{
										num14 = 13;
									}
									continue;
								case 2:
								case 5:
								{
									flag3 = enumerator3.MoveNext();
									int num16 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num16 = 13;
									}
									num15 = num16;
									goto IL_04dc;
								}
								case 1:
									SYS_DrawingObjectData.AddRange(items3);
									num14 = 2;
									continue;
								case 3:
									break;
									IL_04dc:
									num14 = num15;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
							int num17 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
							{
								num17 = 0;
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
						goto case 8;
					case 4:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_X);
						num = 5;
						break;
					case 14:
						SYS_DrawingObjectData.AddRange(drawingObjectData.Where(obj._Lambda_0024__1).ToList());
						num3 = 2;
						continue;
					case 0:
						obj._0024VB_0024Local_include_types = new List<kcs_common.clsSYS_TYPE.KCS_DrawingObjectType>
						{
							kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension,
							kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_X,
							kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_X_Continuous,
							kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_Y,
							kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_Y_Continuous
						};
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 22;
						}
						continue;
					case 19:
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 16;
						}
						continue;
					case 3:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension);
						num3 = 4;
						continue;
					case 15:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_Y_Continuous);
						num3 = 10;
						continue;
					case 20:
						return;
					case 5:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_X_Continuous);
						num3 = 6;
						continue;
					case 13:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Layer);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 9;
						}
						continue;
					case 11:
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 9;
						}
						continue;
					case 7:
						obj = new _Closure_0024__56_002D0(obj);
						num = 27;
						break;
					case 9:
						try
						{
							enumerator = drawingObjectData.OfType<clsSYS_TYPE.cSTR_DrawingStructureElement_STRIP>().ToList().GetEnumerator();
							int num4 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num4 = 3;
							}
							while (true)
							{
								int num5;
								switch (num4)
								{
								default:
									if (num6 != 13)
									{
										if (num6 == 993)
										{
											goto IL_07fd;
										}
										goto case 3;
									}
									SYS_DrawingObjectData.AddRange(items);
									num5 = 5;
									goto IL_07f9;
								case 1:
									if (!flag)
									{
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
										{
											num4 = 2;
										}
										continue;
									}
									break;
								case 3:
								case 5:
									flag = enumerator.MoveNext();
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
									{
										num4 = 7;
									}
									continue;
								case 4:
									items = clsFunc_Render.Render_Unit_Strip(current);
									num5 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
									{
										num5 = 8;
									}
									goto IL_07f9;
								case 0:
									break;
								case 2:
									goto end_IL_0801;
									IL_07f9:
									num6 = num5;
									goto IL_07fd;
									IL_07fd:
									num4 = num6;
									continue;
								}
								current = enumerator.Current;
								num4 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
								{
									num4 = 4;
								}
								continue;
								end_IL_0801:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
							{
								num7 = 0;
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
						goto case 17;
					case 6:
						obj._0024VB_0024Local_exclude_types.Add(kcs_common.clsSYS_TYPE.KCS_DrawingObjectType.Dimension_Y);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 15;
						}
						continue;
					case 1:
						obj._0024VB_0024Local_exclude_types.Add((kcs_common.clsSYS_TYPE.KCS_DrawingObjectType)41);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 22;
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

	public void Set_SnapObjectData(clsSYS_TYPE.KCS_DrawingObjectData snapObjectData)
	{
		int num = 2;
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
					goto case 2;
				case 2:
					SYS_SnapObjectData.Clear();
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
					{
						num2 = 3;
					}
					break;
				case 0:
					return;
				case 1:
					SYS_SnapObjectData.AddRange(snapObjectData);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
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

	public void Start_Jig_Render_Function(Func<List<kcs_common.clsSYS_TYPE.cSTR_Point>, kcs_common.clsSYS_TYPE.cSTR_Point, List<clsSYS_TYPE.cSTR_DrawingObject>> render_object_func, List<kcs_common.clsSYS_TYPE.cSTR_Point> list_of_point)
	{
		int num = 1;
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
							_list_of_points = list_of_point;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num3 = 3;
							}
							continue;
						}
						goto end_IL_0014;
					case 1:
						break;
					case 2:
						return;
					case 0:
						isWith_Jig = true;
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
			_render_object_func = render_object_func;
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
			{
				num = 2;
			}
		}
	}

	public void Stop_Jig()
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
					case 1:
						isWith_Jig = false;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						goto end_IL_0010;
					case 2:
						return;
					}
					switch (num2)
					{
					case 990:
						break;
					default:
						return;
					case 9:
						SYS_PreviewVisual.Clear();
						num3 = 2;
						continue;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			SYS_PreviewObjectData.Clear();
			num = 4;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
			{
				num = 9;
			}
		}
	}

	public void Draw(bool isWith_Extend = false)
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
						if (num2 != 11)
						{
							goto end_IL_0014;
						}
						goto IL_0078;
					case 0:
						break;
					case 3:
						flag = isWith_Extend;
						num3 = 2;
						continue;
					case 4:
						SYS_DrawingVisual.Draw(SYS_DrawingObjectData);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						if (flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto IL_0078;
					case 1:
						return;
						IL_0078:
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num3 = 4;
						continue;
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
			SYS_Viewport.ZoomExtents(SYS_DrawingObjectData);
			num = 11;
		}
	}

	public void Zoom_Window(decimal X1, decimal Y1, decimal X2, decimal Y2, double marginPx = 10.0)
	{
		int num = 2;
		decimal num6 = default;
		Rect worldRect = default;
		decimal num7 = default;
		decimal num4 = default;
		decimal num5 = default;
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
							goto case 4;
						}
						num6 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(X1, X2, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 6;
						continue;
					case 4:
						Draw();
						num3 = 5;
						continue;
					case 0:
						worldRect = new Rect(new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num7, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num4, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC)), new Point(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC)));
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						return;
					case 3:
						num5 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(Y1, Y2, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 13;
						}
						continue;
					case 2:
						break;
					case 6:
						num4 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(Y1, Y2, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 3;
						continue;
					case 1:
						SYS_Viewport.ZoomToWorldRect(worldRect, marginPx);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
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
			num7 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(X1, X2, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
			num = 13;
		}
	}

	public void Export_PNG(string filename)
	{
		int num = 6;
		PngBitmapEncoder pngBitmapEncoder = default;
		FileStream fileStream = default;
		int num6 = default;
		int num8 = default;
		RenderTargetBitmap renderTargetBitmap = default;
		double num4 = default;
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
							goto case 6;
						}
						pngBitmapEncoder = new PngBitmapEncoder();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						try
						{
							cMgYQOTYlw1dgEykG2Qv.DwUTAOlWLtI(pngBitmapEncoder, fileStream, cMgYQOTYlw1dgEykG2Qv.IYyTYWnZmdJ);
							int num5 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								case 0:
									return;
								}
								if (num6 == 988)
								{
									num5 = num6;
									continue;
								}
								return;
							}
						}
						finally
						{
							int num7;
							if (fileStream == null)
							{
								num7 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
								{
									num7 = 2;
								}
								goto IL_00f1;
							}
							goto IL_0139;
							IL_00f1:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_00ed;
									}
									break;
								case 2:
									goto end_IL_00f1;
								case 1:
									break;
								case 0:
									goto end_IL_00f1;
								}
								goto IL_0139;
								IL_00ed:
								num7 = num8;
								continue;
								end_IL_00f1:
								break;
							}
							goto end_IL_00b8;
							IL_0139:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(fileStream, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
							{
								num7 = 0;
							}
							goto IL_00f1;
							end_IL_00b8:;
						}
					case 3:
						break;
					case 0:
						return;
					case 4:
						eYnDwvTYQ3UZQ6bytSqn.DwUTAOlWLtI(pngBitmapEncoder, eYnDwvTYQ3UZQ6bytSqn.igoTYGN1OBu).Add(Aub3WaTYJmib92iwFspi.DwUTAOlWLtI(renderTargetBitmap, Aub3WaTYJmib92iwFspi.qW8TYFxxItW));
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num3 = 2;
						}
						continue;
					case 5:
						renderTargetBitmap = checked(new RenderTargetBitmap((int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(SYS_Viewport.ScreenWidth, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g), (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(SYS_Viewport.ScreenHeight, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g), num4, num4, sjjJkLTYLYXkrqpowBae.DwUTAOlWLtI(sjjJkLTYLYXkrqpowBae.Rr6TYXOBZyk)));
						num3 = 3;
						continue;
					case 6:
						num4 = 96.0;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						fileStream = new FileStream(filename, FileMode.Create);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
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
			NrHl3ZTY67wnO4QIC6En.DwUTAOlWLtI(renderTargetBitmap, SYS_DrawingVisual, NrHl3ZTY67wnO4QIC6En.z4iTYOJlKXM);
			num = 13;
		}
	}

	private void E9htw7Khxy(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 8;
		MouseButton mouseButton = default;
		Mouse_PickedEventHandler mouse_PickedEventHandler2 = default;
		Mouse_PickedEventHandler mouse_PickedEventHandler = default;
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
					switch (num3)
					{
					default:
						if (num2 != 32)
						{
							if (num2 == 1013)
							{
								goto end_IL_0014;
							}
							goto IL_01f2;
						}
						return;
					case 7:
						mouseButton = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU);
						num3 = 21;
						continue;
					case 0:
						return;
					case 2:
						return;
					case 5:
						return;
					case 15:
						return;
					case 22:
						return;
					case 8:
						point_mouseDown = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, this, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 7;
						continue;
					case 11:
					case 19:
						mouse_PickedEventHandler2 = Mouse_PickedEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 7;
						}
						continue;
					case 24:
						SYS_PreviewVisual.Clear();
						num3 = 23;
						continue;
					case 16:
						SYS_Viewport.ZoomExtents(SYS_DrawingObjectData);
						num3 = 10;
						continue;
					case 21:
						switch (mouseButton)
						{
						case MouseButton.Middle:
							break;
						default:
							goto IL_0145;
						case MouseButton.Left:
						case MouseButton.Right:
							goto IL_01f2;
						}
						goto case 24;
					case 14:
						mouse_PickedEventHandler(Snap_Object.center_point);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
						{
							num3 = 24;
						}
						continue;
					case 6:
						if (mouse_PickedEventHandler == null)
						{
							return;
						}
						num3 = 14;
						continue;
					case 18:
						if (flag3)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 16;
							}
							continue;
						}
						goto case 25;
					case 9:
						flag2 = Snap_Object != null;
						num3 = 20;
						continue;
					case 12:
						goto IL_01f2;
					case 23:
						flag3 = vmttXaTKPr4SmkCJulKI.DwUTAOlWLtI(P_1, vmttXaTKPr4SmkCJulKI.mytTKSkMIco) == 2;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 10;
						}
						continue;
					case 1:
						if (mouse_PickedEventHandler2 == null)
						{
							return;
						}
						num = 17;
						break;
					case 10:
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num3 = 13;
						continue;
					case 17:
						mouse_PickedEventHandler2(SYS_Viewport.ScreenToWorld(point_mouseDown));
						num3 = 15;
						continue;
					case 20:
						if (!flag2)
						{
							num3 = 11;
							continue;
						}
						goto case 4;
					case 4:
						mouse_PickedEventHandler = Mouse_PickedEvent;
						num3 = 6;
						continue;
					case 13:
						SYS_DrawingVisual.Draw(SYS_DrawingObjectData);
						num = 32;
						break;
					case 3:
						if (!flag)
						{
							return;
						}
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num3 = 14;
						}
						continue;
					case 25:
						{
							SYS_Viewport.Start_Pan();
							num3 = 22;
							continue;
						}
						IL_0145:
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 0;
						}
						continue;
						IL_01f2:
						flag = Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Pick;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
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
		}
	}

	private void VmPtodYyqZ(object P_0, MouseEventArgs P_1)
	{
		int num = 2;
		bool flag13 = default;
		bool flag8 = default;
		_Closure_0024__64_002D0 obj = default;
		bool flag6 = default;
		Rect rect2 = default;
		bool flag5 = default;
		bool flag12 = default;
		bool flag15 = default;
		string text = default;
		bool flag9 = default;
		bool flag2 = default;
		Rect rect = default;
		bool flag7 = default;
		bool flag3 = default;
		bool flag10 = default;
		bool flag11 = default;
		clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = default;
		bool flag14 = default;
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		List<clsSYS_TYPE.cSTR_DrawingObject> collection = default;
		_Closure_0024__64_002D1 obj2 = default;
		bool flag4 = default;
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
						if (num2 != 83)
						{
							if (num2 == 1064)
							{
								goto end_IL_0014;
							}
							goto case 59;
						}
						if (flag13)
						{
							num3 = 29;
							continue;
						}
						return;
					case 45:
						flag8 = obj._0024VB_0024Local_xobject != null;
						num3 = 54;
						continue;
					case 28:
						if (!flag6)
						{
							num = 76;
							break;
						}
						return;
					case 65:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num3 = 33;
						continue;
					case 32:
					case 71:
						SYS_SnapVisual.Clear();
						num = 52;
						break;
					case 57:
						SYS_OverlayVisual.DrawRect(rect2);
						num3 = 75;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
						{
							num3 = 27;
						}
						continue;
					case 7:
						flag5 = (Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Select) & isMouseMovePreview;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 61;
						}
						continue;
					case 54:
						if (!flag8)
						{
							num3 = 69;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
							{
								num3 = 55;
							}
							continue;
						}
						goto case 11;
					case 1:
						flag12 = SYS_DrawingObjectData.Count == 0;
						num3 = 39;
						continue;
					case 51:
					case 74:
						flag15 = (Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Pick) & SnapMode_On;
						num3 = 55;
						continue;
					case 4:
						SYS_Viewport.Pan(point_mouseDown, point_mouseMove);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num3 = 14;
						}
						continue;
					case 39:
						if (!flag12)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
							{
								num3 = 43;
							}
							continue;
						}
						return;
					case 26:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblCoordinate, text, RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 30;
						continue;
					case 9:
						flag9 = grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseMove, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) < grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseDown, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj);
						num3 = 66;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 61;
						}
						continue;
					case 16:
						SYS_PreviewObjectData = _render_object_func(_list_of_points, SYS_Viewport.ScreenToWorld(point_mouseMove));
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
						{
							num3 = 81;
						}
						continue;
					case 21:
						flag2 = true;
						num3 = 5;
						continue;
					case 38:
						return;
					case 67:
						return;
					case 35:
						rect = new Rect(aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(SYS_Viewport.ScreenToWorld(point_mouseDown)), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(SYS_Viewport.ScreenToWorld(point_mouseMove)));
						num = 9;
						break;
					case 22:
						rect2 = new Rect(point_mouseDown, Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, this, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts));
						num3 = 74;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
						{
							num3 = 57;
						}
						continue;
					case 46:
						return;
					case 14:
						SYS_DrawingVisual.Draw(SYS_ViewportObjectData.ToList());
						num3 = 60;
						continue;
					case 17:
						if (!flag7)
						{
							num3 = 13;
							continue;
						}
						goto case 16;
					case 10:
						if (flag3)
						{
							num3 = 59;
							continue;
						}
						goto case 30;
					case 66:
						if (!flag9)
						{
							num = 19;
							break;
						}
						goto case 21;
					case 13:
					case 73:
						flag10 = dpL5cDTpon87rUZhBJVV.DwUTAOlWLtI(P_1, dpL5cDTpon87rUZhBJVV.AiuTpIjbWst) == MouseButtonState.Pressed;
						num3 = 42;
						continue;
					case 49:
						flag11 = Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Select;
						num3 = 31;
						continue;
					case 72:
						SYS_PreviewObjectData = new List<clsSYS_TYPE.cSTR_DrawingObject>();
						num3 = 64;
						continue;
					case 37:
						if (dpL5cDTpon87rUZhBJVV.DwUTAOlWLtI(P_1, dpL5cDTpon87rUZhBJVV.AiuTpIjbWst) == MouseButtonState.Released)
						{
							num = 41;
							break;
						}
						goto case 70;
					case 23:
						Snap_Object = (clsSYS_TYPE.cSTR_DrawingSnapObject)cSTR_DrawingObject;
						num3 = 24;
						continue;
					case 55:
						if (!flag15)
						{
							num3 = 36;
							continue;
						}
						goto case 12;
					case 15:
						if (flag14)
						{
							num = 7;
							break;
						}
						goto case 13;
					case 29:
						SYS_PreviewObjectData = _render_object_func(_list_of_points, SYS_Viewport.ScreenToWorld(point_mouseMove));
						num3 = 47;
						continue;
					case 40:
						obj = new _Closure_0024__64_002D0();
						num3 = 72;
						continue;
					case 47:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 68;
						}
						continue;
					case 59:
						cSTR_Point = SYS_Viewport.ScreenToWorld(point_mouseMove);
						num3 = 53;
						continue;
					case 75:
						flag13 = isWith_Jig;
						num = 83;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num = 6;
						}
						break;
					case 31:
						if (flag11)
						{
							num3 = 28;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 35;
							}
							continue;
						}
						goto case 22;
					case 42:
						if (!flag10)
						{
							num = 8;
							break;
						}
						goto case 4;
					case 11:
						collection = SYS_ViewportObjectData.Where(obj._Lambda_0024__0).ToList();
						num3 = 63;
						continue;
					case 68:
					case 69:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num3 = 3;
						continue;
					case 27:
						obj2._0024VB_0024Local_P1 = SYS_Viewport.ScreenToWorld(point_mouseMove);
						num3 = 20;
						continue;
					case 2:
						point_mouseMove = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, this, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 1;
						}
						continue;
					case 20:
						cSTR_DrawingObject = SYS_SnapObjectData.Where(obj2._Lambda_0024__1).FirstOrDefault();
						num3 = 62;
						continue;
					case 63:
						SYS_PreviewObjectData.AddRange(collection);
						num3 = 65;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
						{
							num3 = 27;
						}
						continue;
					case 12:
						obj2 = new _Closure_0024__64_002D1();
						num3 = 50;
						continue;
					case 6:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 31;
						}
						continue;
					case 3:
					case 24:
					case 25:
					case 33:
					case 36:
						flag7 = isWith_Jig;
						num3 = 17;
						continue;
					case 50:
						obj2._0024VB_0024Me = this;
						num3 = 27;
						continue;
					case 61:
						if (!flag5)
						{
							num3 = 74;
							continue;
						}
						goto case 40;
					case 48:
						if (!flag4)
						{
							num3 = 46;
							continue;
						}
						goto case 49;
					case 18:
					case 43:
						flag6 = (SYS_Viewport.Scale == 0.0) | (SYS_Viewport.Scale > 1000000000.0);
						num3 = 54;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 28;
						}
						continue;
					case 8:
					case 60:
						flag4 = W3GkE2TphuHHbp5pCtIr.DwUTAOlWLtI(P_1, W3GkE2TphuHHbp5pCtIr.ScdTp9biVee) == MouseButtonState.Pressed;
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 48;
						}
						continue;
					case 34:
					case 76:
						flag3 = isShow_Coordinate & (SYS_DrawingObjectData.Count > 0);
						num3 = 10;
						continue;
					case 64:
						obj._0024VB_0024Local_xobject = BKJ6A1tqmQV8kxCxBjj.piWtscEWdO(point_mouseMove, SYS_Viewport, SYS_ViewportObjectData);
						num = 45;
						break;
					case 30:
						if (W3GkE2TphuHHbp5pCtIr.DwUTAOlWLtI(P_1, W3GkE2TphuHHbp5pCtIr.ScdTp9biVee) != MouseButtonState.Released)
						{
							num3 = 70;
							continue;
						}
						goto case 37;
					case 56:
						if (!flag)
						{
							num3 = 71;
							continue;
						}
						goto case 58;
					case 0:
						return;
					case 44:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num = 73;
						break;
					case 52:
						Snap_Object = null;
						num3 = 62;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 25;
						}
						continue;
					case 5:
					case 19:
						SYS_PreviewObjectData = BKJ6A1tqmQV8kxCxBjj.Ptltav70ck(rect, flag2, SYS_ViewportObjectData);
						num3 = 6;
						continue;
					case 58:
						SYS_SnapVisual.Draw(new List<clsSYS_TYPE.cSTR_DrawingObject> { cSTR_DrawingObject });
						num3 = 23;
						continue;
					case 53:
						text = epCZVhT583GSh5Y4u1rs.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D17AA8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763), yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(qkK18Cf2jfbMOvXoft5.WDVfDcMpHD(mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(l4BaVjTuH7rURZP68ZYR.DwUTAOlWLtI(cSTR_Point.X, l4BaVjTuH7rURZP68ZYR.fDOTuNjZeuo), mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-812417464 ^ -1228862521 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5), qkK18Cf2jfbMOvXoft5.WDVfDcMpHD(mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(l4BaVjTuH7rURZP68ZYR.DwUTAOlWLtI(cSTR_Point.Y, l4BaVjTuH7rURZP68ZYR.fDOTuNjZeuo), mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq)), epCZVhT583GSh5Y4u1rs.nsDT5Uln4Ii);
						num = 26;
						break;
					case 62:
						flag = cSTR_DrawingObject != null;
						num = 56;
						break;
					case 41:
						num4 = ((Dd2KKXTYPuQFA92c5cE0.DwUTAOlWLtI(P_1, Dd2KKXTYPuQFA92c5cE0.jh0TYSSf6ul) == MouseButtonState.Released) ? 1 : 0);
						goto IL_0b10;
					case 70:
						{
							num4 = 0;
							goto IL_0b10;
						}
						IL_0b10:
						flag14 = (byte)num4 != 0;
						num3 = 15;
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

	private void jpptIrrlOb(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 43;
		Object_SelectedEventHandler object_SelectedEventHandler2 = default;
		Rect worldRect = default;
		bool flag5 = default;
		Object_SelectedEventHandler object_SelectedEventHandler = default;
		clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = default;
		List<clsSYS_TYPE.cSTR_DrawingObject> list = default;
		Rect rect = default;
		bool flag = default;
		bool flag7 = default;
		bool flag12 = default;
		bool flag13 = default;
		bool flag3 = default;
		bool flag8 = default;
		bool flag6 = default;
		Mouse_PickedEventHandler mouse_PickedEventHandler = default;
		bool flag4 = default;
		bool flag9 = default;
		bool flag11 = default;
		bool flag10 = default;
		bool flag2 = default;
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
						if (num2 != 65)
						{
							if (num2 == 1046)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						if (object_SelectedEventHandler2 == null)
						{
							num3 = 65;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 38;
					case 58:
						worldRect = new Rect(aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(SYS_Viewport.ScreenToWorld(point_mouseDown)), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(SYS_Viewport.ScreenToWorld(point_mouseMove)));
						num3 = 29;
						continue;
					case 1:
						flag5 = true;
						num3 = 56;
						continue;
					case 29:
						SYS_Viewport.ZoomToWorldRect(worldRect);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 54;
						}
						continue;
					case 49:
						object_SelectedEventHandler(new List<kcs_common.clsSYS_TYPE.cSTR_DrawingObject_IndentifyData> { cSTR_DrawingObject.indentify_data }, kcs_common.clsSYS_TYPE.ENUM_SelectMode.byPick, XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU));
						num3 = 45;
						continue;
					case 55:
						object_SelectedEventHandler2 = Object_SelectedEvent;
						num = 65;
						break;
					case 8:
					case 56:
						list = BKJ6A1tqmQV8kxCxBjj.Ptltav70ck(rect, flag5, SYS_ViewportObjectData);
						num = 51;
						break;
					case 10:
						flag = (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseDown, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseMove, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < 10.0) & (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref point_mouseDown, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref point_mouseMove, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < 10.0);
						num3 = 19;
						continue;
					case 51:
						if (list != null)
						{
							num3 = 57;
							continue;
						}
						num4 = 0;
						goto IL_0928;
					case 5:
						return;
					case 17:
						return;
					case 32:
						return;
					case 36:
						return;
					case 48:
						flag7 = SYS_DrawingObjectData.Count == 0;
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 14;
						}
						continue;
					case 20:
						if (flag12)
						{
							num3 = 37;
							continue;
						}
						goto case 41;
					case 3:
						object_SelectedEventHandler = Object_SelectedEvent;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
						{
							num3 = 11;
						}
						continue;
					case 41:
						flag13 = Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Pick;
						num = 34;
						break;
					case 57:
						num4 = ((list.Count > 0) ? 1 : 0);
						goto IL_0928;
					case 18:
						SYS_PreviewObjectData.Clear();
						num3 = 50;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num3 = 48;
						}
						continue;
					case 47:
						flag3 = cSTR_DrawingObject != null;
						num3 = 28;
						continue;
					case 12:
					case 33:
						flag8 = (XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left) | (XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Right);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
						{
							num3 = 16;
						}
						continue;
					case 22:
						if (!flag6)
						{
							goto case 4;
						}
						num3 = 55;
						continue;
					case 28:
						if (!flag3)
						{
							goto case 4;
						}
						num3 = 3;
						continue;
					case 52:
						rect = new Rect(aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(SYS_Viewport.ScreenToWorld(point_mouseDown)), aYLfVRfQyn6PteZlIWh.JrIfFLqOFZ(SYS_Viewport.ScreenToWorld(point_mouseMove)));
						num3 = 29;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 40;
						}
						continue;
					case 13:
						mouse_PickedEventHandler = Mouse_PickedEvent;
						num3 = 39;
						continue;
					case 34:
						if (flag13)
						{
							num3 = 10;
							continue;
						}
						goto case 7;
					case 39:
						if (mouse_PickedEventHandler == null)
						{
							num = 30;
							break;
						}
						goto case 0;
					case 44:
						flag12 = Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Select;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 20;
						}
						continue;
					case 16:
						if (flag8)
						{
							num3 = 44;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 46;
							}
							continue;
						}
						goto case 4;
					case 40:
						flag4 = grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseMove, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) < grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseDown, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj);
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 24;
						}
						continue;
					case 42:
						SYS_PreviewVisual.Clear();
						num = 18;
						break;
					case 43:
						SYS_OverlayVisual.Clear();
						num3 = 42;
						continue;
					case 26:
						flag9 = (SYS_Viewport.Scale == 0.0) | (SYS_Viewport.Scale > 1000000000.0);
						num = 9;
						break;
					case 6:
						if (!flag11)
						{
							num3 = 35;
							continue;
						}
						goto case 58;
					case 31:
						SYS_DrawingVisual.Draw(SYS_DrawingObjectData);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 27;
						}
						continue;
					case 54:
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num3 = 31;
						continue;
					case 19:
						if (flag)
						{
							num3 = 25;
							continue;
						}
						goto case 13;
					case 2:
						if (!flag10)
						{
							num3 = 5;
							continue;
						}
						goto case 15;
					case 46:
						SYS_DrawingVisual.Draw(SYS_DrawingObjectData);
						num = 32;
						break;
					case 9:
						if (flag9)
						{
							return;
						}
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 63;
						}
						continue;
					case 0:
						mouse_PickedEventHandler(SYS_Viewport.ScreenToWorld(point_mouseMove));
						num3 = 41;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 21;
						}
						continue;
					case 15:
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 32;
						}
						continue;
					case 14:
						if (flag7)
						{
							num3 = 60;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
							{
								num3 = 36;
							}
							continue;
						}
						goto case 26;
					case 37:
						flag2 = (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseDown, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref point_mouseMove, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < 10.0) & (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref point_mouseDown, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref point_mouseMove, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < 10.0);
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 50;
						}
						continue;
					case 24:
						if (!flag4)
						{
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
							{
								num3 = 4;
							}
							continue;
						}
						goto case 1;
					case 50:
						if (flag2)
						{
							num3 = 53;
							continue;
						}
						goto case 52;
					case 7:
						flag11 = Mouse_Event == kcs_common.clsSYS_TYPE.ENUM_MouseEvent.Zoom_Window;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						if (object_SelectedEventHandler == null)
						{
							goto case 4;
						}
						num = 49;
						break;
					case 4:
					case 21:
					case 23:
					case 25:
					case 27:
					case 30:
					case 35:
					case 45:
						flag10 = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Middle;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 2;
						}
						continue;
					case 53:
						cSTR_DrawingObject = BKJ6A1tqmQV8kxCxBjj.piWtscEWdO(point_mouseDown, SYS_Viewport, SYS_ViewportObjectData);
						num3 = 49;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 47;
						}
						continue;
					case 38:
						{
							object_SelectedEventHandler2(list.Select((_Closure_0024__._0024I65_002D0 == null) ? (_Closure_0024__._0024I65_002D0 = [SpecialName] (clsSYS_TYPE.cSTR_DrawingObject x) =>
							{
								int num5 = 1;
								kcs_common.clsSYS_TYPE.cSTR_DrawingObject_IndentifyData indentify_data = default;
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
											indentify_data = x.indentify_data;
											num6 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
											{
												num6 = 0;
											}
											continue;
										case 0:
										case 2:
											break;
										}
										goto IL_0084;
										IL_0025:
										if (num5 == 990)
										{
											break;
										}
										goto IL_0084;
										IL_0084:
										return indentify_data;
									}
								}
							}) : _Closure_0024__._0024I65_002D0).Distinct().ToList(), kcs_common.clsSYS_TYPE.ENUM_SelectMode.byWindow, XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU));
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
							{
								num3 = 23;
							}
							continue;
						}
						IL_0928:
						flag6 = (byte)num4 != 0;
						num3 = 22;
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

	private void EAlthq9Kvb(object P_0, MouseWheelEventArgs P_1)
	{
		int num = 6;
		bool flag2 = default;
		bool flag = default;
		bool flag3 = default;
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
						if (num2 != 25)
						{
							if (num2 == 1006)
							{
								goto end_IL_0014;
							}
							goto case 15;
						}
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 13;
						}
						continue;
					case 12:
						return;
					case 1:
						return;
					case 5:
						if (!flag2)
						{
							num3 = 16;
							continue;
						}
						return;
					case 4:
						if (flag)
						{
							num = 3;
							break;
						}
						goto case 9;
					case 8:
						return;
					case 9:
						SYS_Viewport.ZoomOut(Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, this, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts));
						num3 = 2;
						continue;
					case 10:
					case 16:
						flag3 = (SYS_Viewport.Scale == 0.0) | (SYS_Viewport.Scale > 1000000000.0);
						num3 = 18;
						continue;
					case 0:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 12;
						}
						continue;
					case 13:
						SYS_DrawingVisual.Draw(SYS_ViewportObjectData);
						num = 17;
						break;
					case 18:
						if (flag3)
						{
							return;
						}
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 11;
						}
						continue;
					case 3:
						SYS_Viewport.ZoomIn(Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, this, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts));
						num = 25;
						break;
					case 2:
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num3 = 15;
						continue;
					case 6:
						flag2 = SYS_DrawingObjectData.Count == 0;
						num3 = 5;
						continue;
					case 15:
						SYS_DrawingVisual.Draw(SYS_ViewportObjectData);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
						{
							num3 = 0;
						}
						continue;
					case 17:
						SYS_PreviewVisual.Draw(SYS_PreviewObjectData);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 1;
						}
						continue;
					case 7:
						return;
					case 11:
					case 14:
						flag = NDqToiTpj8MNu55oI6u9.DwUTAOlWLtI(P_1, NDqToiTpj8MNu55oI6u9.CcCTp5ZGV13) > 0;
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

	private void hRut9unc1g(object P_0, SizeChangedEventArgs P_1)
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
							goto case 0;
						}
						XhJNSGtj1TtWp9LaZ7d.zXetHSSqcW(SYS_Viewport, SYS_DrawingObjectData, ref SYS_ViewportObjectData);
						num = 1;
						break;
					case 0:
						SYS_Viewport.ScreenHeight = JycnaFTKa04cKFvWcj8m.DwUTAOlWLtI(mainGrid, JycnaFTKa04cKFvWcj8m.gDuTKe0n7WA);
						num = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
						{
							num = 8;
						}
						break;
					case 2:
						SYS_Viewport.ScreenWidth = BubjRbTKfbHuYGFWa8Vq.DwUTAOlWLtI(mainGrid, BubjRbTKfbHuYGFWa8Vq.LlJTKsK9NMh);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
						q0JmJvTHBBnlhQTPskD1.DwUTAOlWLtI(mainGrid, q0JmJvTHBBnlhQTPskD1.qGdTHbgReL3);
						num3 = 2;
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
		}
	}

	static ctrDrawingVisual()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool itwsTVweaQnDOux5LPEn()
	{
		return OsF19dwese7GJ6h2cS3f == null;
	}

	internal static ctrDrawingVisual AOPhFxwee6rQkIxLxm5d()
	{
		return OsF19dwese7GJ6h2cS3f;
	}
}
