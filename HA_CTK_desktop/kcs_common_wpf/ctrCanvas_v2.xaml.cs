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
using DiQi0XRUYTYBTrpoNSs;
using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0014;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0042;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrCanvas_v2 : UserControl, IComponentConnector
{
	public delegate void Object_SelectedEventHandler(ArrayList xArray);

	public delegate void Canvas_MouseMid_MoveEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseMid_UpEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseLeft_MoveEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_MouseLeft_UpEventHandler(Point org_point, Point current_point, decimal xScale);

	public delegate void Canvas_Draw_CompleteEventHandler(clsSYS_TYPE.ENUM_MouseEvent draw_mode, ArrayList point_array);

	[CompilerGenerated]
	internal sealed class _Closure_0024__124_002D0
	{
		public clsSYS_TYPE.cSTR_Point _0024VB_0024Local_xPoint;

		public ctrCanvas_v2 _0024VB_0024Me;

		private static _Closure_0024__124_002D0 wKJtp976mQ0uDfhBue9R;

		public _Closure_0024__124_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(clsSYS_TYPE.cSTR_DrawingObject x)
		{
			return (x.type_id == clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point) & (decimal.Compare(x.x1, decimal.Subtract(_0024VB_0024Local_xPoint.X, decimal.Divide(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.generatedField_0970.Scale))) > 0) & (decimal.Compare(x.x1, decimal.Add(_0024VB_0024Local_xPoint.X, decimal.Divide(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.generatedField_0970.Scale))) < 0) & (decimal.Compare(x.y1, decimal.Subtract(_0024VB_0024Local_xPoint.Y, decimal.Divide(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.generatedField_0970.Scale))) > 0) & (decimal.Compare(x.y1, decimal.Add(_0024VB_0024Local_xPoint.Y, decimal.Divide(new decimal(_0024VB_0024Me.PointSnap_Delta), _0024VB_0024Me.generatedField_0970.Scale))) < 0);
		}

		static _Closure_0024__124_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool NMkdEi76cqDVI2arv1Iq()
		{
			return wKJtp976mQ0uDfhBue9R == null;
		}

		internal static _Closure_0024__124_002D0 fyHaZC76WhYXnPowwY7C()
		{
			return wKJtp976mQ0uDfhBue9R;
		}
	}

	private bool booleanField_0963;

	private bool NJW2SABVYB;

	private clsSYS_TYPE.ENUM_MouseEvent eNUM_MouseEventField_0964;

	private int dbu2gQUgsf;

	private int int32Field_0965;

	private int int32Field_0966;

	private int int32Field_0967;

	private int int32Field_0968;

	private int int32Field_0969;

	private clsFunc_GRAPH.cSTR_Graph_2D generatedField_0970;

	private clsSYS_TYPE.KCS_DrawingObjectData L562UfAMXZ;

	private clsSYS_TYPE.KCS_DrawingObjectData kCS_DrawingObjectDataField_0971;

	private Rectangle c112ecPsgs;

	private int eMM21MMiwd;

	private int int32Field_0972;

	private Line lineField_0973;

	private Rectangle rectangleField_0974;

	private Ellipse ellipseField_0975;

	private TextBlock textBlockField_0976;

	private TextBlock textBlockField_0977;

	private int int32Field_0978;

	private Point pointField_0979;

	private object generatedField_0980;

	private Point AMC2zfxtoQ;

	private Point pointField_0981;

	private Point rdn364kc7d;

	public ArrayList SYS_PickedPoint_Array;

	public ArrayList SYS_SELECTED_LIST;

	private ArrayList TQZ378enF4;

	private ArrayList arrayListField_0982;

	public int SYS_SELECTION_TOLERANCE;

	public ArrayList SYS_PREVIEW_LIST;

	public ArrayList SYS_HIT_RESULT_LIST;

	private BackgroundWorker backgroundWorkerField_0983;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Object_SelectedEventHandler object_SelectedEventHandlerField_0984;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseMid_MoveEventHandler SnM345599I;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_MouseMid_UpEventHandler Uim3ldwQHU;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandlerField_0985;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandlerField_0986;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandlerField_0987;

	[AccessedThroughProperty("mainGrid")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Grid gridField_0988;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("mainCanvas")]
	[CompilerGenerated]
	private Canvas canvasField_0989;

	[AccessedThroughProperty("stpInfo")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private StackPanel iAL3NXGrlu;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblXY")]
	private TextBlock textBlockField_0990;

	private bool booleanField_0991;

	internal static ctrCanvas_v2 J3grGf6wF9h5ELpw1d4V;

	public bool isCanZoom
	{
		get
		{
			return booleanField_0963;
		}
		set
		{
			booleanField_0963 = value;
		}
	}

	public bool isMultiSelect
	{
		get
		{
			return NJW2SABVYB;
		}
		set
		{
			NJW2SABVYB = value;
		}
	}

	public int Draw_Space_Border
	{
		get
		{
			return dbu2gQUgsf;
		}
		set
		{
			dbu2gQUgsf = value;
		}
	}

	public clsSYS_TYPE.ENUM_MouseEvent Mouse_Event
	{
		get
		{
			return eNUM_MouseEventField_0964;
		}
		set
		{
			eNUM_MouseEventField_0964 = value;
		}
	}

	public int PointSnap_Delta
	{
		get
		{
			return int32Field_0965;
		}
		set
		{
			int32Field_0965 = value;
		}
	}

	public int Snap_Size
	{
		get
		{
			return int32Field_0969;
		}
		set
		{
			int32Field_0969 = value;
		}
	}

	public int DrawPoint_Dx
	{
		get
		{
			return int32Field_0967;
		}
		set
		{
			int32Field_0967 = value;
		}
	}

	public int DrawPoint_Dy
	{
		get
		{
			return int32Field_0968;
		}
		set
		{
			int32Field_0968 = value;
		}
	}

	public int TempLine_Offset
	{
		get
		{
			return int32Field_0966;
		}
		set
		{
			int32Field_0966 = value;
		}
	}

	internal virtual Grid HA_LEGACY_mainGrid
	{
		[CompilerGenerated]
		get
		{
			return gridField_0988;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			gridField_0988 = value;
		}
	}

	internal virtual Canvas HA_LEGACY_mainCanvas
	{
		[CompilerGenerated]
		get
		{
			return canvasField_0989;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			canvasField_0989 = value;
		}
	}

	internal virtual StackPanel HA_LEGACY_stpInfo
	{
		[CompilerGenerated]
		get
		{
			return iAL3NXGrlu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			iAL3NXGrlu = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblXY
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_0990;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_0990 = value;
		}
	}

	public event Object_SelectedEventHandler Object_Selected
	{
		[CompilerGenerated]
		add
		{
			Object_SelectedEventHandler object_SelectedEventHandler = object_SelectedEventHandlerField_0984;
			Object_SelectedEventHandler object_SelectedEventHandler2;
			do
			{
				object_SelectedEventHandler2 = object_SelectedEventHandler;
				Object_SelectedEventHandler value2 = (Object_SelectedEventHandler)Delegate.Combine(object_SelectedEventHandler2, value);
				object_SelectedEventHandler = Interlocked.CompareExchange(ref object_SelectedEventHandlerField_0984, value2, object_SelectedEventHandler2);
			}
			while ((object)object_SelectedEventHandler != object_SelectedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Object_SelectedEventHandler object_SelectedEventHandler = object_SelectedEventHandlerField_0984;
			Object_SelectedEventHandler object_SelectedEventHandler2;
			do
			{
				object_SelectedEventHandler2 = object_SelectedEventHandler;
				Object_SelectedEventHandler value2 = (Object_SelectedEventHandler)Delegate.Remove(object_SelectedEventHandler2, value);
				object_SelectedEventHandler = Interlocked.CompareExchange(ref object_SelectedEventHandlerField_0984, value2, object_SelectedEventHandler2);
			}
			while ((object)object_SelectedEventHandler != object_SelectedEventHandler2);
		}
	}

	public event Canvas_MouseMid_MoveEventHandler Canvas_MouseMid_Move
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = SnM345599I;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2;
			do
			{
				canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
				Canvas_MouseMid_MoveEventHandler value2 = (Canvas_MouseMid_MoveEventHandler)Delegate.Combine(canvas_MouseMid_MoveEventHandler2, value);
				canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref SnM345599I, value2, canvas_MouseMid_MoveEventHandler2);
			}
			while ((object)canvas_MouseMid_MoveEventHandler != canvas_MouseMid_MoveEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler = SnM345599I;
			Canvas_MouseMid_MoveEventHandler canvas_MouseMid_MoveEventHandler2;
			do
			{
				canvas_MouseMid_MoveEventHandler2 = canvas_MouseMid_MoveEventHandler;
				Canvas_MouseMid_MoveEventHandler value2 = (Canvas_MouseMid_MoveEventHandler)Delegate.Remove(canvas_MouseMid_MoveEventHandler2, value);
				canvas_MouseMid_MoveEventHandler = Interlocked.CompareExchange(ref SnM345599I, value2, canvas_MouseMid_MoveEventHandler2);
			}
			while ((object)canvas_MouseMid_MoveEventHandler != canvas_MouseMid_MoveEventHandler2);
		}
	}

	public event Canvas_MouseMid_UpEventHandler Canvas_MouseMid_Up
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = Uim3ldwQHU;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2;
			do
			{
				canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
				Canvas_MouseMid_UpEventHandler value2 = (Canvas_MouseMid_UpEventHandler)Delegate.Combine(canvas_MouseMid_UpEventHandler2, value);
				canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref Uim3ldwQHU, value2, canvas_MouseMid_UpEventHandler2);
			}
			while ((object)canvas_MouseMid_UpEventHandler != canvas_MouseMid_UpEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler = Uim3ldwQHU;
			Canvas_MouseMid_UpEventHandler canvas_MouseMid_UpEventHandler2;
			do
			{
				canvas_MouseMid_UpEventHandler2 = canvas_MouseMid_UpEventHandler;
				Canvas_MouseMid_UpEventHandler value2 = (Canvas_MouseMid_UpEventHandler)Delegate.Remove(canvas_MouseMid_UpEventHandler2, value);
				canvas_MouseMid_UpEventHandler = Interlocked.CompareExchange(ref Uim3ldwQHU, value2, canvas_MouseMid_UpEventHandler2);
			}
			while ((object)canvas_MouseMid_UpEventHandler != canvas_MouseMid_UpEventHandler2);
		}
	}

	public event Canvas_MouseLeft_MoveEventHandler Canvas_MouseLeft_Move
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = canvas_MouseLeft_MoveEventHandlerField_0985;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2;
			do
			{
				canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
				Canvas_MouseLeft_MoveEventHandler value2 = (Canvas_MouseLeft_MoveEventHandler)Delegate.Combine(canvas_MouseLeft_MoveEventHandler2, value);
				canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_MoveEventHandlerField_0985, value2, canvas_MouseLeft_MoveEventHandler2);
			}
			while ((object)canvas_MouseLeft_MoveEventHandler != canvas_MouseLeft_MoveEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler = canvas_MouseLeft_MoveEventHandlerField_0985;
			Canvas_MouseLeft_MoveEventHandler canvas_MouseLeft_MoveEventHandler2;
			do
			{
				canvas_MouseLeft_MoveEventHandler2 = canvas_MouseLeft_MoveEventHandler;
				Canvas_MouseLeft_MoveEventHandler value2 = (Canvas_MouseLeft_MoveEventHandler)Delegate.Remove(canvas_MouseLeft_MoveEventHandler2, value);
				canvas_MouseLeft_MoveEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_MoveEventHandlerField_0985, value2, canvas_MouseLeft_MoveEventHandler2);
			}
			while ((object)canvas_MouseLeft_MoveEventHandler != canvas_MouseLeft_MoveEventHandler2);
		}
	}

	public event Canvas_MouseLeft_UpEventHandler Canvas_MouseLeft_Up
	{
		[CompilerGenerated]
		add
		{
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = canvas_MouseLeft_UpEventHandlerField_0986;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2;
			do
			{
				canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
				Canvas_MouseLeft_UpEventHandler value2 = (Canvas_MouseLeft_UpEventHandler)Delegate.Combine(canvas_MouseLeft_UpEventHandler2, value);
				canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_UpEventHandlerField_0986, value2, canvas_MouseLeft_UpEventHandler2);
			}
			while ((object)canvas_MouseLeft_UpEventHandler != canvas_MouseLeft_UpEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler = canvas_MouseLeft_UpEventHandlerField_0986;
			Canvas_MouseLeft_UpEventHandler canvas_MouseLeft_UpEventHandler2;
			do
			{
				canvas_MouseLeft_UpEventHandler2 = canvas_MouseLeft_UpEventHandler;
				Canvas_MouseLeft_UpEventHandler value2 = (Canvas_MouseLeft_UpEventHandler)Delegate.Remove(canvas_MouseLeft_UpEventHandler2, value);
				canvas_MouseLeft_UpEventHandler = Interlocked.CompareExchange(ref canvas_MouseLeft_UpEventHandlerField_0986, value2, canvas_MouseLeft_UpEventHandler2);
			}
			while ((object)canvas_MouseLeft_UpEventHandler != canvas_MouseLeft_UpEventHandler2);
		}
	}

	public event Canvas_Draw_CompleteEventHandler Canvas_Draw_Complete
	{
		[CompilerGenerated]
		add
		{
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = canvas_Draw_CompleteEventHandlerField_0987;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2;
			do
			{
				canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
				Canvas_Draw_CompleteEventHandler value2 = (Canvas_Draw_CompleteEventHandler)Delegate.Combine(canvas_Draw_CompleteEventHandler2, value);
				canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref canvas_Draw_CompleteEventHandlerField_0987, value2, canvas_Draw_CompleteEventHandler2);
			}
			while ((object)canvas_Draw_CompleteEventHandler != canvas_Draw_CompleteEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler = canvas_Draw_CompleteEventHandlerField_0987;
			Canvas_Draw_CompleteEventHandler canvas_Draw_CompleteEventHandler2;
			do
			{
				canvas_Draw_CompleteEventHandler2 = canvas_Draw_CompleteEventHandler;
				Canvas_Draw_CompleteEventHandler value2 = (Canvas_Draw_CompleteEventHandler)Delegate.Remove(canvas_Draw_CompleteEventHandler2, value);
				canvas_Draw_CompleteEventHandler = Interlocked.CompareExchange(ref canvas_Draw_CompleteEventHandlerField_0987, value2, canvas_Draw_CompleteEventHandler2);
			}
			while ((object)canvas_Draw_CompleteEventHandler != canvas_Draw_CompleteEventHandler2);
		}
	}

	private void generatedMethod_0992()
	{
		backgroundWorkerField_0983 = new BackgroundWorker();
		backgroundWorkerField_0983.DoWork += vvN2NOKqhc;
		backgroundWorkerField_0983.RunWorkerCompleted += RenderWorkerCompleted;
	}

	private void vvN2NOKqhc(object P_0, DoWorkEventArgs P_1)
	{
		Dispatcher.Invoke(generatedMethod_0994);
	}

	private void RenderWorkerCompleted(object P_0, RunWorkerCompletedEventArgs P_1)
	{
	}

	private void generatedMethod_0994()
	{
		mainCanvas.Children.Clear();
		kCS_DrawingObjectDataField_0971.Clear();
		CNb25dihIZ(L562UfAMXZ);
		CNb25dihIZ(kCS_DrawingObjectDataField_0971);
		generatedMethod_0996();
		mainCanvas.Children.Add(c112ecPsgs);
		mainCanvas.Children.Add(lineField_0973);
		mainCanvas.Children.Add(ellipseField_0975);
		mainCanvas.Children.Add(rectangleField_0974);
		mainCanvas.Children.Add(textBlockField_0976);
		mainCanvas.Children.Add(textBlockField_0977);
	}

	public ctrCanvas_v2()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		generatedField_0970 = new clsFunc_GRAPH.cSTR_Graph_2D();
		L562UfAMXZ = new clsSYS_TYPE.KCS_DrawingObjectData();
		kCS_DrawingObjectDataField_0971 = new clsSYS_TYPE.KCS_DrawingObjectData();
		eMM21MMiwd = 12;
		int32Field_0978 = 6;
		SYS_PickedPoint_Array = new ArrayList();
		SYS_SELECTED_LIST = new ArrayList();
		TQZ378enF4 = new ArrayList();
		arrayListField_0982 = new ArrayList();
		SYS_SELECTION_TOLERANCE = 10;
		SYS_PREVIEW_LIST = new ArrayList();
		SYS_HIT_RESULT_LIST = new ArrayList();
		InitializeComponent();
		generatedMethod_0992();
		Helper_KCSConfig.File_Load_KCS_Config();
		Draw_Space_Border = 100;
		PointSnap_Delta = 20;
		TempLine_Offset = 40;
		c112ecPsgs = new Rectangle();
		c112ecPsgs.StrokeThickness = 2.0;
		c112ecPsgs.Stroke = Brushes.Red;
		c112ecPsgs.Width = eMM21MMiwd;
		c112ecPsgs.Height = eMM21MMiwd;
		c112ecPsgs.Visibility = Visibility.Hidden;
		c112ecPsgs.VerticalAlignment = VerticalAlignment.Top;
		c112ecPsgs.HorizontalAlignment = HorizontalAlignment.Left;
		lineField_0973 = new Line();
		lineField_0973.X1 = 10.0;
		lineField_0973.Y1 = 10.0;
		lineField_0973.X2 = 100.0;
		lineField_0973.Y2 = 200.0;
		lineField_0973.StrokeThickness = 2.0;
		lineField_0973.Stroke = Brushes.Red;
		lineField_0973.Visibility = Visibility.Hidden;
		rectangleField_0974 = new Rectangle();
		Rectangle rectangle = rectangleField_0974;
		rectangle.Width = 100.0;
		rectangle.Height = 100.0;
		rectangle.StrokeThickness = 2.0;
		rectangle.Stroke = Brushes.Red;
		rectangle.Fill = new SolidColorBrush(Color.FromArgb(32, byte.MaxValue, 0, 0));
		rectangle.Visibility = Visibility.Hidden;
		rectangle = null;
		ellipseField_0975 = new Ellipse();
		Ellipse h4l2uM0G = ellipseField_0975;
		h4l2uM0G.Width = int32Field_0978;
		h4l2uM0G.Height = int32Field_0978;
		h4l2uM0G.StrokeThickness = 2.0;
		h4l2uM0G.Stroke = Brushes.Red;
		h4l2uM0G.Fill = Brushes.DarkRed;
		h4l2uM0G.Visibility = Visibility.Hidden;
		h4l2uM0G = null;
		textBlockField_0976 = new TextBlock
		{
			FontSize = 12.0,
			FontFamily = new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)),
			HorizontalAlignment = HorizontalAlignment.Left,
			Text = Conversions.ToString(1200),
			Visibility = Visibility.Hidden
		};
		textBlockField_0977 = new TextBlock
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
		TQZ378enF4.Clear();
		arrayListField_0982.Clear();
		SYS_PickedPoint_Array.Clear();
		lineField_0973.Visibility = Visibility.Hidden;
		ellipseField_0975.Visibility = Visibility.Hidden;
		rectangleField_0974.Visibility = Visibility.Hidden;
		textBlockField_0976.Visibility = Visibility.Hidden;
		textBlockField_0977.Visibility = Visibility.Hidden;
		Draw_Model();
	}

	public void Set_DrawingObjectData(clsSYS_TYPE.KCS_DrawingObjectData xDrawingObjectData)
	{
		L562UfAMXZ = xDrawingObjectData;
	}

	public void Set_BackGound(Brush xbrush)
	{
		mainCanvas.Background = xbrush;
	}

	private void generatedMethod_0995(clsSYS_TYPE.cSTR_DrawingObject P_0, ref decimal P_1, ref decimal P_2, ref decimal P_3, ref decimal P_4, bool P_5 = false)
	{
		switch (P_0.type_id)
		{
		case clsSYS_TYPE.KCS_DrawingObjectType.Line:
		{
			decimal x2 = P_0.x1;
			decimal y2 = P_0.y1;
			decimal x3 = P_0.x2;
			decimal y3 = P_0.y2;
			if (!P_5)
			{
				P_1 = Math.Min(P_1, x2);
				P_1 = Math.Min(P_1, x3);
				P_2 = Math.Max(P_2, x2);
				P_2 = Math.Max(P_2, x3);
				P_3 = Math.Min(P_3, y2);
				P_3 = Math.Min(P_3, y3);
				P_4 = Math.Max(P_4, y2);
				P_4 = Math.Max(P_4, y3);
			}
			else
			{
				P_1 = x2;
				P_3 = y2;
				P_2 = x2;
				P_4 = y2;
			}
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
			if (!P_5)
			{
				P_1 = Math.Min(P_1, decimal.Subtract(x4, r));
				P_2 = Math.Max(P_2, decimal.Add(x4, r));
				P_3 = Math.Min(P_3, decimal.Subtract(y4, r));
				P_4 = Math.Max(P_4, decimal.Add(y4, r));
			}
			else
			{
				P_1 = decimal.Subtract(x4, r);
				P_3 = decimal.Subtract(y4, r);
				P_2 = decimal.Add(x4, r);
				P_4 = decimal.Add(y4, r);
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
		generatedField_0970 = new clsFunc_GRAPH.cSTR_Graph_2D(new decimal(mainCanvas.ActualWidth), new decimal(mainCanvas.ActualHeight));
		if (L562UfAMXZ.Count == 0)
		{
			return;
		}
		clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = L562UfAMXZ[0];
		decimal xmin = default;
		decimal xmax = default;
		decimal ymin = default;
		decimal ymax = default;
		generatedMethod_0995(cSTR_DrawingObject, ref xmin, ref xmax, ref ymin, ref ymax, true);
		foreach (clsSYS_TYPE.cSTR_DrawingObject item in L562UfAMXZ)
		{
			generatedMethod_0995(item, ref xmin, ref xmax, ref ymin, ref ymax);
		}
		generatedField_0970.Zoom_Extent_Ex(xmin, xmax, ymin, ymax, Draw_Space_Border);
		Draw_Model();
	}

	public void Draw_Model()
	{
		if (!backgroundWorkerField_0983.IsBusy)
		{
			backgroundWorkerField_0983.RunWorkerAsync();
		}
	}

	private void CNb25dihIZ(clsSYS_TYPE.KCS_DrawingObjectData P_0)
	{
		if (P_0.Count == 0)
		{
			return;
		}
		List<clsSYS_TYPE.cSTR_DrawingObject> list = (from cSTR_DrawingObject in P_0
			where cSTR_DrawingObject.type_id == clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect
			orderby cSTR_DrawingObject.order_id
			select cSTR_DrawingObject).ToList();
		foreach (clsSYS_TYPE.cSTR_DrawingObject item in list)
		{
			ArrayList arrayList = GeneratedType_0114.TEERX1vM5l(item.coors);
			ArrayList arrayList2 = new ArrayList();
			foreach (clsSYS_TYPE.cSTR_Point item2 in arrayList)
			{
				decimal x = generatedField_0970.Doi_Toa_Do_X(item2.X);
				decimal y = generatedField_0970.Doi_Toa_Do_Y(item2.Y);
				arrayList2.Add(new clsSYS_TYPE.cSTR_Point(x, y));
			}
			clsCanvas_v2.STR_Canvas_Tag xtag = clsCanvas_v2.Get_CanvasTag_by_Layer(item.layer);
			xtag.xdata = item.indentify_data;
			xtag.border_color = mainCanvas.Background;
			xtag.background_color = mainCanvas.Background;
			xtag.is_ForSelectObject = item.is_ForSelectObject;
			clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList2, xtag, item.is_filled);
		}
		bool isBold = default;
		foreach (clsSYS_TYPE.cSTR_DrawingObject item3 in P_0.Where([SpecialName] (clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject) => cSTR_DrawingObject.type_id != clsSYS_TYPE.KCS_DrawingObjectType.RegionForSelect).ToList())
		{
			decimal num = generatedField_0970.Doi_Toa_Do_X(item3.x1);
			decimal num2 = generatedField_0970.Doi_Toa_Do_Y(item3.y1);
			decimal num3 = generatedField_0970.Doi_Toa_Do_X(item3.x2);
			decimal num4 = generatedField_0970.Doi_Toa_Do_Y(item3.y2);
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
				ArrayList arrayList5 = GeneratedType_0114.TEERX1vM5l(item3.coors);
				ArrayList arrayList6 = new ArrayList();
				foreach (clsSYS_TYPE.cSTR_Point item4 in arrayList5)
				{
					arrayList6.Add(generatedMethod_1008(item4));
				}
				clsCanvas_v2.Canvas_Add_Polyline(mainCanvas, arrayList6, item3.is_closed, xtag2);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Polygon:
			{
				ArrayList arrayList3 = GeneratedType_0114.TEERX1vM5l(item3.coors);
				ArrayList arrayList4 = new ArrayList();
				foreach (clsSYS_TYPE.cSTR_Point item5 in arrayList3)
				{
					arrayList4.Add(generatedMethod_1008(item5));
				}
				clsCanvas_v2.Canvas_Add_Polygon(mainCanvas, arrayList4, xtag2, item3.is_filled);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Circle:
			{
				decimal value5 = decimal.Multiply(generatedField_0970.Scale, item3.r);
				clsCanvas_v2.Canvas_Add_Circle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value5), xtag2, item3.is_filled);
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.ARC:
			{
				decimal value9 = decimal.Multiply(generatedField_0970.Scale, item3.r);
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
				decimal value8 = decimal.Multiply(generatedField_0970.Scale, GeneratedType_0115.PIMRuFSqh3(item3.text_height));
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
				clsCanvas_v2.Canvas_Add_Line(mainCanvas, generatedMethod_1008(cSTR_Point4), generatedMethod_1008(cSTR_Point5), xtag2);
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
				decimal value7 = decimal.Multiply(generatedField_0970.Scale, new decimal(clsSYS_VAR.SYS_KCS_CONFIG_Bar_BendingRadius));
				clsCanvas_v2.Canvas_Add_Rectangle(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(num3), Convert.ToDouble(num4), xtag2, isFilled: false, Convert.ToDouble(value7), Convert.ToDouble(value7));
				break;
			}
			case clsSYS_TYPE.KCS_DrawingObjectType.Rebar_Node:
			{
				xtag2 = clsCanvas_v2.SYS_CANVAS_LAYER_Steel;
				decimal value6 = decimal.Multiply(generatedField_0970.Scale, 10m);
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
				if (Operators.CompareString(label, Conversions.ToString(1), TextCompare: false) != 0)
				{
					if (Operators.CompareString(label, Conversions.ToString(2), TextCompare: false) == 0)
					{
						clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(num), Convert.ToDouble(num4), xtag2);
						clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(value3), Convert.ToDouble(num4), Convert.ToDouble(value4), Convert.ToDouble(num4), xtag2);
					}
				}
				else
				{
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value3), Convert.ToDouble(num4), xtag2);
					clsCanvas_v2.Canvas_Add_Line(mainCanvas, Convert.ToDouble(num), Convert.ToDouble(num2), Convert.ToDouble(value4), Convert.ToDouble(num4), xtag2);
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

	private void generatedMethod_0996()
	{
		foreach (object child in mainCanvas.Children)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(child);
			if (NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null) != null && !Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32856), new object[0], null, null, null), "", TextCompare: false))
			{
				if (!SYS_SELECTED_LIST.Contains(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32856), new object[0], null, null, null))))
				{
					object objectValue2 = RuntimeHelpers.GetObjectValue(objectValue);
					object obj = NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32870), new object[0], null, null, null);
					clsCanvas_v2.Canvas_ChangeColor(objectValue2, (obj != null) ? ((clsCanvas_v2.STR_Canvas_Tag)obj) : default(clsCanvas_v2.STR_Canvas_Tag));
				}
				else if (objectValue.GetType().BaseType != typeof(FrameworkElement))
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

	private void generatedMethod_0997(clsSYS_TYPE.cSTR_Point P_0)
	{
		checked
		{
			int num = (int)Math.Round(Convert.ToDouble(P_0.X) - (double)eMM21MMiwd / 2.0);
			int num2 = (int)Math.Round(Convert.ToDouble(P_0.Y) - (double)eMM21MMiwd / 2.0);
			Canvas.SetLeft(c112ecPsgs, num);
			Canvas.SetTop(c112ecPsgs, num2);
			c112ecPsgs.Visibility = Visibility.Visible;
		}
	}

	private void mel2WC0wcu(clsSYS_TYPE.cSTR_Point P_0)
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
		lineField_0973.X1 = Convert.ToDouble(generatedField_0970.Doi_Toa_Do_X(x));
		lineField_0973.Y1 = Convert.ToDouble(generatedField_0970.Doi_Toa_Do_Y(y));
		lineField_0973.X2 = Convert.ToDouble(generatedField_0970.Doi_Toa_Do_X(x2));
		lineField_0973.Y2 = Convert.ToDouble(generatedField_0970.Doi_Toa_Do_Y(y2));
		lineField_0973.Visibility = Visibility.Visible;
	}

	private void generatedMethod_0998(clsSYS_TYPE.cSTR_Point P_0, clsSYS_TYPE.cSTR_Point P_1, bool P_2 = false)
	{
		clsSYS_TYPE.cSTR_Point cSTR_Point = generatedMethod_1008(P_0);
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = generatedMethod_1008(P_1);
		int num = Convert.ToInt32(Math.Min(cSTR_Point.X, cSTR_Point2.X));
		int num2 = Convert.ToInt32(Math.Min(cSTR_Point.Y, cSTR_Point2.Y));
		rectangleField_0974.Width = Convert.ToDouble(Math.Abs(decimal.Subtract(cSTR_Point.X, cSTR_Point2.X)));
		rectangleField_0974.Height = Convert.ToDouble(Math.Abs(decimal.Subtract(cSTR_Point.Y, cSTR_Point2.Y)));
		Canvas.SetLeft(rectangleField_0974, num);
		Canvas.SetTop(rectangleField_0974, num2);
		rectangleField_0974.Visibility = Visibility.Visible;
		if (P_2)
		{
			textBlockField_0976.Text = Conversions.ToString(rectangleField_0974.Width / Convert.ToDouble(generatedField_0970.Scale));
			clsSYS_TYPE.cSTR_Point cSTR_Point3 = clsCanvas_v2.Canvas_Get_TextSize(textBlockField_0976);
			num = Convert.ToInt32(decimal.Subtract(decimal.Add(decimal.Divide(cSTR_Point.X, 2m), decimal.Divide(cSTR_Point2.X, 2m)), decimal.Divide(cSTR_Point3.X, 2m)));
			num2 = Convert.ToInt32(Math.Min(cSTR_Point.Y, cSTR_Point2.Y));
			Canvas.SetLeft(textBlockField_0976, num);
			Canvas.SetTop(textBlockField_0976, num2);
			textBlockField_0976.Visibility = Visibility.Visible;
			textBlockField_0977.Text = Conversions.ToString(rectangleField_0974.Height / Convert.ToDouble(generatedField_0970.Scale));
			cSTR_Point3 = clsCanvas_v2.Canvas_Get_TextSize(textBlockField_0977);
			num = Convert.ToInt32(decimal.Subtract(Math.Max(cSTR_Point.X, cSTR_Point2.X), 15m));
			num2 = Convert.ToInt32(decimal.Add(decimal.Add(decimal.Divide(cSTR_Point.Y, 2m), decimal.Divide(cSTR_Point2.Y, 2m)), decimal.Divide(cSTR_Point3.X, 2m)));
			Canvas.SetLeft(textBlockField_0977, num);
			Canvas.SetTop(textBlockField_0977, num2);
			textBlockField_0977.Visibility = Visibility.Visible;
		}
	}

	private void generatedMethod_0999(Point P_0, Point P_1)
	{
		checked
		{
			int num = (int)Math.Round(Math.Min(P_0.X, P_1.X));
			int num2 = (int)Math.Round(Math.Min(P_0.Y, P_1.Y));
			rectangleField_0974.Width = Math.Abs(P_0.X - P_1.X);
			rectangleField_0974.Height = Math.Abs(P_0.Y - P_1.Y);
			Canvas.SetLeft(rectangleField_0974, num);
			Canvas.SetTop(rectangleField_0974, num2);
			rectangleField_0974.Visibility = Visibility.Visible;
		}
	}

	private void generatedMethod_1000(clsSYS_TYPE.cSTR_Point P_0)
	{
		checked
		{
			int num = (int)Math.Round(Convert.ToDouble(generatedField_0970.Doi_Toa_Do_X(decimal.Add(P_0.X, new decimal(DrawPoint_Dx)))) - (double)int32Field_0978 / 2.0);
			int num2 = (int)Math.Round(Convert.ToDouble(generatedField_0970.Doi_Toa_Do_Y(decimal.Add(P_0.Y, new decimal(DrawPoint_Dy)))) - (double)int32Field_0978 / 2.0);
			Canvas.SetLeft(ellipseField_0975, num);
			Canvas.SetTop(ellipseField_0975, num2);
			ellipseField_0975.Visibility = Visibility.Visible;
		}
	}

	private void SelectionPointHook(clsSYS_TYPE.cSTR_Point P_0)
	{
	}

	private void generatedMethod_1002(clsSYS_TYPE.cSTR_Point P_0)
	{
		lblXY.Text = string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32880), Math.Round(P_0.X, 1), Math.Round(P_0.Y, 1));
	}

	private void Canvas_LayoutUpdated(object P_0, EventArgs P_1)
	{
	}

	private void generatedMethod_1004(object P_0, MouseButtonEventArgs P_1)
	{
		pointField_0981 = P_1.GetPosition(mainCanvas);
		switch (P_1.ChangedButton)
		{
		case MouseButton.Left:
			if (int32Field_0972 > 0)
			{
				clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = L562UfAMXZ.Select_by_ID(int32Field_0972);
				SYS_PickedPoint_Array.Add(cSTR_DrawingObject.Get_P1());
			}
			else
			{
				clsSYS_TYPE.cSTR_Point value = ieI23tBTIJ(pointField_0981);
				if (Snap_Size > 0)
				{
					value = generatedMethod_1010(pointField_0981);
				}
				SYS_PickedPoint_Array.Add(value);
			}
			switch (Mouse_Event)
			{
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Rec:
				if (SYS_PickedPoint_Array.Count >= 2)
				{
					canvas_Draw_CompleteEventHandlerField_0987?.Invoke(Mouse_Event, SYS_PickedPoint_Array);
					SYS_PickedPoint_Array.Clear();
					lineField_0973.Visibility = Visibility.Hidden;
					rectangleField_0974.Visibility = Visibility.Hidden;
					textBlockField_0976.Visibility = Visibility.Hidden;
					textBlockField_0977.Visibility = Visibility.Hidden;
				}
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
				canvas_Draw_CompleteEventHandlerField_0987?.Invoke(Mouse_Event, SYS_PickedPoint_Array);
				SYS_PickedPoint_Array.Clear();
				break;
			}
			break;
		case MouseButton.Middle:
			if (P_1.ClickCount != 2)
			{
				pointField_0979.X = Convert.ToDouble(generatedField_0970.Bx);
				pointField_0979.Y = Convert.ToDouble(generatedField_0970.By);
				break;
			}
			mainCanvas.UpdateLayout();
			generatedField_0970.Pic_Height = new decimal(mainCanvas.ActualHeight);
			generatedField_0970.Pic_Width = new decimal(mainCanvas.ActualWidth);
			Zoom_Extent();
			break;
		case MouseButton.Right:
			SYS_PickedPoint_Array.Clear();
			lineField_0973.Visibility = Visibility.Hidden;
			rectangleField_0974.Visibility = Visibility.Hidden;
			break;
		}
	}

	private void generatedMethod_1005(object P_0, MouseEventArgs P_1)
	{
		AMC2zfxtoQ = P_1.GetPosition(mainCanvas);
		if (P_1.MiddleButton == MouseButtonState.Pressed)
		{
			generatedField_0970.Move(pointField_0979, AMC2zfxtoQ, pointField_0981);
			Draw_Model();
			return;
		}
		if (P_1.LeftButton == MouseButtonState.Pressed)
		{
			switch (Mouse_Event)
			{
			case clsSYS_TYPE.ENUM_MouseEvent.Drag:
				canvas_MouseLeft_MoveEventHandlerField_0985?.Invoke(pointField_0981, AMC2zfxtoQ, generatedField_0970.Scale);
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Select:
				generatedMethod_0999(pointField_0981, AMC2zfxtoQ);
				Selection_Preview(pointField_0981, AMC2zfxtoQ);
				break;
			}
			return;
		}
		switch (Mouse_Event)
		{
		case clsSYS_TYPE.ENUM_MouseEvent.Select:
			Selection_Preview(AMC2zfxtoQ, AMC2zfxtoQ);
			if (SYS_PREVIEW_LIST.Count <= 0)
			{
				if (generatedField_0980 != null)
				{
					generatedField_0980 = null;
					Draw_Model();
				}
			}
			else if ((generatedField_0980 == null) | (generatedField_0980 != SYS_PREVIEW_LIST[0]))
			{
				generatedField_0980 = RuntimeHelpers.GetObjectValue(SYS_PREVIEW_LIST[0]);
				Draw_Model();
			}
			break;
		case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
		{
			int32Field_0972 = generatedMethod_1009(AMC2zfxtoQ);
			clsSYS_TYPE.cSTR_Point cSTR_Point2;
			if (int32Field_0972 > 0)
			{
				clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject2 = L562UfAMXZ.Select_by_ID(int32Field_0972);
				cSTR_Point2 = cSTR_DrawingObject2.Get_P1();
				generatedMethod_0997(generatedMethod_1008(cSTR_Point2));
			}
			else
			{
				c112ecPsgs.Visibility = Visibility.Hidden;
				cSTR_Point2 = ieI23tBTIJ(AMC2zfxtoQ);
			}
			generatedMethod_1000(cSTR_Point2);
			break;
		}
		case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
		case clsSYS_TYPE.ENUM_MouseEvent.Draw_Rec:
		{
			int32Field_0972 = generatedMethod_1009(AMC2zfxtoQ);
			clsSYS_TYPE.cSTR_Point cSTR_Point;
			if (int32Field_0972 > 0)
			{
				clsSYS_TYPE.cSTR_DrawingObject cSTR_DrawingObject = L562UfAMXZ.Select_by_ID(int32Field_0972);
				cSTR_Point = cSTR_DrawingObject.Get_P1();
				generatedMethod_0997(generatedMethod_1008(cSTR_Point));
				ellipseField_0975.Visibility = Visibility.Hidden;
				generatedMethod_1002(cSTR_Point);
			}
			else if (Snap_Size <= 0)
			{
				c112ecPsgs.Visibility = Visibility.Hidden;
				cSTR_Point = ieI23tBTIJ(AMC2zfxtoQ);
				generatedMethod_1002(cSTR_Point);
			}
			else
			{
				c112ecPsgs.Visibility = Visibility.Hidden;
				cSTR_Point = generatedMethod_1010(AMC2zfxtoQ);
				generatedMethod_1000(cSTR_Point);
				generatedMethod_1002(cSTR_Point);
			}
			if (SYS_PickedPoint_Array.Count == 1)
			{
				if (Mouse_Event != clsSYS_TYPE.ENUM_MouseEvent.Draw_Line)
				{
					generatedMethod_0998((clsSYS_TYPE.cSTR_Point)SYS_PickedPoint_Array[0], cSTR_Point, true);
				}
				else
				{
					mel2WC0wcu(cSTR_Point);
				}
			}
			break;
		}
		case clsSYS_TYPE.ENUM_MouseEvent.Pick:
		case clsSYS_TYPE.ENUM_MouseEvent.Drag:
			break;
		}
	}

	private void tf32drUXWX(object P_0, MouseButtonEventArgs P_1)
	{
		rdn364kc7d = P_1.GetPosition(mainCanvas);
		if (P_1.ChangedButton == MouseButton.Left)
		{
			switch (Mouse_Event)
			{
			case clsSYS_TYPE.ENUM_MouseEvent.Select:
				Selection_Pick(pointField_0981, rdn364kc7d);
				generatedMethod_0996();
				rectangleField_0974.Visibility = Visibility.Hidden;
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Drag:
				canvas_MouseLeft_UpEventHandlerField_0986?.Invoke(pointField_0981, rdn364kc7d, generatedField_0970.Scale);
				break;
			case clsSYS_TYPE.ENUM_MouseEvent.Pick:
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Point:
			case clsSYS_TYPE.ENUM_MouseEvent.Draw_Line:
				break;
			}
		}
	}

	private void generatedMethod_1006(object P_0, MouseWheelEventArgs P_1)
	{
		if (isCanZoom)
		{
			if (P_1.Delta > 0)
			{
				generatedField_0970.Zoom_In(AMC2zfxtoQ);
			}
			else
			{
				generatedField_0970.Zoom_Out(AMC2zfxtoQ);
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
			generatedField_0980 = RuntimeHelpers.GetObjectValue(SYS_PREVIEW_LIST[0]);
		}
		SYS_PREVIEW_LIST.Clear();
		SYS_HIT_RESULT_LIST.Clear();
		RectangleGeometry geometry;
		bool flag = default;
		if ((Math.Abs(P1.X - P2.X) < (double)SYS_SELECTION_TOLERANCE) & (Math.Abs(P1.Y - P2.Y) < (double)SYS_SELECTION_TOLERANCE))
		{
			geometry = new RectangleGeometry(checked(new Rect(P2.X - (double)SYS_SELECTION_TOLERANCE, P2.Y - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
			flag = true;
		}
		else
		{
			geometry = new RectangleGeometry(new Rect(Math.Min(P1.X, P2.X), Math.Min(P1.Y, P2.Y), Math.Abs(P1.X - P2.X), Math.Abs(P1.Y - P2.Y)));
		}
		GeometryHitTestParameters hitTestParameters = new GeometryHitTestParameters(geometry);
		VisualTreeHelper.HitTest(mainCanvas, null, PointHitTestResultCallback, hitTestParameters);
		if (SYS_HIT_RESULT_LIST.Count == 0)
		{
			return;
		}
		if (isMultiSelect & !flag)
		{
			foreach (object item in SYS_HIT_RESULT_LIST)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				Selection_Preview_Ex(RuntimeHelpers.GetObjectValue(objectValue));
			}
			return;
		}
		Selection_Preview_Ex(RuntimeHelpers.GetObjectValue(SYS_HIT_RESULT_LIST[0]));
	}

	public void Selection_Preview_Ex(object item)
	{
		if (!(item is Shape { Tag: not null, Tag: var tag }))
		{
			return;
		}
		clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag = ((tag != null) ? ((clsCanvas_v2.STR_Canvas_Tag)tag) : default(clsCanvas_v2.STR_Canvas_Tag));
		if (Operators.CompareString(sTR_Canvas_Tag.xdata, "", TextCompare: false) == 0 || !sTR_Canvas_Tag.is_ForSelectObject)
		{
			return;
		}
		clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag.xdata);
		if (TQZ378enF4.Contains(sTR_DrawingObject_IndentifyData.object_id) & arrayListField_0982.Contains(sTR_DrawingObject_IndentifyData.object_type))
		{
			return;
		}
		foreach (object child in mainCanvas.Children)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(child);
			if (NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null) == null)
			{
				continue;
			}
			object obj = NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32846), new object[0], null, null, null);
			clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag2 = ((obj == null) ? default(clsCanvas_v2.STR_Canvas_Tag) : ((clsCanvas_v2.STR_Canvas_Tag)obj));
			if (Operators.CompareString(sTR_Canvas_Tag2.xdata, "", TextCompare: false) != 0)
			{
				clsSYS_TYPE.STR_DrawingObject_IndentifyData sTR_DrawingObject_IndentifyData2 = new clsSYS_TYPE.STR_DrawingObject_IndentifyData(sTR_Canvas_Tag2.xdata);
				if ((sTR_DrawingObject_IndentifyData.object_id == sTR_DrawingObject_IndentifyData2.object_id) & (sTR_DrawingObject_IndentifyData.object_type == sTR_DrawingObject_IndentifyData2.object_type))
				{
					NewLateBinding.LateSet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32182), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_color }, null, null);
					NewLateBinding.LateSet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32240), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.stroke_dash_array }, null, null);
					NewLateBinding.LateSet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32910), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.border_thickness }, null, null);
					NewLateBinding.LateSet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32198), new object[1] { clsCanvas_v2.SYS_CANVAS_LAYER_SelectionPreview.background_color }, null, null);
					SYS_PREVIEW_LIST.Add(RuntimeHelpers.GetObjectValue(objectValue));
				}
			}
		}
	}

	public void Selection_Pick(Point sPoint, Point ePoint)
	{
		SYS_HIT_RESULT_LIST.Clear();
		RectangleGeometry geometry;
		bool flag = default;
		if (!((Math.Abs(sPoint.X - ePoint.X) < (double)SYS_SELECTION_TOLERANCE) & (Math.Abs(sPoint.Y - ePoint.Y) < (double)SYS_SELECTION_TOLERANCE)))
		{
			geometry = new RectangleGeometry(new Rect(Math.Min(sPoint.X, ePoint.X), Math.Min(sPoint.Y, ePoint.Y), Math.Abs(sPoint.X - ePoint.X), Math.Abs(sPoint.Y - ePoint.Y)));
		}
		else
		{
			geometry = new RectangleGeometry(checked(new Rect(sPoint.X - (double)SYS_SELECTION_TOLERANCE, sPoint.Y - (double)SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE, 2 * SYS_SELECTION_TOLERANCE)));
			flag = true;
		}
		GeometryHitTestParameters hitTestParameters = new GeometryHitTestParameters(geometry);
		VisualTreeHelper.HitTest(mainCanvas, null, PointHitTestResultCallback, hitTestParameters);
		if (SYS_HIT_RESULT_LIST.Count == 0)
		{
			return;
		}
		bool flag2 = false;
		if (isMultiSelect & !flag)
		{
			foreach (object item in SYS_HIT_RESULT_LIST)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				if (Selection_Pick_Ex(RuntimeHelpers.GetObjectValue(objectValue), flag))
				{
					flag2 = true;
				}
			}
		}
		else if (Selection_Pick_Ex(RuntimeHelpers.GetObjectValue(SYS_HIT_RESULT_LIST[0]), flag))
		{
			flag2 = true;
		}
		TQZ378enF4 = nhc2GjKBOF();
		arrayListField_0982 = generatedMethod_1011();
		if (flag2)
		{
			object_SelectedEventHandlerField_0984?.Invoke(SYS_SELECTED_LIST);
		}
	}

	public bool Selection_Pick_Ex(object item, bool isByPoint)
	{
		if (item is Shape shape)
		{
			if (shape.Tag != null)
			{
				object tag = shape.Tag;
				clsCanvas_v2.STR_Canvas_Tag sTR_Canvas_Tag = ((tag != null) ? ((clsCanvas_v2.STR_Canvas_Tag)tag) : default(clsCanvas_v2.STR_Canvas_Tag));
				if (Operators.CompareString(sTR_Canvas_Tag.xdata, "", TextCompare: false) != 0)
				{
					if (sTR_Canvas_Tag.is_ForSelectObject)
					{
						if (SYS_SELECTED_LIST.Contains(sTR_Canvas_Tag.xdata))
						{
							if (!isByPoint)
							{
								return false;
							}
							SYS_SELECTED_LIST.Remove(sTR_Canvas_Tag.xdata);
							return true;
						}
						if (!isMultiSelect)
						{
							SYS_SELECTED_LIST.Clear();
						}
						SYS_SELECTED_LIST.Add(sTR_Canvas_Tag.xdata);
						return true;
					}
					return false;
				}
				return false;
			}
			return false;
		}
		return false;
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

	private clsSYS_TYPE.cSTR_Point generatedMethod_1008(clsSYS_TYPE.cSTR_Point P_0)
	{
		return new clsSYS_TYPE.cSTR_Point(generatedField_0970.Doi_Toa_Do_X(P_0.X), generatedField_0970.Doi_Toa_Do_Y(P_0.Y));
	}

	private clsSYS_TYPE.cSTR_Point ieI23tBTIJ(Point P_0)
	{
		return new clsSYS_TYPE.cSTR_Point(generatedField_0970.Doi_Toa_Do_X_Nguoc(new decimal(P_0.X)), generatedField_0970.Doi_Toa_Do_Y_Nguoc(new decimal(P_0.Y)));
	}

	private int generatedMethod_1009(Point P_0)
	{
		_Closure_0024__124_002D0 CS_0024_003C_003E8__locals14 = new _Closure_0024__124_002D0();
		CS_0024_003C_003E8__locals14._0024VB_0024Me = this;
		CS_0024_003C_003E8__locals14._0024VB_0024Local_xPoint = ieI23tBTIJ(P_0);
		return L562UfAMXZ.Where([SpecialName] (clsSYS_TYPE.cSTR_DrawingObject x) => (x.type_id == clsSYS_TYPE.KCS_DrawingObjectType.Snap_Point) & (decimal.Compare(x.x1, decimal.Subtract(CS_0024_003C_003E8__locals14._0024VB_0024Local_xPoint.X, decimal.Divide(new decimal(CS_0024_003C_003E8__locals14._0024VB_0024Me.PointSnap_Delta), CS_0024_003C_003E8__locals14._0024VB_0024Me.generatedField_0970.Scale))) > 0) & (decimal.Compare(x.x1, decimal.Add(CS_0024_003C_003E8__locals14._0024VB_0024Local_xPoint.X, decimal.Divide(new decimal(CS_0024_003C_003E8__locals14._0024VB_0024Me.PointSnap_Delta), CS_0024_003C_003E8__locals14._0024VB_0024Me.generatedField_0970.Scale))) < 0) & (decimal.Compare(x.y1, decimal.Subtract(CS_0024_003C_003E8__locals14._0024VB_0024Local_xPoint.Y, decimal.Divide(new decimal(CS_0024_003C_003E8__locals14._0024VB_0024Me.PointSnap_Delta), CS_0024_003C_003E8__locals14._0024VB_0024Me.generatedField_0970.Scale))) > 0) & (decimal.Compare(x.y1, decimal.Add(CS_0024_003C_003E8__locals14._0024VB_0024Local_xPoint.Y, decimal.Divide(new decimal(CS_0024_003C_003E8__locals14._0024VB_0024Me.PointSnap_Delta), CS_0024_003C_003E8__locals14._0024VB_0024Me.generatedField_0970.Scale))) < 0)).FirstOrDefault()?.id ?? 0;
	}

	private clsSYS_TYPE.cSTR_Point generatedMethod_1010(Point P_0)
	{
		clsSYS_TYPE.cSTR_Point cSTR_Point = ieI23tBTIJ(P_0);
		decimal x = new decimal(GeneratedType_0117.eVDLf4lZbf(cSTR_Point.X, Snap_Size, false));
		decimal y = new decimal(GeneratedType_0117.eVDLf4lZbf(cSTR_Point.Y, Snap_Size, false));
		return new clsSYS_TYPE.cSTR_Point(x, y);
	}

	private ArrayList nhc2GjKBOF()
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

	private ArrayList generatedMethod_1011()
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
			arrayList.Add(generatedMethod_1008(cSTR_Point3));
			arrayList.Add(generatedMethod_1008(cSTR_Point5));
			arrayList.Add(generatedMethod_1008(cSTR_Point7));
			arrayList.Add(generatedMethod_1008(cSTR_Point8));
			arrayList.Add(generatedMethod_1008(cSTR_Point6));
			arrayList.Add(generatedMethod_1008(cSTR_Point4));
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
		kCS_DrawingObjectDataField_0971.Add_Line(cSTR_Line, xobject.layer);
		clsSYS_TYPE.cSTR_Point p2 = Helper_Math.Return_Point_In_Line(p, cSTR_Line.Get_P1(), decimal.Add(dim_foot, num));
		clsSYS_TYPE.cSTR_Point p3 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Line.Get_P2(), decimal.Add(dim_foot, num));
		kCS_DrawingObjectDataField_0971.Add_Line(p, p2, xobject.layer);
		kCS_DrawingObjectDataField_0971.Add_Line(cSTR_Point, p3, xobject.layer);
		decimal d2 = num;
		clsSYS_TYPE.cSTR_Point p4 = new clsSYS_TYPE.cSTR_Point(decimal.Add(cSTR_Line.X1, d2), cSTR_Line.Y1);
		clsSYS_TYPE.cSTR_Point p5 = Helper_Math.Return_Xoay_Diem(p4, cSTR_Line.Get_P1(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + Math.PI / 4.0));
		clsSYS_TYPE.cSTR_Point p6 = Helper_Math.Return_Xoay_Diem(p4, cSTR_Line.Get_P1(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + 3.9269908169872414));
		kCS_DrawingObjectDataField_0971.Add_Line(p5, p6, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
		clsSYS_TYPE.cSTR_Point p7 = new clsSYS_TYPE.cSTR_Point(decimal.Add(cSTR_Line.X2, d2), cSTR_Line.Y2);
		clsSYS_TYPE.cSTR_Point p8 = Helper_Math.Return_Xoay_Diem(p7, cSTR_Line.Get_P2(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + Math.PI / 4.0));
		clsSYS_TYPE.cSTR_Point p9 = Helper_Math.Return_Xoay_Diem(p7, cSTR_Line.Get_P2(), new decimal(Convert.ToDouble(cSTR_Line.Get_Anfa()) + 3.9269908169872414));
		kCS_DrawingObjectDataField_0971.Add_Line(p8, p9, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
		int num2 = Convert.ToInt32(Helper_Math.Return_Khoang_Cach(xobject.x1, xobject.y1, xobject.x2, xobject.y2));
		if (Operators.CompareString(xobject.label, "", TextCompare: false) != 0)
		{
			num2 = Conversions.ToInteger(xobject.label);
		}
		clsSYS_TYPE.cSTR_Point midPoint = cSTR_Line.Get_MidPoint();
		clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Offset_Point(cSTR_Line.Get_Anfa(), midPoint, delta);
		kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, Conversions.ToString(num2), text_height, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
	}

	public void Render_Unit_Rebar_Type1(clsSYS_TYPE.cSTR_DrawingObject xobject)
	{
		ArrayList arrayList = GeneratedType_0114.TEERX1vM5l(xobject.coors);
		if (arrayList.Count < 2)
		{
			return;
		}
		ArrayList arrayList2 = new ArrayList();
		arrayList2.Add(generatedMethod_1008((clsSYS_TYPE.cSTR_Point)arrayList[0]));
		checked
		{
			if (arrayList.Count == 2)
			{
				arrayList2.Add(generatedMethod_1008((clsSYS_TYPE.cSTR_Point)arrayList[1]));
			}
			else
			{
				int num = arrayList.Count - 2;
				for (int i = 1; i <= num; i++)
				{
					clsSYS_TYPE.cSTR_Point p = (clsSYS_TYPE.cSTR_Point)arrayList[i - 1];
					clsSYS_TYPE.cSTR_Point p2 = (clsSYS_TYPE.cSTR_Point)arrayList[i];
					clsSYS_TYPE.cSTR_Point p3 = (clsSYS_TYPE.cSTR_Point)arrayList[i + 1];
					clsSYS_TYPE.cSTR_Point cSTR_Point = Helper_Math.Return_Point_In_Line(p2, p, 15m);
					clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Point_In_Line(p2, p3, 15m);
					arrayList2.Add(generatedMethod_1008(cSTR_Point));
					arrayList2.Add(generatedMethod_1008(cSTR_Point2));
				}
				arrayList2.Add(generatedMethod_1008((clsSYS_TYPE.cSTR_Point)arrayList[arrayList.Count - 1]));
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
		kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point3.X, cSTR_Point3.Y, sTR_BAR_INFO.Get_to_ShowText(), num3, cSTR_Line.Get_Anfa(), text_alignment);
		clsSYS_TYPE.cSTR_Point cSTR_Point4 = Helper_Math.Return_Point_In_Line(cSTR_Point, cSTR_Point2, decimal.Negate(num3));
		kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point4.X, cSTR_Point4.Y, sTR_BAR_INFO.SH, num3, cSTR_Line.Get_Anfa(), clsSYS_TYPE.KCS_TextAlignment.MiddleCenter);
		kCS_DrawingObjectDataField_0971.Add_Circle(cSTR_Point4.X, cSTR_Point4.Y, num3, clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_CIRCLE);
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
			kCS_DrawingObjectDataField_0971.Add_Polyline(pArray, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
			switch (LeaderHeadType)
			{
			case clsSYS_TYPE.KCS_LeaderHeadType.Arrow:
			{
				decimal num = new decimal(Helper_KCSConfig.Get_DimExt(Convert.ToInt32(draw_scale)));
				clsSYS_TYPE.cSTR_Point p_source = Helper_Math.Return_Point_In_Line(cSTR_Point, p, num);
				clsSYS_TYPE.cSTR_Point p2 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point, p), p_source, decimal.Divide(num, 3m));
				clsSYS_TYPE.cSTR_Point cSTR_Point2 = Helper_Math.Return_Offset_Point(new clsSYS_TYPE.cSTR_Line(cSTR_Point, p), p_source, decimal.Divide(decimal.Negate(num), 3m));
				kCS_DrawingObjectDataField_0971.Add_Line(p2, cSTR_Point, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
				kCS_DrawingObjectDataField_0971.Add_Line(cSTR_Point2, cSTR_Point, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
				kCS_DrawingObjectDataField_0971.Add_Line(p2, cSTR_Point2, clsSYS_TYPE.KCS_DrawingObjectLayer.CHI);
				break;
			}
			case clsSYS_TYPE.KCS_LeaderHeadType.Stick:
				kCS_DrawingObjectDataField_0971.Add_Stick(cSTR_Point.X, cSTR_Point.Y, Convert.ToInt32(draw_scale));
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
			kCS_DrawingObjectDataField_0971.Add_Line(p3, p, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
			kCS_DrawingObjectDataField_0971.Add_Line(p4, p2, clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK);
			decimal anfa = cSTR_Line.Get_Anfa();
			if (Convert.ToDouble(anfa) < Math.PI / 4.0)
			{
				kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, anfa, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
				kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, anfa, clsSYS_TYPE.KCS_TextAlignment.BottomCenter);
			}
			else
			{
				kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point.X, cSTR_Point.Y, label, text_height, new decimal(Convert.ToDouble(anfa) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
				kCS_DrawingObjectDataField_0971.Add_Text(cSTR_Point2.X, cSTR_Point2.Y, label, text_height, new decimal(Convert.ToDouble(anfa) + Math.PI / 2.0), clsSYS_TYPE.KCS_TextAlignment.MiddleRight);
			}
		}
	}

	static ctrCanvas_v2()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool tsYfks6wvmEuEL903ikw()
	{
		return J3grGf6wF9h5ELpw1d4V == null;
	}

	internal static ctrCanvas_v2 DRo41G6wDgcdbJ0I1onu()
	{
		return J3grGf6wF9h5ELpw1d4V;
	}
}
