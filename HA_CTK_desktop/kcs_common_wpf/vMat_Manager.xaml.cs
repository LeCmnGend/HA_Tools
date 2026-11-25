using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vMat_Manager : Window, IComponentConnector
{
	[AccessedThroughProperty("borMain")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Border borderField_1091;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock BEfaoioulf;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("cboDesign_CODE")]
	private ComboBox IAWafUgnuG;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("cboMat_Type")]
	private ComboBox jDgaumkhYp;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("gridMain")]
	private DataGrid qitaAXnLBu;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butAddMat")]
	private Button buttonField_1092;

	private bool booleanField_1093;

	private static vMat_Manager vhNCcv6zlo9CVAknI20E;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return borderField_1091;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_1091 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return BEfaoioulf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			BEfaoioulf = value;
		}
	}

	internal virtual ComboBox HA_LEGACY_cboDesign_CODE
	{
		[CompilerGenerated]
		get
		{
			return IAWafUgnuG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			IAWafUgnuG = value;
		}
	}

	internal virtual ComboBox HA_LEGACY_cboMat_Type
	{
		[CompilerGenerated]
		get
		{
			return jDgaumkhYp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			jDgaumkhYp = value;
		}
	}

	internal virtual DataGrid HA_LEGACY_gridMain
	{
		[CompilerGenerated]
		get
		{
			return qitaAXnLBu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			qitaAXnLBu = value;
		}
	}

	internal virtual Button HA_LEGACY_butAddMat
	{
		[CompilerGenerated]
		get
		{
			return buttonField_1092;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			buttonField_1092 = value;
		}
	}

	public vMat_Manager(int design_code = 0)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
		string default_value = clsSYS_TYPE.Return_Design_CODE_Label_by_ID((clsSYS_TYPE.ENUM_Design_CODE)design_code);
		clsFunc.WPF_Relist_Array_to_Combo(cboDesign_CODE, clsSYS_TYPE.Get_DesignCODE_Array(), default_value);
		clsFunc.WPF_Relist_Array_to_Combo(cboMat_Type, clsSYS_TYPE.Get_MatType_Array());
	}

	private void MaterialManager_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void generatedMethod_1095(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void tlyaUBGpLp(object sender, MouseButtonEventArgs e)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(gridMain.SelectedItem);
		vMat_Editor vMat_Editor2 = new vMat_Editor(Conversions.ToInteger(NewLateBinding.LateIndexGet(objectValue, new object[1] { LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948) }, null)));
		if (!vMat_Editor2.ShowDialog() != true)
		{
			Show_Data(vMat_Editor2.xResult.code_id, vMat_Editor2.xResult.type_id);
		}
	}

	private void generatedMethod_1096(object sender, RoutedEventArgs e)
	{
		vMat_Editor vMat_Editor2 = new vMat_Editor(clsSYS_TYPE.Return_Design_CODE_ID_by_Label(Conversions.ToString(cboDesign_CODE.SelectedItem)), clsSYS_TYPE.Return_MAT_Type_ID_by_Label(Conversions.ToString(cboMat_Type.SelectedItem)));
		if (!vMat_Editor2.ShowDialog() != true)
		{
			Show_Data(vMat_Editor2.xResult.code_id, vMat_Editor2.xResult.type_id);
		}
	}

	private void Confirm_Click(object sender, RoutedEventArgs e)
	{
	}

	private void generatedMethod_1098(object sender, SelectionChangedEventArgs e)
	{
		clsSYS_TYPE.ENUM_Design_CODE design_code = clsSYS_TYPE.Return_Design_CODE_ID_by_Label(Conversions.ToString(cboDesign_CODE.SelectedItem));
		clsSYS_TYPE.ENUM_MAT_Type mat_type = clsSYS_TYPE.Return_MAT_Type_ID_by_Label(Conversions.ToString(cboMat_Type.SelectedItem));
		Show_Data(design_code, mat_type);
	}

	public void Show_Data(clsSYS_TYPE.ENUM_Design_CODE design_code, clsSYS_TYPE.ENUM_MAT_Type mat_type)
	{
		switch (design_code)
		{
		case clsSYS_TYPE.ENUM_Design_CODE.EC:
			switch (mat_type)
			{
			case clsSYS_TYPE.ENUM_MAT_Type.Rebar:
				Show_Data_Ex_EC_Rebar();
				break;
			case clsSYS_TYPE.ENUM_MAT_Type.Concrete:
				Show_Data_Ex_EC_Concrete();
				break;
			}
			break;
		case clsSYS_TYPE.ENUM_Design_CODE.TCVN:
			switch (mat_type)
			{
			case clsSYS_TYPE.ENUM_MAT_Type.Steel:
				Show_Data_Ex_TCVN_Steel();
				break;
			case clsSYS_TYPE.ENUM_MAT_Type.Rebar:
				Show_Data_Ex_TCVN_Rebar();
				break;
			case clsSYS_TYPE.ENUM_MAT_Type.Concrete:
				Show_Data_Ex_TCVN_Concrete();
				break;
			}
			break;
		}
	}

	public void Show_Data_Ex_TCVN_Concrete()
	{
		DataTable dataTable = new DataTable();
		dataTable.Rows.Clear();
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34348));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34356));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34368));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34376));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34386));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34402));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34420));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4136));
		clsSYS_TYPE.clsKCS_MAT clsKCS_MAT = new clsSYS_TYPE.clsKCS_MAT();
		List<clsSYS_TYPE.cSTR_MAT_Unit> list = clsKCS_MAT.Get_MAT_Array(clsSYS_TYPE.ENUM_Design_CODE.TCVN, clsSYS_TYPE.ENUM_MAT_Type.Concrete);
		int num = 0;
		foreach (clsSYS_TYPE.cSTR_MAT_Unit item in list)
		{
			num = checked(num + 1);
			dataTable.Rows.Add(item.id, num, item.label, item.rb, item.rbt, item.rbser, item.rbtser, item.fck, item.fcu, item.E);
		}
		gridMain.ItemsSource = dataTable.DefaultView;
		gridMain.Columns[0].Visibility = Visibility.Hidden;
		gridMain.Columns[1].IsReadOnly = true;
		gridMain.Columns[1].Width = 40.0;
		gridMain.Columns[2].Width = 80.0;
	}

	public void Show_Data_Ex_TCVN_Rebar()
	{
		DataTable dataTable = new DataTable();
		dataTable.Rows.Clear();
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34348));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34356));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34440));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34448));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34458));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4136));
		clsSYS_TYPE.clsKCS_MAT clsKCS_MAT = new clsSYS_TYPE.clsKCS_MAT();
		List<clsSYS_TYPE.cSTR_MAT_Unit> list = clsKCS_MAT.Get_MAT_Array(clsSYS_TYPE.ENUM_Design_CODE.TCVN, clsSYS_TYPE.ENUM_MAT_Type.Rebar);
		int num = 0;
		foreach (clsSYS_TYPE.cSTR_MAT_Unit item in list)
		{
			num = checked(num + 1);
			dataTable.Rows.Add(item.id, num, item.label, item.rs, item.rsc, item.rsw, item.E);
		}
		gridMain.ItemsSource = dataTable.DefaultView;
		gridMain.Columns[0].Visibility = Visibility.Hidden;
		gridMain.Columns[1].IsReadOnly = true;
		gridMain.Columns[1].Width = 40.0;
		gridMain.Columns[2].Width = 80.0;
	}

	public void Show_Data_Ex_TCVN_Steel()
	{
		DataTable dataTable = new DataTable();
		dataTable.Rows.Clear();
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34348));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34356));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22654));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4136));
		clsSYS_TYPE.clsKCS_MAT clsKCS_MAT = new clsSYS_TYPE.clsKCS_MAT();
		List<clsSYS_TYPE.cSTR_MAT_Unit> list = clsKCS_MAT.Get_MAT_Array(clsSYS_TYPE.ENUM_Design_CODE.TCVN, clsSYS_TYPE.ENUM_MAT_Type.Steel);
		int num = 0;
		foreach (clsSYS_TYPE.cSTR_MAT_Unit item in list)
		{
			num = checked(num + 1);
			dataTable.Rows.Add(item.id, num, item.label, item.f, item.E);
		}
		gridMain.ItemsSource = dataTable.DefaultView;
		gridMain.Columns[0].Visibility = Visibility.Hidden;
		gridMain.Columns[1].IsReadOnly = true;
		gridMain.Columns[1].Width = 40.0;
		gridMain.Columns[2].Width = 80.0;
	}

	public void Show_Data_Ex_EC_Concrete()
	{
		DataTable dataTable = new DataTable();
		dataTable.Rows.Clear();
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34348));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34356));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22492));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34420));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34468));
		clsSYS_TYPE.clsKCS_MAT clsKCS_MAT = new clsSYS_TYPE.clsKCS_MAT();
		List<clsSYS_TYPE.cSTR_MAT_Unit> list = clsKCS_MAT.Get_MAT_Array(clsSYS_TYPE.ENUM_Design_CODE.EC, clsSYS_TYPE.ENUM_MAT_Type.Concrete);
		int num = 0;
		foreach (clsSYS_TYPE.cSTR_MAT_Unit item in list)
		{
			num = checked(num + 1);
			dataTable.Rows.Add(item.id, num, item.label, item.fck, item.fcu, item.E);
		}
		gridMain.ItemsSource = dataTable.DefaultView;
		gridMain.Columns[0].Visibility = Visibility.Hidden;
		gridMain.Columns[1].IsReadOnly = true;
		gridMain.Columns[1].Width = 40.0;
		gridMain.Columns[2].Width = 80.0;
	}

	public void Show_Data_Ex_EC_Rebar()
	{
		DataTable dataTable = new DataTable();
		dataTable.Rows.Clear();
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23948));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34348));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34356));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34478));
		dataTable.Columns.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4136));
		clsSYS_TYPE.clsKCS_MAT clsKCS_MAT = new clsSYS_TYPE.clsKCS_MAT();
		List<clsSYS_TYPE.cSTR_MAT_Unit> list = clsKCS_MAT.Get_MAT_Array(clsSYS_TYPE.ENUM_Design_CODE.EC, clsSYS_TYPE.ENUM_MAT_Type.Rebar);
		int num = 0;
		foreach (clsSYS_TYPE.cSTR_MAT_Unit item in list)
		{
			num = checked(num + 1);
			dataTable.Rows.Add(item.id, num, item.label, item.fyk, item.E);
		}
		gridMain.ItemsSource = dataTable.DefaultView;
		gridMain.Columns[0].Visibility = Visibility.Hidden;
		gridMain.Columns[1].IsReadOnly = true;
		gridMain.Columns[1].Width = 40.0;
		gridMain.Columns[2].Width = 80.0;
	}

	static vMat_Manager()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool JM4jcK6zyDpMeID9MOcW()
	{
		return vhNCcv6zlo9CVAknI20E == null;
	}

	internal static vMat_Manager l1eBWt6zFGTO3aLhZNea()
	{
		return vhNCcv6zlo9CVAknI20E;
	}
}
