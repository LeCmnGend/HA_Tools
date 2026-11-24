using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class ctrToastControl : UserControl, IComponentConnector
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__2_002D0
	{
		public DispatcherTimer _0024VB_0024Local_t;

		public ctrToastControl _0024VB_0024Me;

		internal static _Closure_0024__2_002D0 y7AhWy7636qULKRUw39n;

		public _Closure_0024__2_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		[DebuggerHidden]
		internal void _Lambda_0024__R1(object a0, EventArgs a1)
		{
			_Lambda_0024__0();
		}

		[SpecialName]
		internal void _Lambda_0024__0()
		{
			_0024VB_0024Local_t.Stop();
			DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(300.0));
			doubleAnimation.Completed += [SpecialName] (object sender, EventArgs e) =>
			{
				((Panel)_0024VB_0024Me.Parent).Children.Remove(_0024VB_0024Me);
				if (_0024VB_0024Me.actionField_1060 != null)
				{
					_0024VB_0024Me.actionField_1060();
				}
			};
			_0024VB_0024Me.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		}

		static _Closure_0024__2_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool fmthOt76afgt8Yo8jOla()
		{
			return y7AhWy7636qULKRUw39n == null;
		}

		internal static _Closure_0024__2_002D0 cxLJ4G76CWM3ySSSn7yD()
		{
			return y7AhWy7636qULKRUw39n;
		}
	}

	private Action actionField_1060;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borderRoot")]
	private Border borderField_1061;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtIcon")]
	private TextBlock textBlockField_1062;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("txtMessage")]
	private TextBlock textBlockField_1063;

	private bool E0uayXPOvv;

	internal static ctrToastControl B3GSPj6wSXqXdLO79WVL;

	internal virtual Border HA_LEGACY_borderRoot
	{
		[CompilerGenerated]
		get
		{
			return borderField_1061;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_1061 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_txtIcon
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1062;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1062 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_txtMessage
	{
		[CompilerGenerated]
		get
		{
			return textBlockField_1063;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			textBlockField_1063 = value;
		}
	}

	public ctrToastControl()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	public void Show(string message, int type, ToastManager.ENUM_ToastType duration, Action onClosed)
	{
		_Closure_0024__2_002D0 CS_0024_003C_003E8__locals10 = new _Closure_0024__2_002D0();
		CS_0024_003C_003E8__locals10._0024VB_0024Me = this;
		txtMessage.Text = message;
		actionField_1060 = onClosed;
		generatedMethod_1064((ToastManager.ENUM_ToastType)type);
		DoubleAnimation animation = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(300.0));
		BeginAnimation(UIElement.OpacityProperty, animation);
		CS_0024_003C_003E8__locals10._0024VB_0024Local_t = new DispatcherTimer
		{
			Interval = TimeSpan.FromSeconds((double)duration)
		};
		CS_0024_003C_003E8__locals10._0024VB_0024Local_t.Tick += [SpecialName] (object sender, EventArgs e) =>
		{
			CS_0024_003C_003E8__locals10._0024VB_0024Local_t.Stop();
			DoubleAnimation doubleAnimation = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(300.0));
			doubleAnimation.Completed += [SpecialName] (object sender, EventArgs e) =>
			{
				((Panel)CS_0024_003C_003E8__locals10._0024VB_0024Me.Parent).Children.Remove(CS_0024_003C_003E8__locals10._0024VB_0024Me);
				if (CS_0024_003C_003E8__locals10._0024VB_0024Me.actionField_1060 != null)
				{
					CS_0024_003C_003E8__locals10._0024VB_0024Me.actionField_1060();
				}
			};
			CS_0024_003C_003E8__locals10._0024VB_0024Me.BeginAnimation(UIElement.OpacityProperty, doubleAnimation);
		};
		CS_0024_003C_003E8__locals10._0024VB_0024Local_t.Start();
	}

	private void generatedMethod_1064(ToastManager.ENUM_ToastType P_0)
	{
		switch (P_0)
		{
		case ToastManager.ENUM_ToastType.Info:
			borderRoot.Background = new SolidColorBrush(Color.FromRgb(51, 122, 183));
			txtIcon.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34104);
			break;
		case ToastManager.ENUM_ToastType.Success:
			borderRoot.Background = new SolidColorBrush(Color.FromRgb(40, 167, 69));
			txtIcon.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34112);
			break;
		case ToastManager.ENUM_ToastType.Warning:
			borderRoot.Background = new SolidColorBrush(Color.FromRgb(byte.MaxValue, 193, 7));
			txtIcon.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34120);
			break;
		case ToastManager.ENUM_ToastType.Error:
			borderRoot.Background = new SolidColorBrush(Color.FromRgb(220, 53, 69));
			txtIcon.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34128);
			break;
		}
		txtMessage.Foreground = Brushes.White;
	}

	static ctrToastControl()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool vnmdQO6wV9dK5SNDake4()
	{
		return B3GSPj6wSXqXdLO79WVL == null;
	}

	internal static ctrToastControl nyCFFX6wgqAqZwX68fb3()
	{
		return B3GSPj6wSXqXdLO79WVL;
	}
}
