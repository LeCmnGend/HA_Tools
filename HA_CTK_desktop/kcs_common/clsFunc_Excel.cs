using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_Excel
{
	private static object eOecoNNcEZ;

	private static object C2lcfs6MRa;

	private static object DyXcunFgW6;

	private static CultureInfo giXcA5hSnQ;

	private static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array qMqcMctKk9;

	private static clsFunc_Excel a2xoRr69aYZB6NeqsUP8;

	public clsFunc_Excel()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static int Excel_Find_Key(string String_Key, string Column_Head_Text)
	{
		int num = 1;
		do
		{
			string text = Column_Head_Text + num.ToString().Trim();
			Type typeFromHandle = typeof(Strings);
			string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21368);
			object[] array = new object[1];
			object dyXcunFgW = DyXcunFgW6;
			string memberName2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
			object[] array2 = new object[1] { text };
			object[] array3 = array2;
			bool[] array4 = new bool[1] { true };
			bool[] array5 = array4;
			object obj = NewLateBinding.LateGet(dyXcunFgW, null, memberName2, array2, null, null, array4);
			if (array5[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array3[0]), typeof(string));
			}
			object instance;
			array[0] = NewLateBinding.LateGet(instance = obj, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null);
			object[] array6 = array;
			bool[] array7;
			object left = NewLateBinding.LateGet(null, typeFromHandle, memberName, array, null, null, array7 = new bool[1] { true });
			if (array7[0])
			{
				NewLateBinding.LateSetComplex(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[1] { array6[0] }, null, null, OptimisticSet: true, RValueBase: true);
			}
			if (!Operators.ConditionalCompareObjectEqual(left, Strings.UCase(String_Key), TextCompare: false))
			{
				num = checked(num + 1);
				continue;
			}
			return num;
		}
		while (num <= 2000);
		int result = default;
		return result;
	}

	public static int Excel_Find_Key(string String_Key)
	{
		string value = qMqcMctKk9.Find_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21410), String_Key, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21420));
		return Conversions.ToInteger(value);
	}

	public static void Excel_Get_Keys(string Column_Head_Text, string KEY_END_OF_FILE = "KEY_END_OF_FILE")
	{
		qMqcMctKk9 = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array();
		int num = 1;
		do
		{
			string text = Column_Head_Text + num.ToString().Trim();
			object dyXcunFgW = DyXcunFgW6;
			string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
			object[] array = new object[1] { text };
			object[] array2 = array;
			bool[] array3 = new bool[1] { true };
			bool[] array4 = array3;
			object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
			if (array4[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
			}
			string text2 = Conversions.ToString(NewLateBinding.LateGet(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null));
			if (Operators.CompareString(text2, "", TextCompare: false) != 0)
			{
				if (Operators.CompareString(text2, KEY_END_OF_FILE, TextCompare: false) == 0)
				{
					break;
				}
				clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
				kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21410), text2);
				kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21420), Conversions.ToString(num));
				qMqcMctKk9.Add(kCS_DATA_Tag_Object);
			}
			num = checked(num + 1);
		}
		while (num <= 5000);
	}

	public static string Excel_Get_Cell_Value(string Column_Label, int Row_Num)
	{
		string text = Column_Label + Row_Num.ToString().Trim();
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		return Conversions.ToString(NewLateBinding.LateGet(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null));
	}

	public static void Excel_Set_Range_Value(string Column_Label, int Row_Num, object tValue)
	{
		string text = Column_Label + Conversions.ToString(Row_Num);
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateSetComplex(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[1] { tValue }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public static void Excel_Set_Range_Value(int Column_Num, int Row_Num, object tValue)
	{
		string text = Conversions.ToString(Strings.Chr(checked(Column_Num + 64))) + Conversions.ToString(Row_Num);
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateSetComplex(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[1] { tValue }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public static void Excel_Set_Range_Image(string Column_Label, int Row_Num, string imagePath)
	{
		try
		{
			string text = Column_Label + Conversions.ToString(Row_Num);
			object dyXcunFgW = DyXcunFgW6;
			string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
			object[] array = new object[1] { text };
			object[] array2 = array;
			bool[] array3 = new bool[1] { true };
			bool[] array4 = array3;
			object obj = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
			if (array4[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
			}
			object objectValue = RuntimeHelpers.GetObjectValue(obj);
			double num = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21436), new object[0], null, null, null));
			double num2 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21448), new object[0], null, null, null));
			double num3 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21458), new object[0], null, null, null));
			double num4 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21472), new object[0], null, null, null));
			object instance = NewLateBinding.LateGet(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21488), new object[0], null, null, null);
			string memberName2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21504);
			object[] array5 = new object[7];
			array5[6] = imagePath;
			array5[0] = false;
			array5[1] = true;
			array5[2] = num;
			array5[3] = num2;
			array5[4] = num3;
			array5[5] = num4;
			NewLateBinding.LateCall(instance, null, memberName2, array2 = array5, new string[6]
			{
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21528),
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21552),
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21436),
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21448),
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21458),
				LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21472)
			}, null, array4 = new bool[7] { false, false, true, true, true, true, true }, IgnoreReturn: true);
			if (array4[6])
			{
				imagePath = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[6]), typeof(string));
			}
			if (array4[2])
			{
				num = (double)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[2]), typeof(double));
			}
			if (array4[3])
			{
				num2 = (double)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[3]), typeof(double));
			}
			if (array4[4])
			{
				num3 = (double)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[4]), typeof(double));
			}
			if (array4[5])
			{
				num4 = (double)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[5]), typeof(double));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception prompt = ex;
			Interaction.MsgBox(prompt);
			ProjectData.ClearProjectError();
		}
	}

	public static string Excel_Column_ID_to_Label(int col_id)
	{
		return Conversions.ToString(Strings.Chr(checked(col_id + 64)));
	}

	public static void Excel_Open_App()
	{
		giXcA5hSnQ = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = new CultureInfo(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21588));
		eOecoNNcEZ = RuntimeHelpers.GetObjectValue(Interaction.CreateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21602)));
	}

	public static void Excel_Close_App()
	{
		eOecoNNcEZ = null;
		Thread.CurrentThread.CurrentCulture = giXcA5hSnQ;
	}

	public static void Excel_Open_File(string file_name, int isSetWorkSheet = 1)
	{
		object instance = NewLateBinding.LateGet(eOecoNNcEZ, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21640), new object[0], null, null, null);
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21662);
		object[] array = new object[1] { file_name };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			file_name = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		C2lcfs6MRa = RuntimeHelpers.GetObjectValue(obj);
		obj = NewLateBinding.LateGet(C2lcfs6MRa, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21674), array2 = new object[1] { isSetWorkSheet }, null, null, array4 = new bool[1] { true });
		if (array4[0])
		{
			isSetWorkSheet = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		DyXcunFgW6 = RuntimeHelpers.GetObjectValue(obj);
	}

	public static void Excel_Close_File(bool isWithSave = true)
	{
		if (isWithSave)
		{
			NewLateBinding.LateCall(C2lcfs6MRa, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21698), new object[0], null, null, null, IgnoreReturn: true);
		}
		NewLateBinding.LateCall(C2lcfs6MRa, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21710), new object[0], null, null, null, IgnoreReturn: true);
		DyXcunFgW6 = null;
		C2lcfs6MRa = null;
	}

	public static void Excel_Set_Current_WorkSheet(int id)
	{
		object c2lcfs6MRa = C2lcfs6MRa;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21674);
		object[] array = new object[1] { id };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(c2lcfs6MRa, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			id = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		DyXcunFgW6 = RuntimeHelpers.GetObjectValue(obj);
	}

	public static bool Excel_ExportToPDF(string save_file_pdf)
	{
		bool result;
		try
		{
			object dyXcunFgW = DyXcunFgW6;
			string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21724);
			object[] array = new object[2] { 0, save_file_pdf };
			object[] array2 = array;
			bool[] array3 = new bool[2] { false, true };
			bool[] array4 = array3;
			NewLateBinding.LateCall(dyXcunFgW, null, memberName, array, null, null, array3, IgnoreReturn: true);
			if (array4[1])
			{
				save_file_pdf = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(string));
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result = false;
			ProjectData.ClearProjectError();
			goto IL_0078;
		}
		result = true;
		goto IL_0078;
		IL_0078:
		return result;
	}

	public static void Excel_Hide_Range(int Row_Start, int Row_End)
	{
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382), new object[1] { LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112) + Conversions.ToString(Row_Start) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21766) + Conversions.ToString(Row_End) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21774), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21796), new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public static void Excel_Hide_Cell(int Row_ID)
	{
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382), new object[1] { LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112) + Conversions.ToString(Row_ID) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21774), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21796), new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public static void Excel_Select_Cell(int Col_ID, int Row_ID)
	{
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21812);
		object[] array = new object[2] { Row_ID, Col_ID };
		object[] array2 = array;
		bool[] array3 = new bool[2] { true, true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			Row_ID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		if (array4[1])
		{
			Col_ID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
		}
		NewLateBinding.LateCall(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
	}

	public static void Excel_Select_Row(int Row_ID)
	{
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21842);
		object[] array = new object[1] { Row_ID };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			Row_ID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		NewLateBinding.LateCall(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
	}

	public static void Excel_PasteTo(string Column_Name, int Row_ID)
	{
		NewLateBinding.LateCall(NewLateBinding.LateGet(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382), new object[1] { Column_Name + Conversions.ToString(Row_ID) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateCall(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21854), new object[0], null, null, null, IgnoreReturn: true);
	}

	public static void Excel_PasteFormat(int CopyFromRowID, string pasteFromColLabel, string pasteToColLabel, int pasteFromRowID, int pasteToRowID)
	{
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21842);
		object[] array = new object[1] { CopyFromRowID };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			CopyFromRowID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		NewLateBinding.LateCall(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21868), new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21880), new object[1] { pasteFromColLabel + Conversions.ToString(pasteFromRowID) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062) + pasteToColLabel + Conversions.ToString(pasteToRowID) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21894), new object[1] { -4122 }, null, null, null, IgnoreReturn: true);
	}

	public static void Excel_CopyRange(string copy_rangename, string copyToCell)
	{
		object dyXcunFgW = DyXcunFgW6;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21880);
		object[] array = new object[1] { copy_rangename };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance = NewLateBinding.LateGet(dyXcunFgW, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			copy_rangename = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateCall(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21868), new object[0], null, null, null, IgnoreReturn: true);
		instance = NewLateBinding.LateGet(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21880), array2 = new object[1] { copyToCell }, null, null, array4 = new bool[1] { true });
		if (array4[0])
		{
			copyToCell = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateCall(instance, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateCall(DyXcunFgW6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21854), new object[0], null, null, null, IgnoreReturn: true);
	}

	static clsFunc_Excel()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool gmrtn869C1P6EVpA9jad()
	{
		return a2xoRr69aYZB6NeqsUP8 == null;
	}

	internal static clsFunc_Excel kiaA2569Gy4JP0XZZyyN()
	{
		return a2xoRr69aYZB6NeqsUP8;
	}
}
