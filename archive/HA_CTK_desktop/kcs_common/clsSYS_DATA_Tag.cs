using System.Collections;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using GeneratedNamespace_0024;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsSYS_DATA_Tag
{
	public struct STR_DATA_TAG
	{
		public string data_tag;

		public string data_value;

		private static object HQfxuR6fkpmQRaoEpm31;

		public STR_DATA_TAG(string new_tag, string new_value)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			data_tag = new_tag;
			data_value = new_value;
		}

		public STR_DATA_TAG(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			this = default;
			Set_from_String(xText);
		}

		public string Get_to_String()
		{
			return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19904) + data_tag + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062) + data_value + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19910);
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
			string text = GeneratedType_0103.jXBBG88abw(array, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062));
			data_tag = array[0];
			data_value = text;
		}

		static STR_DATA_TAG()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool vyKNqW6fQeneQPhJcxQh()
		{
			return HQfxuR6fkpmQRaoEpm31 == null;
		}

		internal static object yc8gbU6fpdLkmLjSjxbo()
		{
			return HQfxuR6fkpmQRaoEpm31;
		}
	}

	public const string SYS_DATA_TAG_Splitter = ":";

	public const string SYS_DATA_TAG_OpenSign = "{";

	public const string SYS_DATA_TAG_CloseSign = "}";

	public const string SYS_DATA_TAG_OpenSign_Array = "[";

	public const string SYS_DATA_TAG_CloseSign_Array = "]";

	internal static clsSYS_DATA_Tag GHAnuA6eW9Njm6RKTs73;

	public clsSYS_DATA_Tag()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static ArrayList DataTagString_to_Array(string xText)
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
				if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19910)) < 0)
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
	}

	public static ArrayList UniversalString_to_Array(string xText)
	{
		ArrayList arrayList = new ArrayList();
		if (Operators.CompareString(xText, "", TextCompare: false) == 0)
		{
			return arrayList;
		}
		if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9566)) < 0)
		{
			return arrayList;
		}
		checked
		{
			if (xText.IndexOf(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9572)) >= 0)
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

	static clsSYS_DATA_Tag()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool R7Q9oD6eYAjEfiPCfGSW()
	{
		return GHAnuA6eW9Njm6RKTs73 == null;
	}

	internal static clsSYS_DATA_Tag O9508q6en6b8L5adMG2J()
	{
		return GHAnuA6eW9Njm6RKTs73;
	}
}
