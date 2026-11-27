using System;
using System.Collections;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_MAT
{
	public struct STR_MAT_BETONG_INFO
	{
		public string Label;

		public decimal Rb;

		public decimal Rbt;

		public decimal Rbser;

		public decimal Rbtser;

		public decimal Fcu;

		public decimal Fck;

		public decimal Eb;

		public bool Is_Default;

		private static object lHrdLr6o0VB3gXeGIGbg;

		public STR_MAT_BETONG_INFO(DataRow xRow)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Label = Conversions.ToString(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]);
			Rb = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22434)]);
			Rbt = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22442)]);
			Rbser = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452)]);
			Rbtser = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466)]);
			Fcu = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22482)]);
			Fck = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492)]);
			Eb = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22502)]);
			Is_Default = Conversions.ToBoolean(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)]);
		}

		static STR_MAT_BETONG_INFO()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool F3DlLJ6oPjLMZwsKfBgD()
		{
			return lHrdLr6o0VB3gXeGIGbg == null;
		}

		internal static object jodMNZ6oKCmjIFE4SaOe()
		{
			return lHrdLr6o0VB3gXeGIGbg;
		}
	}

	public struct STR_MAT_COTTHEP_INFO
	{
		public string Label;

		public decimal Rs;

		public decimal Rsc;

		public decimal Rsw;

		public decimal Es;

		public bool Is_Default;

		internal static object JHMrbU6o58O6Ndg6U13x;

		public STR_MAT_COTTHEP_INFO(DataRow xRow)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Label = Conversions.ToString(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]);
			Rs = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22582)]);
			Rsc = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22590)]);
			Rsw = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22600)]);
			Es = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21084)]);
			Is_Default = Conversions.ToBoolean(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)]);
		}

		static STR_MAT_COTTHEP_INFO()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool n7WVFe6omcAHTep3lyym()
		{
			return JHMrbU6o58O6Ndg6U13x == null;
		}

		internal static object Vam00K6ociwKHN4ZSqGd()
		{
			return JHMrbU6o58O6Ndg6U13x;
		}
	}

	public struct STR_MAT_STEEL_INFO
	{
		public string Label;

		public decimal F;

		public decimal E;

		public bool Is_Default;

		internal static object hGG7v16oWHs9qb46aCi5;

		public STR_MAT_STEEL_INFO(DataRow xRow)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Label = Conversions.ToString(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]);
			F = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22654)]);
			E = Conversions.ToDecimal(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22660)]);
			Is_Default = Conversions.ToBoolean(xRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)]);
		}

		static STR_MAT_STEEL_INFO()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool ePIqnh6oYXCIaVewVWrv()
		{
			return hGG7v16oWHs9qb46aCi5 == null;
		}

		internal static object MKBhIl6onUPv37bpNs3i()
		{
			return hGG7v16oWHs9qb46aCi5;
		}
	}

	private static string stringField_0540;

	private static string CPGW8SNtRX;

	private static string stringField_0541;

	public static DataTable Data_MAT_Betong_Table;

	public static DataTable Data_MAT_Cotthep_Table;

	public static DataTable Data_MAT_Steel_Table;

	internal static clsFunc_MAT sQ9b8N699TSlv6H1ly6o;

	static clsFunc_MAT()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		stringField_0540 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22166);
		CPGW8SNtRX = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22244);
		stringField_0541 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22318);
	}

	public clsFunc_MAT()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	private static void generatedMethod_0542()
	{
		Data_MAT_Betong_Table = new DataTable(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22396));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310), typeof(int));
		Data_MAT_Betong_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrement = true;
		Data_MAT_Betong_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementSeed = 1L;
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416), typeof(string));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22434), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22442), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22482), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22502), typeof(decimal));
		Data_MAT_Betong_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510), typeof(bool));
		Data_MAT_Cotthep_Table = new DataTable(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22534));
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310), typeof(int));
		Data_MAT_Cotthep_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrement = true;
		Data_MAT_Cotthep_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementSeed = 1L;
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416), typeof(string));
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22582), typeof(decimal));
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22590), typeof(decimal));
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22600), typeof(decimal));
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21084), typeof(decimal));
		Data_MAT_Cotthep_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510), typeof(bool));
		Data_MAT_Steel_Table = new DataTable(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22610));
		Data_MAT_Steel_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310), typeof(int));
		Data_MAT_Steel_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrement = true;
		Data_MAT_Steel_Table.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementSeed = 1L;
		Data_MAT_Steel_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416), typeof(string));
		Data_MAT_Steel_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22654), typeof(decimal));
		Data_MAT_Steel_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22660), typeof(decimal));
		Data_MAT_Steel_Table.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510), typeof(bool));
	}

	private static void generatedMethod_0543()
	{
		DataRow dataRow = Data_MAT_Betong_Table.NewRow();
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)] = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22666);
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22482)] = 30;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492)] = 25;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22434)] = 17;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22442)] = 1.15;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452)] = 22;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466)] = 1.75;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22502)] = 32500;
		dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = true;
		Data_MAT_Betong_Table.Rows.Add(dataRow);
		DataRow dataRow2 = Data_MAT_Cotthep_Table.NewRow();
		dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)] = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22676);
		dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22582)] = 350;
		dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22590)] = 350;
		dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22600)] = 280;
		dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21084)] = 200000;
		dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = true;
		Data_MAT_Cotthep_Table.Rows.Add(dataRow2);
	}

	private static bool generatedMethod_0544()
	{
		string path = stringField_0541;
		bool result;
		if (File.Exists(path))
		{
			try
			{
				File.Delete(path);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = false;
				ProjectData.ClearProjectError();
				goto IL_054c;
			}
		}
		StreamWriter streamWriter = new StreamWriter(path, append: true, Encoding.UTF8);
		streamWriter.WriteLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402) + Data_MAT_Betong_Table.TableName);
		foreach (DataRow row in Data_MAT_Betong_Table.Rows)
		{
			string left = Conversions.ToString(row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22482)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22434)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22442)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22502)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)])));
			streamWriter.WriteLine(left);
		}
		streamWriter.WriteLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402) + Data_MAT_Cotthep_Table.TableName);
		foreach (DataRow row2 in Data_MAT_Cotthep_Table.Rows)
		{
			string left = Conversions.ToString(row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22582)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22590)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22600)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21084)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)])));
			streamWriter.WriteLine(left);
		}
		streamWriter.WriteLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402) + Data_MAT_Steel_Table.TableName);
		foreach (DataRow row3 in Data_MAT_Steel_Table.Rows)
		{
			string left = Conversions.ToString(row3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22654)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22660)])));
			left = Conversions.ToString(Operators.ConcatenateObject(left, Operators.ConcatenateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9304), row3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)])));
			streamWriter.WriteLine(left);
		}
		streamWriter.Close();
		result = true;
		goto IL_054c;
		IL_054c:
		return result;
	}

	private static bool generatedMethod_0545(object P_0)
	{
		bool result;
		try
		{
			StreamReader streamReader = new StreamReader((string)P_0, detectEncodingFromByteOrderMarks: true);
			string text = "";
			int num = -1;
			string text2;
			do
			{
				text2 = streamReader.ReadLine();
				if ((Operators.CompareString(text2, null, TextCompare: false) == 0) | (Operators.CompareString(text2, "", TextCompare: false) == 0))
				{
					continue;
				}
				if (Operators.CompareString(Strings.Left(text2, Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402))), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402), TextCompare: false) != 0)
				{
					string[] xText = text2.Split('$');
					string left = text;
					if (Operators.CompareString(left, Data_MAT_Betong_Table.TableName, TextCompare: false) != 0)
					{
						if (Operators.CompareString(left, Data_MAT_Cotthep_Table.TableName, TextCompare: false) == 0)
						{
							DataRow dataRow = Data_MAT_Cotthep_Table.NewRow();
							num = -1;
							DataRow dataRow2;
							object Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22582)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22582)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22590)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22590)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22600)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22600)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21084)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21084)] = RuntimeHelpers.GetObjectValue(Return_Value);
							try
							{
								Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)]);
								clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
								dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = RuntimeHelpers.GetObjectValue(Return_Value);
							}
							catch (Exception projectError)
							{
								ProjectData.SetProjectError(projectError);
								dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = true;
								ProjectData.ClearProjectError();
							}
							Data_MAT_Cotthep_Table.Rows.Add(dataRow);
						}
						else if (Operators.CompareString(left, Data_MAT_Steel_Table.TableName, TextCompare: false) == 0)
						{
							DataRow dataRow3 = Data_MAT_Steel_Table.NewRow();
							num = -1;
							DataRow dataRow2;
							object Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow3)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow3)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow3)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22654)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22654)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow3)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22660)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22660)] = RuntimeHelpers.GetObjectValue(Return_Value);
							try
							{
								Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow3)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)]);
								clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
								dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = RuntimeHelpers.GetObjectValue(Return_Value);
							}
							catch (Exception projectError2)
							{
								ProjectData.SetProjectError(projectError2);
								dataRow3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = true;
								ProjectData.ClearProjectError();
							}
							Data_MAT_Steel_Table.Rows.Add(dataRow3);
						}
					}
					else
					{
						DataRow dataRow4 = Data_MAT_Betong_Table.NewRow();
						num = -1;
						DataRow dataRow2;
						object Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)] = RuntimeHelpers.GetObjectValue(Return_Value);
						Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)] = RuntimeHelpers.GetObjectValue(Return_Value);
						Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22482)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22482)] = RuntimeHelpers.GetObjectValue(Return_Value);
						Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492)] = RuntimeHelpers.GetObjectValue(Return_Value);
						Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22434)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22434)] = RuntimeHelpers.GetObjectValue(Return_Value);
						Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22442)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22442)] = RuntimeHelpers.GetObjectValue(Return_Value);
						Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22502)]);
						clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
						dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22502)] = RuntimeHelpers.GetObjectValue(Return_Value);
						try
						{
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466)] = RuntimeHelpers.GetObjectValue(Return_Value);
							Return_Value = RuntimeHelpers.GetObjectValue((dataRow2 = dataRow4)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)]);
							clsFunc.Return_Value_from_Array(xText, ref num, ref Return_Value);
							dataRow2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = RuntimeHelpers.GetObjectValue(Return_Value);
						}
						catch (Exception projectError3)
						{
							ProjectData.SetProjectError(projectError3);
							dataRow4[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22452)] = 0;
							dataRow4[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22466)] = 0;
							dataRow4[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22510)] = true;
							ProjectData.ClearProjectError();
						}
						Data_MAT_Betong_Table.Rows.Add(dataRow4);
					}
				}
				else
				{
					text = Strings.Mid(text2, checked(Strings.Len(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10402)) + 1));
				}
			}
			while (text2 != null);
			streamReader.Close();
		}
		catch (Exception projectError4)
		{
			ProjectData.SetProjectError(projectError4);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_077c;
		}
		result = true;
		goto IL_077c;
		IL_077c:
		return result;
	}

	public static void Khoi_tao_Vat_Lieu()
	{
		generatedMethod_0542();
		GgbW778GXP();
	}

	private static void GgbW778GXP()
	{
		Data_MAT_Betong_Table.Clear();
		Data_MAT_Cotthep_Table.Clear();
		if (!generatedMethod_0545(stringField_0540))
		{
			Interaction.MsgBox(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22694), MsgBoxStyle.Information, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15264));
			generatedMethod_0543();
		}
		else
		{
			generatedMethod_0545(CPGW8SNtRX);
		}
	}

	public static bool Hieu_Chinh_Vat_Lieu()
	{
		bool result;
		if (!generatedMethod_0544())
		{
			Interaction.MsgBox(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22770) + stringField_0541, MsgBoxStyle.Critical, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15264));
			result = false;
		}
		else
		{
			try
			{
				Process.Start(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22888)).WaitForExit();
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				Interaction.MsgBox(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22990), MsgBoxStyle.Information, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15264));
				result = false;
				ProjectData.ClearProjectError();
				goto IL_00e5;
			}
			if (File.Exists(stringField_0541))
			{
				Data_MAT_Betong_Table.Clear();
				Data_MAT_Cotthep_Table.Clear();
				Data_MAT_Steel_Table.Clear();
				if (!generatedMethod_0545(stringField_0541))
				{
					Interaction.MsgBox(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23308), MsgBoxStyle.Critical, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(15264));
					result = false;
					goto IL_00e5;
				}
				File.Delete(stringField_0541);
			}
			result = true;
		}
		goto IL_00e5;
		IL_00e5:
		return result;
	}

	public static ArrayList Get_MAT_Betong_Array()
	{
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row in Data_MAT_Betong_Table.Rows)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]));
		}
		return arrayList;
	}

	public static ArrayList Get_MAT_Cotthep_Array()
	{
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row in Data_MAT_Cotthep_Table.Rows)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]));
		}
		return arrayList;
	}

	public static ArrayList Get_MAT_Steel_Array()
	{
		ArrayList arrayList = new ArrayList();
		foreach (DataRow row in Data_MAT_Steel_Table.Rows)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(row[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416)]));
		}
		return arrayList;
	}

	public static STR_MAT_BETONG_INFO Return_MAT_Betong_Info_by_Label(string tLabel)
	{
		STR_MAT_BETONG_INFO result = default;
		result.Label = "";
		string filterExpression = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23378) + tLabel + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990);
		DataRow[] array = Data_MAT_Betong_Table.Select(filterExpression);
		if (array.Length > 0)
		{
			result = new STR_MAT_BETONG_INFO(array[0]);
		}
		return result;
	}

	public static STR_MAT_COTTHEP_INFO Return_MAT_Cotthep_Info_by_Label(string tLabel)
	{
		STR_MAT_COTTHEP_INFO result = default;
		result.Label = "";
		string filterExpression = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23378) + tLabel + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990);
		DataRow[] array = Data_MAT_Cotthep_Table.Select(filterExpression);
		if (array.Length > 0)
		{
			result = new STR_MAT_COTTHEP_INFO(array[0]);
		}
		return result;
	}

	public static STR_MAT_STEEL_INFO Return_MAT_Steel_Info_by_Label(string tLabel)
	{
		STR_MAT_STEEL_INFO result = default;
		result.Label = "";
		string filterExpression = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23378) + tLabel + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9990);
		DataRow[] array = Data_MAT_Steel_Table.Select(filterExpression);
		if (array.Length > 0)
		{
			result = new STR_MAT_STEEL_INFO(array[0]);
		}
		return result;
	}

	internal static bool rDlHn069eKa41a8cDNVn()
	{
		return sQ9b8N699TSlv6H1ly6o == null;
	}

	internal static clsFunc_MAT YWJmlU691uxRR3DZSe03()
	{
		return sQ9b8N699TSlv6H1ly6o;
	}
}
