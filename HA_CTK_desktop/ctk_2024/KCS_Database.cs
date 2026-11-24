using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace ctk_2024;

public class KCS_Database<T> : List<T>
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__6_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public int _0024VB_0024Local_id;

		internal static object lxXOTZ6tEb05cmoak09h;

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

		internal static bool DYaUqp6tivfbTpB1I0QT()
		{
			return lxXOTZ6tEb05cmoak09h == null;
		}

		internal static object P6kiwy6tU8FO5kiXW9lU()
		{
			return lxXOTZ6tEb05cmoak09h;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__7_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public string _0024VB_0024Local_label;

		internal static object OJCGJC6t94Lq1cIBvXck;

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

		internal static bool zrILWD6teN4TXrh6PLSf()
		{
			return OJCGJC6t94Lq1cIBvXck == null;
		}

		internal static object hMJ8Qs6t1Dsq2q9RR4xJ()
		{
			return OJCGJC6t94Lq1cIBvXck;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public int _0024VB_0024Local_id;

		private static object qZOgnY6tqY1MoG6V83xk;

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

		internal static bool pqbhhx6toJWppaqIyXd9()
		{
			return qZOgnY6tqY1MoG6V83xk == null;
		}

		internal static object vKxi6h6tfulXWq7pPpok()
		{
			return qZOgnY6tqY1MoG6V83xk;
		}
	}

	private int QN5OH7ZRTS;

	public string Tablename;

	private static object jvZ8Wf6j1C0rhvSIrY6b;

	public KCS_Database()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		QN5OH7ZRTS = 0;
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
					QN5OH7ZRTS++;
					property.SetValue(item, QN5OH7ZRTS);
				}
				else
				{
					QN5OH7ZRTS = Math.Max(QN5OH7ZRTS, num);
				}
			}
			base.Add(item);
			return QN5OH7ZRTS;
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
		QN5OH7ZRTS = 0;
	}

	static KCS_Database()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool w7FRjr6jqjGgBuhfCw4i()
	{
		return jvZ8Wf6j1C0rhvSIrY6b == null;
	}

	internal static object xUwquJ6joYTIs3xl42lr()
	{
		return jvZ8Wf6j1C0rhvSIrY6b;
	}
}
