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
using DiQi0XRUYTYBTrpoNSs;
using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0014;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0042;
using kcs_common;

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

	private bool booleanField_0918;

	private bool booleanField_0919;

	private clsSYS_TYPE.ENUM_MouseEvent T1ibGGOAxy;

	private int int32Field_0920;

	private int int32Field_0921;

	private int int32Field_0922;

	private int int32Field_0923;

	private int OGQbgBIahN;

	private int AAVbj782x3;

	private clsFunc_GRAPH.cSTR_Graph_2D generatedField_0924;

	private clsKCS_DrawingObject.clsKCS_DrawingObjectData PpqbhkP1TL;

	private clsKCS_DrawingObject.clsKCS_DrawingObjectData clsKCS_DrawingObjectDataField_0925;

	private Rectangle rectangleField_0926;

	private int int32Field_0927;

	private int int32Field_0928;

	private Line lineField_0929;

	private Rectangle rectangleField_0930;

	private Ellipse ellipseField_0931;

	private TextBlock textBlockField_0932;

	private TextBlock EfvboayGVB;

	private int int32Field_0933;

	private Point pointField_0934;

	private object generatedField_0935;

	private Point pointField_0936;

	private Point PDSbJNlkIX;

	private Point P68br94HBB;

	public ArrayList SYS_PickedPoint_Array;

	public ArrayList SYS_SELECTED_LIST;

	private ArrayList JWobwPZCLs;

	private ArrayList bwcbzOJbkO;

	public int SYS_SELECTION_TOLERANCE;

	public ArrayList SYS_PREVIEW_LIST;

	public ArrayList SYS_HIT_RESULT_LIST;

	private BackgroundWorker backgroundWorkerField_0937;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Object_SelectedEventHandler object_SelectedEventHandlerField_0938;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandlerField_0939;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandlerField_0940;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandlerField_0941;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandlerField_0942;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandlerField_0943;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("mainGrid")]
	private Grid O3h2llqcuy;

	[AccessedThroughProperty("mainCanvas")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas canvasField_0944;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("stpInfo")]
	private StackPanel stackPanelField_0945;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblXY")]
	private TextBlock textBlockField_0946;

	private bool PUZ2DsUUZN;

	private static ctrCanvas XxXkgK6w4vuCWN1RExls;

	public bool isCanZoom
	{
		get
		{
			return booleanField_0918;
		}
		set
		{
			booleanField_0918 = value;
		}
	}

	public bool isMultiSelect
	{
		get
		{
			return booleanField_0919;
		}
		set
		{
			booleanField_0919 = value;
		}
	}

	public int Draw_Space_Border
	{
		get
		{
			return int32Field_0920;
		}
		set
		{
			int32Field_0920 = value;
		}
	}

	public clsSYS_TYPE.ENUM_MouseEvent Mouse_Event
	{
		get
		{
			return T1ibGGOAxy;
		}
		set
		{
			T1ibGGOAxy = value;
		}
	}

	public int PointSnap_Delta
	{
		get
		{
			return int32Field_0921;
		}
		set
		{
			int32Field_0921 = value;
		}
	}

	public int Snap_Size
	{
		get
		{
			return AAVbj782x3;
		}
		set
		{
			AAVbj782x3 = value;
		}
	}

	public int DrawPoint_Dx
	{
		get
		{
			return int32Field_0923;
		}
		set
		{
			int32Field_0923 = value;
		}
	}

	public int DrawPoint_Dy
	{
		get
		{
			return OGQbgBIahN;
		}
		set
		{
			OGQbgBIahN = value;
		}
	}

	public int TempLine_Offset
	{
		get
		{
			return int32Field_0922;
		}
		set
		{
			int32Field_0922 = value;
		}
	}

	internal virtual Grid HA_LEGACY_mainGrid
	{
		[CompilerGenerated]
		get
		{
			return O3h2llqcuy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			O3h2llqcuy = value;
		}
	}

	internal virtual Canvas HA_LEGACY_mainCanvas
	{
		[CompilerGenerated]
		get
		{
			return canvasField_0944;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			canvasField_0944 = value;
		}
	}

	internal virtual StackPanel HA_LEGACY_stpInfo
	{
		[CompilerGenerated]
		get
		{
			return stackPanelField_0945;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			stackPanelField_0945 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblXY
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_0946;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_0946 = value;
		}
	}

	public event Object_SelectedEventHandler Object_Selected
	{
		[CompilerGenerated]
		add
		{
			Object_SelectedEventHandler object_SelectedEventHandler = object_SelectedEventHandlerField_0938;
			Object_SelectedEventHandler object_SelectedEventHandler2;
			do
			{
				object_SelectedEventHandler2 = object_SelectedEventHandler;
				Object_SelectedEventHandler value2 = (Object_SelectedEventHandler)Delegate.Combine(object_SelectedEventHandler2, value);
				object_SelectedEventHandler = Interlocked.CompareExchange(ref object_SelectedEventHandlerField_0938, value2, object_SelectedEventHandler2);
			}
			while ((object)object_SelectedEventHandler != object_SelectedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Object_SelectedEventHandler object_SelectedEventHandler = object_SelectedEventHandlerField_0938;
			Object_SelectedEventHandler object_SelectedEventHandler2;
			do
			{
				object_SelectedEventHandler2 = object_SelectedEventHandler;
				Object_SelectedEventHandler value2 = (Object_SelectedEventHandler)Delegate.Remove(object_SelectedEventHandler2, value);
				object_SelectedEventHandler = Interlocked.CompareExchange(ref object_SelectedEventHandlerField_0938, value2, object_SelectedEventHandler2);
			}
			while ((object)object_SelectedEventHandler != object_SelectedEventHandler2);
		}
	}

	public event Canvas_MouseMid_MoveEventHandler Canvas_MouseMid_Move
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = canvas_MouseMid_MoveEventHandlerField_0939;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2;
			do
			{
				canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
				Canvas_MouseMid_MoveEventHandler value2 = (Canvas_MouseMid_MoveEventHandler)Delegate.Combine(canvas_MouseMid_MoveEventHandler2, value);
				canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref canvas_MouseMid_MoveEventHandlerField_0939, value2, canvas_MouseMid_MoveEventHandler2);
			}
			while ((object)canvas_MouseMid_MoveEventHandler != canvas_MouseMid_MoveEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = canvas_MouseMid_MoveEventHandlerField_0939;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2;
			do
			{
				canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
				Canvas_MouseMid_MoveEventHandler value2 = (Canvas_MouseMid_MoveEventHandler)Delegate.Remove(canvas_MouseMid_MoveEventHandler2, value);
				canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref canvas_MouseMid_MoveEventHandlerField_0939, value2, canvas_MouseMid_MoveEventHandler2);
			}
			while ((object)canvas_MouseMid_MoveEventHandler != canvas_MouseMid_MoveEventHandler2);
		}
	}

	public event Canvas_MouseMid_UpEventHandler Canvas_MouseMid_Up
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = canvas_MouseMid_UpEventHandlerField_0940;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2;
			do
			{
				canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
				Canvas_MouseMid_UpEventHandler value2 = (Canvas_MouseMid_UpEventHandler)Delegate.Combine(canvas_MouseMid_UpEventHandler2, value);
				canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref canvas_MouseMid_UpEventHandlerField_0940, value2, canvas_MouseMid_UpEventHandler2);
			}
			while ((object)canvas_MouseMid_UpEventHandler != canvas_MouseMid_UpEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = canvas_MouseMid_UpEventHandlerField_0940;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2;
			do
			{
				canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
				Canvas_MouseMid_UpEventHandler value2 = (Canvas_MouseMid_UpEventHandler)Delegate.Remove(canvas_MouseMid_UpEventHandler2, value);
				canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref canvas_MouseMid_UpEventHandlerField_0940, value2, canvas_MouseMid_UpEventHandler2);
			}
			while ((object)canvas_MouseMid_UpEventHandler != canvas_MouseMid_UpEventHandler2);
		}
	}

	public event Canvas_MouseLeft_MoveEventHandler Canvas_MouseLeft_Move
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = canvas_MouseLeft_MoveEventHandlerField_0941;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2;
			do
			{
				canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
				Canvas_MouseLeft_MoveEventHandler value2 = (Canvas_MouseLeft_MoveEventHandler)Delegate.Combine(canvas_MouseLeft_MoveEventHandler2, value);
				canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_MoveEventHandlerField_0941, value2, canvas_MouseLeft_MoveEventHandler2);
			}
			while ((object)canvas_MouseLeft_MoveEventHandler != canvas_MouseLeft_MoveEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = canvas_MouseLeft_MoveEventHandlerField_0941;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2;
			do
			{
				canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
				Canvas_MouseLeft_MoveEventHandler value2 = (Canvas_MouseLeft_MoveEventHandler)Delegate.Remove(canvas_MouseLeft_MoveEventHandler2, value);
				canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_MoveEventHandlerField_0941, value2, canvas_MouseLeft_MoveEventHandler2);
			}
			while ((object)canvas_MouseLeft_MoveEventHandler != canvas_MouseLeft_MoveEventHandler2);
		}
	}

	public event Canvas_MouseLeft_UpEventHandler Canvas_MouseLeft_Up
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = canvas_MouseLeft_UpEventHandlerField_0942;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2;
			do
			{
				canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
				Canvas_MouseLeft_UpEventHandler value2 = (Canvas_MouseLeft_UpEventHandler)Delegate.Combine(canvas_MouseLeft_UpEventHandler2, value);
				canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_UpEventHandlerField_0942, value2, canvas_MouseLeft_UpEventHandler2);
			}
			while ((object)canvas_MouseLeft_UpEventHandler != canvas_MouseLeft_UpEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = canvas_MouseLeft_UpEventHandlerField_0942;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2;
			do
			{
				canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
				Canvas_MouseLeft_UpEventHandler value2 = (Canvas_MouseLeft_UpEventHandler)Delegate.Remove(canvas_MouseLeft_UpEventHandler2, value);
				canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_UpEventHandlerField_0942, value2, canvas_MouseLeft_UpEventHandler2);
			}
			while ((object)canvas_MouseLeft_UpEventHandler != canvas_MouseLeft_UpEventHandler2);
		}
	}

	public event Canvas_Draw_CompleteEventHandler Canvas_Draw_Complete
	{
		[CompilerGenerated]
		add
		{
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = canvas_Draw_CompleteEventHandlerField_0943;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2;
			do
			{
				canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
				Canvas_Draw_CompleteEventHandler value2 = (Canvas_Draw_CompleteEventHandler)Delegate.Combine(canvas_Draw_CompleteEventHandler2, value);
				canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref canvas_Draw_CompleteEventHandlerField_0943, value2, canvas_Draw_CompleteEventHandler2);
			}
			while ((object)canvas_Draw_CompleteEventHandler != canvas_Draw_CompleteEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = canvas_Draw_CompleteEventHandlerField_0943;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2;
			do
			{
				canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
				Canvas_Draw_CompleteEventHandler value2 = (Canvas_Draw_CompleteEventHandler)Delegate.Remove(canvas_Draw_CompleteEventHandler2, value);
				canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref canvas_Draw_CompleteEventHandlerField_0943, value2, canvas_Draw_CompleteEventHandler2);
			}
			while ((object)canvas_Draw_CompleteEventHandler != canvas_Draw_CompleteEventHandler2);
		}
	}

	private void generatedMethod_0947()
	{
		backgroundWorkerField_0937 = new BackgroundWorker();
		backgroundWorkerField_0937.DoWork += generatedMethod_0948;
		backgroundWorkerField_0937.RunWorkerCompleted += RenderWorkerCompleted;
	}

	private void generatedMethod_0948(object P_0, DoWorkEventArgs P_1)
	{
		Dispatcher.Invoke(generatedMethod_0949);
	}

	private void RenderWorkerCompleted(object P_0, RunWorkerCompletedEventArgs P_1)
	{
	}

	private void generatedMethod_0949()
	{
		mainCanvas.Children.Clear();
		clsKCS_DrawingObjectDataField_0925.Clear();
		generatedMethod_0951(PpqbhkP1TL);
		generatedMethod_0951(clsKCS_DrawingObjectDataField_0925);
		generatedMethod_0952();
		mainCanvas.Children.Add(rectangleField_0926);
		mainCanvas.Children.Add(lineField_0929);
		mainCanvas.Children.Add(ellipseField_0931);
		mainCanvas.Children.Add(rectangleField_0930);
		mainCanvas.Children.Add(textBlockField_0932);
		mainCanvas.Children.Add(EfvboayGVB);
	}

	public ctrCanvas()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		generatedField_0924 = new clsFunc_GRAPH.cSTR_Graph_2D();
		PpqbhkP1TL = new clsKCS_DrawingObject.clsKCS_DrawingObjectData();
		clsKCS_DrawingObjectDataField_0925 = new clsKCS_DrawingObject.clsKCS_DrawingObjectData();
		int32Field_0927 = 12;
		int32Field_0933 = 6;
		SYS_PickedPoint_Array = new ArrayList();
		SYS_SELECTED_LIST = new ArrayList();
		JWobwPZCLs = new ArrayList();
		bwcbzOJbkO = new ArrayList();
		SYS_SELECTION_TOLERANCE = 10;
		SYS_PREVIEW_LIST = new ArrayList();
		SYS_HIT_RESULT_LIST = new ArrayList();
		InitializeComponent();
		generatedMethod_0947();
		Helper_KCSConfig.File_Load_KCS_Config();
		Draw_Space_Border = 100;
		PointSnap_Delta = 20;
		TempLine_Offset = 40;
		rectangleField_0926 = new Rectangle();
		rectangleField_0926.StrokeThickness = 2.0;
		rectangleField_0926.Stroke = Brushes.Red;
		rectangleField_0926.Width = int32Field_0927;
		rectangleField_0926.Height = int32Field_0927;
		rectangleField_0926.Visibility = Visibility.Hidden;
		rectangleField_0926.VerticalAlignment = VerticalAlignment.Top;
		rectangleField_0926.HorizontalAlignment = HorizontalAlignment.Left;
		lineField_0929 = new Line();
		lineField_0929.X1 = 10.0;
		lineField_0929.Y1 = 10.0;
		lineField_0929.X2 = 100.0;
		lineField_0929.Y2 = 200.0;
		lineField_0929.StrokeThickness = 2.0;
		lineField_0929.Stroke = Brushes.Red;
		lineField_0929.Visibility = Visibility.Hidden;
		rectangleField_0930 = new Rectangle();
		Rectangle xJjbe0V1RO = rectangleField_0930;
		xJjbe0V1RO.Width = 100.0;
		xJjbe0V1RO.Height = 100.0;
		xJjbe0V1RO.StrokeThickness = 2.0;
		xJjbe0V1RO.Stroke = Brushes.Red;
		xJjbe0V1RO.Fill = new SolidColorBrush(Color.FromArgb(32, byte.MaxValue, 0, 0));
		xJjbe0V1RO.Visibility = Visibility.Hidden;
		xJjbe0V1RO = null;
		ellipseField_0931 = new Ellipse();
		Ellipse ellipse = ellipseField_0931;
		ellipse.Width = int32Field_0933;
		ellipse.Height = int32Field_0933;
		ellipse.StrokeThickness = 2.0;
		ellipse.Stroke = Brushes.Red;
		ellipse.Fill = Brushes.DarkRed;
		ellipse.Visibility = Visibility.Hidden;
		ellipse = null;
		textBlockField_0932 = new TextBlock
		{
			FontSize = 12.0,
			FontFamily = new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)),
			HorizontalAlignment = HorizontalAlignment.Left,
			Text = Conversions.ToString(1200),
			Visibility = Visibility.Hidden
		};
		EfvboayGVB = new TextBlock
		{
			FontSize = 12.0,
			FontFamily = new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)),
			HorizontalAlignment = HorizontalAlignment.Left,
			Text = Conversions.ToString(1200),
			RenderTransform = new RotateTransform(-90.0, 0.0, 0.0),
			Visibility = Visibility.Hidden
		};
	}

	public void Clear_Selection()
	{
		SYS_SELECTED_LIST.Clear();
		JWobwPZCLs.Clear();
		bwcbzOJbkO.Clear();
		SYS_PickedPoint_Array.Clear();
		lineField_0929.Visibility = Visibility.Hidden;
		ellipseField_0931.Visibility = Visibility.Hidden;
		rectangleField_0930.Visibility = Visibility.Hidden;
		textBlockField_0932.Visibility = Visibility.Hidden;
		EfvboayGVB.Visibility = Visibility.Hidden;
		Draw_Model();
	}

	public void Set_DrawingObjectData(clsKCS_DrawingObject.clsKCS_DrawingObjectData xDrawingObjectData)
	{
		PpqbhkP1TL = xDrawingObjectData;
	}

	public void Set_BackGound(Brush xbrush)
	{
		mainCanvas.Background = xbrush;
	}

	private void generatedMethod_0950(clsSYS_TYPE.cSTR_DrawingObject P_0, ref decimal P_1, ref decimal P_2, ref decimal P_3, ref decimal P_4, bool P_5 = false)
	{
		switch (P_0.type_id)
		{
		case clsSYS_TYPE.KCS_DrawingObjectType.Line:
		{
			decimal x2 = P_0.x1;
			decimal y2 = P_0.y1;
			decimal x3 = P_0.x2;
			decimal y3 = P_0.y2;
			if (P_5)
			{
				P_1 = x2;
				P_3 = y2;
				P_2 = x2;
				P_4 = y2;
				break;
			}
			P_1 = Math.Min(P_1, x2);
			P_1 = Math.Min(P_1, x3);
			P_2 = Math.Max(P_2, x2);
			P_2 = Math.Max(P_2, x3);
			P_3 = Math.Min(P_3, y2);
			P_3 = Math.Min(P_3, y3);
			P_4 = Math.Max(P_4, y2);
			P_4 = Math.Max(P_4, y3);
			break;
		}
		case clsSYS_TYPE.KCS_DrawingObjectType.Polyline:
		case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
		{
			ArrayList arrayList = GeneratedType_0114.TEERX1vM5l(P_0.coors);
			{
				IEnumerator enumerator = arrayList.GetEnumerator();
				try
				{
					decimal x6;
					decimal y6;
					while (true)
					{
						if (enumerator.MoveNext())
						{
							clsSYS_TYPE.cSTR_Point cSTR_Point = (clsSYS_TYPE.cSTR_Point)enumerator.Current;
							x6 = cSTR_Point.X;
							y6 = cSTR_Point.Y;
							if (P_5)
							{
								break;
							}
							P_1 = Math.Min(P_1, x6);
							P_2 = Math.Max(P_2, x6);
							P_3 = Math.Min(P_3, y6);
							P_4 = Math.Max(P_4, y6);
							continue;
						}
						return;
					}
					P_1 = x6;
					P_3 = y6;
					P_2 = x6;
					P_4 = y6;
					break;
				}
				finally
				{
					IDisposable disposable = enumerator as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
		}
		case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
		{
			decimal x4 = P_0.x1;
			decimal y4 = P_0.y1;
			decimal r = P_0.r;
			if (P_5)
			{
				P_1 = decimal.Subtract(x4, r);
				P_3 = decimal.Subtract(y4, r);
				P_2 = decimal.Add(x4, r);
				P_4 = decimal.Add(y4, r);
			}
			else
			{
				P_1 = Math.Min(P_1, decimal.Subtract(x4, r));
				P_2 = Math.Max(P_2, decimal.Add(x4, r));
				P_3 = Math.Min(P_3, decimal.Subtract(y4, r));
				P_4 = Math.Max(P_4, decimal.Add(y4, r));
			}
			break;
		}
		case clsSYS_TYPE.KCS_DrawingObjectType.Block:
		{
			decimal x5 = P_0.x1;
			decimal y5 = P_0.y1;
			if (!P_5)
			{
				P_1 = Math.Min(P_1, x5);
				P_2 = Math.Max(P_2, x5);
				P_3 = Math.Min(P_3, y5);
				P_4 = Math.Max(P_4, y5);
			}
			else
			{
				P_1 = x5;
				P_3 = y5;
				P_2 = x5;
				P_4 = y5;
			}
			break;
		}
		case clsSYS_TYPE.KCS_DrawingObjectType.Text:
		{
			decimal x = P_0.x1;
			decimal y = P_0.y1;
			if (!P_5)
			{
				P_1 = Math.Min(P_1, x);
				P_2 = Math.Max(P_2, x);
				P_3 = Math.Min(P_3, y);
				P_4 = Math.Max(P_4, y);
			}
			else
			{
				P_1 = x;
				P_3 = y;
				P_2 = x;
				P_4 = y;
			}
			break;
		}
		case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
		case clsSYS_TYPE.KCS_DrawingObjectType.Rectangule:
		case clsSYS_TYPE.KCS_DrawingObjectType.BlockATT:
			break;
		}
	}

	public void Zoom_Extent()
	{
		mainCanvas.UpdateLayout();
		generatedField_0924 = new clsFunc_GRAPH.cSTR_Graph_2D(new decimal(mainCanvas.ActualWidth), new decimal(mainCanvas.ActualHeight));
		if (PpqbhkP1TL.Count() == 0)
		{
			return;
		}
		clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = (clsSYS_TYPE.cSTR_DrawingObject)PpqbhkP1TL.xTable.Select_Row_First("");
		decimal xmin = default;
		decimal xmax = default;
		decimal ymin = default;
		decimal ymax = default;
		generatedMethod_0950(cSTR_DrawingObject, ref xmin, ref xmax, ref ymin, ref ymax, true);
		foreach (clsSYS_TYPE.cSTR_DrawingObject item in PpqbhkP1TL.Select_All())
		{
			generatedMethod_0950(item, ref xmin, ref xmax, ref ymin, ref ymax);
		}
		generatedField_0924.Zoom_Extent_Ex(xmin, xmax, ymin, ymax, Draw_Space_Border);
		Draw_Model();
	}

	public void Draw_Model()
	{
		if (!backgroundWorkerField_0937.IsBusy)
		{
			backgroundWorkerField_0937.RunWorkerAsync();
		}
	}

	private void generatedMethod_0951(clsKCS_DrawingObject.clsKCS_DrawingObjectData P_0)
	{
		if (P_0.Count() == 0)
		{
			return;
		}
		string xQuery = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32776) + Conversions.ToString(20);
		ArrayList arrayList = P_0.Select_Row(xQuery, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32796));
		foreach (clsSYS_TYPE.cSTR_DrawingObject item in arrayList)
		{
			ArrayList arrayList2 = GeneratedType_0114.TEERX1vM5l(item.coors);
			ArrayList arrayList3 = new ArrayList();
			foreach (clsSYS_TYPE.cSTR_Point item2 in arrayList2)
			{
				decimal x = generatedField_0924.Doi_Toa_Do_X(item2.X);
				decimal y = generatedField_0924.Doi_Toa_Do_Y(item2.Y);
				arrayList3.Add(new clsSYS_TYPE.cSTR_Point(x, y));
			}
			clsCanvas_v2.STR_Canvas_Tag xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(item.layer);
			xtag.xdata = item.indentify_data;
			xtag.border_color = mainCanvas.Background;
			xtag.background_color = mainCanvas.Background;
			xtag.is_ForSelectObject = item.is_ForSelectObject;
			clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList3, xtag, item.is_filled);
		}
		xQuery = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32824) + Conversions.ToString(20);
		bool isBold = default;
		foreach (clsSYS_TYPE.cSTR_DrawingObject item3 in P_0.Select_Row(xQuery))
		{
			decimal num = generatedField_0924.Doi_Toa_Do_X(item3.x1);
			decimal num2 = generatedField_0924.Doi_Toa_Do_Y(item3.y1);
			decimal num3 = generatedField_0924.Doi_Toa_Do_X(item3.x2);
			decimal num4 = generatedField_0924.Doi_Toa_Do_Y(item3.y2);
			clsCanvas_v2.STR_Canvas_Tag xtag2 = clsCanvas_v2.Get_CanvasTag_by_Layer(item3.layer);
			xtag2.xdata = item3.indentify_data;
			xtag2.is_ForSelectObject = item3.is_ForSelectObject;
			switch (item3.type_id)
			{
			case clsSYS_TYPE.KCS_DrawingObjectType.Line:
				clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(num3), Convert.ToDouble(num4), xtag2);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.Polyline:
			{
				ArrayList arrayList6 = GeneratedType_0114.TEERX1vM5l(item3.coors);
				ArrayList arrayList7 = new ArrayList();
				foreach (clsSYS_TYPE.cSTR_Point item4 in arrayList6)
				{
					arrayList7.Add(generatedMethod_0959(item4));
				}
				clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList7, item3.is_closed, xtag2);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
			{
				ArrayList arrayList4 = GeneratedType_0114.TEERX1vM5l(item3.coors);
				ArrayList arrayList5 = new ArrayList();
				foreach (clsSYS_TYPE.cSTR_Point item5 in arrayList4)
				{
					arrayList5.Add(generatedMethod_0959(item5));
				}
				clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList5, xtag2, item3.is_filled);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
			{
				decimal value5 = decimal.Multiply(generatedField_0924.Scale, item3.r);
				clsCanvas_v2.Canvas_Add_Circle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value5), xtag2, item3.is_filled);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
			{
				decimal value9 = decimal.Multiply(generatedField_0924.Scale, item3.r);
				clsCanvas_v2.Canvas_Add_ARC(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value9), item3.startAngle, item3.endAngle, xtag2);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Rectangule:
				if (decimal.Compare(num, num3) > 0)
				{
					object Value_ = num;
					object Value_2 = num3;
					Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
					num3 = Conversions.ToDecimal(Value_2);
					num = Conversions.ToDecimal(Value_);
				}
				if (decimal.Compare(num2, num4) > 0)
				{
					object Value_2 = num2;
					object Value_ = num4;
					Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
					num4 = Conversions.ToDecimal(Value_);
					num2 = Conversions.ToDecimal(Value_2);
				}
				clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(num3), Convert.ToDouble(num4), xtag2, item3.is_filled);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.Text:
			{
				string label2 = item3.label;
				decimal value8 = decimal.Multiply(generatedField_0924.Scale, GeneratedType_0115.PIMRuFSqh3(item3.text_height));
				if (item3.text_style == clsSYS_TYPE.ENUM_FontStyle.Bold)
				{
					isBold = true;
				}
				clsCanvas_v2.Canvas_Add_Text(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), label2, Convert.ToDouble(value8), item3.text_alignment, xtag2, isBold, item3.rotation, item3.text_widthfactor);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Dimension:
				Render_Unit_Dimention(item3);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.Stick:
			{
				decimal num5 = decimal.Multiply(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, item3.draw_scale);
				decimal d = num5;
				clsSYS_TYPE.cSTR_Point p = new clsSYS_TYPE.cSTR_Point(decimal.Add(item3.x1, d), item3.y1);
				clsSYS_TYPE.cSTR_Point cSTR_Point4 = Helper_Math.Return_Xoay_Diem(p, item3.Get_P1(), 0.785398163397448m);
				clsSYS_TYPE.cSTR_Point cSTR_Point5 = Helper_Math.Return_Xoay_Diem(p, item3.Get_P1(), 3.92699081698724m);
				clsCanvas_v2.Canvas_Add_Line(mainCanvas, generatedMethod_0959(cSTR_Point4), generatedMethod_0959(cSTR_Point5), xtag2);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Leader:
			{
				ArrayList pArray = GeneratedType_0114.TEERX1vM5l(item3.coors);
				Render_Unit_Leader(pArray, item3.leader_head_type, item3.draw_scale);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.BreakLine:
				Render_Unit_BreakLine(item3);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.Stirrup_Round:
			{
				xtag2 = clsCanvas_v2.SYS_CANVAS_LAYER_Stirrup;
				decimal value7 = decimal.Multiply(generatedField_0924.Scale, new decimal(clsSYS_VAR.SYS_KCS_CONFIG_Bar_BendingRadius));
				clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(num3), Convert.ToDouble(num4), xtag2, isFilled: false, Convert.ToDouble(value7), Convert.ToDouble(value7));
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Node:
			{
				xtag2 = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
				decimal value6 = decimal.Multiply(generatedField_0924.Scale, 10m);
				clsCanvas_v2.Canvas_Add_Circle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value6), xtag2, isFilled: true);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Type1:
				Render_Unit_Rebar_Type1(item3);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.RebarNotes_Type1:
				Render_Unit_RebarNotes_Type1(item3);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.Section_Symbol:
				Render_Unit_Section_Symbol(item3);
				break;
			case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Support:
			{
				xtag2 = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
				decimal value3 = decimal.Subtract(num, 8m);
				decimal value4 = decimal.Add(num, 8m);
				num4 = decimal.Add(num2, 20m);
				string label = item3.label;
				if (Operators.CompareString(label, Conversions.ToString(1), TextCompare: false) == 0)
				{
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value3), Convert.ToDouble(num4), xtag2);
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value4), Convert.ToDouble(num4), xtag2);
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(value3), Convert.ToDouble(num4), Convert.ToDouble(value4), Convert.ToDouble(num4), xtag2);
				}
				else if (Operators.CompareString(label, Conversions.ToString(2), TextCompare: false) == 0)
				{
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(num), Convert.ToDouble(num4), xtag2);
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(value3), Convert.ToDouble(num4), Convert.ToDouble(value4), Convert.ToDouble(num4), xtag2);
				}
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Point:
			{
				decimal value2 = 3m;
				xtag2 = clsCanvas_v2.SYS_CANVAS_LAYER_Border;
				xtag2.is_ForSelectObject = item3.is_ForSelectObject;
				clsCanvas_v2.Canvas_Add_Circle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value2), xtag2, isFilled: true);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.StructureModelSymbol_Joint:
			{
				decimal value = 3m;
				xtag2 = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
				xtag2.is_ForSelectObject = item3.is_ForSelectObject;
				clsCanvas_v2.Canvas_Add_Circle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value), xtag2, isFilled: true);
				break;
			}
			}
		}
	}

	private void generatedMethod_0952()
	{
		foreach (object child in mainCanvas.Children)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(child);
			if (NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null) != null && !Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32856), new object[0], null, null, null), "", TextCompare: false))
			{
				clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(Conversions.ToString(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32856), new object[0], null, null, null)));
				if (!JWobwPZCLs.Contains(sTR_DrawingObject_IndentifyData.object_id) | !bwcbzOJbkO.Contains(sTR_DrawingObject_IndentifyData.object_type))
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(objectValue);
					object obj = NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32870), new object[0], null, null, null);
					clsCanvas_v2.Canvas_ChangeColor(objectValue2, (obj == null) ? default(clsCanvas_v2.STR_Canvas_Tag) : ((clsCanvas_v2.STR_Canvas_Tag)obj));
				}
				else if (!(objectValue.GetType().BaseType != typeof(FrameworkElement)))
				{
					clsCanvas_v2.Canvas_ChangeColor(RuntimeHelpers.GetObjectValue(objectValue), clsCanvas_v2.SYS_CANVAS_LAYER_SelectedObject);
				}
				else
				{
					clsCanvas_v2.Canvas_ChangeColor(RuntimeHelpers.GetObjectValue(objectValue), clsCanvas_v2.SYS_CANVAS_LAYER_SelectedObject);
				}
			}
		}
	}

	private void RJPbPvcomH(clsSYS_TYPE.cSTR_Point P_0)
	{
		checked
		{
			int num = (int)Math.Round(Convert.ToDouble(P_0.X) - (double)int32Field_0927 / 2.0);
			int num2 = (int)Math.Round(Convert.ToDouble(P_0.Y) - (double)int32Field_0927 / 2.0);
			Canvas.SetLeft(rectangleField_0926, num);
			Canvas.SetTop(rectangleField_0926, num2);
			rectangleField_0926.Visibility = Visibility.Visible;
		}
	}

	private void generatedMethod_0953(clsSYS_TYPE.cSTR_Point P_0)
	{
		clsSYS_TYPE.cSTR_Point cSTR_Point = (clsSYS_TYPE.cSTR_Point)SYS_PickedPoint_Array[0];
		decimal x = cSTR_Point.X;
		decimal y = cSTR_Point.Y;
		decimal x2 = P_0.X;
		decimal y2 = P_0.Y;
		if (TempLine_Offset > 0)
		{
			clsSYS_TYPE.cSTR_Point p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, P_0, new decimal(TempLine_Offset));
			clsSYS_TYPE.cSTR_Point p_source2 = Helper_Math.Return_Point_In_Line(P_0, cSTR_Point, new decimal(TempLine_Offset));
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Point, P_0, p_source, new decimal(TempLine_Offset));
			clsSYS_TYPE.cSTR_Point cSTR_Point3 = Helper_Math.Return_Offset_Point(cSTR_Point, P_0, p_source2, new decimal(TempLine_Offset));
			x = cSTR_Point2.X;
			y = cSTR_Point2.Y;
			x2 = cSTR_Point3.X;
			y2 = cSTR_Point3.Y;
		}
		lineField_0929.X1 = Convert.ToDouble(generatedField_0924.Doi_Toa_Do_X(x));
		lineField_0929.Y1 = Convert.ToDouble(generatedField_0924.Doi_Toa_Do_Y(y));
		lineField_0929.X2 = Convert.ToDouble(generatedField_0924.Doi_Toa_Do_X(x2));
		lineField_0929.Y2 = Convert.ToDouble(generatedField_0924.Doi_Toa_Do_Y(y2));
		lineField_0929.Visibility = Visibility.Visible;
	}

	private void generatedMethod_0954(clsSYS_TYPE.cSTR_Point P_0, clsSYS_TYPE.cSTR_Point P_1, bool P_2 = false)
	{
		clsSYS_TYPE.cSTR_Point cSTR_Point = generatedMethod_0959(P_0);
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = generatedMethod_0959(P_1);
		int num = Convert.ToInt32(Math.Min(cSTR_Point.X, cSTR_Point2.X));
		int num2 = Convert.ToInt32(Math.Min(cSTR_Point.Y, cSTR_Point2.Y));
		rectangleField_0930.Width = Convert.ToDouble(Math.Abs(decimal.Subtract(cSTR_Point.X, cSTR_Point2.X)));
		rectangleField_0930.Height = Convert.ToDouble(Math.Abs(decimal.Subtract(cSTR_Point.Y, cSTR_Point2.Y)));
		Canvas.SetLeft(rectangleField_0930, num);
		Canvas.SetTop(rectangleField_0930, num2);
		rectangleField_0930.Visibility = Visibility.Visible;
		if (P_2)
		{
			textBlockField_0932.Text = Conversions.ToString(rectangleField_0930.Width / Convert.ToDouble(generatedField_0924.Scale));
			clsSYS_TYPE.cSTR_Point cSTR_Point3 = clsCanvas_v2.Canvas_Get_TextSize(textBlockField_0932);
			num = Convert.ToInt32(decimal.Subtract(decimal.Add(decimal.Divide(cSTR_Point.X, 2m), decimal.Divide(cSTR_Point2.X, 2m)), decimal.Divide(cSTR_Point3.X, 2m)));
			num2 = Convert.ToInt32(Math.Min(cSTR_Point.Y, cSTR_Point2.Y));
			Canvas.SetLeft(textBlockField_0932, num);
			Canvas.SetTop(textBlockField_0932, num2);
			textBlockField_0932.Visibility = Visibility.Visible;
			EfvboayGVB.Text = Conversions.ToString(rectangleField_0930.Height / Convert.ToDouble(generatedField_0924.Scale));
			cSTR_Point3 = clsCanvas_v2.Canvas_Get_TextSize(EfvboayGVB);
			num = Convert.ToInt32(decimal.Subtract(Math.Max(cSTR_Point.X, cSTR_Point2.X), 15m));
			num2 = Convert.ToInt32(decimal.Add(decimal.Add(decimal.Divide(cSTR_Point.Y, 2m), decimal.Divide(cSTR_Point2.Y, 2m)), decimal.Divide(cSTR_Point3.X, 2m)));
			Canvas.SetLeft(EfvboayGVB, num);
			Canvas.SetTop(EfvboayGVB, num2);
			EfvboayGVB.Visibility = Visibility.Visible;
		}
	}

	private void XGMbmEjcKQ(Point P_0, Point P_1)
	{
		checked
		{
			int num = (int)Math.Round(Math.Min(P_0.X, P_1.X));
			int num2 = (int)Math.Round(Math.Min(P_0.Y, P_1.Y));
			rectangleField_0930.Width = Math.Abs(P_0.X - P_1.X);
			rectangleField_0930.Height = Math.Abs(P_0.Y - P_1.Y);
			Canvas.SetLeft(rectangleField_0930, num);
			Canvas.SetTop(rectangleField_0930, num2);
			rectangleField_0930.Visibility = Visibility.Visible;
		}
	}

	private void generatedMethod_0955(clsSYS_TYPE.cSTR_Point P_0)
	{
		checked
		{
			int num = (int)Math.Round(Convert.ToDouble(generatedField_0924.Doi_Toa_Do_X(decimal.Add(P_0.X, new decimal(DrawPoint_Dx)))) - (double)int32Field_0933 / 2.0);
			int num2 = (int)Math.Round(Convert.ToDouble(generatedField_0924.Doi_Toa_Do_Y(decimal.Add(P_0.Y, new decimal(DrawPoint_Dy)))) - (double)int32Field_0933 / 2.0);
			Canvas.SetLeft(ellipseField_0931, num);
			Canvas.SetTop(ellipseField_0931, num2);
			ellipseField_0931.Visibility = Visibility.Visible;
		}
	}

	private void SelectionPointHook(clsSYS_TYPE.cSTR_Point P_0)
	{
	}

	private void generatedMethod_0957(clsSYS_TYPE.cSTR_Point P_0)
	{
		lblXY.Text = string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32880), Math.Round(P_0.X, 1), Math.Round(P_0.Y, 1));
	}

	private void Canvas_LayoutUpdated(object P_0, EventArgs P_1)
	{
	}

	private void ejobBVQQFD(object P_0, MouseButtonEventArgs P_1)
	{
		PDSbJNlkIX = P_1.GetPosition(mainCanvas);
		switch (P_1.ChangedButton)
		{
		case MouseButton.Left:
			if (int32Field_0928 <= 0)
			{
				clsSYS_TYPE.cSTR_Point value = generatedMethod_0960(PDSbJNlkIX);
				if (Snap_Size > 0)
				{
					value = generatedMethod_0961(PDSbJNlkIX);
				}
				SYS_PickedPoint_Array.Add(value);
			}
			else
			{
				clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = (clsSYS_TYPE.cSTR_DrawingObject)PpqbhkP1TL.Select_by_ID(int32Field_0928);
				SYS_PickedPoint_Array.Add(cSTR_DrawingObject.Get_P1());
			}
			switch (Mouse_Event)
			{
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Rec:
				if (SYS_PickedPoint_Array.Count >= 2)
				{
					canvas_Draw_CompleteEventHandlerField_0943?.Invoke(Mouse_Event, SYS_PickedPoint_Array);
					SYS_PickedPoint_Array.Clear();
					lineField_0929.Visibility = Visibility.Hidden;
					rectangleField_0930.Visibility = Visibility.Hidden;
					textBlockField_0932.Visibility = Visibility.Hidden;
					EfvboayGVB.Visibility = Visibility.Hidden;
				}
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
				canvas_Draw_CompleteEventHandlerField_0943?.Invoke(Mouse_Event, SYS_PickedPoint_Array);
				SYS_PickedPoint_Array.Clear();
				break;
			}
			break;
		case MouseButton.Middle:
			if (P_1.ClickCount != 2)
			{
				pointField_0934.X = Convert.ToDouble(generatedField_0924.Bx);
				pointField_0934.Y = Convert.ToDouble(generatedField_0924.By);
				break;
			}
			mainCanvas.UpdateLayout();
			generatedField_0924.Pic_Height = new decimal(mainCanvas.ActualHeight);
			generatedField_0924.Pic_Width = new decimal(mainCanvas.ActualWidth);
			Zoom_Extent();
			break;
		case MouseButton.Right:
			SYS_PickedPoint_Array.Clear();
			lineField_0929.Visibility = Visibility.Hidden;
			rectangleField_0930.Visibility = Visibility.Hidden;
			break;
		}
	}

	private void jwjbkQcWSc(object P_0, MouseEventArgs P_1)
	{
		pointField_0936 = P_1.GetPosition(mainCanvas);
		if (P_1.MiddleButton != MouseButtonState.Pressed)
		{
			if (P_1.LeftButton != MouseButtonState.Pressed)
			{
				switch (Mouse_Event)
				{
				case clsSYS_TYPE.ENUM_MouseEvent.Select:
					Selection_Preview(pointField_0936, pointField_0936);
					if (SYS_PREVIEW_LIST.Count <= 0)
					{
						if (generatedField_0935 != null)
						{
							generatedField_0935 = null;
							Draw_Model();
						}
					}
					else if ((generatedField_0935 == null) | (generatedField_0935 != SYS_PREVIEW_LIST[0]))
					{
						generatedField_0935 = RuntimeHelpers.GetObjectValue(SYS_PREVIEW_LIST[0]);
					}
					break;
				case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
				{
					int32Field_0928 = xcKbxsvMve(pointField_0936);
					clsSYS_TYPE.cSTR_Point cSTR_Point2;
					if (int32Field_0928 > 0)
					{
						clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = (clsSYS_TYPE.cSTR_DrawingObject)PpqbhkP1TL.Select_by_ID(int32Field_0928);
						cSTR_Point2 = cSTR_DrawingObject2.Get_P1();
						RJPbPvcomH(generatedMethod_0959(cSTR_Point2));
					}
					else
					{
						rectangleField_0926.Visibility = Visibility.Hidden;
						cSTR_Point2 = generatedMethod_0960(pointField_0936);
					}
					generatedMethod_0955(cSTR_Point2);
					break;
				}
				case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
				case clsSYS_TYPE.ENUM_MouseEvent.Draw_Rec:
				{
					int32Field_0928 = xcKbxsvMve(pointField_0936);
					clsSYS_TYPE.cSTR_Point cSTR_Point;
					if (int32Field_0928 > 0)
					{
						clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = (clsSYS_TYPE.cSTR_DrawingObject)PpqbhkP1TL.Select_by_ID(int32Field_0928);
						cSTR_Point = cSTR_DrawingObject.Get_P1();
						RJPbPvcomH(generatedMethod_0959(cSTR_Point));
						ellipseField_0931.Visibility = Visibility.Hidden;
						generatedMethod_0957(cSTR_Point);
					}
					else if (Snap_Size <= 0)
					{
						rectangleField_0926.Visibility = Visibility.Hidden;
						cSTR_Point = generatedMethod_0960(pointField_0936);
						generatedMethod_0957(cSTR_Point);
					}
					else
					{
						rectangleField_0926.Visibility = Visibility.Hidden;
						cSTR_Point = generatedMethod_0961(pointField_0936);
						generatedMethod_0955(cSTR_Point);
						generatedMethod_0957(cSTR_Point);
					}
					if (SYS_PickedPoint_Array.Count == 1)
					{
						if (Mouse_Event == clsSYS_TYPE.ENUM_MouseEvent.Draw_Line)
						{
							generatedMethod_0953(cSTR_Point);
						}
						else
						{
							generatedMethod_0954((clsSYS_TYPE.cSTR_Point)SYS_PickedPoint_Array[0], cSTR_Point, true);
						}
					}
					break;
				}
				case clsSYS_TYPE.ENUM_MouseEvent.Pick:
				case clsSYS_TYPE.ENUM_MouseEvent.Drag:
					break;
				}
			}
			else
			{
				switch (Mouse_Event)
				{
				case clsSYS_TYPE.ENUM_MouseEvent.Drag:
					canvas_MouseLeft_MoveEventHandlerField_0941?.Invoke(PDSbJNlkIX, pointField_0936, generatedField_0924.Scale);
					break;
				case clsSYS_TYPE.ENUM_MouseEvent.Select:
					XGMbmEjcKQ(PDSbJNlkIX, pointField_0936);
					Selection_Preview(PDSbJNlkIX, pointField_0936);
					break;
				}
			}
		}
		else
		{
			generatedField_0924.Move(pointField_0934, pointField_0936, PDSbJNlkIX);
			Draw_Model();
		}
	}

	private void rllbQHCtxj(object P_0, MouseButtonEventArgs P_1)
	{
		P68br94HBB = P_1.GetPosition(mainCanvas);
		if (P_1.ChangedButton == MouseButton.Left)
		{
			switch (Mouse_Event)
			{
			case clsSYS_TYPE.ENUM_MouseEvent.Select:
				Selection_Pick(PDSbJNlkIX, P68br94HBB);
				generatedMethod_0952();
				rectangleField_0930.Visibility = Visibility.Hidden;
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Drag:
				canvas_MouseLeft_UpEventHandlerField_0942?.Invoke(PDSbJNlkIX, P68br94HBB, generatedField_0924.Scale);
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Pick:
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
				break;
			}
		}
	}

	private void PQabpmoOKC(object P_0, MouseWheelEventArgs P_1)
	{
		if (isCanZoom)
		{
			if (P_1.Delta <= 0)
			{
				generatedField_0924.Zoom_Out(pointField_0936);
			}
			else
			{
				generatedField_0924.Zoom_In(pointField_0936);
			}
			Draw_Model();
		}
	}

	private void Canvas_SizeChanged(object P_0, SizeChangedEventArgs P_1)
	{
	}

	public void Selection_Preview(Point P1, Point P2)
	{
		if (SYS_PREVIEW_LIST.Count > 0)
		{
			generatedField_0935 = RuntimeHelpers.GetObjectValue(SYS_PREVIEW_LIST[0]);
		}
		SYS_PREVIEW_LIST.Clear();
		SYS_HIT_RESULT_LIST.Clear();
		RectangleGeometry geometry;
		bool flag = default;
		if (!((Math.Abs(P1.X - P2.X) < (double)SYS_SELECTION_TOLERANCE) & (Math.Abs(P1.Y - P2.Y) < (double)SYS_SELECTION_TOLERANCE)))
		{
			geometry = new RectangleGeometry(new Rect(Math.Min(P1.X, P2.X), Math.Min(P1.Y, P2.Y), Math.Abs(P1.X - P2.X), Math.Abs(P1.Y - P2.Y)));
		}
		else
		{
			geometry = new RectangleGeometry(checked(new Rect(P2.X - (double)SYS_SELECTION_TOLERANCE, P2.Y - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
			flag = true;
		}
		GeometryHitTestParameters hitTestParameters = new GeometryHitTestParameters(geometry);
		VisualTreeHelper.HitTest(mainCanvas, null, PointHitTestResultCallback, hitTestParameters);
		if (SYS_HIT_RESULT_LIST.Count == 0)
		{
			return;
		}
		IEnumerator enumerator = SYS_HIT_RESULT_LIST.GetEnumerator();
		try
		{
			clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData;
			while (true)
			{
				if (!enumerator.MoveNext())
				{
					return;
				}
				object objectValue = RuntimeHelpers.GetObjectValue(enumerator.Current);
				if (!(objectValue is Shape { Tag: not null, Tag: var tag }))
				{
					continue;
				}
				clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag = ((tag == null) ? default(clsCanvas_v2.STR_Canvas_Tag) : ((clsCanvas_v2.STR_Canvas_Tag)tag));
				if (Operators.CompareString(sTR_Canvas_Tag.xdata, "", TextCompare: false) != 0 && sTR_Canvas_Tag.is_ForSelectObject)
				{
					sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag.xdata);
					if (!(JWobwPZCLs.Contains(sTR_DrawingObject_IndentifyData.object_id) & bwcbzOJbkO.Contains(sTR_DrawingObject_IndentifyData.object_type)))
					{
						break;
					}
				}
			}
			foreach (object child in mainCanvas.Children)
			{
				object objectValue2 = RuntimeHelpers.GetObjectValue(child);
				if (NewLateBinding.LateGet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null) == null)
				{
					continue;
				}
				object obj = NewLateBinding.LateGet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null);
				clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = ((obj == null) ? default(clsCanvas_v2.STR_Canvas_Tag) : ((clsCanvas_v2.STR_Canvas_Tag)obj));
				if (Operators.CompareString(sTR_Canvas_Tag2.xdata, "", TextCompare: false) != 0)
				{
					clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData2 = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag2.xdata);
					if (((sTR_DrawingObject_IndentifyData.object_id == sTR_DrawingObject_IndentifyData2.object_id) & (sTR_DrawingObject_IndentifyData.object_type == sTR_DrawingObject_IndentifyData2.object_type)) | (isMultiSelect & !flag))
					{
						NewLateBinding.LateSet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32182), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_color }, null, null);
						NewLateBinding.LateSet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32240), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.stroke_dash_array }, null, null);
						NewLateBinding.LateSet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32910), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_thickness }, null, null);
						NewLateBinding.LateSet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32198), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.background_color }, null, null);
						SYS_PREVIEW_LIST.Add(RuntimeHelpers.GetObjectValue(objectValue2));
					}
				}
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
	}

	public void Selection_Pick(Point sPoint, Point ePoint)
	{
		SYS_HIT_RESULT_LIST.Clear();
		RectangleGeometry geometry;
		bool flag = default;
		if ((Math.Abs(sPoint.X - ePoint.X) < (double)SYS_SELECTION_TOLERANCE) & (Math.Abs(sPoint.Y - ePoint.Y) < (double)SYS_SELECTION_TOLERANCE))
		{
			geometry = new RectangleGeometry(checked(new Rect(sPoint.X - (double)SYS_SELECTION_TOLERANCE, sPoint.Y - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
			flag = true;
		}
		else
		{
			geometry = new RectangleGeometry(new Rect(Math.Min(sPoint.X, ePoint.X), Math.Min(sPoint.Y, ePoint.Y), Math.Abs(sPoint.X - ePoint.X), Math.Abs(sPoint.Y - ePoint.Y)));
		}
		GeometryHitTestParameters hitTestParameters = new GeometryHitTestParameters(geometry);
		VisualTreeHelper.HitTest(mainCanvas, null, PointHitTestResultCallback, hitTestParameters);
		if (SYS_HIT_RESULT_LIST.Count == 0)
		{
			return;
		}
		foreach (object item in SYS_HIT_RESULT_LIST)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			if (!(objectValue is Shape { Tag: not null, Tag: var tag }))
			{
				continue;
			}
			clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag = ((tag == null) ? default(clsCanvas_v2.STR_Canvas_Tag) : ((clsCanvas_v2.STR_Canvas_Tag)tag));
			if (Operators.CompareString(sTR_Canvas_Tag.xdata, "", TextCompare: false) == 0 || !sTR_Canvas_Tag.is_ForSelectObject)
			{
				continue;
			}
			if (!SYS_SELECTED_LIST.Contains(sTR_Canvas_Tag.xdata))
			{
				if (!isMultiSelect)
				{
					SYS_SELECTED_LIST.Clear();
				}
				SYS_SELECTED_LIST.Add(sTR_Canvas_Tag.xdata);
				JWobwPZCLs = generatedMethod_0962();
				bwcbzOJbkO = AM5b3ryuqc();
				if (!isMultiSelect)
				{
					object_SelectedEventHandlerField_0938?.Invoke(SYS_SELECTED_LIST);
				}
			}
			else if (flag)
			{
				SYS_SELECTED_LIST.Remove(sTR_Canvas_Tag.xdata);
				JWobwPZCLs = generatedMethod_0962();
				bwcbzOJbkO = AM5b3ryuqc();
				object_SelectedEventHandlerField_0938?.Invoke(SYS_SELECTED_LIST);
			}
			if (flag)
			{
				break;
			}
		}
		if (SYS_SELECTED_LIST.Count > 0)
		{
			object_SelectedEventHandlerField_0938?.Invoke(SYS_SELECTED_LIST);
		}
	}

	public HitTestResultBehavior PointHitTestResultCallback(HitTestResult result)
	{
		if (VisualTreeHelper.GetParent(result.VisualHit) == mainCanvas)
		{
			object visualHit = result.VisualHit;
			if (NewLateBinding.LateGet(visualHit, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32870), new object[0], null, null, null) != null)
			{
				object obj = NewLateBinding.LateGet(visualHit, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32870), new object[0], null, null, null);
				if (Operators.CompareString(((obj == null) ? default(clsCanvas_v2.STR_Canvas_Tag) : ((clsCanvas_v2.STR_Canvas_Tag)obj)).xdata, "", TextCompare: false) != 0)
				{
					SYS_HIT_RESULT_LIST.Add(result.VisualHit);
					return HitTestResultBehavior.Continue;
				}
			}
		}
		return HitTestResultBehavior.Continue;
	}

	private clsSYS_TYPE.cSTR_Point generatedMethod_0959(clsSYS_TYPE.cSTR_Point P_0)
	{
		return new clsSYS_TYPE.cSTR_Point(generatedField_0924.Doi_Toa_Do_X(P_0.X), generatedField_0924.Doi_Toa_Do_Y(P_0.Y));
	}

	private clsSYS_TYPE.cSTR_Point generatedMethod_0960(Point P_0)
	{
		return new clsSYS_TYPE.cSTR_Point(generatedField_0924.Doi_Toa_Do_X_Nguoc(new decimal(P_0.X)), generatedField_0924.Doi_Toa_Do_Y_Nguoc(new decimal(P_0.Y)));
	}

	private int xcKbxsvMve(Point P_0)
	{
		clsSYS_TYPE.cSTR_Point cSTR_Point = generatedMethod_0960(P_0);
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32776) + Conversions.ToString(27);
		text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32944) + Conversions.ToString(decimal.Subtract(cSTR_Point.X, decimal.Divide(new decimal(PointSnap_Delta), generatedField_0924.Scale)));
		text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32964) + Conversions.ToString(decimal.Add(cSTR_Point.X, decimal.Divide(new decimal(PointSnap_Delta), generatedField_0924.Scale)));
		text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32984) + Conversions.ToString(decimal.Subtract(cSTR_Point.Y, decimal.Divide(new decimal(PointSnap_Delta), generatedField_0924.Scale)));
		text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(33004) + Conversions.ToString(decimal.Add(cSTR_Point.Y, decimal.Divide(new decimal(PointSnap_Delta), generatedField_0924.Scale)));
		return ((clsSYS_TYPE.cSTR_DrawingObject)PpqbhkP1TL.Select_Row_First(text))?.id ?? 0;
	}

	private clsSYS_TYPE.cSTR_Point generatedMethod_0961(Point P_0)
	{
		clsSYS_TYPE.cSTR_Point cSTR_Point = generatedMethod_0960(P_0);
		decimal x = new decimal(GeneratedType_0117.eVDLf4lZbf(cSTR_Point.X, Snap_Size, false));
		decimal y = new decimal(GeneratedType_0117.eVDLf4lZbf(cSTR_Point.Y, Snap_Size, false));
		return new clsSYS_TYPE.cSTR_Point(x, y);
	}

	private ArrayList generatedMethod_0962()
	{
		ArrayList arrayList = new ArrayList();
		foreach (object item in SYS_SELECTED_LIST)
		{
			string xText = Conversions.ToString(item);
			int object_id = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(xText).object_id;
			if (!arrayList.Contains(object_id))
			{
				arrayList.Add(object_id);
			}
		}
		return arrayList;
	}

	private ArrayList AM5b3ryuqc()
	{
		ArrayList arrayList = new ArrayList();
		foreach (object item in SYS_SELECTED_LIST)
		{
			string xText = Conversions.ToString(item);
			int object_type = (int)new clsSYS_TYPE.STR_DrawingObject_IndentifyData(xText).object_type;
			if (!arrayList.Contains(object_type))
			{
				arrayList.Add(object_type);
			}
		}
		return arrayList;
	}

	public void Render_Unit_BreakLine(clsSYS_TYPE.cSTR_DrawingObject xobject)
	{
		decimal x = xobject.x1;
		decimal y = xobject.y1;
		decimal x2 = xobject.x2;
		decimal y2 = xobject.y2;
		int num = Convert.ToInt32(xobject.draw_scale);
		clsSYS_TYPE.cSTR_Point cSTR_Point = new clsSYS_TYPE.cSTR_Point(x, y);
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = new clsSYS_TYPE.cSTR_Point(x2, y2);
		clsSYS_TYPE.cSTR_Line cSTR_Line = new clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point2);
		clsSYS_TYPE.cSTR_Point midPoint = cSTR_Line.Get_MidPoint();
		checked
		{
			clsSYS_TYPE.cSTR_Point cSTR_Point3 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point2, new decimal(-num));
			clsSYS_TYPE.cSTR_Point cSTR_Point4 = Helper_Math.Return_Point_In_Line(cSTR_Point2, cSTR_Point, new decimal(-num));
			clsSYS_TYPE.cSTR_Point cSTR_Point5 = Helper_Math.Return_Point_In_Line(midPoint, cSTR_Point, new decimal(num));
			clsSYS_TYPE.cSTR_Point cSTR_Point6 = Helper_Math.Return_Point_In_Line(midPoint, cSTR_Point2, new decimal(num));
			clsSYS_TYPE.cSTR_Point cSTR_Point7 = Helper_Math.Return_Offset_Point(cSTR_Line, cSTR_Point5, new decimal(num));
			clsSYS_TYPE.cSTR_Point cSTR_Point8 = Helper_Math.Return_Offset_Point(cSTR_Line, cSTR_Point6, new decimal(-num));
			clsCanvas_v2.STR_Canvas_Tag xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
			ArrayList arrayList = new ArrayList();
			arrayList.Add(generatedMethod_0959(cSTR_Point3));
			arrayList.Add(generatedMethod_0959(cSTR_Point5));
			arrayList.Add(generatedMethod_0959(cSTR_Point7));
			arrayList.Add(generatedMethod_0959(cSTR_Point8));
			arrayList.Add(generatedMethod_0959(cSTR_Point6));
			arrayList.Add(generatedMethod_0959(cSTR_Point4));
			clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList, isClosed: false, xtag);
		}
	}

	public void Render_Unit_Dimention(clsSYS_TYPE.cSTR_DrawingObject xobject)
	{
		decimal x = xobject.x1;
		decimal y = xobject.y1;
		decimal x2 = xobject.x2;
		decimal y2 = xobject.y2;
		clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
		decimal dim_foot = xobject.dim_foot;
		decimal d = new decimal((int)xobject.dim_sidevalue);
		decimal num = decimal.Multiply(clsSYS_VAR.SYS_KCS_CONFIG_DIM_Ext, xobject.draw_scale);
		decimal delta = decimal.Multiply(clsSYS_VAR.SYS_KCS_CONFIG_Text_Space, xobject.draw_scale);
		decimal text_height = decimal.Multiply(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT, xobject.draw_scale);
		clsSYS_TYPE.cSTR_Point p = new clsSYS_TYPE.cSTR_Point(x, y);
		clsSYS_TYPE.cSTR_Point cSTR_Point = new clsSYS_TYPE.cSTR_Point(x2, y2);
		clsSYS_TYPE.cSTR_Line cSTR_Line = Helper_Math.Return_Offset_Line(p, cSTR_Point, decimal.Multiply(dim_foot, d));
		clsKCS_DrawingObjectDataField_0925.Add_Line(cSTR_Line, xobject.layer);
		clsSYS_TYPE.cSTR_Point p2 = Helper_Math.Return_Point_In_Line(p, cSTR_Line.Get_P1(), decimal.Add(dim_foot, num));
		clsSYS_TYPE.cSTR_Point p3 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Line.Get_P2(), decimal.Add(dim_foot, num));
		clsKCS_DrawingObjectDataField_0925.Add_Line(p, p2, xobject.layer);
		clsKCS_DrawingObjectDataField_0925.Add_Line(cSTR_Point, p3, xobject.layer);
		decimal d2 = num;
		clsSYS_TYPE.cSTR_Point p4 = new clsSYS_TYPE.cSTR_Point(decimal.Add(cSTR_Line.X1, d2), cSTR_Line.Y1);
		clsSYS_TYPE.cSTR_Point p5 = Helper_Math.Return_Xoay_Diem(p4, cSTR_Line.Get_P1(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + Math.PI / 4.0));
		clsSYS_TYPE.cSTR_Point p6 = Helper_Math.Return_Xoay_Diem(p4, cSTR_Line.Get_P1(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + 3.9269908169872414));
		clsKCS_DrawingObjectDataField_0925.Add_Line(p5, p6, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
		clsSYS_TYPE.cSTR_Point p7 = new clsSYS_TYPE.cSTR_Point(decimal.Add(cSTR_Line.X2, d2), cSTR_Line.Y2);
		clsSYS_TYPE.cSTR_Point p8 = Helper_Math.Return_Xoay_Diem(p7, cSTR_Line.Get_P2(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + Math.PI / 4.0));
		clsSYS_TYPE.cSTR_Point p9 = Helper_Math.Return_Xoay_Diem(p7, cSTR_Line.Get_P2(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + 3.9269908169872414));
		clsKCS_DrawingObjectDataField_0925.Add_Line(p8, p9, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
		int num2 = Convert.ToInt32(Helper_Math.Return_Khoang_Cach(xobject.x1, xobject.y1, xobject.x2, xobject.y2));
		if (Operators.CompareString(xobject.label, "", TextCompare: false) != 0)
		{
			num2 = Conversions.ToInteger(xobject.label);
		}
		clsSYS_TYPE.cSTR_Point midPoint = cSTR_Line.Get_MidPoint();
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line.Get_Anfa(), midPoint, delta);
		clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, Conversions.ToString(num2), text_height, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
	}

	public void Render_Unit_Rebar_Type1(clsSYS_TYPE.cSTR_DrawingObject xobject)
	{
		ArrayList arrayList = GeneratedType_0114.TEERX1vM5l(xobject.coors);
		if (arrayList.Count < 2)
		{
			return;
		}
		ArrayList arrayList2 = new ArrayList();
		arrayList2.Add(generatedMethod_0959((clsSYS_TYPE.cSTR_Point)arrayList[0]));
		checked
		{
			if (arrayList.Count != 2)
			{
				int num = arrayList.Count - 2;
				for (int i = 1; i <= num; i++)
				{
					clsSYS_TYPE.cSTR_Point p = (clsSYS_TYPE.cSTR_Point)arrayList[i - 1];
					clsSYS_TYPE.cSTR_Point p2 = (clsSYS_TYPE.cSTR_Point)arrayList[i];
					clsSYS_TYPE.cSTR_Point p3 = (clsSYS_TYPE.cSTR_Point)arrayList[i + 1];
					clsSYS_TYPE.cSTR_Point cSTR_Point = Helper_Math.Return_Point_In_Line(p2, p, 15m);
					clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Point_In_Line(p2, p3, 15m);
					arrayList2.Add(generatedMethod_0959(cSTR_Point));
					arrayList2.Add(generatedMethod_0959(cSTR_Point2));
				}
				arrayList2.Add(generatedMethod_0959((clsSYS_TYPE.cSTR_Point)arrayList[arrayList.Count - 1]));
			}
			else
			{
				arrayList2.Add(generatedMethod_0959((clsSYS_TYPE.cSTR_Point)arrayList[1]));
			}
			clsCanvas_v2.STR_Canvas_Tag xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(xobject.layer);
			clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList2, isClosed: false, xtag);
		}
	}

	public void Render_Unit_RebarNotes_Type1(clsSYS_TYPE.cSTR_DrawingObject xobject)
	{
		int num = Convert.ToInt32(xobject.draw_scale);
		clsSYS_TYPE.STR_BAR_INFO sTR_BAR_INFO = new clsSYS_TYPE.STR_BAR_INFO(xobject.label);
		ArrayList arrayList = GeneratedType_0114.TEERX1vM5l(xobject.coors);
		clsSYS_TYPE.cSTR_Point cSTR_Point = (clsSYS_TYPE.cSTR_Point)arrayList[0];
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = (clsSYS_TYPE.cSTR_Point)arrayList[1];
		clsSYS_TYPE.cSTR_Line cSTR_Line = new clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point2);
		decimal num2 = Helper_KCSConfig.Get_TextSpace(num);
		clsSYS_TYPE.KCS_TextAlignment text_alignment = clsSYS_TYPE.KCS_TextAlignment.BottomLeft;
		if (decimal.Compare(cSTR_Point.X, cSTR_Point2.X) > 0)
		{
			num2 = decimal.Negate(num2);
			text_alignment = clsSYS_TYPE.KCS_TextAlignment.BottomRight;
		}
		clsSYS_TYPE.cSTR_Point p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point2, Math.Abs(num2));
		clsSYS_TYPE.cSTR_Point cSTR_Point3 = Helper_Math.Return_Offset_Point(cSTR_Line, p_source, num2);
		decimal num3 = Helper_KCSConfig.Get_TextHeight(num);
		clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point3.X, cSTR_Point3.Y, sTR_BAR_INFO.Get_to_ShowText(), num3, cSTR_Line.Get_Anfa(), text_alignment);
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point2, decimal.Negate(num3));
		clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point4.X, cSTR_Point4.Y, sTR_BAR_INFO.SH, num3, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.MiddleCenter);
		clsKCS_DrawingObjectDataField_0925.Add_Circle(cSTR_Point4.X, cSTR_Point4.Y, num3, clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_CIRCLE);
		Render_Unit_Leader(arrayList, xobject.leader_head_type, new decimal(num));
	}

	public void Render_Unit_Leader(ArrayList pArray, clsSYS_TYPE.KCS_LeaderHeadType LeaderHeadType, decimal draw_scale)
	{
		_ = (clsSYS_TYPE.cSTR_Point)pArray[0];
		_ = (clsSYS_TYPE.cSTR_Point)pArray[1];
		checked
		{
			clsSYS_TYPE.cSTR_Point p = (clsSYS_TYPE.cSTR_Point)pArray[pArray.Count - 2];
			clsSYS_TYPE.cSTR_Point cSTR_Point = (clsSYS_TYPE.cSTR_Point)pArray[pArray.Count - 1];
			clsKCS_DrawingObjectDataField_0925.Add_Polyline(pArray, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
			switch (LeaderHeadType)
			{
			case clsSYS_TYPE.KCS_LeaderHeadType.Arrow:
			{
				decimal num = new decimal(Helper_KCSConfig.Get_DimExt(Convert.ToInt32(draw_scale)));
				clsSYS_TYPE.cSTR_Point p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, p, num);
				clsSYS_TYPE.cSTR_Point p2 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point, p), p_source, decimal.Divide(num, 3m));
				clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point, p), p_source, decimal.Divide(decimal.Negate(num), 3m));
				clsKCS_DrawingObjectDataField_0925.Add_Line(p2, cSTR_Point, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
				clsKCS_DrawingObjectDataField_0925.Add_Line(cSTR_Point2, cSTR_Point, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
				clsKCS_DrawingObjectDataField_0925.Add_Line(p2, cSTR_Point2, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
				break;
			}
			case clsSYS_TYPE.KCS_LeaderHeadType.Stick:
				clsKCS_DrawingObjectDataField_0925.Add_Stick(cSTR_Point.X, cSTR_Point.Y, Convert.ToInt32(draw_scale));
				break;
			}
		}
	}

	public void Render_Unit_Section_Symbol(clsSYS_TYPE.cSTR_DrawingObject xobject)
	{
		int num = Convert.ToInt32(xobject.draw_scale);
		checked
		{
			int num2 = clsSYS_VAR.SYS_KCS_CONFIG_SectionSymbol_Lenght * num;
			decimal delta = Helper_KCSConfig.Get_TextSpace(num);
			decimal text_height = decimal.Multiply(clsSYS_VAR.SYS_KCS_CONFIG_TEXT_HEIGHT_MID, new decimal(num));
			string label = xobject.label;
			clsSYS_TYPE.cSTR_Point p = xobject.Get_P1();
			clsSYS_TYPE.cSTR_Point p2 = xobject.Get_P2();
			clsSYS_TYPE.cSTR_Point p3 = Helper_Math.Return_Point_In_Line(p, p2, new decimal(-num2));
			clsSYS_TYPE.cSTR_Point p_source = Helper_Math.Return_Point_In_Line(p, p2, new decimal((double)(-num2) / 2.0));
			clsSYS_TYPE.cSTR_Point p4 = Helper_Math.Return_Point_In_Line(p2, p, new decimal(-num2));
			clsSYS_TYPE.cSTR_Point p_source2 = Helper_Math.Return_Point_In_Line(p2, p, new decimal((double)(-num2) / 2.0));
			clsSYS_TYPE.cSTR_Line cSTR_Line = new clsSYS_TYPE.cSTR_Line(p, p2);
			clsSYS_TYPE.cSTR_Point cSTR_Point = Helper_Math.Return_Offset_Point(cSTR_Line, p_source, delta);
			clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line, p_source2, delta);
			clsKCS_DrawingObjectDataField_0925.Add_Line(p3, p, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
			clsKCS_DrawingObjectDataField_0925.Add_Line(p4, p2, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
			decimal anfa = cSTR_Line.Get_Anfa();
			if (!(Convert.ToDouble(anfa) < Math.PI / 4.0))
			{
				clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, new decimal(Convert.ToDouble(anfa) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
				clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, new decimal(Convert.ToDouble(anfa) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
			}
			else
			{
				clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, anfa, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
				clsKCS_DrawingObjectDataField_0925.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, anfa, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
			}
		}
	}

	static ctrCanvas()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool dfS8uN6wlfjng9OoU7mf()
	{
		return XxXkgK6w4vuCWN1RExls == null;
	}

	internal static ctrCanvas JEyqvL6wyaIYHPvrWxil()
	{
		return XxXkgK6w4vuCWN1RExls;
	}
}
