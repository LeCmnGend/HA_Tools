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

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vSelect_Date : Window, IComponentConnector
{
	public DateTime result;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border jemG2UIRQ4;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblForm_Title")]
	private TextBlock GIKG34Zo1R;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpMain")]
	private GroupBox F79GaHnnhD;

	[AccessedThroughProperty("dpSDate")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DatePicker Fw1GCK9v1e;

	private bool LJpGGSb4di;

	internal static vSelect_Date ccO3u86zuq4Mn3WPbskC;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return jemG2UIRQ4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			jemG2UIRQ4 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return GIKG34Zo1R;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			GIKG34Zo1R = value;
		}
	}

	internal virtual GroupBox HA_LEGACY_grpMain
	{
		[CompilerGenerated]
		get
		{
			return F79GaHnnhD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			F79GaHnnhD = value;
		}
	}

	internal virtual DatePicker HA_LEGACY_dpSDate
	{
		[CompilerGenerated]
		get
		{
			return Fw1GCK9v1e;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Fw1GCK9v1e = value;
		}
	}

	public vSelect_Date()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void p7yGxYw3v8(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void U1rGbejVOh(object P_0, RoutedEventArgs P_1)
	{
		result = dpSDate.SelectedDate.Value;
		DialogResult = true;
	}

	static vSelect_Date()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool j4h29u6zAYiWrelewCUj()
	{
		return ccO3u86zuq4Mn3WPbskC == null;
	}

	internal static vSelect_Date B939Cj6zMm3wingCITqC()
	{
		return ccO3u86zuq4Mn3WPbskC;
	}
}
