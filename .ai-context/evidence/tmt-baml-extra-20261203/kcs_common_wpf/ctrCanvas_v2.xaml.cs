using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Shapes;
using CYJNnyMJ6nK08TNYbtw;
using J4KTSRCm8X2ED6WpRtn;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using lmDxh9uRjQGwMgUkd1S;
using zkZRDYuL8GHpkUF6IVA;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrCanvas_v2 : UserControl, IComponentConnector
{
	public delegate void Object_SelectedEventHandler(List<string> xArray);

	public delegate void Canvas_MouseMid_MoveEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseMid_UpEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseLeft_MoveEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseLeft_UpEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_Draw_CompleteEventHandler(clsSYS_TYPE.ENUM_MouseEvent draw_mode, ArrayList point_array);

	[Serializable]
	[CompilerGenerated]
	internal sealed class _Closure_0024__
	{
		public static readonly _Closure_0024__ _0024I;

		public static Func<clsKCS_DrawingObject.cSTR_DrawingObject, bool> _0024I106_002D0;

		public static Func<clsKCS_DrawingObject.cSTR_DrawingObject, int> _0024I106_002D1;

		public static Func<clsKCS_DrawingObject.cSTR_DrawingObject, bool> _0024I106_002D2;

		internal static _Closure_0024__ drWNqGw3pdwCSyE6JNXX;

		public _Closure_0024__()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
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
							if (num2 != 10)
							{
								if (num2 == 991)
								{
									goto end_IL_0014;
								}
								goto case 1;
							}
							DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							break;
						case 2:
							return;
						case 0:
							_0024I = new _Closure_0024__();
							num3 = 2;
							continue;
						case 1:
							Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
							num3 = 7;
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
				DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
				num = 10;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
				{
					num = 2;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__106_002D0(clsKCS_DrawingObject.cSTR_DrawingObject x)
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
						result = x.type_id == clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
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

		[SpecialName]
		internal int _Lambda_0024__106_002D1(clsKCS_DrawingObject.cSTR_DrawingObject x)
		{
			int num = 2;
			int order_id = default;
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
						order_id = x.order_id;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
						{
							num2 = 4;
						}
						continue;
					case 0:
					case 1:
						return order_id;
					}
					break;
				}
			}
		}

		[SpecialName]
		internal bool _Lambda_0024__106_002D2(clsKCS_DrawingObject.cSTR_DrawingObject x)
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
						result = x.type_id != clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_0067;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0067;
					IL_0067:
					return result;
				}
			}
		}

		internal static bool zveH12w3Vdg0uSF5uCs5()
		{
			return drWNqGw3pdwCSyE6JNXX == null;
		}

		internal static _Closure_0024__ IISxnpw3nRBsV4CCHmi3()
		{
			return drWNqGw3pdwCSyE6JNXX;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__128_002D0
	{
		public clsSYS_TYPE.cSTR_Point _0024VB_0024Local_xPoint;

		public ctrCanvas_v2 _0024VB_0024Me;

		internal static _Closure_0024__128_002D0 DIZdrdw30JtREinkYcRT;

		public _Closure_0024__128_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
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
		internal bool _Lambda_0024__0(clsKCS_DrawingObject.cSTR_DrawingObject x)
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
						result = (x.type_id == clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.x1, VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(_0024VB_0024Local_xPoint.X, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.x1, A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(_0024VB_0024Local_xPoint.X, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) < 0) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.y1, VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(_0024VB_0024Local_xPoint.Y, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0) & (M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(x.y1, A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(_0024VB_0024Local_xPoint.Y, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) < 0);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 != 0)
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

		static _Closure_0024__128_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool FGN7Zkw3cOJieURvltTf()
		{
			return DIZdrdw30JtREinkYcRT == null;
		}

		internal static _Closure_0024__128_002D0 XI9qU4w3E7RQ4OM6Ejam()
		{
			return DIZdrdw30JtREinkYcRT;
		}
	}

	private bool _isCanZoom;

	private bool _isMultiSelect;

	private clsSYS_TYPE.ENUM_MouseEvent _Mouse_Event;

	private int _draw_space_border;

	private int _PointSnap_Delta;

	private int _TempLine_Offset;

	private int _DrawPoint_Dx;

	private int _DrawPoint_Dy;

	private int _Snap_Size;

	private bool _isShowPointLocation;

	private clsFunc_GRAPH.cSTR_Graph_2D Draw_Config;

	private clsKCS_DrawingObject.KCS_DrawingObjectData dataObject;

	private clsKCS_DrawingObject.KCS_DrawingObjectData dataObject_Extent;

	private Rectangle Snap_Object;

	private int Snap_Object_Size;

	private int Snap_ID;

	private Line Temp_Line;

	private Rectangle Temp_Rec;

	private Ellipse Temp_Point;

	private TextBlock Temp_TextX;

	private TextBlock Temp_TextY;

	private int Temp_Point_Size;

	private Point Last_Value;

	private object Last_Object;

	private Point Point_MouseMove;

	private Point Point_MouseDown;

	private Point Point_MouseUp;

	public ArrayList SYS_PickedPoint_Array;

	public ArrayList SYS_SELECTED_LIST;

	private ArrayList SYS_Selected_ObjectID_Array;

	private ArrayList SYS_Selected_ObjectType_Array;

	public int SYS_SELECTION_TOLERANCE;

	public ArrayList SYS_PREVIEW_LIST;

	public ArrayList SYS_HIT_RESULT_LIST;

	private BackgroundWorker bgwDrawMain;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Object_SelectedEventHandler Object_SelectedEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseMid_MoveEventHandler Canvas_MouseMid_MoveEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseMid_UpEventHandler Canvas_MouseMid_UpEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseLeft_MoveEventHandler Canvas_MouseLeft_MoveEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_MouseLeft_UpEventHandler Canvas_MouseLeft_UpEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_Draw_CompleteEventHandler Canvas_Draw_CompleteEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("mainGrid")]
	private Grid _mainGrid;

	[AccessedThroughProperty("mainCanvas")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas _mainCanvas;

	[CompilerGenerated]
	[AccessedThroughProperty("stpInfo")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private StackPanel _stpInfo;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblXY")]
	private TextBlock _lblXY;

	private static ctrCanvas_v2 a3DtGpw7VSA4HpdoN5bm;

	public bool isCanZoom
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
						if (num == 990)
						{
							break;
						}
						goto case 2;
					case 2:
						result = _isCanZoom;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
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
					_isCanZoom = value;
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public bool isMultiSelect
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
						result = _isMultiSelect;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num2 = 7;
						}
						continue;
					case 0:
					case 1:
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
						_isMultiSelect = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num2 = 5;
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

	public int Draw_Space_Border
	{
		get
		{
			int num = 2;
			int draw_space_border = default;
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
						draw_space_border = _draw_space_border;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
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
					return draw_space_border;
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
						_draw_space_border = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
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

	public clsSYS_TYPE.ENUM_MouseEvent Mouse_Event
	{
		get
		{
			int num = 2;
			clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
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
						return mouse_Event;
					case 2:
						mouse_Event = _Mouse_Event;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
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
						_Mouse_Event = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
						{
							num2 = 1;
						}
						continue;
					}
					break;
				}
			}
			while (num == 989);
		}
	}

	public int PointSnap_Delta
	{
		get
		{
			int num = 2;
			int pointSnap_Delta = default;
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
						pointSnap_Delta = _PointSnap_Delta;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 1:
						return pointSnap_Delta;
					}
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
					_PointSnap_Delta = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public int Snap_Size
	{
		get
		{
			int num = 1;
			int snap_Size = default;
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
						snap_Size = _Snap_Size;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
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
					return snap_Size;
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
					case 0:
						return;
					case 1:
						_Snap_Size = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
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

	public int DrawPoint_Dx
	{
		get
		{
			int num = 2;
			int drawPoint_Dx = default;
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
						return drawPoint_Dx;
					case 2:
						drawPoint_Dx = _DrawPoint_Dx;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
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
					_DrawPoint_Dx = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
					{
						num2 = 6;
					}
				}
			}
		}
	}

	public int DrawPoint_Dy
	{
		get
		{
			int num = 2;
			int drawPoint_Dy = default;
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
						drawPoint_Dy = _DrawPoint_Dy;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num2 = 2;
						}
						continue;
					case 0:
					case 1:
						return drawPoint_Dy;
					}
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
					_DrawPoint_Dy = value;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public int TempLine_Offset
	{
		get
		{
			int num = 2;
			int tempLine_Offset = default;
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
						return tempLine_Offset;
					case 2:
						tempLine_Offset = _TempLine_Offset;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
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
						_TempLine_Offset = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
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

	public bool isShowPointLocation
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 1:
						return result;
					case 2:
						result = _isShowPointLocation;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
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
							if (num2 != 13 && num2 == 994)
							{
								goto end_IL_0014;
							}
							goto case 6;
						case 4:
							return;
						case 6:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(stpInfo, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num3 = 5;
							break;
						case 1:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(stpInfo, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num3 = 4;
							break;
						case 5:
							return;
						case 0:
							if (!flag)
							{
								goto end_IL_0010;
							}
							goto case 1;
						case 2:
							flag = _isShowPointLocation;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 9;
							}
							break;
						case 3:
							_isShowPointLocation = value;
							num3 = 2;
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
				num = 13;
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
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	internal virtual Canvas mainCanvas
	{
		[CompilerGenerated]
		get
		{
			return _mainCanvas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_mainCanvas = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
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

	internal virtual StackPanel stpInfo
	{
		[CompilerGenerated]
		get
		{
			return _stpInfo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_stpInfo = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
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

	internal virtual TextBlock lblXY
	{
		[CompilerGenerated]
		get
		{
			return _lblXY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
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
						_lblXY = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num2 = 4;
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

	public event Object_SelectedEventHandler Object_Selected
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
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
								goto case 1;
							}
							object_SelectedEventHandler = Interlocked.CompareExchange(ref Object_SelectedEvent, value2, object_SelectedEventHandler2);
							num = 3;
							break;
						case 2:
							return;
						case 0:
							object_SelectedEventHandler2 = object_SelectedEventHandler;
							num3 = 4;
							continue;
						case 1:
							object_SelectedEventHandler = Object_SelectedEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
							{
								num3 = 5;
							}
							continue;
						case 4:
							value2 = (Object_SelectedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(object_SelectedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
							{
								num = 11;
							}
							break;
						case 3:
							if ((object)object_SelectedEventHandler == object_SelectedEventHandler2)
							{
								num3 = 2;
								continue;
							}
							goto case 0;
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
			int num = 3;
			Object_SelectedEventHandler value2 = default;
			Object_SelectedEventHandler object_SelectedEventHandler2 = default;
			Object_SelectedEventHandler object_SelectedEventHandler = default;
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
							value2 = (Object_SelectedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(object_SelectedEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							break;
						case 4:
							if ((object)object_SelectedEventHandler == object_SelectedEventHandler2)
							{
								num3 = 1;
								continue;
							}
							break;
						case 3:
							object_SelectedEventHandler = Object_SelectedEvent;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							object_SelectedEventHandler = Interlocked.CompareExchange(ref Object_SelectedEvent, value2, object_SelectedEventHandler2);
							num3 = 4;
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
				object_SelectedEventHandler2 = object_SelectedEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
				{
					num = 7;
				}
			}
		}
	}

	public event Canvas_MouseMid_MoveEventHandler Canvas_MouseMid_Move
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2 = default;
			Canvas_MouseMid_MoveEventHandler value2 = default;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = default;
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
							goto IL_004e;
						case 3:
							return;
						case 4:
							canvas_MouseMid_MoveEventHandler2 = Interlocked.CompareExchange(ref Canvas_MouseMid_MoveEvent, value2, canvas_MouseMid_MoveEventHandler);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							canvas_MouseMid_MoveEventHandler2 = Canvas_MouseMid_MoveEvent;
							num = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
							{
								num = 11;
							}
							break;
						case 0:
							if ((object)canvas_MouseMid_MoveEventHandler2 == canvas_MouseMid_MoveEventHandler)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
								{
									num3 = 3;
								}
								continue;
							}
							goto IL_004e;
						case 2:
							{
								value2 = (Canvas_MouseMid_MoveEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseMid_MoveEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
								num = 4;
								break;
							}
							IL_004e:
							canvas_MouseMid_MoveEventHandler = canvas_MouseMid_MoveEventHandler2;
							num3 = 2;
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
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = default;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2 = default;
			Canvas_MouseMid_MoveEventHandler value2 = default;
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
							if (num2 != 11)
							{
								goto end_IL_0014;
							}
							goto IL_004e;
						case 0:
							if ((object)canvas_MouseMid_MoveEventHandler == canvas_MouseMid_MoveEventHandler2)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 != 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto IL_004e;
						case 3:
							value2 = (Canvas_MouseMid_MoveEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseMid_MoveEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							break;
						case 4:
							return;
						case 1:
							{
								canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref Canvas_MouseMid_MoveEvent, value2, canvas_MouseMid_MoveEventHandler2);
								num3 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
								{
									num3 = 0;
								}
								continue;
							}
							IL_004e:
							canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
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
				while (num2 == 992);
				canvas_MouseMid_MoveEventHandler = Canvas_MouseMid_MoveEvent;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
				{
					num = 10;
				}
			}
		}
	}

	public event Canvas_MouseMid_UpEventHandler Canvas_MouseMid_Up
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2 = default;
			Canvas_MouseMid_UpEventHandler value2 = default;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = default;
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
							goto IL_00b8;
						case 4:
							break;
						case 1:
							canvas_MouseMid_UpEventHandler2 = Interlocked.CompareExchange(ref Canvas_MouseMid_UpEvent, value2, canvas_MouseMid_UpEventHandler);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 3;
							}
							continue;
						case 3:
							if ((object)canvas_MouseMid_UpEventHandler2 == canvas_MouseMid_UpEventHandler)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto IL_00b8;
						case 2:
							return;
						case 0:
							{
								value2 = (Canvas_MouseMid_UpEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseMid_UpEventHandler, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
								{
									num3 = 1;
								}
								continue;
							}
							IL_00b8:
							canvas_MouseMid_UpEventHandler = canvas_MouseMid_UpEventHandler2;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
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
					if (num2 != 992)
					{
						return;
					}
					continue;
					end_IL_0010:
					break;
				}
				canvas_MouseMid_UpEventHandler2 = Canvas_MouseMid_UpEvent;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = default;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2 = default;
			Canvas_MouseMid_UpEventHandler value2 = default;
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
							if ((object)canvas_MouseMid_UpEventHandler == canvas_MouseMid_UpEventHandler2)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 2;
						case 1:
							return;
						case 0:
							break;
						case 4:
							value2 = (Canvas_MouseMid_UpEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseMid_UpEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 4;
							}
							continue;
						case 3:
							canvas_MouseMid_UpEventHandler = Canvas_MouseMid_UpEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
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
				canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref Canvas_MouseMid_UpEvent, value2, canvas_MouseMid_UpEventHandler2);
				num = 11;
			}
		}
	}

	public event Canvas_MouseLeft_MoveEventHandler Canvas_MouseLeft_Move
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = default;
			Canvas_MouseLeft_MoveEventHandler value2 = default;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2 = default;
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
								break;
							case 11:
								goto IL_004e;
							default:
								goto end_IL_0010;
							}
							break;
						case 3:
							goto end_IL_0010;
						case 1:
							canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref Canvas_MouseLeft_MoveEvent, value2, canvas_MouseLeft_MoveEventHandler2);
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 0;
							}
							continue;
						case 2:
							return;
						case 0:
							if ((object)canvas_MouseLeft_MoveEventHandler == canvas_MouseLeft_MoveEventHandler2)
							{
								num3 = 2;
								continue;
							}
							goto end_IL_0010;
						case 4:
							{
								canvas_MouseLeft_MoveEventHandler = Canvas_MouseLeft_MoveEvent;
								num3 = 3;
								continue;
							}
							IL_004e:
							value2 = (Canvas_MouseLeft_MoveEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseLeft_MoveEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
							{
								num3 = 7;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2 = default;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = default;
			Canvas_MouseLeft_MoveEventHandler value2 = default;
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
							return;
						case 2:
							canvas_MouseLeft_MoveEventHandler2 = Canvas_MouseLeft_MoveEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
							{
								num3 = 8;
							}
							continue;
						case 3:
							if ((object)canvas_MouseLeft_MoveEventHandler2 != canvas_MouseLeft_MoveEventHandler)
							{
								break;
							}
							goto end_IL_0010;
						case 4:
							canvas_MouseLeft_MoveEventHandler2 = Interlocked.CompareExchange(ref Canvas_MouseLeft_MoveEvent, value2, canvas_MouseLeft_MoveEventHandler);
							num3 = 3;
							continue;
						case 0:
							value2 = (Canvas_MouseLeft_MoveEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseLeft_MoveEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 4;
							continue;
						case 1:
							break;
						}
						canvas_MouseLeft_MoveEventHandler = canvas_MouseLeft_MoveEventHandler2;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 2;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 11;
			}
		}
	}

	public event Canvas_MouseLeft_UpEventHandler Canvas_MouseLeft_Up
	{
		[CompilerGenerated]
		add
		{
			int num = 1;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = default;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2 = default;
			Canvas_MouseLeft_UpEventHandler value2 = default;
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
							goto IL_00d7;
						case 1:
							break;
						case 4:
							return;
						case 2:
							if ((object)canvas_MouseLeft_UpEventHandler == canvas_MouseLeft_UpEventHandler2)
							{
								num3 = 4;
								continue;
							}
							goto IL_00d7;
						case 3:
							value2 = (Canvas_MouseLeft_UpEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseLeft_UpEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							{
								canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref Canvas_MouseLeft_UpEvent, value2, canvas_MouseLeft_UpEventHandler2);
								num3 = 2;
								continue;
							}
							IL_00d7:
							canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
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
				canvas_MouseLeft_UpEventHandler = Canvas_MouseLeft_UpEvent;
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = default;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2 = default;
			Canvas_MouseLeft_UpEventHandler value2 = default;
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
							canvas_MouseLeft_UpEventHandler = Canvas_MouseLeft_UpEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 2;
							}
							continue;
						case 2:
							canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							goto end_IL_0010;
						case 4:
							return;
						case 0:
							if ((object)canvas_MouseLeft_UpEventHandler == canvas_MouseLeft_UpEventHandler2)
							{
								num3 = 4;
								continue;
							}
							goto case 2;
						}
						switch (num2)
						{
						case 992:
							break;
						default:
							return;
						case 11:
							canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref Canvas_MouseLeft_UpEvent, value2, canvas_MouseLeft_UpEventHandler2);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				value2 = (Canvas_MouseLeft_UpEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseLeft_UpEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 11;
			}
		}
	}

	public event Canvas_Draw_CompleteEventHandler Canvas_Draw_Complete
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = default;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2 = default;
			Canvas_Draw_CompleteEventHandler value2 = default;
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
							if ((object)canvas_Draw_CompleteEventHandler == canvas_Draw_CompleteEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
								{
									num3 = 4;
								}
								continue;
							}
							goto case 1;
						case 1:
							canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
							num3 = 3;
							continue;
						case 4:
							break;
						case 2:
							canvas_Draw_CompleteEventHandler = Canvas_Draw_CompleteEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							value2 = (Canvas_Draw_CompleteEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_Draw_CompleteEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							continue;
						case 0:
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
				canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref Canvas_Draw_CompleteEvent, value2, canvas_Draw_CompleteEventHandler2);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
				{
					num = 6;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Canvas_Draw_CompleteEventHandler value2 = default;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2 = default;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = default;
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
							value2 = (Canvas_Draw_CompleteEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_Draw_CompleteEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
							{
								num3 = 0;
							}
							continue;
						case 4:
							return;
						case 3:
							if ((object)canvas_Draw_CompleteEventHandler == canvas_Draw_CompleteEventHandler2)
							{
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
								{
									num3 = 4;
								}
								continue;
							}
							break;
						case 0:
							canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref Canvas_Draw_CompleteEvent, value2, canvas_Draw_CompleteEventHandler2);
							num3 = 3;
							continue;
						case 2:
							canvas_Draw_CompleteEventHandler = Canvas_Draw_CompleteEvent;
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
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
				canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
				{
					num = 11;
				}
			}
		}
	}

	private void cmwinHPcIL()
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
							FMRnaUTKpxD95382uCtH.DwUTAOlWLtI(bgwDrawMain, jtli0GCX7R, FMRnaUTKpxD95382uCtH.abxTKVZZD99);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						goto end_IL_0014;
					case 2:
						tO0OwoTKneANwa7w74a1.DwUTAOlWLtI(bgwDrawMain, MEcicstjf9, tO0OwoTKneANwa7w74a1.QO0TK0OnVuE);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						break;
					case 0:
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
			while (num2 == 990);
			bgwDrawMain = new BackgroundWorker();
			num = 9;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
			{
				num = 8;
			}
		}
	}

	private void jtli0GCX7R(object P_0, DoWorkEventArgs P_1)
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
				Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(this, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV).Invoke(VI0iEBKmvh);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void MEcicstjf9(object P_0, RunWorkerCompletedEventArgs P_1)
	{
	}

	private void VI0iEBKmvh()
	{
		int num = 10;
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
							goto case 3;
						}
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Snap_Object, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 5;
						continue;
					case 6:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_TextX, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 3;
						continue;
					case 8:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_Rec, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 6;
						continue;
					case 7:
						return;
					case 3:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_TextY, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 7;
						continue;
					case 0:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_Point, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 8;
						continue;
					case 5:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_Line, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
						dataObject_Extent.Clear();
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 14;
						}
						continue;
					case 10:
						zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						y8LiR9UN4k(dataObject_Extent);
						num3 = 4;
						continue;
					case 4:
						break;
					case 2:
						y8LiR9UN4k(dataObject);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num3 = 13;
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
			Rw3iY82Jw9();
			num = 17;
		}
	}

	public ctrCanvas_v2()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 27;
		int num3 = default;
		Rectangle rectangle = default;
		Ellipse ellipse = default;
		while (true)
		{
			int num2;
			switch (num)
			{
			default:
				if (num3 != 61)
				{
					if (num3 == 1041)
					{
						goto IL_003a;
					}
					goto case 42;
				}
				VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(Snap_Object, Snap_Object_Size, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
				num = 20;
				break;
			case 30:
				Temp_Rec = new Rectangle();
				num = 33;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
				{
					num = 53;
				}
				break;
			case 4:
				PointSnap_Delta = 20;
				num2 = 3;
				goto IL_0036;
			case 51:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(rectangle, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num2 = 49;
				goto IL_0036;
			case 43:
				SYS_SELECTION_TOLERANCE = 10;
				num = 42;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
				{
					num = 53;
				}
				break;
			case 35:
				Temp_Point_Size = 6;
				num = 13;
				break;
			case 28:
				EOqFJOTCPtjnc4q3LAjD.DwUTAOlWLtI(Temp_Line, 10.0, EOqFJOTCPtjnc4q3LAjD.k8OTCSGuoAL);
				num = 10;
				break;
			case 29:
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(ellipse, Temp_Point_Size, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num = 23;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
				{
					num = 37;
				}
				break;
			case 52:
				sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(ellipse, NAKk6ATKY3AOc5ADZEJr.DwUTAOlWLtI(NAKk6ATKY3AOc5ADZEJr.EiPTKmpkYWw), sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
				num = 38;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
				{
					num = 55;
				}
				break;
			case 20:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 14;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
				{
					num = 56;
				}
				break;
			case 47:
				ellipse = null;
				num = 41;
				break;
			case 25:
				LpKuv0TBTWplRPl3kDwW.DwUTAOlWLtI(Temp_Line, 100.0, LpKuv0TBTWplRPl3kDwW.YLsTBw8h1rx);
				num = 49;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
				{
					num = 0;
				}
				break;
			case 3:
				TempLine_Offset = 40;
				num = 5;
				break;
			case 50:
				vF181uThYNQRIQugR2mM.DwUTAOlWLtI(Snap_Object, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
				num = 48;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
				{
					num = 42;
				}
				break;
			case 7:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(Temp_Line, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num = 21;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
				{
					num = 21;
				}
				break;
			case 17:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(Temp_Line, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
				{
					num = 28;
				}
				break;
			case 37:
				VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(ellipse, Temp_Point_Size, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
				num = 59;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
				{
					num = 46;
				}
				break;
			case 38:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(ellipse, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 47;
				break;
			case 12:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(ellipse, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num = 21;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
				{
					num = 52;
				}
				break;
			case 41:
			{
				TextBlock textBlock2 = new TextBlock();
				Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(textBlock2, 12.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
				owRUefTCByPCqB7FLfDH.DwUTAOlWLtI(textBlock2, new FontFamily(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536E8DE5 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b)), owRUefTCByPCqB7FLfDH.RHNTCbXtW9R);
				vF181uThYNQRIQugR2mM.DwUTAOlWLtI(textBlock2, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1200, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(textBlock2, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				Temp_TextX = textBlock2;
				num = 9;
				break;
			}
			case 13:
				SYS_PickedPoint_Array = new ArrayList();
				num = 34;
				break;
			case 16:
				cmwinHPcIL();
				num = 13;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
				{
					num = 8;
				}
				break;
			case 18:
				SYS_Selected_ObjectType_Array = new ArrayList();
				num = 52;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
				{
					num = 43;
				}
				break;
			case 9:
			{
				TextBlock textBlock = new TextBlock();
				Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(textBlock, 12.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
				owRUefTCByPCqB7FLfDH.DwUTAOlWLtI(textBlock, new FontFamily(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1564872138 ^ -1277919420 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f)), owRUefTCByPCqB7FLfDH.RHNTCbXtW9R);
				vF181uThYNQRIQugR2mM.DwUTAOlWLtI(textBlock, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1200, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				Ml8BQ5TCLpDbtg8x4Jak.DwUTAOlWLtI(textBlock, new RotateTransform(-90.0, 0.0, 0.0), Ml8BQ5TCLpDbtg8x4Jak.fF6TCX1Glru);
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(textBlock, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				Temp_TextY = textBlock;
				num = 15;
				break;
			}
			case 42:
				SYS_PREVIEW_LIST = new ArrayList();
				num = 32;
				break;
			case 26:
				VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(rectangle, 100.0, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
				num = 45;
				break;
			case 6:
				SYS_Selected_ObjectID_Array = new ArrayList();
				num = 18;
				break;
			case 2:
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(rectangle, 100.0, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num = 26;
				break;
			case 19:
				Temp_Point = new Ellipse();
				num2 = 33;
				goto IL_0036;
			case 1:
				Draw_Space_Border = 100;
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
				{
					num = 22;
				}
				break;
			case 23:
				dataObject = new clsKCS_DrawingObject.KCS_DrawingObjectData();
				num = 11;
				break;
			case 44:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(Snap_Object, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 22;
				break;
			case 32:
				SYS_HIT_RESULT_LIST = new ArrayList();
				num = 40;
				break;
			case 0:
				fPGwB1TBoxT6ehd0prn8.DwUTAOlWLtI(Temp_Line, 200.0, fPGwB1TBoxT6ehd0prn8.HTXTBIhWgZF);
				num = 17;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
				{
					num = 55;
				}
				break;
			case 11:
				dataObject_Extent = new clsKCS_DrawingObject.KCS_DrawingObjectData();
				num = 39;
				break;
			case 5:
				Snap_Object = new Rectangle();
				num = 44;
				break;
			case 36:
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(Snap_Object, Snap_Object_Size, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num2 = 61;
				goto IL_0036;
			case 45:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(rectangle, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 51;
				break;
			case 53:
				rectangle = Temp_Rec;
				num = 2;
				break;
			case 31:
				rectangle = null;
				num = 19;
				break;
			case 14:
				hhsniBTBzwGijOH26hS4.DwUTAOlWLtI(Snap_Object, VerticalAlignment.Top, hhsniBTBzwGijOH26hS4.FKNTbAdE2mQ);
				num = 43;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
				{
					num = 50;
				}
				break;
			case 8:
				Helper_KCSConfig.File_Load_KCS_Config();
				num = 1;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
				{
					num = 59;
				}
				break;
			case 49:
				sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(rectangle, new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(32, byte.MaxValue, 0, 0, qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k)), sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
				num = 16;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
				{
					num = 24;
				}
				break;
			case 39:
				Snap_Object_Size = 12;
				num2 = 35;
				goto IL_0036;
			case 40:
				InitializeComponent();
				num = 61;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
				{
					num = 16;
				}
				break;
			case 21:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 30;
				break;
			case 46:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(ellipse, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 12;
				break;
			case 22:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(Snap_Object, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num = 56;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
				{
					num = 36;
				}
				break;
			case 34:
				SYS_SELECTED_LIST = new ArrayList();
				num = 24;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
				{
					num = 6;
				}
				break;
			case 27:
				Draw_Config = new clsFunc_GRAPH.cSTR_Graph_2D();
				num = 23;
				break;
			case 48:
				Temp_Line = new Line();
				num2 = 28;
				goto IL_0036;
			case 33:
				ellipse = Temp_Point;
				num = 29;
				break;
			case 24:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(rectangle, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 36;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
				{
					num = 31;
				}
				break;
			case 15:
				return;
			case 10:
				{
					b8RkaYTCzte9d1GfCcLd.DwUTAOlWLtI(Temp_Line, 10.0, b8RkaYTCzte9d1GfCcLd.HILTBAnTVRy);
					num = 48;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
					{
						num = 25;
					}
					break;
				}
				IL_0036:
				num3 = num2;
				goto IL_003a;
				IL_003a:
				num = num3;
				break;
			}
		}
	}

	public void Clear_Selection()
	{
		int num = 5;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_0010:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 4:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_Selected_ObjectID_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 8;
						}
						continue;
					case 7:
						goto end_IL_0014;
					case 2:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 1;
						continue;
					case 6:
						return;
					case 8:
						goto IL_00c1;
					case 0:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextX, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 6;
						}
						continue;
					case 5:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_SELECTED_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 4;
						continue;
					case 1:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Point, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 9;
						continue;
					case 9:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextY, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 7;
						continue;
					}
					switch (num2)
					{
					case 997:
						break;
					default:
						return;
					case 16:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
						{
							num3 = 2;
						}
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				Draw_Model();
				num = 6;
				break;
				IL_00c1:
				b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_Selected_ObjectType_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
				{
					num = 16;
				}
				break;
			}
		}
	}

	public void Set_DrawingObjectData(clsKCS_DrawingObject.KCS_DrawingObjectData xDrawingObjectData)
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
					dataObject = xDrawingObjectData;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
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

	public void Set_BackGound(Brush xbrush)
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
				ddi6GgTKtDKnitX0JdpV.DwUTAOlWLtI(mainCanvas, xbrush, ddi6GgTKtDKnitX0JdpV.Y4ETKqGLnv9);
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
				{
					num2 = 6;
				}
			}
		}
	}

	private void wnFiDjBrc2(clsKCS_DrawingObject.cSTR_DrawingObject P_0, ref decimal P_1, ref decimal P_2, ref decimal P_3, ref decimal P_4, bool P_5 = false)
	{
		int num = 21;
		decimal y2 = default;
		decimal x2 = default;
		decimal x6 = default;
		bool flag6 = default;
		decimal x5 = default;
		decimal x = default;
		decimal x3 = default;
		decimal r = default;
		bool flag5 = default;
		decimal y6 = default;
		decimal y = default;
		clsSYS_TYPE.KCS_DrawingObjectType type_id = default;
		decimal y4 = default;
		bool flag = default;
		decimal y5 = default;
		bool flag2 = default;
		List<clsSYS_TYPE.cSTR_Point>.Enumerator enumerator = default;
		List<clsSYS_TYPE.cSTR_Point> coors_List = default;
		int num5 = default;
		decimal x4 = default;
		clsSYS_TYPE.cSTR_Point current = default;
		decimal y3 = default;
		bool flag4 = default;
		bool flag3 = default;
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
						if (num2 != 76)
						{
							if (num2 == 1057)
							{
								goto end_IL_0014;
							}
							goto case 38;
						}
						P_4 = y2;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 24;
						}
						continue;
					case 67:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x2, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num = 43;
						break;
					case 34:
						x6 = P_0.x2;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num3 = 1;
						}
						continue;
					case 38:
						flag6 = P_5;
						num3 = 57;
						continue;
					case 18:
						P_3 = y2;
						num3 = 63;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
						{
							num3 = 60;
						}
						continue;
					case 29:
						P_1 = x5;
						num3 = 53;
						continue;
					case 25:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
						{
							num3 = 54;
						}
						continue;
					case 68:
						x2 = P_0.x1;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 49;
						}
						continue;
					case 7:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 12;
						continue;
					case 63:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y2, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 27;
						}
						continue;
					case 62:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y2, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 35;
						}
						continue;
					case 45:
						P_1 = x;
						num3 = 18;
						continue;
					case 64:
						P_2 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(x3, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
						num3 = 52;
						continue;
					case 36:
						flag5 = P_5;
						num3 = 32;
						continue;
					case 49:
						return;
					case 1:
						return;
					case 5:
						return;
					case 24:
						return;
					case 30:
						return;
					case 35:
						return;
					case 39:
						return;
					case 42:
						return;
					case 46:
						return;
					case 58:
						return;
					case 65:
						return;
					case 2:
						P_3 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(y6, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
						num3 = 64;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 48;
						}
						continue;
					case 43:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x2, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 19;
						}
						continue;
					case 47:
						P_1 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(x3, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
						num3 = 2;
						continue;
					case 66:
						goto IL_0407;
					case 23:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(x3, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 15;
						continue;
					case 4:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 61;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 5;
						}
						continue;
					case 21:
						type_id = P_0.type_id;
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 20;
						}
						continue;
					case 3:
						P_1 = x2;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 42;
						}
						continue;
					case 10:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y4, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num = 51;
						break;
					case 28:
						P_2 = x5;
						num3 = 8;
						continue;
					case 19:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 4;
						continue;
					case 60:
						P_2 = x;
						num = 76;
						break;
					case 44:
						y6 = P_0.y1;
						num3 = 61;
						continue;
					case 52:
						P_4 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(y6, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 61;
						}
						continue;
					case 57:
						if (!flag6)
						{
							num3 = 17;
							continue;
						}
						goto case 47;
					case 59:
						if (flag)
						{
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
							{
								num3 = 64;
							}
							continue;
						}
						goto case 50;
					case 26:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x5, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 10;
						continue;
					case 0:
						goto IL_05f1;
					case 17:
					case 41:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(x3, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 23;
						continue;
					case 37:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(y6, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 69;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
						{
							num3 = 58;
						}
						continue;
					case 6:
						P_3 = y;
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 72;
						}
						continue;
					case 51:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y4, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 42;
						continue;
					case 69:
						y4 = P_0.y1;
						num = 56;
						break;
					case 27:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y5, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 62;
						continue;
					case 55:
						if (flag2)
						{
							num3 = 37;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
							{
								num3 = 45;
							}
							continue;
						}
						goto case 7;
					case 50:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x5, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num = 26;
						break;
					case 14:
						P_4 = y;
						num3 = 65;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 15;
						}
						continue;
					case 54:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x6, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 63;
						continue;
					case 33:
						y5 = P_0.y2;
						num3 = 71;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 9;
						}
						continue;
					case 15:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(y6, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 37;
						continue;
					case 8:
						P_4 = y4;
						num3 = 35;
						continue;
					case 12:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x6, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
						{
							num3 = 25;
						}
						continue;
					case 32:
						if (flag5)
						{
							num3 = 3;
							continue;
						}
						goto case 67;
					case 13:
						goto IL_0890;
					case 20:
						switch (type_id)
						{
						case clsSYS_TYPE.KCS_DrawingObjectType.Block:
							break;
						case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
						case clsSYS_TYPE.KCS_DrawingObjectType.Rectangule:
						case clsSYS_TYPE.KCS_DrawingObjectType.BlockATT:
							return;
						case clsSYS_TYPE.KCS_DrawingObjectType.Polyline:
						case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
							goto IL_0407;
						case clsSYS_TYPE.KCS_DrawingObjectType.Line:
							goto IL_05f1;
						case clsSYS_TYPE.KCS_DrawingObjectType.Text:
							goto IL_0890;
						default:
							goto IL_08f2;
						case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
							goto IL_0d3a;
						}
						goto case 68;
					case 40:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y5, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 30;
						continue;
					case 53:
						P_3 = y4;
						num3 = 28;
						continue;
					case 11:
						try
						{
							enumerator = coors_List.GetEnumerator();
							int num4 = 11;
							while (true)
							{
								int num6;
								switch (num4)
								{
								case 13:
									return;
								case 14:
									return;
								default:
									if (num5 != 24)
									{
										if (num5 != 1004)
										{
											return;
										}
										goto IL_096a;
									}
									x4 = current.X;
									num6 = 7;
									goto IL_0966;
								case 8:
									P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y3, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
									{
										num4 = 2;
									}
									break;
								case 5:
									P_4 = y3;
									num6 = 13;
									goto IL_0966;
								case 1:
									P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x4, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
									{
										num4 = 6;
									}
									break;
								case 9:
									if (!flag4)
									{
										num4 = 14;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
										{
											num4 = 14;
										}
										break;
									}
									goto case 10;
								case 4:
									flag3 = P_5;
									num4 = 3;
									break;
								case 12:
									P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x4, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 != 0)
									{
										num4 = 21;
									}
									break;
								case 6:
									P_2 = x4;
									num4 = 5;
									break;
								case 2:
									P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y3, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
									num4 = 16;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
									{
										num4 = 20;
									}
									break;
								case 11:
								case 16:
									flag4 = enumerator.MoveNext();
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
									{
										num4 = 9;
									}
									break;
								case 10:
									current = enumerator.Current;
									num6 = 24;
									goto IL_0966;
								case 0:
									P_1 = x4;
									num4 = 15;
									break;
								case 15:
									P_3 = y3;
									num4 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
									{
										num4 = 6;
									}
									break;
								case 7:
									y3 = current.Y;
									num4 = 4;
									break;
								case 3:
									{
										if (flag3)
										{
											num4 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
											{
												num4 = 8;
											}
											break;
										}
										goto case 12;
									}
									IL_0966:
									num5 = num6;
									goto IL_096a;
									IL_096a:
									num4 = num5;
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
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
					case 9:
						flag2 = P_5;
						num3 = 55;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 28;
						}
						continue;
					case 48:
						P_2 = x2;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 14;
						}
						continue;
					case 56:
						flag = P_5;
						num3 = 59;
						continue;
					case 31:
						y2 = P_0.y1;
						num3 = 34;
						continue;
					case 22:
						y = P_0.y1;
						num3 = 50;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
						{
							num3 = 36;
						}
						continue;
					case 16:
						goto IL_0d3a;
					case 61:
						{
							r = P_0.r;
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
							{
								num3 = 38;
							}
							continue;
						}
						IL_0407:
						coors_List = P_0.Get_Coors_List();
						num3 = 59;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 11;
						}
						continue;
						IL_0d3a:
						x3 = P_0.x1;
						num3 = 44;
						continue;
						IL_08f2:
						num3 = 49;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 47;
						}
						continue;
						IL_0890:
						x5 = P_0.x1;
						num3 = 58;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 69;
						}
						continue;
						IL_05f1:
						x = P_0.x1;
						num3 = 31;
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

	public void Zoom_Extent()
	{
		int num = 7;
		List<clsKCS_DrawingObject.cSTR_DrawingObject>.Enumerator enumerator = default;
		int num5 = default;
		bool flag2 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject current = default;
		decimal xmin = default;
		decimal xmax = default;
		decimal ymin = default;
		decimal ymax = default;
		int num8 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
						if (num2 != 18)
						{
							goto IL_0057;
						}
						try
						{
							enumerator = dataObject.GetEnumerator();
							int num4 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
							{
								num4 = 0;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_017a;
										}
										goto case 4;
									}
									goto end_IL_017e;
								case 3:
									if (!flag2)
									{
										int num6 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
										{
											num6 = 12;
										}
										num5 = num6;
										goto IL_017a;
									}
									goto case 4;
								case 0:
								case 1:
									flag2 = enumerator.MoveNext();
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num4 = 7;
									}
									break;
								case 4:
									current = enumerator.Current;
									num4 = 2;
									break;
								case 2:
									{
										wnFiDjBrc2(current, ref xmin, ref xmax, ref ymin, ref ymax);
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
										{
											num4 = 4;
										}
										break;
									}
									IL_017a:
									num4 = num5;
									break;
								}
								continue;
								end_IL_017e:
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num7 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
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
						goto case 0;
					case 9:
						wnFiDjBrc2(cSTR_DrawingObject, ref xmin, ref xmax, ref ymin, ref ymax, _0020: true);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num3 = 3;
						}
						continue;
					case 8:
					case 11:
						cSTR_DrawingObject = dataObject[0];
						num3 = 9;
						continue;
					case 0:
						Draw_Config.Zoom_Extent_Ex(xmin, xmax, ymin, ymax, Draw_Space_Border);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 17;
						}
						continue;
					case 6:
						Draw_Config = new clsFunc_GRAPH.cSTR_Graph_2D(new decimal(BubjRbTKfbHuYGFWa8Vq.DwUTAOlWLtI(mainCanvas, BubjRbTKfbHuYGFWa8Vq.LlJTKsK9NMh)), new decimal(JycnaFTKa04cKFvWcj8m.DwUTAOlWLtI(mainCanvas, JycnaFTKa04cKFvWcj8m.gDuTKe0n7WA)));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						Draw_Model();
						num3 = 10;
						continue;
					case 1:
						flag = dataObject.Count == 0;
						num3 = 4;
						continue;
					case 2:
						return;
					case 4:
						if (flag)
						{
							return;
						}
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
						{
							num3 = 11;
						}
						continue;
					case 7:
						break;
					case 3:
						goto end_IL_0010;
					case 10:
						return;
					}
					goto IL_0364;
					IL_0057:
					if (num2 == 999)
					{
						break;
					}
					goto IL_0364;
					IL_0364:
					q0JmJvTHBBnlhQTPskD1.DwUTAOlWLtI(mainCanvas, q0JmJvTHBBnlhQTPskD1.qGdTHbgReL3);
					num3 = 6;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 18;
		}
	}

	public void Draw_Model()
	{
		int num = 6;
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
						if (num2 == 15)
						{
							return;
						}
						goto end_IL_0014;
					case 7:
						return;
					case 2:
						if (!flag2)
						{
							num3 = 8;
							continue;
						}
						goto case 4;
					case 0:
					case 8:
						Zoom_Extent();
						num = 15;
						break;
					case 3:
						return;
					case 1:
						flag2 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(Draw_Config.Scale, 0m, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
						num3 = 2;
						continue;
					case 6:
						flag = !WkY5lETKMM0NgJRdQA1Y.DwUTAOlWLtI(bgwDrawMain, WkY5lETKMM0NgJRdQA1Y.bAQTKvxkAas);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 5;
						}
						continue;
					case 5:
						if (!flag)
						{
							num = 3;
							break;
						}
						goto case 1;
					case 4:
						YMJbqXTKgqLn8O2eA9u4.DwUTAOlWLtI(bgwDrawMain, YMJbqXTKgqLn8O2eA9u4.dOATKdlBSm7);
						num3 = 7;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 996)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	private void y8LiR9UN4k(clsKCS_DrawingObject.KCS_DrawingObjectData P_0)
	{
		int num = 5;
		bool flag10 = default;
		List<clsKCS_DrawingObject.cSTR_DrawingObject>.Enumerator enumerator4 = default;
		List<clsKCS_DrawingObject.cSTR_DrawingObject> list = default;
		int num35 = default;
		bool flag8 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject current2 = default;
		clsCanvas_v2.STR_Canvas_Tag xtag2 = default;
		IEnumerator enumerator5 = default;
		ArrayList arrayList5 = default;
		int num37 = default;
		decimal y = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point5 = default;
		decimal x = default;
		ArrayList arrayList6 = default;
		bool flag9 = default;
		int num39 = default;
		int num41 = default;
		List<clsKCS_DrawingObject.cSTR_DrawingObject>.Enumerator enumerator = default;
		int num19 = default;
		decimal num25 = default;
		decimal num17 = default;
		decimal num23 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject current = default;
		decimal num5 = default;
		object Value_ = default;
		bool flag4 = default;
		decimal num18 = default;
		clsCanvas_v2.STR_Canvas_Tag xtag = default;
		bool flag5 = default;
		decimal num28 = default;
		decimal num30 = default;
		ArrayList arrayList2 = default;
		ArrayList arrayList4 = default;
		string label2 = default;
		ArrayList pArray = default;
		decimal num16 = default;
		IEnumerator enumerator2 = default;
		ArrayList arrayList = default;
		int num9 = default;
		bool flag2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		int num11 = default;
		object Value_2 = default;
		clsSYS_TYPE.cSTR_Point p = default;
		decimal num26 = default;
		bool flag = default;
		decimal num22 = default;
		decimal num29 = default;
		decimal num24 = default;
		bool flag7 = default;
		bool flag6 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		decimal num27 = default;
		clsSYS_TYPE.KCS_DrawingObjectType type_id = default;
		decimal num21 = default;
		string label = default;
		decimal num20 = default;
		bool isBold = default;
		IEnumerator enumerator3 = default;
		ArrayList arrayList3 = default;
		int num13 = default;
		bool flag3 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		int num15 = default;
		int num32 = default;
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
							goto case 1;
						}
						if (flag10)
						{
							return;
						}
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 4;
						}
						continue;
					case 0:
						num3 = 3;
						continue;
					case 6:
						try
						{
							enumerator4 = list.GetEnumerator();
							int num33 = 6;
							while (true)
							{
								switch (num33)
								{
								default:
									if (num35 != 20)
									{
										if (num35 == 1000)
										{
											goto IL_0096;
										}
										goto case 0;
									}
									if (!flag8)
									{
										num33 = 9;
										continue;
									}
									goto case 11;
								case 11:
									current2 = enumerator4.Current;
									num33 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num33 = 8;
									}
									continue;
								case 1:
									xtag2.xdata = current2.indentify_data;
									num33 = 10;
									continue;
								case 5:
									try
									{
										enumerator5 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList5, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num36 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
										{
											num36 = 12;
										}
										while (true)
										{
											switch (num36)
											{
											default:
												if (num37 != 14)
												{
													if (num37 == 994)
													{
														goto IL_017f;
													}
													goto case 1;
												}
												y = Draw_Config.Doi_Toa_Do_Y(cSTR_Point5.Y);
												num36 = 3;
												continue;
											case 4:
												x = Draw_Config.Doi_Toa_Do_X(cSTR_Point5.X);
												num37 = 14;
												goto IL_017f;
											case 3:
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList6, new clsSYS_TYPE.cSTR_Point(x, y), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num36 = 5;
												continue;
											case 2:
												cSTR_Point5 = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator5, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
												num36 = 4;
												continue;
											case 1:
											case 5:
												flag9 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator5, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num36 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
												{
													num36 = 0;
												}
												continue;
											case 0:
												if (!flag9)
												{
													num36 = 6;
													continue;
												}
												goto case 2;
											case 6:
												break;
												IL_017f:
												num36 = num37;
												continue;
											}
											break;
										}
									}
									finally
									{
										int num38;
										if (!(enumerator5 is IDisposable))
										{
											num38 = 7;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
											{
												num38 = 1;
											}
											goto IL_02e3;
										}
										goto IL_0316;
										IL_02e3:
										while (true)
										{
											switch (num38)
											{
											default:
												if (num39 == 990)
												{
													goto IL_02df;
												}
												break;
											case 1:
												goto end_IL_02e3;
											case 2:
												break;
											case 0:
												goto end_IL_02e3;
											}
											goto IL_0316;
											IL_02df:
											num38 = num39;
											continue;
											end_IL_02e3:
											break;
										}
										goto end_IL_02a6;
										IL_0316:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator5 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num38 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
										{
											num38 = 0;
										}
										goto IL_02e3;
										end_IL_02a6:;
									}
									goto case 0;
								case 4:
									clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList6, xtag2, current2.is_filled);
									num33 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
									{
										num33 = 13;
									}
									continue;
								case 2:
									arrayList6 = new ArrayList();
									num33 = 5;
									continue;
								case 12:
									xtag2.background_color = FO7lnLTK8HPtGTDEVWpQ.DwUTAOlWLtI(mainCanvas, FO7lnLTK8HPtGTDEVWpQ.lcvTKUCX0tv);
									num33 = 8;
									continue;
								case 8:
									xtag2.is_ForSelectObject = current2.is_ForSelectObject;
									num33 = 4;
									continue;
								case 0:
									xtag2 = clsCanvas_v2.Get_CanvasTag_by_Layer(current2.layer);
									num33 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
									{
										num33 = 1;
									}
									continue;
								case 7:
									arrayList5 = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(current2.coors);
									num33 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
									{
										num33 = 2;
									}
									continue;
								case 10:
									xtag2.border_color = FO7lnLTK8HPtGTDEVWpQ.DwUTAOlWLtI(mainCanvas, FO7lnLTK8HPtGTDEVWpQ.lcvTKUCX0tv);
									num33 = 12;
									continue;
								case 3:
								case 6:
								{
									flag8 = enumerator4.MoveNext();
									int num34 = 20;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
									{
										num34 = 18;
									}
									num35 = num34;
									goto IL_0096;
								}
								case 9:
									break;
									IL_0096:
									num33 = num35;
									continue;
								}
								break;
							}
						}
						finally
						{
							((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
							int num40 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
							{
								num40 = 0;
							}
							while (true)
							{
								switch (num40)
								{
								default:
									if (num41 == 988)
									{
										num40 = num41;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
						goto case 0;
					case 5:
						break;
					case 7:
						return;
					case 2:
						return;
					case 3:
						try
						{
							enumerator = P_0.Where((_Closure_0024__._0024I106_002D2 == null) ? (_Closure_0024__._0024I106_002D2 = [SpecialName] (clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject) =>
							{
								int num42 = 2;
								bool result = default;
								while (true)
								{
									int num43 = num42;
									while (true)
									{
										switch (num43)
										{
										default:
											goto IL_0025;
										case 2:
											result = cSTR_DrawingObject.type_id != clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect;
											num43 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
											{
												num43 = 1;
											}
											continue;
										case 0:
										case 1:
											break;
										}
										goto IL_0067;
										IL_0025:
										if (num42 == 990)
										{
											break;
										}
										goto IL_0067;
										IL_0067:
										return result;
									}
								}
							}) : _Closure_0024__._0024I106_002D2).ToList().GetEnumerator();
							int num4 = 102;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num4 = 13;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								case 98:
									return;
								default:
									if (num19 != 118)
									{
										if (num19 == 1098)
										{
											goto IL_0601;
										}
										goto IL_08f5;
									}
									num25 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(num17, 8m, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
									num4 = 61;
									break;
								case 74:
									num23 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, current.r, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 8;
									break;
								case 11:
									goto IL_0820;
								case 55:
									num5 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 103;
									break;
								case 69:
									flag4 = current.text_style == clsSYS_TYPE.ENUM_FontStyle.Bold;
									num4 = 81;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
									{
										num4 = 23;
									}
									break;
								case 8:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num23, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, current.is_filled);
									num4 = 94;
									break;
								case 77:
									goto IL_08d0;
								case 17:
									goto IL_08e3;
								case 108:
									goto IL_08f5;
								case 72:
									if (!flag5)
									{
										num4 = 68;
										break;
									}
									goto case 60;
								case 87:
									clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num28, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: false, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num30, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num30, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
									num4 = 76;
									break;
								case 1:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Border;
									num4 = 96;
									break;
								case 89:
									num17 = Draw_Config.Doi_Toa_Do_X(current.x1);
									num4 = 46;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
									{
										num4 = 83;
									}
									break;
								case 31:
									clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList2, xtag, current.is_filled);
									num4 = 42;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num4 = 6;
									}
									break;
								case 54:
									clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList4, current.is_closed, xtag);
									num4 = 101;
									break;
								case 58:
									label2 = current.label;
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
									{
										num4 = 114;
									}
									break;
								case 63:
									arrayList2 = new ArrayList();
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num4 = 61;
									}
									break;
								case 71:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num25, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 44;
									break;
								case 20:
									goto IL_0b37;
								case 62:
									Render_Unit_Leader(pArray, current.leader_head_type, current.draw_scale);
									num4 = 100;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num4 = 37;
									}
									break;
								case 59:
									Value_ = num17;
									num4 = 50;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
									{
										num4 = 24;
									}
									break;
								case 5:
									num16 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(num17, 8m, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
									num6 = 52;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
									{
										num6 = 118;
									}
									goto IL_05fd;
								case 13:
									num5 = Draw_Config.Doi_Toa_Do_Y(current.y2);
									num4 = 36;
									break;
								case 2:
									try
									{
										enumerator2 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num7 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
										{
											num7 = 7;
										}
										while (true)
										{
											int num8;
											switch (num7)
											{
											default:
												if (num9 == 12)
												{
													goto case 0;
												}
												if (num9 == 992)
												{
													goto IL_0cae;
												}
												goto case 1;
											case 0:
												flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num7 = 6;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
												{
													num7 = 1;
												}
												continue;
											case 3:
												cSTR_Point = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
												num8 = 2;
												goto IL_0caa;
											case 1:
												if (!flag2)
												{
													num7 = 4;
													continue;
												}
												goto case 3;
											case 2:
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, McoiLDf2uC(cSTR_Point), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num8 = 12;
												goto IL_0caa;
											case 4:
												break;
												IL_0cae:
												num7 = num9;
												continue;
												IL_0caa:
												num9 = num8;
												goto IL_0cae;
											}
											break;
										}
									}
									finally
									{
										int num10;
										if (!(enumerator2 is IDisposable))
										{
											num10 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
											{
												num10 = 0;
											}
											goto IL_0db8;
										}
										goto IL_0e00;
										IL_0db8:
										while (true)
										{
											switch (num10)
											{
											default:
												if (num11 == 990)
												{
													goto IL_0db4;
												}
												goto end_IL_0db8;
											case 0:
												goto end_IL_0db8;
											case 1:
												break;
											case 2:
												goto end_IL_0db8;
											}
											goto IL_0e00;
											IL_0db4:
											num10 = num11;
											continue;
											end_IL_0db8:
											break;
										}
										goto end_IL_0d7b;
										IL_0e00:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num10 = 2;
										goto IL_0db8;
										end_IL_0d7b:;
									}
									goto case 31;
								case 96:
									xtag.is_ForSelectObject = current.is_ForSelectObject;
									num4 = 84;
									break;
								case 103:
									num18 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_2, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 32;
									break;
								case 110:
									p = new clsSYS_TYPE.cSTR_Point(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(current.x1, num26, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), current.y1);
									num4 = 56;
									break;
								case 46:
									num18 = Draw_Config.Doi_Toa_Do_Y(current.y1);
									num4 = 86;
									break;
								case 36:
									xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(current.layer);
									num4 = 107;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
									{
										num4 = 20;
									}
									break;
								case 66:
									goto IL_0efb;
								case 28:
									flag = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(num18, num5, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
									num6 = 34;
									goto IL_05fd;
								case 86:
									num28 = Draw_Config.Doi_Toa_Do_X(current.x2);
									num4 = 13;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
									{
										num4 = 74;
									}
									break;
								case 88:
									goto IL_0f64;
								case 61:
									num5 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(num18, 20m, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
									num4 = 58;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
									{
										num4 = 102;
									}
									break;
								case 22:
									goto IL_0fc7;
								case 81:
									goto IL_0fe5;
								case 67:
									num30 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, new decimal(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Bar_BendingRadius), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 38;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
									{
										num4 = 87;
									}
									break;
								case 37:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num22, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: true);
									num4 = 70;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num4 = 35;
									}
									break;
								case 84:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num29, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: true);
									num4 = 75;
									break;
								case 15:
									num17 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 28;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
									{
										num4 = 51;
									}
									break;
								case 52:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num16, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num25, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 73;
									break;
								case 0:
								case 18:
								case 26:
								case 27:
								case 33:
								case 35:
								case 42:
								case 47:
								case 49:
								case 50:
								case 53:
								case 57:
								case 65:
								case 73:
								case 75:
								case 76:
								case 80:
								case 83:
								case 85:
								case 90:
								case 94:
								case 100:
								case 101:
								case 102:
									goto IL_1154;
								case 3:
									flag5 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(label2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 72;
									break;
								case 4:
									goto IL_119d;
								case 38:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num24, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: true);
									num4 = 87;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
									{
										num4 = 27;
									}
									break;
								case 41:
									if (flag7)
									{
										num4 = 75;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
										{
											num4 = 59;
										}
										break;
									}
									goto case 28;
								case 99:
									if (!flag6)
									{
										num4 = 48;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
										{
											num4 = 98;
										}
										break;
									}
									goto case 40;
								case 19:
									num28 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_2, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 15;
									break;
								case 107:
									xtag.xdata = current.indentify_data;
									num4 = 89;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
									{
										num4 = 82;
									}
									break;
								case 39:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 52;
									break;
								case 24:
									Value_2 = num28;
									Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
									num4 = 19;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
									{
										num4 = 79;
									}
									break;
								case 40:
									current = enumerator.Current;
									num4 = 89;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
									{
										num4 = 89;
									}
									break;
								case 14:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, McoiLDf2uC(cSTR_Point4), McoiLDf2uC(cSTR_Point3), xtag);
									num4 = 57;
									break;
								case 6:
									arrayList4 = new ArrayList();
									num4 = 51;
									break;
								case 7:
									goto IL_138d;
								case 9:
									xtag.is_ForSelectObject = current.is_ForSelectObject;
									num4 = 38;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
									{
										num4 = 18;
									}
									break;
								case 32:
								case 79:
									clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num28, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, current.is_filled);
									num4 = 80;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
									{
										num4 = 32;
									}
									break;
								case 25:
									goto IL_1470;
								case 105:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
									num4 = 9;
									break;
								case 29:
									num26 = num27;
									num6 = 110;
									goto IL_05fd;
								case 45:
									goto IL_14dc;
								case 64:
									goto IL_14f0;
								case 56:
									cSTR_Point4 = Helper_Math.Return_Xoay_Diem(p, current.Get_P1(), 0.785398163397448m);
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c == 0)
									{
										num4 = 62;
									}
									break;
								case 44:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num16, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num25, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 49;
									break;
								case 60:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num16, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 60;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
									{
										num4 = 71;
									}
									break;
								case 43:
									goto IL_1608;
								case 78:
									switch (type_id)
									{
									case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
										break;
									case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
										goto IL_0820;
									case clsSYS_TYPE.KCS_DrawingObjectType.Section_Symbol:
										goto IL_08d0;
									case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Support:
										goto IL_08e3;
									case clsSYS_TYPE.KCS_DrawingObjectType.Leader:
										goto IL_08f5;
									case clsSYS_TYPE.KCS_DrawingObjectType.Line:
										goto IL_0b37;
									case clsSYS_TYPE.KCS_DrawingObjectType.Polyline:
										goto IL_0efb;
									case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
										goto IL_0f64;
									case clsSYS_TYPE.KCS_DrawingObjectType.Rectangule:
										goto IL_0fc7;
									case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Point:
										goto IL_0fe5;
									case clsSYS_TYPE.KCS_DrawingObjectType.BlockATT:
									case clsSYS_TYPE.KCS_DrawingObjectType.Block:
									case clsSYS_TYPE.KCS_DrawingObjectType.Hatch:
									case clsSYS_TYPE.KCS_DrawingObjectType.Dimension_X:
									case clsSYS_TYPE.KCS_DrawingObjectType.Dimension_X_Continuous:
									case clsSYS_TYPE.KCS_DrawingObjectType.Dimension_Y:
									case clsSYS_TYPE.KCS_DrawingObjectType.Dimension_Y_Continuous:
									case clsSYS_TYPE.KCS_DrawingObjectType.Stirrup_C:
									case clsSYS_TYPE.KCS_DrawingObjectType.Bolt:
									case clsSYS_TYPE.KCS_DrawingObjectType.Bolt_Symbol:
									case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Group:
									case clsSYS_TYPE.KCS_DrawingObjectType.RebarTag_Type1:
									case clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect:
									case clsSYS_TYPE.KCS_DrawingObjectType.Steel_HSection:
									case clsSYS_TYPE.KCS_DrawingObjectType.Level_Symbol:
									case clsSYS_TYPE.KCS_DrawingObjectType.Layer:
									case clsSYS_TYPE.KCS_DrawingObjectType.Font:
									case clsSYS_TYPE.KCS_DrawingObjectType.Fill_Triangle:
									case clsSYS_TYPE.KCS_DrawingObjectType.CTK_Table:
									case clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point:
										goto IL_1154;
									case clsSYS_TYPE.KCS_DrawingObjectType.Stick:
										goto IL_119d;
									case clsSYS_TYPE.KCS_DrawingObjectType.Stirrup_Round:
										goto IL_138d;
									case clsSYS_TYPE.KCS_DrawingObjectType.Dimension:
										goto IL_1470;
									case clsSYS_TYPE.KCS_DrawingObjectType.Text:
										goto IL_14dc;
									case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Type1:
										goto IL_14f0;
									case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Joint:
										goto IL_1608;
									default:
										goto IL_16cf;
									case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Node:
										goto IL_1865;
									case clsSYS_TYPE.KCS_DrawingObjectType.RebarNotes_Type1:
										goto IL_18fa;
									case clsSYS_TYPE.KCS_DrawingObjectType.BreakLine:
										goto IL_1b82;
									}
									goto case 74;
								case 104:
									if (!flag5)
									{
										goto IL_1154;
									}
									num4 = 39;
									break;
								case 21:
									num22 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, 10m, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 37;
									break;
								case 68:
								case 95:
									flag5 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(label2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 104;
									break;
								case 70:
									type_id = current.type_id;
									num4 = 78;
									break;
								case 97:
									clsCanvas_v2.Canvas_Add_ARC(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num21, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), current.startAngle, current.endAngle, xtag);
									num4 = 90;
									break;
								case 93:
								case 106:
									clsCanvas_v2.Canvas_Add_Text(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), label, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num20, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), current.text_alignment, xtag, isBold, current.rotation, current.text_widthfactor);
									num4 = 53;
									break;
								case 48:
									num20 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, yGCvZAuUtPs5vcP2t8K.q08uPJ349h(current.text_height), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 69;
									break;
								case 23:
									if (!flag4)
									{
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
										{
											num4 = 93;
										}
										break;
									}
									goto case 10;
								case 109:
									goto IL_1865;
								case 12:
									cSTR_Point3 = Helper_Math.Return_Xoay_Diem(p, current.Get_P1(), 3.92699081698724m);
									num4 = 14;
									break;
								case 91:
									Value_2 = num18;
									num4 = 92;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
									{
										num4 = 117;
									}
									break;
								case 16:
									goto IL_18fa;
								case 82:
									xtag.is_ForSelectObject = current.is_ForSelectObject;
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
									{
										num4 = 70;
									}
									break;
								case 51:
									try
									{
										enumerator3 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList3, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num12 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f != 0)
										{
											num12 = 0;
										}
										while (true)
										{
											switch (num12)
											{
											default:
												if (num13 == 12)
												{
													goto case 0;
												}
												if (num13 == 992)
												{
													goto IL_1986;
												}
												goto case 3;
											case 0:
												flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num12 = 1;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
												{
													num12 = 0;
												}
												continue;
											case 2:
												cSTR_Point2 = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator3, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
												num12 = 3;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
												{
													num12 = 9;
												}
												continue;
											case 3:
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList4, McoiLDf2uC(cSTR_Point2), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												num13 = 12;
												goto IL_1986;
											case 1:
												if (!flag3)
												{
													num12 = 4;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
													{
														num12 = 8;
													}
													continue;
												}
												goto case 2;
											case 4:
												break;
												IL_1986:
												num12 = num13;
												continue;
											}
											break;
										}
									}
									finally
									{
										if (enumerator3 is IDisposable)
										{
											int num14 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
											{
												num14 = 7;
											}
											while (true)
											{
												switch (num14)
												{
												default:
													if (num15 == 989)
													{
														num14 = num15;
														continue;
													}
													break;
												case 0:
													cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
													num14 = 1;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
													{
														num14 = 6;
													}
													continue;
												case 1:
													break;
												}
												break;
											}
										}
									}
									goto case 54;
								case 34:
									if (!flag)
									{
										num4 = 79;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
										{
											num4 = 47;
										}
										break;
									}
									goto case 91;
								case 92:
									Value_ = num5;
									Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
									num6 = 55;
									goto IL_05fd;
								case 30:
									goto IL_1b82;
								case 10:
									{
										isBold = true;
										num6 = 106;
										goto IL_05fd;
									}
									IL_08d0:
									Render_Unit_Section_Symbol(current);
									num4 = 85;
									break;
									IL_05fd:
									num19 = num6;
									goto IL_0601;
									IL_1b82:
									Render_Unit_BreakLine(current);
									num6 = 83;
									goto IL_05fd;
									IL_18fa:
									Render_Unit_RebarNotes_Type1(current);
									num4 = 50;
									break;
									IL_1865:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
									num4 = 21;
									break;
									IL_16cf:
									num4 = 18;
									break;
									IL_1608:
									num24 = 3m;
									num4 = 105;
									break;
									IL_14f0:
									Render_Unit_Rebar_Type1(current);
									num4 = 65;
									break;
									IL_14dc:
									label = current.label;
									num4 = 48;
									break;
									IL_1470:
									Render_Unit_Dimention(current);
									num4 = 98;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
									{
										num4 = 0;
									}
									break;
									IL_0b37:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num17, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num28, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 33;
									break;
									IL_138d:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Stirrup;
									num4 = 67;
									break;
									IL_08f5:
									pArray = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(current.coors);
									num4 = 62;
									break;
									IL_0820:
									num21 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, current.r, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 97;
									break;
									IL_119d:
									num27 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, current.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 29;
									break;
									IL_1154:
									flag6 = enumerator.MoveNext();
									num6 = 99;
									goto IL_05fd;
									IL_0fe5:
									num29 = 3m;
									num4 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
									{
										num4 = 1;
									}
									break;
									IL_0fc7:
									flag7 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(num17, num28, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
									num4 = 41;
									break;
									IL_0f64:
									arrayList = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(current.coors);
									num4 = 63;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
									{
										num4 = 75;
									}
									break;
									IL_0601:
									num4 = num19;
									break;
									IL_0efb:
									arrayList3 = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(current.coors);
									num4 = 6;
									break;
									IL_08e3:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
									num4 = 5;
									break;
								}
							}
						}
						finally
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							int num31 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num31 = 5;
							}
							while (true)
							{
								switch (num31)
								{
								default:
									if (num32 == 988)
									{
										num31 = num32;
										continue;
									}
									break;
								case 0:
									break;
								}
								break;
							}
						}
					case 1:
					case 4:
						list = P_0.Where((_Closure_0024__._0024I106_002D0 == null) ? (_Closure_0024__._0024I106_002D0 = [SpecialName] (clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject) =>
						{
							int num42 = 2;
							bool result = default;
							while (true)
							{
								int num43 = num42;
								while (true)
								{
									switch (num43)
									{
									default:
										if (num42 == 990)
										{
											break;
										}
										goto case 2;
									case 2:
										result = cSTR_DrawingObject.type_id == clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect;
										num43 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
										{
											num43 = 3;
										}
										continue;
									case 0:
									case 1:
										return result;
									}
									break;
								}
							}
						}) : _Closure_0024__._0024I106_002D0).OrderBy([SpecialName] (clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject) =>
						{
							int num42 = 2;
							int order_id = default;
							while (true)
							{
								int num43 = num42;
								while (true)
								{
									switch (num43)
									{
									default:
										if (num42 == 990)
										{
											break;
										}
										goto case 2;
									case 2:
										order_id = cSTR_DrawingObject.order_id;
										num43 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 == 0)
										{
											num43 = 4;
										}
										continue;
									case 0:
									case 1:
										return order_id;
									}
									break;
								}
							}
						}).ToList();
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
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
			flag10 = P_0.Count == 0;
			num = 14;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
			{
				num = 3;
			}
		}
	}

	private void Rw3iY82Jw9()
	{
		int num = 1;
		IEnumerator enumerator = default;
		int num4 = default;
		bool flag4 = default;
		object obj = default;
		bool flag = default;
		bool flag3 = default;
		bool flag2 = default;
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
				case 0:
					try
					{
						enumerator = dfR63eTKL4F0UfYFeElr.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), dfR63eTKL4F0UfYFeElr.AdPTKXEfwLq);
						int num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num3 = 10;
						}
						while (true)
						{
							int num5;
							int num6;
							switch (num3)
							{
							default:
								if (num4 != 25)
								{
									if (num4 == 1005)
									{
										goto IL_0082;
									}
									goto case 16;
								}
								if (flag4)
								{
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
									{
										num3 = 15;
									}
									break;
								}
								goto case 17;
							case 14:
								obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								num3 = 10;
								break;
							case 6:
								if (flag)
								{
									num3 = 8;
									break;
								}
								goto case 9;
							case 17:
								flag3 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_SELECTED_LIST, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7A68F25D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6F084 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
								num3 = 11;
								break;
							case 16:
								if (!flag2)
								{
									num3 = 12;
									break;
								}
								goto case 14;
							case 5:
								num5 = (wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x536F41FB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116C4196 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2) ? 1 : 0);
								goto IL_03e8;
							case 11:
								if (flag3)
								{
									num3 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num3 = 15;
									}
									break;
								}
								goto case 3;
							case 9:
								clsCanvas_v2.Canvas_ChangeColor(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), clsCanvas_v2.SYS_CANVAS_LAYER_SelectedObject);
								num3 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
								{
									num3 = 1;
								}
								break;
							case 8:
								clsCanvas_v2.Canvas_ChangeColor(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), clsCanvas_v2.SYS_CANVAS_LAYER_SelectedObject);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
								{
									num3 = 5;
								}
								break;
							case 3:
								flag = gFf1vSTK6SJwxNuUgu6l.DwUTAOlWLtI(MZE3PkTbolWKb9C5ffld.DwUTAOlWLtI(JLKuVbTyDVlXXDkE4Am4.DwUTAOlWLtI(obj, JLKuVbTyDVlXXDkE4Am4.PlYTyR5oPLu), MZE3PkTbolWKb9C5ffld.P8OTbIVVNYc), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(FrameworkElement).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), gFf1vSTK6SJwxNuUgu6l.GRHTKOr89dd);
								num3 = 6;
								break;
							case 10:
								if (xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7F9A5C3F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA) == null)
								{
									num3 = 13;
									break;
								}
								goto case 5;
							case 0:
							case 1:
							case 4:
							case 7:
							case 15:
								flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 16;
								break;
							case 13:
								num5 = 1;
								goto IL_03e8;
							case 2:
							{
								object item = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2854A134 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
								clsCanvas_v2.Canvas_ChangeColor(item, (obj2 != null) ? ((clsCanvas_v2.STR_Canvas_Tag)obj2) : default(clsCanvas_v2.STR_Canvas_Tag));
								num3 = 7;
								break;
							}
							case 12:
								return;
								IL_0082:
								num3 = num4;
								break;
								IL_03e8:
								flag4 = (byte)num5 != 0;
								num6 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
								{
									num6 = 18;
								}
								num4 = num6;
								goto IL_0082;
							}
						}
					}
					finally
					{
						if (!(enumerator is IDisposable))
						{
							num7 = 2;
							goto IL_049f;
						}
						goto IL_04c7;
						IL_04c7:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						int num8 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num8 = 0;
						}
						goto IL_04a3;
						IL_049f:
						num8 = num7;
						goto IL_04a3;
						IL_04a3:
						switch (num8)
						{
						case 1:
							goto IL_04c7;
						case 2:
							goto end_IL_047b;
						case 0:
							goto end_IL_047b;
						}
						if (num7 == 990)
						{
							goto IL_049f;
						}
						end_IL_047b:;
					}
				case 1:
					break;
				case 2:
					return;
				}
				goto IL_053c;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_053c;
				IL_053c:
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void m9yim4ycW2(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 2;
		checked
		{
			int num5 = default;
			int num4 = default;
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
							PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Snap_Object, num5, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
							num = 3;
							break;
						case 3:
							ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Snap_Object, num4, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
							num = 4;
							break;
						case 4:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num3 = 5;
							}
							continue;
						case 2:
							num5 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P_0.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Snap_Object_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
							{
								num3 = 2;
							}
							continue;
						case 0:
							return;
						case 1:
							num4 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P_0.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Snap_Object_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 == 0)
							{
								num = 11;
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
	}

	private void DFXitkt5aS(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 20;
		bool flag = default;
		decimal y = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		clsSYS_TYPE.cSTR_Point p_source2 = default;
		clsSYS_TYPE.cSTR_Point p_source = default;
		decimal y2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		decimal x = default;
		decimal x2 = default;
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
							goto case 9;
						}
						flag = TempLine_Offset > 0;
						num3 = 14;
						continue;
					case 13:
						b8RkaYTCzte9d1GfCcLd.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_Y(y), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), b8RkaYTCzte9d1GfCcLd.HILTBAnTVRy);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 0;
						}
						continue;
					case 5:
						cSTR_Point4 = Helper_Math.Return_Offset_Point(cSTR_Point2, cSTR_Point3, p_source2, new decimal(TempLine_Offset));
						num3 = 11;
						continue;
					case 10:
						y = cSTR_Point2.Y;
						num3 = 2;
						continue;
					case 9:
						y = cSTR_Point4.Y;
						num3 = 4;
						continue;
					case 17:
						p_source = Helper_Math.Return_Point_In_Line(cSTR_Point3, cSTR_Point2, new decimal(TempLine_Offset));
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 3;
						}
						continue;
					case 6:
						break;
					case 14:
						if (flag)
						{
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto case 16;
					case 20:
						cSTR_Point2 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PickedPoint_Array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
						num3 = 24;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num3 = 19;
						}
						continue;
					case 1:
						y2 = cSTR_Point.Y;
						num3 = 16;
						continue;
					case 19:
						cSTR_Point3 = P_0;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						x = cSTR_Point3.X;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 5;
						}
						continue;
					case 16:
						EOqFJOTCPtjnc4q3LAjD.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_X(x2), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), EOqFJOTCPtjnc4q3LAjD.k8OTCSGuoAL);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 19;
						}
						continue;
					case 12:
						p_source2 = Helper_Math.Return_Point_In_Line(cSTR_Point2, cSTR_Point3, new decimal(TempLine_Offset));
						num3 = 17;
						continue;
					case 3:
						x2 = cSTR_Point4.X;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 27;
						}
						continue;
					case 7:
						fPGwB1TBoxT6ehd0prn8.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_Y(y2), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), fPGwB1TBoxT6ehd0prn8.HTXTBIhWgZF);
						num3 = 18;
						continue;
					case 8:
						return;
					case 15:
						x2 = cSTR_Point2.X;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
						{
							num3 = 24;
						}
						continue;
					case 4:
						x = cSTR_Point.X;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num3 = 26;
						}
						continue;
					case 0:
						LpKuv0TBTWplRPl3kDwW.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_X(x), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), LpKuv0TBTWplRPl3kDwW.YLsTBw8h1rx);
						num3 = 7;
						continue;
					case 18:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 8;
						continue;
					case 11:
						cSTR_Point = Helper_Math.Return_Offset_Point(cSTR_Point2, cSTR_Point3, p_source, new decimal(TempLine_Offset));
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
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
			y2 = cSTR_Point3.Y;
			num = 27;
		}
	}

	private void aSaiqjYoYn(clsSYS_TYPE.cSTR_Point P_0, clsSYS_TYPE.cSTR_Point P_1, bool P_2 = false)
	{
		int num = 25;
		int num5 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		int num4 = default;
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
							goto case 16;
						}
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point2.Y, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point3.Y, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 4;
						continue;
					case 5:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(cSTR_Point2.X, cSTR_Point3.X, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR), 15m, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
						{
							num = 8;
						}
						break;
					case 25:
						cSTR_Point2 = McoiLDf2uC(P_0);
						num3 = 24;
						continue;
					case 3:
						cSTR_Point = clsCanvas_v2.Canvas_Get_TextSize(Temp_TextX);
						num3 = 19;
						continue;
					case 16:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(Temp_TextY, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(ykAVXOTKJIHjirqCHdFH.DwUTAOlWLtI(Temp_Rec, ykAVXOTKJIHjirqCHdFH.NARTKFYjVsL) / OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Scale, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
						{
							num3 = 10;
						}
						continue;
					case 6:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_TextX, num5, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 28;
						}
						continue;
					case 13:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(Temp_Rec, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(e8pLo0TjY7ciZE9wewhR.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point2.X, cSTR_Point3.X, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), e8pLo0TjY7ciZE9wewhR.twRTjmpQ39g), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num3 = 15;
						continue;
					case 17:
						flag = P_2;
						num = 2;
						break;
					case 23:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_Rec, num4, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 18;
						continue;
					case 1:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_TextY, num5, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 7;
						continue;
					case 18:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_Rec, num5, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num = 11;
						break;
					case 20:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point2.Y, cSTR_Point3.Y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 9;
						}
						continue;
					case 14:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(Temp_TextX, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(Bu1MtqTKQm5clajkBf8d.DwUTAOlWLtI(Temp_Rec, Bu1MtqTKQm5clajkBf8d.mYjTKGW5Jw3) / OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Scale, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 3;
						continue;
					case 4:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_TextY, num4, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						return;
					case 22:
						return;
					case 7:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextY, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 25;
						}
						continue;
					case 19:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point2.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point3.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 20;
						continue;
					case 2:
						if (!flag)
						{
							num = 22;
							break;
						}
						goto case 14;
					case 15:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(Temp_Rec, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(e8pLo0TjY7ciZE9wewhR.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point2.Y, cSTR_Point3.Y, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), e8pLo0TjY7ciZE9wewhR.twRTjmpQ39g), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
						{
							num3 = 11;
						}
						continue;
					case 24:
						cSTR_Point3 = McoiLDf2uC(P_1);
						num3 = 8;
						continue;
					case 11:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 4;
						}
						continue;
					case 8:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point2.X, cSTR_Point3.X, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 21;
						continue;
					case 21:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point2.Y, cSTR_Point3.Y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
						{
							num3 = 4;
						}
						continue;
					case 10:
						cSTR_Point = clsCanvas_v2.Canvas_Get_TextSize(Temp_TextY);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 15;
						}
						continue;
					case 9:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_TextX, num4, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 6;
						continue;
					case 12:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextX, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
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

	private void fREifi4RWq(Point P_0, Point P_1)
	{
		int num = 5;
		checked
		{
			int num4 = default;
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
							switch (num2)
							{
							case 994:
								break;
							default:
								goto end_IL_0010;
							case 13:
								goto IL_0181;
							}
							break;
						case 4:
							num4 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num3 = 11;
							}
							continue;
						case 5:
							num5 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 4;
							continue;
						case 1:
							ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_Rec, num4, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
							{
								num3 = 6;
							}
							continue;
						case 3:
							goto end_IL_0010;
						case 0:
							PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_Rec, num5, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
							{
								num3 = 8;
							}
							continue;
						case 2:
							return;
						case 6:
							{
								LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
								num3 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
								{
									num3 = 2;
								}
								continue;
							}
							IL_0181:
							VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(Temp_Rec, C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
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
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(Temp_Rec, C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num = 13;
			}
		}
	}

	private void hNAisvqlO3(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 4;
		checked
		{
			int num4 = default;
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
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_Point, num4, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							num4 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_X(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(P_0.X, new decimal(DrawPoint_Dx), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP)), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Temp_Point_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
							{
								num3 = 3;
							}
							continue;
						case 0:
							ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_Point, num5, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
							{
								num3 = 7;
							}
							continue;
						case 3:
							break;
						case 1:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Point, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num3 = 2;
							continue;
						case 2:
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
				num5 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_Y(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(P_0.Y, new decimal(DrawPoint_Dy), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP)), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Temp_Point_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
				{
					num = 3;
				}
			}
		}
	}

	private void Qd1iaGeuhk(clsSYS_TYPE.cSTR_Point P_0)
	{
	}

	private void BfeieE0B27(clsSYS_TYPE.cSTR_Point P_0)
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
					RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblXY, epCZVhT583GSh5Y4u1rs.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDA97DE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27), HAIYQETjpoMM7bgFkyOC.DwUTAOlWLtI(P_0.X, 1, HAIYQETjpoMM7bgFkyOC.fqXTjVIkMNW), HAIYQETjpoMM7bgFkyOC.DwUTAOlWLtI(P_0.Y, 1, HAIYQETjpoMM7bgFkyOC.fqXTjVIkMNW), epCZVhT583GSh5Y4u1rs.nsDT5Uln4Ii), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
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

	private void DSOiMmHqDN(object P_0, EventArgs P_1)
	{
	}

	private void aY4iviHsXP(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 52;
		bool flag2 = default;
		MouseButton mouseButton = default;
		Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = default;
		Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2 = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
		bool flag4 = default;
		bool flag3 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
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
						if (num2 != 59)
						{
							if (num2 == 1040)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						if (!flag2)
						{
							return;
						}
						num = 44;
						break;
					case 37:
						flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PickedPoint_Array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) >= 2;
						num = 59;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num = 43;
						}
						break;
					case 51:
						mouseButton = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU);
						num3 = 20;
						continue;
					case 10:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 51;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 0;
						}
						continue;
					case 50:
						if (canvas_Draw_CompleteEventHandler == null)
						{
							num3 = 58;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
							{
								num3 = 8;
							}
							continue;
						}
						goto case 3;
					case 42:
						q0JmJvTHBBnlhQTPskD1.DwUTAOlWLtI(mainCanvas, q0JmJvTHBBnlhQTPskD1.qGdTHbgReL3);
						num3 = 47;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
						{
							num3 = 29;
						}
						continue;
					case 48:
						if (canvas_Draw_CompleteEventHandler2 == null)
						{
							num3 = 35;
							continue;
						}
						goto case 32;
					case 8:
					case 45:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
						{
							num3 = 0;
						}
						continue;
					case 49:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 9;
						continue;
					case 34:
						VGxZmQTpTlb9FbSJ56gZ.DwUTAOlWLtI(ref Last_Value, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.By, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), VGxZmQTpTlb9FbSJ56gZ.EFkTpwgSAuY);
						num3 = 2;
						continue;
					case 39:
						return;
					case 12:
						return;
					case 21:
						return;
					case 24:
						return;
					case 29:
						return;
					case 17:
					case 28:
						mouse_Event = Mouse_Event;
						num3 = 43;
						continue;
					case 1:
					case 35:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 29;
						}
						continue;
					case 9:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num = 39;
						break;
					case 27:
					case 36:
						maiJkoTKz6qc3xpQLJWb.DwUTAOlWLtI(ref Last_Value, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Bx, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), maiJkoTKz6qc3xpQLJWb.wnCTpAOhu9w);
						num3 = 34;
						continue;
					case 14:
						if (flag4)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 31;
							}
							continue;
						}
						goto case 25;
					case 30:
						flag4 = Snap_Size > 0;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 50;
						}
						continue;
					case 18:
						if (!flag3)
						{
							num3 = 27;
							continue;
						}
						goto case 42;
					case 22:
					case 26:
						if ((uint)(mouse_Event - 5) > 1u)
						{
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 24;
							}
							continue;
						}
						goto case 37;
					case 5:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_PickedPoint_Array, cSTR_DrawingObject.Get_P1(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 28;
						continue;
					case 6:
						Draw_Config.Pic_Width = new decimal(BubjRbTKfbHuYGFWa8Vq.DwUTAOlWLtI(mainCanvas, BubjRbTKfbHuYGFWa8Vq.LlJTKsK9NMh));
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 53;
						}
						continue;
					case 52:
						Point_MouseDown = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, mainCanvas, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 51;
						continue;
					case 46:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextX, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 31;
						continue;
					case 3:
						canvas_Draw_CompleteEventHandler(Mouse_Event, SYS_PickedPoint_Array);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
						{
							num3 = 45;
						}
						continue;
					case 2:
						return;
					case 4:
						return;
					case 7:
						return;
					case 33:
						return;
					case 16:
						cSTR_DrawingObject = dataObject.Select_by_ID(Snap_ID);
						num3 = 5;
						continue;
					case 19:
						flag3 = vmttXaTKPr4SmkCJulKI.DwUTAOlWLtI(P_1, vmttXaTKPr4SmkCJulKI.mytTKSkMIco) == 2;
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 19;
						}
						continue;
					case 41:
						goto IL_0521;
					case 43:
						if (mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Draw_Point)
						{
							num3 = 26;
							continue;
						}
						goto case 40;
					case 47:
						Draw_Config.Pic_Height = new decimal(JycnaFTKa04cKFvWcj8m.DwUTAOlWLtI(mainCanvas, JycnaFTKa04cKFvWcj8m.gDuTKe0n7WA));
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num3 = 6;
						}
						continue;
					case 25:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_PickedPoint_Array, cSTR_Point, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 17;
						continue;
					case 31:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextY, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
						{
							num3 = 2;
						}
						continue;
					case 38:
						cSTR_Point = DEBiXO7LrX(Point_MouseDown);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 30;
						}
						continue;
					case 0:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 46;
						continue;
					case 11:
						if (flag)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 16;
							}
							continue;
						}
						goto case 38;
					case 23:
						goto IL_06db;
					case 20:
						switch (mouseButton)
						{
						case MouseButton.Middle:
							break;
						case MouseButton.Right:
							goto IL_0521;
						case MouseButton.Left:
							goto IL_06db;
						default:
							goto IL_0715;
						}
						goto case 19;
					case 13:
						Zoom_Extent();
						num3 = 4;
						continue;
					case 44:
						canvas_Draw_CompleteEventHandler = Canvas_Draw_CompleteEvent;
						num3 = 50;
						continue;
					case 40:
						canvas_Draw_CompleteEventHandler2 = Canvas_Draw_CompleteEvent;
						num3 = 48;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 46;
						}
						continue;
					case 15:
						cSTR_Point = dsbiOKnfKk(Point_MouseDown);
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 25;
						}
						continue;
					case 32:
						{
							canvas_Draw_CompleteEventHandler2(Mouse_Event, SYS_PickedPoint_Array);
							num3 = 53;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num3 = 1;
							}
							continue;
						}
						IL_0715:
						num3 = 33;
						continue;
						IL_06db:
						flag = Snap_ID > 0;
						num3 = 11;
						continue;
						IL_0521:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 49;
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

	private void pL9igScdqU(object P_0, MouseEventArgs P_1)
	{
		int num = 5;
		bool flag2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
		bool flag10 = default;
		bool flag7 = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event2 = default;
		bool flag4 = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
		bool flag9 = default;
		Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = default;
		bool flag6 = default;
		bool flag3 = default;
		bool flag8 = default;
		bool flag5 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				IL_0010:
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 31:
						Draw_Model();
						num3 = 26;
						continue;
					case 8:
						if (!flag2)
						{
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
							{
								num3 = 25;
							}
							continue;
						}
						goto case 46;
					case 21:
						return;
					case 57:
						goto end_IL_0014;
					case 36:
						goto IL_01e4;
					case 47:
						cSTR_Point = cSTR_DrawingObject.Get_P1();
						num3 = 67;
						continue;
					case 2:
					case 53:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 39;
						continue;
					case 7:
					case 24:
					case 51:
						flag10 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PickedPoint_Array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 1;
						num3 = 32;
						continue;
					case 0:
						flag7 = Snap_ID > 0;
						num3 = 74;
						continue;
					case 66:
					case 75:
						mouse_Event2 = Mouse_Event;
						num3 = 23;
						continue;
					case 40:
						return;
					case 20:
						return;
					case 26:
						return;
					case 30:
						return;
					case 80:
						hNAisvqlO3(cSTR_Point);
						num3 = 33;
						continue;
					case 32:
						goto IL_032b;
					case 16:
						Draw_Model();
						num3 = 20;
						continue;
					case 22:
					case 35:
						flag4 = W3GkE2TphuHHbp5pCtIr.DwUTAOlWLtI(P_1, W3GkE2TphuHHbp5pCtIr.ScdTp9biVee) == MouseButtonState.Pressed;
						num3 = 74;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
						{
							num3 = 11;
						}
						continue;
					case 62:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 65;
						continue;
					case 70:
						if (mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Select)
						{
							num3 = 41;
							continue;
						}
						goto case 72;
					case 25:
					case 61:
						hNAisvqlO3(cSTR_Point2);
						num3 = 29;
						continue;
					case 23:
						switch (mouse_Event2)
						{
						case clsSYS_TYPE.ENUM_MouseEvent.Select:
							break;
						default:
							goto IL_0417;
						case clsSYS_TYPE.ENUM_MouseEvent.Drag:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Pick:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Rec:
							goto IL_0662;
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
							goto IL_0a40;
						}
						goto end_IL_0014;
					case 65:
						cSTR_Point = dsbiOKnfKk(Point_MouseMove);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 80;
						}
						continue;
					case 76:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Point, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 43;
						continue;
					case 37:
						cSTR_Point2 = cSTR_DrawingObject2.Get_P1();
						num3 = 79;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 83;
						}
						continue;
					case 13:
						Last_Object = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PREVIEW_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
						{
							num3 = 17;
						}
						continue;
					case 44:
					case 52:
						flag9 = Last_Object != null;
						num3 = 58;
						continue;
					case 29:
						return;
					case 78:
						return;
					case 55:
						canvas_MouseLeft_MoveEventHandler = Canvas_MouseLeft_MoveEvent;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 1;
						}
						continue;
					case 9:
					case 12:
						goto IL_0545;
					case 34:
						return;
					case 28:
						canvas_MouseLeft_MoveEventHandler(Point_MouseDown, Point_MouseMove, Draw_Config.Scale);
						num3 = 38;
						continue;
					case 58:
						if (!flag9)
						{
							return;
						}
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
						{
							num3 = 31;
						}
						continue;
					case 17:
						flag6 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PREVIEW_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
						num3 = 77;
						continue;
					case 68:
						goto IL_05ee;
					case 6:
						return;
					case 15:
						return;
					case 19:
						return;
					case 38:
						return;
					case 50:
						return;
					case 81:
						return;
					case 27:
						cSTR_DrawingObject = dataObject.Select_by_ID(Snap_ID);
						num3 = 47;
						continue;
					case 54:
						goto IL_0662;
					case 49:
						cSTR_DrawingObject2 = dataObject.Select_by_ID(Snap_ID);
						num3 = 37;
						continue;
					case 46:
						DFXitkt5aS(cSTR_Point);
						num3 = 50;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 30;
						}
						continue;
					case 79:
						m9yim4ycW2(McoiLDf2uC(cSTR_Point2));
						num3 = 25;
						continue;
					case 69:
						goto IL_0701;
					case 4:
						flag3 = dpL5cDTpon87rUZhBJVV.DwUTAOlWLtI(P_1, dpL5cDTpon87rUZhBJVV.AiuTpIjbWst) == MouseButtonState.Pressed;
						num3 = 14;
						continue;
					case 56:
						cSTR_Point = DEBiXO7LrX(Point_MouseMove);
						num3 = 18;
						continue;
					case 60:
						flag8 = Snap_Size > 0;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 69;
						}
						continue;
					case 3:
						Draw_Config.Move(Last_Value, Point_MouseMove, Point_MouseDown);
						num3 = 16;
						continue;
					case 74:
						if (!flag7)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 49;
					case 77:
						if (!flag6)
						{
							goto IL_07d2;
						}
						goto case 71;
					case 63:
						if (flag5)
						{
							num3 = 27;
							continue;
						}
						goto case 60;
					case 11:
						if (!flag4)
						{
							num3 = 75;
							continue;
						}
						goto case 73;
					case 1:
						if (canvas_MouseLeft_MoveEventHandler == null)
						{
							num3 = 80;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
							{
								num3 = 40;
							}
							continue;
						}
						goto case 28;
					case 72:
						fREifi4RWq(Point_MouseDown, Point_MouseMove);
						num3 = 68;
						continue;
					case 10:
						Last_Object = null;
						num3 = 48;
						continue;
					case 39:
						cSTR_Point2 = DEBiXO7LrX(Point_MouseMove);
						num3 = 61;
						continue;
					case 67:
						m9yim4ycW2(McoiLDf2uC(cSTR_Point));
						num3 = 76;
						continue;
					case 71:
						flag = (Last_Object == null) | (Last_Object != zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PREVIEW_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp));
						num3 = 37;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 42;
						}
						continue;
					case 14:
						if (!flag3)
						{
							num3 = 22;
							continue;
						}
						goto case 3;
					case 48:
						Draw_Model();
						num3 = 34;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
						{
							num3 = 55;
						}
						continue;
					case 43:
						BfeieE0B27(cSTR_Point);
						num3 = 51;
						continue;
					case 59:
						flag2 = Mouse_Event == clsSYS_TYPE.ENUM_MouseEvent.Draw_Line;
						num3 = 8;
						continue;
					case 42:
						if (!flag)
						{
							return;
						}
						num3 = 13;
						continue;
					case 18:
						BfeieE0B27(cSTR_Point);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 24;
						}
						continue;
					case 5:
						Point_MouseMove = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, mainCanvas, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 4;
						continue;
					case 41:
					case 64:
						if (mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Drag)
						{
							num3 = 21;
							continue;
						}
						goto case 55;
					case 73:
						mouse_Event = Mouse_Event;
						num3 = 70;
						continue;
					case 45:
						goto IL_0a40;
					case 33:
						{
							BfeieE0B27(cSTR_Point);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 38;
							}
							continue;
						}
						IL_0a40:
						Snap_ID = pqxi6k0kYp(Point_MouseMove);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 10;
						}
						continue;
						IL_0417:
						num3 = 46;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 19;
						}
						continue;
					}
					switch (num2)
					{
					case 1069:
						break;
					default:
						return;
					case 88:
						flag5 = Snap_ID > 0;
						num3 = 63;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
						{
							num3 = 13;
						}
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				Selection_Preview(Point_MouseMove, Point_MouseMove);
				num = 17;
				break;
				IL_032b:
				if (flag10)
				{
					num = 59;
					break;
				}
				return;
				IL_07d2:
				num = 44;
				break;
				IL_0701:
				if (flag8)
				{
					num = 62;
					break;
				}
				goto IL_01e4;
				IL_01e4:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 56;
				break;
				IL_05ee:
				Selection_Preview(Point_MouseDown, Point_MouseMove);
				num = 78;
				break;
				IL_0545:
				aSaiqjYoYn((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PickedPoint_Array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), cSTR_Point, _0020: true);
				num = 50;
				break;
				IL_0662:
				Snap_ID = pqxi6k0kYp(Point_MouseMove);
				num = 88;
				break;
			}
		}
	}

	private void CroidfJ8t8(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 1;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
		bool flag = default;
		Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = default;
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
							goto case 3;
						}
						return;
					case 4:
						switch (mouse_Event)
						{
						case clsSYS_TYPE.ENUM_MouseEvent.Select:
							goto IL_00f8;
						case clsSYS_TYPE.ENUM_MouseEvent.Pick:
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Drag:
							goto IL_0180;
						}
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 2;
						}
						continue;
					case 6:
						return;
					case 0:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 18;
						}
						continue;
					case 5:
						goto IL_00f8;
					case 11:
						if (!flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
							{
								num3 = 23;
							}
							continue;
						}
						goto case 3;
					case 2:
						return;
					case 9:
						return;
					case 13:
						return;
					case 14:
						return;
					case 15:
						return;
					case 10:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 15;
						continue;
					case 8:
						goto IL_0180;
					case 16:
						canvas_MouseLeft_UpEventHandler(Point_MouseDown, Point_MouseUp, Draw_Config.Scale);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						mouse_Event = Mouse_Event;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
						{
							num3 = 4;
						}
						continue;
					case 7:
						Rw3iY82Jw9();
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f != 0)
						{
							num3 = 20;
						}
						continue;
					case 1:
						Point_MouseUp = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, mainCanvas, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
						{
							num3 = 0;
						}
						continue;
					case 12:
						{
							if (canvas_MouseLeft_UpEventHandler == null)
							{
								break;
							}
							goto case 16;
						}
						IL_0180:
						canvas_MouseLeft_UpEventHandler = Canvas_MouseLeft_UpEvent;
						num3 = 12;
						continue;
						IL_00f8:
						Selection_Pick(Point_MouseDown, Point_MouseUp);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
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
			num = 23;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
			{
				num = 6;
			}
		}
	}

	private void d5Di8JmDdf(object P_0, MouseWheelEventArgs P_1)
	{
		int num = 8;
		bool flag = default;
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
						if (num2 == 15)
						{
							return;
						}
						goto IL_004b;
					case 7:
						if (flag)
						{
							goto end_IL_0010;
						}
						goto case 1;
					case 4:
						return;
					case 3:
						if (flag2)
						{
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 0;
							}
							continue;
						}
						break;
					case 2:
					case 5:
						Draw_Model();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 4;
						}
						continue;
					case 8:
						flag = !isCanZoom;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
						{
							num3 = 7;
						}
						continue;
					case 1:
						flag2 = NDqToiTpj8MNu55oI6u9.DwUTAOlWLtI(P_1, NDqToiTpj8MNu55oI6u9.CcCTp5ZGV13) > 0;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 3;
						}
						continue;
					case 0:
						Draw_Config.Zoom_In(Point_MouseMove);
						num3 = 5;
						continue;
					case 6:
						break;
					}
					goto IL_017d;
					IL_004b:
					if (num2 == 996)
					{
						break;
					}
					goto IL_017d;
					IL_017d:
					Draw_Config.Zoom_Out(Point_MouseMove);
					num3 = 2;
				}
				continue;
				end_IL_0010:
				break;
			}
			num = 15;
		}
	}

	private void yWviUdIGQ9(object P_0, SizeChangedEventArgs P_1)
	{
	}

	public void Selection_Preview(Point P1, Point P2)
	{
		int num = 4;
		bool flag2 = default;
		GeometryHitTestParameters geometryHitTestParameters = default;
		RectangleGeometry geometry = default;
		bool flag3 = default;
		bool flag5 = default;
		IEnumerator enumerator = default;
		int num6 = default;
		object obj = default;
		bool flag4 = default;
		int num8 = default;
		bool flag6 = default;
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
						if (num2 != 27)
						{
							goto end_IL_0014;
						}
						if (flag2)
						{
							num3 = 6;
							continue;
						}
						goto case 9;
					case 1:
					case 15:
						geometryHitTestParameters = new GeometryHitTestParameters(geometry);
						num3 = 8;
						continue;
					case 2:
						flag3 = isMultiSelect & !flag5;
						num3 = 17;
						continue;
					case 11:
						geometry = new RectangleGeometry(checked(new Rect(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - (double)SYS_SELECTION_TOLERANCE, W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
						num3 = 20;
						continue;
					case 9:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PREVIEW_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num = 16;
						break;
					case 0:
						return;
					case 5:
						return;
					case 7:
						return;
					case 6:
						Last_Object = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PREVIEW_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 9;
						continue;
					case 10:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num4 = 4;
							}
							while (true)
							{
								switch (num4)
								{
								default:
									if (num6 == 12)
									{
										return;
									}
									if (num6 != 992)
									{
										break;
									}
									goto IL_01a3;
								case 1:
									Selection_Preview_Ex(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx));
									num4 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
									{
										num4 = 9;
									}
									continue;
								case 0:
									if (!flag4)
									{
										int num5 = 10;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
										{
											num5 = 12;
										}
										num6 = num5;
										goto IL_01a3;
									}
									goto case 2;
								case 2:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
									{
										num4 = 12;
									}
									continue;
								case 3:
								case 4:
									break;
									IL_01a3:
									num4 = num6;
									continue;
								}
								flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num4 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num4 = 12;
								}
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
								{
									num7 = 4;
								}
								goto IL_02ef;
							}
							goto IL_0337;
							IL_02ef:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_02eb;
									}
									goto end_IL_02ef;
								case 0:
									goto end_IL_02ef;
								case 2:
									break;
								case 1:
									goto end_IL_02ef;
								}
								goto IL_0337;
								IL_02eb:
								num7 = num8;
								continue;
								end_IL_02ef:
								break;
							}
							goto end_IL_02b2;
							IL_0337:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 != 0)
							{
								num7 = 1;
							}
							goto IL_02ef;
							end_IL_02b2:;
						}
					case 18:
						Selection_Preview_Ex(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx));
						num3 = 5;
						continue;
					case 3:
						if (flag6)
						{
							num3 = 11;
							continue;
						}
						goto case 13;
					case 8:
						jDyGZ8TpHQLcCgQAcXS4.DwUTAOlWLtI(mainCanvas, null, PointHitTestResultCallback, geometryHitTestParameters, jDyGZ8TpHQLcCgQAcXS4.l0STpNNfEVW);
						num3 = 14;
						continue;
					case 12:
						if (flag)
						{
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 2;
					case 19:
						flag6 = (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE) & (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 3;
						}
						continue;
					case 16:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 19;
						continue;
					case 20:
						flag5 = true;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 15;
						}
						continue;
					case 17:
						if (flag3)
						{
							num3 = 10;
							continue;
						}
						goto case 18;
					case 13:
						geometry = new RectangleGeometry(new Rect(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj)));
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PREVIEW_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
						num = 27;
						break;
					case 14:
						flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 12;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				if (num2 != 1008)
				{
					return;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public void Selection_Preview_Ex(object item)
	{
		int num = 10;
		bool flag = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData2 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag3 = default;
		bool flag8 = default;
		Shape shape = default;
		IEnumerator enumerator = default;
		int num6 = default;
		object obj2 = default;
		bool flag7 = default;
		bool flag4 = default;
		bool flag6 = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag5 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = default;
		bool flag5 = default;
		int num8 = default;
		bool flag3 = default;
		bool flag9 = default;
		bool flag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag;
					switch (num3)
					{
					default:
						if (num2 != 31)
						{
							if (num2 == 1012)
							{
								goto end_IL_0014;
							}
							goto case 7;
						}
						flag = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_Selected_ObjectID_Array, sTR_DrawingObject_IndentifyData2.object_id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc) & z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_Selected_ObjectType_Array, sTR_DrawingObject_IndentifyData2.object_type, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
						{
							num3 = 8;
						}
						continue;
					case 13:
						return;
					case 6:
					case 11:
						sTR_DrawingObject_IndentifyData2 = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag3.xdata);
						num = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num = 2;
						}
						break;
					case 17:
					case 24:
						flag8 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE) == null;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
						{
							num3 = 5;
						}
						continue;
					case 15:
						try
						{
							enumerator = dfR63eTKL4F0UfYFeElr.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), dfR63eTKL4F0UfYFeElr.AdPTKXEfwLq);
							int num4 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 != 0)
							{
								num4 = 11;
							}
							while (true)
							{
								int num5;
								clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag4;
								switch (num4)
								{
								default:
									if (num6 != 31)
									{
										if (num6 == 1011)
										{
											goto IL_01d2;
										}
										goto case 6;
									}
									GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-95751889 ^ -1766341040 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.stroke_dash_array }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
									num4 = 16;
									continue;
								case 6:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_PREVIEW_LIST, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj2, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
									{
										num4 = 13;
									}
									continue;
								case 2:
									if (flag7)
									{
										num4 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
										{
											num4 = 21;
										}
										continue;
									}
									goto case 20;
								case 15:
									GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2997AE69 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_color }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
									num5 = 31;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
									{
										num5 = 12;
									}
									goto IL_01ce;
								case 0:
									if (!flag4)
									{
										num4 = 8;
										continue;
									}
									goto case 23;
								case 1:
									flag6 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB796CC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA) == null;
									num4 = 17;
									continue;
								case 23:
									obj2 = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
									{
										num4 = 1;
									}
									continue;
								case 20:
									sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag5.xdata);
									num5 = 7;
									goto IL_01ce;
								case 12:
									flag7 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag5.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num5 = 2;
									goto IL_01ce;
								case 4:
									sTR_Canvas_Tag2 = default;
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
									{
										num4 = 19;
									}
									continue;
								case 17:
									if (flag6)
									{
										goto case 9;
									}
									num4 = 5;
									continue;
								case 3:
									GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x211EF13 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.background_color }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
									num4 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
									{
										num4 = 2;
									}
									continue;
								case 22:
									if (!flag5)
									{
										goto case 9;
									}
									num4 = 30;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
									{
										num4 = 15;
									}
									continue;
								case 9:
								case 10:
								case 11:
								case 13:
								case 14:
								case 21:
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
									{
										num4 = 0;
									}
									continue;
								case 16:
									GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x41F2E851 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_thickness }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
									num4 = 3;
									continue;
								case 7:
									flag5 = (sTR_DrawingObject_IndentifyData2.object_id == sTR_DrawingObject_IndentifyData.object_id) & (sTR_DrawingObject_IndentifyData2.object_type == sTR_DrawingObject_IndentifyData.object_type);
									num4 = 22;
									continue;
								case 5:
								case 18:
								{
									object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB796CC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
									if (obj == null)
									{
										num4 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
										{
											num4 = 0;
										}
										continue;
									}
									sTR_Canvas_Tag4 = (clsCanvas_v2.STR_Canvas_Tag)obj;
									break;
								}
								case 19:
									sTR_Canvas_Tag4 = sTR_Canvas_Tag2;
									break;
								case 8:
									return;
									IL_01ce:
									num6 = num5;
									goto IL_01d2;
									IL_01d2:
									num4 = num6;
									continue;
								}
								sTR_Canvas_Tag5 = sTR_Canvas_Tag4;
								num4 = 12;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e != 0)
								{
									num4 = 28;
								}
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 2;
								goto IL_06c8;
							}
							goto IL_0710;
							IL_0710:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num7 = 1;
							}
							goto IL_06c8;
							IL_06c8:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_06c4;
									}
									goto end_IL_06c8;
								case 2:
									goto end_IL_06c8;
								case 0:
									break;
								case 1:
									goto end_IL_06c8;
								}
								goto IL_0710;
								IL_06c4:
								num7 = num8;
								continue;
								end_IL_06c8:
								break;
							}
						}
					case 22:
						flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag3.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 20;
						continue;
					case 16:
						return;
					case 3:
						num3 = 15;
						continue;
					case 2:
						if (!flag9)
						{
							num3 = 6;
							continue;
						}
						return;
					case 10:
						shape = item as Shape;
						num3 = 9;
						continue;
					case 0:
						return;
					case 21:
						sTR_Canvas_Tag2 = default;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 8;
						}
						continue;
					case 14:
						flag9 = !sTR_Canvas_Tag3.is_ForSelectObject;
						num3 = 2;
						continue;
					case 20:
						if (flag3)
						{
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
							{
								num3 = 16;
							}
							continue;
						}
						goto case 14;
					case 23:
						if (!flag8)
						{
							num3 = 7;
							continue;
						}
						return;
					case 18:
						if (flag2)
						{
							return;
						}
						num3 = 24;
						continue;
					case 5:
						return;
					case 9:
						flag2 = shape == null;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 18;
						}
						continue;
					case 4:
						return;
					case 19:
						return;
					case 1:
						if (flag)
						{
							num3 = 5;
							continue;
						}
						goto case 3;
					case 7:
					case 12:
					{
						object obj3 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE);
						if (obj3 == null)
						{
							num = 21;
							break;
						}
						sTR_Canvas_Tag = (clsCanvas_v2.STR_Canvas_Tag)obj3;
						goto IL_093a;
					}
					case 8:
						{
							sTR_Canvas_Tag = sTR_Canvas_Tag2;
							goto IL_093a;
						}
						IL_093a:
						sTR_Canvas_Tag3 = sTR_Canvas_Tag;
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

	public void Selection_Pick(Point sPoint, Point ePoint)
	{
		int num = 17;
		bool flag7 = default;
		bool flag6 = default;
		bool flag2 = default;
		Object_SelectedEventHandler object_SelectedEventHandler = default;
		bool flag8 = default;
		GeometryHitTestParameters geometryHitTestParameters = default;
		RectangleGeometry geometry = default;
		bool flag3 = default;
		bool flag9 = default;
		bool flag = default;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag4 = default;
		object obj = default;
		bool flag5 = default;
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
						if (num2 != 36)
						{
							if (num2 == 1017)
							{
								goto end_IL_0014;
							}
							goto case 4;
						}
						return;
					case 8:
						flag7 = isMultiSelect & !flag6;
						num = 26;
						break;
					case 29:
						flag2 = false;
						num3 = 8;
						continue;
					case 20:
						object_SelectedEventHandler(RCPiN8uDSEYRG9OBvss.MKGu8Q8gke(SYS_SELECTED_LIST));
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 4;
						}
						continue;
					case 9:
						if (object_SelectedEventHandler != null)
						{
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
							{
								num3 = 22;
							}
							continue;
						}
						return;
					case 23:
						object_SelectedEventHandler = Object_SelectedEvent;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 11;
						}
						continue;
					case 11:
						flag8 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 18;
						continue;
					case 5:
					case 7:
						geometryHitTestParameters = new GeometryHitTestParameters(geometry);
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num3 = 13;
						}
						continue;
					case 14:
						return;
					case 13:
						jDyGZ8TpHQLcCgQAcXS4.DwUTAOlWLtI(mainCanvas, null, PointHitTestResultCallback, geometryHitTestParameters, jDyGZ8TpHQLcCgQAcXS4.l0STpNNfEVW);
						num3 = 11;
						continue;
					case 18:
						if (flag8)
						{
							num3 = 14;
							continue;
						}
						goto case 29;
					case 16:
						flag3 = (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref ePoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE) & (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref ePoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE);
						num3 = 21;
						continue;
					case 17:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
						{
							num3 = 16;
						}
						continue;
					case 24:
						if (!flag9)
						{
							num3 = 15;
							continue;
						}
						goto case 28;
					case 10:
					case 22:
						geometry = new RectangleGeometry(new Rect(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref ePoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref ePoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref ePoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref ePoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj)));
						num3 = 5;
						continue;
					case 3:
						if (!flag)
						{
							num = 36;
							break;
						}
						goto case 23;
					case 28:
						flag2 = true;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 2;
						}
						continue;
					case 4:
						SYS_Selected_ObjectType_Array = N6eiGyW0pe();
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
						{
							num3 = 1;
						}
						continue;
					case 25:
						flag6 = true;
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
						{
							num3 = 23;
						}
						continue;
					case 26:
						if (flag7)
						{
							num3 = 12;
							continue;
						}
						goto case 0;
					case 27:
						return;
					case 2:
					case 6:
					case 15:
						SYS_Selected_ObjectID_Array = m6xiQlvwj2();
						num3 = 4;
						continue;
					case 12:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num4 = 2;
							}
							while (true)
							{
								switch (num4)
								{
								case 3:
									break;
								default:
									if (num6 != 15 && num6 == 995)
									{
										goto IL_0490;
									}
									goto case 2;
								case 2:
								case 4:
									flag4 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
									{
										num4 = 10;
									}
									continue;
								case 1:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
									{
										num4 = 1;
									}
									continue;
								case 0:
									flag5 = Selection_Pick_Ex(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), flag6);
									num4 = 7;
									continue;
								case 6:
									flag2 = true;
									num4 = 4;
									continue;
								case 7:
									if (!flag5)
									{
										int num5 = 15;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
										{
											num5 = 15;
										}
										num6 = num5;
										goto IL_0490;
									}
									goto case 6;
								case 5:
									{
										if (!flag4)
										{
											num4 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
											{
												num4 = 6;
											}
											continue;
										}
										goto case 1;
									}
									IL_0490:
									num4 = num6;
									continue;
								}
								break;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num7 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
								{
									num7 = 5;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 989)
										{
											num7 = num8;
											continue;
										}
										break;
									case 1:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num7 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
										{
											num7 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
							}
						}
						goto case 2;
					case 21:
						if (!flag3)
						{
							num3 = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
							{
								num3 = 22;
							}
							continue;
						}
						goto case 19;
					case 1:
						flag = flag2;
						num = 3;
						break;
					case 19:
						geometry = new RectangleGeometry(checked(new Rect(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - (double)SYS_SELECTION_TOLERANCE, W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 25;
						}
						continue;
					case 0:
						flag9 = Selection_Pick_Ex(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), flag6);
						num3 = 24;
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

	public bool Selection_Pick_Ex(object item, bool isByPoint)
	{
		int num = 29;
		bool result = default;
		bool flag7 = default;
		bool flag3 = default;
		bool flag = default;
		bool flag6 = default;
		Shape shape = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag3 = default;
		bool flag4 = default;
		bool flag5 = default;
		bool flag2 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag;
					switch (num3)
					{
					default:
						if (num2 != 47)
						{
							if (num2 == 1028)
							{
								goto end_IL_0014;
							}
							goto case 23;
						}
						goto case 38;
					case 0:
						result = true;
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 17;
						}
						continue;
					case 35:
						if (!flag7)
						{
							num3 = 27;
							continue;
						}
						goto case 3;
					case 22:
						if (!flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 26;
					case 10:
						result = true;
						num3 = 34;
						continue;
					case 26:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_SELECTED_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 36;
						}
						continue;
					case 6:
					case 27:
						flag = isByPoint;
						num = 15;
						break;
					case 12:
					case 30:
						flag6 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE) == null;
						num3 = 23;
						continue;
					case 32:
					case 33:
						flag7 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_SELECTED_LIST, sTR_Canvas_Tag3.xdata, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 35;
						}
						continue;
					case 39:
						result = false;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
					case 2:
					case 5:
					case 14:
					case 16:
					case 17:
					case 34:
					case 40:
						return result;
					case 7:
						if (flag4)
						{
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
							{
								num3 = 19;
							}
							continue;
						}
						goto case 8;
					case 13:
					case 36:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_SELECTED_LIST, sTR_Canvas_Tag3.xdata, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 10;
						continue;
					case 28:
						flag5 = shape == null;
						num3 = 4;
						continue;
					case 25:
						kqoPh3Tpxr0PuscMa0Qb.DwUTAOlWLtI(SYS_SELECTED_LIST, sTR_Canvas_Tag3.xdata, kqoPh3Tpxr0PuscMa0Qb.fl4Tp4EJxyN);
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						if (!flag5)
						{
							num3 = 31;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
							{
								num3 = 30;
							}
							continue;
						}
						goto case 21;
					case 8:
						flag2 = !sTR_Canvas_Tag3.is_ForSelectObject;
						num3 = 37;
						continue;
					case 9:
					case 18:
						result = false;
						num3 = 14;
						continue;
					case 20:
						result = false;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
						{
							num3 = 5;
						}
						continue;
					case 31:
						flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag3.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 7;
						}
						continue;
					case 23:
						if (!flag6)
						{
							num = 47;
							break;
						}
						goto case 20;
					case 19:
						result = false;
						num3 = 2;
						continue;
					case 29:
						shape = item as Shape;
						num3 = 28;
						continue;
					case 38:
					{
						object obj = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE);
						if (obj == null)
						{
							num3 = 11;
							continue;
						}
						sTR_Canvas_Tag = (clsCanvas_v2.STR_Canvas_Tag)obj;
						goto IL_050e;
					}
					case 11:
						sTR_Canvas_Tag2 = default;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 == 0)
						{
							num3 = 24;
						}
						continue;
					case 37:
						if (!flag2)
						{
							num3 = 33;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 21;
							}
							continue;
						}
						goto case 39;
					case 15:
						if (!flag)
						{
							num3 = 18;
							continue;
						}
						goto case 25;
					case 3:
						flag3 = !isMultiSelect;
						num = 22;
						break;
					case 21:
						result = false;
						num = 40;
						break;
					case 24:
						{
							sTR_Canvas_Tag = sTR_Canvas_Tag2;
							goto IL_050e;
						}
						IL_050e:
						sTR_Canvas_Tag3 = sTR_Canvas_Tag;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 != 0)
						{
							num3 = 47;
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

	public HitTestResultBehavior PointHitTestResultCallback(HitTestResult result)
	{
		int num = 14;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = default;
		bool flag3 = default;
		object obj2 = default;
		bool flag2 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag3 = default;
		HitTestResultBehavior result2 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag;
					switch (num3)
					{
					default:
						if (num2 != 22)
						{
							if (num2 == 1003)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						sTR_Canvas_Tag = sTR_Canvas_Tag2;
						goto IL_02c1;
					case 10:
						flag3 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116C4184 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA) != null;
						num3 = 3;
						continue;
					case 11:
						flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag3.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 1;
						}
						continue;
					case 2:
						sTR_Canvas_Tag2 = default;
						num = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
						{
							num = 22;
						}
						break;
					case 4:
					case 6:
					case 8:
						return result2;
					case 14:
						flag = OSZPUhTpiAM1XnPO4HVw.DwUTAOlWLtI(SnrmC9Tp7BPAT8RBHlK6.DwUTAOlWLtI(result, SnrmC9Tp7BPAT8RBHlK6.JCWTpykPnTy), OSZPUhTpiAM1XnPO4HVw.jVZTpr3wbTF) == mainCanvas;
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 10;
						}
						continue;
					case 3:
						if (flag3)
						{
							num3 = 12;
							continue;
						}
						goto case 0;
					case 13:
						if (!flag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 18;
							}
							continue;
						}
						goto case 15;
					case 7:
						result2 = HitTestResultBehavior.Continue;
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 4;
						}
						continue;
					case 9:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, SnrmC9Tp7BPAT8RBHlK6.DwUTAOlWLtI(result, SnrmC9Tp7BPAT8RBHlK6.JCWTpykPnTy), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 7;
						continue;
					case 1:
						if (flag2)
						{
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
							{
								num3 = 20;
							}
							continue;
						}
						goto case 0;
					case 15:
						obj2 = SnrmC9Tp7BPAT8RBHlK6.DwUTAOlWLtI(result, SnrmC9Tp7BPAT8RBHlK6.JCWTpykPnTy);
						num3 = 10;
						continue;
					case 0:
					case 5:
						result2 = HitTestResultBehavior.Continue;
						num3 = 6;
						continue;
					case 12:
						{
							object obj = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj2, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A4935E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							if (obj == null)
							{
								num = 2;
								break;
							}
							sTR_Canvas_Tag = (clsCanvas_v2.STR_Canvas_Tag)obj;
							goto IL_02c1;
						}
						IL_02c1:
						sTR_Canvas_Tag3 = sTR_Canvas_Tag;
						num3 = 11;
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

	private clsSYS_TYPE.cSTR_Point McoiLDf2uC(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 2;
		clsSYS_TYPE.cSTR_Point result = default;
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
					result = new clsSYS_TYPE.cSTR_Point(Draw_Config.Doi_Toa_Do_X(P_0.X), Draw_Config.Doi_Toa_Do_Y(P_0.Y));
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 != 0)
					{
						num2 = 1;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_00a5;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00a5;
				IL_00a5:
				return result;
			}
		}
	}

	private clsSYS_TYPE.cSTR_Point DEBiXO7LrX(Point P_0)
	{
		int num = 2;
		clsSYS_TYPE.cSTR_Point result = default;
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
					result = new clsSYS_TYPE.cSTR_Point(Draw_Config.Doi_Toa_Do_X_Nguoc(new decimal(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj))), Draw_Config.Doi_Toa_Do_Y_Nguoc(new decimal(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu))));
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
					{
						num2 = 6;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_00bb;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_00bb;
				IL_00bb:
				return result;
			}
		}
	}

	private int pqxi6k0kYp(Point P_0)
	{
		int num = 5;
		_Closure_0024__128_002D0 obj = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
		bool flag = default;
		int result = default;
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
						if (num2 != 16 && num2 == 997)
						{
							goto end_IL_0014;
						}
						goto case 2;
					case 4:
						obj._0024VB_0024Me = this;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						obj = new _Closure_0024__128_002D0();
						num3 = 4;
						continue;
					case 6:
						cSTR_DrawingObject = dataObject.Where(obj._Lambda_0024__0).FirstOrDefault();
						num3 = 8;
						continue;
					case 8:
						flag = cSTR_DrawingObject != null;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 0;
						}
						continue;
					case 7:
						break;
					case 2:
					case 3:
						return result;
					case 9:
						result = cSTR_DrawingObject.id;
						num3 = 2;
						continue;
					case 1:
						obj._0024VB_0024Local_xPoint = DEBiXO7LrX(P_0);
						num3 = 6;
						continue;
					case 0:
						if (flag)
						{
							num3 = 9;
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
			result = 0;
			num = 16;
		}
	}

	private clsSYS_TYPE.cSTR_Point dsbiOKnfKk(Point P_0)
	{
		int num = 2;
		clsSYS_TYPE.cSTR_Point result = default;
		decimal x = default;
		decimal y = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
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
						if (num2 == 11)
						{
							result = new clsSYS_TYPE.cSTR_Point(x, y);
							num3 = 4;
							continue;
						}
						goto end_IL_0014;
					case 3:
					case 4:
						return result;
					case 2:
						cSTR_Point = DEBiXO7LrX(P_0);
						num3 = 1;
						continue;
					case 0:
						break;
					case 1:
						x = new decimal(T0MN8JCYbRMDHi2qwwM.rRBCqAM9d3(cSTR_Point.X, Snap_Size, _0020: false));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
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
			while (num2 == 992);
			y = new decimal(T0MN8JCYbRMDHi2qwwM.rRBCqAM9d3(cSTR_Point.Y, Snap_Size, _0020: false));
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
			{
				num = 6;
			}
		}
	}

	private ArrayList m6xiQlvwj2()
	{
		int num = 2;
		ArrayList result = default;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		bool flag2 = default;
		int object_id = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		bool flag = default;
		string xText = default;
		int num7 = default;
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
				case 3:
					result = arrayList;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
					{
						num2 = 9;
					}
					break;
				case 2:
					arrayList = new ArrayList();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
					{
						num2 = 1;
					}
					break;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_SELECTED_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 9;
						while (true)
						{
							int num5;
							switch (num3)
							{
							default:
								if (num4 != 17)
								{
									if (num4 == 997)
									{
										goto IL_00b5;
									}
								}
								else if (!flag2)
								{
									num3 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f != 0)
									{
										num3 = 15;
									}
									continue;
								}
								goto case 0;
							case 5:
								object_id = sTR_DrawingObject_IndentifyData.object_id;
								num5 = 2;
								goto IL_00b1;
							case 3:
								if (!flag)
								{
									num3 = 6;
									continue;
								}
								goto case 8;
							case 8:
								AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, object_id, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
								{
									num3 = 9;
								}
								continue;
							case 6:
							case 7:
							case 9:
								flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num5 = 17;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
								{
									num5 = 4;
								}
								goto IL_00b1;
							case 4:
								sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(xText);
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
								{
									num3 = 5;
								}
								continue;
							case 0:
								xText = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
								num3 = 4;
								continue;
							case 2:
								flag = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(arrayList, object_id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
								num3 = 3;
								continue;
							case 1:
								break;
								IL_00b1:
								num4 = num5;
								goto IL_00b5;
								IL_00b5:
								num3 = num4;
								continue;
							}
							break;
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
							{
								num6 = 1;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 989)
									{
										num6 = num7;
										continue;
									}
									break;
								case 1:
									break;
								case 0:
									goto end_IL_0293;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num6 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a == 0)
								{
									num6 = 0;
								}
								continue;
								end_IL_0293:
								break;
							}
						}
					}
					goto case 3;
				case 0:
				case 4:
					return result;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private ArrayList N6eiGyW0pe()
	{
		int num = 2;
		ArrayList result = default;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		int object_type = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		bool flag2 = default;
		bool flag = default;
		string xText = default;
		int num7 = default;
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
					goto case 0;
				case 0:
					result = arrayList;
					num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
					{
						num2 = 7;
					}
					break;
				case 1:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_SELECTED_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
						{
							num3 = 1;
						}
						while (true)
						{
							int num5;
							switch (num3)
							{
							default:
								if (num4 != 17)
								{
									if (num4 != 997)
									{
										goto end_IL_00a7;
									}
									goto IL_00a3;
								}
								object_type = (int)sTR_DrawingObject_IndentifyData.object_type;
								num5 = 7;
								goto IL_009f;
							case 1:
							case 5:
							case 6:
								flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
								{
									num3 = 3;
								}
								continue;
							case 3:
								if (!flag2)
								{
									num3 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
									{
										num3 = 0;
									}
									continue;
								}
								goto case 2;
							case 7:
								flag = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(arrayList, object_type, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
								num3 = 8;
								continue;
							case 9:
								sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(xText);
								num5 = 17;
								goto IL_009f;
							case 2:
								xText = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
								num3 = 9;
								continue;
							case 8:
								if (!flag)
								{
									num3 = 6;
									continue;
								}
								break;
							case 4:
								break;
							case 0:
								goto end_IL_00a7;
								IL_00a3:
								num3 = num4;
								continue;
								IL_009f:
								num4 = num5;
								goto IL_00a3;
							}
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, object_type, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
							{
								num3 = 5;
							}
							continue;
							end_IL_00a7:
							break;
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
							{
								num6 = 0;
							}
							while (true)
							{
								switch (num6)
								{
								default:
									if (num7 == 989)
									{
										num6 = num7;
										continue;
									}
									break;
								case 0:
									cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
									num6 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
									{
										num6 = 0;
									}
									continue;
								case 1:
									break;
								}
								break;
							}
						}
					}
					goto case 0;
				case 2:
					arrayList = new ArrayList();
					num2 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
					{
						num2 = 1;
					}
					break;
				case 3:
				case 4:
					return result;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public void Render_Unit_BreakLine(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 3;
		checked
		{
			int num4 = default;
			ArrayList arrayList = default;
			clsCanvas_v2.STR_Canvas_Tag xtag = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point6 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
			clsSYS_TYPE.cSTR_Line cSTR_Line = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point7 = default;
			decimal y = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point8 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
			decimal x = default;
			decimal x2 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point5 = default;
			clsSYS_TYPE.cSTR_Point midPoint = default;
			decimal y2 = default;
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
							if (num2 != 30)
							{
								if (num2 == 1011)
								{
									goto end_IL_0014;
								}
								goto case 6;
							}
							num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(xobject.draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
							{
								num3 = 3;
							}
							continue;
						case 8:
							clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList, isClosed: false, xtag);
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 != 0)
							{
								num3 = 20;
							}
							continue;
						case 6:
							cSTR_Point6 = Helper_Math.Return_Point_In_Line(cSTR_Point3, cSTR_Point2, new decimal(-num4));
							num3 = 9;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 6;
							}
							continue;
						case 10:
							cSTR_Line = new clsSYS_TYPE.cSTR_Line(cSTR_Point3, cSTR_Point2);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
							{
								num3 = 26;
							}
							continue;
						case 5:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point7), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 8;
							continue;
						case 2:
							y = xobject.y1;
							num3 = 11;
							continue;
						case 15:
							break;
						case 0:
							arrayList = new ArrayList();
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
							{
								num3 = 16;
							}
							continue;
						case 19:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point6), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 17;
							continue;
						case 12:
							cSTR_Point8 = Helper_Math.Return_Offset_Point(cSTR_Line, cSTR_Point, new decimal(-num4));
							num3 = 13;
							continue;
						case 17:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point4), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
							{
								num3 = 21;
							}
							continue;
						case 13:
							xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point8), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
							{
								num3 = 22;
							}
							continue;
						case 9:
							cSTR_Point7 = Helper_Math.Return_Point_In_Line(cSTR_Point2, cSTR_Point3, new decimal(-num4));
							num3 = 14;
							continue;
						case 3:
							x = xobject.x1;
							num3 = 25;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
							{
								num3 = 2;
							}
							continue;
						case 11:
							x2 = xobject.x2;
							num3 = 15;
							continue;
						case 22:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 5;
							continue;
						case 21:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point5), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
							{
								num3 = 3;
							}
							continue;
						case 16:
							midPoint = cSTR_Line.Get_MidPoint();
							num3 = 6;
							continue;
						case 4:
							cSTR_Point2 = new clsSYS_TYPE.cSTR_Point(x2, y2);
							num3 = 10;
							continue;
						case 7:
							cSTR_Point5 = Helper_Math.Return_Offset_Point(cSTR_Line, cSTR_Point4, new decimal(num4));
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f != 0)
							{
								num3 = 12;
							}
							continue;
						case 14:
							cSTR_Point4 = Helper_Math.Return_Point_In_Line(midPoint, cSTR_Point3, new decimal(num4));
							num3 = 18;
							continue;
						case 23:
							cSTR_Point3 = new clsSYS_TYPE.cSTR_Point(x, y);
							num3 = 4;
							continue;
						case 18:
							cSTR_Point = Helper_Math.Return_Point_In_Line(midPoint, cSTR_Point2, new decimal(num4));
							num3 = 7;
							continue;
						case 20:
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
				y2 = xobject.y2;
				num = 30;
			}
		}
	}

	public void Render_Unit_Dimention(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 32;
		decimal num4 = default;
		decimal num6 = default;
		clsSYS_TYPE.cSTR_Point midPoint = default;
		clsSYS_TYPE.cSTR_Line cSTR_Line = default;
		decimal text_height = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		decimal x2 = default;
		decimal y2 = default;
		clsSYS_TYPE.cSTR_Point p7 = default;
		clsSYS_TYPE.cSTR_Point p6 = default;
		int num5 = default;
		decimal dim_foot = default;
		clsSYS_TYPE.cSTR_Point p4 = default;
		clsSYS_TYPE.cSTR_Point p5 = default;
		clsSYS_TYPE.cSTR_Point p9 = default;
		decimal delta = default;
		decimal x = default;
		decimal num7 = default;
		clsSYS_TYPE.cSTR_Point p = default;
		clsSYS_TYPE.cSTR_Point p3 = default;
		clsSYS_TYPE.cSTR_Point p8 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		decimal y = default;
		bool flag = default;
		clsSYS_TYPE.cSTR_Point p2 = default;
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
						if (num2 != 40)
						{
							if (num2 == 1021)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						num4 = num6;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num3 = 32;
						}
						continue;
					case 20:
						midPoint = cSTR_Line.Get_MidPoint();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 24;
						}
						continue;
					case 22:
						text_height = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, xobject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 29;
						continue;
					case 5:
						cSTR_Point2 = new clsSYS_TYPE.cSTR_Point(x2, y2);
						num3 = 28;
						continue;
					case 3:
						dataObject_Extent.Add_Line(p7, p6, xobject.layer);
						num3 = 17;
						continue;
					case 33:
						num5 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(xobject.label, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 20;
						continue;
					case 14:
						dim_foot = xobject.dim_foot;
						num3 = 25;
						continue;
					case 8:
						num6 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, xobject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 0;
						}
						continue;
					case 11:
						return;
					case 13:
						p4 = Helper_Math.Return_Xoay_Diem(p5, cSTR_Line.Get_P1(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 4.0));
						num3 = 24;
						continue;
					case 19:
						x2 = xobject.x2;
						num3 = 39;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num3 = 15;
						}
						continue;
					case 2:
						dataObject_Extent.Add_Line(p4, p9, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 26;
						}
						continue;
					case 10:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(Helper_Math.Return_Khoang_Cach(xobject.x1, xobject.y1, xobject.x2, xobject.y2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 30;
						continue;
					case 4:
					{
						clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
						{
							num3 = 25;
						}
						continue;
					}
					case 15:
						y2 = xobject.y2;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
						{
							num3 = 24;
						}
						continue;
					case 0:
						delta = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, xobject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
						{
							num3 = 22;
						}
						continue;
					case 27:
						dataObject_Extent.Add_Line(cSTR_Line, xobject.layer);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 23;
						}
						continue;
					case 32:
						x = xobject.x1;
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 19;
						}
						continue;
					case 25:
						num7 = new decimal((int)xobject.dim_sidevalue);
						num3 = 8;
						continue;
					case 6:
						p = Helper_Math.Return_Xoay_Diem(p3, cSTR_Line.Get_P2(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 4.0));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 26;
						}
						continue;
					case 17:
						dataObject_Extent.Add_Line(cSTR_Point2, p8, xobject.layer);
						num = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
						{
							num = 13;
						}
						break;
					case 28:
						cSTR_Line = Helper_Math.Return_Offset_Line(p7, cSTR_Point2, bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(dim_foot, num7, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun));
						num3 = 27;
						continue;
					case 24:
						p9 = Helper_Math.Return_Xoay_Diem(p5, cSTR_Line.Get_P1(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + 3.9269908169872414));
						num3 = 2;
						continue;
					case 12:
						cSTR_Point = Helper_Math.Return_Offset_Point(cSTR_Line.Get_Anfa(), midPoint, delta);
						num3 = 7;
						continue;
					case 29:
						p7 = new clsSYS_TYPE.cSTR_Point(x, y);
						num3 = 5;
						continue;
					case 18:
						p8 = Helper_Math.Return_Point_In_Line(cSTR_Point2, cSTR_Line.Get_P2(), A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(dim_foot, num6, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP));
						num3 = 3;
						continue;
					case 31:
						y = xobject.y1;
						num3 = 19;
						continue;
					case 23:
						p6 = Helper_Math.Return_Point_In_Line(p7, cSTR_Line.Get_P1(), A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(dim_foot, num6, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP));
						num3 = 18;
						continue;
					case 1:
						p5 = new clsSYS_TYPE.cSTR_Point(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Line.X1, num4, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), cSTR_Line.Y1);
						num3 = 13;
						continue;
					case 30:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xobject.label, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
						{
							num3 = 27;
						}
						continue;
					case 26:
						p2 = Helper_Math.Return_Xoay_Diem(p3, cSTR_Line.Get_P2(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + 3.9269908169872414));
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 16;
						}
						continue;
					case 7:
						dataObject_Extent.Add_Text(cSTR_Point.X, cSTR_Point.Y, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num5, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), text_height, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
						num = 11;
						break;
					case 21:
						p3 = new clsSYS_TYPE.cSTR_Point(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Line.X2, num4, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), cSTR_Line.Y2);
						num3 = 6;
						continue;
					case 9:
						if (flag)
						{
							num3 = 33;
							continue;
						}
						goto case 20;
					case 16:
						dataObject_Extent.Add_Line(p, p2, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
						num3 = 10;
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

	public void Render_Unit_Rebar_Type1(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 8;
		checked
		{
			ArrayList arrayList = default;
			ArrayList arrayList2 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
			clsSYS_TYPE.cSTR_Point p = default;
			clsSYS_TYPE.cSTR_Point p3 = default;
			int num4 = default;
			clsSYS_TYPE.cSTR_Point p2 = default;
			clsCanvas_v2.STR_Canvas_Tag xtag = default;
			bool flag2 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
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
						switch (num3)
						{
						default:
							if (num2 != 33)
							{
								if (num2 == 1014)
								{
									goto end_IL_0014;
								}
								goto case 8;
							}
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 19;
							}
							continue;
						case 23:
							cSTR_Point = Helper_Math.Return_Point_In_Line(p, p3, 15m);
							num3 = 2;
							continue;
						case 22:
							return;
						case 13:
						case 18:
							p3 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2, num4 - 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 3;
							continue;
						case 9:
							p2 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2, num4 + 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 23;
							continue;
						case 19:
						case 21:
							xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
							num3 = 10;
							continue;
						case 8:
							arrayList2 = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(xobject.coors);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
							{
								num3 = 17;
							}
							continue;
						case 10:
							clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList, isClosed: false, xtag);
							num3 = 15;
							continue;
						case 6:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 12;
							continue;
						case 0:
						case 16:
							arrayList = new ArrayList();
							num3 = 25;
							continue;
						case 24:
							if (flag2)
							{
								num = 33;
								break;
							}
							goto case 1;
						case 3:
							p = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2, num4, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 9;
							}
							continue;
						case 11:
							num4 = 1;
							num3 = 4;
							continue;
						case 12:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC(cSTR_Point2), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 26;
							continue;
						case 17:
							flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList2, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 2;
							num3 = 24;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
							{
								num3 = 6;
							}
							continue;
						case 26:
							num4++;
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
							{
								num3 = 22;
							}
							continue;
						case 1:
							num5 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList2, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 2;
							num3 = 11;
							continue;
						case 15:
							return;
						case 14:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2, P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList2, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 21;
							continue;
						case 2:
							cSTR_Point2 = Helper_Math.Return_Point_In_Line(p, p2, 15m);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
							{
								num3 = 2;
							}
							continue;
						case 4:
						case 20:
							if (num4 <= num5)
							{
								num3 = 18;
								continue;
							}
							goto case 14;
						case 7:
							flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList2, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) < 2;
							num = 5;
							break;
						case 5:
							if (flag)
							{
								return;
							}
							num3 = 16;
							continue;
						case 25:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, McoiLDf2uC((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList2, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 17;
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

	public void Render_Unit_RebarNotes_Type1(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 8;
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
		clsSYS_TYPE.STR_BAR_INFO sTR_BAR_INFO = default;
		decimal num4 = default;
		clsSYS_TYPE.cSTR_Line cSTR_Line = default;
		clsSYS_TYPE.KCS_TextAlignment text_alignment = default;
		clsSYS_TYPE.cSTR_Point p_source = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		decimal num6 = default;
		int num5 = default;
		bool flag = default;
		ArrayList arrayList = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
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
							goto case 0;
						}
						dataObject_Extent.Add_Text(cSTR_Point4.X, cSTR_Point4.Y, sTR_BAR_INFO.SH, num4, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.MiddleCenter);
						num3 = 6;
						continue;
					case 13:
						text_alignment = clsSYS_TYPE.KCS_TextAlignment.BottomLeft;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 12;
						}
						continue;
					case 3:
					case 19:
						p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point3, e8pLo0TjY7ciZE9wewhR.DwUTAOlWLtI(num6, e8pLo0TjY7ciZE9wewhR.twRTjmpQ39g));
						num = 10;
						break;
					case 0:
						cSTR_Point4 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point3, NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(num4, NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK));
						num = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 != 0)
						{
							num = 27;
						}
						break;
					case 8:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(xobject.draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num = 7;
						break;
					case 12:
						flag = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point3.X, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
						num3 = 16;
						continue;
					case 15:
						cSTR_Line = new clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3);
						num3 = 2;
						continue;
					case 2:
						num6 = Helper_KCSConfig.Get_TextSpace(num5);
						num = 13;
						break;
					case 14:
						cSTR_Point3 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
						{
							num3 = 22;
						}
						continue;
					case 1:
						Render_Unit_Leader(arrayList, xobject.leader_head_type, new decimal(num5));
						num3 = 20;
						continue;
					case 20:
						return;
					case 10:
						cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line, p_source, num6);
						num3 = 11;
						continue;
					case 4:
						num6 = NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(num6, NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK);
						num3 = 18;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
						{
							num3 = 22;
						}
						continue;
					case 16:
						if (!flag)
						{
							num3 = 19;
							continue;
						}
						goto case 4;
					case 6:
						dataObject_Extent.Add_Circle(cSTR_Point4.X, cSTR_Point4.Y, num4, clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_CIRCLE);
						num3 = 1;
						continue;
					case 7:
						sTR_BAR_INFO = new clsSYS_TYPE.STR_BAR_INFO(xobject.label);
						num3 = 5;
						continue;
					case 18:
						text_alignment = clsSYS_TYPE.KCS_TextAlignment.BottomRight;
						num3 = 3;
						continue;
					case 11:
						num4 = Helper_KCSConfig.Get_TextHeight(num5);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 4;
						}
						continue;
					case 5:
						arrayList = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(xobject.coors);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 == 0)
						{
							num3 = 9;
						}
						continue;
					case 17:
						dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, sTR_BAR_INFO.Get_to_ShowText(), num4, cSTR_Line.Get_Anfa(), text_alignment);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
						{
							num3 = 0;
						}
						continue;
					case 9:
						cSTR_Point = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
						num3 = 14;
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

	public void Render_Unit_Leader(ArrayList pArray, clsSYS_TYPE.ENUM_LeaderHeadType LeaderHeadType, decimal draw_scale)
	{
		int num = 11;
		checked
		{
			clsSYS_TYPE.cSTR_Point p_source = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
			clsSYS_TYPE.cSTR_Point p2 = default;
			decimal num4 = default;
			clsSYS_TYPE.cSTR_Point p = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
			clsSYS_TYPE.ENUM_LeaderHeadType eNUM_LeaderHeadType = default;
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
								goto case 19;
							}
							p_source = Helper_Math.Return_Point_In_Line(cSTR_Point2, p2, num4);
							num = 15;
							break;
						case 14:
							dataObject_Extent.Add_Polyline(pArray, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
							{
								num3 = 13;
							}
							continue;
						case 9:
							dataObject_Extent.Add_Line(p, cSTR_Point2, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
							{
								num3 = 19;
							}
							continue;
						case 0:
							dataObject_Extent.Add_Line(p, cSTR_Point4, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
							{
								num3 = 14;
							}
							continue;
						case 3:
							cSTR_Point2 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 14;
							continue;
						case 8:
							return;
						case 7:
							dataObject_Extent.Add_Stick(cSTR_Point2.X, cSTR_Point2.Y, PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n));
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da == 0)
							{
								num3 = 5;
							}
							continue;
						case 2:
							if (eNUM_LeaderHeadType != clsSYS_TYPE.ENUM_LeaderHeadType.Stick)
							{
								num = 18;
								break;
							}
							goto case 7;
						case 17:
							num4 = new decimal(Helper_KCSConfig.Get_DimExt(PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n)));
							num = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
							{
								num = 5;
							}
							break;
						case 12:
							cSTR_Point4 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point2, p2), p_source, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(num4, NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), 3m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw));
							num3 = 9;
							continue;
						case 6:
							p2 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 2, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 3;
							continue;
						case 16:
						case 18:
							if (eNUM_LeaderHeadType != clsSYS_TYPE.ENUM_LeaderHeadType.Arrow)
							{
								num3 = 21;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
								{
									num3 = 5;
								}
								continue;
							}
							goto case 17;
						case 1:
							return;
						case 11:
						{
							clsSYS_TYPE.cSTR_Point cSTR_Point3 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 10;
							continue;
						}
						case 19:
							dataObject_Extent.Add_Line(cSTR_Point4, cSTR_Point2, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num3 = 23;
							}
							continue;
						case 5:
							return;
						case 15:
							p = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point2, p2), p_source, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(num4, 3m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw));
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 12;
							}
							continue;
						case 10:
						{
							clsSYS_TYPE.cSTR_Point cSTR_Point = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 6;
							continue;
						}
						case 4:
							return;
						case 13:
							eNUM_LeaderHeadType = LeaderHeadType;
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
			}
		}
	}

	public void Render_Unit_Section_Symbol(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 3;
		checked
		{
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
			clsSYS_TYPE.cSTR_Line cSTR_Line = default;
			clsSYS_TYPE.cSTR_Point p_source = default;
			decimal delta = default;
			clsSYS_TYPE.cSTR_Point p3 = default;
			clsSYS_TYPE.cSTR_Point p2 = default;
			int num4 = default;
			decimal num5 = default;
			int num6 = default;
			clsSYS_TYPE.cSTR_Point p4 = default;
			decimal text_height = default;
			string label = default;
			clsSYS_TYPE.cSTR_Point p = default;
			clsSYS_TYPE.cSTR_Point p_source2 = default;
			bool flag = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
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
							if (num2 != 30)
							{
								if (num2 == 1011)
								{
									goto end_IL_0014;
								}
								goto case 11;
							}
							cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line, p_source, delta);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
							{
								num3 = 30;
							}
							continue;
						case 17:
							p_source = Helper_Math.Return_Point_In_Line(p3, p2, new decimal((double)(-num4) / 2.0));
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
							{
								num3 = 8;
							}
							continue;
						case 11:
							num5 = cSTR_Line.Get_Anfa();
							num3 = 21;
							continue;
						case 5:
							cSTR_Line = new clsSYS_TYPE.cSTR_Line(p3, p2);
							num = 30;
							break;
						case 2:
							num4 = kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght * num6;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
							{
								num3 = 12;
							}
							continue;
						case 0:
							return;
						case 23:
							p4 = Helper_Math.Return_Point_In_Line(p3, p2, new decimal(-num4));
							num3 = 17;
							continue;
						case 1:
							text_height = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(num6), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
							num3 = 20;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num3 = 12;
							}
							continue;
						case 19:
							dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, num5, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
							num = 22;
							break;
						case 3:
							num6 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(xobject.draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
							num3 = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
							{
								num3 = 2;
							}
							continue;
						case 16:
							p3 = xobject.Get_P1();
							num = 15;
							break;
						case 9:
							dataObject_Extent.Add_Line(p, p2, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num3 = 28;
							}
							continue;
						case 10:
							dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
							num3 = 13;
							continue;
						case 6:
							p_source2 = Helper_Math.Return_Point_In_Line(p2, p3, new decimal((double)(-num4) / 2.0));
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
							{
								num3 = 12;
							}
							continue;
						case 15:
							p2 = xobject.Get_P2();
							num3 = 23;
							continue;
						case 20:
							label = xobject.label;
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
							{
								num3 = 10;
							}
							continue;
						case 14:
							if (flag)
							{
								num3 = 19;
								continue;
							}
							goto case 10;
						case 13:
							dataObject_Extent.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
							num3 = 7;
							continue;
						case 18:
							dataObject_Extent.Add_Line(p4, p3, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 != 0)
							{
								num3 = 9;
							}
							continue;
						case 4:
							cSTR_Point = Helper_Math.Return_Offset_Point(cSTR_Line, p_source2, delta);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
							{
								num3 = 18;
							}
							continue;
						case 21:
							flag = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) < Math.PI / 4.0;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
							{
								num3 = 14;
							}
							continue;
						case 12:
							delta = Helper_KCSConfig.Get_TextSpace(num6);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
							{
								num3 = 10;
							}
							continue;
						case 22:
							dataObject_Extent.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, num5, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 28;
							}
							continue;
						case 7:
							return;
						case 8:
							p = Helper_Math.Return_Point_In_Line(p2, p3, new decimal(-num4));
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

	static ctrCanvas_v2()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Ibs9Qqw7nUedRKeQUrcR()
	{
		return a3DtGpw7VSA4HpdoN5bm == null;
	}

	internal static ctrCanvas_v2 PAK9tsw70U9eSsvZj3Mo()
	{
		return a3DtGpw7VSA4HpdoN5bm;
	}
}
