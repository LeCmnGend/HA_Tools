using System;
using System.Collections;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;
using SbudETorNaD1NcbNFmu;
using GeneratedNamespace_0024;
using TEgiIpq4XelSMI4I2c7;
using GeneratedNamespace_0081;

namespace kcs_common;

public class clsKCS_DATA_Tag_v2
{
	public class KCS_DATA_Tag_Value
	{
		private string stringField_0589;

		private string znfpaj4N3h;

		private static KCS_DATA_Tag_Value U2Aj7T6f4ORmsCQ7xyJI;

		public string data_tag
		{
			get
			{
				return stringField_0589;
			}
			set
			{
				stringField_0589 = value;
			}
		}

		public string data_value
		{
			get
			{
				return znfpaj4N3h;
			}
			set
			{
				znfpaj4N3h = value;
			}
		}

		public KCS_DATA_Tag_Value(string new_tag, string new_value)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			data_tag = new_tag;
			data_value = new_value;
		}

		public KCS_DATA_Tag_Value(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public string Get_to_String()
		{
			string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19904) + data_tag + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062) + data_value + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19910);
			return GeneratedType_0103.K7fBDfGvFE(text);
		}

		public void Set_from_String(string xText)
		{
			if (Operators.CompareString(Strings.Left(xText, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19904), TextCompare: false) == 0)
			{
				xText = Strings.Mid(xText, 2);
			}
			if (Operators.CompareString(Strings.Right(xText, 1), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19910), TextCompare: false) == 0)
			{
				xText = Strings.Left(xText, checked(Strings.Len(xText) - 1));
			}
			string[] array = xText.Split(':');
			string text = generatedMethod_0587(array, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062));
			data_tag = array[0];
			data_value = GeneratedType_0103.MT7BZmk5eY(text);
		}

		static KCS_DATA_Tag_Value()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool DC9ApG6fl2AU21sH2YRn()
		{
			return U2Aj7T6f4ORmsCQ7xyJI == null;
		}

		internal static KCS_DATA_Tag_Value TFb7Uu6fyIWkiURo2FKd()
		{
			return U2Aj7T6f4ORmsCQ7xyJI;
		}
	}

	public class KCS_DATA_Tag_Object
	{
		public ArrayList value_array;

		internal static KCS_DATA_Tag_Object ensDHH6fFkpVlwGmaJgO;

		public KCS_DATA_Tag_Object()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			value_array = new ArrayList();
		}

		public KCS_DATA_Tag_Object(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public void Add(string new_tag, string new_value)
		{
			value_array.Add(new KCS_DATA_Tag_Value(new_tag, new_value));
		}

		public string Get_Value_by_Tag(string tag_name)
		{
			string result = "";
			foreach (KCS_DATA_Tag_Value item in value_array)
			{
				if (Operators.CompareString(Strings.UCase(item.data_tag), Strings.UCase(tag_name), TextCompare: false) == 0)
				{
					result = item.data_value;
					break;
				}
			}
			return result;
		}

		public void Set_Value_by_Tag(string tag_name, string set_value)
		{
			ArrayList arrayList = new ArrayList();
			foreach (KCS_DATA_Tag_Value item in value_array)
			{
				if (Operators.CompareString(item.data_tag, tag_name, TextCompare: false) == 0)
				{
					KCS_DATA_Tag_Value value = new KCS_DATA_Tag_Value(tag_name, set_value);
					arrayList.Add(value);
				}
				else
				{
					arrayList.Add(item);
				}
			}
			value_array.Clear();
			value_array.AddRange(arrayList);
		}

		public string Get_to_String()
		{
			return DataTag_Array_to_String(value_array);
		}

		public void Set_from_String(string xText)
		{
			value_array = new ArrayList();
			ArrayList arrayList = DataTag_String_to_Array(xText);
			foreach (object item in arrayList)
			{
				string xText2 = Conversions.ToString(item);
				value_array.Add(new KCS_DATA_Tag_Value(xText2));
			}
		}

		public KCS_DATA_Tag_Object Get_Null()
		{
			return new KCS_DATA_Tag_Object();
		}

		public bool isNull()
		{
			if (value_array.Count == 0)
			{
				return true;
			}
			return false;
		}

		static KCS_DATA_Tag_Object()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool InqmjX6fvACSl3nH4SRa()
		{
			return ensDHH6fFkpVlwGmaJgO == null;
		}

		internal static KCS_DATA_Tag_Object qHmUAo6fDxDaKrc1GRrK()
		{
			return ensDHH6fFkpVlwGmaJgO;
		}
	}

	public class KCS_DATA_Tag_Array
	{
		public ArrayList object_array;

		private static KCS_DATA_Tag_Array kaXnKL6fZARS9AyavHxF;

		public KCS_DATA_Tag_Array()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			object_array = new ArrayList();
		}

		public KCS_DATA_Tag_Array(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public void Add(KCS_DATA_Tag_Object new_object)
		{
			object_array.Add(new_object);
		}

		public void Clear()
		{
			object_array = new ArrayList();
		}

		public int Count()
		{
			return object_array.Count;
		}

		public string Find_Value(string match_tag, string match_value, string find_tag)
		{
			string result = "";
			foreach (KCS_DATA_Tag_Object item in object_array)
			{
				if (Operators.CompareString(item.Get_Value_by_Tag(match_tag), match_value, TextCompare: false) == 0)
				{
					result = item.Get_Value_by_Tag(find_tag);
				}
			}
			return result;
		}

		public bool Set_Value(string match_tag, string match_value, string find_tag, string update_value)
		{
			ArrayList arrayList = new ArrayList();
			bool flag = default;
			foreach (KCS_DATA_Tag_Object item in object_array)
			{
				if (Operators.CompareString(item.Get_Value_by_Tag(match_tag), match_value, TextCompare: false) == 0)
				{
					item.Set_Value_by_Tag(find_tag, update_value);
					flag = true;
				}
				arrayList.Add(item);
			}
			if (!flag)
			{
				return false;
			}
			object_array.Clear();
			object_array.AddRange(arrayList);
			return true;
		}

		public void Remove_Object(string match_tag, string match_value)
		{
			checked
			{
				int num = object_array.Count - 1;
				int index = default;
				for (int i = 0; i <= num; i++)
				{
					KCS_DATA_Tag_Object kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)object_array[i];
					if (Operators.CompareString(kCS_DATA_Tag_Object.Get_Value_by_Tag(match_tag), match_value, TextCompare: false) == 0)
					{
						index = i;
						break;
					}
				}
				object_array.RemoveAt(index);
			}
		}

		public KCS_DATA_Tag_Object Get_First()
		{
			if (object_array.Count > 0)
			{
				return (KCS_DATA_Tag_Object)object_array[0];
			}
			return null;
		}

		public KCS_DATA_Tag_Object Get_Last()
		{
			if (object_array.Count <= 0)
			{
				return null;
			}
			return (KCS_DATA_Tag_Object)object_array[checked(object_array.Count - 1)];
		}

		public ArrayList Get_Array_by_Tag(string tag_name)
		{
			ArrayList arrayList = new ArrayList();
			foreach (KCS_DATA_Tag_Object item in object_array)
			{
				arrayList.Add(item.Get_Value_by_Tag(tag_name));
			}
			return arrayList;
		}

		public void Update_AtLast(KCS_DATA_Tag_Object tag_object)
		{
			object_array[checked(object_array.Count - 1)] = tag_object;
		}

		public void SortByTag(string tag_name)
		{
			checked
			{
				int num = object_array.Count - 2;
				for (int i = 0; i <= num; i++)
				{
					int num2 = i + 1;
					int num3 = object_array.Count - 1;
					for (int j = num2; j <= num3; j++)
					{
						KCS_DATA_Tag_Object kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)object_array[i];
						KCS_DATA_Tag_Object kCS_DATA_Tag_Object2 = (KCS_DATA_Tag_Object)object_array[j];
						if (Operators.CompareString(kCS_DATA_Tag_Object.Get_Value_by_Tag(tag_name), kCS_DATA_Tag_Object2.Get_Value_by_Tag(tag_name), TextCompare: false) > 0)
						{
							ArrayList arrayList = object_array;
							int index;
							object Value_ = RuntimeHelpers.GetObjectValue(arrayList[index = i]);
							ArrayList arrayList2;
							int index2;
							object Value_2 = RuntimeHelpers.GetObjectValue((arrayList2 = object_array)[index2 = j]);
							Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
							arrayList2[index2] = RuntimeHelpers.GetObjectValue(Value_2);
							arrayList[index] = RuntimeHelpers.GetObjectValue(Value_);
						}
					}
				}
			}
		}

		public string Get_to_String()
		{
			ArrayList arrayList = new ArrayList();
			foreach (KCS_DATA_Tag_Object item in object_array)
			{
				arrayList.Add(item.Get_to_String());
			}
			return DataTag_UniversalArray_to_String(arrayList);
		}

		public void Set_from_String(string xText)
		{
			object_array = new ArrayList();
			ArrayList arrayList = DataTag_UniversalString_to_Array(xText);
			foreach (object item in arrayList)
			{
				string xText2 = Conversions.ToString(item);
				KCS_DATA_Tag_Object value = new KCS_DATA_Tag_Object(xText2);
				object_array.Add(value);
			}
		}

		static KCS_DATA_Tag_Array()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool WMO0Ti6fNYTvq959BGnt()
		{
			return kaXnKL6fZARS9AyavHxF == null;
		}

		internal static KCS_DATA_Tag_Array vS9JCx6f0iAXRVOw9Stn()
		{
			return kaXnKL6fZARS9AyavHxF;
		}
	}

	public const int KCS_DataTag_Object_Type_01_Value = 1;

	public const int KCS_DataTag_Object_Type_02_Object = 2;

	public const int KCS_DataTag_Object_Type_03_Array = 3;

	internal static clsKCS_DATA_Tag_v2 Q4uPpq6eOiqpGMFuh38P;

	public clsKCS_DATA_Tag_v2()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static ArrayList DataTag_String_to_Array(string xText)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString(xText, "", TextCompare: false) == 0)
		{
			return arrayList;
		}
		checked
		{
			if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19904)) >= 0)
			{
				if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19910)) >= 0)
				{
					int num = 1;
					while (num < Strings.Len(xText))
					{
						int num2 = 1;
						int num3 = num + 1;
						int num4 = Strings.Len(xText);
						for (int i = num3; i <= num4; i++)
						{
							string left = Strings.Mid(xText, i, 1);
							if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19904), TextCompare: false) == 0)
							{
								num2++;
							}
							if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19910), TextCompare: false) == 0)
							{
								num2--;
							}
							if (num2 == 0)
							{
								string value = Strings.Mid(xText, num, i - num + 1);
								arrayList.Add(value);
								num = i + 1;
								break;
							}
						}
					}
					return arrayList;
				}
				return arrayList;
			}
			return arrayList;
		}
	}

	public static string DataTag_Array_to_String(ArrayList xArray)
	{
		if (xArray.Count != 0)
		{
			ArrayList arrayList = new ArrayList();
			foreach (KCS_DATA_Tag_Value item in xArray)
			{
				arrayList.Add(item.Get_to_String());
			}
			return generatedMethod_0588(arrayList, "");
		}
		return "";
	}

	public static ArrayList DataTag_UniversalString_to_Array(string xText)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString(xText, "", TextCompare: false) == 0)
		{
			return arrayList;
		}
		checked
		{
			if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566)) >= 0)
			{
				if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572)) < 0)
				{
					return arrayList;
				}
				int num = 1;
				while (num < Strings.Len(xText))
				{
					int num2 = 1;
					int num3 = num + 1;
					int num4 = Strings.Len(xText);
					for (int i = num3; i <= num4; i++)
					{
						string left = Strings.Mid(xText, i, 1);
						if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566), TextCompare: false) == 0)
						{
							num2++;
						}
						if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572), TextCompare: false) == 0)
						{
							num2--;
						}
						if (num2 == 0)
						{
							string value = Strings.Mid(xText, num + 1, i - num - 1);
							arrayList.Add(value);
							num = i + 1;
							break;
						}
					}
				}
				return arrayList;
			}
			return arrayList;
		}
	}

	public static string DataTag_UniversalArray_to_String(ArrayList xArray)
	{
		if (xArray == null)
		{
			return "";
		}
		if (xArray.Count == 0)
		{
			return "";
		}
		ArrayList arrayList = new ArrayList();
		foreach (object item in xArray)
		{
			string text = Conversions.ToString(item);
			string value = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566) + text + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572);
			arrayList.Add(value);
		}
		return generatedMethod_0588(arrayList, "");
	}

	public static string DataTag_GetValueByTag(string xText, string TagName)
	{
		string result = "";
		KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new KCS_DATA_Tag_Object(xText);
		foreach (KCS_DATA_Tag_Value item in kCS_DATA_Tag_Object.value_array)
		{
			if (Operators.CompareString(item.data_tag, TagName, TextCompare: false) == 0)
			{
				result = item.data_value;
				break;
			}
		}
		return result;
	}

	public static string DataTag_GetValueByTag(KCS_DATA_Tag_Object xObject, string TagName)
	{
		string result = "";
		foreach (KCS_DATA_Tag_Value item in xObject.value_array)
		{
			if (Operators.CompareString(item.data_tag, TagName, TextCompare: false) == 0)
			{
				result = item.data_value;
				break;
			}
		}
		return result;
	}

	public static string DataTag_Class_to_String(object xvalue)
	{
		return DataTag_Class_to_DataTagObject(RuntimeHelpers.GetObjectValue(xvalue)).Get_to_String();
	}

	public static KCS_DATA_Tag_Object DataTag_Class_to_DataTagObject(object xvalue)
	{
		Type type = xvalue.GetType();
		PropertyInfo[] properties = type.GetProperties();
		KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new KCS_DATA_Tag_Object();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			string name = propertyInfo.Name;
			object objectValue = RuntimeHelpers.GetObjectValue(propertyInfo.GetValue(RuntimeHelpers.GetObjectValue(xvalue)));
			string new_value = ((Operators.CompareString(Strings.UCase(propertyInfo.PropertyType.Name), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) != 0) ? Conversions.ToString(objectValue) : GeneratedType_0101.rWjnsKFB2m(Conversions.ToDate(objectValue)));
			kCS_DATA_Tag_Object.Add(name, new_value);
		}
		return kCS_DATA_Tag_Object;
	}

	public static object DataTag_String_to_Class<T>(string xText)
	{
		KCS_DATA_Tag_Object datatag_object = new KCS_DATA_Tag_Object(xText);
		return DataTag_Object_to_Class<T>(datatag_object);
	}

	public static object DataTag_Object_to_Class<T>(KCS_DATA_Tag_Object datatag_object)
	{
		T val = Activator.CreateInstance<T>();
		PropertyInfo[] properties = val.GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			string name = propertyInfo.Name;
			object obj = DataTag_GetValueByTag(datatag_object, name);
			string left = Strings.UCase(propertyInfo.PropertyType.Name);
			if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23972), TextCompare: false) != 0)
				{
					if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23990), TextCompare: false) != 0)
					{
						if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24004), TextCompare: false) != 0)
						{
							if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24018), TextCompare: false) != 0)
							{
								if (Strings.UCase(propertyInfo.PropertyType.Name).Contains(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24046)))
								{
									if (obj == null || Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
									{
										propertyInfo.SetValue(val, 0);
									}
									else
									{
										propertyInfo.SetValue(val, GeneratedType_0103.umaBxDSX5i(Conversions.ToString(obj)));
									}
								}
								else if (obj != null && !Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
								{
									propertyInfo.SetValue(val, RuntimeHelpers.GetObjectValue(obj));
								}
							}
							else if (obj == null || Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false) || Operators.ConditionalCompareObjectEqual(obj, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(16140), TextCompare: false))
							{
								propertyInfo.SetValue(val, false);
							}
							else
							{
								propertyInfo.SetValue(val, Convert.ToBoolean(RuntimeHelpers.GetObjectValue(obj)));
							}
						}
						else if (obj == null || Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
						{
							propertyInfo.SetValue(val, 0);
						}
						else
						{
							propertyInfo.SetValue(val, Convert.ToInt64(RuntimeHelpers.GetObjectValue(obj)));
						}
					}
					else if (obj == null || Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
					{
						propertyInfo.SetValue(val, 0);
					}
					else
					{
						propertyInfo.SetValue(val, Convert.ToInt32(RuntimeHelpers.GetObjectValue(obj)));
					}
				}
				else if (obj == null || Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
				{
					propertyInfo.SetValue(val, Convert.ToDecimal(0));
				}
				else
				{
					propertyInfo.SetValue(val, Convert.ToDecimal(RuntimeHelpers.GetObjectValue(obj)));
				}
			}
			else if (obj != null && !Operators.ConditionalCompareObjectEqual(obj, "", TextCompare: false))
			{
				propertyInfo.SetValue(val, DateTime.Parse(Conversions.ToString(obj)));
			}
		}
		return val;
	}

	public static object DataTag_JObject_to_Class<T>(JObject xobject)
	{
		T val = Activator.CreateInstance<T>();
		PropertyInfo[] properties = val.GetType().GetProperties();
		PropertyInfo[] array = properties;
		foreach (PropertyInfo propertyInfo in array)
		{
			string name = propertyInfo.Name;
			string text = (string)((JToken)xobject).SelectToken(name);
			string left = Strings.UCase(propertyInfo.PropertyType.Name);
			if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23928), TextCompare: false) != 0)
			{
				if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23972), TextCompare: false) != 0)
				{
					if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23990), TextCompare: false) != 0)
					{
						if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24004), TextCompare: false) != 0)
						{
							if (Operators.CompareString(left, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(24018), TextCompare: false) != 0)
							{
								propertyInfo.SetValue(val, text);
							}
							else if (Operators.CompareString(text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(16140), TextCompare: false) != 0)
							{
								if (Operators.CompareString(text, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4290), TextCompare: false) != 0)
								{
									propertyInfo.SetValue(val, Convert.ToBoolean(text));
								}
								else
								{
									propertyInfo.SetValue(val, true);
								}
							}
							else
							{
								propertyInfo.SetValue(val, false);
							}
						}
						else
						{
							propertyInfo.SetValue(val, Convert.ToInt64(text));
						}
					}
					else
					{
						propertyInfo.SetValue(val, Convert.ToInt32(text));
					}
				}
				else
				{
					propertyInfo.SetValue(val, Convert.ToDecimal(text));
				}
			}
			else
			{
				propertyInfo.SetValue(val, DateTime.Parse(text));
			}
		}
		return val;
	}

	private static string generatedMethod_0587(object P_0, object P_1)
	{
		string text = "";
		if (((Array)P_0).Length <= 1)
		{
			return "";
		}
		text = (string)((object[])P_0)[1];
		checked
		{
			if (((Array)P_0).Length > 2)
			{
				int num = ((Array)P_0).Length - 1;
				for (int i = 2; i <= num; i++)
				{
					text = text + (string)P_1 + (string)((object[])P_0)[i];
				}
			}
			return text;
		}
	}

	private static string generatedMethod_0588(object P_0, object P_1, bool P_2 = false)
	{
		if (((ArrayList)P_0).Count == 0)
		{
			return "";
		}
		string text = Conversions.ToString(((ArrayList)P_0)[0]);
		if (P_2)
		{
			text = Conversions.ToString(Operators.ConcatenateObject(P_1, ((ArrayList)P_0)[0]));
		}
		checked
		{
			int num = ((ArrayList)P_0).Count - 1;
			for (int i = 1; i <= num; i++)
			{
				text = Conversions.ToString(Operators.ConcatenateObject(text + (string)P_1, ((ArrayList)P_0)[i]));
			}
			if (P_2)
			{
				text += (string)P_1;
			}
			return text;
		}
	}

	static clsKCS_DATA_Tag_v2()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool xwGrBJ6e4HItertQo4pJ()
	{
		return Q4uPpq6eOiqpGMFuh38P == null;
	}

	internal static clsKCS_DATA_Tag_v2 stxgIQ6elNRyJ8n88xXG()
	{
		return Q4uPpq6eOiqpGMFuh38P;
	}
}
