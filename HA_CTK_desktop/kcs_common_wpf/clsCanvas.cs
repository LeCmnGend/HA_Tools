using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DiQi0XRUYTYBTrpoNSs;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class clsCanvas
{
	public class CV_Object_Tag
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0890;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private int int32Field_0891;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private DoubleCollection doubleCollectionField_0892;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Brush brushField_0893;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_0894;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Brush brushField_0895;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool booleanField_0896;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0897;

		internal static CV_Object_Tag D97Lf776HA7SDY1WMHi2;

		public int object_id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0890;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0890 = value;
			}
		}

		public int object_type
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0891;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0891 = value;
			}
		}

		public DoubleCollection stroke_dash_array
		{
			[CompilerGenerated]
			get
			{
				return doubleCollectionField_0892;
			}
			[CompilerGenerated]
			set
			{
				doubleCollectionField_0892 = value;
			}
		}

		public Brush border_color
		{
			[CompilerGenerated]
			get
			{
				return brushField_0893;
			}
			[CompilerGenerated]
			set
			{
				brushField_0893 = value;
			}
		}

		public int border_thickness
		{
			[CompilerGenerated]
			get
			{
				return int32Field_0894;
			}
			[CompilerGenerated]
			set
			{
				int32Field_0894 = value;
			}
		}

		public Brush background_color
		{
			[CompilerGenerated]
			get
			{
				return brushField_0895;
			}
			[CompilerGenerated]
			set
			{
				brushField_0895 = value;
			}
		}

		public bool is_filled
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0896;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0896 = value;
			}
		}

		public string xdata
		{
			[CompilerGenerated]
			get
			{
				return stringField_0897;
			}
			[CompilerGenerated]
			set
			{
				stringField_0897 = value;
			}
		}

		public CV_Object_Tag()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			stroke_dash_array = new DoubleCollection(new double[0]);
			xdata = "";
		}

		public object Compare(CV_Object_Tag xObject)
		{
			if (!((object_id == xObject.object_id) & (object_type == xObject.object_type)))
			{
				return false;
			}
			return true;
		}

		public void Copy_from(CV_Object_Tag xobject)
		{
			CV_Object_Tag cV_Object_Tag = xobject;
			stroke_dash_array = cV_Object_Tag.stroke_dash_array;
			border_color = cV_Object_Tag.border_color;
			border_thickness = cV_Object_Tag.border_thickness;
			background_color = cV_Object_Tag.background_color;
			cV_Object_Tag = null;
		}

		static CV_Object_Tag()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool tSGuYM768jRRA40gAKdV()
		{
			return D97Lf776HA7SDY1WMHi2 == null;
		}

		internal static CV_Object_Tag iRKUIp76OCLOi0h3B4WW()
		{
			return D97Lf776HA7SDY1WMHi2;
		}
	}

	public static ArrayList SYS_SELECTED_LIST;

	public const int SYS_SELECTION_TOLERANCE = 10;

	public static ArrayList SYS_PREVIEW_LIST;

	public static ArrayList SYS_HIT_RESULT_LIST;

	public const int SYS_ID_TEXT_Alignment_01_Left = 1;

	public const int SYS_ID_TEXT_Alignment_02_Middle = 2;

	public const int SYS_ID_TEXT_Alignment_03_Right = 3;

	public const int SYS_ID_TEXT_Alignment_12_Middle_Center = 12;

	private const decimal decimalField_0889 = 1.25m;

	internal static clsCanvas tpr7Y26reOS7FvTn7jjx;

	static clsCanvas()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_SELECTED_LIST = new ArrayList();
		SYS_PREVIEW_LIST = new ArrayList();
		SYS_HIT_RESULT_LIST = new ArrayList();
		// Constant already initialized at declaration.
	}

	public clsCanvas()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static TextBlock CV_Add_Text(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false, decimal anfa = 0m)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = height;
		textBlock.Foreground = xtag.border_color;
		textBlock.FontFamily = new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604));
		textBlock.HorizontalAlignment = HorizontalAlignment.Left;
		textBlock.Text = content;
		textBlock.Tag = xtag;
		TextBlock textBlock2 = textBlock;
		if (isBold)
		{
			textBlock2.FontWeight = FontWeights.Bold;
		}
		if (decimal.Compare(anfa, 0m) != 0)
		{
		}
		Canvas.SetLeft(textBlock2, X1);
		Canvas.SetTop(textBlock2, Y1);
		myCanvas.Children.Add(textBlock2);
		return textBlock2;
	}

	public static TextBlock CV_Add_Text_R(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		double width = formattedText.Width;
		X1 -= width;
		return CV_Add_Text(myCanvas, X1, Y1, content, xtag, height, isBold);
	}

	public static TextBlock CV_Add_Text_RC(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		double width = formattedText.Width;
		X1 -= width;
		Y1 -= formattedText.Height / 2.0;
		return CV_Add_Text(myCanvas, X1, Y1, content, xtag, height, isBold);
	}

	public static TextBlock CV_Add_Text_M(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false, decimal anfa = 0m)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		double width = formattedText.Width;
		X1 -= width / 2.0 * Math.Cos(Convert.ToDouble(anfa));
		Y1 += width / 2.0 * Math.Sin(Convert.ToDouble(anfa));
		return CV_Add_Text(myCanvas, X1, Y1, content, xtag, height, isBold, anfa);
	}

	public static TextBlock CV_Add_Text_MC(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		double width = formattedText.Width;
		X1 -= width / 2.0;
		Y1 -= formattedText.Height / 2.0;
		return CV_Add_Text(myCanvas, X1, Y1, content, xtag, height, isBold);
	}

	public static TextBlock CV_Add_Text_LC(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		Y1 -= formattedText.Height / 2.0;
		return CV_Add_Text(myCanvas, X1, Y1, content, xtag, height, isBold);
	}

	public static Point CV_Get_Text_Width_Height(string content, double height)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		return new Point(formattedText.Width, formattedText.Height);
	}

	public static TextBlock CV_Add_Text_byBottom(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false, decimal anfa = 0m)
	{
		TextBlock textBlock = new TextBlock();
		textBlock.FontSize = height;
		textBlock.Foreground = xtag.border_color;
		textBlock.FontFamily = new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604));
		textBlock.HorizontalAlignment = HorizontalAlignment.Left;
		textBlock.Text = content;
		textBlock.Tag = xtag;
		TextBlock textBlock2 = textBlock;
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		if (isBold)
		{
			textBlock2.FontWeight = FontWeights.Bold;
		}
		if (decimal.Compare(anfa, 0m) != 0)
		{
			textBlock2.RenderTransform = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))));
		}
		double num = formattedText.Height / 1.25;
		X1 -= num * Math.Sin(Convert.ToDouble(anfa));
		Y1 -= num * Math.Cos(Convert.ToDouble(anfa));
		Canvas.SetLeft(textBlock2, X1);
		Canvas.SetTop(textBlock2, Y1);
		myCanvas.Children.Add(textBlock2);
		return textBlock2;
	}

	public static TextBlock CV_Add_Text_M_byBottom(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false, decimal anfa = 0m)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		double width = formattedText.Width;
		X1 -= width / 2.0 * Math.Cos(Convert.ToDouble(anfa));
		Y1 += width / 2.0 * Math.Sin(Convert.ToDouble(anfa));
		return CV_Add_Text_byBottom(myCanvas, X1, Y1, content, xtag, height, isBold, anfa);
	}

	public static TextBlock CV_Add_Text_MC_byBottom(Canvas myCanvas, double X1, double Y1, string content, CV_Object_Tag xtag, double height, bool isBold = false, decimal anfa = 0m)
	{
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		double width = formattedText.Width;
		double num = formattedText.Height / 1.5625;
		X1 -= width / 2.0 * Math.Cos(Convert.ToDouble(anfa)) - num / 2.0 * Math.Sin(Convert.ToDouble(anfa));
		Y1 += width / 2.0 * Math.Sin(Convert.ToDouble(anfa)) + num / 2.0 * Math.Cos(Convert.ToDouble(anfa));
		return CV_Add_Text_byBottom(myCanvas, X1, Y1, content, xtag, height, isBold, anfa);
	}

	public static Line CV_Add_Line(Canvas myCanvas, double X1, double Y1, double X2, double Y2, CV_Object_Tag xtag)
	{
		if ((X1 == X2) & (Y1 == Y2))
		{
			return new Line();
		}
		Line line = new Line();
		line.StrokeThickness = xtag.border_thickness;
		line.Stroke = xtag.border_color;
		line.StrokeDashArray = xtag.stroke_dash_array;
		line.SnapsToDevicePixels = true;
		line.X1 = X1;
		line.Y1 = Y1;
		line.X2 = X2;
		line.Y2 = Y2;
		line.Tag = xtag;
		myCanvas.Children.Add(line);
		return line;
	}

	public static Rectangle CV_Add_FilledRectangle(Canvas myCanvas, double X1, double Y1, double X2, double Y2, CV_Object_Tag xtag, double radiusX = 0.0, double radiusY = 0.0)
	{
		xtag.is_filled = true;
		Rectangle rectangle = new Rectangle();
		rectangle.StrokeThickness = xtag.border_thickness;
		rectangle.Stroke = xtag.border_color;
		rectangle.Fill = xtag.background_color;
		rectangle.SnapsToDevicePixels = true;
		rectangle.RadiusX = radiusX;
		rectangle.RadiusY = radiusY;
		rectangle.Tag = xtag;
		Canvas.SetLeft(rectangle, Math.Min(X1, X2));
		Canvas.SetTop(rectangle, Math.Min(Y1, Y2));
		rectangle.Width = Math.Abs(X1 - X2);
		rectangle.Height = Math.Abs(Y1 - Y2);
		myCanvas.Children.Add(rectangle);
		return rectangle;
	}

	public static Ellipse CV_Add_Circle(Canvas myCanvas, double X1, double Y1, double R, CV_Object_Tag xtag)
	{
		Ellipse ellipse = new Ellipse();
		ellipse.StrokeThickness = xtag.border_thickness;
		ellipse.Stroke = xtag.border_color;
		ellipse.SnapsToDevicePixels = true;
		Canvas.SetLeft(ellipse, X1 - R);
		Canvas.SetTop(ellipse, Y1 - R);
		ellipse.Width = 2.0 * R;
		ellipse.Height = 2.0 * R;
		ellipse.StrokeDashArray = xtag.stroke_dash_array;
		ellipse.Tag = xtag;
		myCanvas.Children.Add(ellipse);
		return ellipse;
	}

	public static Image CV_Add_Image(Canvas myCanvas, string image_link, int width, int height, double X_left, double Y_top, CV_Object_Tag xtag)
	{
		Image image = new Image();
		image.Width = width;
		image.Height = height;
		image.Source = new BitmapImage(new Uri(image_link, UriKind.Relative));
		image.Stretch = Stretch.UniformToFill;
		image.Tag = xtag;
		Image image2 = image;
		RenderOptions.SetBitmapScalingMode(image2, BitmapScalingMode.HighQuality);
		RenderOptions.SetEdgeMode(image2, EdgeMode.Aliased);
		Canvas.SetLeft(image2, X_left);
		Canvas.SetTop(image2, Y_top);
		myCanvas.Children.Add(image2);
		return image2;
	}

	public static Image CV_Add_Image_Avatar(Canvas myCanvas, string image_link, int width, int height, double X_left, double Y_top, CV_Object_Tag xtag, string name = "")
	{
		RadialGradientBrush radialGradientBrush = new RadialGradientBrush();
		radialGradientBrush.Center = new Point(0.5, 0.5);
		radialGradientBrush.GradientOrigin = new Point(0.5, 0.5);
		radialGradientBrush.RadiusX = 0.5;
		radialGradientBrush.RadiusY = 0.5;
		radialGradientBrush.GradientStops.Add(new GradientStop
		{
			Offset = 0.99,
			Color = Colors.White
		});
		radialGradientBrush.GradientStops.Add(new GradientStop
		{
			Offset = 1.0,
			Color = Colors.Transparent
		});
		Image image = new Image();
		image.Width = width;
		image.Height = height;
		image.Source = new BitmapImage(new Uri(image_link));
		image.Stretch = Stretch.UniformToFill;
		image.Tag = xtag;
		image.OpacityMask = radialGradientBrush;
		image.ToolTip = name;
		Image image2 = image;
		RenderOptions.SetBitmapScalingMode(image2, BitmapScalingMode.HighQuality);
		RenderOptions.SetEdgeMode(image2, EdgeMode.Aliased);
		Border border = new Border();
		border.Width = width;
		border.Height = height;
		border.CornerRadius = new CornerRadius(14.0);
		border.BorderThickness = new Thickness(2.0);
		border.BorderBrush = Brushes.White;
		border.Background = (Brush)Application.Current.FindResource(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32100));
		border.Tag = xtag;
		Border border2 = border;
		if (Operators.CompareString(name, "", TextCompare: false) != 0)
		{
			TextBlock textBlock = new TextBlock();
			textBlock.HorizontalAlignment = HorizontalAlignment.Center;
			textBlock.VerticalAlignment = VerticalAlignment.Center;
			textBlock.FontSize = (double)height / 2.0;
			textBlock.FontWeight = FontWeights.Bold;
			textBlock.Text = Helper_Func.Get_Avatar_Name(name);
			textBlock.Foreground = (Brush)Application.Current.FindResource(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32146));
			TextBlock child = textBlock;
			border2.Child = child;
		}
		Canvas.SetLeft(border2, X_left);
		Canvas.SetTop(border2, Y_top);
		myCanvas.Children.Add(border2);
		Canvas.SetLeft(image2, X_left);
		Canvas.SetTop(image2, Y_top);
		myCanvas.Children.Add(image2);
		return image2;
	}

	public static Grid CV_Add_Grid(Canvas myCanvas, double X1, double Y1, double xWidth, double xHeight)
	{
		Grid grid = new Grid
		{
			Width = xWidth,
			Height = xHeight
		};
		Canvas.SetLeft(grid, X1);
		Canvas.SetTop(grid, Y1);
		myCanvas.Children.Add(grid);
		return grid;
	}

	public static void CV_ChangeColor(object item, CV_Object_Tag xTag)
	{
		Type baseType = item.GetType().BaseType;
		if (baseType == typeof(Shape))
		{
			NewLateBinding.LateSet(item, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32182), new object[1] { xTag.border_color }, null, null);
			if (xTag.is_filled)
			{
				NewLateBinding.LateSet(item, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32198), new object[1] { xTag.background_color }, null, null);
			}
		}
		else if (baseType == typeof(Decorator))
		{
			((Border)item).Background = xTag.background_color;
		}
		else
		{
			if (!(baseType == typeof(FrameworkElement)))
			{
				return;
			}
			Type type = item.GetType();
			if (!(type == typeof(TextBlock)))
			{
				if (type == typeof(Border))
				{
					((Border)item).Background = xTag.background_color;
				}
			}
			else
			{
				((TextBlock)item).Foreground = xTag.border_color;
			}
		}
	}

	internal static bool zsHjVh6r1uSbWZCxg1JZ()
	{
		return tpr7Y26reOS7FvTn7jjx == null;
	}

	internal static clsCanvas Ygx5eQ6rqRnVIMpqVuuJ()
	{
		return tpr7Y26reOS7FvTn7jjx;
	}
}
