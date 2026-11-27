using Application = Autodesk.AutoCAD.ApplicationServices.Core.Application;
using OpenMode = Autodesk.AutoCAD.DatabaseServices.OpenMode;
using Utils = Autodesk.AutoCAD.Internal.Utils;
using Exception = System.Exception;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Internal;
using Autodesk.AutoCAD.Runtime;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using ctk_common;
using fiPNYiyXQgtUgXPjpwj;
using kcs_common;
using kcs_common_wpf;
using GeneratedNamespace_0073;

namespace GeneratedNamespace_0070;

[StandardModule]
internal sealed class GeneratedType_0024
{
	private static bool qybyjAHud3;

	private static List<object> IVFytHLXTX;

	internal static object eSNOdo6hpWgRpiim58wB;

	static GeneratedType_0024()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		qybyjAHud3 = false;
		IVFytHLXTX = new List<object>();
	}

	public static string pB0y8GFu7j()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
		Database database = mdiActiveDocument.Database;
		Editor editor = mdiActiveDocument.Editor;
		string text = string.Empty;
		editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10834));
		PromptSelectionOptions val = new PromptSelectionOptions();
		val.MessageForAdding = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10834);
		PromptSelectionResult selection = editor.GetSelection(val);
		if ((int)selection.Status != 5100)
		{
			editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10960));
		}
		else
		{
			SelectionSet value = selection.Value;
			Transaction val2 = database.TransactionManager.StartTransaction();
			try
			{
				ObjectId[] objectIds = value.GetObjectIds();
				foreach (ObjectId val3 in objectIds)
				{
					DBObject val4 = val2.GetObject(val3, (OpenMode)0);
					Entity val5 = (Entity)(object)((val4 is Entity) ? val4 : null);
					if (val5 == null)
					{
						continue;
					}
					string name = ((object)val5).GetType().Name;
					if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10876), TextCompare: false) != 0)
					{
						if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10892), TextCompare: false) != 0)
						{
							editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10906) + ((object)val5).GetType().Name);
						}
						else
						{
							text += ((MText)val5).Text;
						}
					}
					else
					{
						text += ((DBText)val5).TextString;
					}
				}
				val2.Commit();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		return text;
	}

	public static string R0QyOuJZUA()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
		Database database = mdiActiveDocument.Database;
		Editor editor = mdiActiveDocument.Editor;
		string text = string.Empty;
		editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11032));
		PromptSelectionOptions val = new PromptSelectionOptions();
		val.MessageForAdding = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11032);
		PromptSelectionResult selection = editor.GetSelection(val);
		if ((int)selection.Status != 5100)
		{
			editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10960));
		}
		else
		{
			SelectionSet value = selection.Value;
			Transaction val2 = database.TransactionManager.StartTransaction();
			try
			{
				ObjectId[] objectIds = value.GetObjectIds();
				foreach (ObjectId val3 in objectIds)
				{
					DBObject val4 = val2.GetObject(val3, (OpenMode)0);
					Entity val5 = (Entity)(object)((val4 is Entity) ? val4 : null);
					if (val5 != null)
					{
						string name = ((object)val5).GetType().Name;
						if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10876), TextCompare: false) == 0)
						{
							text += ((DBText)val5).TextString;
						}
						else if (Operators.CompareString(name, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10892), TextCompare: false) == 0)
						{
							text += ((MText)val5).Text;
						}
						else
						{
							editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10906) + ((object)val5).GetType().Name);
						}
					}
				}
				val2.Commit();
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
		}
		return text;
	}

	public static List<decimal> Vl6y4V5kdM(object P_0)
	{
		List<decimal> list = new List<decimal>();
		MatchCollection matchCollection = Regex.Matches((string)P_0, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11074));
		foreach (Match item in matchCollection)
		{
			if (decimal.TryParse(item.Value, out var result))
			{
				list.Add(result);
			}
		}
		return list;
	}

	public static List<decimal> UWIylTox0B(object P_0)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		List<decimal> list = new List<decimal>();
		if (string.IsNullOrWhiteSpace((string)P_0))
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11084));
			return null;
		}
		try
		{
			MatchCollection matchCollection = Regex.Matches((string)P_0, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11074));
			if (matchCollection.Count >= 2)
			{
				if (decimal.TryParse(matchCollection[0].Value, out var result))
				{
					list.Add(result);
				}
				if (decimal.TryParse(matchCollection[1].Value, out var result2))
				{
					list.Add(result2);
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		if (list.Count != 2)
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11130));
			return null;
		}
		return list;
	}

	public static double Pn8yybHrjJ()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		double result = 0.0;
		Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
		Editor editor = mdiActiveDocument.Editor;
		Database database = mdiActiveDocument.Database;
		try
		{
			editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11278));
			TypedValue val = new TypedValue(0, (object)LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11356));
			SelectionFilter val2 = new SelectionFilter(new TypedValue[1] { val });
			PromptSelectionResult selection = editor.GetSelection(val2);
			if ((int)selection.Status != 5100)
			{
				editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10960));
			}
			else if (selection.Value.Count == 1)
			{
				Transaction val3 = database.TransactionManager.StartTransaction();
				try
				{
					ObjectId val4 = selection.Value.GetObjectIds()[0];
					DBObject val5 = val3.GetObject(val4, (OpenMode)0);
					Entity val6 = (Entity)(object)((val5 is Entity) ? val5 : null);
					if (!(val6 is Dimension))
					{
						editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11378));
					}
					else
					{
						Dimension val7 = (Dimension)val6;
						result = val7.Measurement;
					}
					val3.Commit();
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			else
			{
				editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11466));
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11566) + ex2.Message);
			ProjectData.ClearProjectError();
		}
		return result;
	}

	public static decimal IjhyFnQ7FX()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		decimal result = 0m;
		Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
		Editor editor = mdiActiveDocument.Editor;
		PromptDoubleOptions val = new PromptDoubleOptions(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11582));
		((PromptNumericalOptions)val).AllowNegative = false;
		((PromptNumericalOptions)val).AllowZero = true;
		((PromptNumericalOptions)val).AllowNone = false;
		PromptDoubleResult val2 = editor.GetDouble(val);
		if ((int)((PromptResult)val2).Status == 5100)
		{
			return Convert.ToDecimal(val2.Value);
		}
		editor.WriteMessage(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11640));
		return result;
	}

	private static int iCLyvon75N(decimal P_0, decimal P_1)
	{
		if (decimal.Compare(P_1, 0m) != 0)
		{
			decimal d = Convert.ToDecimal(GeneratedType_0026.NoGyElWS6u(Conversions.ToString(decimal.Divide(P_0, P_1))));
			int num = Convert.ToInt32(Math.Ceiling(d));
			if (!ctk_common.clsSYS_TYPE.SYS_Config.isRoundUp)
			{
				num = Convert.ToInt32(Math.Round(d));
			}
			if (ctk_common.clsSYS_TYPE.SYS_Config.isAddOne)
			{
				num = checked(num + 1);
			}
			return num;
		}
		kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11734));
		return 0;
	}

	public static object LZXyDRVslT()
	{
		ctk_common.Helper_KCSConfig.File_Load_KCS_Config();
		object obj = generatedMethod_0216();
		List<object> list = new List<object>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (obj != null && !Operators.ConditionalCompareObjectEqual(NewLateBinding.LateGet(obj, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11770), new object[0], null, null, null), 0, TextCompare: false))
		{
			list = (List<object>)generatedMethod_0232(RuntimeHelpers.GetObjectValue(obj));
			if (list != null)
			{
				if (list.Count == 1)
				{
					clsCTK.SYS_TK_Type = 1;
					dictionary = (Dictionary<string, string>)generatedMethod_0217(list);
				}
				else if (list.Count != 2)
				{
					if (list.Count == 3)
					{
						dictionary = generatedMethod_0219(list);
					}
					else if (list.Count == 4)
					{
						dictionary = (Dictionary<string, string>)xceymn4IGE(list);
					}
					else if (list.Count == 5)
					{
						dictionary = (Dictionary<string, string>)generatedMethod_0220(list);
					}
				}
				else
				{
					dictionary = (Dictionary<string, string>)generatedMethod_0218(list);
				}
				if (qybyjAHud3)
				{
					qybyjAHud3 = false;
					string value = pB0y8GFu7j();
					if (!string.IsNullOrEmpty(value))
					{
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11904)] = value;
						string text = R0QyOuJZUA();
						if (!string.IsNullOrEmpty(text))
						{
							if (!char.IsDigit(text[0]))
							{
								List<decimal> list2 = UWIylTox0B(text);
								if (list2 == null || list2.Count < 2)
								{
									return dictionary;
								}
								decimal num = list2[1];
								decimal num2 = new decimal(ctk_common.clsSYS_TYPE.SYS_Config.Chk_Get ? Pn8yybHrjJ() : Convert.ToDouble(IjhyFnQ7FX()));
								dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11912)] = Conversions.ToString(iCLyvon75N(num2, num));
								dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11920)] = Conversions.ToString(list2[0]);
							}
							else
							{
								List<decimal> list3 = Vl6y4V5kdM(text);
								if (list3 != null && list3.Count >= 2)
								{
									dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11912)] = Conversions.ToString(list3[0]);
									dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11920)] = Conversions.ToString(list3[1]);
								}
								else
								{
									dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11912)] = "";
									dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11920)] = "";
								}
							}
							foreach (object item in IVFytHLXTX)
							{
								object objectValue = RuntimeHelpers.GetObjectValue(item);
								NewLateBinding.LateCall(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11928), new object[0], null, null, null, IgnoreReturn: true);
							}
							IVFytHLXTX.Clear();
							return dictionary;
						}
						return dictionary;
					}
					return dictionary;
				}
				kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11784));
				return dictionary;
			}
			return dictionary;
		}
		return dictionary;
	}

	private static bool sYdyZJfkyH(List<object> P_0, ref Dictionary<string, string> P_1)
	{
		switch (P_0.Count)
		{
		default:
			return false;
		case 1:
			clsCTK.SYS_TK_Type = 1;
			P_1 = (Dictionary<string, string>)generatedMethod_0217(P_0);
			break;
		case 2:
			P_1 = (Dictionary<string, string>)generatedMethod_0218(P_0);
			break;
		case 3:
			P_1 = (Dictionary<string, string>)dH4yKJMKeb(P_0);
			break;
		case 4:
			P_1 = (Dictionary<string, string>)hRNycBSIgI(P_0);
			break;
		case 5:
			P_1 = (Dictionary<string, string>)UbeyY5HFB9(P_0);
			break;
		case 6:
			P_1 = (Dictionary<string, string>)iNKyn5TY8b(P_0);
			break;
		}
		if (!qybyjAHud3)
		{
			if (P_1 != null && P_1.Count > 0)
			{
				return true;
			}
			return false;
		}
		return true;
	}

	private static List<Entity> generatedMethod_0216()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected Obj, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Invalid comparison between Unknown and I4
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		Utils.SetFocusToDwgView();
		Document mdiActiveDocument = Application.DocumentManager.MdiActiveDocument;
		Editor editor = mdiActiveDocument.Editor;
		Database database = mdiActiveDocument.Database;
		List<Entity> list = new List<Entity>();
		TypedValue[] array = new TypedValue[4]
		{
			new TypedValue(-4, (object)LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11944)),
			new TypedValue(0, (object)LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11954)),
			new TypedValue(0, (object)LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11966)),
			new TypedValue(-4, (object)LetBIuqOruLeKeHSpX0.MWUqsW1pSe(11990))
		};
		SelectionFilter val = new SelectionFilter(array);
		PromptSelectionOptions val2 = new PromptSelectionOptions();
		val2.MessageForAdding = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12000);
		PromptSelectionResult selection = editor.GetSelection(val2, val);
		if ((int)selection.Status == 5100)
		{
			Transaction val3 = database.TransactionManager.StartTransaction();
			try
			{
				ObjectId[] objectIds = selection.Value.GetObjectIds();
				foreach (ObjectId val4 in objectIds)
				{
					DBObject val5 = val3.GetObject(val4, (OpenMode)0);
					Entity val6 = (Entity)(object)((val5 is Entity) ? val5 : null);
					if (val6 == null)
					{
						continue;
					}
					if (!(val6 is Line))
					{
						if (!(val6 is Polyline))
						{
							continue;
						}
						Polyline val7 = (Polyline)val6;
						List<Line> list2 = fPtygao4BP(val7);
						foreach (Line item in list2)
						{
							if (item.Length >= Convert.ToDouble(ctk_common.clsSYS_TYPE.SYS_Config.L_Steel))
							{
								list.Add((Entity)(object)item);
							}
						}
					}
					else
					{
						Line val8 = (Line)val6;
						if (val8.Length >= Convert.ToDouble(ctk_common.clsSYS_TYPE.SYS_Config.L_Steel))
						{
							list.Add((Entity)(object)val8);
						}
					}
				}
				val3.Commit();
			}
			finally
			{
				((IDisposable)val3)?.Dispose();
			}
			return list;
		}
		return list;
	}

	private static object generatedMethod_0217(object P_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(cSTR_Line.Get_L());
		qybyjAHud3 = true;
		clsCTK.SYS_TK_Type = 1;
		return dictionary;
	}

	private static object generatedMethod_0218(object P_0)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line, cSTR_Line2);
		if (!VpRypIjIJg(cSTR_Line, cSTR_Line2))
		{
			if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line2.Get_L()) >= 0)
			{
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X1, cSTR_Line2.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X2, cSTR_Line2.Y2, cSTR_Point.X, cSTR_Point.Y)));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
				qybyjAHud3 = true;
				clsCTK.SYS_TK_Type = 58;
				return dictionary;
			}
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X1, cSTR_Line2.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X2, cSTR_Line2.Y2, cSTR_Point.X, cSTR_Point.Y)));
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 17;
			return dictionary;
		}
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X1, cSTR_Line2.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X2, cSTR_Line2.Y2, cSTR_Point.X, cSTR_Point.Y)));
		if (decimal.Compare(Conversions.ToDecimal(dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)]), Conversions.ToDecimal(dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)])) > 0)
		{
			Dictionary<string, string> dictionary2;
			object Value_ = (dictionary2 = dictionary)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)];
			Dictionary<string, string> dictionary3;
			object Value_2 = (dictionary3 = dictionary)[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)];
			ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
			dictionary3[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Value_2);
			dictionary2[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Value_);
		}
		qybyjAHud3 = true;
		clsCTK.SYS_TK_Type = 5;
		return dictionary;
	}

	private static object dH4yKJMKeb(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line item = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		List<kcs_common.clsSYS_TYPE.cSTR_Line> lines = new List<kcs_common.clsSYS_TYPE.cSTR_Line> { item, item2, item3 };
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = T3(lines);
		if (list != null && list.Count > 0)
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[1];
			_ = list[2];
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(cSTR_Line.Get_L());
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line2.Get_L());
			clsCTK.SYS_TK_Type = 3;
			qybyjAHud3 = true;
			return dictionary;
		}
		list = T8(lines);
		if (list == null || list.Count <= 0)
		{
			list = T20(lines);
			if (list == null || list.Count <= 0)
			{
				list = T38(lines);
				if (list != null && list.Count > 0)
				{
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
					kcs_common.clsSYS_TYPE.cSTR_Line line = list[1];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[2];
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line3, line);
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, line);
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line3.X1, cSTR_Line3.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line3.X2, cSTR_Line3.Y2, cSTR_Point.X, cSTR_Point.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point2.X, cSTR_Point2.Y)));
					qybyjAHud3 = true;
					clsCTK.SYS_TK_Type = 38;
					return dictionary;
				}
				list = T39(lines);
				if (list == null || list.Count <= 0)
				{
					list = T54(lines);
					if (list != null && list.Count > 0)
					{
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = list[0];
						kcs_common.clsSYS_TYPE.cSTR_Line line2 = list[1];
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = list[2];
						kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, line2);
						kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point4 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line6, line2);
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point3.X, cSTR_Point3.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point3.X, cSTR_Point3.Y)));
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point3.X, cSTR_Point3.Y, cSTR_Point4.X, cSTR_Point4.Y));
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X1, cSTR_Line6.Y1, cSTR_Point4.X, cSTR_Point4.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X2, cSTR_Line6.Y2, cSTR_Point4.X, cSTR_Point4.Y)));
						qybyjAHud3 = true;
						clsCTK.SYS_TK_Type = 54;
						return dictionary;
					}
					list = T52(lines);
					if (list != null && list.Count > 0)
					{
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line7 = list[0];
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line8 = list[1];
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line9 = list[2];
						kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point5 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line7, cSTR_Line8);
						kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point6 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line7, cSTR_Line9);
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(cSTR_Line7.Get_L());
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Math.Min(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line8.X1, cSTR_Line8.Y1, cSTR_Point5.X, cSTR_Point5.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line8.X2, cSTR_Line8.Y2, cSTR_Point5.X, cSTR_Point5.Y)), Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line9.X1, cSTR_Line9.Y1, cSTR_Point6.X, cSTR_Point6.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line9.X2, cSTR_Line9.Y2, cSTR_Point6.X, cSTR_Point6.Y))));
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line8.X1, cSTR_Line8.Y1, cSTR_Point5.X, cSTR_Point5.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line8.X2, cSTR_Line8.Y2, cSTR_Point5.X, cSTR_Point5.Y)), Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line9.X1, cSTR_Line9.Y1, cSTR_Point6.X, cSTR_Point6.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line9.X2, cSTR_Line9.Y2, cSTR_Point6.X, cSTR_Point6.Y))));
						qybyjAHud3 = true;
						clsCTK.SYS_TK_Type = 52;
						return dictionary;
					}
					list = T16(lines);
					if (list == null || list.Count <= 0)
					{
						list = T46(lines);
						if (list == null || list.Count <= 0)
						{
							list = T47(lines);
							if (list == null || list.Count <= 0)
							{
								list = T61(lines);
								if (list == null || list.Count <= 0)
								{
									list = T63(lines);
									if (list != null && list.Count > 0)
									{
										kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line10 = list[0];
										kcs_common.clsSYS_TYPE.cSTR_Line line3 = list[1];
										kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line11 = list[2];
										kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point7 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line10, line3);
										kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point8 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line11, line3);
										dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X1, cSTR_Line10.Y1, cSTR_Point7.X, cSTR_Point7.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X2, cSTR_Line10.Y2, cSTR_Point7.X, cSTR_Point7.Y)));
										dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point7.X, cSTR_Point7.Y, cSTR_Point8.X, cSTR_Point8.Y));
										dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line11.X1, cSTR_Line11.Y1, cSTR_Point8.X, cSTR_Point8.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line11.X2, cSTR_Line11.Y2, cSTR_Point8.X, cSTR_Point8.Y)));
										qybyjAHud3 = true;
										clsCTK.SYS_TK_Type = 63;
										return dictionary;
									}
									return dictionary;
								}
								kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line12 = list[0];
								kcs_common.clsSYS_TYPE.cSTR_Line line4 = list[1];
								kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line13 = list[2];
								kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point9 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line12, line4);
								kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point10 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line13, line4);
								dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line12.X1, cSTR_Line12.Y1, cSTR_Point9.X, cSTR_Point9.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line12.X2, cSTR_Line12.Y2, cSTR_Point9.X, cSTR_Point9.Y)));
								dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point9.X, cSTR_Point9.Y, cSTR_Point10.X, cSTR_Point10.Y));
								dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line13.X1, cSTR_Line13.Y1, cSTR_Point10.X, cSTR_Point10.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line13.X2, cSTR_Line13.Y2, cSTR_Point10.X, cSTR_Point10.Y)));
								qybyjAHud3 = true;
								clsCTK.SYS_TK_Type = 61;
								return dictionary;
							}
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line14 = list[0];
							kcs_common.clsSYS_TYPE.cSTR_Line line5 = list[1];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line15 = list[2];
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point11 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line14, line5);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point12 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line15, line5);
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line14.X1, cSTR_Line14.Y1, cSTR_Point11.X, cSTR_Point11.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line14.X2, cSTR_Line14.Y2, cSTR_Point11.X, cSTR_Point11.Y)));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point11.X, cSTR_Point11.Y, cSTR_Point12.X, cSTR_Point12.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line15.X1, cSTR_Line15.Y1, cSTR_Point12.X, cSTR_Point12.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line15.X2, cSTR_Line15.Y2, cSTR_Point12.X, cSTR_Point12.Y)));
							qybyjAHud3 = true;
							clsCTK.SYS_TK_Type = 47;
							return dictionary;
						}
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line16 = list[0];
						kcs_common.clsSYS_TYPE.cSTR_Line line6 = list[1];
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line17 = list[2];
						kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point13 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line16, line6);
						kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point14 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line17, line6);
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line16.X1, cSTR_Line16.Y1, cSTR_Point13.X, cSTR_Point13.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line16.X2, cSTR_Line16.Y2, cSTR_Point13.X, cSTR_Point13.Y)));
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point13.X, cSTR_Point13.Y, cSTR_Point14.X, cSTR_Point14.Y));
						dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line17.X1, cSTR_Line17.Y1, cSTR_Point14.X, cSTR_Point14.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line17.X2, cSTR_Line17.Y2, cSTR_Point14.X, cSTR_Point14.Y)));
						qybyjAHud3 = true;
						clsCTK.SYS_TK_Type = 46;
						return dictionary;
					}
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line18 = list[0];
					kcs_common.clsSYS_TYPE.cSTR_Line line7 = list[1];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line19 = list[2];
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point15 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line18, line7);
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point16 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line19, line7);
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line18.X1, cSTR_Line18.Y1, cSTR_Point15.X, cSTR_Point15.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line18.X2, cSTR_Line18.Y2, cSTR_Point15.X, cSTR_Point15.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point15.X, cSTR_Point15.Y, cSTR_Point16.X, cSTR_Point16.Y));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line19.X1, cSTR_Line19.Y1, cSTR_Point16.X, cSTR_Point16.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line19.X2, cSTR_Line19.Y2, cSTR_Point16.X, cSTR_Point16.Y)));
					qybyjAHud3 = true;
					clsCTK.SYS_TK_Type = 16;
					return dictionary;
				}
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line20 = list[0];
				kcs_common.clsSYS_TYPE.cSTR_Line line8 = list[1];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line21 = list[2];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point17 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line20, line8);
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point18 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line21, line8);
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line20.X1, cSTR_Line20.Y1, cSTR_Point17.X, cSTR_Point17.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line20.X2, cSTR_Line20.Y2, cSTR_Point17.X, cSTR_Point17.Y)));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point17.X, cSTR_Point17.Y, cSTR_Point18.X, cSTR_Point18.Y));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line21.X1, cSTR_Line21.Y1, cSTR_Point18.X, cSTR_Point18.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line21.X2, cSTR_Line21.Y2, cSTR_Point18.X, cSTR_Point18.Y)));
				qybyjAHud3 = true;
				clsCTK.SYS_TK_Type = 39;
				return dictionary;
			}
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line22 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line line9 = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line23 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point19 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line22, line9);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point20 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line23, line9);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line22.X1, cSTR_Line22.Y1, cSTR_Point19.X, cSTR_Point19.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line22.X2, cSTR_Line22.Y2, cSTR_Point19.X, cSTR_Point19.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point19.X, cSTR_Point19.Y, cSTR_Point20.X, cSTR_Point20.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line23.X1, cSTR_Line23.Y1, cSTR_Point20.X, cSTR_Point20.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line23.X2, cSTR_Line23.Y2, cSTR_Point20.X, cSTR_Point20.Y)));
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 20;
			return dictionary;
		}
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line24 = list[0];
		kcs_common.clsSYS_TYPE.cSTR_Line line10 = list[1];
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line25 = list[2];
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point21 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line24, line10);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point22 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line25, line10);
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line24.X1, cSTR_Line24.Y1, cSTR_Point21.X, cSTR_Point21.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line24.X2, cSTR_Line24.Y2, cSTR_Point21.X, cSTR_Point21.Y)));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point21.X, cSTR_Point21.Y, cSTR_Point22.X, cSTR_Point22.Y));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line25.X1, cSTR_Line25.Y1, cSTR_Point22.X, cSTR_Point22.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line25.X2, cSTR_Line25.Y2, cSTR_Point22.X, cSTR_Point22.Y)));
		qybyjAHud3 = true;
		clsCTK.SYS_TK_Type = 8;
		return dictionary;
	}

	private static Dictionary<string, string> generatedMethod_0219(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (cSTR_Line.Check_SongSong(cSTR_Line2) && cSTR_Line.Check_SongSong(cSTR_Line3))
		{
			if (decimal.Compare(cSTR_Line2.Get_L(), cSTR_Line3.Get_L()) == 0)
			{
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line2.Get_L());
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(cSTR_Line.Get_L());
				return (Dictionary<string, string>)generatedMethod_0222(3, dictionary);
			}
			if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line3.Get_L()) == 0)
			{
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line.Get_L());
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(cSTR_Line2.Get_L());
				return (Dictionary<string, string>)generatedMethod_0222(3, dictionary);
			}
			if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line2.Get_L()) == 0)
			{
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line.Get_L());
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(cSTR_Line3.Get_L());
				return (Dictionary<string, string>)generatedMethod_0222(3, dictionary);
			}
		}
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = default;
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = default;
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = default;
		if (cSTR_Line.Check_SongSong(cSTR_Line2) && VpRypIjIJg(cSTR_Line3, cSTR_Line) && VpRypIjIJg(cSTR_Line3, cSTR_Line2))
		{
			cSTR_Line4 = cSTR_Line;
			cSTR_Line5 = cSTR_Line2;
			cSTR_Line6 = cSTR_Line3;
		}
		else if (cSTR_Line.Check_SongSong(cSTR_Line3) && VpRypIjIJg(cSTR_Line2, cSTR_Line) && VpRypIjIJg(cSTR_Line2, cSTR_Line3))
		{
			cSTR_Line4 = cSTR_Line;
			cSTR_Line5 = cSTR_Line3;
			cSTR_Line6 = cSTR_Line2;
		}
		else if (cSTR_Line2.Check_SongSong(cSTR_Line3) && VpRypIjIJg(cSTR_Line, cSTR_Line2) && VpRypIjIJg(cSTR_Line, cSTR_Line3))
		{
			cSTR_Line4 = cSTR_Line2;
			cSTR_Line5 = cSTR_Line3;
			cSTR_Line6 = cSTR_Line;
		}
		if (cSTR_Line4 != null && cSTR_Line6 != null && cSTR_Line5 != null)
		{
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point;
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2;
			if (!KFxyQKRHGh(cSTR_Line4, cSTR_Line6, cSTR_Line5))
			{
				cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, cSTR_Line6);
				cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, cSTR_Line6);
				if (cSTR_Point == null || cSTR_Point2 == null)
				{
					return dictionary;
				}
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point.X, cSTR_Point.Y)), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point2.X, cSTR_Point2.Y)), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				return (Dictionary<string, string>)generatedMethod_0222(39, dictionary);
			}
			decimal d = decimal.Divide(Math.Max(cSTR_Line4.Get_L(), cSTR_Line5.Get_L()), Math.Min(cSTR_Line4.Get_L(), cSTR_Line5.Get_L()));
			if (decimal.Compare(d, 2m) > 0)
			{
				if (decimal.Compare(cSTR_Line4.Get_L(), cSTR_Line5.Get_L()) > 0)
				{
					object Value_ = cSTR_Line4;
					object Value_2 = cSTR_Line5;
					ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
					cSTR_Line5 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
					cSTR_Line4 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
				}
				cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line6, cSTR_Line4);
				cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line6, cSTR_Line5);
				if (cSTR_Point == null || cSTR_Point2 == null)
				{
					return dictionary;
				}
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(cSTR_Line4.Get_L(), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Min(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X1, cSTR_Line6.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X2, cSTR_Line6.Y2, cSTR_Point.X, cSTR_Point.Y)), Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point2.X, cSTR_Point2.Y))), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X1, cSTR_Line6.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X2, cSTR_Line6.Y2, cSTR_Point.X, cSTR_Point.Y)), Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point2.X, cSTR_Point2.Y))), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				return (Dictionary<string, string>)generatedMethod_0222(52, dictionary);
			}
			cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, cSTR_Line6);
			cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, cSTR_Line6);
			if (cSTR_Point != null && cSTR_Point2 != null)
			{
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point.X, cSTR_Point.Y)), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point2.X, cSTR_Point2.Y)), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
				return (Dictionary<string, string>)generatedMethod_0222(8, dictionary);
			}
			return dictionary;
		}
		if (!cSTR_Line.Check_SongSong(cSTR_Line2))
		{
			if (cSTR_Line.Check_SongSong(cSTR_Line3))
			{
				if (generatedMethod_0221(cSTR_Line, cSTR_Line2))
				{
					object Value_ = cSTR_Line;
					object Value_2 = cSTR_Line3;
					ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
					cSTR_Line3 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
					cSTR_Line = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
				}
				cSTR_Line4 = cSTR_Line;
				cSTR_Line6 = cSTR_Line2;
				cSTR_Line5 = cSTR_Line3;
			}
			else if (cSTR_Line2.Check_SongSong(cSTR_Line3))
			{
				if (generatedMethod_0221(cSTR_Line2, cSTR_Line))
				{
					object Value_2 = cSTR_Line2;
					object Value_ = cSTR_Line3;
					ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
					cSTR_Line3 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
					cSTR_Line2 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
				}
				cSTR_Line4 = cSTR_Line2;
				cSTR_Line6 = cSTR_Line;
				cSTR_Line5 = cSTR_Line3;
			}
		}
		else
		{
			if (generatedMethod_0221(cSTR_Line, cSTR_Line3))
			{
				object Value_2 = cSTR_Line;
				object Value_ = cSTR_Line2;
				ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
				cSTR_Line2 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
				cSTR_Line = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
			}
			cSTR_Line4 = cSTR_Line;
			cSTR_Line6 = cSTR_Line3;
			cSTR_Line5 = cSTR_Line2;
		}
		if (cSTR_Line4 != null && cSTR_Line6 != null && cSTR_Line5 != null)
		{
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, cSTR_Line6);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line6, cSTR_Line5);
			if (cSTR_Point != null && cSTR_Point2 != null)
			{
				clsCTK.SYS_TK_Type = 20;
				qybyjAHud3 = true;
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point.X, cSTR_Point.Y)));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point2.X, cSTR_Point2.Y)));
				return dictionary;
			}
			return dictionary;
		}
		if (!VpRypIjIJg(cSTR_Line, cSTR_Line2))
		{
			if (VpRypIjIJg(cSTR_Line2, cSTR_Line3))
			{
				if (decimal.Compare(cSTR_Line2.Get_L(), cSTR_Line3.Get_L()) >= 0)
				{
					object Value_2 = cSTR_Line2;
					object Value_ = cSTR_Line3;
					ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_2, ref Value_);
					cSTR_Line3 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
					cSTR_Line2 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
				}
				cSTR_Line4 = cSTR_Line2;
				cSTR_Line6 = cSTR_Line3;
				cSTR_Line5 = cSTR_Line;
			}
			else if (VpRypIjIJg(cSTR_Line, cSTR_Line3))
			{
				if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line3.Get_L()) >= 0)
				{
					object Value_ = cSTR_Line;
					object Value_2 = cSTR_Line3;
					ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
					cSTR_Line3 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
					cSTR_Line = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
				}
				cSTR_Line4 = cSTR_Line;
				cSTR_Line6 = cSTR_Line3;
				cSTR_Line5 = cSTR_Line2;
			}
		}
		else
		{
			if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line2.Get_L()) >= 0)
			{
				object Value_ = cSTR_Line;
				object Value_2 = cSTR_Line2;
				ctk_common.Helper_Func.Trao_Doi_Gia_Tri(ref Value_, ref Value_2);
				cSTR_Line2 = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_2;
				cSTR_Line = (kcs_common.clsSYS_TYPE.cSTR_Line)Value_;
			}
			cSTR_Line4 = cSTR_Line;
			cSTR_Line6 = cSTR_Line2;
			cSTR_Line5 = cSTR_Line3;
		}
		if (cSTR_Line4 != null && cSTR_Line6 != null && cSTR_Line5 != null)
		{
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, cSTR_Line6);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, cSTR_Line6);
			if (cSTR_Point == null || cSTR_Point2 == null)
			{
				return dictionary;
			}
			clsCTK.SYS_TK_Type = ((!KFxyQKRHGh(cSTR_Line4, cSTR_Line6, cSTR_Line5)) ? 46 : 16);
			qybyjAHud3 = true;
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point.X, cSTR_Point.Y)), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(GeneratedType_0033.w7FZcvGjgk(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point2.X, cSTR_Point2.Y)), ctk_common.Helper_Math.SYS_MATH_LAM_TRON_SO));
			return dictionary;
		}
		return dictionary;
	}

	private static object xceymn4IGE(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		Tuple<kcs_common.clsSYS_TYPE.cSTR_Line, kcs_common.clsSYS_TYPE.cSTR_Line> tuple = null;
		Tuple<kcs_common.clsSYS_TYPE.cSTR_Line, kcs_common.clsSYS_TYPE.cSTR_Line> tuple2 = null;
		if (cSTR_Line.Check_SongSong(cSTR_Line2))
		{
			if (cSTR_Line3.Check_SongSong(cSTR_Line4))
			{
				tuple = Tuple.Create(cSTR_Line, cSTR_Line2);
				tuple2 = Tuple.Create(cSTR_Line3, cSTR_Line4);
			}
		}
		else if (cSTR_Line.Check_SongSong(cSTR_Line3))
		{
			if (cSTR_Line2.Check_SongSong(cSTR_Line4))
			{
				tuple = Tuple.Create(cSTR_Line, cSTR_Line3);
				tuple2 = Tuple.Create(cSTR_Line2, cSTR_Line4);
			}
		}
		else if (!cSTR_Line.Check_SongSong(cSTR_Line4))
		{
			if (!cSTR_Line2.Check_SongSong(cSTR_Line3) || cSTR_Line.Check_SongSong(cSTR_Line4))
			{
				if (!cSTR_Line2.Check_SongSong(cSTR_Line4))
				{
					if (cSTR_Line3.Check_SongSong(cSTR_Line4) && cSTR_Line.Check_SongSong(cSTR_Line2))
					{
						tuple = Tuple.Create(cSTR_Line3, cSTR_Line4);
						tuple2 = Tuple.Create(cSTR_Line, cSTR_Line2);
					}
				}
				else if (cSTR_Line.Check_SongSong(cSTR_Line3))
				{
					tuple = Tuple.Create(cSTR_Line2, cSTR_Line4);
					tuple2 = Tuple.Create(cSTR_Line, cSTR_Line3);
				}
			}
			else if (cSTR_Line.Check_SongSong(cSTR_Line4))
			{
				tuple = Tuple.Create(cSTR_Line2, cSTR_Line3);
				tuple2 = Tuple.Create(cSTR_Line, cSTR_Line4);
			}
		}
		else if (cSTR_Line2.Check_SongSong(cSTR_Line3))
		{
			tuple = Tuple.Create(cSTR_Line, cSTR_Line4);
			tuple2 = Tuple.Create(cSTR_Line2, cSTR_Line3);
		}
		kcs_common.clsSYS_TYPE.cSTR_Line item = tuple.Item1;
		kcs_common.clsSYS_TYPE.cSTR_Line item2 = tuple.Item2;
		kcs_common.clsSYS_TYPE.cSTR_Line item3 = tuple2.Item1;
		kcs_common.clsSYS_TYPE.cSTR_Line item4 = tuple2.Item2;
		if (decimal.Compare(item.Get_L(), item2.Get_L()) != 0 || decimal.Compare(item3.Get_L(), item4.Get_L()) != 0)
		{
			return dictionary;
		}
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(item, item3);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(item, item4);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(item2, item3);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point4 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(item2, item4);
		double val = Convert.ToDouble(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point, cSTR_Point2));
		double val2 = Convert.ToDouble(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point2, cSTR_Point4));
		Convert.ToDouble(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point4, cSTR_Point3));
		Convert.ToDouble(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point3, cSTR_Point));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Min(val, val2));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Math.Max(val, val2));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12154);
		clsCTK.SYS_TK_Type = 13;
		qybyjAHud3 = true;
		return dictionary;
	}

	private static object hRNycBSIgI(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line item = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item4 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		List<kcs_common.clsSYS_TYPE.cSTR_Line> lines = new List<kcs_common.clsSYS_TYPE.cSTR_Line> { item, item2, item3, item4 };
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = T7(lines);
		if (list == null || list.Count <= 0)
		{
			list = T28(lines);
			if (list == null || list.Count <= 0)
			{
				list = T23(lines);
				if (list == null || list.Count <= 0)
				{
					list = T24(lines);
					if (list == null || list.Count <= 0)
					{
						list = T36(lines);
						if (list != null && list.Count > 0)
						{
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = list[0];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[1];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[2];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[3];
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line, cSTR_Line2);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line2, cSTR_Line3);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line3, cSTR_Line4);
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point2.X, cSTR_Point2.Y, cSTR_Point3.X, cSTR_Point3.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point3.X, cSTR_Point3.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point3.X, cSTR_Point3.Y)));
							qybyjAHud3 = true;
							clsCTK.SYS_TK_Type = 36;
							return dictionary;
						}
						list = T49(lines);
						if (list != null && list.Count > 0)
						{
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = list[0];
							kcs_common.clsSYS_TYPE.cSTR_Line line = list[1];
							kcs_common.clsSYS_TYPE.cSTR_Line line2 = list[2];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = list[3];
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point4 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, line);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point5 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(line2, line);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point6 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(line2, cSTR_Line6);
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point4.X, cSTR_Point4.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point4.X, cSTR_Point4.Y)));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point4.X, cSTR_Point4.Y, cSTR_Point5.X, cSTR_Point5.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point6.X, cSTR_Point6.Y, cSTR_Point5.X, cSTR_Point5.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X1, cSTR_Line6.Y1, cSTR_Point6.X, cSTR_Point6.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X2, cSTR_Line6.Y2, cSTR_Point6.X, cSTR_Point6.Y)));
							qybyjAHud3 = true;
							clsCTK.SYS_TK_Type = 49;
							return dictionary;
						}
						list = T64(lines);
						if (list != null && list.Count > 0)
						{
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line7 = list[0];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line8 = list[1];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line9 = list[2];
							kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line10 = list[3];
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point7 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line7, cSTR_Line8);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point8 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line8, cSTR_Line9);
							kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point9 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line9, cSTR_Line10);
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line7.X1, cSTR_Line7.Y1, cSTR_Point7.X, cSTR_Point7.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line7.X2, cSTR_Line7.Y2, cSTR_Point7.X, cSTR_Point7.Y)));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point7.X, cSTR_Point7.Y, cSTR_Point8.X, cSTR_Point8.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point8.X, cSTR_Point8.Y, cSTR_Point9.X, cSTR_Point9.Y));
							dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X1, cSTR_Line10.Y1, cSTR_Point9.X, cSTR_Point9.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X2, cSTR_Line10.Y2, cSTR_Point9.X, cSTR_Point9.Y)));
							qybyjAHud3 = true;
							clsCTK.SYS_TK_Type = 64;
							return dictionary;
						}
						return dictionary;
					}
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line11 = list[0];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line12 = list[1];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line13 = list[2];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line14 = list[3];
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point10 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line11, cSTR_Line12);
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point11 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line12, cSTR_Line13);
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point12 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line13, cSTR_Line14);
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line11.X1, cSTR_Line11.Y1, cSTR_Point10.X, cSTR_Point10.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line11.X2, cSTR_Line11.Y2, cSTR_Point10.X, cSTR_Point10.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point10.X, cSTR_Point10.Y, cSTR_Point11.X, cSTR_Point11.Y));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point11.X, cSTR_Point11.Y, cSTR_Point12.X, cSTR_Point12.Y));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line14.X1, cSTR_Line14.Y1, cSTR_Point12.X, cSTR_Point12.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line14.X2, cSTR_Line14.Y2, cSTR_Point12.X, cSTR_Point12.Y)));
					qybyjAHud3 = true;
					clsCTK.SYS_TK_Type = 24;
					return dictionary;
				}
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line15 = list[0];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line16 = list[1];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line17 = list[2];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line18 = list[3];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point13 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line15, cSTR_Line16);
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point14 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line16, cSTR_Line17);
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point15 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line17, cSTR_Line18);
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line15.X1, cSTR_Line15.Y1, cSTR_Point13.X, cSTR_Point13.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line15.X2, cSTR_Line15.Y2, cSTR_Point13.X, cSTR_Point13.Y)));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point13.X, cSTR_Point13.Y, cSTR_Point14.X, cSTR_Point14.Y));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point14.X, cSTR_Point14.Y, cSTR_Point15.X, cSTR_Point15.Y));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line18.X1, cSTR_Line18.Y1, cSTR_Point15.X, cSTR_Point15.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line18.X2, cSTR_Line18.Y2, cSTR_Point15.X, cSTR_Point15.Y)));
				qybyjAHud3 = true;
				clsCTK.SYS_TK_Type = 23;
				return dictionary;
			}
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line19 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line20 = list[2];
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(cSTR_Line19.Get_L());
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line20.Get_L());
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 28;
			return dictionary;
		}
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line21 = list[0];
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line22 = list[1];
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line23 = list[2];
		_ = list[3];
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point16 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line21, cSTR_Line22);
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line21.X1, cSTR_Line21.Y1, cSTR_Point16.X, cSTR_Point16.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line21.X2, cSTR_Line21.Y2, cSTR_Point16.X, cSTR_Point16.Y)));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line22.X1, cSTR_Line22.Y1, cSTR_Point16.X, cSTR_Point16.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line22.X2, cSTR_Line22.Y2, cSTR_Point16.X, cSTR_Point16.Y)));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line23.Get_L());
		qybyjAHud3 = true;
		clsCTK.SYS_TK_Type = 7;
		return dictionary;
	}

	private static object generatedMethod_0220(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line item = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item4 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item5 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line> { item, item2, item3, item4, item5 };
		Tuple<kcs_common.clsSYS_TYPE.cSTR_Line, kcs_common.clsSYS_TYPE.cSTR_Line, kcs_common.clsSYS_TYPE.cSTR_Line> tuple = null;
		checked
		{
			int num = list.Count - 3;
			for (int i = 0; i <= num; i++)
			{
				int num2 = i + 1;
				int num3 = list.Count - 2;
				for (int j = num2; j <= num3; j++)
				{
					int num4 = j + 1;
					int num5 = list.Count - 1;
					for (int k = num4; k <= num5; k++)
					{
						if (list[i].Check_SongSong(list[j]) && list[i].Check_SongSong(list[k]))
						{
							tuple = Tuple.Create(list[i], list[j], list[k]);
							break;
						}
					}
					if (tuple != null)
					{
						break;
					}
				}
				if (tuple != null)
				{
					break;
				}
			}
			kcs_common.clsSYS_TYPE.cSTR_Line item6 = tuple.Item1;
			kcs_common.clsSYS_TYPE.cSTR_Line item7 = tuple.Item2;
			kcs_common.clsSYS_TYPE.cSTR_Line item8 = tuple.Item3;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			list.Remove(item6);
			list.Remove(item7);
			list.Remove(item8);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = list[1];
			if (KFxyQKRHGh(item6, item7, item8))
			{
				if (decimal.Compare(item6.Get_L(), item8.Get_L()) == 0)
				{
					cSTR_Line = item6;
					cSTR_Line3 = item7;
				}
			}
			else if (KFxyQKRHGh(item7, item8, item6))
			{
				if (decimal.Compare(item7.Get_L(), item6.Get_L()) == 0)
				{
					cSTR_Line = item7;
					cSTR_Line3 = item8;
				}
			}
			else if (KFxyQKRHGh(item8, item6, item7) && decimal.Compare(item8.Get_L(), item7.Get_L()) == 0)
			{
				cSTR_Line = item8;
				cSTR_Line3 = item6;
			}
			if (decimal.Compare(cSTR_Line4.Get_L(), cSTR_Line5.Get_L()) == 0)
			{
				cSTR_Line2 = cSTR_Line4;
			}
			if (!((cSTR_Line == null) | (cSTR_Line2 == null) | (cSTR_Line3 == null)))
			{
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line, cSTR_Line2);
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line2, cSTR_Line3);
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line3.X1, cSTR_Line3.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line3.X2, cSTR_Line3.Y2, cSTR_Point2.X, cSTR_Point2.Y)));
				qybyjAHud3 = true;
				clsCTK.SYS_TK_Type = 27;
				return dictionary;
			}
			return dictionary;
		}
	}

	private static object UbeyY5HFB9(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line item = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item4 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item5 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		List<kcs_common.clsSYS_TYPE.cSTR_Line> lines = new List<kcs_common.clsSYS_TYPE.cSTR_Line> { item, item2, item3, item4, item5 };
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = T11(lines);
		if (list != null && list.Count > 0)
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line line = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[3];
			_ = list[4];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line, line);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line2, line);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X1, cSTR_Line2.Y1, cSTR_Point2.X, cSTR_Point2.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line2.X2, cSTR_Line2.Y2, cSTR_Point2.X, cSTR_Point2.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line3.Get_L());
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 11;
			return dictionary;
		}
		list = T22(lines);
		if (list != null && list.Count > 0)
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line line2 = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = list[3];
			_ = list[4];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, line2);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point4 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, line2);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X1, cSTR_Line4.Y1, cSTR_Point3.X, cSTR_Point3.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line4.X2, cSTR_Line4.Y2, cSTR_Point3.X, cSTR_Point3.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point3.X, cSTR_Point3.Y, cSTR_Point4.X, cSTR_Point4.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X1, cSTR_Line5.Y1, cSTR_Point4.X, cSTR_Point4.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line5.X2, cSTR_Line5.Y2, cSTR_Point4.X, cSTR_Point4.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line6.Get_L());
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 22;
			return dictionary;
		}
		list = T26(lines);
		if (list == null || list.Count <= 0)
		{
			list = T27(lines);
			if (list == null || list.Count <= 0)
			{
				list = T30(lines);
				if (list != null && list.Count > 0)
				{
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line7 = list[0];
					kcs_common.clsSYS_TYPE.cSTR_Line line3 = list[1];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line8 = list[2];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line9 = list[3];
					_ = list[4];
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point5 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line7, line3);
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point6 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line8, line3);
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line7.X1, cSTR_Line7.Y1, cSTR_Point5.X, cSTR_Point5.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line7.X2, cSTR_Line7.Y2, cSTR_Point5.X, cSTR_Point5.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point5.X, cSTR_Point5.Y, cSTR_Point6.X, cSTR_Point6.Y));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line8.X1, cSTR_Line8.Y1, cSTR_Point6.X, cSTR_Point6.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line8.X2, cSTR_Line8.Y2, cSTR_Point6.X, cSTR_Point6.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line9.Get_L());
					qybyjAHud3 = true;
					clsCTK.SYS_TK_Type = 30;
					return dictionary;
				}
				list = T37(lines);
				if (list == null || list.Count <= 0)
				{
					list = T57(lines);
					if (list == null || list.Count <= 0)
					{
						return dictionary;
					}
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line10 = list[0];
					kcs_common.clsSYS_TYPE.cSTR_Line line4 = list[1];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line11 = list[2];
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line12 = list[3];
					_ = list[4];
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point7 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line10, line4);
					kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point8 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line11, line4);
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X1, cSTR_Line10.Y1, cSTR_Point7.X, cSTR_Point7.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X2, cSTR_Line10.Y2, cSTR_Point7.X, cSTR_Point7.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point7.X, cSTR_Point7.Y, cSTR_Point8.X, cSTR_Point8.Y));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line11.X1, cSTR_Line11.Y1, cSTR_Point8.X, cSTR_Point8.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line11.X2, cSTR_Line11.Y2, cSTR_Point8.X, cSTR_Point8.Y)));
					dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line12.Get_L());
					qybyjAHud3 = true;
					clsCTK.SYS_TK_Type = 57;
					return dictionary;
				}
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line13 = list[0];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line14 = list[1];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line15 = list[2];
				kcs_common.clsSYS_TYPE.cSTR_Line line5 = list[3];
				_ = list[4];
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point9 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line13, cSTR_Line14);
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point10 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line14, cSTR_Line15);
				kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point11 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line15, line5);
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line13.X1, cSTR_Line13.Y1, cSTR_Point9.X, cSTR_Point9.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line13.X2, cSTR_Line13.Y2, cSTR_Point9.X, cSTR_Point9.Y)));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point9.X, cSTR_Point9.Y, cSTR_Point10.X, cSTR_Point10.Y));
				dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point10.X, cSTR_Point10.Y, cSTR_Point11.X, cSTR_Point11.Y));
				qybyjAHud3 = true;
				clsCTK.SYS_TK_Type = 37;
				return dictionary;
			}
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line16 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line line6 = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line17 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line18 = list[3];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line19 = list[4];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point12 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line16, cSTR_Line18);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point13 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line18, cSTR_Line17);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point14 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line17, cSTR_Line19);
			ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line19, line6);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line16.X1, cSTR_Line16.Y1, cSTR_Point12.X, cSTR_Point12.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line16.X2, cSTR_Line16.Y2, cSTR_Point12.X, cSTR_Point12.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point12.X, cSTR_Point12.Y, cSTR_Point13.X, cSTR_Point13.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point13.X, cSTR_Point13.Y, cSTR_Point14.X, cSTR_Point14.Y));
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 27;
			return dictionary;
		}
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line20 = list[0];
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line21 = list[1];
		kcs_common.clsSYS_TYPE.cSTR_Line line7 = list[2];
		kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line22 = list[3];
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point15 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line20, cSTR_Line21);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point16 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line21, line7);
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line20.X1, cSTR_Line20.Y1, cSTR_Point15.X, cSTR_Point15.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line20.X2, cSTR_Line20.Y2, cSTR_Point15.X, cSTR_Point15.Y)));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point15.X, cSTR_Point15.Y, cSTR_Point16.X, cSTR_Point16.Y));
		dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line22.Get_L());
		qybyjAHud3 = true;
		clsCTK.SYS_TK_Type = 26;
		return dictionary;
	}

	private static object iNKyn5TY8b(object P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line item = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 0 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item2 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 1 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item3 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 2 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item4 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 3 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item5 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 4 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		kcs_common.clsSYS_TYPE.cSTR_Line item6 = new kcs_common.clsSYS_TYPE.cSTR_Line(Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 5 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12070), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 5 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[1] { 1 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 5 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 0 }, null, null, null)), Conversions.ToDecimal(NewLateBinding.LateGet(NewLateBinding.LateIndexGet(P_0, new object[1] { 5 }, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[1] { 1 }, null, null, null)));
		List<kcs_common.clsSYS_TYPE.cSTR_Line> lines = new List<kcs_common.clsSYS_TYPE.cSTR_Line> { item, item2, item3, item4, item5, item6 };
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = T21(lines);
		if (list != null && list.Count > 0)
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[3];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = list[4];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = list[5];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line, cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line2, cSTR_Line3);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point3 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line3, cSTR_Line4);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point4 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line4, cSTR_Line5);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point5 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line5, cSTR_Line6);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X1, cSTR_Line.Y1, cSTR_Point.X, cSTR_Point.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line.X2, cSTR_Line.Y2, cSTR_Point.X, cSTR_Point.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point.X, cSTR_Point.Y, cSTR_Point2.X, cSTR_Point2.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point2.X, cSTR_Point2.Y, cSTR_Point3.X, cSTR_Point3.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point3.X, cSTR_Point3.Y, cSTR_Point4.X, cSTR_Point4.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12174)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X1, cSTR_Line6.Y1, cSTR_Point5.X, cSTR_Point5.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line6.X2, cSTR_Line6.Y2, cSTR_Point5.X, cSTR_Point5.Y)));
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 21;
			return dictionary;
		}
		list = T25(lines);
		if (list != null && list.Count > 0)
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line7 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line8 = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line9 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line10 = list[3];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line11 = list[4];
			_ = list[5];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point6 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line7, cSTR_Line8);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point7 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line8, cSTR_Line9);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point8 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line9, cSTR_Line10);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line7.X1, cSTR_Line7.Y1, cSTR_Point6.X, cSTR_Point6.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line7.X2, cSTR_Line7.Y2, cSTR_Point6.X, cSTR_Point6.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point6.X, cSTR_Point6.Y, cSTR_Point7.X, cSTR_Point7.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point7.X, cSTR_Point7.Y, cSTR_Point8.X, cSTR_Point8.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X1, cSTR_Line10.Y1, cSTR_Point8.X, cSTR_Point8.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line10.X2, cSTR_Line10.Y2, cSTR_Point8.X, cSTR_Point8.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line11.Get_L());
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 25;
			return dictionary;
		}
		list = T31(lines);
		if (list != null && list.Count > 0)
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line12 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line13 = list[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line14 = list[2];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line15 = list[3];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line16 = list[4];
			_ = list[5];
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point9 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line12, cSTR_Line13);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point10 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line13, cSTR_Line14);
			kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point11 = ctk_common.Helper_Math.Return_Giao_Diem_Hai_Doan_Thang(cSTR_Line14, cSTR_Line15);
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4360)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line12.X1, cSTR_Line12.Y1, cSTR_Point9.X, cSTR_Point9.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line12.X2, cSTR_Line12.Y2, cSTR_Point9.X, cSTR_Point9.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12114)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point9.X, cSTR_Point9.Y, cSTR_Point10.X, cSTR_Point10.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12146)] = Conversions.ToString(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Point10.X, cSTR_Point10.Y, cSTR_Point11.X, cSTR_Point11.Y));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12166)] = Conversions.ToString(Math.Max(ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line15.X1, cSTR_Line15.Y1, cSTR_Point11.X, cSTR_Point11.Y), ctk_common.Helper_Math.Return_Khoang_Cach(cSTR_Line15.X2, cSTR_Line15.Y2, cSTR_Point11.X, cSTR_Point11.Y)));
			dictionary[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4184)] = Conversions.ToString(cSTR_Line16.Get_L());
			qybyjAHud3 = true;
			clsCTK.SYS_TK_Type = 31;
			return dictionary;
		}
		return dictionary;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T3(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			if (!list[0].Check_SongSong_Trung(list[1]))
			{
				if (!list[0].Check_SongSong_Trung(list[2]))
				{
					if (list[1].Check_SongSong_Trung(list[2]))
					{
						cSTR_Line2 = list[1];
						cSTR_Line3 = list[2];
						list.Remove(cSTR_Line2);
						list.Remove(cSTR_Line3);
					}
				}
				else
				{
					cSTR_Line2 = list[0];
					cSTR_Line3 = list[2];
					list.Remove(cSTR_Line2);
					list.Remove(cSTR_Line3);
				}
			}
			else
			{
				cSTR_Line2 = list[0];
				cSTR_Line3 = list[1];
				list.Remove(cSTR_Line2);
				list.Remove(cSTR_Line3);
			}
			cSTR_Line = list[0];
			if (!((cSTR_Line2 == null) | (cSTR_Line3 == null)))
			{
				if (decimal.Compare(cSTR_Line2.Get_L(), cSTR_Line3.Get_L()) == 0)
				{
					if ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null))
					{
						list2.Add(cSTR_Line);
						list2.Add(cSTR_Line2);
						list2.Add(cSTR_Line3);
					}
				}
				else
				{
					kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12182));
				}
				return list2;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12262));
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T5(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = lines[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = lines[1];
			if (VpRypIjIJg(cSTR_Line, cSTR_Line2))
			{
				if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line2.Get_L()) < 0)
				{
					list.Add(cSTR_Line);
					list.Add(cSTR_Line2);
				}
				else
				{
					list.Add(cSTR_Line2);
					list.Add(cSTR_Line);
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12262));
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T7(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Expected Obj, but got Unknown
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
		try
		{
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			if (cSTR_Line != null)
			{
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
				{
					if (cSTR_Line.Check_SongSong(item))
					{
						cSTR_Line3 = item;
						list.Remove(cSTR_Line3);
						break;
					}
				}
				if (cSTR_Line3 != null)
				{
					foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
					{
						if (decimal.Compare(cSTR_Line3.Get_L(), item2.Get_L()) == 0)
						{
							cSTR_Line4 = item2;
							list.Remove(cSTR_Line3);
							break;
						}
					}
					if (generatedMethod_0223(list[0]) == 1)
					{
						cSTR_Line2 = list[0];
					}
					if ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null))
					{
						list2.Add(cSTR_Line);
						list2.Add(cSTR_Line2);
						list2.Add(cSTR_Line3);
						list2.Add(cSTR_Line4);
					}
					return list2;
				}
				return null;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12262));
			ProjectData.ClearProjectError();
		}
		return list2;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T8(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected Obj, but got Unknown
		List<kcs_common.clsSYS_TYPE.cSTR_Line> result;
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			if (cSTR_Line != null && cSTR_Line3 != null && cSTR_Line2 != null)
			{
				bool flag = decimal.Compare(cSTR_Line3.Y1, cSTR_Line3.Y2) == 0;
				bool flag2 = decimal.Compare(cSTR_Line3.X1, cSTR_Line3.X2) == 0;
				if (!flag)
				{
					if (flag2)
					{
						decimal x = cSTR_Line.Get_MaxPoint().X;
						decimal x2 = cSTR_Line3.Get_MaxPoint().X;
						decimal x3 = cSTR_Line2.Get_MaxPoint().X;
						if ((decimal.Compare(x, x2) >= 0 && decimal.Compare(x3, x2) >= 0) || (decimal.Compare(x, x2) <= 0 && decimal.Compare(x3, x2) <= 0))
						{
							list2.AddRange(new kcs_common.clsSYS_TYPE.cSTR_Line[3] { cSTR_Line, cSTR_Line3, cSTR_Line2 });
						}
					}
				}
				else
				{
					decimal y = cSTR_Line.Get_MaxPoint().Y;
					decimal y2 = cSTR_Line3.Get_MaxPoint().Y;
					decimal y3 = cSTR_Line2.Get_MaxPoint().Y;
					if ((decimal.Compare(y, y2) >= 0 && decimal.Compare(y3, y2) >= 0) || (decimal.Compare(y, y2) <= 0 && decimal.Compare(y3, y2) <= 0))
					{
						list2.AddRange(new kcs_common.clsSYS_TYPE.cSTR_Line[3] { cSTR_Line, cSTR_Line3, cSTR_Line2 });
					}
				}
			}
			result = list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T11(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected Obj, but got Unknown
		List<kcs_common.clsSYS_TYPE.cSTR_Line> result;
		try
		{
			if (lines == null || lines.Count < 5)
			{
				result = null;
			}
			else
			{
				List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
				List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
				if (cSTR_Line != null)
				{
					list.Remove(cSTR_Line);
					kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
					if (cSTR_Line2 != null)
					{
						list.Remove(cSTR_Line2);
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
						foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
						{
							if (cSTR_Line.Check_SongSong(item))
							{
								if (cSTR_Line3 == null)
								{
									cSTR_Line3 = item;
								}
								else
								{
									cSTR_Line4 = item;
								}
								list.Remove(item);
							}
						}
						kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = ((list.Count > 0) ? list[0] : null);
						if (cSTR_Line3 != null && cSTR_Line4 != null && cSTR_Line5 != null)
						{
							if (decimal.Compare(cSTR_Line3.Get_L(), cSTR_Line4.Get_L()) != 0)
							{
								result = null;
							}
							else
							{
								list2.AddRange(new kcs_common.clsSYS_TYPE.cSTR_Line[5] { cSTR_Line, cSTR_Line5, cSTR_Line2, cSTR_Line3, cSTR_Line4 });
								result = list2;
							}
						}
						else
						{
							result = null;
						}
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = null;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T16(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[1];
			if (decimal.Compare(Math.Min(cSTR_Line2.X1, cSTR_Line2.X2), Math.Min(cSTR_Line3.X1, cSTR_Line3.X2)) >= 0)
			{
				cSTR_Line2 = list[1];
				cSTR_Line3 = list[0];
			}
			else
			{
				cSTR_Line2 = list[0];
				cSTR_Line3 = list[1];
			}
			if (generatedMethod_0223(cSTR_Line2) == 1 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false) && ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
				list2.Add(cSTR_Line3);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T17(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0230(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[0];
			if ((cSTR_Line != null) & (cSTR_Line2 != null))
			{
				Math.Abs(Math.Round(cSTR_Line.Get_Anfa(), 5));
				if (generatedMethod_0223(cSTR_Line) != 1 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line2);
				}
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T19(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0230(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[0];
			if ((cSTR_Line != null) & (cSTR_Line2 != null))
			{
				Math.Abs(Math.Round(cSTR_Line.Get_Anfa(), 5));
				if (generatedMethod_0223(cSTR_Line) != 1 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line2);
				}
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T20(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0228(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			if (generatedMethod_0223(cSTR_Line3) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false) && ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line2 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T21(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0228(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = null;
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if (generatedMethod_0223(item) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(item), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false))
				{
					cSTR_Line4 = item;
					list.Remove(item);
					break;
				}
			}
			if (cSTR_Line4 != null)
			{
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
				{
					if (decimal.Compare(item2.Get_L(), cSTR_Line4.Get_L()) == 0)
					{
						cSTR_Line6 = item2;
						list.Remove(item2);
					}
				}
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
				{
					if (item3.Check_SongSong_Trung(cSTR_Line2))
					{
						cSTR_Line3 = item3;
						list.Remove(cSTR_Line3);
					}
				}
				cSTR_Line5 = list[0];
				if ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line5 != null) & (cSTR_Line6 != null) & (cSTR_Line2 != null))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line3);
					list2.Add(cSTR_Line4);
					list2.Add(cSTR_Line5);
					list2.Add(cSTR_Line6);
					list2.Add(cSTR_Line2);
				}
				return list2;
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T22(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list3 = generatedMethod_0225(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = list3[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list3[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			if (decimal.Compare(list3[0].Get_L(), list3[1].Get_L()) > 0)
			{
				cSTR_Line3 = list3[0];
				cSTR_Line = list3[1];
				list.Remove(cSTR_Line3);
				list.Remove(cSTR_Line);
			}
			else
			{
				cSTR_Line3 = list3[1];
				cSTR_Line = list3[0];
				list.Remove(cSTR_Line3);
				list.Remove(cSTR_Line);
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if (generatedMethod_0223(item) == 3)
				{
					cSTR_Line4 = item;
					list.Remove(cSTR_Line4);
					break;
				}
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
			{
				if ((generatedMethod_0223(item2) == 1) & (decimal.Compare(cSTR_Line.Get_L(), item2.Get_L()) == 0))
				{
					cSTR_Line2 = item2;
					list.Remove(cSTR_Line2);
					break;
				}
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
			{
				if ((generatedMethod_0223(item3) == 1) & (decimal.Compare(item3.Get_L(), cSTR_Line.Get_L()) != 0))
				{
					cSTR_Line5 = item3;
					list.Remove(cSTR_Line5);
					break;
				}
			}
			if ((cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line5 != null) & (cSTR_Line != null) & (cSTR_Line2 != null))
			{
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line5);
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T23(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			if ((generatedMethod_0223(list[0]) == 3) & (generatedMethod_0223(list[1]) == 3))
			{
				if (Operators.ConditionalCompareObjectEqual(generatedMethod_0224(list[0]), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12386), TextCompare: false))
				{
					cSTR_Line3 = list[0];
					list.Remove(cSTR_Line3);
					cSTR_Line4 = list[0];
				}
				else
				{
					cSTR_Line4 = list[0];
					list.Remove(cSTR_Line4);
					cSTR_Line3 = list[0];
				}
			}
			if ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line2 != null))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T24(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0228(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			cSTR_Line3 = ((generatedMethod_0223(list[0]) == 1) ? list[0] : list[1]);
			list.Remove(cSTR_Line3);
			if (generatedMethod_0223(list[0]) == 3)
			{
				cSTR_Line4 = list[0];
			}
			if ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line2 != null))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T25(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = null;
			if (cSTR_Line != null)
			{
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
				{
					if (cSTR_Line.Check_SongSong(item))
					{
						cSTR_Line2 = item;
						list.Remove(item);
						break;
					}
				}
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
				{
					if (decimal.Compare(cSTR_Line2.Get_L(), item2.Get_L()) == 0)
					{
						cSTR_Line3 = item2;
						list.Remove(cSTR_Line3);
						break;
					}
				}
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
				{
					if (generatedMethod_0223(item3) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(item3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false))
					{
						cSTR_Line5 = item3;
						list.Remove(cSTR_Line5);
						break;
					}
				}
				cSTR_Line6 = generatedMethod_0228(list);
				list.Remove(cSTR_Line6);
				cSTR_Line4 = list[0];
				if ((cSTR_Line != null) & (cSTR_Line4 != null) & (cSTR_Line5 != null) & (cSTR_Line6 != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line4);
					list2.Add(cSTR_Line5);
					list2.Add(cSTR_Line6);
					list2.Add(cSTR_Line2);
					list2.Add(cSTR_Line3);
				}
				return list2;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T26(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if (generatedMethod_0223(item) == 1)
				{
					cSTR_Line5 = item;
					list.Remove(cSTR_Line5);
					break;
				}
			}
			if (cSTR_Line5 != null)
			{
				double num = double.MinValue;
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
				{
					if ((Convert.ToDouble(item2.Get_L()) > num) & (generatedMethod_0223(item2) == 3))
					{
						num = Convert.ToDouble(item2.Get_L());
						cSTR_Line = item2;
						list.Remove(cSTR_Line);
						break;
					}
				}
				if (cSTR_Line == null)
				{
					return null;
				}
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
				{
					if ((decimal.Compare(item3.Get_L(), cSTR_Line.Get_L()) == 0) & (generatedMethod_0223(item3) == 3))
					{
						cSTR_Line2 = item3;
						list.Remove(cSTR_Line2);
						break;
					}
				}
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item4 in list.ToList())
				{
					if (generatedMethod_0223(item4) == 3)
					{
						cSTR_Line3 = item4;
						list.Remove(cSTR_Line3);
						break;
					}
				}
				if (cSTR_Line3 != null)
				{
					foreach (kcs_common.clsSYS_TYPE.cSTR_Line item5 in list.ToList())
					{
						if ((decimal.Compare(cSTR_Line3.Get_L(), item5.Get_L()) == 0) & (generatedMethod_0223(item5) == 3))
						{
							cSTR_Line4 = item5;
							list.Remove(cSTR_Line4);
							break;
						}
					}
					if ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line5 != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null))
					{
						list2.Add(cSTR_Line);
						list2.Add(cSTR_Line5);
						list2.Add(cSTR_Line2);
						list2.Add(cSTR_Line3);
						list2.Add(cSTR_Line4);
					}
					return list2;
				}
				return null;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T27(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			if (cSTR_Line == null)
			{
				return null;
			}
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0228(list);
			if (cSTR_Line2 == null)
			{
				return null;
			}
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if (generatedMethod_0223(item) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(item), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false))
				{
					cSTR_Line3 = item;
					list.Remove(item);
					break;
				}
			}
			if (cSTR_Line3 == null)
			{
				return null;
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
			{
				if (generatedMethod_0223(item2) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(item2), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12386), TextCompare: false))
				{
					cSTR_Line4 = item2;
					list.Remove(item2);
					break;
				}
			}
			if (cSTR_Line4 != null)
			{
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
				foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
				{
					if (item3.Check_SongSong(cSTR_Line2))
					{
						cSTR_Line5 = item3;
						list.Remove(item3);
						break;
					}
				}
				if (cSTR_Line5 == null)
				{
					return null;
				}
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line5);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				return list2;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T28(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0230(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0231(list);
			if ((cSTR_Line == null) | (cSTR_Line2 == null))
			{
				return null;
			}
			if (decimal.Compare(cSTR_Line.Get_L(), cSTR_Line2.Get_L()) != 0)
			{
				return list2;
			}
			list.Remove(cSTR_Line);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[1];
			if ((generatedMethod_0223(cSTR_Line3) == 3) & (generatedMethod_0223(cSTR_Line4) == 3))
			{
				if (decimal.Compare(cSTR_Line3.Get_L(), cSTR_Line4.Get_L()) == 0)
				{
					if ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null))
					{
						list2.Add(cSTR_Line);
						list2.Add(cSTR_Line2);
						list2.Add(cSTR_Line3);
						list2.Add(cSTR_Line4);
					}
					return list2;
				}
				return null;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T30(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0229(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			cSTR_Line3 = list.OrderByDescending([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Line i) => i.Get_L()).FirstOrDefault();
			list.Remove(cSTR_Line3);
			if (cSTR_Line3 == null)
			{
				return null;
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if ((generatedMethod_0223(item) == 1) & cSTR_Line3.Check_SongSong(item))
				{
					cSTR_Line4 = item;
					list.Remove(cSTR_Line4);
					break;
				}
			}
			cSTR_Line = list.OrderByDescending([SpecialName] (kcs_common.clsSYS_TYPE.cSTR_Line i) => i.Get_L()).FirstOrDefault();
			list.Remove(cSTR_Line);
			if (cSTR_Line == null)
			{
				return null;
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
			{
				if ((generatedMethod_0223(item2) == 3) & cSTR_Line.Check_SongSong(item2))
				{
					cSTR_Line5 = item2;
					list.Remove(cSTR_Line5);
					break;
				}
			}
			if ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line5 != null))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line5);
				return list2;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T31(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0229(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = piayaPICPJ(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line6 = null;
			if (cSTR_Line2 == null)
			{
				return null;
			}
			if (cSTR_Line4 == null)
			{
				return null;
			}
			list.Remove(cSTR_Line2);
			list.Remove(cSTR_Line4);
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if (generatedMethod_0223(item) == 1)
				{
					cSTR_Line3 = item;
					list.Remove(cSTR_Line3);
					break;
				}
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
			{
				if ((generatedMethod_0223(item2) == 2) & cSTR_Line4.Check_SongSong(item2))
				{
					cSTR_Line5 = item2;
					list.Remove(cSTR_Line5);
					break;
				}
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
			{
				if ((generatedMethod_0223(item3) == 3) & (decimal.Compare(item3.Get_L(), cSTR_Line5.Get_L()) == 0))
				{
					cSTR_Line6 = item3;
					list.Remove(cSTR_Line6);
					break;
				}
			}
			cSTR_Line = list[0];
			if ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line5 != null) & (cSTR_Line6 != null))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line5);
				list2.Add(cSTR_Line6);
				return list2;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T36(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[1];
			cSTR_Line3 = ((generatedMethod_0223(cSTR_Line3) != 1) ? list[1] : list[0]);
			list.Remove(cSTR_Line3);
			cSTR_Line4 = list[0];
			if ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line2 != null))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T37(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		checked
		{
			try
			{
				List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
				List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0230(list);
				list.Remove(cSTR_Line);
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0231(list);
				list.Remove(cSTR_Line2);
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
				int num = list.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (generatedMethod_0223(list[i]) == 3)
					{
						cSTR_Line3 = list[i];
					}
				}
				list.Remove(cSTR_Line3);
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[0];
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = list[1];
				if ((cSTR_Line != null) & (cSTR_Line4 != null) & (cSTR_Line3 != null) & (cSTR_Line5 != null) & (cSTR_Line2 != null))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line4);
					list2.Add(cSTR_Line3);
					list2.Add(cSTR_Line5);
					list2.Add(cSTR_Line2);
					return list2;
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError((Exception)ex);
				ProjectData.ClearProjectError();
			}
			return null;
		}
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T38(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0230(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0231(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			if (generatedMethod_0223(cSTR_Line3) == 1 && ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line2 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T39(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected Obj, but got Unknown
		List<kcs_common.clsSYS_TYPE.cSTR_Line> result;
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			if (cSTR_Line != null && cSTR_Line3 != null && cSTR_Line2 != null)
			{
				bool flag = decimal.Compare(cSTR_Line3.Y1, cSTR_Line3.Y2) == 0;
				bool flag2 = decimal.Compare(cSTR_Line3.X1, cSTR_Line3.X2) == 0;
				if (!flag)
				{
					if (flag2)
					{
						decimal x = cSTR_Line.Get_MaxPoint().X;
						decimal x2 = cSTR_Line3.Get_MaxPoint().X;
						decimal x3 = cSTR_Line2.Get_MaxPoint().X;
						if ((decimal.Compare(x, x2) > 0 && decimal.Compare(x3, x2) < 0) || (decimal.Compare(x, x2) < 0 && decimal.Compare(x3, x2) > 0))
						{
							list2.AddRange(new kcs_common.clsSYS_TYPE.cSTR_Line[3] { cSTR_Line, cSTR_Line3, cSTR_Line2 });
						}
					}
				}
				else
				{
					decimal y = cSTR_Line.Get_MaxPoint().Y;
					decimal y2 = cSTR_Line3.Get_MaxPoint().Y;
					decimal y3 = cSTR_Line2.Get_MaxPoint().Y;
					if ((decimal.Compare(y, y2) > 0 && decimal.Compare(y3, y2) < 0) || (decimal.Compare(y, y2) < 0 && decimal.Compare(y3, y2) > 0))
					{
						list2.AddRange(new kcs_common.clsSYS_TYPE.cSTR_Line[3] { cSTR_Line, cSTR_Line3, cSTR_Line2 });
					}
				}
			}
			result = list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			result = null;
			ProjectData.ClearProjectError();
		}
		return result;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T46(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[1];
			if (decimal.Compare(Math.Min(cSTR_Line2.X1, cSTR_Line2.X2), Math.Min(cSTR_Line3.X1, cSTR_Line3.X2)) >= 0)
			{
				cSTR_Line2 = list[1];
				cSTR_Line3 = list[0];
			}
			else
			{
				cSTR_Line2 = list[0];
				cSTR_Line3 = list[1];
			}
			if (generatedMethod_0223(cSTR_Line2) == 1 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12386), TextCompare: false) && ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
				list2.Add(cSTR_Line3);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T47(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[1];
			if (decimal.Compare(Math.Min(cSTR_Line2.X1, cSTR_Line2.X2), Math.Min(cSTR_Line3.X1, cSTR_Line3.X2)) < 0)
			{
				cSTR_Line2 = list[0];
				cSTR_Line3 = list[1];
			}
			else
			{
				cSTR_Line2 = list[1];
				cSTR_Line3 = list[0];
			}
			if (generatedMethod_0223(cSTR_Line3) == 1 && ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
				list2.Add(cSTR_Line3);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T49(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0228(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			cSTR_Line3 = ((generatedMethod_0223(list[0]) == 2) ? list[0] : list[1]);
			list.Remove(cSTR_Line3);
			if (generatedMethod_0223(list[0]) == 3)
			{
				cSTR_Line4 = list[0];
			}
			if ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line2 != null))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T52(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0229(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = new kcs_common.clsSYS_TYPE.cSTR_Line();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = new kcs_common.clsSYS_TYPE.cSTR_Line();
			if (cSTR_Line != null)
			{
				list.Remove(cSTR_Line);
				if (list.Count > 0)
				{
					cSTR_Line2 = list[0];
				}
				if (list.Count > 1)
				{
					cSTR_Line3 = list[1];
				}
				if (cSTR_Line2.Check_SongSong(cSTR_Line3) && ((cSTR_Line != null) & (cSTR_Line2 != null) & (cSTR_Line3 != null)))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line2);
					list2.Add(cSTR_Line3);
				}
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T54(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = generatedMethod_0231(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = new kcs_common.clsSYS_TYPE.cSTR_Line();
			cSTR_Line3 = list[0];
			if (!((cSTR_Line == null) | (cSTR_Line3 == null) | (cSTR_Line2 == null)))
			{
				if (decimal.Compare(Math.Max(cSTR_Line.X1, cSTR_Line.X2), Math.Min(cSTR_Line3.X1, cSTR_Line3.X2)) != 0)
				{
					return null;
				}
				if (generatedMethod_0223(cSTR_Line3) == 2 && ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line2 != null)))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line3);
					list2.Add(cSTR_Line2);
				}
				return list2;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T57(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0219: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list3 = generatedMethod_0225(list);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = list3[0];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list3[1];
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = null;
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line5 = null;
			if (decimal.Compare(list3[0].Get_L(), list3[1].Get_L()) > 0)
			{
				cSTR_Line3 = list3[0];
				cSTR_Line = list3[1];
				list.Remove(cSTR_Line3);
				list.Remove(cSTR_Line);
			}
			else
			{
				cSTR_Line3 = list3[1];
				cSTR_Line = list3[0];
				list.Remove(cSTR_Line3);
				list.Remove(cSTR_Line);
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in list.ToList())
			{
				if (generatedMethod_0223(item) == 2)
				{
					cSTR_Line4 = item;
					list.Remove(cSTR_Line4);
					break;
				}
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item2 in list.ToList())
			{
				if ((generatedMethod_0223(item2) == 3) & (decimal.Compare(cSTR_Line.Get_L(), item2.Get_L()) == 0))
				{
					cSTR_Line2 = item2;
					list.Remove(cSTR_Line2);
					break;
				}
			}
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item3 in list.ToList())
			{
				if ((generatedMethod_0223(item3) == 3) & (decimal.Compare(item3.Get_L(), cSTR_Line.Get_L()) != 0))
				{
					cSTR_Line5 = item3;
					list.Remove(cSTR_Line5);
					break;
				}
			}
			if ((cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line5 != null) & (cSTR_Line != null) & (cSTR_Line2 != null))
			{
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line4);
				list2.Add(cSTR_Line5);
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T58(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = list[0];
			if (((cSTR_Line != null) & (cSTR_Line2 != null)) && generatedMethod_0223(cSTR_Line) == 1 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line2), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T61(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			if (generatedMethod_0223(cSTR_Line3) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372), TextCompare: false) && ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line2 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T63(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0227(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = list[0];
			if (generatedMethod_0223(cSTR_Line3) == 3 && Operators.ConditionalCompareObjectEqual(generatedMethod_0224(cSTR_Line3), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12386), TextCompare: false) && ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line2 != null)))
			{
				list2.Add(cSTR_Line);
				list2.Add(cSTR_Line3);
				list2.Add(cSTR_Line2);
			}
			return list2;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> T64(List<kcs_common.clsSYS_TYPE.cSTR_Line> lines)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected Obj, but got Unknown
		try
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>(lines);
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list2 = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line = generatedMethod_0230(list);
			list.Remove(cSTR_Line);
			kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line2 = piayaPICPJ(list);
			list.Remove(cSTR_Line2);
			if (cSTR_Line2 != null)
			{
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line3 = ((!cSTR_Line2.Check_SongSong(list[0])) ? list[1] : list[0]);
				list.Remove(cSTR_Line3);
				kcs_common.clsSYS_TYPE.cSTR_Line cSTR_Line4 = list[0];
				if ((cSTR_Line != null) & (cSTR_Line3 != null) & (cSTR_Line4 != null) & (cSTR_Line2 != null))
				{
					list2.Add(cSTR_Line);
					list2.Add(cSTR_Line3);
					list2.Add(cSTR_Line4);
					list2.Add(cSTR_Line2);
				}
				return list2;
			}
			return null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			ProjectData.ClearProjectError();
		}
		return null;
	}

	private static bool generatedMethod_0221(object P_0, object P_1)
	{
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point = new kcs_common.clsSYS_TYPE.cSTR_Point(((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1);
		kcs_common.clsSYS_TYPE.cSTR_Point cSTR_Point2 = new kcs_common.clsSYS_TYPE.cSTR_Point(((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2);
		kcs_common.clsSYS_TYPE.cSTR_Point midPoint = ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Get_MidPoint();
		double num = Convert.ToDouble(decimal.Subtract(decimal.Multiply(decimal.Subtract(cSTR_Point2.X, cSTR_Point.X), decimal.Subtract(midPoint.Y, cSTR_Point.Y)), decimal.Multiply(decimal.Subtract(cSTR_Point2.Y, cSTR_Point.Y), decimal.Subtract(midPoint.X, cSTR_Point.X))));
		if (!(num > 0.0))
		{
			return false;
		}
		return true;
	}

	private static object generatedMethod_0222(int P_0, Dictionary<string, string> P_1)
	{
		qybyjAHud3 = true;
		clsCTK.SYS_TK_Type = P_0;
		return P_1;
	}

	private static bool KFxyQKRHGh(object P_0, object P_1, object P_2)
	{
		decimal d = decimal.Add(ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1), ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2));
		decimal d2 = decimal.Add(ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1), ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2));
		decimal d3 = ((decimal.Compare(d, d2) > 0) ? ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1 : ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2);
		decimal d4 = ((decimal.Compare(d, d2) <= 0) ? ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y2 : ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y1);
		decimal d5 = decimal.Add(ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).Y1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1), ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).Y1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2));
		decimal d6 = decimal.Add(ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1), ctk_common.Helper_Math.Return_Khoang_Cach(((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2));
		decimal d7 = ((decimal.Compare(d5, d6) <= 0) ? ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).X2 : ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).X1);
		decimal d8 = ((decimal.Compare(d5, d6) <= 0) ? ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).Y2 : ((kcs_common.clsSYS_TYPE.cSTR_Line)P_2).Y1);
		decimal d9 = decimal.Subtract(((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1);
		decimal d10 = decimal.Subtract(((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1);
		decimal d11 = decimal.Subtract(d3, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1);
		decimal d12 = decimal.Subtract(d4, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1);
		decimal d13 = decimal.Subtract(d7, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1);
		decimal d14 = decimal.Subtract(d8, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1);
		decimal d15 = decimal.Subtract(decimal.Multiply(d9, d12), decimal.Multiply(d10, d11));
		decimal d16 = decimal.Subtract(decimal.Multiply(d9, d14), decimal.Multiply(d10, d13));
		return decimal.Compare(decimal.Multiply(d15, d16), 0m) > 0;
	}

	public static bool VpRypIjIJg(object P_0, object P_1)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		Vector2d val = new Vector2d(Convert.ToDouble(decimal.Subtract(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1)), Convert.ToDouble(decimal.Subtract(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y1)));
		Vector2d val2 = new Vector2d(Convert.ToDouble(decimal.Subtract(((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).X1)), Convert.ToDouble(decimal.Subtract(((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y2, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_1).Y1)));
		double value = val.X * val2.X + val.Y * val2.Y;
		if (!GeneratedType_0033.vnMZYSMafS(new decimal(value), 0m))
		{
			return false;
		}
		return true;
	}

	private static int generatedMethod_0223(object P_0)
	{
		decimal d = Math.Abs(Math.Round(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Get_Anfa(), 5));
		decimal d2 = new decimal(Math.Abs(Math.Round(0.0, 5)));
		decimal d3 = new decimal(Math.Abs(Math.Round(Math.PI / 2.0, 5)));
		decimal d4 = new decimal(Math.Abs(Math.Round(Math.PI, 5)));
		decimal d5 = new decimal(Math.Abs(Math.Round(4.71238898038469, 5)));
		if (decimal.Compare(d, d2) != 0)
		{
			if (decimal.Compare(d, d3) == 0)
			{
				return 2;
			}
			if (decimal.Compare(d, d4) != 0)
			{
				if (decimal.Compare(d, d5) == 0)
				{
					return 2;
				}
				return 3;
			}
			return 1;
		}
		return 1;
	}

	private static object generatedMethod_0224(object P_0)
	{
		string result = "";
		if (decimal.Compare(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y2) >= 0)
		{
			if (decimal.Compare(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).Y2) > 0)
			{
				if (decimal.Compare(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2) <= 0)
				{
					if (decimal.Compare(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2) < 0)
					{
						result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372);
					}
				}
				else
				{
					result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12386);
				}
			}
		}
		else if (decimal.Compare(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2) >= 0)
		{
			if (decimal.Compare(((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X1, ((kcs_common.clsSYS_TYPE.cSTR_Line)P_0).X2) > 0)
			{
				result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12372);
			}
		}
		else
		{
			result = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12386);
		}
		return result;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> generatedMethod_0225(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		if (P_0 != null && P_0.Count != 0)
		{
			List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
			double num = Math.Round(double.MaxValue, 5);
			foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
			{
				double num2 = Convert.ToDouble(Math.Round(Math.Min(item.X1, item.X2), 5));
				if (!(num2 < num))
				{
					if (num2 == num)
					{
						list.Add(item);
					}
				}
				else
				{
					num = num2;
					list.Clear();
					list.Add(item);
				}
			}
			return list;
		}
		return null;
	}

	private static List<kcs_common.clsSYS_TYPE.cSTR_Line> generatedMethod_0226(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		if (P_0 == null || P_0.Count == 0)
		{
			return null;
		}
		List<kcs_common.clsSYS_TYPE.cSTR_Line> list = new List<kcs_common.clsSYS_TYPE.cSTR_Line>();
		double num = double.MinValue;
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			double num2 = Convert.ToDouble(Math.Max(item.X1, item.X2));
			if (!(num2 > num))
			{
				if (num2 == num)
				{
					list.Add(item);
				}
			}
			else
			{
				num = num2;
				list.Clear();
				list.Add(item);
			}
		}
		return list;
	}

	private static kcs_common.clsSYS_TYPE.cSTR_Line generatedMethod_0227(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line result = null;
		P_0 = generatedMethod_0225(P_0);
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			if (generatedMethod_0223(item) == 1)
			{
				result = item;
			}
		}
		return result;
	}

	private static kcs_common.clsSYS_TYPE.cSTR_Line generatedMethod_0228(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line result = null;
		P_0 = generatedMethod_0226(P_0);
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			Convert.ToDouble(Math.Max(item.X1, item.X2));
			if (generatedMethod_0223(item) == 1)
			{
				result = item;
			}
		}
		return result;
	}

	private static kcs_common.clsSYS_TYPE.cSTR_Line generatedMethod_0229(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line result = null;
		P_0 = generatedMethod_0225(P_0);
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			if (generatedMethod_0223(item) == 2)
			{
				result = item;
			}
		}
		return result;
	}

	private static kcs_common.clsSYS_TYPE.cSTR_Line piayaPICPJ(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line result = null;
		P_0 = generatedMethod_0226(P_0);
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			if (generatedMethod_0223(item) == 2)
			{
				result = item;
			}
		}
		return result;
	}

	private static kcs_common.clsSYS_TYPE.cSTR_Line generatedMethod_0230(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line result = null;
		P_0 = generatedMethod_0225(P_0);
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			if (generatedMethod_0223(item) == 3)
			{
				result = item;
			}
		}
		return result;
	}

	private static kcs_common.clsSYS_TYPE.cSTR_Line generatedMethod_0231(List<kcs_common.clsSYS_TYPE.cSTR_Line> P_0)
	{
		kcs_common.clsSYS_TYPE.cSTR_Line result = null;
		P_0 = generatedMethod_0226(P_0);
		foreach (kcs_common.clsSYS_TYPE.cSTR_Line item in P_0)
		{
			if (generatedMethod_0223(item) == 3)
			{
				result = item;
			}
		}
		return result;
	}

	private static object generatedMethod_0232(object P_0)
	{
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected Obj, but got Unknown
		List<object> list = new List<object>();
		try
		{
			foreach (object item in (IEnumerable)P_0)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(item);
				Type type = objectValue.GetType();
				if (!(type == typeof(Line)))
				{
					if (type == typeof(Polyline))
					{
						object objectValue2 = RuntimeHelpers.GetObjectValue(objectValue);
						object objectValue3 = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue2, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12426), new object[0], null, null, null));
						foreach (object item2 in (IEnumerable)objectValue3)
						{
							object objectValue4 = RuntimeHelpers.GetObjectValue(item2);
							IVFytHLXTX.Add(RuntimeHelpers.GetObjectValue(objectValue4));
							object left = NewLateBinding.LateGet(objectValue4, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12444), new object[0], null, null, null);
							if (!Operators.ConditionalCompareObjectEqual(left, typeof(Line), TextCompare: false))
							{
								if (Operators.ConditionalCompareObjectEqual(left, typeof(Arc), TextCompare: false))
								{
									object objectValue5 = RuntimeHelpers.GetObjectValue(objectValue4);
									double num = Conversions.ToDouble(NewLateBinding.LateGet(objectValue5, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12468), new object[0], null, null, null));
									if (num >= Convert.ToDouble(ctk_common.clsSYS_TYPE.SYS_Config.R_Steel))
									{
										list.Add(RuntimeHelpers.GetObjectValue(objectValue5));
									}
								}
							}
							else
							{
								object objectValue6 = RuntimeHelpers.GetObjectValue(objectValue4);
								double num2 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue6, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12396), new object[0], null, null, null));
								if (num2 >= Convert.ToDouble(ctk_common.clsSYS_TYPE.SYS_Config.L_Steel))
								{
									list.Add(RuntimeHelpers.GetObjectValue(objectValue6));
								}
							}
						}
					}
					else if (type == typeof(Arc))
					{
						object objectValue7 = RuntimeHelpers.GetObjectValue(objectValue);
						double num3 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue7, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12468), new object[0], null, null, null));
						if (num3 >= Convert.ToDouble(ctk_common.clsSYS_TYPE.SYS_Config.R_Steel))
						{
							list.Add(RuntimeHelpers.GetObjectValue(objectValue7));
						}
					}
				}
				else
				{
					object objectValue8 = RuntimeHelpers.GetObjectValue(objectValue);
					RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue8, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12122), new object[0], null, null, null));
					RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue8, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12094), new object[0], null, null, null));
					double num2 = Conversions.ToDouble(NewLateBinding.LateGet(objectValue8, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12396), new object[0], null, null, null));
					Conversions.ToDouble(Operators.DivideObject(Operators.MultiplyObject(NewLateBinding.LateGet(objectValue8, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12412), new object[0], null, null, null), 180), Math.PI));
					if (num2 >= Convert.ToDouble(ctk_common.clsSYS_TYPE.SYS_Config.L_Steel))
					{
						list.Add(RuntimeHelpers.GetObjectValue(objectValue8));
					}
				}
			}
			return list;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError((Exception)ex);
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12484));
			ProjectData.ClearProjectError();
		}
		return list;
	}

	public static ImageSource qtYyLwJLhy(object P_0)
	{
		string uriString = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12578) + (string)P_0 + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(12676);
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(uriString, UriKind.Absolute);
		bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
		bitmapImage.EndInit();
		return bitmapImage;
	}

	public static void vOlySwRRxn(object P_0, object P_1, object P_2, object P_3, object P_4, object P_5, object P_6, object P_7, object P_8, object P_9, object P_10, object P_11, object P_12, object P_13, object P_14, object P_15)
	{
		ref clsCTK.STR_Thong_Ke_Info reference = ref clsCTK.TK_List[Conversions.ToInteger(P_0)];
		reference.A_Symbol = 2;
		reference.B_Name = Conversions.ToString(P_1);
		reference.C_Type = Conversions.ToInteger(P_2);
		reference.D_Fi = Conversions.ToInteger(P_3);
		reference.E_SL = Conversions.ToInteger(P_4);
		reference.F_L1 = Conversions.ToInteger(P_5);
		reference.G_L2 = Conversions.ToInteger(P_6);
		reference.H_L3 = Conversions.ToInteger(P_7);
		reference.I_L4 = Conversions.ToInteger(P_8);
		reference.J_L5 = Conversions.ToInteger(P_9);
		reference.K_L6 = Conversions.ToInteger(P_10);
		reference.L_L7 = Conversions.ToInteger(P_11);
		reference.M_M = Conversions.ToInteger(P_12);
		reference.N_R = Conversions.ToInteger(P_14);
		reference.P_D = Conversions.ToInteger(P_13);
		reference.Q_H = Conversions.ToInteger(P_15);
	}

	public static object Calculator(int TK_ID)
	{
		decimal num = new decimal(clsCTK.TK_List[TK_ID].D_Fi);
		decimal value = new decimal(clsCTK.TK_List[TK_ID].E_SL);
		decimal num2 = new decimal(clsCTK.TK_List[TK_ID].F_L1);
		decimal num3 = new decimal(clsCTK.TK_List[TK_ID].G_L2);
		decimal d = new decimal(clsCTK.TK_List[TK_ID].H_L3);
		decimal d2 = new decimal(clsCTK.TK_List[TK_ID].I_L4);
		decimal d3 = new decimal(clsCTK.TK_List[TK_ID].J_L5);
		decimal d4 = new decimal(clsCTK.TK_List[TK_ID].K_L6);
		decimal d5 = new decimal(clsCTK.TK_List[TK_ID].L_L7);
		decimal d6 = new decimal(clsCTK.TK_List[TK_ID].M_M);
		decimal value2 = new decimal(clsCTK.TK_List[TK_ID].N_R);
		decimal value3 = new decimal(clsCTK.TK_List[TK_ID].P_D);
		decimal num4 = new decimal(clsCTK.TK_List[TK_ID].Q_H);
		decimal num6 = default;
		switch (clsCTK.TK_List[TK_ID].C_Type)
		{
		case 0:
			num6 = num3;
			break;
		case 1:
			num6 = num3;
			break;
		case 3:
			num6 = decimal.Add(num3, decimal.Multiply(2m, d6));
			break;
		case 5:
			num6 = decimal.Add(num2, num3);
			break;
		case 7:
			num6 = decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d6));
			break;
		case 8:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 11:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 12:
			num6 = decimal.Add(decimal.Add(num2, decimal.Multiply(2m, num3)), decimal.Multiply(2m, d6));
			break;
		case 13:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), decimal.Multiply(2m, d6));
			break;
		case 14:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d), decimal.Multiply(2m, d6));
			break;
		case 15:
			num6 = new decimal(Math.PI * Convert.ToDouble(value3) + Convert.ToDouble(decimal.Multiply(2m, d6)));
			break;
		case 16:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 17:
			num6 = decimal.Add(num2, num3);
			break;
		case 19:
			num6 = decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d6));
			break;
		case 20:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 21:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d)), d2), d3);
			break;
		case 22:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 23:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 24:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 25:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), decimal.Multiply(2m, d6));
			break;
		case 26:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 27:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d);
			break;
		case 28:
			num6 = decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, d6));
			break;
		case 29:
			num6 = decimal.Add(decimal.Multiply(4m, num2), decimal.Multiply(2m, d6));
			break;
		case 30:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 31:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), decimal.Multiply(2m, d6));
			break;
		case 32:
			num6 = new decimal(Convert.ToDouble(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3))) + Math.PI * Convert.ToDouble(value2) + Convert.ToDouble(decimal.Multiply(2m, d6)));
			break;
		case 33:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), decimal.Multiply(2m, d));
			break;
		case 34:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), decimal.Multiply(2m, d6));
			break;
		case 36:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 37:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d);
			break;
		case 38:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 39:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 40:
			num6 = new decimal(Convert.ToDouble(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3))) + Math.PI * Convert.ToDouble(value2));
			break;
		case 41:
			num6 = decimal.Add(decimal.Multiply(2m, num2), num3);
			break;
		case 42:
			num6 = decimal.Add(decimal.Add(decimal.Multiply(2m, num2), decimal.Multiply(2m, num3)), d);
			break;
		case 43:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), d6);
			break;
		case 44:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), decimal.Multiply(2m, d)), decimal.Multiply(2m, d2)), d3), d4);
			break;
		case 45:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d2)), decimal.Multiply(2m, d3)), d4), d5);
			break;
		case 46:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 47:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 49:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 51:
			num6 = decimal.Add(decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2), decimal.Multiply(2m, d6));
			break;
		case 52:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 54:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 57:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), decimal.Multiply(2m, d6));
			break;
		case 58:
			num6 = decimal.Add(num2, num3);
			break;
		case 59:
			num6 = decimal.Add(num2, num3);
			break;
		case 61:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 63:
			num6 = decimal.Add(decimal.Add(num2, num3), d);
			break;
		case 64:
			num6 = decimal.Add(decimal.Add(decimal.Add(num2, num3), d), d2);
			break;
		case 67:
		{
			decimal num5 = new decimal(Math.Pow(Math.Pow(Convert.ToDouble(value3) * Math.PI, 2.0) + Math.Pow(Convert.ToDouble(num2), 2.0), 0.5) * Convert.ToDouble(value));
			num6 = num5;
			break;
		}
		}
		num6 = Conversions.ToDecimal(i4jyVx1sob(num6, num));
		return Math.Round(num6);
	}

	public static object i4jyVx1sob(decimal P_0, decimal P_1)
	{
		if ((decimal.Compare(P_0, 11700m) <= 0) | (decimal.Compare(P_1, 10m) < 0))
		{
			return P_0;
		}
		decimal num = decimal.Multiply(new decimal(clsSYS_VAR.SYS_KCS_CONFIG_Detail_ChieuDaiNoiChong), P_1);
		decimal d = Conversion.Int(decimal.Divide(decimal.Subtract(decimal.Subtract(P_0, num), 1m), decimal.Subtract(11700m, num)));
		decimal d2 = decimal.Multiply(num, d);
		return decimal.Add(P_0, d2);
	}

	public static List<Line> fPtygao4BP(object P_0)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected Obj, but got Unknown
		List<Line> list = new List<Line>();
		checked
		{
			if (P_0 != null && ((Polyline)P_0).NumberOfVertices >= 2)
			{
				int num = ((Polyline)P_0).NumberOfVertices - 2;
				for (int i = 0; i <= num; i++)
				{
					if (unchecked((int)((Polyline)P_0).GetSegmentType(i)) == 0)
					{
						Point3d point3dAt = ((Polyline)P_0).GetPoint3dAt(i);
						Point3d point3dAt2 = ((Polyline)P_0).GetPoint3dAt(i + 1);
						list.Add(new Line(point3dAt, point3dAt2));
					}
				}
				return list;
			}
			return list;
		}
	}

	internal static bool g7HZ2p6hInEGseeO5gmi()
	{
		return eSNOdo6hpWgRpiim58wB == null;
	}

	internal static GeneratedType_0024 OSfbx06hs1pnent8moxu()
	{
		return (GeneratedType_0024)eSNOdo6hpWgRpiim58wB;
	}
}
