using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.VisualBasic.CompilerServices;
using S8e5HV833C9kZVGBrWI;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using jsdd47852XHIEkOFhAq;

namespace ctk_2024;

[DesignerGenerated]
public partial class ctr_Body : UserControl, IComponentConnector
{
	public int ID;

	private int NgX3yyd6v;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ctr_BodyStyle")]
	[CompilerGenerated]
	private Border gcTapXJsB;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_stt")]
	private Label e6JCtSuCK;

	[AccessedThroughProperty("img_steel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Image XGOGNJSax;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lb_phi")]
	private Label tDuRm0f3L;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_chieudai")]
	[CompilerGenerated]
	private Label pi4LBJAQ1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lb_SL")]
	private Label I9wSMPkwl;

	private bool p7cVFtfyA;

	private static ctr_Body GvdhRU6jT8ihf9Kvy1q6;

	internal virtual Border HA_LEGACY_ctr_BodyStyle
	{
		[CompilerGenerated]
		get
		{
			return gcTapXJsB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			gcTapXJsB = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_stt
	{
		[CompilerGenerated]
		get
		{
			return e6JCtSuCK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			e6JCtSuCK = value;
		}
	}

	internal virtual Image HA_LEGACY_img_steel
	{
		[CompilerGenerated]
		get
		{
			return XGOGNJSax;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			XGOGNJSax = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_phi
	{
		[CompilerGenerated]
		get
		{
			return tDuRm0f3L;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			tDuRm0f3L = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_chieudai
	{
		[CompilerGenerated]
		get
		{
			return pi4LBJAQ1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			pi4LBJAQ1 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_SL
	{
		[CompilerGenerated]
		get
		{
			return I9wSMPkwl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			I9wSMPkwl = value;
		}
	}

	public ctr_Body()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		NgX3yyd6v = 0;
		InitializeComponent();
	}

	private void sWT2oLLOM(object P_0, MouseButtonEventArgs P_1)
	{
		if (!JQZITo82hxLwcFvVeUA.Nxm8t9Zj2G)
		{
			JQZITo82hxLwcFvVeUA.SelectedTkIndexes.Clear();
			foreach (UIElement child in ((frmMain)JQZITo82hxLwcFvVeUA.MainFormInstance).Stack_ThongKe.Children)
			{
				if (child is UserControl userControl)
				{
					if (userControl is ctr_Body ctr_Body2)
					{
						ctr_Body2.Deselect();
					}
					if (userControl is ctr_Header ctr_Header2)
					{
						ctr_Header2.Deselect();
					}
				}
			}
			JQZITo82hxLwcFvVeUA.SelectedTkIndex = ID;
			ctr_BodyStyle.Background = new SolidColorBrush(Colors.LightGreen);
			JQZITo82hxLwcFvVeUA.SelectedTkIndexes.Add(JQZITo82hxLwcFvVeUA.SelectedTkIndex);
		}
		else
		{
			checked
			{
				NgX3yyd6v++;
				JQZITo82hxLwcFvVeUA.SelectedTkIndex = ID;
			}
			if (NgX3yyd6v % 2 == 1)
			{
				ctr_BodyStyle.Background = new SolidColorBrush(Colors.LightGreen);
				JQZITo82hxLwcFvVeUA.SelectedTkIndexes.Add(JQZITo82hxLwcFvVeUA.SelectedTkIndex);
			}
			else
			{
				ctr_BodyStyle.Background = new SolidColorBrush(Colors.White);
				JQZITo82hxLwcFvVeUA.SelectedTkIndexes.Remove(JQZITo82hxLwcFvVeUA.SelectedTkIndex);
			}
		}
		gmAoJ48KRWcxGBGbh0c.JnZ8nJpsoZ();
	}

	public void Deselect()
	{
		ctr_BodyStyle.Background = new SolidColorBrush(Colors.White);
		JQZITo82hxLwcFvVeUA.SelectedTkIndexes.Remove(JQZITo82hxLwcFvVeUA.SelectedTkIndex);
	}

	static ctr_Body()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool ToXRgk6j6vodCoUbeEOV()
	{
		return GvdhRU6jT8ihf9Kvy1q6 == null;
	}

	internal static ctr_Body j4FZVR6j71RX8lAqEH2i()
	{
		return GvdhRU6jT8ihf9Kvy1q6;
	}
}
