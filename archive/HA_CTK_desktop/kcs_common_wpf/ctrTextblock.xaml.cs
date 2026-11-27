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

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrTextblock : UserControl, IComponentConnector
{
	public delegate void Value_ChangedEventHandler(string xvalue);

	private string CEB3aMVPxd;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Value_ChangedEventHandler value_ChangedEventHandlerField_1029;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblTextShow")]
	private TextBlock textBlockField_1030;

	[CompilerGenerated]
	[AccessedThroughProperty("txtInput")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox textBoxField_1031;

	private bool muL3LKTANv;

	internal static ctrTextblock syDKks6wYM7PiOZ3yRSh;

	public string ShowValue
	{
		get
		{
			return CEB3aMVPxd;
		}
		set
		{
			lblTextShow.Text = value;
			CEB3aMVPxd = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblTextShow
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1030;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1030 = value;
		}
	}

	internal virtual TextBox HA_LEGACY_txtInput
	{
		[CompilerGenerated]
		get
		{
			return textBoxField_1031;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBoxField_1031 = value;
		}
	}

	public event Value_ChangedEventHandler Value_Changed
	{
		[CompilerGenerated]
		add
		{
			Value_ChangedEventHandler value_ChangedEventHandler = value_ChangedEventHandlerField_1029;
			Value_ChangedEventHandler value_ChangedEventHandler2;
			do
			{
				value_ChangedEventHandler2 = value_ChangedEventHandler;
				Value_ChangedEventHandler value2 = (Value_ChangedEventHandler)Delegate.Combine(value_ChangedEventHandler2, value);
				value_ChangedEventHandler = Interlocked.CompareExchange(ref value_ChangedEventHandlerField_1029, value2, value_ChangedEventHandler2);
			}
			while ((object)value_ChangedEventHandler != value_ChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Value_ChangedEventHandler value_ChangedEventHandler = value_ChangedEventHandlerField_1029;
			Value_ChangedEventHandler value_ChangedEventHandler2;
			do
			{
				value_ChangedEventHandler2 = value_ChangedEventHandler;
				Value_ChangedEventHandler value2 = (Value_ChangedEventHandler)Delegate.Remove(value_ChangedEventHandler2, value);
				value_ChangedEventHandler = Interlocked.CompareExchange(ref value_ChangedEventHandlerField_1029, value2, value_ChangedEventHandler2);
			}
			while ((object)value_ChangedEventHandler != value_ChangedEventHandler2);
		}
	}

	public ctrTextblock()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void generatedMethod_1032(object sender, MouseButtonEventArgs e)
	{
		lblTextShow.Visibility = Visibility.Hidden;
		TextBox textBox = txtInput;
		textBox.Visibility = Visibility.Visible;
		textBox.Text = lblTextShow.Text;
		textBox.SelectAll();
		textBox.Focus();
		textBox = null;
	}

	private void generatedMethod_1033(object sender, KeyEventArgs e)
	{
		switch (e.Key)
		{
		case Key.Escape:
			lblTextShow.Visibility = Visibility.Visible;
			txtInput.Visibility = Visibility.Hidden;
			break;
		case Key.Return:
			lblTextShow.Text = txtInput.Text;
			txtInput.Visibility = Visibility.Hidden;
			lblTextShow.Visibility = Visibility.Visible;
			value_ChangedEventHandlerField_1029?.Invoke(lblTextShow.Text);
			break;
		}
	}

	private void Vp7320ZLZP(object sender, RoutedEventArgs e)
	{
		lblTextShow.Text = ShowValue;
	}

	private void generatedMethod_1034(object sender, RoutedEventArgs e)
	{
		lblTextShow.Visibility = Visibility.Visible;
		txtInput.Visibility = Visibility.Hidden;
	}

	static ctrTextblock()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool n510Kv6wndpFX0ywXJja()
	{
		return syDKks6wYM7PiOZ3yRSh == null;
	}

	internal static ctrTextblock OcC36J6wB6jNTNG5yGg9()
	{
		return syDKks6wYM7PiOZ3yRSh;
	}
}
