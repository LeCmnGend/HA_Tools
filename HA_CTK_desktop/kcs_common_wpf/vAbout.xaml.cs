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
using kcs_common;

namespace kcs_common_wpf;

[DesignerGenerated]
public partial class vAbout : Window, IComponentConnector
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("borMain")]
	private Border rlICdDlMRo;

	[CompilerGenerated]
	[AccessedThroughProperty("lblForm_Title")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private TextBlock QExCxZhMO8;

	[AccessedThroughProperty("lblSoftName")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock fYZCbXgAdl;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblSoftFullName")]
	private TextBlock yDtC2cATOa;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lblVersion")]
	private TextBlock p91C3Ln9BE;

	[AccessedThroughProperty("lblLisenceMode")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock JN8CayFnmH;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("stpExpdate")]
	private StackPanel gUQCChkNAS;

	[AccessedThroughProperty("lblExpdate")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private TextBlock yV2CGaQdss;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lblAuthor")]
	private TextBlock yqSCRlZkm1;

	private bool FALCLNb9Xr;

	internal static vAbout GVv1Yv6zalRV2cNUcGIl;

	internal virtual Border HA_LEGACY_borMain
	{
		[CompilerGenerated]
		get
		{
			return rlICdDlMRo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			rlICdDlMRo = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblForm_Title
	{
		[CompilerGenerated]
		get
		{
			return QExCxZhMO8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			QExCxZhMO8 = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblSoftName
	{
		[CompilerGenerated]
		get
		{
			return fYZCbXgAdl;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			fYZCbXgAdl = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblSoftFullName
	{
		[CompilerGenerated]
		get
		{
			return yDtC2cATOa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			yDtC2cATOa = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblVersion
	{
		[CompilerGenerated]
		get
		{
			return p91C3Ln9BE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			p91C3Ln9BE = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblLisenceMode
	{
		[CompilerGenerated]
		get
		{
			return JN8CayFnmH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			JN8CayFnmH = value;
		}
	}

	internal virtual StackPanel HA_LEGACY_stpExpdate
	{
		[CompilerGenerated]
		get
		{
			return gUQCChkNAS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			gUQCChkNAS = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblExpdate
	{
		[CompilerGenerated]
		get
		{
			return yV2CGaQdss;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			yV2CGaQdss = value;
		}
	}

	internal virtual TextBlock HA_LEGACY_lblAuthor
	{
		[CompilerGenerated]
		get
		{
			return yqSCRlZkm1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			yqSCRlZkm1 = value;
		}
	}

	public vAbout()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void xqiCQOJMq2(object P_0, MouseButtonEventArgs P_1)
	{
		if (P_1.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void OBECpaxy4l(object P_0, RoutedEventArgs P_1)
	{
		DialogResult = true;
	}

	private void Ex9CIrcuWj(object P_0, RoutedEventArgs P_1)
	{
		try
		{
			Process.Start(clsSYS_VAR.SYS_SERVER_NAME);
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	private void og3CsMs5R0(object P_0, RoutedEventArgs P_1)
	{
		try
		{
			Process.Start(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(35108));
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ProjectData.ClearProjectError();
		}
	}

	static vAbout()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool Vv4Rro6zCeupRXgGFIkK()
	{
		return GVv1Yv6zalRV2cNUcGIl == null;
	}

	internal static vAbout kFZJNW6zGLtMegmJ26eD()
	{
		return GVv1Yv6zalRV2cNUcGIl;
	}
}
