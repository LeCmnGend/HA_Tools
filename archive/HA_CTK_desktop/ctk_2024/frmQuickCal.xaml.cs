using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using GeneratedNamespace_0011;
using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0022;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using ctk_common;
using kcs_common_wpf;

namespace ctk_2024;

[DesignerGenerated]
public partial class frmQuickCal : Window, IComponentConnector
{
	private bool booleanField_0023;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border borderField_0024;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock textBlockField_0025;

	[AccessedThroughProperty("txtSoBiChia")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox textBoxField_0026;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblKetQua")]
	[CompilerGenerated]
	private Label labelField_0027;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("radRound_Up")]
	[CompilerGenerated]
	private RadioButton radioButtonField_0028;

	[AccessedThroughProperty("radRound_Nomal")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private RadioButton radioButtonField_0029;

	[AccessedThroughProperty("chkAdd1")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckBox Awt68hglcI;

	private bool booleanField_0030;

	internal static frmQuickCal oEAMQj6jZJHk2v35oStB;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return borderField_0024;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_0024 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_0025;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_0025 = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtSoBiChia
	{
		[CompilerGenerated]
		get
		{
			return textBoxField_0026;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBoxField_0026 = value;
		}
	}

	internal virtual Label HA_LEGACY_lblKetQua
	{
		[CompilerGenerated]
		get
		{
			return labelField_0027;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0027 = value;
		}
	}

	internal virtual RadioButton HA_LEGACY_radRound_Up
	{
		[CompilerGenerated]
		get
		{
			return radioButtonField_0028;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			radioButtonField_0028 = value;
		}
	}

	internal virtual RadioButton HA_LEGACY_radRound_Nomal
	{
		[CompilerGenerated]
		get
		{
			return radioButtonField_0029;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			radioButtonField_0029 = value;
		}
	}

	internal virtual CheckBox HA_LEGACY_chkAdd1
	{
		[CompilerGenerated]
		get
		{
			return Awt68hglcI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Awt68hglcI = value;
		}
	}

	public frmQuickCal()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		booleanField_0023 = true;
		InitializeComponent();
		Loaded += FrmQuickCal_Loaded;
	}

	private void FrmQuickCal_Loaded(object sender, RoutedEventArgs e)
	{
		booleanField_0023 = false;
	}

	private void Cancel_Click(object sender, RoutedEventArgs e)
	{
		Visibility = Visibility.Hidden;
	}

	private void MainBorder_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void Complete_Click(object sender, RoutedEventArgs e)
	{
		if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(lblKetQua.Content)))
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(1110));
			return;
		}
		clsSYS_TYPE.SYS_Config.isAddOne = chkAdd1.IsChecked.Value;
		clsSYS_TYPE.SYS_Config.isRoundUp = radRound_Up.IsChecked.Value;
		clsSYS_TYPE.Save_Config();
		((frmMain)GeneratedType_0011.MainFormInstance).txtSL.Text = Conversions.ToString(lblKetQua.Content);
		Visibility = Visibility.Hidden;
	}

	private void Input_TextChanged(object sender, TextChangedEventArgs e)
	{
		QuickCal();
	}

	private void RoundUp_CheckedChanged(object sender, RoutedEventArgs e)
	{
		QuickCal();
	}

	private void NormalRound_CheckedChanged(object sender, RoutedEventArgs e)
	{
		QuickCal();
	}

	private void AddOne_CheckedChanged(object sender, RoutedEventArgs e)
	{
		QuickCal();
	}

	public void QuickCal()
	{
		if (booleanField_0023)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(Math.Ceiling(GeneratedType_0010.oPD8s2yJoe(txtSoBiChia.Text)));
			bool? flag = radRound_Nomal?.IsChecked;
			if (flag == true)
			{
				num = Convert.ToInt32(Math.Round(GeneratedType_0010.oPD8s2yJoe(txtSoBiChia.Text)));
			}
			flag = chkAdd1?.IsChecked;
			if (flag == true)
			{
				num = checked(num + 1);
			}
			lblKetQua.Content = num;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			lblKetQua.Content = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(1158);
			ProjectData.ClearProjectError();
		}
	}

	private void generatedMethod_0037()
	{
		booleanField_0023 = true;
	}

	static frmQuickCal()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool FrIYYF6jNdi4Fm1JhvnS()
	{
		return oEAMQj6jZJHk2v35oStB == null;
	}

	internal static frmQuickCal kijg9X6j0jfsVFkMrOeV()
	{
		return oEAMQj6jZJHk2v35oStB;
	}
}
