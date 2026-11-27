using System;
using System.Collections.Generic;
using Microsoft.VisualBasic.CompilerServices;
using TEgiIpq4XelSMI4I2c7;

namespace qNkX32tC43OkK6KKEmK;

[StandardModule]
internal sealed class qm1bnntau59ERo2eyK5
{
	internal static object IWpqGO78mHjN6CE05Qes;

	public static List<int> uaWtGTe2a6(object P_0, object P_1)
	{
		List<int> list = new List<int>();
		if (Operators.CompareString((string)P_0, "", TextCompare: false) != 0)
		{
			try
			{
				string[] array = ((string)P_0).Split(new char[1] { Conversions.ToChar((string)P_1) });
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i = checked(i + 1))
				{
					int num = Conversions.ToInteger(array2[i]);
					if ((double)num != Conversions.ToDouble(""))
					{
						int item = num;
						list.Add(item);
					}
				}
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			return list;
		}
		return list;
	}

	static qm1bnntau59ERo2eyK5()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool WX1TNe78c3A9sie7JSut()
	{
		return IWpqGO78mHjN6CE05Qes == null;
	}

	internal static qm1bnntau59ERo2eyK5 kN3UVx78WifPwZwJKPB2()
	{
		return (qm1bnntau59ERo2eyK5)IWpqGO78mHjN6CE05Qes;
	}
}
