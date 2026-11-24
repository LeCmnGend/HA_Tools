using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class clsFunc_GRAPH
{
	public class cSTR_Graph_2D
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0902;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0903;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0904;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal tDVSqq2TBP;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0905;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0906;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0907;

		internal static cSTR_Graph_2D bvnSG276ZmncVuwkylgL;

		public decimal Ax
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0902;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0902 = value;
			}
		}

		public decimal Bx
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0903;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0903 = value;
			}
		}

		public decimal Ay
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0904;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0904 = value;
			}
		}

		public decimal By
		{
			[CompilerGenerated]
			get
			{
				return tDVSqq2TBP;
			}
			[CompilerGenerated]
			set
			{
				tDVSqq2TBP = value;
			}
		}

		public decimal Pic_Height
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0905;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0905 = value;
			}
		}

		public decimal Pic_Width
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0906;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0906 = value;
			}
		}

		public decimal Scale
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0907;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0907 = value;
			}
		}

		public cSTR_Graph_2D()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public cSTR_Graph_2D(decimal _pwidth, decimal _pheight)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Pic_Width = _pwidth;
			Pic_Height = _pheight;
		}

		public decimal Doi_Toa_Do_X(decimal X)
		{
			return decimal.Add(decimal.Multiply(decimal.Multiply(Ax, X), Scale), Bx);
		}

		public decimal Doi_Toa_Do_X_Nguoc(decimal X)
		{
			if (decimal.Compare(Ax, 0m) == 0)
			{
				return 0m;
			}
			return decimal.Divide(decimal.Divide(decimal.Subtract(X, Bx), Ax), Scale);
		}

		public decimal Doi_Toa_Do_Y(decimal Y)
		{
			return decimal.Subtract(decimal.Subtract(Pic_Height, decimal.Multiply(decimal.Multiply(Ay, Y), Scale)), By);
		}

		public decimal Doi_Toa_Do_Y_Nguoc(decimal Y)
		{
			if (decimal.Compare(Ay, 0m) == 0)
			{
				return 0m;
			}
			return decimal.Divide(decimal.Divide(decimal.Subtract(decimal.Add(decimal.Negate(Y), Pic_Height), By), Ay), Scale);
		}

		public void Zoom_In(Point point_at)
		{
			decimal d = Doi_Toa_Do_X_Nguoc(new decimal(point_at.X));
			decimal d2 = Doi_Toa_Do_Y_Nguoc(new decimal(point_at.Y));
			Scale = decimal.Divide(Scale, 0.9m);
			Bx = new decimal(point_at.X - Convert.ToDouble(decimal.Multiply(decimal.Multiply(Ax, d), Scale)));
			By = new decimal(0.0 - point_at.Y + Convert.ToDouble(Pic_Height) - Convert.ToDouble(decimal.Multiply(decimal.Multiply(Ay, d2), Scale)));
		}

		public void Zoom_Out(Point point_at)
		{
			decimal d = Doi_Toa_Do_X_Nguoc(new decimal(point_at.X));
			decimal d2 = Doi_Toa_Do_Y_Nguoc(new decimal(point_at.Y));
			Scale = decimal.Multiply(Scale, 0.9m);
			Bx = new decimal(point_at.X - Convert.ToDouble(decimal.Multiply(decimal.Multiply(Ax, d), Scale)));
			By = new decimal(0.0 - point_at.Y + Convert.ToDouble(Pic_Height) - Convert.ToDouble(decimal.Multiply(decimal.Multiply(Ay, d2), Scale)));
		}

		public void Zoom_Window(decimal Xv1, decimal Yv1, decimal Xv2, decimal Yv2)
		{
			decimal val = decimal.Divide(decimal.Subtract(Xv1, Bx), decimal.Multiply(Ax, Scale));
			decimal val2 = decimal.Divide(decimal.Subtract(decimal.Subtract(Pic_Height, Yv1), By), decimal.Multiply(Ay, Scale));
			decimal val3 = decimal.Divide(decimal.Subtract(Xv2, Bx), decimal.Multiply(Ax, Scale));
			decimal val4 = decimal.Divide(decimal.Subtract(decimal.Subtract(Pic_Height, Yv2), By), decimal.Multiply(Ay, Scale));
			decimal xmax = Math.Min(val, val3);
			decimal xmin = Math.Max(val, val3);
			decimal ymax = Math.Min(val2, val4);
			decimal ymin = Math.Max(val2, val4);
			Zoom_Extent_Ex(xmin, xmax, ymin, ymax);
		}

		public void Zoom_Extent_Ex(decimal Xmin, decimal Xmax, decimal Ymin, decimal Ymax, int border = 0)
		{
			decimal d = Math.Max(1m, decimal.Subtract(Xmax, Xmin));
			decimal d2 = Math.Max(1m, decimal.Subtract(Ymax, Ymin));
			int value = 50;
			if (border > 0)
			{
				value = border;
			}
			Scale = Math.Min(decimal.Divide(decimal.Subtract(Pic_Width, new decimal(value)), d), decimal.Divide(decimal.Subtract(Pic_Height, new decimal(value)), d2));
			Ax = 1m;
			Bx = decimal.Subtract(decimal.Divide(Pic_Width, 2m), decimal.Divide(decimal.Multiply(decimal.Add(Xmax, Xmin), Scale), 2m));
			Ay = 1m;
			By = decimal.Subtract(decimal.Divide(Pic_Height, 2m), decimal.Divide(decimal.Multiply(decimal.Add(Ymax, Ymin), Scale), 2m));
		}

		public void Move(Point Last_Value, Point Point_MouseMove, Point Point_MouseDown)
		{
			Bx = new decimal(Last_Value.X + Point_MouseMove.X - Point_MouseDown.X);
			By = new decimal(Last_Value.Y - Point_MouseMove.Y + Point_MouseDown.Y);
		}

		static cSTR_Graph_2D()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool bCEN5x76NufXDQxWOKTX()
		{
			return bvnSG276ZmncVuwkylgL == null;
		}

		internal static cSTR_Graph_2D wddHYb760NvegdY6Ywml()
		{
			return bvnSG276ZmncVuwkylgL;
		}
	}

	private const decimal guixzpHbte = 0.9m;

	private const decimal decimalField_0901 = 50m;

	public const decimal SYS_CONST_SEL_Delta = 10m;

	public const decimal SYS_Convert_MM_to_FontSize = 2.8346456693m;

	private static clsFunc_GRAPH bEGr1M6rr9M12dvP42po;

	public clsFunc_GRAPH()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	static clsFunc_GRAPH()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constant already initialized at declaration.
		// Constant already initialized at declaration.
		// Constant already initialized at declaration.
		// Constant already initialized at declaration.
	}

	internal static bool A3Ih8V6rw3w4H0hESSbo()
	{
		return bEGr1M6rr9M12dvP42po == null;
	}

	internal static clsFunc_GRAPH FgwjsM6rzkae67OGBZCu()
	{
		return bEGr1M6rr9M12dvP42po;
	}
}
