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
public partial class ctr_Body : UserControl, IComponentConnector
{
	public int ID;

	private int int32Field_0009;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("ctr_BodyStyle")]
	[CompilerGenerated]
	private Border borderField_0010;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_stt")]
	private Label labelField_0011;

	[AccessedThroughProperty("img_steel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Image XGOGNJSax;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lb_phi")]
	private Label labelField_0012;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("lb_chieudai")]
	[CompilerGenerated]
	private Label pi4LBJAQ1;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("lb_SL")]
	private Label labelField_0013;

	private bool booleanField_0014;

	private static ctr_Body GvdhRU6jT8ihf9Kvy1q6;

	internal virtual Border HA_LEGACY_ctr_BodyStyle
	{
		[CompilerGenerated]
		get
		{
			return borderField_0010;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			borderField_0010 = value;
		}
	}

	internal virtual Label HA_LEGACY_lb_stt
	{
		[CompilerGenerated]
		get
		{
			return labelField_0011;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0011 = value;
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
			return labelField_0012;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0012 = value;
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
			return labelField_0013;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			labelField_0013 = value;
		}
	}

	public ctr_Body()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		int32Field_0009 = 0;
		InitializeComponent();
	}

	private void generatedMethod_0015(object sender, MouseButtonEventArgs e)
	{
		if (!GeneratedType_0011.Nxm8t9Zj2G)
		{
			GeneratedType_0011.SelectedTkIndexes.Clear();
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
			ctr_BodyStyle.Background = new SolidColorBrush(Colors.LightGreen);
			GeneratedType_0011.SelectedTkIndexes.Add(GeneratedType_0011.SelectedTkIndex);
		}
		else
		{
			checked
			{
				int32Field_0009++;
				GeneratedType_0011.SelectedTkIndex = ID;
			}
			if (int32Field_0009 % 2 == 1)
			{
				ctr_BodyStyle.Background = new SolidColorBrush(Colors.LightGreen);
				GeneratedType_0011.SelectedTkIndexes.Add(GeneratedType_0011.SelectedTkIndex);
			}
			else
			{
				ctr_BodyStyle.Background = new SolidColorBrush(Colors.White);
				GeneratedType_0011.SelectedTkIndexes.Remove(GeneratedType_0011.SelectedTkIndex);
			}
		}
		GeneratedType_0009.JnZ8nJpsoZ();
	}

	public void Deselect()
	{
		ctr_BodyStyle.Background = new SolidColorBrush(Colors.White);
		GeneratedType_0011.SelectedTkIndexes.Remove(GeneratedType_0011.SelectedTkIndex);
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
