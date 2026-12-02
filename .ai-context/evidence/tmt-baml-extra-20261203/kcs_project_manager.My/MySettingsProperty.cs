using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace kcs_project_manager.My;

[StandardModule]
[HideModuleName]
[DebuggerNonUserCode]
[CompilerGenerated]
internal sealed class MySettingsProperty
{
	private static MySettingsProperty EARIbBw8DtPkZr7XaHX3;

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
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
						{
							num2 = 1;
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

	internal static bool M9yxN0w8ReHmymRwQKJW()
	{
		return EARIbBw8DtPkZr7XaHX3 == null;
	}

	internal static MySettingsProperty wx6wApw8YJudgXEU9pBB()
	{
		return EARIbBw8DtPkZr7XaHX3;
	}
}
