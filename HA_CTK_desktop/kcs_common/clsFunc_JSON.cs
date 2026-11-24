using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_JSON
{
	private static clsFunc_JSON IbxbaH69EFT1TtW1ctNu;

	public clsFunc_JSON()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static bool Return_JSON_status_from_result(string result_text)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		JObject val = JObject.Parse(result_text);
		JValue val2 = (JValue)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21960));
		return Conversions.ToBoolean(val2.Value);
	}

	public static string Return_JSON_value_single_from_result(JObject result_object, string tag)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected Obj, but got Unknown
		JValue val = (JValue)((JToken)result_object).SelectToken(tag);
		return Conversions.ToString(val.Value);
	}

	public static string Return_JSON_value_single_from_result_string(string result_text, string tag)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		JObject val = JObject.Parse(result_text);
		JValue val2 = (JValue)((JToken)val).SelectToken(tag);
		return Conversions.ToString(val2.Value);
	}

	public static string Return_JSON_value_array_from_result(string result_text, string tag)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		JObject val = JObject.Parse(result_text);
		JArray val2 = (JArray)((JToken)val).SelectToken(tag);
		return ((JToken)val2).ToString();
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object DataTag_JObject_to_Object(string xobject)
	{
		Dictionary<string, string> dictionary = JsonConvert.DeserializeObject<Dictionary<string, string>>(xobject);
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		foreach (KeyValuePair<string, string> item in dictionary)
		{
			kCS_DATA_Tag_Object.Add(item.Key, item.Value);
		}
		return kCS_DATA_Tag_Object;
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array DataTag_JArray_to_Array(string xobject)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array kCS_DATA_Tag_Array = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array();
		JArray val = JArray.Parse(xobject);
		foreach (JObject item in val)
		{
			JObject val2 = item;
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object new_object = DataTag_JObject_to_Object(((JToken)val2).ToString());
			kCS_DATA_Tag_Array.Add(new_object);
		}
		return kCS_DATA_Tag_Array;
	}

	public static List<T> Return_JSON_UpdateArray_from_responseString<T>(string responseString, string data_name)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		JObject val = JObject.Parse(responseString);
		JObject val2 = (JObject)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976));
		JArray val3 = (JArray)((JToken)val2).SelectToken(data_name);
		List<T> list = new List<T>();
		foreach (JObject item2 in val3)
		{
			JObject val4 = item2;
			T item = JSON_Convert_StringToClass<T>(((JToken)val4).ToString());
			list.Add(item);
		}
		return list;
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array Return_JSON_UpdateArray_from_responseString(string responseString, string data_name)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected Obj, but got Unknown
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array kCS_DATA_Tag_Array = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array();
		JObject val = JObject.Parse(responseString);
		JObject val2 = (JObject)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976));
		JArray val3 = (JArray)((JToken)val2).SelectToken(data_name);
		foreach (JObject item in val3)
		{
			JObject val4 = item;
			clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object new_object = DataTag_JObject_to_Object(((JToken)val4).ToString());
			kCS_DATA_Tag_Array.Add(new_object);
		}
		return kCS_DATA_Tag_Array;
	}

	public static string Return_JSON_api_token_from_result(string result_text)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		string text = "";
		JObject val = JObject.Parse(result_text);
		JValue val2 = (JValue)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21960));
		if (Operators.ConditionalCompareObjectEqual(val2.Value, false, TextCompare: false))
		{
			return "";
		}
		JObject val3 = (JObject)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976));
		return (string)((JToken)val3).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(20746));
	}

	public static int Return_JSON_object_id_from_result(string result_text)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		JObject val = JObject.Parse(result_text);
		JValue val2 = (JValue)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21960));
		if (!Operators.ConditionalCompareObjectEqual(val2.Value, false, TextCompare: false))
		{
			return (int)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976));
		}
		return 0;
	}

	public static string Return_JSON_data_from_result(string result_text)
	{
		JObject val = JObject.Parse(result_text);
		return ((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976)).ToString();
	}

	public static string Return_JSON_message_from_result(string result_text)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		JObject val = JObject.Parse(result_text);
		_ = (JValue)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21960));
		return ((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21988)).ToString();
	}

	public static string JSON_Convert_Class_to_JSON(object xobject)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		JValue val = (JValue)(JToken)(JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(xobject)));
		return val.ToString();
	}

	public static string JSON_Convert_Class_to_String(object xobject)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		JValue val = (JValue)(JToken)(JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(xobject)));
		return val.ToString();
	}

	public static string JSON_Convert_List_to_JSON<T>(List<T> xlist)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		JValue val = (JValue)(JToken)(JsonConvert.SerializeObject((object)xlist));
		return val.ToString();
	}

	public static string JSON_Convert_List_to_String<T>(List<T> xlist)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		JValue val = (JValue)(JToken)(JsonConvert.SerializeObject((object)xlist));
		return val.ToString();
	}

	public static List<T> JSON_Convert_String_to_List<T>(string xText)
	{
		List<T> result;
		try
		{
			List<T> list = JsonConvert.DeserializeObject<List<T>>(xText);
			result = list;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = new List<T>();
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static T JSON_Convert_StringToClass<T>(string jsonString)
	{
		T result;
		try
		{
			return JsonConvert.DeserializeObject<T>(jsonString);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = default;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static string JSON_Convert_Datatable_to_JSON(DataTable xtable)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		JValue val = (JValue)(JToken)(JsonConvert.SerializeObject((object)xtable, (Formatting)1));
		return val.ToString();
	}

	public static string JSON_Convert_ArrayOfObject_to_JSON(ArrayList xArray)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected Obj, but got Unknown
		JArray val = new JArray();
		foreach (object item in xArray)
		{
			object objectValue = RuntimeHelpers.GetObjectValue(item);
			JValue val2 = (JValue)(JToken)(JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(objectValue)));
			val.Add((JToken)(object)val2);
		}
		return ((JToken)val).ToString();
	}

	public static string JSON_Convert_String_to_SafeContent(string xText)
	{
		return JsonConvert.SerializeObject((object)xText);
	}

	public static string Return_JSON_result_from_openai_response(string result_text)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected Obj, but got Unknown
		string result = "";
		JObject val = JObject.Parse(result_text);
		JArray val2 = (JArray)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976));
		JObject val3 = (JObject)val2[0];
		JArray val4 = (JArray)((JToken)val3).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21998));
		foreach (JObject item in val4)
		{
			JObject val5 = item;
			if ((string)((JToken)val5).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22016)) == LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22028))
			{
				result = (string)((JToken)val5).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22028)).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22040));
				break;
			}
		}
		return result;
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object Return_JSON_tokens_from_openai_assistant_run_response(string result_text)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		JObject val = JObject.Parse(result_text);
		JObject val2 = (JObject)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22054));
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22068), (string)((JToken)val2).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22082)));
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22112), (string)((JToken)val2).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22128)));
		return kCS_DATA_Tag_Object;
	}

	public static string JSON_ClassToString<T>(T xobject)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		JValue val = (JValue)(JToken)(JsonConvert.SerializeObject((object)xobject));
		return val.ToString();
	}

	public static T JSON_StringToClass<T>(string jsonString)
	{
		T result;
		try
		{
			return JsonConvert.DeserializeObject<T>(jsonString);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = default;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static ArrayList JSON_StringToObjectArray<T>(string jsonString)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		ArrayList arrayList = new ArrayList();
		JArray val = JArray.Parse(jsonString);
		foreach (JObject item in val)
		{
			JObject val2 = item;
			T val3 = JsonConvert.DeserializeObject<T>(((JToken)val2).ToString());
			arrayList.Add(val3);
		}
		return arrayList;
	}

	public static ArrayList JSON_StringToObjectArray<T>(string responseString, string from_token)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		ArrayList arrayList = new ArrayList();
		JObject val = JObject.Parse(responseString);
		JObject val2 = (JObject)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21976));
		JArray val3 = (JArray)((JToken)val2).SelectToken(from_token);
		foreach (JObject item in val3)
		{
			JObject val4 = item;
			T val5 = JsonConvert.DeserializeObject<T>(((JToken)val4).ToString());
			arrayList.Add(val5);
		}
		return arrayList;
	}

	static clsFunc_JSON()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool kccP6v69ieQwLqxMnqSI()
	{
		return IbxbaH69EFT1TtW1ctNu == null;
	}

	internal static clsFunc_JSON WTWMEK69U88g25MRja9o()
	{
		return IbxbaH69EFT1TtW1ctNu;
	}
}
