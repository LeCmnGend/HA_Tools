using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

[DesignerGenerated]
public class frmSelect_CheckList : Form
{
	private IContainer iContainerField_0855;

	[AccessedThroughProperty("butOk")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button UeAYOLTFsf;

	[AccessedThroughProperty("butCancel")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button buttonField_0856;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("GroupBox1")]
	private GroupBox groupBoxField_0857;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[AccessedThroughProperty("butCOMB_Clear")]
	private Button buttonField_0858;

	[AccessedThroughProperty("butCOMB_All")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button buttonField_0859;

	[AccessedThroughProperty("lstCOMB")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private CheckedListBox checkedListBoxField_0860;

	private static frmSelect_CheckList O5a33B6eoe74mSqGPNPy;

	internal virtual Button butOk
	{
		[CompilerGenerated]
		get
		{
			return UeAYOLTFsf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = generatedMethod_0862;
			Button button = UeAYOLTFsf;
			if (button != null)
			{
				button.Click -= value2;
			}
			UeAYOLTFsf = value;
			button = UeAYOLTFsf;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button butCancel
	{
		[CompilerGenerated]
		get
		{
			return buttonField_0856;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = generatedMethod_0861;
			Button button = buttonField_0856;
			if (button != null)
			{
				button.Click -= value2;
			}
			buttonField_0856 = value;
			button = buttonField_0856;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual GroupBox GroupBox1
	{
		[CompilerGenerated]
		get
		{
			return groupBoxField_0857;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			groupBoxField_0857 = value;
		}
	}

	internal virtual Button butCOMB_Clear
	{
		[CompilerGenerated]
		get
		{
			return buttonField_0858;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = ybHYHUPX6q;
			Button button = buttonField_0858;
			if (button != null)
			{
				button.Click -= value2;
			}
			buttonField_0858 = value;
			button = buttonField_0858;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button butCOMB_All
	{
		[CompilerGenerated]
		get
		{
			return buttonField_0859;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = generatedMethod_0863;
			Button button = buttonField_0859;
			if (button != null)
			{
				button.Click -= value2;
			}
			buttonField_0859 = value;
			button = buttonField_0859;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual CheckedListBox lstCOMB
	{
		[CompilerGenerated]
		get
		{
			return checkedListBoxField_0860;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			checkedListBoxField_0860 = value;
		}
	}

	public frmSelect_CheckList()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		tyvWzWrfks();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && iContainerField_0855 != null)
			{
				iContainerField_0855.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void tyvWzWrfks()
	{
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmSelect_CheckList));
		butOk = new Button();
		butCancel = new Button();
		GroupBox1 = new GroupBox();
		butCOMB_Clear = new Button();
		butCOMB_All = new Button();
		lstCOMB = new CheckedListBox();
		GroupBox1.SuspendLayout();
		SuspendLayout();
		butOk.BackColor = Color.White;
		butOk.FlatStyle = FlatStyle.Flat;
		butOk.Image = (Image)componentResourceManager.GetObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30132));
		butOk.ImageAlign = ContentAlignment.MiddleLeft;
		butOk.Location = new Point(252, 133);
		butOk.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13514);
		butOk.Size = new Size(98, 42);
		butOk.TabIndex = 0;
		butOk.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30158);
		butOk.TextAlign = ContentAlignment.MiddleRight;
		butOk.UseVisualStyleBackColor = false;
		butCancel.FlatStyle = FlatStyle.Flat;
		butCancel.Image = (Image)componentResourceManager.GetObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30182));
		butCancel.ImageAlign = ContentAlignment.MiddleLeft;
		butCancel.Location = new Point(252, 181);
		butCancel.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30216);
		butCancel.Size = new Size(98, 42);
		butCancel.TabIndex = 0;
		butCancel.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30238);
		butCancel.TextAlign = ContentAlignment.MiddleRight;
		butCancel.UseVisualStyleBackColor = true;
		GroupBox1.Controls.Add(butCOMB_Clear);
		GroupBox1.Controls.Add(butCOMB_All);
		GroupBox1.Controls.Add(lstCOMB);
		GroupBox1.Location = new Point(10, 12);
		GroupBox1.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30254);
		GroupBox1.Size = new Size(236, 322);
		GroupBox1.TabIndex = 1;
		GroupBox1.TabStop = false;
		butCOMB_Clear.FlatStyle = FlatStyle.Flat;
		butCOMB_Clear.Location = new Point(61, 287);
		butCOMB_Clear.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30276);
		butCOMB_Clear.Size = new Size(51, 25);
		butCOMB_Clear.TabIndex = 12;
		butCOMB_Clear.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30306);
		butCOMB_Clear.UseVisualStyleBackColor = true;
		butCOMB_All.FlatStyle = FlatStyle.Flat;
		butCOMB_All.Location = new Point(9, 287);
		butCOMB_All.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30320);
		butCOMB_All.Size = new Size(51, 25);
		butCOMB_All.TabIndex = 11;
		butCOMB_All.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30346);
		butCOMB_All.UseVisualStyleBackColor = true;
		lstCOMB.CheckOnClick = true;
		lstCOMB.FormattingEnabled = true;
		lstCOMB.Location = new Point(9, 16);
		lstCOMB.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30356);
		lstCOMB.Size = new Size(221, 260);
		lstCOMB.TabIndex = 10;
		AutoScaleDimensions = new SizeF(7f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(362, 342);
		Controls.Add(GroupBox1);
		Controls.Add(butCancel);
		Controls.Add(butOk);
		Font = new Font(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13696), 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		FormBorderStyle = FormBorderStyle.FixedSingle;
		Icon = (Icon)componentResourceManager.GetObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13740));
		MaximizeBox = false;
		Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30374);
		StartPosition = FormStartPosition.CenterScreen;
		Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30416);
		GroupBox1.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	public bool Check_Input()
	{
		if (lstCOMB.CheckedItems.Count != 0)
		{
			return true;
		}
		clsFunc.MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30448));
		return false;
	}

	private void generatedMethod_0861(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		Close();
	}

	private void generatedMethod_0862(object sender, EventArgs e)
	{
		if (!Check_Input())
		{
			return;
		}
		clsSYS_VAR.SYS_Dialog_Result_Array_1.Clear();
		foreach (object checkedItem in lstCOMB.CheckedItems)
		{
			string value = Conversions.ToString(checkedItem);
			clsSYS_VAR.SYS_Dialog_Result_Array_1.Add(value);
		}
		DialogResult = DialogResult.OK;
		Close();
	}

	private void generatedMethod_0863(object sender, EventArgs e)
	{
		clsFunc.Form_CheckList_CheckAll(lstCOMB);
	}

	private void ybHYHUPX6q(object sender, EventArgs e)
	{
		clsFunc.Form_CheckList_UnCheckAll(lstCOMB);
	}

	static frmSelect_CheckList()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool EAaHtv6efJbKmXd2h27h()
	{
		return O5a33B6eoe74mSqGPNPy == null;
	}

	internal static frmSelect_CheckList GWwufh6euaCKIXVcM3O9()
	{
		return O5a33B6eoe74mSqGPNPy;
	}
}
