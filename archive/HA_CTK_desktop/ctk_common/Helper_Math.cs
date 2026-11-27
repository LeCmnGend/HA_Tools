using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0033;
using kcs_common;
using GeneratedNamespace_0069;
using GeneratedNamespace_0073;

namespace ctk_common;

[StandardModule]
public sealed class Helper_Math
{
	public static int SYS_MATH_LAM_TRON_SO;

	public static int SYS_Rebar_Space_Min;

	public static int SYS_Rebar_Space_Max;

	private static Helper_Math lqFDOx6X3KYFOjvM8x0X;

	static Helper_Math()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_MATH_LAM_TRON_SO = 5;
		SYS_Rebar_Space_Min = 100;
		SYS_Rebar_Space_Max = 300;
	}

	public static decimal KCS_Min3(decimal X1, decimal X2, decimal X3)
	{
		return Math.Min(X1, Math.Min(X2, X3));
	}

	public static decimal KCS_Max3(decimal X1, decimal X2, decimal X3)
	{
		return Math.Max(X1, Math.Max(X2, X3));
	}

	public static bool Check_Equal(decimal X1, decimal X2)
	{
		if (decimal.Compare(Math.Abs(Math.Round(decimal.Subtract(X1, X2), SYS_MATH_LAM_TRON_SO)), 0m) == 0)
		{
			return true;
		}
		return false;
	}

	public static decimal Get_Atan(decimal y, decimal x, bool isWithRound = true)
	{
		decimal num = new decimal(Math.Atan2(Convert.ToDouble(y), Convert.ToDouble(x)));
		if (decimal.Compare(y, 0m) < 0)
		{
			num = new decimal(Convert.ToDouble(num) + Math.PI * 2.0);
		}
		if (isWithRound)
		{
			return GeneratedType_0033.w7FZcvGjgk(num, SYS_MATH_LAM_TRON_SO);
		}
		return num;
	}

	public static decimal Return_As_by_Fi(decimal Fi)
	{
		return new decimal(Math.PI * Math.Pow(Convert.ToDouble(Fi), 2.0) / 4.0);
	}

	public static decimal Return_CV_by_Fi(decimal Fi)
	{
		return new decimal(Math.PI * Convert.ToDouble(Fi));
	}

	public static int Return_BarNum_Min(int L)
	{
		return checked((int)Math.Round(Math.Max(Conversion.Int((double)L / (double)SYS_Rebar_Space_Max) + 1.0, 2.0)));
	}

	public static int Return_BarNum_Max(int L)
	{
		return checked((int)Math.Round(Math.Max(Conversion.Int((double)L / (double)SYS_Rebar_Space_Min) + 1.0, 2.0)));
	}

	public static decimal Return_Fi_to_Radian(decimal Fi)
	{
		return new decimal(Convert.ToDouble(Fi) * Math.PI / 180.0);
	}

	public static decimal Return_Radian_to_Fi(decimal Radian)
	{
		return new decimal(Convert.ToDouble(Radian) / Math.PI * 180.0);
	}

	public static decimal Return_SQRT(decimal A, decimal B)
	{
		return new decimal(Math.Pow(Math.Pow(Convert.ToDouble(A), 2.0) + Math.Pow(Convert.ToDouble(B), 2.0), 0.5));
	}

	public static bool Check_Point_In_Line(decimal XM, decimal YM, decimal X1, decimal Y1, decimal X2, decimal Y2, bool isWithEnd = true)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = new kcs_common.clsSYS_TYPE.cSTR_Point(X1, Y1);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = new kcs_common.clsSYS_TYPE.cSTR_Point(X2, Y2);
		kcs_common.clsSYS_TYPE.cSTR_Point p = new kcs_common.clsSYS_TYPE.cSTR_Point(XM, YM);
		if (!cSTR_Point.Check_Equals(p))
		{
			if (cSTR_Point2.Check_Equals(p))
			{
				return isWithEnd;
			}
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point2);
			kcs_common.clsSYS_TYPE.cSTR_Line line = new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, p);
			if (cSTR_Line.Check_SongSong(line))
			{
				if ((decimal.Compare(XM, Math.Min(X1, X2)) < 0) | (decimal.Compare(XM, Math.Max(X1, X2)) > 0))
				{
					return false;
				}
				if (!((decimal.Compare(YM, Math.Min(Y1, Y2)) < 0) | (decimal.Compare(YM, Math.Max(Y1, Y2)) > 0)))
				{
					return true;
				}
				return false;
			}
			return false;
		}
		return isWithEnd;
	}

	public static bool Check_Point_In_Line(kcs_common.clsSYS_TYPE.cSTR_Point Po, kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point P2, bool isWithEnd = true)
	{
		return Check_Point_In_Line(Po.X, Po.Y, P1.X, P1.Y, P2.X, P2.Y, isWithEnd);
	}

	public static bool Check_Point_In_Line(kcs_common.clsSYS_TYPE.cSTR_Point Po, kcs_common.clsSYS_TYPE.cSTR_Line xLine, bool isWithEnd = true)
	{
		return Check_Point_In_Line(Po, xLine.Get_P1(), xLine.Get_P2(), isWithEnd);
	}

	public static bool Check_Point_In_REC(decimal X, decimal Y, decimal X1, decimal Y1, decimal X2, decimal Y2)
	{
		decimal d = Math.Min(X1, X2);
		decimal d2 = Math.Max(X1, X2);
		decimal d3 = Math.Min(Y1, Y2);
		decimal d4 = Math.Max(Y1, Y2);
		if (!((decimal.Compare(X, d) < 0) | (decimal.Compare(X, d2) > 0) | (decimal.Compare(Y, d3) < 0) | (decimal.Compare(Y, d4) > 0)))
		{
			return true;
		}
		return false;
	}

	public static object Check_Point_In_REC(kcs_common.clsSYS_TYPE.cSTR_Point xPoint, kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point P2)
	{
		return Check_Point_In_REC(xPoint.X, xPoint.Y, P1.X, P1.Y, P2.X, P2.Y);
	}

	public static bool Check_Point_in_Region(kcs_common.clsSYS_TYPE.cSTR_Point Po, ArrayList org_Point_Array)
	{
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(org_Point_Array);
		arrayList.Add(RuntimeHelpers.GetObjectValue(arrayList[0]));
		decimal num = default;
		foreach (kcs_common.clsSYS_TYPE.cSTR_Point item in arrayList)
		{
			num = Math.Max(num, item.X);
		}
		num = new decimal(Convert.ToDouble(num) * 1.1);
		kcs_common.clsSYS_TYPE.cSTR_Line line = new kcs_common.clsSYS_TYPE.cSTR_Line(Po.X, Po.Y, num, Po.Y);
		ArrayList arrayList2 = new ArrayList();
		checked
		{
			int num2 = arrayList.Count - 2;
			int num3 = 0;
			while (true)
			{
				if (num3 <= num2)
				{
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList[num3];
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList[num3 + 1];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point2, cSTR_Point3);
					if (Check_Point_In_Line(Po, cSTR_Point2, cSTR_Point3))
					{
						break;
					}
					if (cSTR_Line.Check_GiaoNhau(line))
					{
						kcs_common.clsSYS_TYPE.cSTR_Point value = Return_Giao_Diem_Hai_Doan_Thang(Po.X, Po.Y, num, Po.Y, cSTR_Point2.X, cSTR_Point2.Y, cSTR_Point3.X, cSTR_Point3.Y);
						if (arrayList2.IndexOf(value) < 0)
						{
							arrayList2.Add(value);
						}
					}
					num3++;
					continue;
				}
				if (GeneratedType_0034.MZIZGOLOrZ(arrayList2.Count))
				{
					return false;
				}
				return true;
			}
			arrayList.RemoveAt(arrayList.Count - 1);
			return true;
		}
	}

	public static bool Check_Point_in_Region(kcs_common.clsSYS_TYPE.cSTR_Point Po, List<kcs_common.clsSYS_TYPE.cSTR_Point> org_Point_List)
	{
		ArrayList arrayList = new ArrayList();
		foreach (kcs_common.clsSYS_TYPE.cSTR_Point org_Point_ in org_Point_List)
		{
			arrayList.Add(org_Point_);
		}
		return Check_Point_in_Region(Po, arrayList);
	}

	public static bool Check_Region_in_Region(ArrayList check_region, ArrayList org_Point_Array)
	{
		foreach (kcs_common.clsSYS_TYPE.cSTR_Point item in check_region)
		{
			if (!Check_Point_in_Region(item, org_Point_Array))
			{
				return false;
			}
		}
		return true;
	}

	public static bool Check_Line_GiaoNhau(kcs_common.clsSYS_TYPE.cSTR_Line xLine1, kcs_common.clsSYS_TYPE.cSTR_Line xLine2, bool isWithEnd = true)
	{
		return xLine1.Check_GiaoNhau(xLine2, isWithEnd);
	}

	public static decimal Return_Khoang_Cach(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point P2)
	{
		decimal num = new decimal(Math.Pow(Math.Pow(Convert.ToDouble(decimal.Subtract(P1.X, P2.X)), 2.0) + Math.Pow(Convert.ToDouble(decimal.Subtract(P1.Y, P2.Y)), 2.0), 0.5));
		return GeneratedType_0033.w7FZcvGjgk(num, SYS_MATH_LAM_TRON_SO);
	}

	public static decimal Return_Khoang_Cach(decimal X1, decimal Y1, decimal X2, decimal Y2)
	{
		decimal num = new decimal(Math.Pow(Math.Pow(Convert.ToDouble(decimal.Subtract(X1, X2)), 2.0) + Math.Pow(Convert.ToDouble(decimal.Subtract(Y1, Y2)), 2.0), 0.5));
		return GeneratedType_0033.w7FZcvGjgk(num, SYS_MATH_LAM_TRON_SO);
	}

	public static decimal Return_Khoang_Cach_Point_To_Line(decimal X, decimal Y, decimal X1, decimal Y1, decimal X2, decimal Y2, bool is_ABS = true)
	{
		decimal num = decimal.Subtract(decimal.Add(decimal.Subtract(decimal.Multiply(decimal.Subtract(Y2, Y1), X), decimal.Multiply(decimal.Subtract(X2, X1), Y)), decimal.Multiply(X2, Y1)), decimal.Multiply(Y2, X1));
		if (is_ABS)
		{
			num = Math.Abs(num);
		}
		decimal d = new decimal(Math.Pow(Math.Pow(Convert.ToDouble(decimal.Subtract(Y2, Y1)), 2.0) + Math.Pow(Convert.ToDouble(decimal.Subtract(X2, X1)), 2.0), 0.5));
		return Math.Round(decimal.Divide(num, d), SYS_MATH_LAM_TRON_SO);
	}

	public static decimal Return_Khoang_Cach_Point_To_Line(kcs_common.clsSYS_TYPE.cSTR_Point Po, kcs_common.clsSYS_TYPE.cSTR_Line xLine, bool is_ABS = true)
	{
		return Return_Khoang_Cach_Point_To_Line(Po.X, Po.Y, xLine.X1, xLine.Y1, xLine.X2, xLine.Y2, is_ABS);
	}

	public static decimal Return_Dien_Tich_Region(List<kcs_common.clsSYS_TYPE.cSTR_Point> coors)
	{
		List<List<kcs_common.clsSYS_TYPE.cSTR_Point>> list = Chia_Region_thanh_cac_hinh_Tam_giac(coors);
		decimal num = default;
		foreach (List<kcs_common.clsSYS_TYPE.cSTR_Point> item in list)
		{
			decimal x = item[0].X;
			decimal y = item[0].Y;
			decimal x2 = item[1].X;
			decimal y2 = item[1].Y;
			decimal x3 = item[2].X;
			decimal y3 = item[2].Y;
			num = decimal.Add(num, Return_Dien_Tich_Tam_Giac(x, y, x2, y2, x3, y3));
		}
		return num;
	}

	public static decimal Return_Dien_Tich_Tam_Giac(decimal X1, decimal Y1, decimal X2, decimal Y2, decimal X3, decimal Y3)
	{
		return new decimal(0.5 * Convert.ToDouble(Math.Abs(decimal.Subtract(decimal.Multiply(decimal.Subtract(X2, X1), decimal.Subtract(Y3, Y1)), decimal.Multiply(decimal.Subtract(X3, X1), decimal.Subtract(Y2, Y1))))));
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Trong_Tam_Tam_Giac(decimal X1, decimal Y1, decimal X2, decimal Y2, decimal X3, decimal Y3)
	{
		return new kcs_common.clsSYS_TYPE.cSTR_Point(decimal.Add(decimal.Add(decimal.Divide(X1, 3m), decimal.Divide(X2, 3m)), decimal.Divide(X3, 3m)), decimal.Add(decimal.Add(decimal.Divide(Y1, 3m), decimal.Divide(Y2, 3m)), decimal.Divide(Y3, 3m)));
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Doi_He_Toa_Do(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point Po, decimal Anfa)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = Return_Xoay_He_To_Do(P1, Anfa);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = Return_Xoay_He_To_Do(Po, Anfa);
		return new kcs_common.clsSYS_TYPE.cSTR_Point(decimal.Subtract(cSTR_Point.X, cSTR_Point2.X), decimal.Subtract(cSTR_Point.Y, cSTR_Point2.Y));
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Doi_He_Toa_Do_Back(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point Po, decimal Anfa)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point po = Return_Doi_He_Toa_Do(new kcs_common.clsSYS_TYPE.cSTR_Point(0m, 0m), Po, Anfa);
		return Return_Doi_He_Toa_Do(P1, po, decimal.Negate(Anfa));
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Xoay_He_To_Do(kcs_common.clsSYS_TYPE.cSTR_Point P1, decimal Anfa)
	{
		decimal d = new decimal(Convert.ToDouble(P1.X) * Math.Cos(Convert.ToDouble(Anfa)) + Convert.ToDouble(P1.Y) * Math.Sin(Convert.ToDouble(Anfa)));
		decimal d2 = new decimal(Convert.ToDouble(decimal.Negate(P1.X)) * Math.Sin(Convert.ToDouble(Anfa)) + Convert.ToDouble(P1.Y) * Math.Cos(Convert.ToDouble(Anfa)));
		d = Math.Round(d, SYS_MATH_LAM_TRON_SO);
		d2 = Math.Round(d2, SYS_MATH_LAM_TRON_SO);
		return new kcs_common.clsSYS_TYPE.cSTR_Point(d, d2);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Offset_Point(kcs_common.clsSYS_TYPE.cSTR_Line xline, kcs_common.clsSYS_TYPE.cSTR_Point P_source, decimal Delta)
	{
		return Return_Offset_Point(xline.Get_P1(), xline.Get_P2(), P_source, Delta);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Offset_Point(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point P2, kcs_common.clsSYS_TYPE.cSTR_Point P_source, decimal Delta)
	{
		double value = Math.Atan2(Convert.ToDouble(decimal.Subtract(P2.Y, P1.Y)), Convert.ToDouble(decimal.Subtract(P2.X, P1.X)));
		return Return_Offset_Point(new decimal(value), P_source, Delta);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Offset_Point(decimal Anfa, kcs_common.clsSYS_TYPE.cSTR_Point P_source, decimal Delta)
	{
		decimal value = new decimal(Convert.ToDouble(Anfa) + Math.PI / 2.0);
		decimal d = new decimal(Convert.ToDouble(P_source.X) + Convert.ToDouble(Delta) * Math.Cos(Convert.ToDouble(value)));
		decimal d2 = new decimal(Convert.ToDouble(P_source.Y) + Convert.ToDouble(Delta) * Math.Sin(Convert.ToDouble(value)));
		d = Math.Round(d, SYS_MATH_LAM_TRON_SO);
		d2 = Math.Round(d2, SYS_MATH_LAM_TRON_SO);
		return new kcs_common.clsSYS_TYPE.cSTR_Point(d, d2);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Line Return_Offset_Line(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point P2, decimal offset_value)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = Return_Offset_Point(P1, P2, P1, offset_value);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = Return_Offset_Point(P1, P2, P2, offset_value);
		return new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Line Return_Offset_Line(kcs_common.clsSYS_TYPE.cSTR_Line Line1, decimal offset_value)
	{
		return Return_Offset_Line(Line1.Get_P1(), Line1.Get_P2(), offset_value);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Line Return_Line_Vuong_Goc(kcs_common.clsSYS_TYPE.cSTR_Line xLine, kcs_common.clsSYS_TYPE.cSTR_Point Px)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point p = Return_Offset_Point(xLine.Get_Anfa(), Px, xLine.Get_L());
		return new kcs_common.clsSYS_TYPE.cSTR_Line(Px, p);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Point_In_Line(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point P2, decimal Distance_from_P1)
	{
		if (P1.Check_Equals(P2))
		{
			return P1;
		}
		decimal d = Return_Khoang_Cach(P1, P2);
		if (decimal.Compare(Distance_from_P1, 0m) != 0)
		{
			decimal num = decimal.Add(decimal.Multiply(decimal.Divide(Distance_from_P1, d), decimal.Subtract(P2.X, P1.X)), P1.X);
			decimal num2 = decimal.Add(decimal.Multiply(decimal.Divide(Distance_from_P1, d), decimal.Subtract(P2.Y, P1.Y)), P1.Y);
			num = GeneratedType_0033.w7FZcvGjgk(num, SYS_MATH_LAM_TRON_SO);
			num2 = GeneratedType_0033.w7FZcvGjgk(num2, SYS_MATH_LAM_TRON_SO);
			return new kcs_common.clsSYS_TYPE.cSTR_Point(num, num2);
		}
		return P1;
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Xoay_Diem(kcs_common.clsSYS_TYPE.cSTR_Point P1, kcs_common.clsSYS_TYPE.cSTR_Point Po, decimal Anfa)
	{
		decimal value = Return_Khoang_Cach(P1, Po);
		decimal value2 = decimal.Subtract(P1.X, Po.X);
		decimal value3 = decimal.Subtract(P1.Y, Po.Y);
		decimal d = new decimal(Math.Atan2(Convert.ToDouble(value3), Convert.ToDouble(value2)));
		decimal d2 = new decimal(Convert.ToDouble(value) * Math.Cos(Convert.ToDouble(decimal.Add(Anfa, d))));
		decimal d3 = new decimal(Convert.ToDouble(value) * Math.Sin(Convert.ToDouble(decimal.Add(Anfa, d))));
		decimal d4 = decimal.Add(Po.X, d2);
		decimal d5 = decimal.Add(Po.Y, d3);
		d4 = Math.Round(d4, SYS_MATH_LAM_TRON_SO);
		d5 = Math.Round(d5, SYS_MATH_LAM_TRON_SO);
		return new kcs_common.clsSYS_TYPE.cSTR_Point(d4, d5);
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Giao_Diem_Hai_Doan_Thang(decimal X1_1, decimal Y1_1, decimal X1_2, decimal Y1_2, decimal X2_1, decimal Y2_1, decimal X2_2, decimal Y2_2)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point result = new kcs_common.clsSYS_TYPE.cSTR_Point(1000000000m, 1000000000m);
		if ((decimal.Compare(X1_1, X1_2) == 0) & (decimal.Compare(X2_1, X2_2) == 0))
		{
			return result;
		}
		if (decimal.Compare(X1_1, X1_2) != 0)
		{
			if (decimal.Compare(X2_1, X2_2) != 0)
			{
				decimal d = decimal.Divide(decimal.Subtract(Y1_2, Y1_1), decimal.Subtract(X1_2, X1_1));
				decimal d2 = decimal.Divide(decimal.Subtract(decimal.Multiply(X1_2, Y1_1), decimal.Multiply(X1_1, Y1_2)), decimal.Subtract(X1_2, X1_1));
				decimal d3 = decimal.Divide(decimal.Subtract(Y2_2, Y2_1), decimal.Subtract(X2_2, X2_1));
				decimal d4 = decimal.Divide(decimal.Subtract(decimal.Multiply(X2_2, Y2_1), decimal.Multiply(X2_1, Y2_2)), decimal.Subtract(X2_2, X2_1));
				if (decimal.Compare(d, d3) != 0)
				{
					decimal num = decimal.Divide(decimal.Subtract(d4, d2), decimal.Subtract(d, d3));
					decimal num2 = decimal.Add(decimal.Multiply(d, num), d2);
					num = GeneratedType_0033.w7FZcvGjgk(num, SYS_MATH_LAM_TRON_SO);
					num2 = GeneratedType_0033.w7FZcvGjgk(num2, SYS_MATH_LAM_TRON_SO);
					return new kcs_common.clsSYS_TYPE.cSTR_Point(num, num2);
				}
				return result;
			}
			decimal d5 = decimal.Divide(decimal.Subtract(Y1_2, Y1_1), decimal.Subtract(X1_2, X1_1));
			decimal d6 = decimal.Divide(decimal.Subtract(decimal.Multiply(X1_2, Y1_1), decimal.Multiply(X1_1, Y1_2)), decimal.Subtract(X1_2, X1_1));
			return new kcs_common.clsSYS_TYPE.cSTR_Point(X2_1, decimal.Add(decimal.Multiply(d5, X2_1), d6));
		}
		decimal d7 = decimal.Divide(decimal.Subtract(Y2_2, Y2_1), decimal.Subtract(X2_2, X2_1));
		decimal d8 = decimal.Divide(decimal.Subtract(decimal.Multiply(X2_2, Y2_1), decimal.Multiply(X2_1, Y2_2)), decimal.Subtract(X2_2, X2_1));
		return new kcs_common.clsSYS_TYPE.cSTR_Point(X1_1, decimal.Add(decimal.Multiply(d7, X1_1), d8));
	}

	public static kcs_common.clsSYS_TYPE.cSTR_Point Return_Giao_Diem_Hai_Doan_Thang(kcs_common.clsSYS_TYPE.cSTR_Line Line1, kcs_common.clsSYS_TYPE.cSTR_Line Line2)
	{
		return Return_Giao_Diem_Hai_Doan_Thang(Line1.X1, Line1.Y1, Line1.X2, Line1.Y2, Line2.X1, Line2.Y1, Line2.X2, Line2.Y2);
	}

	public static ArrayList Chia_Region_thanh_cac_hinh_Tam_giac(ArrayList point_array)
	{
		ArrayList arrayList = new ArrayList();
		ArrayList arrayList2 = new ArrayList();
		arrayList2.AddRange(point_array);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[0];
		checked
		{
			kcs_common.clsSYS_TYPE.cSTR_Point p = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[arrayList2.Count - 1];
			if (!cSTR_Point.Check_Equals(p))
			{
				arrayList2.Add(RuntimeHelpers.GetObjectValue(arrayList2[0]));
			}
			while (arrayList2.Count > 3)
			{
				cSTR_Point = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[0];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[1];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[2];
				if (new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point2).Check_SongSong(new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3)))
				{
					arrayList2.RemoveAt(1);
				}
				bool flag = false;
				int num = arrayList2.Count - 2;
				for (int i = 2; i <= num; i++)
				{
					kcs_common.clsSYS_TYPE.cSTR_Point p2 = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[i];
					kcs_common.clsSYS_TYPE.cSTR_Point p3 = (kcs_common.clsSYS_TYPE.cSTR_Point)arrayList2[i + 1];
					if (new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3).Check_GiaoNhau(new kcs_common.clsSYS_TYPE.cSTR_Line(p2, p3), isWithEnd: false))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					kcs_common.clsSYS_TYPE.cSTR_Point midPoint = new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3).Get_MidPoint();
					if (Check_Point_in_Region(midPoint, arrayList2))
					{
						ArrayList arrayList3 = new ArrayList();
						arrayList3.Add(cSTR_Point);
						arrayList3.Add(cSTR_Point2);
						arrayList3.Add(cSTR_Point3);
						arrayList.Add(GeneratedType_0031.mBqDvD8KKo(arrayList3));
						arrayList2.RemoveAt(1);
						continue;
					}
				}
				arrayList2.RemoveAt(0);
				arrayList2.Add(RuntimeHelpers.GetObjectValue(arrayList2[0]));
			}
			return arrayList;
		}
	}

	public static List<List<kcs_common.clsSYS_TYPE.cSTR_Point>> Chia_Region_thanh_cac_hinh_Tam_giac(List<kcs_common.clsSYS_TYPE.cSTR_Point> point_list)
	{
		List<List<kcs_common.clsSYS_TYPE.cSTR_Point>> list = new List<List<kcs_common.clsSYS_TYPE.cSTR_Point>>();
		List<kcs_common.clsSYS_TYPE.cSTR_Point> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Point>();
		list2.AddRange(point_list);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = list2[0];
		checked
		{
			kcs_common.clsSYS_TYPE.cSTR_Point p = list2[list2.Count - 1];
			if (!cSTR_Point.Check_Equals(p))
			{
				list2.Add(list2[0]);
			}
			while (list2.Count > 3)
			{
				cSTR_Point = list2[0];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = list2[1];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = list2[2];
				if (new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point2).Check_SongSong(new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3)))
				{
					list2.RemoveAt(1);
				}
				bool flag = false;
				int num = list2.Count - 2;
				for (int i = 2; i <= num; i++)
				{
					kcs_common.clsSYS_TYPE.cSTR_Point p2 = list2[i];
					kcs_common.clsSYS_TYPE.cSTR_Point p3 = list2[i + 1];
					if (new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3).Check_GiaoNhau(new kcs_common.clsSYS_TYPE.cSTR_Line(p2, p3), isWithEnd: false))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					kcs_common.clsSYS_TYPE.cSTR_Point midPoint = new kcs_common.clsSYS_TYPE.cSTR_Line(cSTR_Point, cSTR_Point3).Get_MidPoint();
					if (Check_Point_in_Region(midPoint, list2))
					{
						List<kcs_common.clsSYS_TYPE.cSTR_Point> list3 = new List<kcs_common.clsSYS_TYPE.cSTR_Point>();
						list3.Add(cSTR_Point);
						list3.Add(cSTR_Point2);
						list3.Add(cSTR_Point3);
						list.Add(list3);
						list2.RemoveAt(1);
						continue;
					}
				}
				list2.RemoveAt(0);
				list2.Add(list2[0]);
			}
			return list;
		}
	}

	public static ArrayList Chia_HinhTron_thanh_cac_hinh_Tam_giac(decimal Xo, decimal Yo, decimal R)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point value = new kcs_common.clsSYS_TYPE.cSTR_Point(Xo, Yo);
		List<kcs_common.clsSYS_TYPE.cSTR_Point> list = Convert_HinhTron_thanh_Region(Xo, Yo, R);
		ArrayList arrayList = new ArrayList();
		checked
		{
			int num = list.Count - 2;
			for (int i = 0; i <= num; i++)
			{
				ArrayList arrayList2 = new ArrayList();
				arrayList2.Add(value);
				arrayList2.Add(list[i]);
				arrayList2.Add(list[i + 1]);
				arrayList.Add(GeneratedType_0031.mBqDvD8KKo(arrayList2));
			}
			return arrayList;
		}
	}

	public static ArrayList Convert_HinhTron_thanh_Region_Array(decimal Xo, decimal Yo, decimal R)
	{
		new ArrayList();
		decimal d = new decimal(Math.PI / 12.0);
		new kcs_common.clsSYS_TYPE.cSTR_Point(Xo, Yo);
		ArrayList arrayList = new ArrayList();
		int num = 24;
		checked
		{
			for (int i = 0; i <= num; i++)
			{
				decimal value = decimal.Multiply(d, new decimal(i - 1));
				decimal x = new decimal(Convert.ToDouble(Xo) + Math.Round(Convert.ToDouble(R) * Math.Cos(Convert.ToDouble(value)), SYS_MATH_LAM_TRON_SO));
				decimal y = new decimal(Convert.ToDouble(Yo) + Math.Round(Convert.ToDouble(R) * Math.Sin(Convert.ToDouble(value)), SYS_MATH_LAM_TRON_SO));
				arrayList.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(x, y));
			}
			return arrayList;
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Point> Convert_HinhTron_thanh_Region(decimal Xo, decimal Yo, decimal R)
	{
		decimal d = new decimal(Math.PI / 12.0);
		new kcs_common.clsSYS_TYPE.cSTR_Point(Xo, Yo);
		List<kcs_common.clsSYS_TYPE.cSTR_Point> list = new List<kcs_common.clsSYS_TYPE.cSTR_Point>();
		int num = 24;
		checked
		{
			for (int i = 0; i <= num; i++)
			{
				decimal value = decimal.Multiply(d, new decimal(i - 1));
				decimal x = new decimal(Convert.ToDouble(Xo) + Math.Round(Convert.ToDouble(R) * Math.Cos(Convert.ToDouble(value)), SYS_MATH_LAM_TRON_SO));
				decimal y = new decimal(Convert.ToDouble(Yo) + Math.Round(Convert.ToDouble(R) * Math.Sin(Convert.ToDouble(value)), SYS_MATH_LAM_TRON_SO));
				list.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(x, y));
			}
			return list;
		}
	}

	public static List<kcs_common.clsSYS_TYPE.cSTR_Point> Convert_REC_to_Point_List(decimal X1, decimal Y1, decimal X2, decimal Y2, bool isWithClose = false)
	{
		if (decimal.Compare(X1, X2) > 0)
		{
			object Value_ = X1;
			object Value_2 = X2;
			Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
			X2 = Conversions.ToDecimal(Value_2);
			X1 = Conversions.ToDecimal(Value_);
		}
		if (decimal.Compare(Y1, Y2) > 0)
		{
			object Value_2 = Y1;
			object Value_ = Y2;
			Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
			Y2 = Conversions.ToDecimal(Value_);
			Y1 = Conversions.ToDecimal(Value_2);
		}
		List<kcs_common.clsSYS_TYPE.cSTR_Point> list = new List<kcs_common.clsSYS_TYPE.cSTR_Point>();
		list.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(X1, Y1));
		list.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(X1, Y2));
		list.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(X2, Y2));
		list.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(X2, Y1));
		if (isWithClose)
		{
			list.Add(new kcs_common.clsSYS_TYPE.cSTR_Point(X1, Y1));
		}
		return list;
	}

	public static decimal Return_Noi_Suy_Mot_Chieu(decimal Xns, decimal X1, decimal X2, decimal Y1, decimal Y2)
	{
		if (decimal.Compare(Xns, X1) <= 0)
		{
			return Y1;
		}
		if (decimal.Compare(Xns, X2) < 0)
		{
			return decimal.Add(Y1, decimal.Multiply(decimal.Divide(decimal.Subtract(Y2, Y1), decimal.Subtract(X2, X1)), decimal.Subtract(Xns, X1)));
		}
		return Y2;
	}

	public static decimal Return_Noi_Suy_Mot_Chieu(decimal Xns, List<decimal> listX, List<decimal> listY)
	{
		if (decimal.Compare(Xns, listX[0]) <= 0)
		{
			return listY[0];
		}
		checked
		{
			if (decimal.Compare(Xns, listX[listX.Count - 1]) < 0)
			{
				int num = listX.Count - 1;
				int num2 = 1;
				while (true)
				{
					if (num2 <= num)
					{
						if (decimal.Compare(Xns, listX[num2]) <= 0)
						{
							break;
						}
						num2++;
						continue;
					}
					return listX[0];
				}
				decimal x = listX[num2 - 1];
				decimal x2 = listX[num2];
				decimal y = listY[num2 - 1];
				decimal y2 = listY[num2];
				return Return_Noi_Suy_Mot_Chieu(Xns, x, x2, y, y2);
			}
			return listY[listY.Count - 1];
		}
	}

	public static decimal Return_Noi_Suy_Hai_Chieu(decimal Xns, decimal Yns, decimal X1, decimal X2, decimal Y1, decimal Y2, decimal Z11, decimal Z12, decimal Z21, decimal Z22)
	{
		decimal y = Return_Noi_Suy_Mot_Chieu(Yns, Y1, Y2, Z11, Z21);
		decimal y2 = Return_Noi_Suy_Mot_Chieu(Yns, Y1, Y2, Z12, Z22);
		return Return_Noi_Suy_Mot_Chieu(Xns, X1, X2, y, y2);
	}

	public static int Return_Snap_Value(decimal X, ArrayList Snap_Array, int Snap_Size, int Grid_Size)
	{
		foreach (object item in Snap_Array)
		{
			int num = Conversions.ToInteger(item);
			if (decimal.Compare(Math.Abs(decimal.Subtract(X, new decimal(num))), new decimal(Snap_Size)) < 0)
			{
				return num;
			}
		}
		return GeneratedType_0033.vDlZWpFqjv(X, Grid_Size);
	}

	internal static bool FVah5q6Xaq0d2vcUkaLo()
	{
		return lqFDOx6X3KYFOjvM8x0X == null;
	}

	internal static Helper_Math V9vuC86XC9W7XKfxkAQ0()
	{
		return lqFDOx6X3KYFOjvM8x0X;
	}
}
