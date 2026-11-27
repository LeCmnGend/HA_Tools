using System.Runtime.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;
using GeneratedNamespace_0070;
using GeneratedNamespace_0072;
using GeneratedNamespace_0076;

namespace ctk_common;

public class clsFunc
{
	private static vQuickCal generatedField_0208;

	internal static clsFunc yrMJYh6h0IBIF4O78vWJ;

	public clsFunc()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static int Command_view_Type()
	{
		vType vType2 = new vType();
		vType2.ShowDialog();
		return vType2.SYS_TK_Type;
	}

	public static decimal Command_view_Cal()
	{
		if (generatedField_0208 == null)
		{
			generatedField_0208 = new vQuickCal();
		}
		generatedField_0208.ShowDialog();
		return generatedField_0208.Ketqua;
	}

	public static void Command_view_Setting()
	{
		vSetting vSetting2 = new vSetting();
		vSetting2.Show();
	}

	public static void Load_Config_Auto_Thongke()
	{
		clsSYS_TYPE.Load_Config();
	}

	public static void Replace_TK(object tTK_ID, object SH, object tTK_Type, object Fi, object SL, object L1, object L2, object L3, object L4, object L5, object L6, object L7, object M, object D, object R, object H)
	{
		isrwnNlzfvj1cwLLOAZ.t4Ay6pLlNx(RuntimeHelpers.GetObjectValue(tTK_ID), RuntimeHelpers.GetObjectValue(SH), clsCTK.SYS_TK_Type, RuntimeHelpers.GetObjectValue(Fi), RuntimeHelpers.GetObjectValue(SL), RuntimeHelpers.GetObjectValue(L1), RuntimeHelpers.GetObjectValue(L2), RuntimeHelpers.GetObjectValue(L3), RuntimeHelpers.GetObjectValue(L4), RuntimeHelpers.GetObjectValue(L5), RuntimeHelpers.GetObjectValue(L6), RuntimeHelpers.GetObjectValue(L7), RuntimeHelpers.GetObjectValue(M), RuntimeHelpers.GetObjectValue(D), RuntimeHelpers.GetObjectValue(R), RuntimeHelpers.GetObjectValue(H));
	}

	public static object ThongKe_CTK_net()
	{
		return GeneratedType_0024.LZXyDRVslT();
	}

	public static object ADD_THONG_KE(int xID)
	{
		ctr_Body ctr_Body2 = new ctr_Body();
		ctr_Body2.Tag = xID;
		ctr_Body2.ID = xID;
		ctr_Body2.img_steel.Source = GeneratedType_0024.qtYyLwJLhy(string.Format(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(578), clsCTK.TK_List[xID].C_Type));
		ctr_Body2.lb_stt.Content = clsCTK.TK_List[xID].B_Name;
		ctr_Body2.lb_phi.Content = clsCTK.TK_List[xID].D_Fi;
		ctr_Body2.lb_chieudai.Content = RuntimeHelpers.GetObjectValue(GeneratedType_0024.Calculator(xID));
		ctr_Body2.lb_SL.Content = clsCTK.TK_List[xID].E_SL;
		return ctr_Body2;
	}

	public static object ADD_CAU_KIEN(int xID, string xName, int xSL)
	{
		ctr_Header ctr_Header2 = new ctr_Header();
		ctr_Header2.ID = xID;
		ctr_Header2.lb_caukien.Content = xName;
		ctr_Header2.lb_SL_caukien.Content = xSL;
		return ctr_Header2;
	}

	public static void ShowExportWindow(int xValueMax)
	{
		GeneratedType_0020.M1qlfn4JXJ();
		GeneratedType_0020.SRkluD4cj3(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(10776), xValueMax);
	}

	public static void UpdateExportProgress(double percent, string msg = "")
	{
		GeneratedType_0020.u29lA1cUW2(percent, msg);
	}

	public static void CloseExportWindow()
	{
		GeneratedType_0020.Close();
	}

	static clsFunc()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool goTpG66hP2pwPraZi36F()
	{
		return yrMJYh6h0IBIF4O78vWJ == null;
	}

	internal static clsFunc gmr7lg6hKg8joSg1NZsw()
	{
		return yrMJYh6h0IBIF4O78vWJ;
	}
}
