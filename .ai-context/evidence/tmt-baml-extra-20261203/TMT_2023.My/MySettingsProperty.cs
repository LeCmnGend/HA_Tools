using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace TMT_2023.My;

[StandardModule]
[HideModuleName]
[DebuggerNonUserCode]
[CompilerGenerated]
internal sealed class MySettingsProperty
{
	private static MySettingsProperty mtyOWFTaMkYdWdyQaQrP;

	[HelpKeyword("My.Settings")]
	internal static MySettings Settings
	{
		get
		{
			int num = 2;
			MySettings result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						if (num == 990)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 0:
					case 1:
						return result;
					case 2:
						result = MySettings.Default;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num2 = 4;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}
	}

	static MySettingsProperty()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool Gyr81GTavFl3q6S9hd6Y()
	{
		return mtyOWFTaMkYdWdyQaQrP == null;
	}

	internal static MySettingsProperty XleIPcTagO8nZ0bAqRax()
	{
		return mtyOWFTaMkYdWdyQaQrP;
	}
}
