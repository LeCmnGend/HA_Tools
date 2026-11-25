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

	private int int32Field_0237;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandlerField_0238;

	[AccessedThroughProperty("ctr_BodyStyle")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Border borderField_0239;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_stt")]
	private Label labelField_0240;

	[AccessedThroughProperty("img_steel")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Image imageField_0241;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_phi")]
	private Label labelField_0242;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lb_chieudai")]
	private Label labelField_0243;

	[AccessedThroughProperty("lb_SL")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Label labelField_0244;

	private bool booleanField_0245;

	private static ctr_Body db7SCx6hCBsViOE9gE57;

	internal virtual Border HA_LEGACY_ctr_BodyStyle
	{
		[CompilerGenerated]
		get
		{
			return borderField_0239;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_0239 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_stt
	{
		[CompilerGenerated]
		get
		{
			return labelField_0240;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0240 = value;
		}
	}

	internal virtual Image HA_LEGACY_img_steel
	{
		[CompilerGenerated]
		get
		{
			return imageField_0241;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			imageField_0241 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_phi
	{
		[CompilerGenerated]
		get
		{
			return labelField_0242;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0242 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_chieudai
	{
		[CompilerGenerated]
		get
		{
			return labelField_0243;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0243 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_SL
	{
		[CompilerGenerated]
		get
		{
			return labelField_0244;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0244 = value;
		}
	}

	public event Control_MouseDoubleClickEventHandler Control_MouseDoubleClick
	{
		[CompilerGenerated]
		add
		{
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler = control_MouseDoubleClickEventHandlerField_0238;
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler2;
			do
			{
				control_MouseDoubleClickEventHandler2 = control_MouseDoubleClickEventHandler;
				Control_MouseDoubleClickEventHandler value2 = (Control_MouseDoubleClickEventHandler)Delegate.Combine(control_MouseDoubleClickEventHandler2, value);
				control_MouseDoubleClickEventHandler = Interlocked.CompareExchange(ref control_MouseDoubleClickEventHandlerField_0238, value2, control_MouseDoubleClickEventHandler2);
			}
			while ((object)control_MouseDoubleClickEventHandler != control_MouseDoubleClickEventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler = control_MouseDoubleClickEventHandlerField_0238;
			Control_MouseDoubleClickEventHandler control_MouseDoubleClickEventHandler2;
			do
			{
				control_MouseDoubleClickEventHandler2 = control_MouseDoubleClickEventHandler;
				Control_MouseDoubleClickEventHandler value2 = (Control_MouseDoubleClickEventHandler)Delegate.Remove(control_MouseDoubleClickEventHandler2, value);
				control_MouseDoubleClickEventHandler = Interlocked.CompareExchange(ref control_MouseDoubleClickEventHandlerField_0238, value2, control_MouseDoubleClickEventHandler2);
			}
			while ((object)control_MouseDoubleClickEventHandler != control_MouseDoubleClickEventHandler2);
		}
	}

	public ctr_Body()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		int32Field_0237 = 0;
		InitializeComponent();
	}

	private void Body_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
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
