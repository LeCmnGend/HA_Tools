using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace kcs_common_wpf.My;

[StandardModule]
[CompilerGenerated]
[DebuggerNonUserCode]
[HideModuleName]
internal sealed class MySettingsProperty
{
	private static MySettingsProperty s9y6dEw7TI8J6Bu2c4Iu;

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
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d61bc11a018048fba3c4cf997c6a8aa7 != 0)
						{
							num2 = 5;
						}
						continue;
					case 0:
					case 2:
						break;
					}
					goto IL_0083;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_0083;
					IL_0083:
					return result;
				}
			}
		}
	}

	static MySettingsProperty()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool VCy99cw7wEuMm3dGkplh()
	{
		return s9y6dEw7TI8J6Bu2c4Iu == null;
	}

	internal static MySettingsProperty MnUk2Mw7omgPhG9fjH4v()
	{
		return s9y6dEw7TI8J6Bu2c4Iu;
	}
}
