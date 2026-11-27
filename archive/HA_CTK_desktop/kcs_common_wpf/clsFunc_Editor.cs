using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

public class clsFunc_Editor
{
	public enum ENUM_ContentUnit_Type
	{
		Text = 1,
		Image,
		Youtube_Clip
	}

	public enum ENUM_Text_Format
	{
		None,
		H1,
		H2,
		H3,
		H4,
		Bold
	}

	public class cSTR_ContentUnit_Info
	{
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_1035;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_ContentUnit_Type aGSSMRNQsH;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_1036;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private ENUM_Text_Format eNUM_Text_FormatField_1037;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int int32Field_1038;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private int NhQSzycbeu;

		internal static cSTR_ContentUnit_Info DYNRt676ILbflEcETJKP;

		public int id
		{
			[CompilerGenerated]
			get
			{
				return int32Field_1035;
			}
			[CompilerGenerated]
			set
			{
				int32Field_1035 = value;
			}
		}

		public ENUM_ContentUnit_Type type
		{
			[CompilerGenerated]
			get
			{
				return aGSSMRNQsH;
			}
			[CompilerGenerated]
			set
			{
				aGSSMRNQsH = value;
			}
		}

		public string content
		{
			[CompilerGenerated]
			get
			{
				return stringField_1036;
			}
			[CompilerGenerated]
			set
			{
				stringField_1036 = value;
			}
		}

		public ENUM_Text_Format text_format
		{
			[CompilerGenerated]
			get
			{
				return eNUM_Text_FormatField_1037;
			}
			[CompilerGenerated]
			set
			{
				eNUM_Text_FormatField_1037 = value;
			}
		}

		public int xwidth
		{
			[CompilerGenerated]
			get
			{
				return int32Field_1038;
			}
			[CompilerGenerated]
			set
			{
				int32Field_1038 = value;
			}
		}

		public int xheight
		{
			[CompilerGenerated]
			get
			{
				return NhQSzycbeu;
			}
			[CompilerGenerated]
			set
			{
				NhQSzycbeu = value;
			}
		}

		public cSTR_ContentUnit_Info()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			text_format = ENUM_Text_Format.None;
			xwidth = 800;
		}

		static cSTR_ContentUnit_Info()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool tqoqPK76sK3wn4ZAdGZQ()
		{
			return DYNRt676ILbflEcETJKP == null;
		}

		internal static cSTR_ContentUnit_Info N26YEI76dMtvm20A5MaQ()
		{
			return DYNRt676ILbflEcETJKP;
		}
	}

	public class KCS_ContentObject : List<cSTR_ContentUnit_Info>
	{
		internal static KCS_ContentObject pxTJIM76xSXJmkxGetbD;

		public KCS_ContentObject(string xText)
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

			List<cSTR_ContentUnit_Info> list = clsFunc_JSON.JSON_Convert_String_to_List<cSTR_ContentUnit_Info>(xText);
			if (list != null)
			{
				AddRange(list);
			}
		}

		public string Get_to_String()
		{
			return clsFunc_JSON.JSON_Convert_List_to_String(this);
		}

		public string Get_to_HTML(bool isFullWebScript = false)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (isFullWebScript)
			{
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36750));
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36784));
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36872));
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(36996));
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37108));
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37192));
			}
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					cSTR_ContentUnit_Info current = enumerator.Current;
					switch (current.type)
					{
					case ENUM_ContentUnit_Type.Text:
						switch (current.text_format)
						{
						case ENUM_Text_Format.None:
							stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37238), current.content));
							break;
						case ENUM_Text_Format.H1:
							stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37262), current.content));
							break;
						case ENUM_Text_Format.H2:
							stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37290), current.content));
							break;
						case ENUM_Text_Format.H3:
							stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37318), current.content));
							break;
						case ENUM_Text_Format.H4:
							stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37346), current.content));
							break;
						case ENUM_Text_Format.Bold:
							stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37374), current.content));
							break;
						}
						break;
					case ENUM_ContentUnit_Type.Image:
						stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37418), current.content, current.xwidth, current.xheight));
						break;
					case ENUM_ContentUnit_Type.Youtube_Clip:
						stringBuilder.AppendLine(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37506), current.xwidth, current.content));
						break;
					}
				}
			}
			if (isFullWebScript)
			{
				stringBuilder.AppendLine(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(37680));
			}
			return stringBuilder.ToString();
		}

		public void Show_Editor()
		{
			vContent_Editor vContent_Editor2 = new vContent_Editor(Get_to_String());
			if (!vContent_Editor2.ShowDialog() != true)
			{
				Clear();
				List<cSTR_ContentUnit_Info> list = clsFunc_JSON.JSON_Convert_String_to_List<cSTR_ContentUnit_Info>(vContent_Editor2.result_content);
				if (list != null)
				{
					AddRange(list);
				}
			}
		}

		static KCS_ContentObject()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool AtDyvN76b6W9jkurCqMY()
		{
			return pxTJIM76xSXJmkxGetbD == null;
		}

		internal static KCS_ContentObject VlYJYv762M1vTvYRc8yv()
		{
			return pxTJIM76xSXJmkxGetbD;
		}
	}

	internal static clsFunc_Editor bex9yn6wI5gEV2GBZpZp;

	public clsFunc_Editor()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	static clsFunc_Editor()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Ouo1rZ6wsGU4SXqHDP7o()
	{
		return bex9yn6wI5gEV2GBZpZp == null;
	}

	internal static clsFunc_Editor hPO95T6wda1vPHqFwPIh()
	{
		return bex9yn6wI5gEV2GBZpZp;
	}
}
