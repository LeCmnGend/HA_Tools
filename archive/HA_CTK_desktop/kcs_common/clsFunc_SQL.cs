using System;
using System.Collections;
using System.Data;
using Microsoft.VisualBasic.CompilerServices;
using MySql.Data.MySqlClient;
using Newtonsoft.Json;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0032;
using GeneratedNamespace_0054;
using GeneratedNamespace_0080;

namespace kcs_common;

public class clsFunc_SQL
{
	public static MySqlConnection SQL_Connection;

	public static string SQL_Server;

	public static string SQL_Username;

	public static string SQL_Password;

	public static string SQL_Database;

	internal static clsFunc_SQL YHiFVN69uErOZ37f9m9V;

	public clsFunc_SQL()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	private static string generatedMethod_0575()
	{
		return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23442) + SQL_Server + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23460) + SQL_Username + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23482) + SQL_Password + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23506) + SQL_Database + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23530);
	}

	private static int v3kWyw3XXS(object P_0, object P_1)
	{
		int result = 0;
		if (!((MySqlDataReader)P_0).IsDBNull(((MySqlDataReader)P_0).GetOrdinal((string)P_1)))
		{
			result = Conversions.ToInteger(((MySqlDataReader)P_0).GetString(((MySqlDataReader)P_0).GetOrdinal((string)P_1)));
		}
		return result;
	}

	private static decimal mgVWFecFCk(object P_0, object P_1)
	{
		if (!((MySqlDataReader)P_0).IsDBNull(((MySqlDataReader)P_0).GetOrdinal((string)P_1)))
		{
			return Conversions.ToDecimal(((MySqlDataReader)P_0).GetString(((MySqlDataReader)P_0).GetOrdinal((string)P_1)));
		}
		decimal result = default;
		return result;
	}

	private static bool exIWvHAnoI(object P_0, object P_1)
	{
		if (!((MySqlDataReader)P_0).IsDBNull(((MySqlDataReader)P_0).GetOrdinal((string)P_1)))
		{
			return Conversions.ToBoolean(((MySqlDataReader)P_0).GetString(((MySqlDataReader)P_0).GetOrdinal((string)P_1)));
		}
		bool result = default;
		return result;
	}

	private static string YWKWDBJpEl(object P_0, object P_1)
	{
		string result = "";
		if (!((MySqlDataReader)P_0).IsDBNull(((MySqlDataReader)P_0).GetOrdinal((string)P_1)))
		{
			result = ((MySqlDataReader)P_0).GetValue(((MySqlDataReader)P_0).GetOrdinal((string)P_1)).ToString();
		}
		return result;
	}

	private static DateTime l7CWZQvISG(object P_0, object P_1)
	{
		if (!((MySqlDataReader)P_0).IsDBNull(((MySqlDataReader)P_0).GetOrdinal((string)P_1)))
		{
			return DateTime.Parse(((MySqlDataReader)P_0).GetString(((MySqlDataReader)P_0).GetOrdinal((string)P_1)));
		}
		DateTime result = default;
		return result;
	}

	private static DateTime dyCWNUlyEp(object P_0, object P_1)
	{
		if (!((MySqlDataReader)P_0).IsDBNull(((MySqlDataReader)P_0).GetOrdinal((string)P_1)))
		{
			return DateTime.Parse(((MySqlDataReader)P_0).GetString(((MySqlDataReader)P_0).GetOrdinal((string)P_1)));
		}
		DateTime result = default;
		return result;
	}

	public static bool SQL_Connect_Start(string server_name, string user_name, string password, string database_name)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		SQL_Server = server_name;
		SQL_Username = user_name;
		SQL_Password = password;
		SQL_Database = database_name;
		string connectionString = generatedMethod_0575();
		SQL_Connection = new MySqlConnection();
		SQL_Connection.ConnectionString = connectionString;
		bool result;
		try
		{
			SQL_Connection.Open();
			result = true;
		}
		catch (MySqlException ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			result = false;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static void SQL_Connect_Close()
	{
		try
		{
			SQL_Connection.Close();
			SQL_Connection.Dispose();
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	public static bool SQL_CheckConnection()
	{
		bool result;
		try
		{
			if (!SQL_Connection.Ping())
			{
				result = SQL_Connect_Start(SQL_Server, SQL_Username, SQL_Password, SQL_Database);
				goto IL_0043;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_0043;
		}
		result = true;
		goto IL_0043;
		IL_0043:
		return result;
	}

	public static ArrayList SQL_GetData(string table_name, string condition, string[] colname_list, bool isWithPing = false)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		ArrayList arrayList = new ArrayList();
		ArrayList result;
		if (isWithPing && !SQL_CheckConnection())
		{
			result = arrayList;
		}
		else
		{
			string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23664) + table_name;
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468) + condition;
			MySqlCommand val = new MySqlCommand(text, SQL_Connection);
			try
			{
				MySqlDataReader val2 = val.ExecuteReader();
				try
				{
					while (val2.Read())
					{
						ArrayList arrayList2 = new ArrayList();
						foreach (string text2 in colname_list)
						{
							string new_tag = text2;
							string text3 = YWKWDBJpEl(val2, text2);
							arrayList2.Add(new clsSYS_DATA_Tag.STR_DATA_TAG(new_tag, GeneratedType_0104.xMHBtMgwxI(text3)));
						}
						arrayList.Add(DBCTCHnml0Rnqd9kFvb.stWnWKFc7o(arrayList2));
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = arrayList;
				ProjectData.ClearProjectError();
				goto IL_00eb;
			}
			result = arrayList;
		}
		goto IL_00eb;
		IL_00eb:
		return result;
	}

	public static string SQL_GetData_toJsonString(string table_name, string condition)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		string text = "";
		string text2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23664) + table_name;
		text2 = text2 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468) + condition;
		MySqlCommand val = new MySqlCommand(text2, SQL_Connection);
		string result;
		try
		{
			MySqlDataReader val2 = val.ExecuteReader();
			try
			{
				DataTable dataTable = new DataTable();
				dataTable.Load((IDataReader)val2);
				text = JsonConvert.SerializeObject((object)dataTable, (Formatting)1);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = text;
			ProjectData.ClearProjectError();
			goto IL_0084;
		}
		result = text;
		goto IL_0084;
		IL_0084:
		return result;
	}

	public static int SQL_InsertData(string table_name, ArrayList value_array, bool isWithPing = false)
	{
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		int result;
		if (isWithPing && !SQL_CheckConnection())
		{
			result = 0;
		}
		else
		{
			ArrayList arrayList = new ArrayList();
			ArrayList arrayList2 = new ArrayList();
			foreach (object item in value_array)
			{
				clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
				arrayList.Add(sTR_DATA_TAG.data_tag);
				arrayList2.Add(sTR_DATA_TAG.data_value);
			}
			string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474) + GeneratedType_0100.dPQYhod9Uh(arrayList, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480);
			string text2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4474) + GeneratedType_0100.dPQYhod9Uh(arrayList2, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788)) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4480);
			string text3 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23696) + table_name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468);
			text3 = text3 + text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23724);
			text3 += GeneratedType_0104.OfvBj7OD0g(text2);
			text3 += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23744);
			MySqlCommand val = new MySqlCommand(text3, SQL_Connection);
			try
			{
				int num = Conversions.ToInteger(val.ExecuteScalar());
				result = num;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = 0;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	public static bool SQL_UpdateData(string table_name, ArrayList value_array, string condition, bool isWithPing = false)
	{
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		bool result;
		if (isWithPing && !SQL_CheckConnection())
		{
			result = false;
		}
		else
		{
			ArrayList arrayList = new ArrayList();
			foreach (object item in value_array)
			{
				clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item == null) ? default(clsSYS_DATA_Tag.STR_DATA_TAG) : ((clsSYS_DATA_Tag.STR_DATA_TAG)item));
				string data_tag = sTR_DATA_TAG.data_tag;
				data_tag += LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23800);
				data_tag += GeneratedType_0104.OfvBj7OD0g(sTR_DATA_TAG.data_value);
				arrayList.Add(data_tag);
			}
			string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23810) + table_name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23828);
			text += GeneratedType_0100.dPQYhod9Uh(arrayList, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(5788));
			text = text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4468) + condition;
			MySqlCommand val = new MySqlCommand(text, SQL_Connection);
			try
			{
				val.ExecuteNonQuery();
				result = true;
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				result = false;
				ProjectData.ClearProjectError();
			}
		}
		return result;
	}

	static clsFunc_SQL()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool BDdb2h69Avm1pfppaHi1()
	{
		return YHiFVN69uErOZ37f9m9V == null;
	}

	internal static clsFunc_SQL X8vtcg69MTHS1q64yCVq()
	{
		return YHiFVN69uErOZ37f9m9V;
	}
}
