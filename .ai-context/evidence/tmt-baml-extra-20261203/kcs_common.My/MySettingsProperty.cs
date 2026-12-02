using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace kcs_common.My;

[StandardModule]
[HideModuleName]
[CompilerGenerated]
[DebuggerNonUserCode]
internal sealed class MySettingsProperty
{
	internal static MySettingsProperty r2JAVoTOp0h6vaX0KwyX;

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
						if (num == 990)
						{
							break;
						}
						goto case 1;
					case 1:
						result = MySettings.Default;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 == 0)
						{
							num2 = 7;
						}
						continue;
					case 0:
					case 2:
						return result;
					}
					break;
				}
			}
		}
	}

	static MySettingsProperty()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool zuwFOdTOVaXW6OITYAoX()
	{
		return r2JAVoTOp0h6vaX0KwyX == null;
	}

	internal static MySettingsProperty FjwDsdTOnMV0fEt7U01T()
	{
		return r2JAVoTOp0h6vaX0KwyX;
	}
}
