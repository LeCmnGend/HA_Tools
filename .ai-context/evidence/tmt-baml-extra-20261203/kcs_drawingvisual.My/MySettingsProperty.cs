using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace kcs_drawingvisual.My;

[DebuggerNonUserCode]
[CompilerGenerated]
[StandardModule]
[HideModuleName]
internal sealed class MySettingsProperty
{
	internal static MySettingsProperty msD3t2wejIfs90TU31Wu;

	[HelpKeyword("My.Settings")]
	internal static MySettings Settings
	{
		get
		{
			int num = 1;
			MySettings result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 1:
						result = MySettings.Default;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122 != 0)
						{
							num2 = 0;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_005f;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_005f;
					IL_005f:
					return result;
				}
			}
		}
	}

	static MySettingsProperty()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool NVKCjUwe56WdN4h8VnZD()
	{
		return msD3t2wejIfs90TU31Wu == null;
	}

	internal static MySettingsProperty DB7PCxweHLxp8ywBZP5S()
	{
		return msD3t2wejIfs90TU31Wu;
	}
}
