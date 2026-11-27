using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsKCS_DATA_Tag_v3
{
	public class KCS_DATA_Tag_Value : Dictionary<string, object>
	{
		internal static KCS_DATA_Tag_Value y2ZNPr6oryFb24cgTb9H;

		public KCS_DATA_Tag_Value(string data_tag, object data_value)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			base[data_tag] = RuntimeHelpers.GetObjectValue(data_value);
		}

		static KCS_DATA_Tag_Value()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool OSwOnk6owB4hGDLc4B32()
		{
			return y2ZNPr6oryFb24cgTb9H == null;
		}

		internal static KCS_DATA_Tag_Value zHACb06ozciIox3Dq3mI()
		{
			return y2ZNPr6oryFb24cgTb9H;
		}
	}

	public class KCS_DATA_Tag_Object : Dictionary<string, object>
	{
		internal static KCS_DATA_Tag_Object Y4288w6fTLGN4FIv7aSJ;

		public KCS_DATA_Tag_Object()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public KCS_DATA_Tag_Object(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public new void Add(string data_tag, object data_value)
		{
			base[data_tag] = RuntimeHelpers.GetObjectValue(data_value);
		}

		public object Get_Value_by_Tag(string tag_name)
		{
			if (ContainsKey(tag_name))
			{
				return base[tag_name];
			}
			return "";
		}

		public void Set_Value_by_Tag(string tag_name, object set_value)
		{
			if (ContainsKey(tag_name))
			{
				base[tag_name] = RuntimeHelpers.GetObjectValue(set_value);
			}
		}

		public string Get_to_String()
		{
			return clsFunc_JSON.JSON_Convert_Class_to_String(this);
		}

		public void Set_from_String(string xText)
		{
			try
			{
				Dictionary<string, object> dictionary = clsFunc_JSON.JSON_Convert_StringToClass<Dictionary<string, object>>(xText);
				if (dictionary == null)
				{
					return;
				}
				Clear();
				foreach (KeyValuePair<string, object> item in dictionary)
				{
					base[item.Key] = RuntimeHelpers.GetObjectValue(item.Value);
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
		}

		static KCS_DATA_Tag_Object()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool TSnAC96f63qGrTWS4iWp()
		{
			return Y4288w6fTLGN4FIv7aSJ == null;
		}

		internal static KCS_DATA_Tag_Object TAsKmW6f7MuD1BYQH14q()
		{
			return Y4288w6fTLGN4FIv7aSJ;
		}
	}

	public class KCS_DATA_Tag_Array : List<object>
	{
		private static KCS_DATA_Tag_Array mXTZeg6fHOmioqxMVTRF;

		public KCS_DATA_Tag_Array()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		public KCS_DATA_Tag_Array(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			Set_from_String(xText);
		}

		public object Find_Value(string match_tag, string match_value, string find_tag)
		{
			object objectValue = default;
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KCS_DATA_Tag_Object kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)enumerator.Current;
					if (Operators.ConditionalCompareObjectEqual(kCS_DATA_Tag_Object.Get_Value_by_Tag(match_tag), match_value, TextCompare: false))
					{
						objectValue = RuntimeHelpers.GetObjectValue(kCS_DATA_Tag_Object.Get_Value_by_Tag(find_tag));
					}
				}
			}
			return objectValue;
		}

		public bool Set_Value(string match_tag, string match_value, string find_tag, string update_value)
		{
			List<KCS_DATA_Tag_Object> list = new List<KCS_DATA_Tag_Object>();
			bool flag = default;
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KCS_DATA_Tag_Object kCS_DATA_Tag_Object = (KCS_DATA_Tag_Object)enumerator.Current;
					if (Operators.ConditionalCompareObjectEqual(kCS_DATA_Tag_Object.Get_Value_by_Tag(match_tag), match_value, TextCompare: false))
					{
						kCS_DATA_Tag_Object.Set_Value_by_Tag(find_tag, update_value);
						flag = true;
					}
					list.Add(kCS_DATA_Tag_Object);
				}
			}
			if (!flag)
			{
				return false;
			}
			Clear();
			AddRange(list);
			return true;
		}

		public string Get_to_String()
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			JValue val = (JValue)(JToken)(JsonConvert.SerializeObject((object)this));
			return val.ToString();
		}

		public void Set_from_String(string xText)
		{
			Clear();
			List<object> collection = JsonConvert.DeserializeObject<List<object>>(xText);
			AddRange(collection);
		}

		static KCS_DATA_Tag_Array()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool xj23Yr6f8xPZuZIRTqCI()
		{
			return mXTZeg6fHOmioqxMVTRF == null;
		}

		internal static KCS_DATA_Tag_Array bejb7r6fOIJhU9ZqS7rF()
		{
			return mXTZeg6fHOmioqxMVTRF;
		}
	}

	private static clsKCS_DATA_Tag_v3 q3jTQT6e7X34xoCcOjGB;

	public clsKCS_DATA_Tag_v3()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	static clsKCS_DATA_Tag_v3()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool oc03iQ6eHym4MKFncOx1()
	{
		return q3jTQT6e7X34xoCcOjGB == null;
	}

	internal static clsKCS_DATA_Tag_v3 f5qtre6e8BbUKPXVZAOb()
	{
		return q3jTQT6e7X34xoCcOjGB;
	}
}
