using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class KCS_Excel_Object
{
	private object generatedField_0869;

	private object oJBYW1idla;

	private object generatedField_0870;

	private CultureInfo cultureInfoField_0871;

	private clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Array ubUYBTemkV;

	internal static KCS_Excel_Object rGZr4b6erE7gM8ytkxbX;

	public KCS_Excel_Object()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		Start_Excel();
	}

	public void Start_Excel()
	{
		cultureInfoField_0871 = Thread.CurrentThread.CurrentCulture;
		Thread.CurrentThread.CurrentCulture = new CultureInfo(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21588));
		generatedField_0869 = RuntimeHelpers.GetObjectValue(Interaction.CreateObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21602)));
		NewLateBinding.LateSet(generatedField_0869, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30686), new object[1] { false }, null, null);
		NewLateBinding.LateSet(generatedField_0869, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30718), new object[1] { false }, null, null);
	}

	public void Close_Excel()
	{
		generatedField_0869 = null;
		Thread.CurrentThread.CurrentCulture = cultureInfoField_0871;
	}

	public void Open_File(string file_name, int isSetWorkSheet = 1)
	{
		object instance = NewLateBinding.LateGet(generatedField_0869, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21640), new object[0], null, null, null);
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
		oJBYW1idla = RuntimeHelpers.GetObjectValue(obj);
		obj = NewLateBinding.LateGet(oJBYW1idla, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21674), array2 = new object[1] { isSetWorkSheet }, null, null, array4 = new bool[1] { true });
		if (array4[0])
		{
			isSetWorkSheet = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		generatedField_0870 = RuntimeHelpers.GetObjectValue(obj);
	}

	public void Close_File(bool isWithSave = true)
	{
		if (isWithSave)
		{
			NewLateBinding.LateCall(oJBYW1idla, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21698), new object[0], null, null, null, IgnoreReturn: true);
		}
		NewLateBinding.LateCall(oJBYW1idla, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21710), new object[0], null, null, null, IgnoreReturn: true);
		generatedField_0870 = null;
		oJBYW1idla = null;
	}

	public void Set_Current_WorkSheet(int id)
	{
		object instance = oJBYW1idla;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21674);
		object[] array = new object[1] { id };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object obj = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			id = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		generatedField_0870 = RuntimeHelpers.GetObjectValue(obj);
	}

	public void Get_Key_List(string Column_Head_Text, string KEY_END_OF_FILE = "KEY_END_OF_FILE")
	{
		ubUYBTemkV = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Array();
		object[,] array = Get_Range_Value(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30748), Column_Head_Text), 1000, 1);
		int num = 1;
		do
		{
			if (array[num, 1] != null && !Operators.ConditionalCompareObjectEqual(array[num, 1], "", TextCompare: false))
			{
				string text = Conversions.ToString(array[num, 1]);
				if (Operators.CompareString(text, KEY_END_OF_FILE, TextCompare: false) == 0)
				{
					break;
				}
				clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object();
				kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21410), text);
				kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21420), num);
				ubUYBTemkV.Add(kCS_DATA_Tag_Object);
			}
			num = checked(num + 1);
		}
		while (num <= 1000);
	}

	public int Find_Key(string String_Key)
	{
		string value = Conversions.ToString(ubUYBTemkV.Find_Value(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21410), String_Key, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21420)));
		return Conversions.ToInteger(value);
	}

	public string Get_Cell_Value(string Column_Label, int Row_Num)
	{
		string text = Column_Label + Row_Num.ToString().Trim();
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		return Conversions.ToString(NewLateBinding.LateGet(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null));
	}

	public object[,] Get_Range_Value(string startCell, int rows, int cols)
	{
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { startCell };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			startCell = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		object[] array5;
		bool[] array6;
		object obj = NewLateBinding.LateGet(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30760), array5 = new object[2] { rows, cols }, null, null, array6 = new bool[2] { true, true });
		if (array6[0])
		{
			rows = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[0]), typeof(int));
		}
		if (array6[1])
		{
			cols = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array5[1]), typeof(int));
		}
		object objectValue = RuntimeHelpers.GetObjectValue(obj);
		object[,] result = (object[,])NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null);
		Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(objectValue));
		return result;
	}

	public void Set_Cell_Value(string Column_Label, int Row_Num, object tValue)
	{
		string text = Column_Label + Conversions.ToString(Row_Num);
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateSetComplex(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[1] { tValue }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public void Set_Cell_Value(int Column_Num, int Row_Num, object tValue)
	{
		string text = Conversions.ToString(Strings.Chr(checked(Column_Num + 64))) + Conversions.ToString(Row_Num);
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { text };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateSetComplex(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[1] { tValue }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public void Set_Range_Value(string startCell, object[,] data)
	{
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
		object[] array = new object[1] { startCell };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			startCell = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30760), new object[2]
		{
			data.GetLength(0),
			data.GetLength(1)
		}, null, null, null));
		NewLateBinding.LateSet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[1] { data }, null, null);
		Marshal.ReleaseComObject(RuntimeHelpers.GetObjectValue(objectValue));
	}

	public void Set_Image(string Column_Label, int Row_Num, string imagePath)
	{
		try
		{
			string text = Column_Label + Conversions.ToString(Row_Num);
			object instance = generatedField_0870;
			string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382);
			object[] array = new object[1] { text };
			object[] array2 = array;
			bool[] array3 = new bool[1] { true };
			bool[] array4 = array3;
			object obj = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
			if (array4[0])
			{
				text = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
			}
			object objectValue = RuntimeHelpers.GetObjectValue(obj);
			double num = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21436), new object[0], null, null, null));
			double num2 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21448), new object[0], null, null, null));
			double num3 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21458), new object[0], null, null, null));
			double num4 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21472), new object[0], null, null, null));
			object instance2 = NewLateBinding.LateGet(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21488), new object[0], null, null, null);
			string memberName2 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21504);
			object[] array5 = new object[7];
			array5[6] = imagePath;
			array5[0] = false;
			array5[1] = true;
			array5[2] = num;
			array5[3] = num2;
			array5[4] = num3;
			array5[5] = num4;
			NewLateBinding.LateCall(instance2, null, memberName2, array2 = array5, new string[6]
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

	public string Return_Column_ID_to_Label(int col_id)
	{
		return Conversions.ToString(Strings.Chr(checked(col_id + 64)));
	}

	public bool Export_ToPDF(string save_file_pdf)
	{
		bool result;
		try
		{
			object instance = generatedField_0870;
			string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21724);
			object[] array = new object[2] { 0, save_file_pdf };
			object[] array2 = array;
			bool[] array3 = new bool[2] { false, true };
			bool[] array4 = array3;
			NewLateBinding.LateCall(instance, null, memberName, array, null, null, array3, IgnoreReturn: true);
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
			goto IL_0079;
		}
		result = true;
		goto IL_0079;
		IL_0079:
		return result;
	}

	public void Hide_Range(int Row_Start, int Row_End)
	{
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382), new object[1] { LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112) + Conversions.ToString(Row_Start) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21766) + Conversions.ToString(Row_End) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21774), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21796), new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public void Hide_Cell(int Row_ID)
	{
		NewLateBinding.LateSetComplex(NewLateBinding.LateGet(NewLateBinding.LateGet(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382), new object[1] { LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4112) + Conversions.ToString(Row_ID) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21774), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21796), new object[1] { true }, null, null, OptimisticSet: false, RValueBase: true);
	}

	public void Select_Cell(int Col_ID, int Row_ID)
	{
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21812);
		object[] array = new object[2] { Row_ID, Col_ID };
		object[] array2 = array;
		bool[] array3 = new bool[2] { true, true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			Row_ID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		if (array4[1])
		{
			Col_ID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[1]), typeof(int));
		}
		NewLateBinding.LateCall(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
	}

	public void Select_Row(int Row_ID)
	{
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21842);
		object[] array = new object[1] { Row_ID };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			Row_ID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		NewLateBinding.LateCall(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
	}

	public void PasteTo(string Column_Name, int Row_ID)
	{
		NewLateBinding.LateCall(NewLateBinding.LateGet(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21382), new object[1] { Column_Name + Conversions.ToString(Row_ID) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateCall(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21854), new object[0], null, null, null, IgnoreReturn: true);
	}

	public void CopyPaste_Format(int CopyFromRowID, string pasteFromColLabel, string pasteToColLabel, int pasteFromRowID, int pasteToRowID)
	{
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21842);
		object[] array = new object[1] { CopyFromRowID };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			CopyFromRowID = (int)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(int));
		}
		NewLateBinding.LateCall(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21868), new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateCall(NewLateBinding.LateGet(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21880), new object[1] { pasteFromColLabel + Conversions.ToString(pasteFromRowID) + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10062) + pasteToColLabel + Conversions.ToString(pasteToRowID) }, null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21894), new object[1] { -4122 }, null, null, null, IgnoreReturn: true);
	}

	public void CopyPaste_Range(string copy_rangename, string copyToCell)
	{
		object instance = generatedField_0870;
		string memberName = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21880);
		object[] array = new object[1] { copy_rangename };
		object[] array2 = array;
		bool[] array3 = new bool[1] { true };
		bool[] array4 = array3;
		object instance2 = NewLateBinding.LateGet(instance, null, memberName, array, null, null, array3);
		if (array4[0])
		{
			copy_rangename = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateCall(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21868), new object[0], null, null, null, IgnoreReturn: true);
		instance2 = NewLateBinding.LateGet(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21880), array2 = new object[1] { copyToCell }, null, null, array4 = new bool[1] { true });
		if (array4[0])
		{
			copyToCell = (string)Conversions.ChangeType(RuntimeHelpers.GetObjectValue(array2[0]), typeof(string));
		}
		NewLateBinding.LateCall(instance2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21826), new object[0], null, null, null, IgnoreReturn: true);
		NewLateBinding.LateCall(generatedField_0870, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21854), new object[0], null, null, null, IgnoreReturn: true);
	}

	static KCS_Excel_Object()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Bvn1ba6ewwOeL2sI1QbT()
	{
		return rGZr4b6erE7gM8ytkxbX == null;
	}

	internal static KCS_Excel_Object CBhuMI6ezwoiTnfXQccU()
	{
		return rGZr4b6erE7gM8ytkxbX;
	}
}
