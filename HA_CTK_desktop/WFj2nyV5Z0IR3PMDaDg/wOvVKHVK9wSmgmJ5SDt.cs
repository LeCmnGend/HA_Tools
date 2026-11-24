using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;
using TlF2SSgQNpdCYswSU11;
using VPiv7uVWdM91CLARjxp;
using kcs_common;
using kcs_common_zalo;

namespace WFj2nyV5Z0IR3PMDaDg;

[StandardModule]
internal sealed class wOvVKHVK9wSmgmJ5SDt
{
	private static object C0kyYI77c33JCNrnLbOu;

	public static string LhTVmjQIBm()
	{
		string new_value = kcs_common_zalo.Helper_Func.md5(sXRmdRgkHvPMPsmoPp7.lF8gdLScgG(DateAndTime.Today) + clsSYS_VAR.SYS_Protect_Key_v3);
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(19580), new_value);
		string text = clsFunc_Net.Http_Post_Command((string)qiWkVvVcoXdv5Ba9jEt.itMVnyHVLg, kCS_DATA_Tag_Object);
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			return "";
		}
		if (!clsFunc_JSON.Return_JSON_status_from_result(text))
		{
			return "";
		}
		return clsFunc_JSON.Return_JSON_data_from_result(text);
	}

	static wOvVKHVK9wSmgmJ5SDt()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool rqhgkO77WHP5BHRq5fKx()
	{
		return C0kyYI77c33JCNrnLbOu == null;
	}

	internal static wOvVKHVK9wSmgmJ5SDt opQP9v77YcvNscQGlR7V()
	{
		return (wOvVKHVK9wSmgmJ5SDt)C0kyYI77c33JCNrnLbOu;
	}
}
