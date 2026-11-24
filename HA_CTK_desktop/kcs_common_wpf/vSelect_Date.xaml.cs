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
	private TextBlock textBlockField_1161;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("grpMain")]
	private GroupBox groupBoxField_1162;

	[AccessedThroughProperty("dpSDate")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private DatePicker datePickerField_1163;

	private bool booleanField_1164;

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
			return textBlockField_1161;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1161 = value;
		}
	}

	internal virtual GroupBox HA_LEGACY_grpMain
	{
		[CompilerGenerated]
		get
		{
			return groupBoxField_1162;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			groupBoxField_1162 = value;
		}
	}

	internal virtual DatePicker HA_LEGACY_dpSDate
	{
		[CompilerGenerated]
		get
		{
			return datePickerField_1163;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			datePickerField_1163 = value;
		}
	}

	public vSelect_Date()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void generatedMethod_1165(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void generatedMethod_1166(object P_0, RoutedEventArgs P_1)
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
