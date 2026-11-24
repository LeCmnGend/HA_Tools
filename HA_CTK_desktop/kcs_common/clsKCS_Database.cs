using System;
using System.Collections;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0081;

namespace kcs_common;

public class clsKCS_Database
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__18_002D0
	{
		public string _0024VB_0024Local_col_name;

		private static _Closure_0024__18_002D0 cvk8QT6oo9x3cZGVtdrL;

		public _Closure_0024__18_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal long _Lambda_0024__0(DataRow row)
		{
			return row.Field<long>(_0024VB_0024Local_col_name);
		}

		static _Closure_0024__18_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool IujaCG6of2oesVdtqq7E()
		{
			return cvk8QT6oo9x3cZGVtdrL == null;
		}

		internal static _Closure_0024__18_002D0 OFToYX6oub3UCGQm360V()
		{
			return cvk8QT6oo9x3cZGVtdrL;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__19_002D0
	{
		public string _0024VB_0024Local_col_name;

		internal static _Closure_0024__19_002D0 IDSZC56oAa5U6mE26Fk5;

		public _Closure_0024__19_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal decimal _Lambda_0024__0(DataRow row)
		{
			return row.Field<decimal>(_0024VB_0024Local_col_name);
		}

		static _Closure_0024__19_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool CLUyns6oMm51q5MPMVoe()
		{
			return IDSZC56oAa5U6mE26Fk5 == null;
		}

		internal static _Closure_0024__19_002D0 h51ijO6oJFkPDGpHsO6a()
		{
			return IDSZC56oAa5U6mE26Fk5;
		}
	}

	public DataTable xTable;

	private Type wPlWKYXTFY;

	private bool booleanField_0584;

	private static clsKCS_Database sFY5Ts69zgcENRRtU4KB;

	public clsKCS_Database(Type _xtype, string _xname = "")
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		wPlWKYXTFY = _xtype;
		xTable = new DataTable();
		xTable.TableName = wPlWKYXTFY.Name;
		if (Operators.CompareString(_xname, "", TextCompare: false) != 0)
		{
			xTable.TableName = _xname;
		}
		PropertyInfo[] properties = wPlWKYXTFY.GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			string left = Strings.UCase(propertyInfo.PropertyType.Name);
			DataColumn dataColumn = ((Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) != 0) ? new DataColumn(propertyInfo.Name, propertyInfo.PropertyType) : new DataColumn(propertyInfo.Name, typeof(string)));
			if (Operators.CompareString(Strings.UCase(propertyInfo.Name), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948), TextCompare: false) == 0)
			{
				dataColumn.AutoIncrement = true;
				dataColumn.AutoIncrementSeed = 1L;
			}
			xTable.Columns.Add(dataColumn);
		}
	}

	public int Add_Row(object xvalue)
	{
		while (booleanField_0584)
		{
		}
		booleanField_0584 = true;
		PropertyInfo[] properties = wPlWKYXTFY.GetProperties();
		DataRow dataRow = xTable.NewRow();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			string name = propertyInfo.Name;
			object objectValue = RuntimeHelpers.GetObjectValue(propertyInfo.GetValue(RuntimeHelpers.GetObjectValue(xvalue)));
			if (Operators.CompareString(Strings.UCase(name), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948), TextCompare: false) == 0)
			{
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(objectValue)) && Operators.ConditionalCompareObjectGreater(objectValue, 0, TextCompare: false))
				{
					dataRow[name] = RuntimeHelpers.GetObjectValue(objectValue);
				}
			}
			else if (Operators.CompareString(Strings.UCase(propertyInfo.PropertyType.Name), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) != 0)
			{
				if (Operators.CompareString(Strings.UCase(propertyInfo.PropertyType.Name), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23956), TextCompare: false) != 0)
				{
					dataRow[name] = RuntimeHelpers.GetObjectValue(objectValue);
				}
				else if (!((objectValue == null) | Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue))))
				{
					dataRow[name] = RuntimeHelpers.GetObjectValue(objectValue);
				}
				else
				{
					dataRow[name] = "";
				}
			}
			else
			{
				dataRow[name] = GeneratedType_0101.rWjnsKFB2m(Conversions.ToDate(objectValue));
			}
		}
		xTable.Rows.Add(dataRow);
		booleanField_0584 = false;
		return Conversions.ToInteger(dataRow[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)]);
	}

	public ArrayList Select_Row(string condition, string orderBy = "")
	{
		while (booleanField_0584)
		{
		}
		booleanField_0584 = true;
		ArrayList arrayList = new ArrayList();
		DataRow[] array = xTable.Select(condition, orderBy);
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(FormatterServices.GetUninitializedObject(wPlWKYXTFY));
			PropertyInfo[] properties = wPlWKYXTFY.GetProperties();
			PropertyInfo[] array3 = properties;
			foreach (PropertyInfo propertyInfo in array3)
			{
				string name = propertyInfo.Name;
				object objectValue2 = RuntimeHelpers.GetObjectValue(dataRow[name]);
				string left = Strings.UCase(propertyInfo.PropertyType.Name);
				if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) == 0)
				{
					if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2)) | (objectValue2 == null))
					{
						propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), clsSYS_VAR.SYS_VALUE_NullTime);
					}
					else
					{
						propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), DateTime.Parse(Conversions.ToString(objectValue2)));
					}
				}
				else if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23972), TextCompare: false) != 0 && Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23990), TextCompare: false) != 0 && Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24004), TextCompare: false) != 0)
				{
					if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24018), TextCompare: false) == 0)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2)) | (objectValue2 == null))
						{
							propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), false);
						}
						else
						{
							propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), RuntimeHelpers.GetObjectValue(objectValue2));
						}
					}
					else if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23956), TextCompare: false) == 0)
					{
						if (Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2)) | (objectValue2 == null))
						{
							propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), "");
						}
						else
						{
							propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), RuntimeHelpers.GetObjectValue(objectValue2));
						}
					}
					else
					{
						propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), RuntimeHelpers.GetObjectValue(objectValue2));
					}
				}
				else if (!(Information.IsDBNull(RuntimeHelpers.GetObjectValue(objectValue2)) | (objectValue2 == null)))
				{
					propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), RuntimeHelpers.GetObjectValue(objectValue2));
				}
				else
				{
					propertyInfo.SetValue(RuntimeHelpers.GetObjectValue(objectValue), 0);
				}
			}
			arrayList.Add(RuntimeHelpers.GetObjectValue(objectValue));
		}
		booleanField_0584 = false;
		return arrayList;
	}

	public object Select_Row_First(string condition, string orderBy = "")
	{
		ArrayList arrayList = Select_Row(condition, orderBy);
		if (arrayList.Count > 0)
		{
			return arrayList[0];
		}
		return null;
	}

	public ArrayList Select_All()
	{
		return Select_Row("");
	}

	public object Get_FirstRow()
	{
		return Select_Row_First("");
	}

	public object Get_LastRow()
	{
		ArrayList arrayList = Select_Row("");
		if (arrayList.Count > 0)
		{
			return arrayList[checked(arrayList.Count - 1)];
		}
		return null;
	}

	public object Select_by_ID(int id)
	{
		return Select_Row_First(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24036) + Conversions.ToString(id));
	}

	public void Update_Row(object xvalue)
	{
		while (booleanField_0584)
		{
		}
		booleanField_0584 = true;
		try
		{
			PropertyInfo property = wPlWKYXTFY.GetProperty(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310));
			int num = Conversions.ToInteger(property.GetValue(RuntimeHelpers.GetObjectValue(xvalue)));
			DataRow[] array = xTable.Select(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24036) + Conversions.ToString(num));
			if (array.Length == 0)
			{
				return;
			}
			foreach (PropertyInfo runtimeProperty in wPlWKYXTFY.GetRuntimeProperties())
			{
				string name = runtimeProperty.Name;
				object objectValue = RuntimeHelpers.GetObjectValue(runtimeProperty.GetValue(RuntimeHelpers.GetObjectValue(xvalue)));
				if (Operators.CompareString(Strings.UCase(runtimeProperty.PropertyType.Name), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) == 0)
				{
					array[0][name] = GeneratedType_0101.rWjnsKFB2m(Conversions.ToDate(objectValue));
				}
				else
				{
					array[0][name] = RuntimeHelpers.GetObjectValue(objectValue);
				}
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
		booleanField_0584 = false;
	}

	public void Delete_Row(string condition)
	{
		while (booleanField_0584)
		{
		}
		booleanField_0584 = true;
		DataRow[] array = xTable.Select(condition);
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			dataRow.Delete();
		}
		booleanField_0584 = false;
	}

	public void Delete_by_ID(int id)
	{
		Delete_Row(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24036) + Conversions.ToString(id));
	}

	public void Clear()
	{
		while (booleanField_0584)
		{
		}
		booleanField_0584 = true;
		xTable.Clear();
		xTable.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementStep = -1L;
		xTable.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementSeed = -1L;
		xTable.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementStep = 1L;
		xTable.Columns[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].AutoIncrementSeed = 1L;
		booleanField_0584 = false;
	}

	public int RowCount()
	{
		while (booleanField_0584)
		{
		}
		return xTable.Rows.Count;
	}

	public string TableName()
	{
		return xTable.TableName;
	}

	public ArrayList Get_Column_to_Array(string colName, string xCondition = "")
	{
		ArrayList arrayList = new ArrayList();
		DataRow[] array = xTable.Select(xCondition);
		foreach (DataRow dataRow in array)
		{
			arrayList.Add(RuntimeHelpers.GetObjectValue(dataRow[colName]));
		}
		return arrayList;
	}

	public long Get_SumColumn(string xCondition, string col_name)
	{
		_Closure_0024__18_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__18_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_col_name = col_name;
		return xTable.Select(xCondition).Sum([SpecialName] (DataRow row) => row.Field<long>(CS_0024_003C_003E8__locals2._0024VB_0024Local_col_name));
	}

	public decimal Get_SumColumn_Decimal(string xCondition, string col_name)
	{
		_Closure_0024__19_002D0 CS_0024_003C_003E8__locals2 = new _Closure_0024__19_002D0();
		CS_0024_003C_003E8__locals2._0024VB_0024Local_col_name = col_name;
		long value = Convert.ToInt64(xTable.Select(xCondition).Sum([SpecialName] (DataRow row) => row.Field<decimal>(CS_0024_003C_003E8__locals2._0024VB_0024Local_col_name)));
		return new decimal(value);
	}

	static clsKCS_Database()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool g2cLBe6eTkF4fpLbp3Ey()
	{
		return sFY5Ts69zgcENRRtU4KB == null;
	}

	internal static clsKCS_Database F5btWv6e61glCcnMkbBN()
	{
		return sFY5Ts69zgcENRRtU4KB;
	}
}
