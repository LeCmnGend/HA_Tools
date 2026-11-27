using System;
using System.Collections;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DiQi0XRUYTYBTrpoNSs;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

public class clsCanvas_v2
{
	public struct STR_Canvas_Tag
	{
		public int object_id;

		public int object_type;

		public DoubleCollection stroke_dash_array;

		public Brush border_color;

		public int border_thickness;

		public Brush background_color;

		public bool is_filled;

		public bool is_ForSelectObject;

		public string xdata;

		internal static object udruRI764UVjoHntGBCL;

		public void Copy_from(STR_Canvas_Tag xobject)
		{
			stroke_dash_array = xobject.stroke_dash_array;
			border_color = xobject.border_color;
			border_thickness = xobject.border_thickness;
			background_color = xobject.background_color;
		}

		static STR_Canvas_Tag()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool Imq6cS76l5G9PfL3mo5E()
		{
			return udruRI764UVjoHntGBCL == null;
		}

		internal static object sfLGRt76yQHEuXY3GFOj()
		{
			return udruRI764UVjoHntGBCL;
		}
	}

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SelectionPreview;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SelectedObject;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Grid;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_KhongIn;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Border;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hidden;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hatch;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hatch_Column;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Dim;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CHI;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Mute;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Text;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_DimStick;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SSD;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_SSD_Hidden;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel_Hidden;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel_Finish;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Stirrup;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Concrete_Region;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Hollow_Region;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_Steel_SNODE;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CheckRed;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CheckGreen;

	public static STR_Canvas_Tag SYS_CANVAS_LAYER_CheckGray;

	private static decimal decimalField_0898;

	private static decimal decimalField_0899;

	private static decimal decimalField_0900;

	private static decimal COVxwHfnfi;

	private static clsCanvas_v2 QDjyKp6roicjXV9FnYnf;

