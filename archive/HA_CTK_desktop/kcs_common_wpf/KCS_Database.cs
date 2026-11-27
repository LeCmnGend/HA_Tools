using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

public class KCS_Database<T> : List<T>
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__6_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public int _0024VB_0024Local_id;

		internal static object XkSFb576SqWtDeV7Yu5K;

		public _Closure_0024__6_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(T x)
		{
			int num = Conversions.ToInteger(_0024VB_0024Local_idProp.GetValue(x));
			return num == _0024VB_0024Local_id;
		}

		static _Closure_0024__6_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool ig2CJU76V36FYnHBn6lQ()
		{
			return XkSFb576SqWtDeV7Yu5K == null;
		}

		internal static object tbPN9y76g9PIbIlpt7vk()
		{
			return XkSFb576SqWtDeV7Yu5K;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__7_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public string _0024VB_0024Local_label;

		private static object SH4Cu276jUnFtfnU9SlV;

		public _Closure_0024__7_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(T x)
		{
			string left = Conversions.ToString(_0024VB_0024Local_idProp.GetValue(x));
			return Operators.CompareString(left, _0024VB_0024Local_label, TextCompare: false) == 0;
		}

		static _Closure_0024__7_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool amjBHV76twMLIZuoQIj4()
		{
			return SH4Cu276jUnFtfnU9SlV == null;
		}

		internal static object nDx1oC76hD8DJi0sbJvZ()
		{
			return SH4Cu276jUnFtfnU9SlV;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public int _0024VB_0024Local_id;

		private static object eaopJs76XelQFqkYAoK6;

		public _Closure_0024__8_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal bool _Lambda_0024__0(T x)
		{
			int num = Conversions.ToInteger(_0024VB_0024Local_idProp.GetValue(x));
			return num == _0024VB_0024Local_id;
		}

		static _Closure_0024__8_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool HvkqQ376EoKnoyV36JOv()
		{
			return eaopJs76XelQFqkYAoK6 == null;
		}

		internal static object vGVGti76icxFFUI2j7Vc()
		{
			return eaopJs76XelQFqkYAoK6;
		}
	}

	private int int32Field_1204;

	public string Tablename;

	internal static object kVTEV27T5egfhdi89fog;

	public KCS_Database()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		int32Field_1204 = 0;
		Tablename = typeof(T).Name;
	}

	public new int Add(T item)
	{
		PropertyInfo property = typeof(T).GetProperty(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310));
		checked
		{
			if ((object)property != null && (object)property.PropertyType == typeof(int))
			{
				int num = Conversions.ToInteger(property.GetValue(item));
				if (num == 0)
				{
					int32Field_1204++;
					property.SetValue(item, int32Field_1204);
				}
				else
				{
					int32Field_1204 = Math.Max(int32Field_1204, num);
				}
			}
			base.Add(item);
			return int32Field_1204;
		}
	}

	public int AddCopy(T item)
	{
		string jsonString = clsFunc_JSON.JSON_Convert_Class_to_JSON(item);
		T item2 = clsFunc_JSON.JSON_Convert_StringToClass<T>(jsonString);
		return Add(item2);
	}

	public new void AddRange(IEnumerable<T> items)
	{
		foreach (T item in items)
		{
			Add(item);
		}
	}

	public T Select_by_ID(int id)
	{
		_Closure_0024__6_002D0 CS_0024_003C_003E8__locals6 = new _Closure_0024__6_002D0();
		CS_0024_003C_003E8__locals6._0024VB_0024Local_id = id;
		CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp = typeof(T).GetProperty(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310));
		if ((object)CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp == null || (object)CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp.PropertyType != typeof(int))
		{
			throw new InvalidOperationException(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9318) + typeof(T).Name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9332));
		}
		return this.FirstOrDefault([SpecialName] (T x) =>
		{
			int num = Conversions.ToInteger(CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp.GetValue(x));
			return num == CS_0024_003C_003E8__locals6._0024VB_0024Local_id;
		});
	}

	public T Select_by_Label(string label)
	{
		_Closure_0024__7_002D0 CS_0024_003C_003E8__locals6 = new _Closure_0024__7_002D0();
		CS_0024_003C_003E8__locals6._0024VB_0024Local_label = label;
		CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp = typeof(T).GetProperty(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9416));
		if ((object)CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp == null || (object)CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp.PropertyType != typeof(string))
		{
			throw new InvalidOperationException(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9318) + typeof(T).Name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9430));
		}
		return this.FirstOrDefault([SpecialName] (T x) =>
		{
			string left = Conversions.ToString(CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp.GetValue(x));
			return Operators.CompareString(left, CS_0024_003C_003E8__locals6._0024VB_0024Local_label, TextCompare: false) == 0;
		});
	}

	public void Delete_by_ID(int id)
	{
		_Closure_0024__8_002D0 CS_0024_003C_003E8__locals6 = new _Closure_0024__8_002D0();
		CS_0024_003C_003E8__locals6._0024VB_0024Local_id = id;
		CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp = typeof(T).GetProperty(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310));
		if ((object)CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp == null || (object)CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp.PropertyType != typeof(int))
		{
			throw new InvalidOperationException(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9318) + typeof(T).Name + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9332));
		}
		RemoveAll([SpecialName] (T x) =>
		{
			int num = Conversions.ToInteger(CS_0024_003C_003E8__locals6._0024VB_0024Local_idProp.GetValue(x));
			return num == CS_0024_003C_003E8__locals6._0024VB_0024Local_id;
		});
	}

	public TResult[] GetArrayOf<TResult>(Func<T, TResult> propertySelector, Func<T, bool> predicate = null)
	{
		IEnumerable<T> source = ((predicate == null) ? this : this.Where(predicate));
		return source.Select(propertySelector).ToArray();
	}

	public new void Clear()
	{
		base.Clear();
		int32Field_1204 = 0;
	}

	static KCS_Database()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool rp7v5d7TmrWWXDNia9d9()
	{
		return kVTEV27T5egfhdi89fog == null;
	}

	internal static object QHEsTF7TcEhcurr91uAU()
	{
		return kVTEV27T5egfhdi89fog;
	}
}
