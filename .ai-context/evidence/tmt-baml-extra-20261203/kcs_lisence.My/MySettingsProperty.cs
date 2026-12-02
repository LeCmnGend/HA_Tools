using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace kcs_lisence.My;

[HideModuleName]
[DebuggerNonUserCode]
[StandardModule]
[CompilerGenerated]
internal sealed class MySettingsProperty
{
	internal static MySettingsProperty peAxlETUndeWOFHuEmoT;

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
					case 0:
					case 2:
						return result;
					case 1:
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
					result = MySettings.Default;
					num2 = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c == 0)
					{
						num2 = 0;
					}
				}
			}
		}
	}

	static MySettingsProperty()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool XQxvqPTU057rk8VJICBi()
	{
		return peAxlETUndeWOFHuEmoT == null;
	}

	internal static MySettingsProperty seU7NwTUcX92xxOMerCp()
	{
		return peAxlETUndeWOFHuEmoT;
	}
}
