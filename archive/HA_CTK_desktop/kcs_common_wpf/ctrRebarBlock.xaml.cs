using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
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
public partial class ctrRebarBlock : UserControl, IComponentConnector
{
	public delegate void Value_ChangedEventHandler(clsSYS_TYPE.STR_BAR_INFO xvalue);

	private clsSYS_TYPE.STR_BAR_INFO sTR_BAR_INFOField_1016;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Value_ChangedEventHandler value_ChangedEventHandlerField_1017;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTextShow")]
	[CompilerGenerated]
	private TextBlock textBlockField_1018;

	private bool booleanField_1019;

	private static ctrRebarBlock a3UofI6wZWFQ0glFawiu;

	internal virtual TextBlock HA_LEGACY_lblTextShow
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1018;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1018 = value;
		}
	}

	public event Value_ChangedEventHandler Value_Changed
	{
		[CompilerGenerated]
		add
		{
			Value_ChangedEventHandler value_ChangedEventHandler = value_ChangedEventHandlerField_1017;
			Value_ChangedEventHandler value_ChangedEventHandler2;
			do
			{
				value_ChangedEventHandler2 = value_ChangedEventHandler;
				Value_ChangedEventHandler value2 = (Value_ChangedEventHandler)Delegate.Combine(value_ChangedEventHandler2, value);
				value_ChangedEventHandler = Interlocked.CompareExchange(ref value_ChangedEventHandlerField_1017, value2, value_ChangedEventHandler2);
			}
			while ((object)value_ChangedEventHandler != value_ChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Value_ChangedEventHandler value_ChangedEventHandler = value_ChangedEventHandlerField_1017;
			Value_ChangedEventHandler value_ChangedEventHandler2;
			do
			{
				value_ChangedEventHandler2 = value_ChangedEventHandler;
				Value_ChangedEventHandler value2 = (Value_ChangedEventHandler)Delegate.Remove(value_ChangedEventHandler2, value);
				value_ChangedEventHandler = Interlocked.CompareExchange(ref value_ChangedEventHandlerField_1017, value2, value_ChangedEventHandler2);
			}
			while ((object)value_ChangedEventHandler != value_ChangedEventHandler2);
		}
	}

	public ctrRebarBlock()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	public void Set_Value(clsSYS_TYPE.STR_BAR_INFO xvalue)
	{
		sTR_BAR_INFOField_1016 = xvalue;
		lblTextShow.Text = xvalue.Get_to_ShowText();
	}

	public clsSYS_TYPE.STR_BAR_INFO Get_Value()
	{
		return sTR_BAR_INFOField_1016;
	}

	private void RebarBlock_Loaded(object sender, RoutedEventArgs e)
	{
	}

	private void ute35LdpKG(object sender, MouseButtonEventArgs e)
	{
		clsSYS_TYPE.STR_BAR_INFO default_value = default;
		default_value.Set_from_ShowText(lblTextShow.Text);
		clsSYS_TYPE.STR_BAR_INFO sTR_BAR_INFO = clsFunc.WPF_Get_Select_Bar(default_value);
		if (!sTR_BAR_INFO.isNull())
		{
			Set_Value(sTR_BAR_INFO);
			value_ChangedEventHandlerField_1017?.Invoke(sTR_BAR_INFO);
		}
	}

	static ctrRebarBlock()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool b2nAGu6wNCA0hcXUTE2l()
	{
		return a3UofI6wZWFQ0glFawiu == null;
	}

	internal static ctrRebarBlock KjsWMK6w0HuxiOZVhW0x()
	{
		return a3UofI6wZWFQ0glFawiu;
	}
}
