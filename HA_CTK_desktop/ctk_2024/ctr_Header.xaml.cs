using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using Microsoft.VisualBasic.CompilerServices;
using GeneratedNamespace_0022;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using jsdd47852XHIEkOFhAq;

namespace ctk_2024;

[DesignerGenerated]
public partial class ctr_Header : UserControl, IComponentConnector
{
	public int ID;

	[CompilerGenerated]
	[AccessedThroughProperty("ctr_HeaderStyle")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Border borderField_0016;

	[AccessedThroughProperty("lb_caukien")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Label labelField_0017;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_SL_caukien")]
	[CompilerGenerated]
	private Label R6Qhovxpi;

	private bool booleanField_0018;

	private static ctr_Header GIvs0B6jHTby3Gp98dj2;

	internal virtual Border HA_LEGACY_ctr_HeaderStyle
	{
		[CompilerGenerated]
		get
		{
			return borderField_0016;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_0016 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_caukien
	{
		[CompilerGenerated]
		get
		{
			return labelField_0017;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0017 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_SL_caukien
	{
		[CompilerGenerated]
		get
		{
			return R6Qhovxpi;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			R6Qhovxpi = value;
		}
	}

	public ctr_Header()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		InitializeComponent();
	}

	private void AFPgdqc7W(object sender, MouseButtonEventArgs e)
	{
		foreach (UIElement child in ((frmMain)GeneratedType_0011.MainFormInstance).Stack_ThongKe.Children)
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
		GeneratedType_0011.SelectedTkIndex = ID;
		ctr_HeaderStyle.Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 45, 140, 204));
		GeneratedType_0009.JnZ8nJpsoZ();
	}

	public void Deselect()
	{
		ctr_HeaderStyle.Background = new SolidColorBrush(Color.FromArgb(byte.MaxValue, 37, 130, 13));
	}

	static ctr_Header()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool q28K756j85liMcFeScF6()
	{
		return GIvs0B6jHTby3Gp98dj2 == null;
	}

	internal static ctr_Header EQ2D5g6jORLK0k91sNFB()
	{
		return GIvs0B6jHTby3Gp98dj2;
	}
}
