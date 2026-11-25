using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using fiPNYiyXQgtUgXPjpwj;
using kcs_common_wpf;

namespace ctk_common;

[DesignerGenerated]
public partial class vQuickCal : Window, IComponentConnector
{
	public decimal Ketqua;

	private bool booleanField_0270;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	[CompilerGenerated]
	private Border TMFFje6VJX;

	[CompilerGenerated]
	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock Q20FtKOGND;

	[AccessedThroughProperty("txtSoBiChia")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox textBoxField_0271;

	[AccessedThroughProperty("lblKetQua")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Label labelField_0272;

	[AccessedThroughProperty("radRound_Up")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private RadioButton radioButtonField_0273;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("radRound_Nomal")]
	private RadioButton radioButtonField_0274;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("chkAdd1")]
	private CheckBox leoFU9KBYV;

	[AccessedThroughProperty("butOK")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button buttonField_0275;

	private bool booleanField_0276;

	private static vQuickCal U0q9Pi6hiRgSGQArnbhu;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return TMFFje6VJX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			TMFFje6VJX = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return Q20FtKOGND;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Q20FtKOGND = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtSoBiChia
	{
		[CompilerGenerated]
		get
		{
			return textBoxField_0271;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBoxField_0271 = value;
		}
	}

	internal virtual Label HA_LEGACY_lblKetQua
	{
		[CompilerGenerated]
		get
		{
			return labelField_0272;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0272 = value;
		}
	}

	internal virtual RadioButton HA_LEGACY_radRound_Up
	{
		[CompilerGenerated]
		get
		{
			return radioButtonField_0273;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			radioButtonField_0273 = value;
		}
	}

	internal virtual RadioButton HA_LEGACY_radRound_Nomal
	{
		[CompilerGenerated]
		get
		{
			return radioButtonField_0274;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			radioButtonField_0274 = value;
		}
	}

	internal virtual CheckBox HA_LEGACY_chkAdd1
	{
		[CompilerGenerated]
		get
		{
			return leoFU9KBYV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			leoFU9KBYV = value;
		}
	}

	internal virtual Button HA_LEGACY_butOK
	{
		[CompilerGenerated]
		get
		{
			return buttonField_0275;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			buttonField_0275 = value;
		}
	}

	public vQuickCal()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		booleanField_0270 = true;
		InitializeComponent();
		Loaded += QuickCal_Loaded;
	}

	private void QuickCal_Loaded(object sender, RoutedEventArgs e)
	{
		booleanField_0270 = false;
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
		if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(lblKetQua.Content)))
		{
			Ketqua = Conversions.ToDecimal(lblKetQua.Content);
			Visibility = Visibility.Hidden;
		}
		else
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(1110));
		}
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
		if (booleanField_0270)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(Math.Ceiling(Convert.ToDecimal(GeneratedType_0026.NoGyElWS6u(txtSoBiChia.Text))));
			bool? flag = radRound_Nomal?.IsChecked;
			if (flag == true)
			{
				num = Convert.ToInt32(Math.Round(Convert.ToDecimal(GeneratedType_0026.NoGyElWS6u(txtSoBiChia.Text))));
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

	private void kwMFVEcavI()
	{
		booleanField_0270 = true;
	}

	static vQuickCal()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool kD9apA6hUcScoaAPnG87()
	{
		return U0q9Pi6hiRgSGQArnbhu == null;
	}

	internal static vQuickCal fqWJFl6h9O6FyLk77ngx()
	{
		return U0q9Pi6hiRgSGQArnbhu;
	}
}
