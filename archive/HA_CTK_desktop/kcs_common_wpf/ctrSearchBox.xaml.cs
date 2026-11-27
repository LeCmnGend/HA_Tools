using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrSearchBox : UserControl, IComponentConnector
{
	public delegate void TextChangedEventHandler(string search_string);

	public delegate void TextClearEventHandler();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextChangedEventHandler textChangedEventHandlerField_1021;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextClearEventHandler textClearEventHandlerField_1022;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSearch")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox textBoxField_1023;

	private bool booleanField_1024;

	private static ctrSearchBox ttv98M6wPltxUWryq2SR;

	internal virtual TextBox HA_LEGACY_txtSearch
	{
		[CompilerGenerated]
		get
		{
			return textBoxField_1023;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBoxField_1023 = value;
		}
	}

	public event TextChangedEventHandler TextChanged
	{
		[CompilerGenerated]
		add
		{
			TextChangedEventHandler textChangedEventHandler = textChangedEventHandlerField_1021;
			TextChangedEventHandler textChangedEventHandler2;
			do
			{
				textChangedEventHandler2 = textChangedEventHandler;
				TextChangedEventHandler value2 = (TextChangedEventHandler)Delegate.Combine(textChangedEventHandler2, value);
				textChangedEventHandler = Interlocked.CompareExchange(ref textChangedEventHandlerField_1021, value2, textChangedEventHandler2);
			}
			while ((object)textChangedEventHandler != textChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			TextChangedEventHandler textChangedEventHandler = textChangedEventHandlerField_1021;
			TextChangedEventHandler textChangedEventHandler2;
			do
			{
				textChangedEventHandler2 = textChangedEventHandler;
				TextChangedEventHandler value2 = (TextChangedEventHandler)Delegate.Remove(textChangedEventHandler2, value);
				textChangedEventHandler = Interlocked.CompareExchange(ref textChangedEventHandlerField_1021, value2, textChangedEventHandler2);
			}
			while ((object)textChangedEventHandler != textChangedEventHandler2);
		}
	}

	public event TextClearEventHandler TextClear
	{
		[CompilerGenerated]
		add
		{
			TextClearEventHandler textClearEventHandler = textClearEventHandlerField_1022;
			TextClearEventHandler textClearEventHandler2;
			do
			{
				textClearEventHandler2 = textClearEventHandler;
				TextClearEventHandler value2 = (TextClearEventHandler)Delegate.Combine(textClearEventHandler2, value);
				textClearEventHandler = Interlocked.CompareExchange(ref textClearEventHandlerField_1022, value2, textClearEventHandler2);
			}
			while ((object)textClearEventHandler != textClearEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			TextClearEventHandler textClearEventHandler = textClearEventHandlerField_1022;
			TextClearEventHandler textClearEventHandler2;
			do
			{
				textClearEventHandler2 = textClearEventHandler;
				TextClearEventHandler value2 = (TextClearEventHandler)Delegate.Remove(textClearEventHandler2, value);
				textClearEventHandler = Interlocked.CompareExchange(ref textClearEventHandlerField_1022, value2, textClearEventHandler2);
			}
			while ((object)textClearEventHandler != textClearEventHandler2);
		}
	}

	public ctrSearchBox()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		clsSYS_VAR.SYS_Load_File_Status = true;
		InitializeComponent();
		clsSYS_VAR.SYS_Load_File_Status = false;
	}

	private void generatedMethod_1025(object sender, TextChangedEventArgs e)
	{
		if (!clsSYS_VAR.SYS_Load_File_Status)
		{
			if (Operators.CompareString(txtSearch.Text, "", TextCompare: false) == 0)
			{
				textClearEventHandlerField_1022?.Invoke();
			}
			textChangedEventHandlerField_1021?.Invoke(txtSearch.Text);
		}
	}

	private void generatedMethod_1026(object sender, RoutedEventArgs e)
	{
		clsSYS_VAR.SYS_Load_File_Status = true;
		txtSearch.Text = "";
		clsSYS_VAR.SYS_Load_File_Status = false;
		textClearEventHandlerField_1022?.Invoke();
	}

	public void Set_Value(string xText)
	{
		txtSearch.Text = xText;
	}

	static ctrSearchBox()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool aFEVFG6wKuJbKVQc8QXO()
	{
		return ttv98M6wPltxUWryq2SR == null;
	}

	internal static ctrSearchBox bnAXfV6w5aF12Lwnnshg()
	{
		return ttv98M6wPltxUWryq2SR;
	}
}
