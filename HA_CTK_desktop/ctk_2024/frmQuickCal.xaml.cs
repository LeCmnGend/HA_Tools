using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using KN31h48I5mmRZM27pwO;
using Microsoft.VisualBasic.CompilerServices;
using S8e5HV833C9kZVGBrWI;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using ctk_common;
using kcs_common_wpf;

namespace ctk_2024;

[DesignerGenerated]
public partial class frmQuickCal : Window, IComponentConnector
{
	private bool RZIr9RXYq;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border iYpwTqndT;

	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock lMSzZ1WLU;

	[AccessedThroughProperty("txtSoBiChia")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBox oYR6TcDTbq;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblKetQua")]
	[CompilerGenerated]
	private Label xR866obI9M;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("radRound_Up")]
	[CompilerGenerated]
	private RadioButton Enh67RBqgI;

	[AccessedThroughProperty("radRound_Nomal")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private RadioButton fSO6HoV9GW;

	[AccessedThroughProperty("chkAdd1")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckBox Awt68hglcI;

	private bool nTA6O8IUV6;

	internal static frmQuickCal oEAMQj6jZJHk2v35oStB;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return iYpwTqndT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			iYpwTqndT = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return lMSzZ1WLU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			lMSzZ1WLU = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtSoBiChia
	{
		[CompilerGenerated]
		get
		{
			return oYR6TcDTbq;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			oYR6TcDTbq = value;
		}
	}

	internal virtual Label HA_LEGACY_lblKetQua
	{
		[CompilerGenerated]
		get
		{
			return xR866obI9M;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			xR866obI9M = value;
		}
	}

	internal virtual RadioButton HA_LEGACY_radRound_Up
	{
		[CompilerGenerated]
		get
		{
			return Enh67RBqgI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Enh67RBqgI = value;
		}
	}

	internal virtual RadioButton HA_LEGACY_radRound_Nomal
	{
		[CompilerGenerated]
		get
		{
			return fSO6HoV9GW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			fSO6HoV9GW = value;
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

		RZIr9RXYq = true;
		InitializeComponent();
		Loaded += FrmQuickCal_Loaded;
	}

	private void FrmQuickCal_Loaded(object P_0, RoutedEventArgs P_1)
	{
		RZIr9RXYq = false;
	}

	private void Cancel_Click(object P_0, RoutedEventArgs P_1)
	{
		Visibility = Visibility.Hidden;
	}

	private void MainBorder_MouseDown(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void Complete_Click(object P_0, RoutedEventArgs P_1)
	{
		if (!Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(lblKetQua.Content)))
		{
			kcs_common_wpf.clsFunc.WPF_MsgBox_Thongbao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(1110));
			return;
		}
		clsSYS_TYPE.SYS_Config.isAddOne = chkAdd1.IsChecked.Value;
		clsSYS_TYPE.SYS_Config.isRoundUp = radRound_Up.IsChecked.Value;
		clsSYS_TYPE.Save_Config();
		((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).txtSL.Text = Conversions.ToString(lblKetQua.Content);
		Visibility = Visibility.Hidden;
	}

	private void Input_TextChanged(object P_0, TextChangedEventArgs P_1)
	{
		QuickCal();
	}

	private void RoundUp_CheckedChanged(object P_0, RoutedEventArgs P_1)
	{
		QuickCal();
	}

	private void NormalRound_CheckedChanged(object P_0, RoutedEventArgs P_1)
	{
		QuickCal();
	}

	private void AddOne_CheckedChanged(object P_0, RoutedEventArgs P_1)
	{
		QuickCal();
	}

	public void QuickCal()
	{
		if (RZIr9RXYq)
		{
			return;
		}
		try
		{
			int num = Convert.ToInt32(Math.Ceiling(MJM6fi8p255VnAYZl6N.oPD8s2yJoe(txtSoBiChia.Text)));
			bool? flag = radRound_Nomal?.IsChecked;
			flag = flag;
			if (flag == true)
			{
				num = Convert.ToInt32(Math.Round(MJM6fi8p255VnAYZl6N.oPD8s2yJoe(txtSoBiChia.Text)));
			}
			flag = chkAdd1?.IsChecked;
			flag = flag;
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

	private void hdxJlaWnA()
	{
		RZIr9RXYq = true;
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
