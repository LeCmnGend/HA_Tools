using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace ctk_common;

public class KCS_Database<T> : List<T>
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__6_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public int _0024VB_0024Local_id;

		private static object VATapw6E6HbmrBnJmM0w;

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

		internal static bool FNOwJ46E7p9OHaK0nGn6()
		{
			return VATapw6E6HbmrBnJmM0w == null;
		}

		internal static object WieYYt6EHTR80h3cAci8()
		{
			return VATapw6E6HbmrBnJmM0w;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__7_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public string _0024VB_0024Local_label;

		internal static object myR5Nr6E81FgeRPSSfOP;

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

		internal static bool vEFCpg6EOj1lIWDAUxHB()
		{
			return myR5Nr6E81FgeRPSSfOP == null;
		}

		internal static object PNT05K6E4tajH6Eeeg8W()
		{
			return myR5Nr6E81FgeRPSSfOP;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__8_002D0
	{
		public PropertyInfo _0024VB_0024Local_idProp;

		public int _0024VB_0024Local_id;

		private static object wthkdU6ElMkPhmgq0ND0;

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

		internal static bool o708Ax6Ey0xS2Ztg97v3()
		{
			return wthkdU6ElMkPhmgq0ND0 == null;
		}

		internal static object OkwnkG6EFNMuVITWuE6J()
		{
			return wthkdU6ElMkPhmgq0ND0;
		}
	}

	private int w85vwKWZpd;

	public string Tablename;

	private static object JaaJa26XTt0KEjeZR6KQ;

	public KCS_Database()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		w85vwKWZpd = 0;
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
					w85vwKWZpd++;
					property.SetValue(item, w85vwKWZpd);
				}
				else
				{
					w85vwKWZpd = Math.Max(w85vwKWZpd, num);
				}
			}
			base.Add(item);
			return w85vwKWZpd;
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
		w85vwKWZpd = 0;
	}

	static KCS_Database()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool uptAIt6X6J4AfhFnr0Nx()
	{
		return JaaJa26XTt0KEjeZR6KQ == null;
	}

	internal static object Cpm5Zk6X7Zq39cg9TjFE()
	{
		return JaaJa26XTt0KEjeZR6KQ;
	}
}
