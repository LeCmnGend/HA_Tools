using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using GeneratedNamespace_0007;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vNotification : Window, IComponentConnector
{
	private DispatcherTimer dispatcherTimerField_1140;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border borderField_1141;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblApp_title")]
	private TextBlock textBlockField_1142;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMessage_Title")]
	private TextBlock ysEGHFd48y;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMessage_Content")]
	private TextBlock textBlockField_1143;

	private bool P65GOJlqTJ;

	private static vNotification YNbJVh6ztCrTaL42jIRS;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return borderField_1141;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_1141 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblApp_title
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1142;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1142 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_txtMessage_Title
	{
		[CompilerGenerated]
		get
		{
			return ysEGHFd48y;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			ysEGHFd48y = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_txtMessage_Content
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1143;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1143 = value;
		}
	}

	public vNotification(string app_title, string message_title, string message_content)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
		Topmost = true;
		ShowInTaskbar = false;
		dispatcherTimerField_1140 = new DispatcherTimer();
		dispatcherTimerField_1140.Interval = TimeSpan.FromSeconds(10.0);
		dispatcherTimerField_1140.Stop();
		dispatcherTimerField_1140.Tick += objTimer_Tick;
		lblApp_title.Text = app_title;
		txtMessage_Title.Text = message_title;
		txtMessage_Content.Text = message_content;
	}

	private void generatedMethod_1144(object sender, RoutedEventArgs e)
	{
		DoubleAnimation doubleAnimation = new DoubleAnimation();
		doubleAnimation.From = SystemParameters.WorkArea.Height;
		doubleAnimation.To = SystemParameters.WorkArea.Height - Height - 5.0;
		doubleAnimation.Duration = TimeSpan.FromSeconds(0.5);
		DoubleAnimation doubleAnimation2 = new DoubleAnimation();
		doubleAnimation2.From = SystemParameters.WorkArea.Width - Width - 5.0;
		doubleAnimation2.To = SystemParameters.WorkArea.Width - Width - 5.0;
		doubleAnimation2.Duration = TimeSpan.FromSeconds(0.5);
		BeginAnimation(Window.TopProperty, doubleAnimation);
		BeginAnimation(Window.LeftProperty, doubleAnimation2);
		dispatcherTimerField_1140.Start();
	}

	private void V7UCwTsps3(object sender, RoutedEventArgs e)
	{
		Close();
	}

	public void objTimer_Tick(object sender, EventArgs e)
	{
		Close();
	}

	private void generatedMethod_1145(object sender, MouseButtonEventArgs e)
	{
		Window window = GeneratedType_0110.ijCCPgNjdo();
		Window window2 = window;
		window2.WindowState = WindowState.Normal;
		window2.Activate();
		window2 = null;
	}

	static vNotification()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool YgJyWw6zh1SaC9UEoKjl()
	{
		return YNbJVh6ztCrTaL42jIRS == null;
	}

	internal static vNotification cicMJq6zXWjh3pcb2wg0()
	{
		return YNbJVh6ztCrTaL42jIRS;
	}
}