	static clsCanvas_v2()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_CANVAS_LAYER_SelectionPreview = default;
		SYS_CANVAS_LAYER_SelectionPreview.border_color = Brushes.Magenta;
		SYS_CANVAS_LAYER_SelectionPreview.border_thickness = 1;
		SYS_CANVAS_LAYER_SelectionPreview.background_color = Brushes.LightPink;
		SYS_CANVAS_LAYER_SelectionPreview.stroke_dash_array = new DoubleCollection(new double[2] { 5.0, 3.0 });
		SYS_CANVAS_LAYER_SelectedObject = default;
		SYS_CANVAS_LAYER_SelectedObject.border_color = Brushes.Maroon;
		SYS_CANVAS_LAYER_SelectedObject.border_thickness = 1;
		SYS_CANVAS_LAYER_SelectedObject.background_color = Brushes.LightGreen;
		SYS_CANVAS_LAYER_SelectedObject.is_filled = true;
		SYS_CANVAS_LAYER_Grid = default;
		SYS_CANVAS_LAYER_Grid.stroke_dash_array = new DoubleCollection(new double[4] { 10.0, 4.0, 4.0, 4.0 });
		SYS_CANVAS_LAYER_Grid.border_color = Brushes.DimGray;
		SYS_CANVAS_LAYER_Grid.border_thickness = 1;
		SYS_CANVAS_LAYER_KhongIn = default;
		SYS_CANVAS_LAYER_KhongIn.border_color = Brushes.LightGray;
		SYS_CANVAS_LAYER_KhongIn.border_thickness = 0;
		SYS_CANVAS_LAYER_Border = default;
		SYS_CANVAS_LAYER_Border.border_color = Brushes.Black;
		SYS_CANVAS_LAYER_Border.border_thickness = 2;
		SYS_CANVAS_LAYER_Hidden = default;
		SYS_CANVAS_LAYER_Hidden.border_color = Brushes.Black;
		SYS_CANVAS_LAYER_Hidden.border_thickness = 1;
		SYS_CANVAS_LAYER_Hidden.stroke_dash_array = new DoubleCollection(new double[2] { 5.0, 3.0 });
		SYS_CANVAS_LAYER_Hatch = default;
		SYS_CANVAS_LAYER_Hatch.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_Hatch.background_color = new SolidColorBrush(Color.FromArgb(168, byte.MaxValue, 235, 205));
		SYS_CANVAS_LAYER_Hatch.border_thickness = 0;
		SYS_CANVAS_LAYER_Hatch_Column = default;
		SYS_CANVAS_LAYER_Hatch_Column.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_Hatch_Column.background_color = new SolidColorBrush(Color.FromRgb(230, 230, 230));
		SYS_CANVAS_LAYER_Hatch_Column.border_thickness = 0;
		SYS_CANVAS_LAYER_Dim = default;
		SYS_CANVAS_LAYER_Dim.border_color = new SolidColorBrush(Color.FromRgb(33, 33, 33));
		SYS_CANVAS_LAYER_Dim.border_thickness = 1;
		SYS_CANVAS_LAYER_CHI = default;
		SYS_CANVAS_LAYER_CHI.border_color = new SolidColorBrush(Color.FromRgb(33, 33, 33));
		SYS_CANVAS_LAYER_CHI.border_thickness = 1;
		SYS_CANVAS_LAYER_Mute = default;
		SYS_CANVAS_LAYER_Mute.border_color = new SolidColorBrush(Color.FromRgb(230, 230, 230));
		SYS_CANVAS_LAYER_Mute.border_thickness = 1;
		SYS_CANVAS_LAYER_Text = default;
		SYS_CANVAS_LAYER_Text.border_color = new SolidColorBrush(Color.FromRgb(33, 33, 33));
		SYS_CANVAS_LAYER_Text.border_thickness = 1;
		SYS_CANVAS_LAYER_DimStick = default;
		SYS_CANVAS_LAYER_DimStick.border_color = new SolidColorBrush(Color.FromRgb(33, 33, 33));
		SYS_CANVAS_LAYER_DimStick.border_thickness = 2;
		SYS_CANVAS_LAYER_SSD = default;
		SYS_CANVAS_LAYER_SSD.border_color = Brushes.Red;
		SYS_CANVAS_LAYER_SSD.border_thickness = 1;
		SYS_CANVAS_LAYER_SSD.background_color = Brushes.Gray;
		SYS_CANVAS_LAYER_SSD_Hidden = default;
		SYS_CANVAS_LAYER_SSD_Hidden.border_color = Brushes.LightPink;
		SYS_CANVAS_LAYER_SSD_Hidden.border_thickness = 1;
		SYS_CANVAS_LAYER_Steel = default;
		SYS_CANVAS_LAYER_Steel.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_Steel.background_color = Brushes.LightBlue;
		SYS_CANVAS_LAYER_Steel.border_thickness = 3;
		SYS_CANVAS_LAYER_Steel_Hidden = default;
		SYS_CANVAS_LAYER_Steel_Hidden.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_Steel_Hidden.border_thickness = 3;
		SYS_CANVAS_LAYER_Steel_Hidden.stroke_dash_array = new DoubleCollection(new double[2] { 5.0, 3.0 });
		SYS_CANVAS_LAYER_Steel_Finish = default;
		SYS_CANVAS_LAYER_Steel_Finish.border_color = Brushes.Magenta;
		SYS_CANVAS_LAYER_Steel_Finish.border_thickness = 1;
		SYS_CANVAS_LAYER_Stirrup = default;
		SYS_CANVAS_LAYER_Stirrup.border_color = Brushes.DarkOrange;
		SYS_CANVAS_LAYER_Stirrup.border_thickness = 3;
		SYS_CANVAS_LAYER_Concrete_Region = default;
		SYS_CANVAS_LAYER_Concrete_Region.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_Concrete_Region.background_color = new SolidColorBrush(Color.FromArgb(168, byte.MaxValue, 235, 205));
		SYS_CANVAS_LAYER_Concrete_Region.border_thickness = 0;
		SYS_CANVAS_LAYER_Hollow_Region = default;
		SYS_CANVAS_LAYER_Hollow_Region.border_color = Brushes.Black;
		SYS_CANVAS_LAYER_Hollow_Region.background_color = Brushes.WhiteSmoke;
		SYS_CANVAS_LAYER_Hollow_Region.border_thickness = 2;
		SYS_CANVAS_LAYER_Steel_SNODE = default;
		SYS_CANVAS_LAYER_Steel_SNODE.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_Steel_SNODE.background_color = new SolidColorBrush(Color.FromArgb(168, 0, 0, 139));
		SYS_CANVAS_LAYER_Steel_SNODE.border_thickness = 3;
		SYS_CANVAS_LAYER_CheckRed = default;
		SYS_CANVAS_LAYER_CheckRed.border_color = Brushes.Red;
		SYS_CANVAS_LAYER_CheckRed.border_thickness = 3;
		SYS_CANVAS_LAYER_CheckGreen = default;
		SYS_CANVAS_LAYER_CheckGreen.border_color = Brushes.Blue;
		SYS_CANVAS_LAYER_CheckGreen.border_thickness = 3;
		SYS_CANVAS_LAYER_CheckGray = default;
		SYS_CANVAS_LAYER_CheckGray.border_color = Brushes.DimGray;
		SYS_CANVAS_LAYER_CheckGray.border_thickness = 3;
		decimalField_0898 = 1.25m;
		decimalField_0899 = 0.18m;
		decimalField_0900 = 0.62m;
		COVxwHfnfi = 0.2m;
	}

	public clsCanvas_v2()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static STR_Canvas_Tag Get_CanvasTag_by_Layer(clsSYS_TYPE.KCS_DrawingObjectLayer xLayer)
	{
		STR_Canvas_Tag sTR_Canvas_Tag = default;
		sTR_Canvas_Tag = SYS_CANVAS_LAYER_Grid;
		switch (xLayer)
		{
		case clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Red:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_CheckRed;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Green:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_CheckGreen;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.Color_Gray:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_CheckGray;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Grid;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS_CIRCLE:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_CHI;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.BORDER:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Border;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.Concrete_Region:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Concrete_Region;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.Hollow_Region:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hollow_Region;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.DIM:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Dim;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.DIM_STICK:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_DimStick;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.HATCH:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hatch;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.HATCH_COLUMN:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hatch_Column;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.HIDDEN:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Hidden;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.KHONG_IN:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_KhongIn;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.Mute:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Mute;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.CHI:
		case clsSYS_TYPE.KCS_DrawingObjectLayer.SOTHEP_CIRCLE:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_CHI;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.SSD:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_SSD;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.SSD_HIDDEN:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_SSD_Hidden;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Steel;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL_HIDDEN:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Steel_Hidden;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.STEEL_SNODE:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Steel_SNODE;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.STIRRUP:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Stirrup;
			break;
		case clsSYS_TYPE.KCS_DrawingObjectLayer.AXIS_LABEL:
		case clsSYS_TYPE.KCS_DrawingObjectLayer.TEXT:
			sTR_Canvas_Tag = SYS_CANVAS_LAYER_Text;
			break;
		}
		return sTR_Canvas_Tag;
	}

	public static TextBlock Canvas_Add_Text(Canvas myCanvas, double X1, double Y1, string content, double height, clsSYS_TYPE.KCS_TextAlignment text_alignment, STR_Canvas_Tag xtag, bool isBold = false, decimal anfa = 0m, decimal width_factor = 1m)
	{
		content = content.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(8046), Conversions.ToString(Strings.Chr(216)));
		content = content.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32210), Conversions.ToString(Strings.Chr(216)));
		bool flag = false;
		if (content.Contains(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32220)) | content.Contains(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32230)))
		{
			content = content.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32220), "");
			content = content.Replace(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32230), "");
			flag = true;
		}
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
		if (flag)
		{
			textBlock2.TextDecorations = TextDecorations.Underline;
		}
		FormattedText formattedText = new FormattedText(content, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), height, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		decimalField_0898 = 1.22m;
		decimalField_0899 = 0.18m;
		COVxwHfnfi = 0.2m;
		double num = formattedText.Width;
		double height2 = formattedText.Height;
		TransformGroup transformGroup = new TransformGroup();
		if ((decimal.Compare(width_factor, 0m) != 0) & (decimal.Compare(width_factor, 1m) != 0))
		{
			ScaleTransform value = new ScaleTransform(Convert.ToDouble(width_factor), 1.0);
			transformGroup.Children.Add(value);
			num *= Convert.ToDouble(width_factor);
		}
		switch (text_alignment)
		{
		case clsSYS_TYPE.KCS_TextAlignment.TopCenter:
			X1 -= num / 2.0;
			Y1 -= height2 * Convert.ToDouble(decimalField_0899);
			if (decimal.Compare(anfa, 0m) != 0)
			{
				RotateTransform value5 = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))), num / 2.0, height2 * Convert.ToDouble(decimalField_0899));
				transformGroup.Children.Add(value5);
			}
			break;
		case clsSYS_TYPE.KCS_TextAlignment.TopLeft:
			Y1 -= height2 * Convert.ToDouble(decimalField_0899);
			if (decimal.Compare(anfa, 0m) != 0)
			{
				RotateTransform value7 = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))), 0.0, height2 * Convert.ToDouble(decimalField_0899));
				transformGroup.Children.Add(value7);
			}
			break;
		case clsSYS_TYPE.KCS_TextAlignment.MiddleCenter:
			X1 -= num / 2.0;
			Y1 -= height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimal.Divide(decimalField_0900, 2m)));
			if (decimal.Compare(anfa, 0m) != 0)
			{
				RotateTransform value3 = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))), num / 2.0, height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimal.Divide(decimalField_0900, 2m))));
				transformGroup.Children.Add(value3);
			}
			break;
		case clsSYS_TYPE.KCS_TextAlignment.BottomLeft:
			Y1 -= height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimalField_0900));
			if (decimal.Compare(anfa, 0m) != 0)
			{
				RotateTransform value6 = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))), 0.0, height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimalField_0900)));
				transformGroup.Children.Add(value6);
			}
			break;
		case clsSYS_TYPE.KCS_TextAlignment.BottomCenter:
			X1 -= num / 2.0;
			Y1 -= height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimalField_0900));
			if (decimal.Compare(anfa, 0m) != 0)
			{
				RotateTransform value4 = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))), num / 2.0, height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimalField_0900)));
				transformGroup.Children.Add(value4);
			}
			break;
		case clsSYS_TYPE.KCS_TextAlignment.BottomRight:
			X1 -= num;
			Y1 -= height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimalField_0900));
			if (decimal.Compare(anfa, 0m) != 0)
			{
				RotateTransform value2 = new RotateTransform(Convert.ToDouble(decimal.Negate(GeneratedType_0115.Q8nLFvINNX(anfa))), num, height2 * Convert.ToDouble(decimal.Add(decimalField_0899, decimalField_0900)));
				transformGroup.Children.Add(value2);
			}
			break;
		}
		if (transformGroup.Children.Count > 0)
		{
			textBlock2.RenderTransform = transformGroup;
		}
		Canvas.SetLeft(textBlock2, X1);
		Canvas.SetTop(textBlock2, Y1);
		myCanvas.Children.Add(textBlock2);
		return textBlock2;
	}

	public static clsSYS_TYPE.cSTR_Point Canvas_Get_TextSize(TextBlock txtBlock)
	{
		FormattedText formattedText = new FormattedText(txtBlock.Text, CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25604)), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), txtBlock.FontSize, Brushes.Black, new NumberSubstitution(), VisualTreeHelper.GetDpi(new TextBlock()).PixelsPerDip);
		return new clsSYS_TYPE.cSTR_Point(new decimal(formattedText.Width), new decimal(formattedText.Height));
	}

	public static Line Canvas_Add_Line(Canvas myCanvas, double X1, double Y1, double X2, double Y2, STR_Canvas_Tag xtag)
	{
		if (!((X1 == X2) & (Y1 == Y2)))
		{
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
		return new Line();
	}

	public static Line Canvas_Add_Line(Canvas myCanvas, clsSYS_TYPE.cSTR_Line xline, STR_Canvas_Tag xtag)
	{
		return Canvas_Add_Line(myCanvas, Convert.ToDouble(xline.X1), Convert.ToDouble(xline.Y1), Convert.ToDouble(xline.X2), Convert.ToDouble(xline.Y2), xtag);
	}

	public static Line Canvas_Add_Line(Canvas myCanvas, clsSYS_TYPE.cSTR_Point P1, clsSYS_TYPE.cSTR_Point P2, STR_Canvas_Tag xtag)
	{
		return Canvas_Add_Line(myCanvas, Convert.ToDouble(P1.X), Convert.ToDouble(P1.Y), Convert.ToDouble(P2.X), Convert.ToDouble(P2.Y), xtag);
	}

	public static Rectangle Canvas_Add_Rectangle(Canvas myCanvas, double X1, double Y1, double X2, double Y2, STR_Canvas_Tag xtag, bool isFilled, double radiusX = 0.0, double radiusY = 0.0)
	{
		xtag.is_filled = isFilled;
		Rectangle rectangle = new Rectangle();
		rectangle.StrokeThickness = xtag.border_thickness;
		rectangle.Stroke = xtag.border_color;
		if (isFilled)
		{
			rectangle.Fill = xtag.background_color;
		}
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

	public static Ellipse Canvas_Add_Circle(Canvas myCanvas, double X1, double Y1, double R, STR_Canvas_Tag xtag, bool isFilled)
	{
		xtag.is_filled = isFilled;
		Ellipse ellipse = new Ellipse();
		ellipse.StrokeThickness = xtag.border_thickness;
		ellipse.Stroke = xtag.border_color;
		if (isFilled)
		{
			ellipse.Fill = xtag.background_color;
		}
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

	public static Path Canvas_Add_ARC(Canvas myCanvas, double X, double Y, double R, decimal startAngle, decimal endAngle, STR_Canvas_Tag xtag, bool isAngleInRadians = true)
	{
		decimal num;
		decimal num2;
		decimal d;
		decimal d2;
		if (isAngleInRadians)
		{
			num = startAngle;
			num2 = endAngle;
			d = GeneratedType_0115.ouyLy3fM2P(num);
			d2 = GeneratedType_0115.ouyLy3fM2P(num2);
		}
		else
		{
			num = GeneratedType_0115.ouyLy3fM2P(startAngle);
			num2 = GeneratedType_0115.ouyLy3fM2P(endAngle);
			d = startAngle;
			d2 = endAngle;
		}
		Point startPoint = new Point(X + R * Math.Cos(Convert.ToDouble(num)), Y - R * Math.Sin(Convert.ToDouble(num)));
		Point point = new Point(X + R * Math.Cos(Convert.ToDouble(num2)), Y - R * Math.Sin(Convert.ToDouble(num2)));
		ArcSegment value = new ArcSegment
		{
			Point = point,
			Size = new Size(R, R),
			SweepDirection = SweepDirection.Counterclockwise,
			IsLargeArc = (decimal.Compare(decimal.Subtract(d2, d), 180m) > 0)
		};
		PathFigure pathFigure = new PathFigure();
		pathFigure.StartPoint = startPoint;
		pathFigure.Segments = new PathSegmentCollection { value };
		PathFigure value2 = pathFigure;
		PathGeometry data = new PathGeometry
		{
			Figures = new PathFigureCollection { value2 }
		};
		Path path = new Path();
		path.Stroke = xtag.border_color;
		path.StrokeThickness = xtag.border_thickness;
		path.Data = data;
		path.Tag = xtag;
		Path path2 = path;
		myCanvas.Children.Add(path2);
		return path2;
	}

	public static Polyline Canvas_Add_Polyline(Canvas myCanvas, ArrayList point_array, bool isClosed, STR_Canvas_Tag xtag)
	{
		Polyline polyline = new Polyline();
		polyline.StrokeThickness = xtag.border_thickness;
		polyline.Stroke = xtag.border_color;
		polyline.StrokeDashArray = xtag.stroke_dash_array;
		polyline.SnapsToDevicePixels = true;
		PointCollection pointCollection = new PointCollection();
		foreach (clsSYS_TYPE.cSTR_Point item in point_array)
		{
			pointCollection.Add(new Point(Convert.ToDouble(item.X), Convert.ToDouble(item.Y)));
		}
		if (isClosed)
		{
			pointCollection.Add(pointCollection[0]);
		}
		polyline.Points = pointCollection;
		polyline.Tag = xtag;
		myCanvas.Children.Add(polyline);
		return polyline;
	}

	public static Polygon Canvas_Add_Polygon(Canvas myCanvas, ArrayList point_array, STR_Canvas_Tag xtag, bool isFilled)
	{
		xtag.is_filled = isFilled;
		Polygon polygon = new Polygon();
		polygon.StrokeThickness = xtag.border_thickness;
		polygon.Stroke = xtag.border_color;
		polygon.StrokeDashArray = xtag.stroke_dash_array;
		if (isFilled)
		{
			polygon.Fill = xtag.background_color;
		}
		polygon.SnapsToDevicePixels = true;
		PointCollection pointCollection = new PointCollection();
		foreach (clsSYS_TYPE.cSTR_Point item in point_array)
		{
			pointCollection.Add(new Point(Convert.ToDouble(item.X), Convert.ToDouble(item.Y)));
		}
		polygon.Points = pointCollection;
		polygon.Tag = xtag;
		myCanvas.Children.Add(polygon);
		return polygon;
	}

	public static Grid Canvas_Add_GridObject(Canvas myCanvas, double X1, double Y1, double xWidth, double xHeight)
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

	public static Image Canvas_Add_Image(Canvas myCanvas, string image_link, int width, int height, double X_left, double Y_top, STR_Canvas_Tag xtag)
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

	public static Image Canvas_Add_Image_Avatar(Canvas myCanvas, string image_link, int width, int height, double X_left, double Y_top, STR_Canvas_Tag xtag, string name = "")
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

	public static void Canvas_ChangeColor(object item, STR_Canvas_Tag xTag)
	{
		Type baseType = item.GetType().BaseType;
		if (!(baseType == typeof(Shape)))
		{
			if (baseType == typeof(Decorator))
			{
				((Border)item).Background = xTag.background_color;
			}
			else if (baseType == typeof(FrameworkElement))
			{
				Type type = item.GetType();
				if (type == typeof(TextBlock))
				{
					((TextBlock)item).Foreground = xTag.border_color;
				}
				else if (type == typeof(Border))
				{
					((Border)item).Background = xTag.background_color;
				}
			}
		}
		else
		{
			NewLateBinding.LateSet(item, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32182), new object[1] { xTag.border_color }, null, null);
			NewLateBinding.LateSet(item, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32240), new object[1] { xTag.stroke_dash_array }, null, null);
			if (xTag.is_filled)
			{
				NewLateBinding.LateSet(item, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(32198), new object[1] { xTag.background_color }, null, null);
			}
		}
	}

	internal static bool f405616rfDON1NNhb2eF()
	{
		return QDjyKp6roicjXV9FnYnf == null;
	}

	internal static clsCanvas_v2 nv9PWS6ruUfAaHSiDZr2()
	{
		return QDjyKp6roicjXV9FnYnf;
	}
}
