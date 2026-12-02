using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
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
public partial class ctrCanvas : UserControl, IComponentConnector
{
	public delegate void Object_SelectedEventHandler(ArrayList xArray);

	public delegate void Canvas_MouseMid_MoveEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseMid_UpEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseLeft_MoveEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseLeft_UpEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_Draw_CompleteEventHandler(clsSYS_TYPE.ENUM_MouseEvent draw_mode, ArrayList point_array);

	private bool _isCanZoom;

	private bool _isMultiSelect;

	private clsSYS_TYPE.ENUM_MouseEvent _Mouse_Event;

	private int _draw_space_border;

	private int _PointSnap_Delta;

	private int _TempLine_Offset;

	private int _DrawPoint_Dx;

	private int _DrawPoint_Dy;

	private int _Snap_Size;

	private clsFunc_GRAPH.cSTR_Graph_2D Draw_Config;

	private clsKCS_DrawingObject_v0.clsKCS_DrawingObjectData dataObject;

	private clsKCS_DrawingObject_v0.clsKCS_DrawingObjectData dataObject_Extent;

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

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Object_SelectedEventHandler Object_SelectedEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_MouseMid_MoveEventHandler Canvas_MouseMid_MoveEvent;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_MouseMid_UpEventHandler Canvas_MouseMid_UpEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseLeft_MoveEventHandler Canvas_MouseLeft_MoveEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseLeft_UpEventHandler Canvas_MouseLeft_UpEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_Draw_CompleteEventHandler Canvas_Draw_CompleteEvent;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("mainGrid")]
	private Grid _mainGrid;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("mainCanvas")]
	private Canvas _mainCanvas;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("stpInfo")]
	private StackPanel _stpInfo;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblXY")]
	private TextBlock _lblXY;

	private static ctrCanvas hjmSDjw72YPfStKOB8vO;

	public bool isCanZoom
	{
		get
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
						result = _isCanZoom;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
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
					case 0:
						return;
					case 1:
						_isCanZoom = value;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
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

	public bool isMultiSelect
	{
		get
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
					result = _isMultiSelect;
					num2 = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
					{
						num2 = 0;
					}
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
					_isMultiSelect = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
					{
						num2 = 0;
					}
				}
			}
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 1:
						return draw_space_border;
					case 2:
						draw_space_border = _draw_space_border;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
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
					_draw_space_border = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	public clsSYS_TYPE.ENUM_MouseEvent Mouse_Event
	{
		get
		{
			int num = 1;
			clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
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
						return mouse_Event;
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
					mouse_Event = _Mouse_Event;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
					{
						num2 = 1;
					}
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
						_Mouse_Event = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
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
						goto IL_0025;
					case 2:
						pointSnap_Delta = _PointSnap_Delta;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num2 = 1;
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
					return pointSnap_Delta;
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
						_PointSnap_Delta = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
						{
							num2 = 3;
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
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return snap_Size;
					case 1:
						snap_Size = _Snap_Size;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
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
						_Snap_Size = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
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
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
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
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						_DrawPoint_Dx = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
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

	public int DrawPoint_Dy
	{
		get
		{
			int num = 1;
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
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 2:
						return drawPoint_Dy;
					case 1:
						drawPoint_Dy = _DrawPoint_Dy;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 != 0)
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
						_DrawPoint_Dy = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num2 = 1;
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

	public int TempLine_Offset
	{
		get
		{
			int num = 1;
			int tempLine_Offset = default;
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
						tempLine_Offset = _TempLine_Offset;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf != 0)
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
					return tempLine_Offset;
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
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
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
					_mainGrid = value;
					num2 = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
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
					case 1:
						_mainCanvas = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num2 = 2;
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
					_stpInfo = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c == 0)
					{
						num2 = 3;
					}
				}
			}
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
					_lblXY = value;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
					{
						num2 = 5;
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
			Object_SelectedEventHandler object_SelectedEventHandler = default;
			Object_SelectedEventHandler object_SelectedEventHandler2 = default;
			Object_SelectedEventHandler value2 = default;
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
								if ((object)object_SelectedEventHandler == object_SelectedEventHandler2)
								{
									num3 = 4;
									continue;
								}
								break;
							}
							goto end_IL_0014;
						case 1:
							value2 = (Object_SelectedEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(object_SelectedEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							goto end_IL_0010;
						case 3:
							object_SelectedEventHandler = Object_SelectedEvent;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
							{
								num3 = 5;
							}
							continue;
						case 4:
							return;
						case 2:
							break;
						}
						object_SelectedEventHandler2 = object_SelectedEventHandler;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
						{
							num3 = 1;
						}
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				while (num2 == 992);
				object_SelectedEventHandler = Interlocked.CompareExchange(ref Object_SelectedEvent, value2, object_SelectedEventHandler2);
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Object_SelectedEventHandler object_SelectedEventHandler2 = default;
			Object_SelectedEventHandler value2 = default;
			Object_SelectedEventHandler object_SelectedEventHandler = default;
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
							goto IL_007b;
						case 0:
							object_SelectedEventHandler2 = Interlocked.CompareExchange(ref Object_SelectedEvent, value2, object_SelectedEventHandler);
							num3 = 2;
							continue;
						case 3:
							break;
						case 1:
							return;
						case 2:
							if ((object)object_SelectedEventHandler2 == object_SelectedEventHandler)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto IL_007b;
						case 4:
							{
								value2 = (Object_SelectedEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(object_SelectedEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							IL_007b:
							object_SelectedEventHandler = object_SelectedEventHandler2;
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
				while (num2 == 992);
				object_SelectedEventHandler2 = Object_SelectedEvent;
				num = 11;
			}
		}
	}

	public event Canvas_MouseMid_MoveEventHandler Canvas_MouseMid_Move
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = default;
			Canvas_MouseMid_MoveEventHandler value2 = default;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2 = default;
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
							default:
								goto end_IL_0010;
							case 11:
								goto IL_00b5;
							}
							break;
						case 4:
							canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref Canvas_MouseMid_MoveEvent, value2, canvas_MouseMid_MoveEventHandler2);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num3 = 11;
							}
							continue;
						case 1:
							goto end_IL_0010;
						case 0:
							return;
						case 3:
							if ((object)canvas_MouseMid_MoveEventHandler == canvas_MouseMid_MoveEventHandler2)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto end_IL_0010;
						case 2:
							{
								canvas_MouseMid_MoveEventHandler = Canvas_MouseMid_MoveEvent;
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
								{
									num3 = 1;
								}
								continue;
							}
							IL_00b5:
							value2 = (Canvas_MouseMid_MoveEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseMid_MoveEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
				num = 11;
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 3;
			Canvas_MouseMid_MoveEventHandler value2 = default;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2 = default;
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
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							value2 = (Canvas_MouseMid_MoveEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseMid_MoveEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref Canvas_MouseMid_MoveEvent, value2, canvas_MouseMid_MoveEventHandler2);
							num3 = 4;
							continue;
						case 1:
							return;
						case 3:
							canvas_MouseMid_MoveEventHandler = Canvas_MouseMid_MoveEvent;
							num3 = 2;
							continue;
						case 2:
							canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
							num = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
							{
								num = 11;
							}
							break;
						case 4:
							if ((object)canvas_MouseMid_MoveEventHandler == canvas_MouseMid_MoveEventHandler2)
							{
								num = 1;
								break;
							}
							goto case 2;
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

	public event Canvas_MouseMid_UpEventHandler Canvas_MouseMid_Up
	{
		[CompilerGenerated]
		add
		{
			int num = 3;
			Canvas_MouseMid_UpEventHandler value2 = default;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2 = default;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = default;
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
								value2 = (Canvas_MouseMid_UpEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseMid_UpEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
								{
									num3 = 10;
								}
								continue;
							}
							goto end_IL_0014;
						case 4:
							return;
						case 1:
							if ((object)canvas_MouseMid_UpEventHandler == canvas_MouseMid_UpEventHandler2)
							{
								num3 = 4;
								continue;
							}
							break;
						case 2:
							break;
						case 3:
							canvas_MouseMid_UpEventHandler = Canvas_MouseMid_UpEvent;
							num3 = 2;
							continue;
						case 0:
							canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref Canvas_MouseMid_UpEvent, value2, canvas_MouseMid_UpEventHandler2);
							num3 = 8;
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
				while (num2 == 992);
				canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Canvas_MouseMid_UpEventHandler value2 = default;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2 = default;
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
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							value2 = (Canvas_MouseMid_UpEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseMid_UpEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe != 0)
							{
								num3 = 2;
							}
							continue;
						case 3:
							canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref Canvas_MouseMid_UpEvent, value2, canvas_MouseMid_UpEventHandler2);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 3;
							}
							continue;
						case 2:
							canvas_MouseMid_UpEventHandler = Canvas_MouseMid_UpEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							break;
						case 4:
							if ((object)canvas_MouseMid_UpEventHandler == canvas_MouseMid_UpEventHandler2)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
								{
									num3 = 0;
								}
								continue;
							}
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
				canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
				num = 6;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
				{
					num = 11;
				}
			}
		}
	}

	public event Canvas_MouseLeft_MoveEventHandler Canvas_MouseLeft_Move
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
			Canvas_MouseLeft_MoveEventHandler value2 = default;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2 = default;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = default;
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
							value2 = (Canvas_MouseLeft_MoveEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseLeft_MoveEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							break;
						case 0:
							return;
						case 3:
							if ((object)canvas_MouseLeft_MoveEventHandler == canvas_MouseLeft_MoveEventHandler2)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
								{
									num3 = 0;
								}
								continue;
							}
							break;
						case 2:
							canvas_MouseLeft_MoveEventHandler = Canvas_MouseLeft_MoveEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c630664aa89c4b8bb1e64e3e6d5e20c7 == 0)
							{
								num3 = 1;
							}
							continue;
						case 4:
							canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref Canvas_MouseLeft_MoveEvent, value2, canvas_MouseLeft_MoveEventHandler2);
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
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
				canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
				{
					num = 1;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = default;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2 = default;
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
								goto case 2;
							}
							return;
						case 4:
							if ((object)canvas_MouseLeft_MoveEventHandler == canvas_MouseLeft_MoveEventHandler2)
							{
								break;
							}
							goto case 1;
						case 1:
							canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
							{
								num3 = 3;
							}
							continue;
						case 2:
							canvas_MouseLeft_MoveEventHandler = Canvas_MouseLeft_MoveEvent;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							value2 = (Canvas_MouseLeft_MoveEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseLeft_MoveEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref Canvas_MouseLeft_MoveEvent, value2, canvas_MouseLeft_MoveEventHandler2);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
				{
					num = 2;
				}
			}
		}
	}

	public event Canvas_MouseLeft_UpEventHandler Canvas_MouseLeft_Up
	{
		[CompilerGenerated]
		add
		{
			int num = 2;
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
								goto case 4;
							}
							return;
						case 2:
							canvas_MouseLeft_UpEventHandler = Canvas_MouseLeft_UpEvent;
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 6;
							}
							continue;
						case 0:
							value2 = (Canvas_MouseLeft_UpEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_MouseLeft_UpEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 4;
							continue;
						case 4:
							canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref Canvas_MouseLeft_UpEvent, value2, canvas_MouseLeft_UpEventHandler2);
							num3 = 3;
							continue;
						case 3:
							if ((object)canvas_MouseLeft_UpEventHandler == canvas_MouseLeft_UpEventHandler2)
							{
								break;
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
				num = 7;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 2;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2 = default;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = default;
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
							return;
						case 4:
							if ((object)canvas_MouseLeft_UpEventHandler2 == canvas_MouseLeft_UpEventHandler)
							{
								break;
							}
							goto case 1;
						case 2:
							canvas_MouseLeft_UpEventHandler2 = Canvas_MouseLeft_UpEvent;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num3 = 1;
							}
							continue;
						case 3:
							canvas_MouseLeft_UpEventHandler2 = Interlocked.CompareExchange(ref Canvas_MouseLeft_UpEvent, value2, canvas_MouseLeft_UpEventHandler);
							num3 = 4;
							continue;
						case 1:
							canvas_MouseLeft_UpEventHandler = canvas_MouseLeft_UpEventHandler2;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
							{
								num3 = 0;
							}
							continue;
						case 0:
							value2 = (Canvas_MouseLeft_UpEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_MouseLeft_UpEventHandler, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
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
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
				{
					num = 11;
				}
			}
		}
	}

	public event Canvas_Draw_CompleteEventHandler Canvas_Draw_Complete
	{
		[CompilerGenerated]
		add
		{
			int num = 4;
			Canvas_Draw_CompleteEventHandler value2 = default;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2 = default;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = default;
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
							goto IL_0081;
						case 3:
							value2 = (Canvas_Draw_CompleteEventHandler)GlxU9iTTxTY4uAeVhqiQ.DwUTAOlWLtI(canvas_Draw_CompleteEventHandler2, value, GlxU9iTTxTY4uAeVhqiQ.fDNTT4swDxE);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
							{
								num3 = 4;
							}
							continue;
						case 1:
							if ((object)canvas_Draw_CompleteEventHandler == canvas_Draw_CompleteEventHandler2)
							{
								num3 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto IL_0081;
						case 0:
							return;
						case 4:
							break;
						case 2:
							{
								canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref Canvas_Draw_CompleteEvent, value2, canvas_Draw_CompleteEventHandler2);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc == 0)
								{
									num3 = 5;
								}
								continue;
							}
							IL_0081:
							canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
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
				canvas_Draw_CompleteEventHandler = Canvas_Draw_CompleteEvent;
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
				{
					num = 11;
				}
			}
		}
		[CompilerGenerated]
		remove
		{
			int num = 4;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = default;
			Canvas_Draw_CompleteEventHandler value2 = default;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2 = default;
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
							canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref Canvas_Draw_CompleteEvent, value2, canvas_Draw_CompleteEventHandler2);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 4;
							}
							continue;
						case 4:
							canvas_Draw_CompleteEventHandler = Canvas_Draw_CompleteEvent;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num3 = 5;
							}
							continue;
						case 3:
							canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							if ((object)canvas_Draw_CompleteEventHandler == canvas_Draw_CompleteEventHandler2)
							{
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 3;
						case 2:
							return;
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
				value2 = (Canvas_Draw_CompleteEventHandler)UwJWg9TT7RCHsApFP9S2.DwUTAOlWLtI(canvas_Draw_CompleteEventHandler2, value, UwJWg9TT7RCHsApFP9S2.UkjTTyTvbIA);
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
				{
					num = 11;
				}
			}
		}
	}

	private void lwDiou7K3N()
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
						if (num2 != 9)
						{
							if (num2 == 990)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						FMRnaUTKpxD95382uCtH.DwUTAOlWLtI(bgwDrawMain, FqIiIjGMNh, FMRnaUTKpxD95382uCtH.abxTKVZZD99);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						tO0OwoTKneANwa7w74a1.DwUTAOlWLtI(bgwDrawMain, pNZihvBAFi, tO0OwoTKneANwa7w74a1.QO0TK0OnVuE);
						num = 2;
						break;
					case 2:
						return;
					case 1:
						bgwDrawMain = new BackgroundWorker();
						num = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num = 9;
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

	private void FqIiIjGMNh(object P_0, DoWorkEventArgs P_1)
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
				Voq9YGTKcx5VcEdn9fI3.DwUTAOlWLtI(this, Voq9YGTKcx5VcEdn9fI3.YbtTKEVL2gV).Invoke(gkti9rKIoT);
				num2 = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void pNZihvBAFi(object P_0, RunWorkerCompletedEventArgs P_1)
	{
	}

	private void gkti9rKIoT()
	{
		int num = 5;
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
							goto case 10;
						}
						dataObject_Extent.Clear();
						num3 = 9;
						continue;
					case 10:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_TextY, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d != 0)
						{
							num3 = 0;
						}
						continue;
					case 4:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_Rec, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 5;
						}
						continue;
					case 3:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Snap_Object, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 17;
						}
						continue;
					case 6:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_Point, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num = 4;
						break;
					case 0:
						return;
					case 9:
						Ppii5AWqeb(dataObject);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 1;
						}
						continue;
					case 1:
						Ppii5AWqeb(dataObject_Extent);
						num = 2;
						break;
					case 8:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_TextX, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 10;
						continue;
					case 7:
						IuDk7jThfsXhMIS9NrfY.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), Temp_Line, IuDk7jThfsXhMIS9NrfY.z7YThs1rF4d);
						num3 = 6;
						continue;
					case 2:
						mp4iHrFPX6();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
						{
							num3 = 3;
						}
						continue;
					case 5:
						zABfisTKDPP1fMDttOWb.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), zABfisTKDPP1fMDttOWb.dS8TKRLMuFf);
						num = 17;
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

	public ctrCanvas()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 36;
		int num3 = default;
		Ellipse ellipse = default;
		Rectangle rectangle = default;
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
					goto case 15;
				}
				McIgICTCQr4ejv106760.DwUTAOlWLtI(Temp_Line, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num2 = 24;
				goto IL_0036;
			case 33:
				Temp_Rec = new Rectangle();
				num = 21;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c == 0)
				{
					num = 8;
				}
				break;
			case 28:
				ellipse = null;
				num = 14;
				break;
			case 52:
				VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(Snap_Object, Snap_Object_Size, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
				num2 = 43;
				goto IL_0036;
			case 1:
				Temp_Point_Size = 6;
				num = 40;
				break;
			case 51:
				LpKuv0TBTWplRPl3kDwW.DwUTAOlWLtI(Temp_Line, 100.0, LpKuv0TBTWplRPl3kDwW.YLsTBw8h1rx);
				num = 52;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
				{
					num = 53;
				}
				break;
			case 42:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(rectangle, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 4;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
				{
					num = 18;
				}
				break;
			case 23:
				SYS_HIT_RESULT_LIST = new ArrayList();
				num = 32;
				break;
			case 45:
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(Snap_Object, Snap_Object_Size, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num = 52;
				break;
			case 27:
				SYS_SELECTED_LIST = new ArrayList();
				num = 8;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
				{
					num = 35;
				}
				break;
			case 24:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 22;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
				{
					num = 33;
				}
				break;
			case 20:
				hhsniBTBzwGijOH26hS4.DwUTAOlWLtI(Snap_Object, VerticalAlignment.Top, hhsniBTBzwGijOH26hS4.FKNTbAdE2mQ);
				num = 60;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
				{
					num = 19;
				}
				break;
			case 3:
				dataObject = new clsKCS_DrawingObject_v0.clsKCS_DrawingObjectData();
				num = 8;
				break;
			case 18:
				rectangle = null;
				num = 38;
				break;
			case 15:
				Snap_Object = new Rectangle();
				num = 46;
				break;
			case 10:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(rectangle, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num = 38;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
				{
					num = 48;
				}
				break;
			case 8:
				dataObject_Extent = new clsKCS_DrawingObject_v0.clsKCS_DrawingObjectData();
				num = 29;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
				{
					num = 49;
				}
				break;
			case 16:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(rectangle, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 10;
				break;
			case 41:
				Temp_Line = new Line();
				num = 13;
				break;
			case 37:
				Draw_Space_Border = 100;
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
				{
					num = 57;
				}
				break;
			case 22:
			{
				TextBlock textBlock2 = new TextBlock();
				Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(textBlock2, 12.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
				owRUefTCByPCqB7FLfDH.DwUTAOlWLtI(textBlock2, new FontFamily(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AEC5AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808)), owRUefTCByPCqB7FLfDH.RHNTCbXtW9R);
				vF181uThYNQRIQugR2mM.DwUTAOlWLtI(textBlock2, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock2, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1200, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				Ml8BQ5TCLpDbtg8x4Jak.DwUTAOlWLtI(textBlock2, new RotateTransform(-90.0, 0.0, 0.0), Ml8BQ5TCLpDbtg8x4Jak.fF6TCX1Glru);
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(textBlock2, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				Temp_TextY = textBlock2;
				num = 44;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
				{
					num = 11;
				}
				break;
			}
			case 7:
				Helper_KCSConfig.File_Load_KCS_Config();
				num = 37;
				break;
			case 32:
				InitializeComponent();
				num = 26;
				break;
			case 2:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(ellipse, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num2 = 50;
				goto IL_0036;
			case 25:
				VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(ellipse, Temp_Point_Size, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
				num2 = 29;
				goto IL_0036;
			case 29:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(ellipse, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 2;
				break;
			case 34:
				ellipse = Temp_Point;
				num = 11;
				break;
			case 46:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(Snap_Object, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num = 12;
				break;
			case 35:
				SYS_Selected_ObjectID_Array = new ArrayList();
				num = 5;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c != 0)
				{
					num = 54;
				}
				break;
			case 39:
				b8RkaYTCzte9d1GfCcLd.DwUTAOlWLtI(Temp_Line, 10.0, b8RkaYTCzte9d1GfCcLd.HILTBAnTVRy);
				num = 14;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
				{
					num = 51;
				}
				break;
			case 31:
				SYS_PREVIEW_LIST = new ArrayList();
				num = 23;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
				{
					num = 29;
				}
				break;
			case 26:
				lwDiou7K3N();
				num2 = 7;
				goto IL_0036;
			case 9:
				SYS_SELECTION_TOLERANCE = 10;
				num = 31;
				break;
			case 53:
				fPGwB1TBoxT6ehd0prn8.DwUTAOlWLtI(Temp_Line, 200.0, fPGwB1TBoxT6ehd0prn8.HTXTBIhWgZF);
				num = 6;
				break;
			case 13:
				EOqFJOTCPtjnc4q3LAjD.DwUTAOlWLtI(Temp_Line, 10.0, EOqFJOTCPtjnc4q3LAjD.k8OTCSGuoAL);
				num2 = 39;
				goto IL_0036;
			case 40:
				SYS_PickedPoint_Array = new ArrayList();
				num = 17;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
				{
					num = 27;
				}
				break;
			case 6:
				rvAgDjTC6YvmBB376CT8.DwUTAOlWLtI(Temp_Line, 2.0, rvAgDjTC6YvmBB376CT8.exwTCONZbP6);
				num2 = 61;
				goto IL_0036;
			case 38:
				Temp_Point = new Ellipse();
				num = 34;
				break;
			case 48:
				sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(rectangle, new SolidColorBrush(qSwHUkTbuTTGls8xewiV.DwUTAOlWLtI(32, byte.MaxValue, 0, 0, qSwHUkTbuTTGls8xewiV.sqPTbCfRh5k)), sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
				num2 = 42;
				goto IL_0036;
			case 11:
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(ellipse, Temp_Point_Size, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num = 32;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
				{
					num = 25;
				}
				break;
			case 5:
				SYS_Selected_ObjectType_Array = new ArrayList();
				num = 33;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
				{
					num = 9;
				}
				break;
			case 21:
				rectangle = Temp_Rec;
				num = 54;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
				{
					num = 4;
				}
				break;
			case 12:
				McIgICTCQr4ejv106760.DwUTAOlWLtI(Snap_Object, O2DkN9Tb2fY5m6vQ9VHO.DwUTAOlWLtI(O2DkN9Tb2fY5m6vQ9VHO.RCZTbKHTgwt), McIgICTCQr4ejv106760.pIFTCGQ9rd8);
				num = 18;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 != 0)
				{
					num = 45;
				}
				break;
			case 14:
			{
				TextBlock textBlock = new TextBlock();
				Mt02uBTCuaYilM686KUm.DwUTAOlWLtI(textBlock, 12.0, Mt02uBTCuaYilM686KUm.nFTTCC9C6qn);
				owRUefTCByPCqB7FLfDH.DwUTAOlWLtI(textBlock, new FontFamily(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3CDB5B22 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27)), owRUefTCByPCqB7FLfDH.RHNTCbXtW9R);
				vF181uThYNQRIQugR2mM.DwUTAOlWLtI(textBlock, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(textBlock, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1200, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(textBlock, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				Temp_TextX = textBlock;
				num = 22;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
				{
					num = 19;
				}
				break;
			}
			case 17:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(ellipse, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 60;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
				{
					num = 28;
				}
				break;
			case 0:
				PointSnap_Delta = 20;
				num = 47;
				break;
			case 36:
				Draw_Config = new clsFunc_GRAPH.cSTR_Graph_2D();
				num = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
				{
					num = 55;
				}
				break;
			case 43:
				LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
				num = 52;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
				{
					num = 20;
				}
				break;
			case 4:
				i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(rectangle, 100.0, i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
				num = 57;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
				{
					num = 30;
				}
				break;
			case 44:
				return;
			case 49:
				Snap_Object_Size = 12;
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
				{
					num = 1;
				}
				break;
			case 50:
				sIsSYETBhdRohTSIHrcL.DwUTAOlWLtI(ellipse, NAKk6ATKY3AOc5ADZEJr.DwUTAOlWLtI(NAKk6ATKY3AOc5ADZEJr.EiPTKmpkYWw), sIsSYETBhdRohTSIHrcL.afXTB9U4Awi);
				num2 = 17;
				goto IL_0036;
			case 47:
				TempLine_Offset = 40;
				num = 15;
				break;
			case 30:
				VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(rectangle, 100.0, VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
				num = 16;
				break;
			case 19:
				{
					vF181uThYNQRIQugR2mM.DwUTAOlWLtI(Snap_Object, HorizontalAlignment.Left, vF181uThYNQRIQugR2mM.E70Thm8wcYH);
					num = 14;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
					{
						num = 41;
					}
					break;
				}
				IL_003a:
				num = num3;
				break;
				IL_0036:
				num3 = num2;
				goto IL_003a;
			}
		}
	}

	public void Clear_Selection()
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Point, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 9;
						}
						continue;
					case 9:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextY, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 4;
						continue;
					case 3:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_SELECTED_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num3 = 2;
						}
						continue;
					case 0:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 8;
						continue;
					case 8:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextX, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_Selected_ObjectType_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 5;
						continue;
					case 5:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 3;
						}
						continue;
					case 4:
						Draw_Model();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 6;
						}
						continue;
					case 7:
						break;
					case 2:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_Selected_ObjectID_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num3 = 13;
						}
						continue;
					case 6:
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
			LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
			num = 16;
		}
	}

	public void Set_DrawingObjectData(clsKCS_DrawingObject_v0.clsKCS_DrawingObjectData xDrawingObjectData)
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
				dataObject = xDrawingObjectData;
				num2 = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
				{
					num2 = 6;
				}
			}
		}
	}

	public void Set_BackGound(Brush xbrush)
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
					ddi6GgTKtDKnitX0JdpV.DwUTAOlWLtI(mainCanvas, xbrush, ddi6GgTKtDKnitX0JdpV.Y4ETKqGLnv9);
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
					{
						num2 = 3;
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

	private void zb6ij88vtc(clsKCS_DrawingObject.cSTR_DrawingObject P_0, ref decimal P_1, ref decimal P_2, ref decimal P_3, ref decimal P_4, bool P_5 = false)
	{
		int num = 8;
		decimal x6 = default;
		decimal r = default;
		bool flag2 = default;
		decimal y2 = default;
		decimal y4 = default;
		decimal x2 = default;
		bool flag = default;
		decimal x4 = default;
		bool flag5 = default;
		decimal y = default;
		decimal x3 = default;
		decimal y6 = default;
		decimal y3 = default;
		bool flag6 = default;
		decimal x = default;
		clsSYS_TYPE.KCS_DrawingObjectType type_id = default;
		IEnumerator enumerator = default;
		ArrayList arrayList = default;
		int num5 = default;
		decimal y5 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		bool flag3 = default;
		decimal x5 = default;
		bool flag4 = default;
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
						if (num2 != 78)
						{
							if (num2 == 1059)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						P_1 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(x6, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
						num3 = 54;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 != 0)
						{
							num3 = 49;
						}
						continue;
					case 20:
						if (!flag2)
						{
							num3 = 31;
							continue;
						}
						goto case 40;
					case 27:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y2, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num = 32;
						break;
					case 67:
						y4 = P_0.y1;
						num3 = 43;
						continue;
					case 13:
						return;
					case 63:
						P_1 = x2;
						num3 = 6;
						continue;
					case 38:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y4, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 37;
						continue;
					case 47:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x2, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 19;
						continue;
					case 45:
						x6 = P_0.x1;
						num = 60;
						break;
					case 50:
						P_4 = y2;
						num3 = 42;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 18;
						}
						continue;
					case 56:
						flag = P_5;
						num3 = 24;
						continue;
					case 12:
						return;
					case 22:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x4, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num3 = 43;
						}
						continue;
					case 32:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y2, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 11;
						continue;
					case 18:
						return;
					case 42:
						if (!flag5)
						{
							num3 = 15;
							continue;
						}
						goto case 63;
					case 6:
						P_3 = y;
						num3 = 54;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 71;
						}
						continue;
					case 17:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 != 0)
						{
							num3 = 62;
						}
						continue;
					case 26:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x3, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 66;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
						{
							num3 = 38;
						}
						continue;
					case 15:
					case 61:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x2, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 47;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
						{
							num3 = 14;
						}
						continue;
					case 4:
						return;
					case 10:
						return;
					case 11:
						return;
					case 23:
						return;
					case 30:
						return;
					case 35:
						return;
					case 44:
						return;
					case 68:
						return;
					case 64:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(x6, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 53;
						continue;
					case 60:
						y6 = P_0.y1;
						num3 = 55;
						continue;
					case 14:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y3, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 12;
						continue;
					case 58:
						flag2 = P_5;
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 19;
						}
						continue;
					case 66:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(y6, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num = 69;
						break;
					case 54:
						P_3 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(y6, r, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
						num3 = 36;
						continue;
					case 69:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(y6, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 58;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
						{
							num3 = 10;
						}
						continue;
					case 37:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y3, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 57;
						continue;
					case 41:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x3, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
						{
							num3 = 47;
						}
						continue;
					case 28:
						P_4 = y;
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
						{
							num3 = 35;
						}
						continue;
					case 62:
						goto IL_0594;
					case 33:
						if (flag6)
						{
							num = 78;
							break;
						}
						goto case 64;
					case 49:
						y = P_0.y1;
						num3 = 59;
						continue;
					case 51:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 27;
						continue;
					case 53:
						P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(x6, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 66;
						continue;
					case 55:
						r = P_0.r;
						num3 = 48;
						continue;
					case 21:
					case 31:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x4, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 41;
						continue;
					case 0:
						P_4 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(y6, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
						{
							num3 = 52;
						}
						continue;
					case 36:
						P_2 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(x6, r, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
						{
							num3 = 20;
						}
						continue;
					case 1:
					case 39:
						P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 51;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
						{
							num3 = 30;
						}
						continue;
					case 48:
						flag6 = P_5;
						num3 = 33;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 10;
						}
						continue;
					case 59:
						flag5 = P_5;
						num3 = 42;
						continue;
					case 40:
						P_1 = x4;
						num3 = 9;
						continue;
					case 7:
						switch (type_id)
						{
						case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
							break;
						case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
						case clsSYS_TYPE.KCS_DrawingObjectType.Rectangule:
						case clsSYS_TYPE.KCS_DrawingObjectType.BlockATT:
							return;
						case clsSYS_TYPE.KCS_DrawingObjectType.Line:
							goto IL_0594;
						default:
							goto IL_0804;
						case clsSYS_TYPE.KCS_DrawingObjectType.Polyline:
						case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
							goto IL_0cf7;
						case clsSYS_TYPE.KCS_DrawingObjectType.Text:
							goto IL_0d0f;
						case clsSYS_TYPE.KCS_DrawingObjectType.Block:
							goto IL_0d7f;
						}
						goto case 45;
					case 19:
						P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
						num3 = 17;
						continue;
					case 9:
						P_3 = y4;
						num3 = 65;
						continue;
					case 5:
						P_4 = y4;
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
						{
							num3 = 44;
						}
						continue;
					case 52:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 10;
							while (true)
							{
								switch (num4)
								{
								case 4:
									return;
								case 6:
									return;
								default:
									if (num5 != 25)
									{
										if (num5 == 1005)
										{
											goto IL_08b8;
										}
										goto case 3;
									}
									P_4 = y5;
									num4 = 6;
									continue;
								case 5:
									y5 = cSTR_Point.Y;
									num4 = 9;
									continue;
								case 2:
									P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y5, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
									{
										num4 = 12;
									}
									continue;
								case 11:
									P_3 = y5;
									num4 = 15;
									continue;
								case 0:
									if (!flag3)
									{
										num4 = 6;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
										{
											num4 = 4;
										}
										continue;
									}
									break;
								case 17:
									P_2 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_2, x5, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
									num4 = 15;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
									{
										num4 = 1;
									}
									continue;
								case 14:
									P_1 = x5;
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
									{
										num4 = 11;
									}
									continue;
								case 15:
								{
									P_2 = x5;
									int num6 = 25;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
									{
										num6 = 12;
									}
									num5 = num6;
									goto IL_08b8;
								}
								case 9:
									flag4 = P_5;
									num4 = 25;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
									{
										num4 = 7;
									}
									continue;
								case 1:
									P_3 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_3, y5, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
									num4 = 2;
									continue;
								case 13:
								case 16:
									P_1 = f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(P_1, x5, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2);
									num4 = 17;
									continue;
								case 7:
									if (!flag4)
									{
										num4 = 16;
										continue;
									}
									goto case 14;
								case 3:
									x5 = cSTR_Point.X;
									num4 = 5;
									continue;
								case 10:
								case 12:
									flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
									{
										num4 = 0;
									}
									continue;
								case 8:
									break;
									IL_08b8:
									num4 = num5;
									continue;
								}
								cSTR_Point = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
								num4 = 3;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
								{
									num7 = 1;
								}
								goto IL_0bb9;
							}
							goto IL_0c01;
							IL_0bb9:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_0bb5;
									}
									goto end_IL_0bb9;
								case 1:
									goto end_IL_0bb9;
								case 2:
									break;
								case 0:
									goto end_IL_0bb9;
								}
								goto IL_0c01;
								IL_0bb5:
								num7 = num8;
								continue;
								end_IL_0bb9:
								break;
							}
							goto end_IL_0b7c;
							IL_0c01:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
							{
								num7 = 4;
							}
							goto IL_0bb9;
							end_IL_0b7c:;
						}
					case 29:
						y2 = P_0.y1;
						num3 = 56;
						continue;
					case 65:
						P_2 = x4;
						num3 = 62;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 5;
						}
						continue;
					case 57:
						P_4 = RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(P_4, y4, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR);
						num3 = 14;
						continue;
					case 46:
						P_2 = x;
						num3 = 50;
						continue;
					case 43:
						x3 = P_0.x2;
						num3 = 16;
						continue;
					case 71:
						P_2 = x2;
						num3 = 28;
						continue;
					case 3:
						P_1 = x;
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb != 0)
						{
							num3 = 6;
						}
						continue;
					case 34:
						goto IL_0cf7;
					case 70:
						goto IL_0d0f;
					case 25:
						P_3 = y2;
						num = 46;
						break;
					case 16:
						y3 = P_0.y2;
						num3 = 58;
						continue;
					case 8:
						type_id = P_0.type_id;
						num3 = 7;
						continue;
					case 2:
						goto IL_0d7f;
					case 24:
						{
							if (!flag)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
								{
									num3 = 1;
								}
								continue;
							}
							goto case 3;
						}
						IL_0d7f:
						x = P_0.x1;
						num3 = 61;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num3 = 29;
						}
						continue;
						IL_0d0f:
						x2 = P_0.x1;
						num3 = 49;
						continue;
						IL_0cf7:
						arrayList = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(P_0.coors);
						num = 52;
						break;
						IL_0804:
						num = 13;
						break;
						IL_0594:
						x4 = P_0.x1;
						num3 = 67;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 != 0)
						{
							num3 = 43;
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

	public void Zoom_Extent()
	{
		int num = 8;
		bool flag = default;
		decimal xmin = default;
		decimal xmax = default;
		decimal ymin = default;
		decimal ymax = default;
		IEnumerator enumerator = default;
		int num5 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
		bool flag2 = default;
		int num8 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							if (num2 == 999)
							{
								goto end_IL_0014;
							}
							goto case 9;
						}
						flag = dataObject.Count() == 0;
						num3 = 2;
						continue;
					case 1:
						return;
					case 3:
						return;
					case 10:
						Draw_Config.Zoom_Extent_Ex(xmin, xmax, ymin, ymax, Draw_Space_Border);
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
						{
							num3 = 18;
						}
						continue;
					case 0:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(dataObject.Select_All(), MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
							{
								num4 = 3;
							}
							while (true)
							{
								int num6;
								switch (num4)
								{
								default:
									if (num5 != 12)
									{
										if (num5 == 992)
										{
											goto IL_00e9;
										}
										goto case 3;
									}
									zb6ij88vtc(cSTR_DrawingObject2, ref xmin, ref xmax, ref ymin, ref ymax);
									num6 = 4;
									goto IL_00e5;
								case 3:
								case 4:
									flag2 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
									{
										num4 = 1;
									}
									continue;
								case 2:
									cSTR_DrawingObject2 = (clsKCS_DrawingObject.cSTR_DrawingObject)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num6 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
									{
										num6 = 12;
									}
									goto IL_00e5;
								case 1:
									if (!flag2)
									{
										num4 = 8;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
										{
											num4 = 0;
										}
										continue;
									}
									goto case 2;
								case 0:
									break;
									IL_00e5:
									num5 = num6;
									goto IL_00e9;
									IL_00e9:
									num4 = num5;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 2;
								goto IL_0205;
							}
							goto IL_0229;
							IL_0229:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num7 = 0;
							}
							goto IL_0205;
							IL_0205:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_0201;
									}
									break;
								case 1:
									break;
								case 2:
									goto end_IL_0205;
								case 0:
									goto end_IL_0205;
								}
								goto IL_0229;
								IL_0201:
								num7 = num8;
								continue;
								end_IL_0205:
								break;
							}
						}
						goto case 10;
					case 7:
						break;
					case 5:
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num3 = 0;
						}
						continue;
					case 8:
						q0JmJvTHBBnlhQTPskD1.DwUTAOlWLtI(mainCanvas, q0JmJvTHBBnlhQTPskD1.qGdTHbgReL3);
						num3 = 7;
						continue;
					case 9:
						Draw_Model();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						zb6ij88vtc(cSTR_DrawingObject, ref xmin, ref xmax, ref ymin, ref ymax, _0020: true);
						num3 = 5;
						continue;
					case 6:
					case 11:
						cSTR_DrawingObject = (clsKCS_DrawingObject.cSTR_DrawingObject)dataObject.xTable.Select_Row_First("");
						num3 = 4;
						continue;
					case 2:
						if (flag)
						{
							return;
						}
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num3 = 8;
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
			Draw_Config = new clsFunc_GRAPH.cSTR_Graph_2D(new decimal(BubjRbTKfbHuYGFWa8Vq.DwUTAOlWLtI(mainCanvas, BubjRbTKfbHuYGFWa8Vq.LlJTKsK9NMh)), new decimal(JycnaFTKa04cKFvWcj8m.DwUTAOlWLtI(mainCanvas, JycnaFTKa04cKFvWcj8m.gDuTKe0n7WA)));
			num = 18;
		}
	}

	public void Draw_Model()
	{
		int num = 1;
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
						switch (num2)
						{
						case 990:
							goto end_IL_0014;
						case 9:
							return;
						}
						goto end_IL_0010;
					case 1:
						flag = !WkY5lETKMM0NgJRdQA1Y.DwUTAOlWLtI(bgwDrawMain, WkY5lETKMM0NgJRdQA1Y.bAQTKvxkAas);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						if (flag)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num3 = 2;
							}
							continue;
						}
						return;
					case 2:
						goto end_IL_0010;
						end_IL_0014:
						break;
					}
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			YMJbqXTKgqLn8O2eA9u4.DwUTAOlWLtI(bgwDrawMain, YMJbqXTKgqLn8O2eA9u4.dOATKdlBSm7);
			num = 9;
		}
	}

	private void Ppii5AWqeb(clsKCS_DrawingObject_v0.clsKCS_DrawingObjectData P_0)
	{
		int num = 2;
		IEnumerator enumerator4 = default;
		ArrayList arrayList5 = default;
		int num36 = default;
		IEnumerator enumerator5 = default;
		ArrayList arrayList7 = default;
		int num39 = default;
		bool flag10 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point5 = default;
		decimal x = default;
		decimal y = default;
		ArrayList arrayList6 = default;
		int num41 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
		clsCanvas_v2.STR_Canvas_Tag xtag2 = default;
		bool flag9 = default;
		int num43 = default;
		bool flag = default;
		IEnumerator enumerator = default;
		string xQuery = default;
		int num21 = default;
		decimal num14 = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
		bool flag4 = default;
		string label = default;
		decimal num12 = default;
		decimal num6 = default;
		decimal num5 = default;
		clsCanvas_v2.STR_Canvas_Tag xtag = default;
		decimal num15 = default;
		bool isBold = default;
		decimal num19 = default;
		object Value_ = default;
		object Value_2 = default;
		ArrayList arrayList2 = default;
		clsSYS_TYPE.cSTR_Point p = default;
		decimal num29 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		bool flag2 = default;
		ArrayList arrayList4 = default;
		decimal num31 = default;
		decimal num30 = default;
		decimal num27 = default;
		decimal num18 = default;
		ArrayList pArray = default;
		clsSYS_TYPE.KCS_DrawingObjectType type_id = default;
		string label2 = default;
		decimal num28 = default;
		decimal num20 = default;
		bool flag5 = default;
		bool flag8 = default;
		IEnumerator enumerator3 = default;
		ArrayList arrayList3 = default;
		bool flag7 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
		int num26 = default;
		bool flag6 = default;
		decimal num16 = default;
		decimal num13 = default;
		IEnumerator enumerator2 = default;
		ArrayList arrayList = default;
		int num8 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		bool flag3 = default;
		int num11 = default;
		int num33 = default;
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
							goto case 2;
						}
						try
						{
							enumerator4 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList5, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num34 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
							{
								num34 = 8;
							}
							while (true)
							{
								int num35;
								switch (num34)
								{
								default:
									if (num36 != 20)
									{
										if (num36 == 1000)
										{
											goto IL_00c1;
										}
										goto case 10;
									}
									try
									{
										enumerator5 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList7, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num37 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
										{
											num37 = 1;
										}
										while (true)
										{
											int num38;
											switch (num37)
											{
											default:
												if (num39 != 14)
												{
													if (num39 == 994)
													{
														goto IL_0217;
													}
													goto case 2;
												}
												goto end_IL_021b;
											case 1:
											case 5:
												flag10 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator5, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num37 = 10;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
												{
													num37 = 0;
												}
												break;
											case 4:
												cSTR_Point5 = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator5, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
												num38 = 6;
												goto IL_0213;
											case 6:
												x = Draw_Config.Doi_Toa_Do_X(cSTR_Point5.X);
												num37 = 7;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
												{
													num37 = 2;
												}
												break;
											case 0:
												if (!flag10)
												{
													num38 = 7;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
													{
														num38 = 14;
													}
													goto IL_0213;
												}
												goto case 4;
											case 2:
												y = Draw_Config.Doi_Toa_Do_Y(cSTR_Point5.Y);
												num37 = 3;
												break;
											case 3:
												{
													AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList6, new clsSYS_TYPE.cSTR_Point(x, y), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
													num37 = 5;
													break;
												}
												IL_0217:
												num37 = num39;
												break;
												IL_0213:
												num39 = num38;
												goto IL_0217;
											}
											continue;
											end_IL_021b:
											break;
										}
									}
									finally
									{
										int num40;
										if (!(enumerator5 is IDisposable))
										{
											num40 = 2;
											goto IL_037b;
										}
										goto IL_03c3;
										IL_03c3:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator5 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num40 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
										{
											num40 = 0;
										}
										goto IL_037b;
										IL_037b:
										while (true)
										{
											switch (num40)
											{
											default:
												if (num41 == 990)
												{
													goto IL_0377;
												}
												goto end_IL_037b;
											case 2:
												goto end_IL_037b;
											case 1:
												break;
											case 0:
												goto end_IL_037b;
											}
											goto IL_03c3;
											IL_0377:
											num40 = num41;
											continue;
											end_IL_037b:
											break;
										}
									}
									goto case 3;
								case 11:
									arrayList7 = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(cSTR_DrawingObject2.coors);
									num34 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
									{
										num34 = 14;
									}
									continue;
								case 10:
									xtag2.xdata = cSTR_DrawingObject2.indentify_data;
									num34 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
									{
										num34 = 20;
									}
									continue;
								case 12:
									if (!flag9)
									{
										num34 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
										{
											num34 = 7;
										}
										continue;
									}
									goto case 2;
								case 3:
									xtag2 = clsCanvas_v2.Get_CanvasTag_by_Layer(cSTR_DrawingObject2.layer);
									num34 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
									{
										num34 = 10;
									}
									continue;
								case 2:
									cSTR_DrawingObject2 = (clsKCS_DrawingObject.cSTR_DrawingObject)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator4, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num34 = 11;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
									{
										num34 = 15;
									}
									continue;
								case 6:
									xtag2.background_color = FO7lnLTK8HPtGTDEVWpQ.DwUTAOlWLtI(mainCanvas, FO7lnLTK8HPtGTDEVWpQ.lcvTKUCX0tv);
									num34 = 7;
									continue;
								case 0:
									xtag2.border_color = FO7lnLTK8HPtGTDEVWpQ.DwUTAOlWLtI(mainCanvas, FO7lnLTK8HPtGTDEVWpQ.lcvTKUCX0tv);
									num34 = 3;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
									{
										num34 = 6;
									}
									continue;
								case 7:
									xtag2.is_ForSelectObject = cSTR_DrawingObject2.is_ForSelectObject;
									num34 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
									{
										num34 = 1;
									}
									continue;
								case 5:
								case 8:
									flag9 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator4, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num34 = 12;
									continue;
								case 1:
									clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList6, xtag2, cSTR_DrawingObject2.is_filled);
									num35 = 5;
									goto IL_00bd;
								case 9:
									arrayList6 = new ArrayList();
									num35 = 20;
									goto IL_00bd;
								case 4:
									break;
									IL_00bd:
									num36 = num35;
									goto IL_00c1;
									IL_00c1:
									num34 = num36;
									continue;
								}
								break;
							}
						}
						finally
						{
							int num42;
							if (!(enumerator4 is IDisposable))
							{
								num42 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
								{
									num42 = 2;
								}
								goto IL_0542;
							}
							goto IL_0566;
							IL_0542:
							while (true)
							{
								switch (num42)
								{
								default:
									if (num43 == 990)
									{
										goto IL_053e;
									}
									goto end_IL_0542;
								case 0:
									break;
								case 2:
									goto end_IL_0542;
								case 1:
									goto end_IL_0542;
								}
								goto IL_0566;
								IL_053e:
								num42 = num43;
								continue;
								end_IL_0542:
								break;
							}
							goto end_IL_0505;
							IL_0566:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator4 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num42 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
							{
								num42 = 8;
							}
							goto IL_0542;
							end_IL_0505:;
						}
						goto case 7;
					case 2:
						flag = P_0.Count() == 0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
						{
							num3 = 12;
						}
						continue;
					case 6:
						return;
					case 3:
						goto end_IL_0010;
					case 0:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(P_0.Select_Row(xQuery), MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num4 = 7;
							}
							while (true)
							{
								int num17;
								switch (num4)
								{
								default:
									if (num21 != 118)
									{
										if (num21 == 1098)
										{
											goto IL_0666;
										}
										goto case 23;
									}
									num14 = Draw_Config.Doi_Toa_Do_Y(cSTR_DrawingObject.y2);
									num4 = 82;
									break;
								case 46:
									flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(1, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 108;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
									{
										num4 = 44;
									}
									break;
								case 56:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 80;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
									{
										num4 = 102;
									}
									break;
								case 12:
									num15 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, new decimal(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Bar_BendingRadius), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 76;
									break;
								case 81:
									isBold = true;
									num4 = 43;
									break;
								case 62:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num19, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: true);
									num4 = 93;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c != 0)
									{
										num4 = 100;
									}
									break;
								case 32:
									num5 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num17 = 88;
									goto IL_0662;
								case 21:
									num12 = Draw_Config.Doi_Toa_Do_X(cSTR_DrawingObject.x1);
									num4 = 38;
									break;
								case 88:
									num12 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_2, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 9;
									break;
								case 84:
									clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, cSTR_DrawingObject.is_filled);
									num4 = 28;
									break;
								case 22:
									Value_ = num6;
									num4 = 39;
									break;
								case 37:
									arrayList2 = new ArrayList();
									num4 = 36;
									break;
								case 50:
									Value_2 = num12;
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
									{
										num4 = 60;
									}
									break;
								case 92:
									p = new clsSYS_TYPE.cSTR_Point(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_DrawingObject.x1, num29, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), cSTR_DrawingObject.y1);
									num4 = 115;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
									{
										num4 = 58;
									}
									break;
								case 58:
									cSTR_Point2 = Helper_Math.Return_Xoay_Diem(p, cSTR_DrawingObject.Get_P1(), 0.785398163397448m);
									num4 = 61;
									break;
								case 61:
									cSTR_Point3 = Helper_Math.Return_Xoay_Diem(p, cSTR_DrawingObject.Get_P1(), 3.92699081698724m);
									num4 = 8;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num4 = 29;
									}
									break;
								case 41:
									goto IL_0b3f;
								case 90:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Border;
									num4 = 51;
									break;
								case 54:
									goto IL_0b77;
								case 64:
									if (flag2)
									{
										num4 = 22;
										break;
									}
									goto case 84;
								case 87:
									num14 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_2, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 64;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
									{
										num4 = 99;
									}
									break;
								case 24:
									arrayList4 = new ArrayList();
									num4 = 68;
									break;
								case 57:
									clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList4, cSTR_DrawingObject.is_closed, xtag);
									num4 = 71;
									break;
								case 51:
									xtag.is_ForSelectObject = cSTR_DrawingObject.is_ForSelectObject;
									num4 = 91;
									break;
								case 96:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
									num17 = 26;
									goto IL_0662;
								case 26:
									xtag.is_ForSelectObject = cSTR_DrawingObject.is_ForSelectObject;
									num4 = 62;
									break;
								case 104:
									num31 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, 10m, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num17 = 109;
									goto IL_0662;
								case 109:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num31, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: true);
									num4 = 15;
									break;
								case 97:
									goto IL_0cf4;
								case 55:
									goto IL_0d06;
								case 9:
								case 86:
									flag2 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(num6, num14, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
									num4 = 64;
									break;
								case 18:
									goto IL_0d45;
								case 5:
								case 8:
								case 10:
								case 13:
								case 15:
								case 17:
								case 20:
								case 27:
								case 28:
								case 31:
								case 33:
								case 34:
								case 35:
								case 49:
								case 65:
								case 66:
								case 71:
								case 74:
								case 80:
								case 89:
								case 95:
								case 100:
								case 102:
								case 106:
								case 107:
									goto IL_0d5a;
								case 72:
									flag4 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(label, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(2, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 19;
									break;
								case 76:
									clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num5, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: false, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num15, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num15, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC));
									num4 = 89;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
									{
										num4 = 64;
									}
									break;
								case 6:
									goto IL_0e33;
								case 44:
									if (flag4)
									{
										num17 = 42;
										goto IL_0662;
									}
									goto case 72;
								case 103:
									goto IL_0e82;
								case 3:
									goto IL_0eba;
								case 0:
									clsCanvas_v2.Canvas_Add_ARC(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num30, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), cSTR_DrawingObject.startAngle, cSTR_DrawingObject.endAngle, xtag);
									num4 = 66;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
									{
										num4 = 81;
									}
									break;
								case 47:
									clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList2, xtag, cSTR_DrawingObject.is_filled);
									num4 = 106;
									break;
								case 69:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num27, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 31;
									break;
								case 83:
									Render_Unit_Leader(pArray, cSTR_DrawingObject.leader_head_type, cSTR_DrawingObject.draw_scale);
									num4 = 20;
									break;
								case 94:
									type_id = cSTR_DrawingObject.type_id;
									num4 = 79;
									break;
								case 43:
								case 45:
									clsCanvas_v2.Canvas_Add_Text(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), label2, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num28, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), cSTR_DrawingObject.text_alignment, xtag, isBold, cSTR_DrawingObject.rotation, cSTR_DrawingObject.text_widthfactor);
									num4 = 27;
									break;
								case 40:
									goto IL_1088;
								case 53:
									num5 = Draw_Config.Doi_Toa_Do_X(cSTR_DrawingObject.x2);
									num17 = 118;
									goto IL_0662;
								case 101:
									num29 = num20;
									num4 = 117;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 != 0)
									{
										num4 = 92;
									}
									break;
								case 93:
									goto IL_10f0;
								case 110:
									flag5 = cSTR_DrawingObject.text_style == clsSYS_TYPE.ENUM_FontStyle.Bold;
									num4 = 77;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
									{
										num4 = 58;
									}
									break;
								case 70:
									if (!flag8)
									{
										num4 = 73;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
										{
											num4 = 70;
										}
										break;
									}
									goto case 59;
								case 52:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 69;
									break;
								case 60:
									xtag.is_ForSelectObject = cSTR_DrawingObject.is_ForSelectObject;
									num4 = 94;
									break;
								case 16:
									xtag.xdata = cSTR_DrawingObject.indentify_data;
									num4 = 60;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
									{
										num4 = 9;
									}
									break;
								case 42:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num27, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 52;
									break;
								case 39:
									Value_2 = num14;
									Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
									num4 = 87;
									break;
								case 75:
									num27 = VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(num12, 8m, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD);
									num4 = 105;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
									{
										num4 = 63;
									}
									break;
								case 98:
									num28 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, yGCvZAuUtPs5vcP2t8K.q08uPJ349h(cSTR_DrawingObject.text_height), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 110;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
									{
										num4 = 2;
									}
									break;
								case 7:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num27, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num18, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 34;
									break;
								case 30:
									goto IL_133d;
								case 4:
									goto IL_1356;
								case 68:
									try
									{
										enumerator3 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList3, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num22 = 4;
										while (true)
										{
											IL_13a7:
											int num23 = num22;
											while (true)
											{
												IL_13ab:
												int num24 = num23;
												while (true)
												{
													switch (num24)
													{
													default:
														if (num23 != 12)
														{
															if (num23 == 992)
															{
																goto IL_13ab;
															}
														}
														else if (!flag7)
														{
															num24 = 0;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
															{
																num24 = 8;
															}
															continue;
														}
														goto case 1;
													case 1:
														cSTR_Point4 = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator3, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
														num24 = 2;
														continue;
													case 3:
													case 4:
														flag7 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator3, CDI77RTwBtuq553njJLC.U5aTwby20NG);
														num22 = 1;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 == 0)
														{
															num22 = 12;
														}
														break;
													case 2:
														AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList4, ojTiBt5ufn(cSTR_Point4), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
														num24 = 3;
														continue;
													case 0:
														goto end_IL_13af;
													}
													goto IL_13a7;
													continue;
													end_IL_13af:
													break;
												}
												break;
											}
											break;
										}
									}
									finally
									{
										int num25;
										if (!(enumerator3 is IDisposable))
										{
											num25 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_03671b128be643df831cd57d0cecca7c != 0)
											{
												num25 = 1;
											}
											goto IL_14df;
										}
										goto IL_1512;
										IL_14df:
										while (true)
										{
											switch (num25)
											{
											default:
												if (num26 == 990)
												{
													goto IL_14db;
												}
												goto end_IL_14df;
											case 1:
												goto end_IL_14df;
											case 2:
												break;
											case 0:
												goto end_IL_14df;
											}
											goto IL_1512;
											IL_14db:
											num25 = num26;
											continue;
											end_IL_14df:
											break;
										}
										goto end_IL_14a2;
										IL_1512:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator3 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num25 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
										{
											num25 = 7;
										}
										goto IL_14df;
										end_IL_14a2:;
									}
									goto case 57;
								case 79:
									switch (type_id)
									{
									case clsSYS_TYPE.KCS_DrawingObjectType.Line:
										break;
									case clsSYS_TYPE.KCS_DrawingObjectType.Stirrup_Round:
										goto IL_0b3f;
									case clsSYS_TYPE.KCS_DrawingObjectType.RebarNotes_Type1:
										goto IL_0b77;
									case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Node:
										goto IL_0cf4;
									case clsSYS_TYPE.KCS_DrawingObjectType.Dimension:
										goto IL_0d06;
									case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Type1:
										goto IL_0d45;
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
										goto IL_0d5a;
									case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
										goto IL_0e33;
									case clsSYS_TYPE.KCS_DrawingObjectType.Text:
										goto IL_0e82;
									case clsSYS_TYPE.KCS_DrawingObjectType.BreakLine:
										goto IL_0eba;
									case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Support:
										goto IL_1088;
									case clsSYS_TYPE.KCS_DrawingObjectType.Rectangule:
										goto IL_10f0;
									case clsSYS_TYPE.KCS_DrawingObjectType.Leader:
										goto IL_133d;
									case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
										goto IL_1356;
									default:
										goto IL_1606;
									case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
										goto IL_16da;
									case clsSYS_TYPE.KCS_DrawingObjectType.Section_Symbol:
										goto IL_1718;
									case clsSYS_TYPE.KCS_DrawingObjectType.Stick:
										goto IL_1757;
									case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Joint:
										goto IL_1931;
									case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Point:
										goto IL_1b11;
									case clsSYS_TYPE.KCS_DrawingObjectType.Polyline:
										goto IL_1b8e;
									}
									goto case 56;
								case 63:
									num18 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(num12, 8m, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
									num4 = 48;
									break;
								case 67:
									if (!flag6)
									{
										num4 = 86;
										break;
									}
									goto case 50;
								case 23:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num14, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag);
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
									{
										num4 = 7;
									}
									break;
								case 85:
									goto IL_16da;
								case 25:
									goto IL_1718;
								case 59:
									cSTR_DrawingObject = (clsKCS_DrawingObject.cSTR_DrawingObject)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
									num4 = 21;
									break;
								case 11:
									goto IL_1757;
								case 77:
									if (!flag5)
									{
										num4 = 45;
										break;
									}
									goto case 81;
								case 19:
									if (!flag4)
									{
										num4 = 81;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 != 0)
										{
											num4 = 35;
										}
										break;
									}
									goto case 23;
								case 99:
									num6 = R39nHOTw7yPgUtYB3oRS.DwUTAOlWLtI(Value_, R39nHOTw7yPgUtYB3oRS.j84TwymPd8T);
									num4 = 84;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
									{
										num4 = 107;
									}
									break;
								case 108:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num16, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, cSTR_DrawingObject.is_filled);
									num17 = 10;
									goto IL_0662;
								case 48:
									num14 = A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(num6, 20m, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP);
									num4 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
									{
										num4 = 56;
									}
									break;
								case 91:
									clsCanvas_v2.Canvas_Add_Circle(mainCanvas, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num12, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num13, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), xtag, isFilled: true);
									num4 = 13;
									break;
								case 29:
									clsCanvas_v2.Canvas_Add_Line(mainCanvas, ojTiBt5ufn(cSTR_Point2), ojTiBt5ufn(cSTR_Point3), xtag);
									num4 = 107;
									break;
								case 105:
									goto IL_1931;
								case 36:
									try
									{
										enumerator2 = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(arrayList, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
										int num7 = 1;
										while (true)
										{
											switch (num7)
											{
											default:
												if (num8 != 12 && num8 == 992)
												{
													goto IL_196c;
												}
												goto case 1;
											case 3:
											{
												AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, ojTiBt5ufn(cSTR_Point), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
												int num9 = 2;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
												{
													num9 = 12;
												}
												num8 = num9;
												goto IL_196c;
											}
											case 1:
												flag3 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
												num7 = 0;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
												{
													num7 = 3;
												}
												continue;
											case 0:
												if (!flag3)
												{
													num7 = 4;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
													{
														num7 = 9;
													}
													continue;
												}
												break;
											case 2:
												break;
											case 4:
												goto end_IL_1970;
												IL_196c:
												num7 = num8;
												continue;
											}
											cSTR_Point = (clsSYS_TYPE.cSTR_Point)zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2);
											num7 = 3;
											continue;
											end_IL_1970:
											break;
										}
									}
									finally
									{
										if (enumerator2 is IDisposable)
										{
											int num10 = 0;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
											{
												num10 = 2;
											}
											while (true)
											{
												switch (num10)
												{
												default:
													if (num11 == 989)
													{
														num10 = num11;
														continue;
													}
													break;
												case 0:
													break;
												case 1:
													goto end_IL_1ab5;
												}
												cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
												num10 = 5;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
												{
													num10 = 1;
												}
												continue;
												end_IL_1ab5:
												break;
											}
										}
									}
									goto case 47;
								case 78:
									goto IL_1b11;
								case 38:
									num6 = Draw_Config.Doi_Toa_Do_Y(cSTR_DrawingObject.y1);
									num4 = 84;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
									{
										num4 = 53;
									}
									break;
								case 82:
									xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(cSTR_DrawingObject.layer);
									num4 = 16;
									break;
								case 14:
									goto IL_1b8e;
								case 1:
									label = cSTR_DrawingObject.label;
									num4 = 46;
									break;
								case 2:
									Value_ = num5;
									Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
									num4 = 32;
									break;
								case 73:
									return;
									IL_0b77:
									Render_Unit_RebarNotes_Type1(cSTR_DrawingObject);
									num4 = 5;
									break;
									IL_0b3f:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Stirrup;
									num4 = 12;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d != 0)
									{
										num4 = 20;
									}
									break;
									IL_1b8e:
									arrayList3 = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(cSTR_DrawingObject.coors);
									num4 = 24;
									break;
									IL_1b11:
									num13 = 3m;
									num4 = 90;
									break;
									IL_1931:
									num19 = 3m;
									num4 = 96;
									break;
									IL_1757:
									num20 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, cSTR_DrawingObject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num17 = 101;
									goto IL_0662;
									IL_1718:
									Render_Unit_Section_Symbol(cSTR_DrawingObject);
									num4 = 49;
									break;
									IL_16da:
									num16 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, cSTR_DrawingObject.r, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 108;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
									{
										num4 = 89;
									}
									break;
									IL_0666:
									num4 = num21;
									break;
									IL_1606:
									num4 = 102;
									break;
									IL_1356:
									arrayList = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(cSTR_DrawingObject.coors);
									num4 = 37;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
									{
										num4 = 53;
									}
									break;
									IL_133d:
									pArray = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(cSTR_DrawingObject.coors);
									num4 = 83;
									break;
									IL_10f0:
									flag6 = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(num12, num5, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
									num17 = 67;
									goto IL_0662;
									IL_1088:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d == 0)
									{
										num4 = 75;
									}
									break;
									IL_0eba:
									Render_Unit_BreakLine(cSTR_DrawingObject);
									num4 = 65;
									break;
									IL_0e82:
									label2 = cSTR_DrawingObject.label;
									num4 = 98;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
									{
										num4 = 19;
									}
									break;
									IL_0662:
									num21 = num17;
									goto IL_0666;
									IL_0e33:
									num30 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(Draw_Config.Scale, cSTR_DrawingObject.r, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
									{
										num4 = 13;
									}
									break;
									IL_0d5a:
									flag8 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 70;
									break;
									IL_0d45:
									Render_Unit_Rebar_Type1(cSTR_DrawingObject);
									num4 = 74;
									break;
									IL_0d06:
									Render_Unit_Dimention(cSTR_DrawingObject);
									num4 = 95;
									break;
									IL_0cf4:
									xtag = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
									num4 = 104;
									break;
								}
							}
						}
						finally
						{
							int num32;
							if (!(enumerator is IDisposable))
							{
								num32 = 3;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
								{
									num32 = 1;
								}
								goto IL_1c28;
							}
							goto IL_1c70;
							IL_1c28:
							while (true)
							{
								switch (num32)
								{
								default:
									if (num33 == 990)
									{
										goto IL_1c24;
									}
									break;
								case 1:
									goto end_IL_1c28;
								case 0:
									break;
								case 2:
									goto end_IL_1c28;
								}
								goto IL_1c70;
								IL_1c24:
								num32 = num33;
								continue;
								end_IL_1c28:
								break;
							}
							goto end_IL_1beb;
							IL_1c70:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num32 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f != 0)
							{
								num32 = 2;
							}
							goto IL_1c28;
							end_IL_1beb:;
						}
					case 5:
						return;
					case 7:
						xQuery = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47213A06 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(27, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
						{
							num3 = 0;
						}
						continue;
					case 1:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						break;
					case 4:
						break;
					}
					xQuery = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1ABB2B4B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(27, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
					num3 = 3;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			arrayList5 = P_0.Select_Row(xQuery, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6F048 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122));
			num = 14;
		}
	}

	private void mp4iHrFPX6()
	{
		int num = 1;
		IEnumerator enumerator = default;
		int num5 = default;
		bool flag3 = default;
		bool flag4 = default;
		object obj = default;
		bool flag = default;
		bool flag2 = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		int num8 = default;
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
					try
					{
						enumerator = dfR63eTKL4F0UfYFeElr.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), dfR63eTKL4F0UfYFeElr.AdPTKXEfwLq);
						int num3 = 19;
						while (true)
						{
							int num6;
							int num4;
							switch (num3)
							{
							default:
								if (num5 != 29)
								{
									if (num5 == 1009)
									{
										goto IL_006d;
									}
									goto case 2;
								}
								if (!flag3)
								{
									num3 = 6;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
									{
										num3 = 8;
									}
									continue;
								}
								goto case 14;
							case 6:
								if (!flag4)
								{
									num3 = 9;
									continue;
								}
								goto case 2;
							case 14:
								clsCanvas_v2.Canvas_ChangeColor(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), clsCanvas_v2.SYS_CANVAS_LAYER_SelectedObject);
								num3 = 20;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
								{
									num3 = 7;
								}
								continue;
							case 4:
								if (!flag)
								{
									num6 = 12;
									goto IL_0069;
								}
								goto case 0;
							case 15:
								if (xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C7ECEB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA) == null)
								{
									num3 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
									{
										num3 = 5;
									}
									continue;
								}
								goto case 13;
							case 13:
								num4 = (wuin6bTolcEKNsb52OjT.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6F07E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A053322 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), "", false, wuin6bTolcEKNsb52OjT.n9rToWG5Ka2) ? 1 : 0);
								goto IL_04da;
							case 2:
							case 7:
							case 18:
							case 19:
							case 20:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num3 = 4;
								}
								continue;
							case 0:
								obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
								num3 = 15;
								continue;
							case 11:
								if (!flag2)
								{
									num3 = 16;
									continue;
								}
								break;
							case 16:
							case 21:
								flag3 = gFf1vSTK6SJwxNuUgu6l.DwUTAOlWLtI(MZE3PkTbolWKb9C5ffld.DwUTAOlWLtI(JLKuVbTyDVlXXDkE4Am4.DwUTAOlWLtI(obj, JLKuVbTyDVlXXDkE4Am4.PlYTyR5oPLu), MZE3PkTbolWKb9C5ffld.P8OTbIVVNYc), kwFMxkTAPduZ0kKr2UU8.DwUTAOlWLtI(typeof(FrameworkElement).TypeHandle, kwFMxkTAPduZ0kKr2UU8.q7ITASY3rln), gFf1vSTK6SJwxNuUgu6l.GRHTKOr89dd);
								num6 = 29;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
								{
									num6 = 16;
								}
								goto IL_0069;
							case 1:
								flag2 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_Selected_ObjectID_Array, sTR_DrawingObject_IndentifyData.object_id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc) | !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_Selected_ObjectType_Array, sTR_DrawingObject_IndentifyData.object_type, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
								num3 = 15;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
								{
									num3 = 11;
								}
								continue;
							case 3:
							case 9:
								sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x3267DA42 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB79636 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP));
								num3 = 19;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
								{
									num3 = 1;
								}
								continue;
							case 8:
							case 17:
								clsCanvas_v2.Canvas_ChangeColor(BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), clsCanvas_v2.SYS_CANVAS_LAYER_SelectedObject);
								num3 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
								{
									num3 = 7;
								}
								continue;
							case 5:
								num4 = 1;
								goto IL_04da;
							case 10:
								break;
							case 12:
								return;
								IL_0069:
								num5 = num6;
								goto IL_006d;
								IL_006d:
								num3 = num5;
								continue;
								IL_04da:
								flag4 = (byte)num4 != 0;
								num3 = 6;
								continue;
							}
							object item = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
							object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6E0EDF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
							clsCanvas_v2.Canvas_ChangeColor(item, (obj2 != null) ? ((clsCanvas_v2.STR_Canvas_Tag)obj2) : default(clsCanvas_v2.STR_Canvas_Tag));
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f != 0)
							{
								num3 = 20;
							}
						}
					}
					finally
					{
						if (enumerator is IDisposable)
						{
							int num7 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 != 0)
							{
								num7 = 4;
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
									break;
								case 0:
									goto end_IL_05a9;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num7 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
								{
									num7 = 0;
								}
								continue;
								end_IL_05a9:
								break;
							}
						}
					}
				case 1:
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
					{
						num2 = 1;
					}
					break;
				case 2:
					return;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	private void PgOiNIAvpm(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 3;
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
							case 992:
								break;
							case 11:
								goto IL_00a8;
							default:
								goto end_IL_0010;
							}
							break;
						case 3:
							num4 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P_0.X, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Snap_Object_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 2;
							continue;
						case 1:
							ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Snap_Object, num5, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
							num3 = 4;
							continue;
						case 0:
							return;
						case 2:
							goto end_IL_0010;
						case 4:
							{
								LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
								{
									num3 = 0;
								}
								continue;
							}
							IL_00a8:
							PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Snap_Object, num4, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 1;
							}
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num5 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(P_0.Y, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Snap_Object_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
				num = 11;
			}
		}
	}

	private void C5fi1my2xT(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 17;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		clsSYS_TYPE.cSTR_Point p_source = default;
		decimal y2 = default;
		clsSYS_TYPE.cSTR_Point p_source2 = default;
		bool flag = default;
		decimal x2 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
		decimal y = default;
		decimal x = default;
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
						cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Point, cSTR_Point3, p_source, new decimal(TempLine_Offset));
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
						{
							num3 = 17;
						}
						continue;
					case 9:
						y2 = cSTR_Point2.Y;
						num3 = 2;
						continue;
					case 10:
						p_source2 = Helper_Math.Return_Point_In_Line(cSTR_Point3, cSTR_Point, new decimal(TempLine_Offset));
						num = 27;
						break;
					case 13:
						flag = TempLine_Offset > 0;
						num3 = 6;
						continue;
					case 2:
						x2 = cSTR_Point4.X;
						num3 = 4;
						continue;
					case 0:
						y = cSTR_Point3.Y;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num3 = 13;
						}
						continue;
					case 11:
						EOqFJOTCPtjnc4q3LAjD.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_X(x), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), EOqFJOTCPtjnc4q3LAjD.k8OTCSGuoAL);
						num3 = 13;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 != 0)
						{
							num3 = 5;
						}
						continue;
					case 20:
						x = cSTR_Point2.X;
						num3 = 9;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
						{
							num3 = 9;
						}
						continue;
					case 19:
						fPGwB1TBoxT6ehd0prn8.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_Y(y), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), fPGwB1TBoxT6ehd0prn8.HTXTBIhWgZF);
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea != 0)
						{
							num3 = 14;
						}
						continue;
					case 8:
						p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point3, new decimal(TempLine_Offset));
						num3 = 10;
						continue;
					case 17:
						cSTR_Point = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PickedPoint_Array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
						num = 16;
						break;
					case 12:
						cSTR_Point4 = Helper_Math.Return_Offset_Point(cSTR_Point, cSTR_Point3, p_source2, new decimal(TempLine_Offset));
						num3 = 20;
						continue;
					case 15:
						x2 = cSTR_Point3.X;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7 == 0)
						{
							num3 = 24;
						}
						continue;
					case 4:
						y = cSTR_Point4.Y;
						num3 = 11;
						continue;
					case 3:
						return;
					case 18:
						LpKuv0TBTWplRPl3kDwW.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_X(x2), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), LpKuv0TBTWplRPl3kDwW.YLsTBw8h1rx);
						num3 = 19;
						continue;
					case 5:
						b8RkaYTCzte9d1GfCcLd.DwUTAOlWLtI(Temp_Line, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_Y(y2), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), b8RkaYTCzte9d1GfCcLd.HILTBAnTVRy);
						num3 = 18;
						continue;
					case 16:
						cSTR_Point3 = P_0;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 21;
						}
						continue;
					case 7:
						y2 = cSTR_Point.Y;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 != 0)
						{
							num3 = 15;
						}
						continue;
					case 6:
						if (flag)
						{
							num3 = 8;
							continue;
						}
						goto case 11;
					case 14:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
						{
							num3 = 4;
						}
						continue;
					case 1:
						x = cSTR_Point.X;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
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
		}
	}

	private void Gl7iZO2VyS(clsSYS_TYPE.cSTR_Point P_0, clsSYS_TYPE.cSTR_Point P_1, bool P_2 = false)
	{
		int num = 11;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		int num4 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		bool flag = default;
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
						if (num2 != 31)
						{
							if (num2 == 1012)
							{
								goto end_IL_0014;
							}
							goto case 22;
						}
						cSTR_Point3 = clsCanvas_v2.Canvas_Get_TextSize(Temp_TextY);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 == 0)
						{
							num3 = 25;
						}
						continue;
					case 3:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num = 21;
						break;
					case 2:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_TextY, num4, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 5;
						continue;
					case 17:
						if (flag)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
							{
								num3 = 18;
							}
							continue;
						}
						return;
					case 18:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(Temp_TextX, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(Bu1MtqTKQm5clajkBf8d.DwUTAOlWLtI(Temp_Rec, Bu1MtqTKQm5clajkBf8d.mYjTKGW5Jw3) / OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Scale, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b == 0)
						{
							num3 = 16;
						}
						continue;
					case 19:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_Rec, num4, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 9;
						continue;
					case 16:
						cSTR_Point3 = clsCanvas_v2.Canvas_Get_TextSize(Temp_TextX);
						num = 13;
						break;
					case 14:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 != 0)
						{
							num3 = 0;
						}
						continue;
					case 15:
						flag = P_2;
						num3 = 17;
						continue;
					case 7:
						VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(Temp_Rec, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(e8pLo0TjY7ciZE9wewhR.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.Y, cSTR_Point2.Y, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), e8pLo0TjY7ciZE9wewhR.twRTjmpQ39g), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
						num3 = 12;
						continue;
					case 6:
						return;
					case 11:
						cSTR_Point = ojTiBt5ufn(P_0);
						num3 = 10;
						continue;
					case 23:
						num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point.Y, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point2.Y, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point3.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 8;
						continue;
					case 10:
						cSTR_Point2 = ojTiBt5ufn(P_1);
						num3 = 24;
						continue;
					case 13:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point2.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(cSTR_Point3.X, 2m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 14;
						continue;
					case 0:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_TextX, num5, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_de69fe2981d54a678d5394cd69586321 == 0)
						{
							num3 = 26;
						}
						continue;
					case 8:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_TextY, num5, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 2;
						continue;
					case 4:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextX, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 22;
						continue;
					case 24:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(f8EPfAT5x81mIJ3ApSQv.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, f8EPfAT5x81mIJ3ApSQv.GneT54YD8w2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 18;
						}
						continue;
					case 12:
						PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_Rec, num5, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
						num3 = 19;
						continue;
					case 20:
						ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_TextX, num4, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
						num3 = 4;
						continue;
					case 22:
						RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(Temp_TextY, mVyJZ6ToQubwlMjMCENR.DwUTAOlWLtI(ykAVXOTKJIHjirqCHdFH.DwUTAOlWLtI(Temp_Rec, ykAVXOTKJIHjirqCHdFH.NARTKFYjVsL) / OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Scale, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), mVyJZ6ToQubwlMjMCENR.zp5ToGXXe34), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
						num = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 == 0)
						{
							num = 2;
						}
						break;
					case 1:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(RyPRsMT57xCDFVH5mFBf.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, RyPRsMT57xCDFVH5mFBf.D6eT5yOUxOR), 15m, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
						{
							num3 = 23;
						}
						continue;
					case 21:
						i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(Temp_Rec, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(e8pLo0TjY7ciZE9wewhR.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.X, cSTR_Point2.X, VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), e8pLo0TjY7ciZE9wewhR.twRTjmpQ39g), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
						num = 7;
						break;
					case 5:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextY, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 31;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 6;
						}
						continue;
					case 9:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num = 15;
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

	private void h5OixWJIwO(Point P_0, Point P_1)
	{
		int num = 6;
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
							if (num2 != 13)
							{
								if (num2 == 994)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							i0MIByTBxR8WQLmEWhvw.DwUTAOlWLtI(Temp_Rec, C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), i0MIByTBxR8WQLmEWhvw.Y0aTB4py0hf);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num = 3;
							break;
						case 3:
							return;
						case 6:
							num5 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_0, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P_1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 5;
							continue;
						case 4:
							ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_Rec, num4, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
							{
								num3 = 1;
							}
							continue;
						case 2:
							PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_Rec, num5, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
							{
								num3 = 4;
							}
							continue;
						case 5:
							num4 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num = 13;
							break;
						case 0:
							VEGpXNTB7kj0CinOonNU.DwUTAOlWLtI(Temp_Rec, C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_0, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P_1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), VEGpXNTB7kj0CinOonNU.B1cTBynCspl);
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

	private void H8Zi4IuCqk(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 3;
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
								goto case 4;
							}
							PEE1h9TCn3GuZ8KipxJe.DwUTAOlWLtI(Temp_Point, num4, PEE1h9TCn3GuZ8KipxJe.gV2TC01R6n8);
							num3 = 1;
							continue;
						case 1:
							ui63X0TCc5b4usoMjVgC.DwUTAOlWLtI(Temp_Point, num5, ui63X0TCc5b4usoMjVgC.Ls8TCEY5mCA);
							num = 4;
							break;
						case 2:
							num5 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_Y(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(P_0.Y, new decimal(DrawPoint_Dy), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP)), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Temp_Point_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num = 8;
							}
							break;
						case 3:
							num4 = (int)pGTmn2T9icfeNkmoDZCw.DwUTAOlWLtI(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Doi_Toa_Do_X(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(P_0.X, new decimal(DrawPoint_Dx), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP)), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) - (double)Temp_Point_Size / 2.0, pGTmn2T9icfeNkmoDZCw.WLqT9rvGR9g);
							num3 = 2;
							continue;
						case 4:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Point, Visibility.Visible, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num3 = 0;
							}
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
			}
		}
	}

	private void Mdfi7uvRRn(clsSYS_TYPE.cSTR_Point P_0)
	{
	}

	private void SdiiyTf000(clsSYS_TYPE.cSTR_Point P_0)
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
				RyWpXdThLjXpHqJggNi1.DwUTAOlWLtI(lblXY, epCZVhT583GSh5Y4u1rs.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x79522A59 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), HAIYQETjpoMM7bgFkyOC.DwUTAOlWLtI(P_0.X, 1, HAIYQETjpoMM7bgFkyOC.fqXTjVIkMNW), HAIYQETjpoMM7bgFkyOC.DwUTAOlWLtI(P_0.Y, 1, HAIYQETjpoMM7bgFkyOC.fqXTjVIkMNW), epCZVhT583GSh5Y4u1rs.nsDT5Uln4Ii), RyWpXdThLjXpHqJggNi1.pN5ThX7afUs);
				num2 = 3;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
				{
					num2 = 0;
				}
			}
		}
	}

	private void IvEiiEvvBx(object P_0, EventArgs P_1)
	{
	}

	private void xp7ir6iENw(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 38;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		bool flag2 = default;
		Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = default;
		bool flag = default;
		bool flag3 = default;
		Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2 = default;
		bool flag4 = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
		MouseButton mouseButton = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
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
							goto case 46;
						}
						goto case 52;
					case 28:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_PickedPoint_Array, cSTR_Point, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num = 59;
						break;
					case 46:
						if (flag2)
						{
							num3 = 45;
							continue;
						}
						return;
					case 26:
						canvas_Draw_CompleteEventHandler(Mouse_Event, SYS_PickedPoint_Array);
						num3 = 43;
						continue;
					case 9:
						if (flag)
						{
							num3 = 33;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea == 0)
							{
								num3 = 14;
							}
							continue;
						}
						goto case 28;
					case 49:
						if (!flag3)
						{
							num3 = 40;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
							{
								num3 = 48;
							}
							continue;
						}
						goto case 4;
					case 2:
						return;
					case 25:
						return;
					case 1:
						VGxZmQTpTlb9FbSJ56gZ.DwUTAOlWLtI(ref Last_Value, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.By, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), VGxZmQTpTlb9FbSJ56gZ.EFkTpwgSAuY);
						num3 = 25;
						continue;
					case 20:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextY, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 41;
						continue;
					case 18:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_TextX, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 10;
						}
						continue;
					case 35:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 21;
						continue;
					case 10:
						canvas_Draw_CompleteEventHandler2(Mouse_Event, SYS_PickedPoint_Array);
						num3 = 30;
						continue;
					case 17:
					case 39:
						cSTR_Point = qc7ibE1BAo(Point_MouseDown);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
						{
							num3 = 31;
						}
						continue;
					case 32:
						if (!flag4)
						{
							num3 = 39;
							continue;
						}
						goto case 8;
					case 30:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be != 0)
						{
							num3 = 16;
						}
						continue;
					case 36:
						flag4 = Snap_ID > 0;
						num3 = 32;
						continue;
					case 3:
						if (mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Draw_Point)
						{
							num3 = 47;
							continue;
						}
						goto case 22;
					case 29:
					case 40:
						maiJkoTKz6qc3xpQLJWb.DwUTAOlWLtI(ref Last_Value, OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(Draw_Config.Bx, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC), maiJkoTKz6qc3xpQLJWb.wnCTpAOhu9w);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118 == 0)
						{
							num3 = 30;
						}
						continue;
					case 15:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Line, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 50;
						continue;
					case 23:
						switch (mouseButton)
						{
						case MouseButton.Left:
							break;
						default:
							goto IL_03c1;
						case MouseButton.Right:
							goto IL_0553;
						case MouseButton.Middle:
							goto IL_06df;
						}
						goto case 36;
					case 21:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 18;
						continue;
					case 11:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_PickedPoint_Array, cSTR_DrawingObject.Get_P1(), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
						{
							num3 = 52;
						}
						continue;
					case 12:
						return;
					case 6:
						return;
					case 13:
						return;
					case 41:
						return;
					case 44:
						return;
					case 48:
						return;
					case 51:
						return;
					case 42:
						Draw_Config.Pic_Width = new decimal(BubjRbTKfbHuYGFWa8Vq.DwUTAOlWLtI(mainCanvas, BubjRbTKfbHuYGFWa8Vq.LlJTKsK9NMh));
						num3 = 16;
						continue;
					case 52:
						mouse_Event = Mouse_Event;
						num3 = 3;
						continue;
					case 37:
						mouseButton = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU);
						num3 = 23;
						continue;
					case 38:
						Point_MouseDown = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, mainCanvas, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 53;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
						{
							num3 = 37;
						}
						continue;
					case 8:
						cSTR_DrawingObject = (clsKCS_DrawingObject.cSTR_DrawingObject)dataObject.Select_by_ID(Snap_ID);
						num3 = 11;
						continue;
					case 5:
						if (canvas_Draw_CompleteEventHandler2 != null)
						{
							num = 10;
							break;
						}
						goto case 30;
					case 0:
						goto IL_0553;
					case 45:
						canvas_Draw_CompleteEventHandler = Canvas_Draw_CompleteEvent;
						num3 = 35;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
						{
							num3 = 19;
						}
						continue;
					case 34:
						Draw_Config.Pic_Height = new decimal(JycnaFTKa04cKFvWcj8m.DwUTAOlWLtI(mainCanvas, JycnaFTKa04cKFvWcj8m.gDuTKe0n7WA));
						num3 = 42;
						continue;
					case 16:
						Zoom_Extent();
						num3 = 2;
						continue;
					case 27:
					case 43:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 35;
						continue;
					case 33:
						cSTR_Point = t0HiKThtys(Point_MouseDown);
						num = 28;
						break;
					case 4:
						q0JmJvTHBBnlhQTPskD1.DwUTAOlWLtI(mainCanvas, q0JmJvTHBBnlhQTPskD1.qGdTHbgReL3);
						num3 = 34;
						continue;
					case 22:
						canvas_Draw_CompleteEventHandler2 = Canvas_Draw_CompleteEvent;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
						{
							num3 = 17;
						}
						continue;
					case 50:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 48;
						continue;
					case 7:
					case 47:
						if ((uint)(mouse_Event - 5) > 1u)
						{
							num3 = 44;
							continue;
						}
						goto case 24;
					case 24:
						flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PickedPoint_Array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) >= 2;
						num = 46;
						break;
					case 14:
						goto IL_06df;
					case 31:
						flag = Snap_Size > 0;
						num3 = 9;
						continue;
					case 19:
						{
							if (canvas_Draw_CompleteEventHandler == null)
							{
								num = 27;
								break;
							}
							goto case 26;
						}
						IL_06df:
						flag3 = vmttXaTKPr4SmkCJulKI.DwUTAOlWLtI(P_1, vmttXaTKPr4SmkCJulKI.mytTKSkMIco) == 2;
						num = 49;
						break;
						IL_0553:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PickedPoint_Array, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num = 15;
						break;
						IL_03c1:
						num3 = 53;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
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

	private void T7NikrAJBJ(object P_0, MouseEventArgs P_1)
	{
		int num = 19;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject2 = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
		clsKCS_DrawingObject.cSTR_DrawingObject cSTR_DrawingObject = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		bool flag3 = default;
		bool flag10 = default;
		bool flag8 = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event2 = default;
		bool flag6 = default;
		bool flag5 = default;
		bool flag7 = default;
		bool flag9 = default;
		bool flag = default;
		Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = default;
		bool flag2 = default;
		bool flag4 = default;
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
					case 57:
						cSTR_DrawingObject2 = (clsKCS_DrawingObject.cSTR_DrawingObject)dataObject.Select_by_ID(Snap_ID);
						num3 = 72;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 == 0)
						{
							num3 = 31;
						}
						continue;
					case 76:
						mouse_Event = Mouse_Event;
						num3 = 61;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed != 0)
						{
							num3 = 74;
						}
						continue;
					case 64:
						cSTR_DrawingObject = (clsKCS_DrawingObject.cSTR_DrawingObject)dataObject.Select_by_ID(Snap_ID);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
						{
							num3 = 18;
						}
						continue;
					case 65:
						return;
					case 7:
					case 25:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 55;
						continue;
					case 70:
						Gl7iZO2VyS((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PickedPoint_Array, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), cSTR_Point, _0020: true);
						num3 = 53;
						continue;
					case 3:
						PgOiNIAvpm(ojTiBt5ufn(cSTR_Point2));
						num3 = 72;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
						{
							num3 = 27;
						}
						continue;
					case 1:
						cSTR_Point2 = cSTR_DrawingObject.Get_P1();
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
						{
							num3 = 19;
						}
						continue;
					case 0:
						return;
					case 51:
						Snap_ID = Iy1i2yvr4y(Point_MouseMove);
						num3 = 64;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
						{
							num3 = 2;
						}
						continue;
					case 75:
						h5OixWJIwO(Point_MouseDown, Point_MouseMove);
						num3 = 67;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 34;
						}
						continue;
					case 14:
					case 43:
					case 48:
						flag3 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PickedPoint_Array, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 1;
						num3 = 74;
						continue;
					case 17:
						SdiiyTf000(cSTR_Point);
						num3 = 48;
						continue;
					case 62:
						if (!flag10)
						{
							num3 = 38;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
							{
								num3 = 51;
							}
							continue;
						}
						goto case 64;
					case 21:
						return;
					case 28:
						return;
					case 60:
						if (flag8)
						{
							goto IL_03c5;
						}
						goto case 11;
					case 12:
						return;
					case 15:
						return;
					case 16:
						return;
					case 27:
						return;
					case 29:
						return;
					case 30:
						return;
					case 36:
						return;
					case 53:
						return;
					case 68:
						return;
					case 73:
						return;
					case 52:
						mouse_Event2 = Mouse_Event;
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 46;
						}
						continue;
					case 63:
						goto IL_040b;
					case 9:
						cSTR_Point2 = qc7ibE1BAo(Point_MouseMove);
						num3 = 44;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
						{
							num3 = 49;
						}
						continue;
					case 24:
						Draw_Model();
						num3 = 21;
						continue;
					case 32:
						if (flag6)
						{
							num3 = 76;
							continue;
						}
						goto case 52;
					case 8:
						if (!flag5)
						{
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
							{
								num3 = 10;
							}
							continue;
						}
						goto case 67;
					case 69:
						Last_Object = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PREVIEW_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num3 = 28;
						continue;
					case 34:
						Selection_Preview(Point_MouseDown, Point_MouseMove);
						num3 = 65;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 62;
						}
						continue;
					case 61:
						if (mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Select)
						{
							num3 = 77;
							continue;
						}
						goto case 75;
					case 47:
						if (flag7)
						{
							num3 = 57;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 == 0)
							{
								num3 = 67;
							}
							continue;
						}
						goto case 20;
					case 38:
					case 59:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 58;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 9;
						}
						continue;
					case 55:
						cSTR_Point = qc7ibE1BAo(Point_MouseMove);
						num3 = 17;
						continue;
					case 2:
						flag10 = Snap_ID > 0;
						num3 = 62;
						continue;
					case 40:
						if (flag9)
						{
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
							{
								num3 = 13;
							}
							continue;
						}
						goto case 70;
					case 50:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Point, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 58;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 16;
						}
						continue;
					case 31:
						cSTR_Point = cSTR_DrawingObject2.Get_P1();
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
						{
							num3 = 44;
						}
						continue;
					case 44:
						PgOiNIAvpm(ojTiBt5ufn(cSTR_Point));
						num3 = 50;
						continue;
					case 54:
						goto end_IL_0014;
					case 33:
						flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PREVIEW_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
						num3 = 26;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
						{
							num3 = 52;
						}
						continue;
					case 18:
						flag8 = dpL5cDTpon87rUZhBJVV.DwUTAOlWLtI(P_1, dpL5cDTpon87rUZhBJVV.AiuTpIjbWst) == MouseButtonState.Pressed;
						num3 = 60;
						continue;
					case 67:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Snap_Object, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 45;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 49;
						}
						continue;
					case 23:
						goto IL_0732;
					case 46:
						switch (mouse_Event2)
						{
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
							break;
						case clsSYS_TYPE.ENUM_MouseEvent.Pick:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Drag:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Select:
							goto IL_040b;
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Rec:
							goto IL_0732;
						default:
							goto IL_0770;
						}
						goto case 51;
					case 10:
						canvas_MouseLeft_MoveEventHandler(Point_MouseDown, Point_MouseMove, Draw_Config.Scale);
						num3 = 12;
						continue;
					case 6:
						flag7 = Snap_ID > 0;
						num3 = 23;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8cbfd85d05c4cbba8c39ca486c51587 == 0)
						{
							num3 = 47;
						}
						continue;
					case 56:
					case 71:
						flag2 = Last_Object != null;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
						{
							num3 = 64;
						}
						continue;
					case 11:
						flag6 = W3GkE2TphuHHbp5pCtIr.DwUTAOlWLtI(P_1, W3GkE2TphuHHbp5pCtIr.ScdTp9biVee) == MouseButtonState.Pressed;
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
						{
							num3 = 7;
						}
						continue;
					case 35:
						Last_Object = null;
						num3 = 27;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
						{
							num3 = 24;
						}
						continue;
					case 74:
						if (!flag3)
						{
							num3 = 68;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 60;
							}
							continue;
						}
						goto IL_0a29;
					case 5:
						Draw_Config.Move(Last_Value, Point_MouseMove, Point_MouseDown);
						num3 = 37;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a != 0)
						{
							num3 = 57;
						}
						continue;
					case 41:
						if (canvas_MouseLeft_MoveEventHandler == null)
						{
							return;
						}
						num3 = 10;
						continue;
					case 39:
					case 77:
						if (mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Drag)
						{
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9d6fa15cb41b4771a428b7fef2b54512 != 0)
							{
								num3 = 25;
							}
							continue;
						}
						goto case 4;
					case 45:
						cSTR_Point = t0HiKThtys(Point_MouseMove);
						num3 = 54;
						continue;
					case 49:
					case 72:
						H8Zi4IuCqk(cSTR_Point2);
						num3 = 27;
						continue;
					case 19:
						Point_MouseMove = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, mainCanvas, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 18;
						continue;
					case 66:
						flag4 = (Last_Object == null) | (Last_Object != zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PREVIEW_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp));
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
						{
							num3 = 42;
						}
						continue;
					case 4:
						canvas_MouseLeft_MoveEventHandler = Canvas_MouseLeft_MoveEvent;
						num3 = 41;
						continue;
					case 42:
						if (!flag4)
						{
							return;
						}
						num3 = 47;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 == 0)
						{
							num3 = 69;
						}
						continue;
					case 13:
						goto IL_0a07;
					case 78:
						goto IL_0a29;
					case 37:
						Draw_Model();
						num3 = 73;
						continue;
					case 22:
						if (!flag2)
						{
							return;
						}
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
						{
							num3 = 35;
						}
						continue;
					case 26:
						if (!flag)
						{
							num3 = 56;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
							{
								num3 = 57;
							}
							continue;
						}
						goto case 66;
					case 20:
						flag5 = Snap_Size > 0;
						num3 = 8;
						continue;
					case 58:
						{
							SdiiyTf000(cSTR_Point);
							num3 = 43;
							continue;
						}
						IL_040b:
						Selection_Preview(Point_MouseMove, Point_MouseMove);
						num3 = 33;
						continue;
						IL_0770:
						num3 = 29;
						continue;
					}
					switch (num2)
					{
					case 1066:
						break;
					default:
						return;
					case 85:
						SdiiyTf000(cSTR_Point);
						num3 = 14;
						continue;
					}
					goto IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				H8Zi4IuCqk(cSTR_Point);
				num = 85;
				break;
				IL_03c5:
				num = 5;
				break;
				IL_0a07:
				C5fi1my2xT(cSTR_Point);
				num = 16;
				break;
				IL_0a29:
				flag9 = Mouse_Event == clsSYS_TYPE.ENUM_MouseEvent.Draw_Line;
				num = 40;
				break;
				IL_0732:
				Snap_ID = Iy1i2yvr4y(Point_MouseMove);
				num = 6;
				break;
			}
		}
	}

	private void doki3PZnA0(object P_0, MouseButtonEventArgs P_1)
	{
		int num = 8;
		Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = default;
		clsSYS_TYPE.ENUM_MouseEvent mouse_Event = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						return;
					case 10:
						if (canvas_MouseLeft_UpEventHandler != null)
						{
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 12;
							}
							continue;
						}
						return;
					case 9:
						mp4iHrFPX6();
						num3 = 4;
						continue;
					case 0:
						mouse_Event = Mouse_Event;
						num = 13;
						break;
					case 12:
						return;
					case 13:
						switch (mouse_Event)
						{
						case clsSYS_TYPE.ENUM_MouseEvent.Select:
							goto IL_0199;
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Pick:
						case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
							return;
						case clsSYS_TYPE.ENUM_MouseEvent.Drag:
							goto IL_026b;
						}
						num = 21;
						break;
					case 3:
						return;
					case 2:
						canvas_MouseLeft_UpEventHandler(Point_MouseDown, Point_MouseUp, Draw_Config.Scale);
						num3 = 3;
						continue;
					case 4:
						LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(Temp_Rec, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 != 0)
						{
							num3 = 1;
						}
						continue;
					case 11:
						goto IL_0199;
					case 6:
						return;
					case 7:
						flag = XsfRGDThxO6n5u4PkMwJ.DwUTAOlWLtI(P_1, XsfRGDThxO6n5u4PkMwJ.MdVTh4jjbkU) == MouseButton.Left;
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						return;
					case 8:
						Point_MouseUp = Y4ZtEmTKlZrf1rPoarWr.DwUTAOlWLtI(P_1, mainCanvas, Y4ZtEmTKlZrf1rPoarWr.sUQTKWmsUts);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
						{
							num3 = 19;
						}
						continue;
					case 1:
						if (!flag)
						{
							return;
						}
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 5;
						}
						continue;
					case 14:
						goto IL_026b;
						IL_0199:
						Selection_Pick(Point_MouseDown, Point_MouseUp);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
						{
							num3 = 9;
						}
						continue;
						IL_026b:
						canvas_MouseLeft_UpEventHandler = Canvas_MouseLeft_UpEvent;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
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
		}
	}

	private void Fs8iuQbtJC(object P_0, MouseWheelEventArgs P_1)
	{
		int num = 3;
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
						if (num2 != 16)
						{
							if (num2 == 997)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 0:
						if (!flag2)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 8;
					case 2:
						if (flag)
						{
							num = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
							{
								num = 1;
							}
							break;
						}
						goto case 7;
					case 8:
						Draw_Config.Zoom_In(Point_MouseMove);
						num = 9;
						break;
					case 5:
					case 9:
						Draw_Model();
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
					case 6:
						Draw_Config.Zoom_Out(Point_MouseMove);
						num3 = 5;
						continue;
					case 1:
						return;
					case 7:
						flag2 = NDqToiTpj8MNu55oI6u9.DwUTAOlWLtI(P_1, NDqToiTpj8MNu55oI6u9.CcCTp5ZGV13) > 0;
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num3 = 6;
						}
						continue;
					case 3:
						flag = !isCanZoom;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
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

	private void pf4iCS3uLC(object P_0, SizeChangedEventArgs P_1)
	{
	}

	public void Selection_Preview(Point P1, Point P2)
	{
		int num = 14;
		bool flag14 = default;
		bool flag13 = default;
		RectangleGeometry geometry = default;
		bool flag12 = default;
		GeometryHitTestParameters geometryHitTestParameters = default;
		bool flag6 = default;
		IEnumerator enumerator = default;
		int num10 = default;
		bool flag10 = default;
		bool flag2 = default;
		IEnumerator enumerator2 = default;
		object obj3 = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData2 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag5 = default;
		bool flag8 = default;
		bool flag7 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = default;
		bool flag5 = default;
		bool flag9 = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		int num9 = default;
		object obj = default;
		bool flag11 = default;
		bool flag3 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag3 = default;
		Shape shape = default;
		bool flag4 = default;
		bool flag = default;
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
						if (num2 != 26)
						{
							if (num2 == 1007)
							{
								goto end_IL_0014;
							}
							goto case 2;
						}
						goto case 7;
					case 12:
						return;
					case 15:
						return;
					case 7:
						num = 16;
						break;
					case 8:
						flag14 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 19;
						continue;
					case 13:
						if (!flag13)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_95f4ce05c46240b8a6b041df5b77648a != 0)
							{
								num3 = 24;
							}
							continue;
						}
						goto case 6;
					case 4:
						geometry = new RectangleGeometry(checked(new Rect(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - (double)SYS_SELECTION_TOLERANCE, W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5 == 0)
						{
							num3 = 18;
						}
						continue;
					case 2:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 != 0)
						{
							num3 = 18;
						}
						continue;
					case 17:
						if (flag12)
						{
							num3 = 4;
							continue;
						}
						goto case 0;
					case 19:
						if (flag14)
						{
							return;
						}
						num = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num = 26;
						}
						break;
					case 3:
					case 9:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_PREVIEW_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
						{
							num3 = 2;
						}
						continue;
					case 1:
					case 10:
						geometryHitTestParameters = new GeometryHitTestParameters(geometry);
						num3 = 11;
						continue;
					case 11:
						jDyGZ8TpHQLcCgQAcXS4.DwUTAOlWLtI(mainCanvas, null, PointHitTestResultCallback, geometryHitTestParameters, jDyGZ8TpHQLcCgQAcXS4.l0STpNNfEVW);
						num3 = 8;
						continue;
					case 14:
						flag13 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_PREVIEW_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
						num3 = 13;
						continue;
					case 5:
						flag6 = true;
						num3 = 10;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
						{
							num3 = 21;
						}
						continue;
					case 6:
						Last_Object = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(SYS_PREVIEW_LIST, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
						num = 9;
						break;
					case 0:
						geometry = new RectangleGeometry(new Rect(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj)));
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb != 0)
						{
							num3 = 1;
						}
						continue;
					case 18:
						flag12 = (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P1, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref P2, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE) & (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P1, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref P2, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE);
						num3 = 8;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c2163bfb58fc46feadce90526d6dda06 == 0)
						{
							num3 = 17;
						}
						continue;
					case 16:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 26;
							while (true)
							{
								clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag;
								switch (num4)
								{
								case 7:
									return;
								case 11:
									return;
								default:
									if (num10 != 34)
									{
										if (num10 == 1014)
										{
											goto IL_0420;
										}
										goto case 4;
									}
									if (!flag10)
									{
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0 == 0)
										{
											num4 = 12;
										}
										continue;
									}
									goto case 19;
								case 23:
									if (flag2)
									{
										num4 = 27;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
										{
											num4 = 16;
										}
										continue;
									}
									goto case 2;
								case 3:
									try
									{
										enumerator2 = dfR63eTKL4F0UfYFeElr.DwUTAOlWLtI(LA7GNEThtu8P9tqUZ9Io.DwUTAOlWLtI(mainCanvas, LA7GNEThtu8P9tqUZ9Io.pe6ThqmgkP4), dfR63eTKL4F0UfYFeElr.AdPTKXEfwLq);
										int num5 = 3;
										while (true)
										{
											int num6 = num5;
											while (true)
											{
												int num7 = num6;
												while (true)
												{
													clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag4;
													switch (num7)
													{
													case 21:
														return;
													default:
														if (num6 != 31)
														{
															if (num6 == 1011)
															{
																goto end_IL_0515;
															}
															goto case 8;
														}
														GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA418F ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.background_color }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
														num7 = 27;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
														{
															num7 = 2;
														}
														continue;
													case 14:
														GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7953D685 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_color }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
														num7 = 12;
														continue;
													case 2:
														AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_PREVIEW_LIST, BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(obj3, BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
														num7 = 14;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
														{
															num7 = 0;
														}
														continue;
													case 7:
														sTR_DrawingObject_IndentifyData2 = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag5.xdata);
														num7 = 6;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
														{
															num7 = 23;
														}
														continue;
													case 6:
														if (flag8)
														{
															num7 = 4;
															continue;
														}
														goto case 7;
													case 15:
														flag7 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x14498432 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a3ba0db17548e6b3fef0dee876e118), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA) == null;
														num7 = 13;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
														{
															num7 = 7;
														}
														continue;
													case 9:
														sTR_Canvas_Tag2 = default;
														num7 = 10;
														continue;
													case 19:
														if (flag5)
														{
															num7 = 14;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
															{
																num7 = 18;
															}
															continue;
														}
														goto case 0;
													case 0:
													case 3:
													case 4:
													case 5:
													case 11:
													case 18:
														flag9 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator2, CDI77RTwBtuq553njJLC.U5aTwby20NG);
														num7 = 8;
														continue;
													case 22:
														flag8 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag5.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
														num7 = 6;
														continue;
													case 8:
														if (!flag9)
														{
															num7 = 11;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
															{
																num7 = 21;
															}
															continue;
														}
														goto case 17;
													case 12:
														GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EA4151 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.stroke_dash_array }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
														num5 = 16;
														break;
													case 13:
														if (flag7)
														{
															goto case 0;
														}
														num7 = 20;
														continue;
													case 16:
														GKiBJ1TIM8sTbQ5ZdGRE.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1541E115 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_thickness }, null, null, GKiBJ1TIM8sTbQ5ZdGRE.PVLTIve9oHt);
														num5 = 15;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
														{
															num5 = 31;
														}
														break;
													case 1:
													case 20:
													{
														object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj3, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47213A1C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
														if (obj2 == null)
														{
															num7 = 19;
															if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8981001cc51c4adf855d618bed7e6af3 == 0)
															{
																num7 = 9;
															}
															continue;
														}
														sTR_Canvas_Tag4 = (clsCanvas_v2.STR_Canvas_Tag)obj2;
														goto IL_09e3;
													}
													case 23:
														flag5 = ((sTR_DrawingObject_IndentifyData.object_id == sTR_DrawingObject_IndentifyData2.object_id) & (sTR_DrawingObject_IndentifyData.object_type == sTR_DrawingObject_IndentifyData2.object_type)) | (isMultiSelect & !flag6);
														num7 = 19;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 != 0)
														{
															num7 = 22;
														}
														continue;
													case 17:
														obj3 = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator2, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
														num7 = 15;
														continue;
													case 10:
														{
															sTR_Canvas_Tag4 = sTR_Canvas_Tag2;
															goto IL_09e3;
														}
														IL_09e3:
														sTR_Canvas_Tag5 = sTR_Canvas_Tag4;
														num7 = 22;
														if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
														{
															num7 = 26;
														}
														continue;
													}
													goto end_IL_0511;
													continue;
													end_IL_0515:
													break;
												}
												continue;
												end_IL_0511:
												break;
											}
										}
									}
									finally
									{
										int num8;
										if (!(enumerator2 is IDisposable))
										{
											num8 = 2;
											goto IL_0a31;
										}
										goto IL_0a79;
										IL_0a79:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator2 as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num8 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
										{
											num8 = 4;
										}
										goto IL_0a31;
										IL_0a31:
										while (true)
										{
											switch (num8)
											{
											default:
												if (num9 == 990)
												{
													goto IL_0a2d;
												}
												goto end_IL_0a31;
											case 2:
												goto end_IL_0a31;
											case 0:
												break;
											case 1:
												goto end_IL_0a31;
											}
											goto IL_0a79;
											IL_0a2d:
											num8 = num9;
											continue;
											end_IL_0a31:
											break;
										}
									}
								case 19:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num4 = 19;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
									{
										num4 = 8;
									}
									continue;
								case 20:
									if (flag11)
									{
										num4 = 6;
										continue;
									}
									goto case 22;
								case 9:
									if (flag3)
									{
										num4 = 13;
										continue;
									}
									goto case 25;
								case 22:
									sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag3.xdata);
									num4 = 5;
									continue;
								case 14:
									sTR_Canvas_Tag2 = default;
									num4 = 12;
									continue;
								case 8:
									shape = obj as Shape;
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
									{
										num4 = 24;
									}
									continue;
								case 1:
									if (flag4)
									{
										num4 = 15;
										continue;
									}
									goto case 0;
								case 24:
									flag = shape == null;
									num4 = 10;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
									{
										num4 = 7;
									}
									continue;
								case 18:
									flag4 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE) == null;
									num4 = 17;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb == 0)
									{
										num4 = 1;
									}
									continue;
								case 2:
									num4 = 3;
									continue;
								case 17:
									flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag3.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 9;
									continue;
								case 5:
									flag2 = z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_Selected_ObjectID_Array, sTR_DrawingObject_IndentifyData.object_id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc) & z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_Selected_ObjectType_Array, sTR_DrawingObject_IndentifyData.object_type, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
									num4 = 23;
									continue;
								case 4:
								case 6:
								case 13:
								case 15:
								case 16:
								case 21:
								case 26:
									flag10 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num10 = 34;
									goto IL_0420;
								case 10:
									if (flag)
									{
										num4 = 21;
										continue;
									}
									goto case 18;
								case 25:
									flag11 = !sTR_Canvas_Tag3.is_ForSelectObject;
									num4 = 20;
									continue;
								case 0:
								{
									object obj4 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE);
									if (obj4 == null)
									{
										num4 = 14;
										continue;
									}
									sTR_Canvas_Tag = (clsCanvas_v2.STR_Canvas_Tag)obj4;
									break;
								}
								case 12:
									{
										sTR_Canvas_Tag = sTR_Canvas_Tag2;
										break;
									}
									IL_0420:
									num4 = num10;
									continue;
								}
								sTR_Canvas_Tag3 = sTR_Canvas_Tag;
								num4 = 17;
							}
						}
						finally
						{
							if (enumerator is IDisposable)
							{
								int num11 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
								{
									num11 = 0;
								}
								while (true)
								{
									switch (num11)
									{
									default:
										if (num12 == 989)
										{
											num11 = num12;
											continue;
										}
										break;
									case 1:
										cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
										num11 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 == 0)
										{
											num11 = 0;
										}
										continue;
									case 0:
										break;
									}
									break;
								}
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
		}
	}

	public void Selection_Pick(Point sPoint, Point ePoint)
	{
		int num = 6;
		bool flag = default;
		bool flag2 = default;
		Object_SelectedEventHandler object_SelectedEventHandler = default;
		RectangleGeometry geometry = default;
		IEnumerator enumerator = default;
		int num6 = default;
		bool flag8 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = default;
		bool flag6 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag3 = default;
		bool flag9 = default;
		Shape shape = default;
		bool flag14 = default;
		bool flag3 = default;
		bool flag12 = default;
		bool flag7 = default;
		bool flag5 = default;
		bool flag13 = default;
		bool flag10 = default;
		object obj = default;
		bool flag11 = default;
		Object_SelectedEventHandler object_SelectedEventHandler2 = default;
		Object_SelectedEventHandler object_SelectedEventHandler3 = default;
		int num8 = default;
		GeometryHitTestParameters geometryHitTestParameters = default;
		bool flag4 = default;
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
							goto case 18;
						}
						return;
					case 3:
						flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_SELECTED_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) > 0;
						num3 = 8;
						continue;
					case 16:
						return;
					case 5:
						flag2 = (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref ePoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE) & (C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref ePoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj) < (double)SYS_SELECTION_TOLERANCE);
						num3 = 12;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 != 0)
						{
							num3 = 0;
						}
						continue;
					case 15:
						object_SelectedEventHandler(SYS_SELECTED_LIST);
						num = 12;
						break;
					case 8:
						if (!flag)
						{
							num3 = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
							{
								num3 = 16;
							}
							continue;
						}
						goto case 9;
					case 13:
						geometry = new RectangleGeometry(checked(new Rect(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - (double)SYS_SELECTION_TOLERANCE, W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
						{
							num3 = 18;
						}
						continue;
					case 7:
						try
						{
							enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
							int num4 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870 == 0)
							{
								num4 = 18;
							}
							while (true)
							{
								int num5;
								clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag;
								switch (num4)
								{
								default:
									if (num6 != 54)
									{
										if (num6 == 1034)
										{
											goto IL_022a;
										}
										goto case 29;
									}
									if (!flag8)
									{
										num4 = 7;
										continue;
									}
									goto case 21;
								case 45:
									sTR_Canvas_Tag2 = default;
									num4 = 31;
									continue;
								case 25:
									flag6 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag3.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
									num4 = 9;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f == 0)
									{
										num4 = 1;
									}
									continue;
								case 42:
									SYS_Selected_ObjectID_Array = wRYipomgos();
									num4 = 26;
									continue;
								case 4:
								case 11:
									flag9 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE) == null;
									num4 = 9;
									continue;
								case 36:
									SYS_Selected_ObjectID_Array = wRYipomgos();
									num4 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c == 0)
									{
										num4 = 21;
									}
									continue;
								case 2:
								case 24:
									flag14 = flag3;
									num4 = 14;
									continue;
								case 33:
									flag12 = !isMultiSelect;
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
									{
										num4 = 20;
									}
									continue;
								case 39:
									flag7 = shape == null;
									num4 = 30;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
									{
										num4 = 23;
									}
									continue;
								case 44:
									flag8 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(SYS_SELECTED_LIST, sTR_Canvas_Tag3.xdata, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
									num5 = 54;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
									{
										num5 = 48;
									}
									goto IL_0226;
								case 22:
									if (flag5)
									{
										num4 = 6;
										continue;
									}
									goto case 18;
								case 7:
								case 10:
									flag13 = flag3;
									num4 = 19;
									continue;
								case 20:
									if (flag12)
									{
										num4 = 16;
										continue;
									}
									goto case 2;
								case 14:
									if (flag14)
									{
										num4 = 3;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
										{
											num4 = 20;
										}
										continue;
									}
									goto case 8;
								case 19:
									if (flag13)
									{
										num4 = 37;
										continue;
									}
									goto case 2;
								case 8:
								case 15:
								case 23:
								case 27:
								case 40:
								case 43:
									flag10 = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
									num4 = 34;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
									{
										num4 = 41;
									}
									continue;
								case 5:
								{
									object obj2 = QRU69KTp1QnM6k0ehx1I.DwUTAOlWLtI(shape, QRU69KTp1QnM6k0ehx1I.RQTTpZHkbiE);
									if (obj2 == null)
									{
										num4 = 45;
										continue;
									}
									sTR_Canvas_Tag = (clsCanvas_v2.STR_Canvas_Tag)obj2;
									break;
								}
								case 46:
									shape = obj as Shape;
									num4 = 39;
									continue;
								case 38:
									flag11 = !sTR_Canvas_Tag3.is_ForSelectObject;
									num5 = 35;
									goto IL_0226;
								case 0:
									SYS_Selected_ObjectType_Array = RCpiV16xJW();
									num4 = 33;
									continue;
								case 16:
									object_SelectedEventHandler2 = Object_SelectedEvent;
									num4 = 13;
									continue;
								case 35:
									if (flag11)
									{
										num5 = 40;
										goto IL_0226;
									}
									goto case 44;
								case 41:
									if (!flag10)
									{
										num4 = 12;
										continue;
									}
									goto case 32;
								case 21:
									flag5 = !isMultiSelect;
									num4 = 25;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
									{
										num4 = 22;
									}
									continue;
								case 1:
									if (flag6)
									{
										num4 = 15;
										continue;
									}
									goto case 38;
								case 9:
									if (flag9)
									{
										num4 = 43;
										continue;
									}
									goto case 5;
								case 26:
									SYS_Selected_ObjectType_Array = RCpiV16xJW();
									num4 = 17;
									continue;
								case 28:
									object_SelectedEventHandler3(SYS_SELECTED_LIST);
									num4 = 24;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
									{
										num4 = 49;
									}
									continue;
								case 29:
									object_SelectedEventHandler2(SYS_SELECTED_LIST);
									num4 = 7;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 != 0)
									{
										num4 = 2;
									}
									continue;
								case 34:
									if (object_SelectedEventHandler3 != null)
									{
										num5 = 28;
										goto IL_0226;
									}
									goto case 2;
								case 30:
									if (flag7)
									{
										goto case 8;
									}
									num4 = 11;
									continue;
								case 32:
									obj = BhFZQXTT2y5Z9BuQ1RPu.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), BhFZQXTT2y5Z9BuQ1RPu.haETTKnjIHx);
									num5 = 46;
									goto IL_0226;
								case 37:
									kqoPh3Tpxr0PuscMa0Qb.DwUTAOlWLtI(SYS_SELECTED_LIST, sTR_Canvas_Tag3.xdata, kqoPh3Tpxr0PuscMa0Qb.fl4Tp4EJxyN);
									num4 = 42;
									continue;
								case 17:
									object_SelectedEventHandler3 = Object_SelectedEvent;
									num5 = 34;
									goto IL_0226;
								case 13:
									if (object_SelectedEventHandler2 == null)
									{
										goto case 2;
									}
									num4 = 29;
									continue;
								case 18:
									AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_SELECTED_LIST, sTR_Canvas_Tag3.xdata, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
									num4 = 2;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
									{
										num4 = 36;
									}
									continue;
								case 3:
									goto end_IL_022e;
								case 6:
									b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_SELECTED_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
									num4 = 4;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 != 0)
									{
										num4 = 18;
									}
									continue;
								case 31:
									sTR_Canvas_Tag = sTR_Canvas_Tag2;
									break;
								case 12:
									goto end_IL_022e;
									IL_0226:
									num6 = num5;
									goto IL_022a;
									IL_022a:
									num4 = num6;
									continue;
								}
								sTR_Canvas_Tag3 = sTR_Canvas_Tag;
								num4 = 25;
								continue;
								end_IL_022e:
								break;
							}
						}
						finally
						{
							int num7;
							if (!(enumerator is IDisposable))
							{
								num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
								{
									num7 = 4;
								}
								goto IL_0830;
							}
							goto IL_0854;
							IL_0830:
							while (true)
							{
								switch (num7)
								{
								default:
									if (num8 == 990)
									{
										goto IL_082c;
									}
									break;
								case 1:
									break;
								case 0:
									goto end_IL_0830;
								case 2:
									goto end_IL_0830;
								}
								goto IL_0854;
								IL_082c:
								num7 = num8;
								continue;
								end_IL_0830:
								break;
							}
							goto end_IL_07f3;
							IL_0854:
							cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
							num7 = 2;
							goto IL_0830;
							end_IL_07f3:;
						}
						goto case 3;
					case 11:
					case 17:
						geometryHitTestParameters = new GeometryHitTestParameters(geometry);
						num3 = 2;
						continue;
					case 19:
						flag4 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 0;
						num3 = 14;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be != 0)
						{
							num3 = 16;
						}
						continue;
					case 9:
						object_SelectedEventHandler = Object_SelectedEvent;
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de == 0)
						{
							num3 = 9;
						}
						continue;
					case 4:
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3e52c5bc524841ef879f65a72f66a477 == 0)
						{
							num3 = 3;
						}
						continue;
					case 14:
						if (flag4)
						{
							num = 26;
							break;
						}
						goto case 4;
					case 0:
						if (flag2)
						{
							num = 13;
							break;
						}
						goto case 10;
					case 1:
						if (object_SelectedEventHandler != null)
						{
							num3 = 15;
							continue;
						}
						return;
					case 6:
						b7pOf2T9chfhhaSirTMi.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, b7pOf2T9chfhhaSirTMi.y0VT9ErwvGn);
						num3 = 5;
						continue;
					case 12:
						return;
					case 18:
						flag3 = true;
						num3 = 11;
						continue;
					case 10:
						geometry = new RectangleGeometry(new Rect(fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref ePoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), fbMOU6TB1XXtIr6hdxPX.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref ePoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), fbMOU6TB1XXtIr6hdxPX.rW7TBZMe4vh), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref sPoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj) - grHgDbT5ogVnY0yQXD24.DwUTAOlWLtI(ref ePoint, grHgDbT5ogVnY0yQXD24.d5oT5Imb9Rj), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj), C0naKETjaRPrV0R3judH.DwUTAOlWLtI(W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref sPoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu) - W8sXd1T5hSABlgTc9JEY.DwUTAOlWLtI(ref ePoint, W8sXd1T5hSABlgTc9JEY.HqaT59ZfsHu), C0naKETjaRPrV0R3judH.Ie4Tje1aKfj)));
						num3 = 17;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a != 0)
						{
							num3 = 17;
						}
						continue;
					case 2:
						jDyGZ8TpHQLcCgQAcXS4.DwUTAOlWLtI(mainCanvas, null, PointHitTestResultCallback, geometryHitTestParameters, jDyGZ8TpHQLcCgQAcXS4.l0STpNNfEVW);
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

	public HitTestResultBehavior PointHitTestResultCallback(HitTestResult result)
	{
		int num = 8;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = default;
		bool flag3 = default;
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag3 = default;
		bool flag2 = default;
		object obj = default;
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
						if (num2 != 21)
						{
							if (num2 == 1002)
							{
								goto end_IL_0014;
							}
							goto case 14;
						}
						sTR_Canvas_Tag2 = default;
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 11;
						}
						continue;
					case 12:
						flag3 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(sTR_Canvas_Tag3.xdata, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 9;
						continue;
					case 5:
						flag2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1975460400 ^ -1594405900 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA) != null;
						num3 = 14;
						continue;
					case 1:
						result2 = HitTestResultBehavior.Continue;
						num = 10;
						break;
					case 13:
						AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(SYS_HIT_RESULT_LIST, SnrmC9Tp7BPAT8RBHlK6.DwUTAOlWLtI(result, SnrmC9Tp7BPAT8RBHlK6.JCWTpykPnTy), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 == 0)
						{
							num3 = 8;
						}
						continue;
					case 14:
						if (flag2)
						{
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_38e54720a098405b8d4b4c35d6aedb4d == 0)
							{
								num3 = 0;
							}
							continue;
						}
						goto case 1;
					case 0:
					case 2:
					case 10:
						return result2;
					case 6:
					{
						object obj2 = xihbrsTwheftMapvGPoP.DwUTAOlWLtI(obj, null, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C7EC03 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), new object[0], null, null, null, xihbrsTwheftMapvGPoP.MmJTw90FeYA);
						if (obj2 == null)
						{
							num = 21;
							break;
						}
						sTR_Canvas_Tag = (clsCanvas_v2.STR_Canvas_Tag)obj2;
						goto IL_0295;
					}
					case 8:
						flag = OSZPUhTpiAM1XnPO4HVw.DwUTAOlWLtI(SnrmC9Tp7BPAT8RBHlK6.DwUTAOlWLtI(result, SnrmC9Tp7BPAT8RBHlK6.JCWTpykPnTy), OSZPUhTpiAM1XnPO4HVw.jVZTpr3wbTF) == mainCanvas;
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb == 0)
						{
							num3 = 7;
						}
						continue;
					case 9:
						if (flag3)
						{
							num3 = 13;
							continue;
						}
						goto case 1;
					case 3:
						obj = SnrmC9Tp7BPAT8RBHlK6.DwUTAOlWLtI(result, SnrmC9Tp7BPAT8RBHlK6.JCWTpykPnTy);
						num3 = 5;
						continue;
					case 4:
						result2 = HitTestResultBehavior.Continue;
						num3 = 2;
						continue;
					case 7:
						if (flag)
						{
							num3 = 3;
							continue;
						}
						goto case 1;
					case 11:
						{
							sTR_Canvas_Tag = sTR_Canvas_Tag2;
							goto IL_0295;
						}
						IL_0295:
						sTR_Canvas_Tag3 = sTR_Canvas_Tag;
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

	private clsSYS_TYPE.cSTR_Point ojTiBt5ufn(clsSYS_TYPE.cSTR_Point P_0)
	{
		int num = 1;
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
				case 1:
					result = new clsSYS_TYPE.cSTR_Point(Draw_Config.Doi_Toa_Do_X(P_0.X), Draw_Config.Doi_Toa_Do_Y(P_0.Y));
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
					{
						num2 = 3;
					}
					continue;
				case 0:
				case 2:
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

	private clsSYS_TYPE.cSTR_Point qc7ibE1BAo(Point P_0)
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
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
					{
						num2 = 4;
					}
					continue;
				case 0:
				case 1:
					break;
				}
				goto IL_0097;
				IL_0025:
				if (num == 990)
				{
					break;
				}
				goto IL_0097;
				IL_0097:
				return result;
			}
		}
	}

	private int Iy1i2yvr4y(Point P_0)
	{
		int num = 11;
		string text = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		int result = default;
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
						if (num2 != 19)
						{
							if (num2 == 1000)
							{
								goto end_IL_0014;
							}
							goto case 10;
						}
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6F1A4F6D ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.X, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(PointSnap_Delta), Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 16;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 12;
						}
						continue;
					case 11:
						cSTR_Point = qc7ibE1BAo(P_0);
						num3 = 10;
						continue;
					case 12:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116C41E2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Point.X, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(PointSnap_Delta), Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
						{
							num3 = 0;
						}
						continue;
					case 6:
						result = cSTR_DrawingObject.id;
						num3 = 3;
						continue;
					case 0:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6D0B4FC7 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(VahOZtTjDNbxNJi78tGc.DwUTAOlWLtI(cSTR_Point.Y, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(PointSnap_Delta), Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), VahOZtTjDNbxNJi78tGc.iYUTjRe4OYD), mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num3 = 15;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f == 0)
						{
							num3 = 4;
						}
						continue;
					case 2:
						if (flag)
						{
							num3 = 6;
							continue;
						}
						goto case 8;
					case 5:
						flag = cSTR_DrawingObject != null;
						num3 = 2;
						continue;
					case 7:
						cSTR_DrawingObject = (clsKCS_DrawingObject.cSTR_DrawingObject)dataObject.Select_Row_First(text);
						num3 = 5;
						continue;
					case 1:
					case 3:
					case 9:
						return result;
					case 10:
						text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A493FC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(35, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
						num = 19;
						break;
					case 4:
						text = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x28B7A3D4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30), mHpESvTh8bZ5nJi3SYLt.DwUTAOlWLtI(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Point.Y, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(new decimal(PointSnap_Delta), Draw_Config.Scale, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw), A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), mHpESvTh8bZ5nJi3SYLt.fw8ThUbf0Uq), FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
						num = 7;
						break;
					case 8:
						result = 0;
						num3 = 9;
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

	private clsSYS_TYPE.cSTR_Point t0HiKThtys(Point P_0)
	{
		int num = 1;
		decimal y = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point result = default;
		decimal x = default;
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
						goto case 2;
					case 4:
						y = new decimal(T0MN8JCYbRMDHi2qwwM.rRBCqAM9d3(cSTR_Point.Y, Snap_Size, _0020: false));
						num = 3;
						break;
					case 1:
						cSTR_Point = qc7ibE1BAo(P_0);
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
						{
							num3 = 0;
						}
						continue;
					case 3:
						result = new clsSYS_TYPE.cSTR_Point(x, y);
						num = 11;
						break;
					case 2:
						return result;
					case 0:
						x = new decimal(T0MN8JCYbRMDHi2qwwM.rRBCqAM9d3(cSTR_Point.X, Snap_Size, _0020: false));
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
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
		}
	}

	private ArrayList wRYipomgos()
	{
		int num = 1;
		ArrayList result = default;
		ArrayList arrayList = default;
		IEnumerator enumerator = default;
		int num4 = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		string xText = default;
		bool flag2 = default;
		int object_id = default;
		bool flag = default;
		int num6 = default;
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
					goto case 2;
				case 2:
				case 4:
					return result;
				case 3:
					result = arrayList;
					num2 = 4;
					break;
				case 0:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_SELECTED_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 8;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num4 != 16)
								{
									if (num4 == 996)
									{
										goto IL_007c;
									}
									goto case 1;
								}
								sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(xText);
								num3 = 15;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num3 = 0;
								}
								continue;
							case 3:
								flag2 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(arrayList, object_id, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
								num3 = 7;
								continue;
							case 4:
								xText = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
								num4 = 16;
								goto IL_007c;
							case 7:
								if (flag2)
								{
									num3 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
									{
										num3 = 1;
									}
									continue;
								}
								goto case 5;
							case 0:
								object_id = sTR_DrawingObject_IndentifyData.object_id;
								num3 = 3;
								continue;
							case 5:
							case 8:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f != 0)
								{
									num3 = 2;
								}
								continue;
							case 1:
								AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, object_id, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
								num3 = 5;
								continue;
							case 2:
								if (!flag)
								{
									num3 = 6;
									continue;
								}
								goto case 4;
							case 6:
								break;
								IL_007c:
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
							int num5 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 == 0)
							{
								num5 = 0;
							}
							while (true)
							{
								switch (num5)
								{
								default:
									if (num6 == 989)
									{
										num5 = num6;
										continue;
									}
									break;
								case 0:
									break;
								case 1:
									goto end_IL_021d;
								}
								cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
								num5 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc != 0)
								{
									num5 = 1;
								}
								continue;
								end_IL_021d:
								break;
							}
						}
					}
					goto case 3;
				case 1:
					arrayList = new ArrayList();
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83a6ab12784f407b86d69281032c77f6 == 0)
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

	private ArrayList RCpiV16xJW()
	{
		int num = 4;
		IEnumerator enumerator = default;
		int num5 = default;
		int object_type = default;
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = default;
		ArrayList arrayList = default;
		bool flag2 = default;
		string xText = default;
		bool flag = default;
		int num7 = default;
		ArrayList result = default;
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
				case 3:
					try
					{
						enumerator = MHcCU8TwiMLOpbl3jsZN.DwUTAOlWLtI(SYS_SELECTED_LIST, MHcCU8TwiMLOpbl3jsZN.Cu8TwrIFWKL);
						int num3 = 3;
						while (true)
						{
							int num4;
							switch (num3)
							{
							default:
								if (num5 != 17)
								{
									if (num5 == 997)
									{
										goto IL_006b;
									}
									goto case 8;
								}
								object_type = (int)sTR_DrawingObject_IndentifyData.object_type;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 == 0)
								{
									num3 = 5;
								}
								continue;
							case 2:
								AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, object_type, AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
								{
									num3 = 17;
								}
								continue;
							case 1:
								flag2 = !z8mc8cTrkfseJwF62rL5.DwUTAOlWLtI(arrayList, object_type, z8mc8cTrkfseJwF62rL5.UNMTr3M4Ryc);
								num3 = 7;
								continue;
							case 4:
								sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(xText);
								num4 = 16;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0c4ee43a5f4b46de9895183308714aea != 0)
								{
									num4 = 17;
								}
								goto IL_0067;
							case 7:
								if (!flag2)
								{
									num4 = 9;
									goto IL_0067;
								}
								goto case 2;
							case 3:
							case 6:
							case 9:
								flag = CDI77RTwBtuq553njJLC.DwUTAOlWLtI(enumerator, CDI77RTwBtuq553njJLC.U5aTwby20NG);
								num3 = 5;
								continue;
							case 8:
								xText = N8OyFXTwH8xNANixUhhn.DwUTAOlWLtI(zR9EaYTwkuKAL7O2jMLC.DwUTAOlWLtI(enumerator, zR9EaYTwkuKAL7O2jMLC.d0tTw33xYt2), N8OyFXTwH8xNANixUhhn.DEbTwNJnjhP);
								num3 = 4;
								continue;
							case 5:
								if (!flag)
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
									{
										num3 = 6;
									}
									continue;
								}
								goto case 8;
							case 0:
								break;
								IL_006b:
								num3 = num5;
								continue;
								IL_0067:
								num5 = num4;
								goto IL_006b;
							}
							break;
						}
					}
					finally
					{
						int num6;
						if (!(enumerator is IDisposable))
						{
							num6 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 == 0)
							{
								num6 = 1;
							}
							goto IL_0249;
						}
						goto IL_0291;
						IL_0249:
						while (true)
						{
							switch (num6)
							{
							default:
								if (num7 == 990)
								{
									goto IL_0245;
								}
								break;
							case 1:
								goto end_IL_0249;
							case 2:
								break;
							case 0:
								goto end_IL_0249;
							}
							goto IL_0291;
							IL_0245:
							num6 = num7;
							continue;
							end_IL_0249:
							break;
						}
						goto end_IL_020c;
						IL_0291:
						cpJyN1TTc0xKSdhZkrVP.DwUTAOlWLtI(enumerator as IDisposable, cpJyN1TTc0xKSdhZkrVP.Od1TTE4Un64);
						num6 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
						{
							num6 = 0;
						}
						goto IL_0249;
						end_IL_020c:;
					}
					break;
				case 4:
					arrayList = new ArrayList();
					num2 = 5;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b != 0)
					{
						num2 = 3;
					}
					continue;
				case 1:
				case 2:
					return result;
				case 0:
					break;
				}
				result = arrayList;
				num2 = 2;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
				{
					num2 = 0;
				}
				continue;
				end_IL_0014:
				break;
			}
		}
	}

	public void Render_Unit_BreakLine(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 10;
		checked
		{
			clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
			decimal x2 = default;
			decimal y2 = default;
			int num4 = default;
			clsCanvas_v2.STR_Canvas_Tag xtag = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
			clsSYS_TYPE.cSTR_Point midPoint = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
			ArrayList arrayList = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point5 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point7 = default;
			decimal x = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point6 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point8 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
			decimal y = default;
			clsSYS_TYPE.cSTR_Line cSTR_Line = default;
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
								goto case 13;
							}
							cSTR_Point4 = new clsSYS_TYPE.cSTR_Point(x2, y2);
							num3 = 17;
							continue;
						case 16:
							num4 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(xobject.draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
							num = 8;
							break;
						case 1:
							xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
							{
								num3 = 8;
							}
							continue;
						case 14:
							x2 = xobject.x2;
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
							{
								num3 = 13;
							}
							continue;
						case 13:
							y2 = xobject.y2;
							num3 = 16;
							continue;
						case 2:
							cSTR_Point2 = Helper_Math.Return_Point_In_Line(midPoint, cSTR_Point3, new decimal(num4));
							num3 = 6;
							continue;
						case 7:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, ojTiBt5ufn(cSTR_Point5), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0fc01ba52dcb40198690d1a321f8fff0 == 0)
							{
								num3 = 21;
							}
							continue;
						case 3:
							cSTR_Point7 = Helper_Math.Return_Point_In_Line(cSTR_Point4, cSTR_Point3, new decimal(-num4));
							num3 = 2;
							continue;
						case 10:
							x = xobject.x1;
							num3 = 9;
							continue;
						case 11:
							arrayList = new ArrayList();
							num3 = 23;
							continue;
						case 21:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, ojTiBt5ufn(cSTR_Point6), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b != 0)
							{
								num3 = 4;
							}
							continue;
						case 23:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, ojTiBt5ufn(cSTR_Point8), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
							{
								num3 = 7;
							}
							continue;
						case 19:
							clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList, isClosed: false, xtag);
							num3 = 15;
							continue;
						case 20:
							cSTR_Point8 = Helper_Math.Return_Point_In_Line(cSTR_Point3, cSTR_Point4, new decimal(-num4));
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num3 = 8;
							}
							continue;
						case 4:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, ojTiBt5ufn(cSTR_Point7), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 19;
							continue;
						case 5:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, ojTiBt5ufn(cSTR_Point), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 7;
							continue;
						case 6:
							cSTR_Point6 = Helper_Math.Return_Point_In_Line(midPoint, cSTR_Point4, new decimal(num4));
							num3 = 22;
							continue;
						case 15:
							return;
						case 0:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList, ojTiBt5ufn(cSTR_Point2), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 12;
							}
							continue;
						case 9:
							y = xobject.y1;
							num3 = 14;
							continue;
						case 12:
							cSTR_Point5 = Helper_Math.Return_Offset_Point(cSTR_Line, cSTR_Point6, new decimal(-num4));
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b052f3c5ff564d90b712d5696ae665fe == 0)
							{
								num3 = 1;
							}
							continue;
						case 17:
							cSTR_Line = new clsSYS_TYPE.cSTR_Line(cSTR_Point3, cSTR_Point4);
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
							{
								num3 = 8;
							}
							continue;
						case 18:
							midPoint = cSTR_Line.Get_MidPoint();
							num3 = 20;
							continue;
						case 8:
							cSTR_Point3 = new clsSYS_TYPE.cSTR_Point(x, y);
							num = 30;
							break;
						case 22:
							cSTR_Point = Helper_Math.Return_Offset_Point(cSTR_Line, cSTR_Point2, new decimal(num4));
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
	}

	public void Render_Unit_Dimention(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 16;
		decimal y2 = default;
		decimal text_height = default;
		decimal x2 = default;
		clsSYS_TYPE.cSTR_Point p6 = default;
		clsSYS_TYPE.cSTR_Point p8 = default;
		decimal x = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point p3 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		int num7 = default;
		clsSYS_TYPE.cSTR_Line cSTR_Line = default;
		decimal num6 = default;
		clsSYS_TYPE.cSTR_Point midPoint = default;
		decimal delta = default;
		decimal num4 = default;
		clsSYS_TYPE.cSTR_Point p5 = default;
		clsSYS_TYPE.cSTR_Point p = default;
		clsSYS_TYPE.cSTR_Point p9 = default;
		decimal num5 = default;
		clsSYS_TYPE.cSTR_Point p7 = default;
		clsSYS_TYPE.cSTR_Point p2 = default;
		decimal dim_foot = default;
		decimal y = default;
		clsSYS_TYPE.cSTR_Point p4 = default;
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
						if (num2 != 40)
						{
							if (num2 == 1021)
							{
								goto end_IL_0014;
							}
							goto case 13;
						}
						y2 = xobject.y1;
						num3 = 30;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
						{
							num3 = 1;
						}
						continue;
					case 13:
						text_height = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, xobject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
						{
							num3 = 7;
						}
						continue;
					case 16:
						x2 = xobject.x1;
						num = 40;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num = 38;
						}
						break;
					case 12:
						dataObject_Extent.Add_Line(p6, p8, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
						num3 = 22;
						continue;
					case 1:
						x = xobject.x2;
						num3 = 24;
						continue;
					case 11:
						dataObject_Extent.Add_Line(cSTR_Point, p3, xobject.layer);
						num3 = 3;
						continue;
					case 10:
						dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, HRM7W5TwJerODT5bXUO5.DwUTAOlWLtI(num7, HRM7W5TwJerODT5bXUO5.SBmTwFmhmFp), text_height, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 != 0)
						{
							num3 = 20;
						}
						continue;
					case 22:
						num7 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(Helper_Math.Return_Khoang_Cach(xobject.x1, xobject.y1, xobject.x2, xobject.y2), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 19;
						continue;
					case 6:
						num6 = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, xobject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 29;
						continue;
					case 18:
						cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line.Get_Anfa(), midPoint, delta);
						num3 = 10;
						continue;
					case 2:
						num4 = new decimal((int)xobject.dim_sidevalue);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 == 0)
						{
							num3 = 12;
						}
						continue;
					case 17:
						p8 = Helper_Math.Return_Xoay_Diem(p5, cSTR_Line.Get_P2(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + 3.9269908169872414));
						num3 = 21;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
						{
							num3 = 12;
						}
						continue;
					case 0:
						return;
					case 31:
						dataObject_Extent.Add_Line(p, p9, xobject.layer);
						num3 = 11;
						continue;
					case 7:
						p = new clsSYS_TYPE.cSTR_Point(x2, y2);
						num3 = 26;
						continue;
					case 3:
						num5 = num6;
						num = 30;
						break;
					case 32:
						p7 = Helper_Math.Return_Xoay_Diem(p2, cSTR_Line.Get_P1(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 4.0));
						num3 = 23;
						continue;
					case 33:
						p9 = Helper_Math.Return_Point_In_Line(p, cSTR_Line.Get_P1(), A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(dim_foot, num6, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP));
						num3 = 15;
						continue;
					case 21:
						num7 = Qm9xXPTT8tKXG2l8jJTi.DwUTAOlWLtI(xobject.label, Qm9xXPTT8tKXG2l8jJTi.c4ETTU2oRVp);
						num3 = 20;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 3;
						}
						continue;
					case 29:
						delta = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, xobject.draw_scale, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
						num3 = 13;
						continue;
					case 24:
						y = xobject.y2;
						num3 = 25;
						continue;
					case 15:
						p3 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Line.Get_P2(), A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(dim_foot, num6, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP));
						num = 31;
						break;
					case 5:
						dim_foot = xobject.dim_foot;
						num3 = 2;
						continue;
					case 25:
					{
						clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
						num3 = 5;
						continue;
					}
					case 8:
						dataObject_Extent.Add_Line(p7, p4, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
						num3 = 14;
						continue;
					case 19:
						flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xobject.label, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
						num3 = 4;
						continue;
					case 9:
						p6 = Helper_Math.Return_Xoay_Diem(p5, cSTR_Line.Get_P2(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 4.0));
						num3 = 17;
						continue;
					case 28:
						dataObject_Extent.Add_Line(cSTR_Line, xobject.layer);
						num3 = 33;
						continue;
					case 20:
						midPoint = cSTR_Line.Get_MidPoint();
						num3 = 18;
						continue;
					case 4:
						if (flag)
						{
							num = 21;
							break;
						}
						goto case 20;
					case 14:
						p5 = new clsSYS_TYPE.cSTR_Point(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Line.X2, num5, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), cSTR_Line.Y2);
						num3 = 9;
						continue;
					case 23:
						p4 = Helper_Math.Return_Xoay_Diem(p2, cSTR_Line.Get_P1(), new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(cSTR_Line.Get_Anfa(), OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + 3.9269908169872414));
						num3 = 8;
						continue;
					case 30:
						p2 = new clsSYS_TYPE.cSTR_Point(A3xXafT5piUnBqcqQ20d.DwUTAOlWLtI(cSTR_Line.X1, num5, A3xXafT5piUnBqcqQ20d.veYT5V4P4oP), cSTR_Line.Y1);
						num3 = 32;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
						{
							num3 = 14;
						}
						continue;
					case 27:
						cSTR_Line = Helper_Math.Return_Offset_Line(p, cSTR_Point, bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(dim_foot, num4, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun));
						num3 = 28;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
						{
							num3 = 13;
						}
						continue;
					case 26:
						cSTR_Point = new clsSYS_TYPE.cSTR_Point(x, y);
						num3 = 27;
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
		int num = 20;
		checked
		{
			ArrayList arrayList2 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
			clsSYS_TYPE.cSTR_Point p2 = default;
			clsSYS_TYPE.cSTR_Point p3 = default;
			bool flag = default;
			ArrayList arrayList = default;
			bool flag2 = default;
			int num5 = default;
			int num4 = default;
			clsCanvas_v2.STR_Canvas_Tag xtag = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
			clsSYS_TYPE.cSTR_Point p = default;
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
								goto case 5;
							}
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, ojTiBt5ufn(cSTR_Point), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 22;
							continue;
						case 8:
							cSTR_Point = Helper_Math.Return_Point_In_Line(p2, p3, 15m);
							num3 = 23;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
							{
								num3 = 21;
							}
							continue;
						case 1:
							return;
						case 11:
							return;
						case 19:
							flag = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) < 2;
							num3 = 30;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 4;
							}
							continue;
						case 14:
							flag2 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) == 2;
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num3 = 21;
							}
							continue;
						case 3:
						case 16:
							if (num5 > num4)
							{
								num3 = 25;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num3 = 22;
								}
								continue;
							}
							goto case 9;
						case 20:
							arrayList = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(xobject.coors);
							num3 = 19;
							continue;
						case 7:
						case 12:
							xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5da5b5a657744642ac03f9307295d74c == 0)
							{
								num3 = 17;
							}
							continue;
						case 23:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, ojTiBt5ufn(cSTR_Point2), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num = 33;
							break;
						case 6:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, ojTiBt5ufn((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 14;
							continue;
						case 5:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, ojTiBt5ufn((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 7;
							}
							continue;
						case 9:
							p = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, num5 - 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
							{
								num3 = 13;
							}
							continue;
						case 4:
							if (flag)
							{
								return;
							}
							num3 = 26;
							continue;
						case 22:
							num5++;
							num3 = 3;
							continue;
						case 15:
							p3 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, num5 + 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 18;
							continue;
						case 24:
						case 26:
							arrayList2 = new ArrayList();
							num3 = 6;
							continue;
						case 18:
							cSTR_Point2 = Helper_Math.Return_Point_In_Line(p2, p, 15m);
							num = 8;
							break;
						case 25:
							AJvSdsTwx6FoEpWgLads.DwUTAOlWLtI(arrayList2, ojTiBt5ufn((clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp)), AJvSdsTwx6FoEpWgLads.f1tTw4evNAW);
							num3 = 12;
							continue;
						case 13:
							p2 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, num5, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 15;
							continue;
						case 21:
							if (!flag2)
							{
								num3 = 11;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 5;
						case 10:
							num5 = 1;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 != 0)
							{
								num3 = 16;
							}
							continue;
						case 17:
							clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList2, isClosed: false, xtag);
							num3 = 31;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
						case 2:
							num4 = P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(arrayList, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 2;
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
	}

	public void Render_Unit_RebarNotes_Type1(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 13;
		clsSYS_TYPE.cSTR_Point cSTR_Point = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
		decimal num4 = default;
		ArrayList arrayList = default;
		bool flag = default;
		int num5 = default;
		clsSYS_TYPE.cSTR_Line cSTR_Line = default;
		clsSYS_TYPE.cSTR_Point p_source = default;
		decimal num6 = default;
		clsSYS_TYPE.KCS_TextAlignment text_alignment = default;
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
		clsSYS_TYPE.STR_BAR_INFO sTR_BAR_INFO = default;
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
							goto case 4;
						}
						cSTR_Point = Helper_Math.Return_Point_In_Line(cSTR_Point3, cSTR_Point4, NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(num4, NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK));
						num3 = 19;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 == 0)
						{
							num3 = 26;
						}
						continue;
					case 7:
						arrayList = RCPiN8uDSEYRG9OBvss.DTxuv9M19J(xobject.coors);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
						{
							num3 = 5;
						}
						continue;
					case 16:
						break;
					case 1:
						cSTR_Point4 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
						num3 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num3 = 7;
						}
						continue;
					case 8:
						flag = M4uXqQTjtPsRv7GC0bQ2.DwUTAOlWLtI(cSTR_Point3.X, cSTR_Point4.X, M4uXqQTjtPsRv7GC0bQ2.UEdTjqC5x4Z) > 0;
						num3 = 22;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
						{
							num3 = 11;
						}
						continue;
					case 0:
						cSTR_Point3 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(arrayList, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
						num3 = 25;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b != 0)
						{
							num3 = 1;
						}
						continue;
					case 17:
						Render_Unit_Leader(arrayList, xobject.leader_head_type, new decimal(num5));
						num3 = 10;
						continue;
					case 10:
						return;
					case 6:
						cSTR_Line = new clsSYS_TYPE.cSTR_Line(cSTR_Point3, cSTR_Point4);
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
						{
							num3 = 2;
						}
						continue;
					case 14:
						p_source = Helper_Math.Return_Point_In_Line(cSTR_Point3, cSTR_Point4, e8pLo0TjY7ciZE9wewhR.DwUTAOlWLtI(num6, e8pLo0TjY7ciZE9wewhR.twRTjmpQ39g));
						num3 = 15;
						continue;
					case 3:
						num6 = NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(num6, NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK);
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
						{
							num3 = 5;
						}
						continue;
					case 2:
						num4 = Helper_KCSConfig.Get_TextHeight(num5);
						num3 = 16;
						continue;
					case 11:
						if (flag)
						{
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num3 = 6;
							}
							continue;
						}
						goto case 14;
					case 5:
						text_alignment = clsSYS_TYPE.KCS_TextAlignment.BottomRight;
						num3 = 14;
						continue;
					case 15:
						cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line, p_source, num6);
						num3 = 2;
						continue;
					case 19:
						dataObject_Extent.Add_Text(cSTR_Point.X, cSTR_Point.Y, sTR_BAR_INFO.SH, num4, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.MiddleCenter);
						num3 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num3 = 9;
						}
						continue;
					case 18:
						text_alignment = clsSYS_TYPE.KCS_TextAlignment.BottomLeft;
						num3 = 8;
						continue;
					case 13:
						num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(xobject.draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num3 = 12;
						continue;
					case 4:
						num6 = Helper_KCSConfig.Get_TextSpace(num5);
						num3 = 18;
						continue;
					case 9:
						dataObject_Extent.Add_Circle(cSTR_Point.X, cSTR_Point.Y, num4, clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_CIRCLE);
						num3 = 17;
						continue;
					case 12:
						sTR_BAR_INFO = new clsSYS_TYPE.STR_BAR_INFO(xobject.label);
						num3 = 7;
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
			dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, sTR_BAR_INFO.Get_to_ShowText(), num4, cSTR_Line.Get_Anfa(), text_alignment);
			num = 26;
		}
	}

	public void Render_Unit_Leader(ArrayList pArray, clsSYS_TYPE.ENUM_LeaderHeadType LeaderHeadType, decimal draw_scale)
	{
		int num = 1;
		checked
		{
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point4 = default;
			clsSYS_TYPE.cSTR_Point p = default;
			clsSYS_TYPE.cSTR_Point p_source = default;
			decimal num4 = default;
			clsSYS_TYPE.ENUM_LeaderHeadType eNUM_LeaderHeadType = default;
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
							if (num2 != 26)
							{
								if (num2 == 1007)
								{
									goto end_IL_0014;
								}
								goto case 8;
							}
							cSTR_Point = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 19;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
						{
							clsSYS_TYPE.cSTR_Point cSTR_Point2 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, 0, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
							{
								num3 = 0;
							}
							continue;
						}
						case 19:
							dataObject_Extent.Add_Polyline(pArray, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 15;
							continue;
						case 16:
							return;
						case 10:
							dataObject_Extent.Add_Stick(cSTR_Point.X, cSTR_Point.Y, PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n));
							num3 = 16;
							continue;
						case 2:
							return;
						case 5:
							cSTR_Point4 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point, p), p_source, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(NJ2AUIT5n2aO6XgVlnH6.DwUTAOlWLtI(num4, NJ2AUIT5n2aO6XgVlnH6.mLaT50AUkSK), 3m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw));
							num = 13;
							break;
						case 15:
							eNUM_LeaderHeadType = LeaderHeadType;
							num3 = 18;
							continue;
						case 17:
							num4 = new decimal(Helper_KCSConfig.Get_DimExt(PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n)));
							num3 = 9;
							continue;
						case 3:
							return;
						case 7:
							return;
						case 8:
						case 14:
							if (eNUM_LeaderHeadType != clsSYS_TYPE.ENUM_LeaderHeadType.Arrow)
							{
								num3 = 15;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
								{
									num3 = 2;
								}
								continue;
							}
							goto case 17;
						case 13:
							dataObject_Extent.Add_Line(p2, cSTR_Point, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 12;
							continue;
						case 12:
							dataObject_Extent.Add_Line(cSTR_Point4, cSTR_Point, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 11;
							continue;
						case 4:
							p2 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point, p), p_source, VQyX8mTjn33EqnuiQYjQ.DwUTAOlWLtI(num4, 3m, VQyX8mTjn33EqnuiQYjQ.jn2Tj03Fibw));
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 5;
							}
							continue;
						case 11:
							dataObject_Extent.Add_Line(p2, cSTR_Point4, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
							num3 = 7;
							continue;
						case 18:
							if (eNUM_LeaderHeadType != clsSYS_TYPE.ENUM_LeaderHeadType.Stick)
							{
								num3 = 14;
								continue;
							}
							goto case 10;
						case 6:
							p = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.DwUTAOlWLtI(pArray, P0nG0STw1TxnXMbLt71J.wnvTwZ479Fc) - 2, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
							{
								num = 26;
							}
							break;
						case 0:
						{
							clsSYS_TYPE.cSTR_Point cSTR_Point3 = (clsSYS_TYPE.cSTR_Point)zvZhZ9Twoam7nWgOBKAh.DwUTAOlWLtI(pArray, 1, zvZhZ9Twoam7nWgOBKAh.m4JTwICK7pp);
							num3 = 6;
							continue;
						}
						case 9:
							p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, p, num4);
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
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
			}
		}
	}

	public void Render_Unit_Section_Symbol(clsKCS_DrawingObject.cSTR_DrawingObject xobject)
	{
		int num = 23;
		checked
		{
			clsSYS_TYPE.cSTR_Point p3 = default;
			decimal num6 = default;
			clsSYS_TYPE.cSTR_Line cSTR_Line = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point = default;
			string label = default;
			decimal text_height = default;
			bool flag = default;
			clsSYS_TYPE.cSTR_Point p4 = default;
			clsSYS_TYPE.cSTR_Point p2 = default;
			int num4 = default;
			int num5 = default;
			clsSYS_TYPE.cSTR_Point p_source2 = default;
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = default;
			decimal delta = default;
			clsSYS_TYPE.cSTR_Point p = default;
			clsSYS_TYPE.cSTR_Point p_source = default;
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
								goto case 23;
							}
							p3 = xobject.Get_P1();
							num3 = 7;
							continue;
						case 18:
							num6 = cSTR_Line.Get_Anfa();
							num3 = 29;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a8b9befbd7764b688693b0f38f03fbd2 == 0)
							{
								num3 = 1;
							}
							continue;
						case 0:
							dataObject_Extent.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
							num3 = 3;
							continue;
						case 4:
							if (flag)
							{
								num3 = 12;
								continue;
							}
							goto case 0;
						case 5:
							p4 = Helper_Math.Return_Point_In_Line(p3, p2, new decimal(-num4));
							num3 = 8;
							continue;
						case 23:
							num5 = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(xobject.draw_scale, PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
							num3 = 22;
							continue;
						case 19:
							p_source2 = Helper_Math.Return_Point_In_Line(p2, p3, new decimal((double)(-num4) / 2.0));
							num3 = 21;
							continue;
						case 20:
							text_height = bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(num5), bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun);
							num3 = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
							{
								num3 = 10;
							}
							continue;
						case 1:
							flag = OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) < Math.PI / 4.0;
							num3 = 4;
							continue;
						case 16:
							dataObject_Extent.Add_Line(p4, p3, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
							{
								num3 = 17;
							}
							continue;
						case 14:
							cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line, p_source2, delta);
							num3 = 16;
							continue;
						case 10:
							label = xobject.label;
							num = 30;
							break;
						case 6:
							return;
						case 9:
							delta = Helper_KCSConfig.Get_TextSpace(num5);
							num3 = 20;
							continue;
						case 17:
							dataObject_Extent.Add_Line(p, p2, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
							num3 = 18;
							continue;
						case 15:
							dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, num6, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
							num3 = 6;
							continue;
						case 3:
							dataObject_Extent.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, new decimal(OcmwJRTw2U3WjMpXE01n.DwUTAOlWLtI(num6, OcmwJRTw2U3WjMpXE01n.DZNTwKbjGMC) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
							{
								num3 = 18;
							}
							continue;
						case 12:
							dataObject_Extent.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, num6, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
							num3 = 15;
							continue;
						case 13:
							cSTR_Point = Helper_Math.Return_Offset_Point(cSTR_Line, p_source, delta);
							num = 14;
							break;
						case 8:
							p_source = Helper_Math.Return_Point_In_Line(p3, p2, new decimal((double)(-num4) / 2.0));
							num3 = 11;
							continue;
						case 7:
							p2 = xobject.Get_P2();
							num3 = 5;
							continue;
						case 22:
							num4 = kcs_common.clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght * num5;
							num3 = 9;
							continue;
						case 2:
							return;
						case 21:
							cSTR_Line = new clsSYS_TYPE.cSTR_Line(p3, p2);
							num3 = 13;
							continue;
						case 11:
							p = Helper_Math.Return_Point_In_Line(p2, p3, new decimal(-num4));
							num3 = 19;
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

	static ctrCanvas()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool tH1G4xw7Kni8JXlL1GuH()
	{
		return hjmSDjw72YPfStKOB8vO == null;
	}

	internal static ctrCanvas nO51Xlw7pYboDoXFXflk()
	{
		return hjmSDjw72YPfStKOB8vO;
	}
}
