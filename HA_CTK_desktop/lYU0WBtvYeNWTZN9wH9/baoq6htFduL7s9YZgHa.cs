using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace lYU0WBtvYeNWTZN9wH9;

[StandardModule]
internal sealed class baoq6htFduL7s9YZgHa
{
	private static object KqtwAe78Fbl1nW6sr1ib;

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object R8MtDdOsfM(object P_0, object P_1)
	{
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38158), (string)P_0);
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38172), (string)P_1);
		string text = clsFunc_Net.Http_Post_Command(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38396), kCS_DATA_Tag_Object);
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			if (!clsFunc_JSON.Return_JSON_status_from_result(text))
			{
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object2 = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
				kCS_DATA_Tag_Object2.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21988), clsFunc_JSON.Return_JSON_message_from_result(text));
				return kCS_DATA_Tag_Object2;
			}
			return clsFunc_JSON.DataTag_JObject_to_Object(clsFunc_JSON.Return_JSON_data_from_result(text));
		}
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object3 = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		kCS_DATA_Tag_Object3.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21988), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38456));
		return kCS_DATA_Tag_Object3;
	}

	public static string WI5tZFmH00(object P_0, object P_1, object P_2, object P_3)
	{
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26866), (string)P_0);
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38158), (string)P_1);
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38172), (string)P_2);
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(38486), (string)P_3);
		string text = clsFunc_Net.Http_Post_Command(clsSYS_VAR.SYS_Link_API_KCS_SignIn, kCS_DATA_Tag_Object);
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			return text;
		}
		return "";
	}

	static baoq6htFduL7s9YZgHa()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool dUckXp78vvAB9B3ipqmR()
	{
		return KqtwAe78Fbl1nW6sr1ib == null;
	}

	internal static baoq6htFduL7s9YZgHa qUNpPl78DtXcZ1gx4SiI()
	{
		return (baoq6htFduL7s9YZgHa)KqtwAe78Fbl1nW6sr1ib;
	}
}
