using CYJNnyMJ6nK08TNYbtw;
using b3vSW1gwF4lElEDwdse;
using fd6kWGjniuNerydK3PD;
using kcs_common;

namespace kcs_lisence;

public class clsSYS_TYPE
{
	public struct STR_LISENCE_CHECK_RESULT
	{
		public bool check;

		public string edate;

		public int error_id;

		private static object iXITndTXctIotQjKi4FN;

		public STR_LISENCE_CHECK_RESULT(bool new_check, string new_edate, int new_error_id)
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			int num = 0;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0b1e6d304224f04b93b375b5418ebfb != 0)
			{
				num = 10;
			}
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num3 != 12)
					{
						if (num3 == 992)
						{
							goto IL_0015;
						}
						goto case 0;
					}
					edate = new_edate;
					num = 3;
					break;
				case 1:
				{
					check = new_check;
					int num2 = 4;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
					{
						num2 = 12;
					}
					num3 = num2;
					goto IL_0015;
				}
				case 4:
					return;
				case 3:
					error_id = new_error_id;
					num = 4;
					break;
				case 2:
					this = default;
					num = 1;
					break;
				case 0:
					{
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num = 2;
						break;
					}
					IL_0015:
					num = num3;
					break;
				}
			}
		}

		public void Show_Error()
		{
			int num = 1;
			do
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						clsFunc.MsgBox_Error(bqowjvjVX3ed5aODOYl.y38j0PYfh4(error_id));
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e0faea749e1b45549a758361d8275570 != 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
						return;
					}
					break;
				}
			}
			while (num == 989);
		}

		static STR_LISENCE_CHECK_RESULT()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool giBd6VTXEjwYffUmjlZB()
		{
			return iXITndTXctIotQjKi4FN == null;
		}

		internal static object klOgJ4TXD1O1Z4ijWJfB()
		{
			return iXITndTXctIotQjKi4FN;
		}
	}

	private static clsSYS_TYPE stece6TUYAl2FRjCd203;

	public clsSYS_TYPE()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 6;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_fb2d7a3ead924de49810c4dc51e6bf79 == 0)
		{
			num = 0;
		}
		int num2 = default;
		while (true)
		{
			switch (num)
			{
			case 0:
				return;
			}
			if (num2 == 988)
			{
				num = num2;
				continue;
			}
			return;
		}
	}

	static clsSYS_TYPE()
	{
		DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
	}

	internal static bool il8oG6TUmG1hnXmUSaiy()
	{
		return stece6TUYAl2FRjCd203 == null;
	}

	internal static clsSYS_TYPE AHZISGTUtwSKAeXXVNAP()
	{
		return stece6TUYAl2FRjCd203;
	}
}
