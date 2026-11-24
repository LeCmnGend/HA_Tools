using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_GRAPH
{
	public class cSTR_Graph_2D
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0536;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal decimalField_0537;

		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private decimal JJdpN5vghj;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0538;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal phCpPUSIik;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal gjepKqMADy;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private decimal decimalField_0539;

		private static cSTR_Graph_2D RYioVN6oDVSMndX0p2n0;

		public decimal Ax
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0536;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0536 = value;
			}
		}

		public decimal Bx
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0537;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0537 = value;
			}
		}

		public decimal Ay
		{
			[CompilerGenerated]
			get
			{
				return JJdpN5vghj;
			}
			[CompilerGenerated]
			set
			{
				JJdpN5vghj = value;
			}
		}

		public decimal By
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0538;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0538 = value;
			}
		}

		public decimal Pic_Height
		{
			[CompilerGenerated]
			get
			{
				return phCpPUSIik;
			}
			[CompilerGenerated]
			set
			{
				phCpPUSIik = value;
			}
		}

		public decimal Pic_Width
		{
			[CompilerGenerated]
			get
			{
				return gjepKqMADy;
			}
			[CompilerGenerated]
			set
			{
				gjepKqMADy = value;
			}
		}

		public decimal Scale
		{
			[CompilerGenerated]
			get
			{
				return decimalField_0539;
			}
			[CompilerGenerated]
			set
			{
				decimalField_0539 = value;
			}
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
			if (decimal.Compare(Ax, 0m) != 0)
			{
				return decimal.Divide(decimal.Divide(decimal.Subtract(X, Bx), Ax), Scale);
			}
			return 0m;
		}

		public decimal Doi_Toa_Do_Y(decimal Y)
		{
			return decimal.Subtract(decimal.Subtract(Pic_Height, decimal.Multiply(decimal.Multiply(Ay, Y), Scale)), By);
		}

		public decimal Doi_Toa_Do_Y_Nguoc(decimal Y)
		{
			if (decimal.Compare(Ay, 0m) != 0)
			{
				return decimal.Divide(decimal.Divide(decimal.Subtract(decimal.Add(decimal.Negate(Y), Pic_Height), By), Ay), Scale);
			}
			return 0m;
		}

		public void Zoom_In()
		{
			Scale = decimal.Divide(Scale, 0.9m);
			Bx = decimal.Subtract(decimal.Divide(Pic_Width, 2m), decimal.Divide(decimal.Subtract(decimal.Divide(Pic_Width, 2m), Bx), 0.9m));
			By = decimal.Subtract(decimal.Divide(Pic_Height, 2m), decimal.Divide(decimal.Subtract(decimal.Divide(Pic_Height, 2m), By), 0.9m));
		}

		public void Zoom_Out()
		{
			Scale = decimal.Multiply(Scale, 0.9m);
			Bx = decimal.Subtract(decimal.Divide(Pic_Width, 2m), decimal.Multiply(decimal.Subtract(decimal.Divide(Pic_Width, 2m), Bx), 0.9m));
			By = decimal.Subtract(decimal.Divide(Pic_Height, 2m), decimal.Multiply(decimal.Subtract(decimal.Divide(Pic_Height, 2m), By), 0.9m));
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
			checked
			{
				Bx = new decimal(Last_Value.X + Point_MouseMove.X - Point_MouseDown.X);
				By = new decimal(Last_Value.Y - Point_MouseMove.Y + Point_MouseDown.Y);
			}
		}

		static cSTR_Graph_2D()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool Hpj1Sp6oZp8JKHCMWABx()
		{
			return RYioVN6oDVSMndX0p2n0 == null;
		}

		internal static cSTR_Graph_2D MYjcU36oNZAuTJde7UeF()
		{
			return RYioVN6oDVSMndX0p2n0;
		}
	}

	private const decimal decimalField_0534 = 0.9m;

	private const decimal decimalField_0535 = 50m;

	public const decimal SYS_CONST_SEL_Delta = 10m;

	internal static clsFunc_GRAPH DPxIcU69VOM8GrRCeXyp;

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
	}

	internal static bool bmTtW669g03KBC5pUoZT()
	{
		return DPxIcU69VOM8GrRCeXyp == null;
	}

	internal static clsFunc_GRAPH UpOcmI69jVstoqTjdCac()
	{
		return DPxIcU69VOM8GrRCeXyp;
	}
}
