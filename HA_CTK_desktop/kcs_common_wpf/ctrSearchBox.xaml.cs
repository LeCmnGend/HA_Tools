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
	private TextChangedEventHandler a4H3kZt11h;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextClearEventHandler lD03Q4YXIY;

	[CompilerGenerated]
	[AccessedThroughProperty("txtSearch")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBox rms3pPqFmI;

	private bool I1k3IqvGym;

	private static ctrSearchBox ttv98M6wPltxUWryq2SR;

	internal virtual TextBox HA_LEGACY_txtSearch
	{
		[CompilerGenerated]
		get
		{
			return rms3pPqFmI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			rms3pPqFmI = value;
		}
	}

	public event TextChangedEventHandler TextChanged
	{
		[CompilerGenerated]
		add
		{
			TextChangedEventHandler textChangedEventHandler = a4H3kZt11h;
			TextChangedEventHandler textChangedEventHandler2;
			do
			{
				textChangedEventHandler2 = textChangedEventHandler;
				TextChangedEventHandler value2 = (TextChangedEventHandler)Delegate.Combine(textChangedEventHandler2, value);
				textChangedEventHandler = Interlocked.CompareExchange(ref a4H3kZt11h, value2, textChangedEventHandler2);
			}
			while ((object)textChangedEventHandler != textChangedEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			TextChangedEventHandler textChangedEventHandler = a4H3kZt11h;
			TextChangedEventHandler textChangedEventHandler2;
			do
			{
				textChangedEventHandler2 = textChangedEventHandler;
				TextChangedEventHandler value2 = (TextChangedEventHandler)Delegate.Remove(textChangedEventHandler2, value);
				textChangedEventHandler = Interlocked.CompareExchange(ref a4H3kZt11h, value2, textChangedEventHandler2);
			}
			while ((object)textChangedEventHandler != textChangedEventHandler2);
		}
	}

	public event TextClearEventHandler TextClear
	{
		[CompilerGenerated]
		add
		{
			TextClearEventHandler textClearEventHandler = lD03Q4YXIY;
			TextClearEventHandler textClearEventHandler2;
			do
			{
				textClearEventHandler2 = textClearEventHandler;
				TextClearEventHandler value2 = (TextClearEventHandler)Delegate.Combine(textClearEventHandler2, value);
				textClearEventHandler = Interlocked.CompareExchange(ref lD03Q4YXIY, value2, textClearEventHandler2);
			}
			while ((object)textClearEventHandler != textClearEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			TextClearEventHandler textClearEventHandler = lD03Q4YXIY;
			TextClearEventHandler textClearEventHandler2;
			do
			{
				textClearEventHandler2 = textClearEventHandler;
				TextClearEventHandler value2 = (TextClearEventHandler)Delegate.Remove(textClearEventHandler2, value);
				textClearEventHandler = Interlocked.CompareExchange(ref lD03Q4YXIY, value2, textClearEventHandler2);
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

	private void vfm3n842Rt(object P_0, TextChangedEventArgs P_1)
	{
		if (!clsSYS_VAR.SYS_Load_File_Status)
		{
			if (Operators.CompareString(txtSearch.Text, "", TextCompare: false) == 0)
			{
				lD03Q4YXIY?.Invoke();
			}
			a4H3kZt11h?.Invoke(txtSearch.Text);
		}
	}

	private void jpF3BktlAc(object P_0, RoutedEventArgs P_1)
	{
		clsSYS_VAR.SYS_Load_File_Status = true;
		txtSearch.Text = "";
		clsSYS_VAR.SYS_Load_File_Status = false;
		lD03Q4YXIY?.Invoke();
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
