using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace ctk_common;

[DesignerGenerated]
public partial class ctr_Body : UserControl, IComponentConnector
{
	public delegate void Control_MouseDoubleClickEventHandler(object sender, int id);

	public int ID;

	private int ymXyuYSRcG;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Control_MouseDoubleClickEventHandler BwcyAIhTpv;

	[AccessedThroughProperty("ctr_BodyStyle")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Border GMbyM9gHJW;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_stt")]
	private Label bORyJL0uDv;

	[AccessedThroughProperty("img_steel")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Image o16yr38rkP;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_phi")]
	private Label Nf3ywJMP6G;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lb_chieudai")]
	private Label bPyyz7yA7E;

	[AccessedThroughProperty("lb_SL")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Label FVxFT4QZL2;

	private bool EJeF6soO0U;

	private static ctr_Body db7SCx6hCBsViOE9gE57;

	internal virtual Border HA_LEGACY_ctr_BodyStyle
	{
		[CompilerGenerated]
		get
		{
			return GMbyM9gHJW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			GMbyM9gHJW = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_stt
	{
		[CompilerGenerated]
		get
		{
			return bORyJL0uDv;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			bORyJL0uDv = value;
		}
	}

	internal virtual Image HA_LEGACY_img_steel
	{
		[CompilerGenerated]
		get
		{
			return o16yr38rkP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			o16yr38rkP = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_phi
	{
		[CompilerGenerated]
		get
		{
			return Nf3ywJMP6G;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			Nf3ywJMP6G = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_chieudai
	{
		[CompilerGenerated]
		get
		{
			return bPyyz7yA7E;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			bPyyz7yA7E = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_SL
	{
		[CompilerGenerated]
		get
		{
			return FVxFT4QZL2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			FVxFT4QZL2 = value;
		}
	}

	public event Control_MouseDoubleClickEventHandler Control_MouseDoubleClick
	{
		[CompilerGenerated]
		add
		{
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler = BwcyAIhTpv;
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler2;
			do
			{
				control_MouseDoubleClickEventHandler2 = control_MouseDoubleClickEventHandler;
				Control_MouseDoubleClickEventHandler value2 = (Control_MouseDoubleClickEventHandler)Delegate.Combine(control_MouseDoubleClickEventHandler2, value);
				control_MouseDoubleClickEventHandler = Interlocked.CompareExchange(ref BwcyAIhTpv, value2, control_MouseDoubleClickEventHandler2);
			}
			while ((object)control_MouseDoubleClickEventHandler != control_MouseDoubleClickEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler = BwcyAIhTpv;
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler2;
			do
			{
				control_MouseDoubleClickEventHandler2 = control_MouseDoubleClickEventHandler;
				Control_MouseDoubleClickEventHandler value2 = (Control_MouseDoubleClickEventHandler)Delegate.Remove(control_MouseDoubleClickEventHandler2, value);
				control_MouseDoubleClickEventHandler = Interlocked.CompareExchange(ref BwcyAIhTpv, value2, control_MouseDoubleClickEventHandler2);
			}
			while ((object)control_MouseDoubleClickEventHandler != control_MouseDoubleClickEventHandler2);
		}
	}

	public ctr_Body()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		ymXyuYSRcG = 0;
		InitializeComponent();
	}

	private void Body_MouseLeftButtonDown(object P_0, MouseButtonEventArgs P_1)
	{
	}

	public void Deselect()
	{
		ctr_BodyStyle.Background = new SolidColorBrush(Colors.White);
	}

	static ctr_Body()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool d37rP96hGpHg4HB4Sc1x()
	{
		return db7SCx6hCBsViOE9gE57 == null;
	}

	internal static ctr_Body ds02V66hRMEOSrQNOVFk()
	{
		return db7SCx6hCBsViOE9gE57;
	}
}
