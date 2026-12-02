using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using CYJNnyMJ6nK08TNYbtw;
using CaLgoCrn20WyFcv5wG8;
using b3vSW1gwF4lElEDwdse;
using kcs_common;

namespace kcs_common_wpf;

public class clsFunc_Editor
{
	public enum ENUM_ContentUnit_Type
	{
		Text = 1,
		Image = 2,
		Youtube_Clip = 3,
		Button = 11
	}

	public enum ENUM_HeaderLevel
	{
		None,
		H1,
		H2,
		H3,
		H4
	}

	public class cSTR_ContentUnit_Info
	{
		private static cSTR_ContentUnit_Info Df8a1fw3fvhmUhnqaSaF;

		public int id
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public ENUM_ContentUnit_Type type
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a6b9a039a3164f15b4f49e4fb74cb3bf == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string content
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string link
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aff420d22c8d45d5b0353de2f066c72f != 0)
						{
							num2 = 6;
						}
					}
				}
			}
		}

		public string local_path
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public ENUM_HeaderLevel text_format
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 != 0)
							{
								num2 = 0;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public int width_org
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 != 0)
						{
							num2 = 2;
						}
					}
				}
			}
		}

		public int width_edited
		{
			get;
			[CompilerGenerated]
			set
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
							field = value;
							num2 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4b1944d168ff4109866e7fba4a877647 != 0)
							{
								num2 = 0;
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
		}

		public decimal img_aspect
		{
			get;
			[CompilerGenerated]
			set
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
							field = value;
							num2 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c != 0)
							{
								num2 = 0;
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
		}

		public int order_id
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
							{
								num2 = 0;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public cSTR_ContentUnit_Info()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 6;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 == 0)
			{
				num = 2;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					return;
				case 1:
					width_edited = 800;
					num = 0;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 != 0)
					{
						num = 0;
					}
					break;
				case 0:
					return;
				case 2:
					text_format = ENUM_HeaderLevel.None;
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
					{
						num = 0;
					}
					break;
				}
			}
		}

		public int Get_Width()
		{
			int num = 2;
			int result = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 13)
							{
								if (num2 == 994)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							goto case 3;
						case 4:
							result = width_org;
							num = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
							{
								num = 13;
							}
							break;
						case 1:
							if (!flag)
							{
								num3 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1f006b77f12842cba4e9dbeda927156a != 0)
								{
									num3 = 7;
								}
								continue;
							}
							goto case 4;
						case 2:
							flag = width_edited == 0;
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 != 0)
							{
								num3 = 13;
							}
							continue;
						case 3:
						case 6:
							return result;
						case 0:
						case 5:
							result = width_edited;
							num = 6;
							break;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
			}
		}

		public int Get_Height()
		{
			int num = 2;
			int result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 2:
						result = PVRiwCT9YZGCSfCVDED6.DwUTAOlWLtI(bogqb7T9D9IjalCSrBBL.DwUTAOlWLtI(new decimal(Get_Width()), img_aspect, bogqb7T9D9IjalCSrBBL.cwcT9Rk4Lun), PVRiwCT9YZGCSfCVDED6.arOT9mEEN9n);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_22ecd0b7f4e14621aa452ad15ed2840f == 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_00a3;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00a3;
					IL_00a3:
					return result;
				}
			}
		}

		public string Get_videoID()
		{
			int num = 1;
			string result = default;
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
					case 2:
						return result;
					case 1:
						result = DqtYTjrVUVHYF96XQZr.rQFr0c2vWL(content);
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
						{
							num2 = 3;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		public string Get_YouTube_Image()
		{
			int num = 2;
			string result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					default:
						goto IL_0025;
					case 2:
						result = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1E6E2CCF ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106), Get_videoID(), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e != 0)
						{
							num2 = 1;
						}
						continue;
					case 0:
					case 1:
						break;
					}
					goto IL_00a9;
					IL_0025:
					if (num == 990)
					{
						break;
					}
					goto IL_00a9;
					IL_00a9:
					return result;
				}
			}
		}

		public string Get_YouTube_EmbedLink()
		{
			int num = 2;
			string result = default;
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
						goto case 2;
					case 2:
						result = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2AB7B450 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f), Get_videoID(), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
						{
							num2 = 3;
						}
						continue;
					case 0:
					case 1:
						return result;
					}
					break;
				}
			}
		}

		public string Get_to_HTML(bool isForEmail, string utm_data_for_button = "")
		{
			int num = 18;
			ENUM_ContentUnit_Type eNUM_ContentUnit_Type = default;
			string text = default;
			bool flag2 = default;
			string text2 = default;
			string result = default;
			ENUM_HeaderLevel eNUM_HeaderLevel = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 43 && num2 == 1024)
							{
								goto end_IL_0014;
							}
							goto case 2;
						case 17:
							eNUM_ContentUnit_Type = type;
							num3 = 15;
							continue;
						case 15:
							switch (eNUM_ContentUnit_Type)
							{
							case ENUM_ContentUnit_Type.Youtube_Clip:
								goto IL_01c5;
							case ENUM_ContentUnit_Type.Image:
								goto IL_027f;
							case ENUM_ContentUnit_Type.Text:
								goto IL_053f;
							}
							num3 = 3;
							continue;
						case 12:
							text = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x37E15723 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105), content, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
							num3 = 34;
							continue;
						case 13:
							goto IL_01c5;
						case 0:
							goto IL_01d3;
						case 9:
							goto IL_020c;
						case 11:
							flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(utm_data_for_button, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
							{
								num3 = 14;
							}
							continue;
						case 23:
							goto IL_027f;
						case 19:
							text = epCZVhT583GSh5Y4u1rs.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x5081B78E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3), text2, content, epCZVhT583GSh5Y4u1rs.nsDT5Uln4Ii);
							num3 = 36;
							continue;
						case 30:
							text2 = FIjXrATo6w2Tg0U86Mja.DwUTAOlWLtI(text2, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AE9C8B ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), utm_data_for_button, FIjXrATo6w2Tg0U86Mja.jsJToOAiTLC);
							num3 = 14;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
							{
								num3 = 19;
							}
							continue;
						case 1:
						case 5:
							return result;
						case 14:
							if (flag2)
							{
								num3 = 30;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_86e50c2905b14e8aaf4dfad1318b4a7b == 0)
								{
									num3 = 9;
								}
								continue;
							}
							goto case 19;
						case 28:
							switch (eNUM_HeaderLevel)
							{
							case ENUM_HeaderLevel.H2:
								break;
							case ENUM_HeaderLevel.H1:
								goto IL_01d3;
							case ENUM_HeaderLevel.H4:
								goto IL_020c;
							default:
								goto IL_0402;
							case ENUM_HeaderLevel.None:
								goto IL_040c;
							case ENUM_HeaderLevel.H3:
								goto IL_045a;
							}
							goto case 12;
						case 29:
							goto IL_040c;
						case 18:
							text = "";
							num3 = 17;
							continue;
						case 24:
							goto IL_045a;
						case 3:
						case 6:
							if (eNUM_ContentUnit_Type == ENUM_ContentUnit_Type.Button)
							{
								break;
							}
							goto end_IL_0010;
						case 2:
						case 4:
						case 10:
						case 16:
						case 20:
						case 21:
						case 25:
						case 26:
						case 31:
						case 32:
						case 34:
						case 36:
							result = text;
							num3 = 41;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_093bf2467bc44a9483225f2d4b38c105 != 0)
							{
								num3 = 1;
							}
							continue;
						case 8:
							if (!flag)
							{
								num3 = 7;
								continue;
							}
							goto case 35;
						case 7:
						case 22:
							text = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AF2475 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), Get_videoID(), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
							num3 = 16;
							continue;
						case 27:
							goto IL_053f;
						case 35:
							text = epCZVhT583GSh5Y4u1rs.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE8E5A4 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), Get_videoID(), Get_videoID(), epCZVhT583GSh5Y4u1rs.nsDT5Uln4Ii);
							num3 = 32;
							continue;
						case 33:
							break;
							IL_045a:
							text = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x165CEFCB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f19303a39ad4384936842d8508350cc), content, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
							num3 = 25;
							continue;
							IL_040c:
							text = DqtYTjrVUVHYF96XQZr.sPRrRkEKoM(content);
							num3 = 26;
							continue;
							IL_0402:
							num3 = 2;
							continue;
							IL_027f:
							text = cckq8MTun0irHSrOWEwS.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6A05101E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb), content, Get_Width(), Get_Height(), cckq8MTun0irHSrOWEwS.GncTu09caSn);
							num3 = 16;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
							{
								num3 = 20;
							}
							continue;
							IL_01c5:
							flag = isForEmail;
							num3 = 8;
							continue;
							IL_020c:
							text = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x63AF2A57 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808), content, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
							num3 = 4;
							continue;
							IL_01d3:
							text = PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-1454830204 ^ -977935043 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9fcee0a328944b19b6266cc5847cd2e5), content, PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX);
							num3 = 10;
							continue;
							IL_053f:
							eNUM_HeaderLevel = text_format;
							num3 = 28;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
							{
								num3 = 6;
							}
							continue;
						}
						text2 = link;
						num3 = 11;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				num = 43;
			}
		}

		static cSTR_ContentUnit_Info()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool khGIaNw3sS3l4Aj9KHN4()
		{
			return Df8a1fw3fvhmUhnqaSaF == null;
		}

		internal static cSTR_ContentUnit_Info hkIbdnw3axhuWMjlNB4o()
		{
			return Df8a1fw3fvhmUhnqaSaF;
		}
	}

	public class KCS_ContentObject : KCS_Database<cSTR_ContentUnit_Info>
	{
		[Serializable]
		[CompilerGenerated]
		internal sealed class _Closure_0024__
		{
			public static readonly _Closure_0024__ _0024I;

			public static Func<cSTR_ContentUnit_Info, int> _0024I14_002D0;

			private static _Closure_0024__ cuN4EZw23JxM1vkpWmml;

			public _Closure_0024__()
			{
				DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
				Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
				base._002Ector();
				int num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d55f76511ea946ea9e6f55660207eba1 != 0)
				{
					num = 3;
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

			static _Closure_0024__()
			{
				int num = 3;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						int num3 = num2;
						while (true)
						{
							switch (num3)
							{
							case 3:
								DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
								num3 = 2;
								continue;
							case 2:
								DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num3 = 1;
								}
								continue;
							case 1:
								goto end_IL_0010;
							case 0:
								return;
							}
							switch (num2)
							{
							case 991:
								break;
							default:
								return;
							case 10:
								_0024I = new _Closure_0024__();
								num3 = 10;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							break;
						}
						continue;
						end_IL_0010:
						break;
					}
					Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
					num = 1;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d042f0aee7114510806bec294d2125f4 == 0)
					{
						num = 10;
					}
				}
			}

			[SpecialName]
			internal int _Lambda_0024__14_002D0(cSTR_ContentUnit_Info x)
			{
				int num = 2;
				int order_id = default;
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
						case 1:
							return order_id;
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
						order_id = x.order_id;
						num2 = 5;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
						{
							num2 = 1;
						}
					}
				}
			}

			internal static bool lnT1eQw2uiLhT77wwx2w()
			{
				return cuN4EZw23JxM1vkpWmml == null;
			}

			internal static _Closure_0024__ p5xx4Ww2CM54Xvs2JpEP()
			{
				return cuN4EZw23JxM1vkpWmml;
			}
		}

		private static KCS_ContentObject RTxg62w3esdmvCiSIqa0;

		public string email_to_unsubcribe
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_07aeb1b959a64c638543f021bad0203d != 0)
							{
								num2 = 3;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public string utm_data
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public bool isFullWebScript
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ced26ce383ba42a981d9f9fde81fa526 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public KCS_ContentObject(string xText = "")
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 9;
			int num2 = default;
			bool flag2 = default;
			List<cSTR_ContentUnit_Info> list = default;
			bool flag = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 != 18)
					{
						if (num2 == 998)
						{
							goto IL_003a;
						}
						goto case 9;
					}
					isFullWebScript = false;
					num = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a366b9b3926a40a4820d509dd3f102c7 != 0)
					{
						num = 9;
					}
					break;
				case 4:
					if (!flag2)
					{
						num = 5;
						break;
					}
					goto case 10;
				case 0:
					utm_data = "";
					num2 = 18;
					goto IL_003a;
				case 2:
				case 5:
				case 6:
					email_to_unsubcribe = "";
					num = 13;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c1dfc408d0874dcdbd58405d8076791f == 0)
					{
						num = 0;
					}
					break;
				case 9:
					flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(xText, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
					num = 4;
					break;
				case 3:
					return;
				case 1:
					AddRange(list);
					num = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
					{
						num = 10;
					}
					break;
				case 7:
					if (!flag)
					{
						num = 2;
						break;
					}
					goto case 1;
				case 10:
					list = clsFunc_JSON.JSON_Convert_String_to_List<cSTR_ContentUnit_Info>(xText);
					num = 8;
					break;
				case 8:
					{
						flag = list != null;
						num = 7;
						break;
					}
					IL_003a:
					num = num2;
					break;
				}
			}
		}

		public string Get_to_String()
		{
			int num = 1;
			string result = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 12 && num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 2;
						case 2:
						case 4:
							return result;
						case 5:
							break;
						case 0:
							if (flag)
							{
								num3 = 3;
								continue;
							}
							break;
						case 3:
							result = clsFunc_JSON.JSON_Convert_List_to_String(this);
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
							{
								num3 = 0;
							}
							continue;
						case 1:
							flag = Count > 0;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8976e84415ee44c9a408271146de7c31 == 0)
							{
								num3 = 12;
							}
							continue;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				result = "";
				num = 12;
			}
		}

		public string Get_to_HTML()
		{
			int num = 26;
			Enumerator enumerator = default;
			int num6 = default;
			cSTR_ContentUnit_Info current = default;
			bool flag3 = default;
			StringBuilder stringBuilder = default;
			int num8 = default;
			string text = default;
			string result = default;
			bool flag = default;
			bool flag4 = default;
			bool flag2 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 34)
							{
								if (num2 == 1015)
								{
									goto end_IL_0014;
								}
								goto case 15;
							}
							try
							{
								enumerator = this.OrderBy((_Closure_0024__._0024I14_002D0 == null) ? (_Closure_0024__._0024I14_002D0 = [SpecialName] (cSTR_ContentUnit_Info x) =>
								{
									int num9 = 2;
									int order_id = default;
									while (true)
									{
										int num10 = num9;
										while (true)
										{
											switch (num10)
											{
											default:
												goto IL_0025;
											case 0:
											case 1:
												return order_id;
											case 2:
												break;
											}
											goto IL_005f;
											IL_0025:
											if (num9 == 990)
											{
												break;
											}
											goto IL_005f;
											IL_005f:
											order_id = x.order_id;
											num10 = 5;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 != 0)
											{
												num10 = 1;
											}
										}
									}
								}) : _Closure_0024__._0024I14_002D0).ToList().GetEnumerator();
								int num4 = 9;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62 != 0)
								{
									num4 = 1;
								}
								while (true)
								{
									int num5;
									switch (num4)
									{
									default:
										if (num6 == 12)
										{
											goto case 1;
										}
										if (num6 == 992)
										{
											goto IL_05c3;
										}
										goto case 3;
									case 2:
										current = enumerator.Current;
										num4 = 5;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
										{
											num4 = 0;
										}
										continue;
									case 1:
										flag3 = enumerator.MoveNext();
										num5 = 3;
										goto IL_05bf;
									case 3:
										if (!flag3)
										{
											num4 = 4;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_486a6f276bc845dbaf6200d9b5c6e2e3 == 0)
											{
												num4 = 6;
											}
											continue;
										}
										goto case 2;
									case 0:
										e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, current.Get_to_HTML(P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(email_to_unsubcribe, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0, utm_data), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
										num5 = 12;
										goto IL_05bf;
									case 4:
										break;
										IL_05bf:
										num6 = num5;
										goto IL_05c3;
										IL_05c3:
										num4 = num6;
										continue;
									}
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num7 = 5;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num7 = 0;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 988)
										{
											num7 = num8;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 9;
						case 19:
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6FE807A8 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num3 = 6;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
							{
								num3 = 27;
							}
							continue;
						case 14:
						case 23:
							return result;
						case 17:
							if (flag)
							{
								num3 = 7;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
								{
									num3 = 31;
								}
								continue;
							}
							goto case 18;
						case 6:
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB081E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num3 = 3;
							continue;
						case 25:
							flag4 = isFullWebScript;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_416c7f565a5e41c48abc7267df866d1f == 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							if (!flag4)
							{
								num3 = 5;
								continue;
							}
							goto case 15;
						case 1:
						{
							string text2 = text;
							string text3 = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B41E1C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
							DateTime dateTime = zLCgpjT3tIDAdvpJ2efo.DwUTAOlWLtI(zLCgpjT3tIDAdvpJ2efo.hD4T3qCRSUb);
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text2, PyE7AgT5lI3ibLVq68YT.DwUTAOlWLtI(text3, checked(uAaq5BTjHFuDKt9ClneW.DwUTAOlWLtI(ref dateTime, uAaq5BTjHFuDKt9ClneW.YOiTjN3pWkK) - 2012), PyE7AgT5lI3ibLVq68YT.uAVT5WDmEJX), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num3 = 4;
							continue;
						}
						case 15:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2B8EA70 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 16;
							continue;
						case 10:
						case 21:
							result = x31ys6TNxxJZmopfgNa4.DwUTAOlWLtI(stringBuilder, x31ys6TNxxJZmopfgNa4.LQCTN4o4hwn);
							num3 = 14;
							continue;
						case 2:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x35C7C7AB ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bf6ba9f106d74351b8117b1c561b86f8 == 0)
							{
								num3 = 17;
							}
							continue;
						case 18:
							flag2 = isFullWebScript;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
							{
								num3 = 8;
							}
							continue;
						case 3:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, text, e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 18;
							continue;
						case 13:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x1FEB156E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_eed22960f0ae4889b9daaa3f5be32a62), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 2;
							continue;
						case 8:
							if (!flag2)
							{
								num3 = 32;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e8a3cc8244a4f4e878a2728db39108d == 0)
								{
									num3 = 10;
								}
								continue;
							}
							goto case 20;
						case 9:
							flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(email_to_unsubcribe, "", false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
							num3 = 17;
							continue;
						case 11:
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(-(-110217673) ^ 0x2BD6202A ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379 == 0)
							{
								num3 = 5;
							}
							continue;
						case 27:
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, cckq8MTun0irHSrOWEwS.DwUTAOlWLtI(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x47210CFA ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4d1bc86aac184a668b4c2cc57cfed7a7), kcs_common.clsSYS_VAR.SYS_Link_KCS_Unsubscribe, email_to_unsubcribe, Helper_Func.md5(yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(email_to_unsubcribe, kcs_common.clsSYS_VAR.SYS_Protect_Key_v4, yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5)), cckq8MTun0irHSrOWEwS.GncTu09caSn), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num3 = 6;
							continue;
						case 7:
							text = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x111A4CEE ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290);
							num3 = 11;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_91c612b654094ce59eb56de2b6265e9b != 0)
							{
								num3 = 9;
							}
							continue;
						case 20:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x116C76D0 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 21;
							continue;
						case 24:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2EA18837 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1298ea8d3ede4a7780193de8dc1ed379), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 22;
							continue;
						case 26:
							stringBuilder = new StringBuilder();
							num = 25;
							break;
						case 12:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x70A4B866 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_211012fd0ecf435d9e8d41ab7967a62c), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 24;
							continue;
						case 5:
						case 22:
							num = 34;
							break;
						case 4:
							text = yFTwJhTTzhEFTd89IDEf.DwUTAOlWLtI(text, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x2854979C ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_23c956e071a8436e9c13446ba61adbd0), yFTwJhTTzhEFTd89IDEf.s8MTwAqi1M5);
							num = 19;
							break;
						case 16:
							e5BhStTEB4OJ2kiks6AM.DwUTAOlWLtI(stringBuilder, DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE8E3AC ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060), e5BhStTEB4OJ2kiks6AM.abUTEbZuxig);
							num3 = 13;
							continue;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
			}
		}

		static KCS_ContentObject()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool BPZp57w3MUEWB6c57vcZ()
		{
			return RTxg62w3esdmvCiSIqa0 == null;
		}

		internal static KCS_ContentObject ywk2Pjw3vwOulKEZf4PV()
		{
			return RTxg62w3esdmvCiSIqa0;
		}
	}

	public class KCS_ContentEditor
	{
		internal static KCS_ContentEditor rihdaiw3g6k5eUKCyJPi;

		public string title
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_173a0bdbb0d3442b8628a8ad6062ec0f != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public KCS_ContentObject content
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string content_html
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 6;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_83093fe986964a1283ef9812cdbb170e == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public string submit_confirm
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 1:
							break;
						case 0:
							return;
						}
						goto IL_0034;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0034;
						IL_0034:
						field = value;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4fa980f0f54b4dac9b5472fa9e3ca804 == 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public bool status
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				do
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 0:
							return;
						case 1:
							field = value;
							num2 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8d23fdd4f4244a3f866c8b6b425d3c1b == 0)
							{
								num2 = 2;
							}
							continue;
						}
						break;
					}
				}
				while (num == 989);
			}
		}

		public bool option_isWithStatus
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 1;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						default:
							goto IL_0021;
						case 0:
							return;
						case 1:
							break;
						}
						goto IL_0035;
						IL_0021:
						if (num == 989)
						{
							break;
						}
						goto IL_0035;
						IL_0035:
						field = value;
						num2 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_992f3a2b29d74d12a39e9d605d4ddc30 != 0)
						{
							num2 = 0;
						}
					}
				}
			}
		}

		public KCS_ContentEditor()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 1;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ec7689cc63fa49f4948c601de8e6883c != 0)
			{
				num = 8;
			}
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (num2 == 990)
					{
						num = num2;
						break;
					}
					goto case 0;
				case 0:
					submit_confirm = "";
					num = 2;
					break;
				case 2:
					return;
				case 1:
					content = new KCS_ContentObject();
					num = 6;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c0f3a14a2e3f468086630f28ab0c0449 != 0)
					{
						num = 0;
					}
					break;
				}
			}
		}

		public bool Show_Editor()
		{
			int num = 20;
			vContent_Editor vContent_Editor3 = default;
			bool valueOrDefault = default;
			bool? flag2 = default;
			bool flag4 = default;
			bool flag3 = default;
			List<cSTR_ContentUnit_Info> list = default;
			bool? flag5 = default;
			vContent_Editor vContent_Editor2 = default;
			bool result = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						bool? flag;
						switch (num3)
						{
						default:
							if (num2 != 34)
							{
								if (num2 == 1015)
								{
									goto end_IL_0014;
								}
								goto case 10;
							}
							x2SS8QT27XwKfYZfdc6C.DwUTAOlWLtI(vContent_Editor3.txtName, title, x2SS8QT27XwKfYZfdc6C.DEaT2ygCHW3);
							num3 = 26;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_af53f76055f04cb2b590a0246351a009 != 0)
							{
								num3 = 14;
							}
							continue;
						case 23:
							valueOrDefault = flag2 == true;
							num3 = 11;
							continue;
						case 7:
							if (flag2.HasValue)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c74abd368284475084d990021f375106 == 0)
								{
									num3 = 32;
								}
								continue;
							}
							goto case 9;
						case 18:
							flag4 = !option_isWithStatus;
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_87057f0ca6f747f6a0da3e25c253fb4c != 0)
							{
								num3 = 17;
							}
							continue;
						case 13:
							flag3 = list != null;
							num3 = 32;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb != 0)
							{
								num3 = 0;
							}
							continue;
						case 8:
							flag = flag5;
							goto IL_03d2;
						case 12:
							vContent_Editor3.submit_confirm = submit_confirm;
							num = 34;
							break;
						case 27:
							vContent_Editor3 = null;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc != 0)
							{
								num3 = 1;
							}
							continue;
						case 20:
							vContent_Editor2 = new vContent_Editor(content.Get_to_String());
							num3 = 19;
							continue;
						case 15:
							result = true;
							num3 = 6;
							continue;
						case 14:
							flag2 = jmuLuMTopT1IlYXQ4JSl.DwUTAOlWLtI(vContent_Editor3, jmuLuMTopT1IlYXQ4JSl.pOKToVeGNko);
							num3 = 7;
							continue;
						case 10:
							LSnBc9T2kpDm7ATp4wSC.DwUTAOlWLtI(vContent_Editor3.chkIsStatus, Visibility.Hidden, LSnBc9T2kpDm7ATp4wSC.uTmT233nu3W);
							num3 = 14;
							continue;
						case 26:
							XPLTYPTnBXugyQar5ycR.DwUTAOlWLtI(vContent_Editor3.chkIsStatus, status, XPLTYPTnBXugyQar5ycR.osmTnbDheRI);
							num3 = 18;
							continue;
						case 4:
							result = false;
							num3 = 24;
							continue;
						case 0:
							if (flag3)
							{
								num3 = 5;
								continue;
							}
							goto case 21;
						case 17:
							if (flag4)
							{
								num3 = 18;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_55157c6a26ab4705be342280b3f90177 == 0)
								{
									num3 = 10;
								}
								continue;
							}
							goto case 14;
						case 9:
							flag5 = null;
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70 == 0)
							{
								num3 = 9;
							}
							continue;
						case 3:
							list = clsFunc_JSON.JSON_Convert_String_to_List<cSTR_ContentUnit_Info>(vContent_Editor2.result_content);
							num3 = 13;
							continue;
						case 5:
							content.AddRange(list);
							num = 21;
							break;
						case 19:
							vContent_Editor3 = vContent_Editor2;
							num3 = 12;
							continue;
						case 11:
							if (valueOrDefault)
							{
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 != 0)
								{
									num3 = 23;
								}
								continue;
							}
							goto case 27;
						case 25:
							content_html = vContent_Editor2.result_html;
							num3 = 22;
							continue;
						case 1:
							content.Clear();
							num3 = 8;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f8b9c35f44d948538301aa2abb7742ed == 0)
							{
								num3 = 3;
							}
							continue;
						case 22:
							status = vContent_Editor2.result_status;
							num3 = 15;
							continue;
						case 21:
							title = vContent_Editor2.result_title;
							num3 = 17;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b != 0)
							{
								num3 = 25;
							}
							continue;
						case 6:
						case 16:
						case 24:
							return result;
						case 2:
							{
								flag = flag2 != true;
								goto IL_03d2;
							}
							IL_03d2:
							flag2 = flag;
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_34c5fe95ed984bdea0678bca4c7ccc92 == 0)
							{
								num3 = 23;
							}
							continue;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
			}
		}

		static KCS_ContentEditor()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool H2osH8w3dffoT9CfMsZ3()
		{
			return rihdaiw3g6k5eUKCyJPi == null;
		}

		internal static KCS_ContentEditor E3BkRuw38jCIMCvLRSvD()
		{
			return rihdaiw3g6k5eUKCyJPi;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__5_002D0
	{
		public string _0024VB_0024Local_xText;

		internal static _Closure_0024__5_002D0 Dt7Jgfw3Ut0T8vQpFor9;

		public _Closure_0024__5_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
			Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
			base._002Ector();
			int num = 5;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3b5f5ee1e74f4c51ad9eeb6436520fa4 == 0)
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

		[SpecialName]
		internal bool _Lambda_0024__0(KeyValuePair<ENUM_HeaderLevel, string> kvp)
		{
			int num = 2;
			bool result = default;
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
						result = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(kvp.Value, _0024VB_0024Local_xText, false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) == 0;
						num2 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_3ca28f6dff6c4be498484d60290cc3e7 != 0)
						{
							num2 = 7;
						}
						break;
					}
					continue;
					end_IL_0014:
					break;
				}
			}
		}

		static _Closure_0024__5_002D0()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool vByRmSw3LHGmAgFmeMrF()
		{
			return Dt7Jgfw3Ut0T8vQpFor9 == null;
		}

		internal static _Closure_0024__5_002D0 mVbicIw3X4qwesRpiTDr()
		{
			return Dt7Jgfw3Ut0T8vQpFor9;
		}
	}

	private static readonly Dictionary<ENUM_HeaderLevel, string> EnumToTextMap_HeaderLevel;

	internal static clsFunc_Editor GKQorGw7OAXZHCSWUJlN;

	static clsFunc_Editor()
	{
		int num = 3;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 10)
						{
							if (num2 == 991)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
						{
							num3 = 2;
						}
						continue;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num = 10;
						break;
					case 1:
						return;
					case 0:
						EnumToTextMap_HeaderLevel = new Dictionary<ENUM_HeaderLevel, string>
						{
							{
								ENUM_HeaderLevel.H1,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78EBB197 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb)
							},
							{
								ENUM_HeaderLevel.H2,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x3A7CA676 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea)
							},
							{
								ENUM_HeaderLevel.H3,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x6DE8C59E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060)
							},
							{
								ENUM_HeaderLevel.H4,
								DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F61F95 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70)
							}
						};
						num3 = 4;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 == 0)
						{
							num3 = 1;
						}
						continue;
					case 3:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num = 2;
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	public clsFunc_Editor()
	{
		DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
		Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
		base._002Ector();
		int num = 0;
		if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bdbf2b3870ac4c969ae24a7291c94e4f == 0)
		{
			num = 2;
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

	public static ENUM_HeaderLevel Return_HeaderLevel_ID_by_Text(string xText)
	{
		int num = 2;
		ENUM_HeaderLevel key = default;
		_Closure_0024__5_002D0 obj = default;
		KeyValuePair<ENUM_HeaderLevel, string> keyValuePair = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 11)
						{
							if (num2 == 992)
							{
								goto end_IL_0014;
							}
							goto case 3;
						}
						goto case 0;
					case 0:
						return key;
					case 2:
						obj = new _Closure_0024__5_002D0();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_72d40370244d4af084097048e90c25ae != 0)
						{
							num3 = 7;
						}
						continue;
					case 4:
						break;
					case 1:
						obj._0024VB_0024Local_xText = xText;
						num3 = 3;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
						{
							num3 = 3;
						}
						continue;
					case 3:
						keyValuePair = EnumToTextMap_HeaderLevel.FirstOrDefault(obj._Lambda_0024__0);
						num3 = 4;
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			key = keyValuePair.Key;
			num = 11;
			if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7e9a654c08c0410d8e2f0ade45061808 == 0)
			{
				num = 7;
			}
		}
	}

	public static string Return_HeaderLevel_Text_by_ID(ENUM_HeaderLevel xID)
	{
		int num = 3;
		string result = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 12 && num2 == 993)
						{
							goto end_IL_0014;
						}
						goto case 0;
					case 4:
						result = EnumToTextMap_HeaderLevel[xID];
						num3 = 0;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c4de71247ec540cbbf6e1be4be00011e == 0)
						{
							num3 = 6;
						}
						continue;
					case 1:
						break;
					case 0:
					case 5:
						return result;
					case 2:
						if (flag)
						{
							num3 = 4;
							continue;
						}
						break;
					case 3:
						flag = EnumToTextMap_HeaderLevel.ContainsKey(xID);
						num3 = 2;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_9e873d875c5b499390cf4a480879a6a4 != 0)
						{
							num3 = 1;
						}
						continue;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
			result = "";
			num = 12;
		}
	}

	public static List<string> Get_HeaderLevel()
	{
		int num = 5;
		List<string> list = default;
		List<string> result = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 == 13)
						{
							list.Add(Return_HeaderLevel_Text_by_ID(ENUM_HeaderLevel.H2));
							num3 = 2;
							continue;
						}
						goto IL_0043;
					case 0:
					case 6:
						return result;
					case 3:
						list.Add(Return_HeaderLevel_Text_by_ID(ENUM_HeaderLevel.H4));
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 != 0)
						{
							num3 = 1;
						}
						continue;
					case 4:
						goto end_IL_0010;
					case 1:
						result = list;
						num3 = 6;
						continue;
					case 5:
						list = new List<string>();
						num3 = 4;
						continue;
					case 2:
						break;
					}
					goto IL_00fa;
					IL_0043:
					if (num2 == 994)
					{
						break;
					}
					goto IL_00fa;
					IL_00fa:
					list.Add(Return_HeaderLevel_Text_by_ID(ENUM_HeaderLevel.H3));
					num3 = 3;
					if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
					{
						num3 = 10;
					}
				}
				continue;
				end_IL_0010:
				break;
			}
			list.Add(Return_HeaderLevel_Text_by_ID(ENUM_HeaderLevel.H1));
			num = 13;
		}
	}

	internal static bool NAHF6Rw7QajP2QDGOB42()
	{
		return GKQorGw7OAXZHCSWUJlN == null;
	}

	internal static clsFunc_Editor PJNEdLw7G9jJonjipoX4()
	{
		return GKQorGw7OAXZHCSWUJlN;
	}
}
