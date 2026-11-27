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
public class frmSelect_Combo : Form
{
	private IContainer iContainerField_0864;

	[AccessedThroughProperty("butCancel")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Button qrXYPJTFoT;

	[AccessedThroughProperty("butOk")]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	private Button TXLYKet85R;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	[CompilerGenerated]
	[AccessedThroughProperty("grpInside")]
	private GroupBox groupBoxField_0865;

	[AccessedThroughProperty("cboSelect")]
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private ComboBox comboBoxField_0866;

	internal static frmSelect_Combo RtYj7L6eAmYqtnEWiRYM;

	internal virtual Button butCancel
	{
		[CompilerGenerated]
		get
		{
			return qrXYPJTFoT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = v0aYZxpxqc;
			Button button = qrXYPJTFoT;
			if (button != null)
			{
				button.Click -= value2;
			}
			qrXYPJTFoT = value;
			button = qrXYPJTFoT;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual Button butOk
	{
		[CompilerGenerated]
		get
		{
			return TXLYKet85R;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			EventHandler value2 = generatedMethod_0868;
			Button button = TXLYKet85R;
			if (button != null)
			{
				button.Click -= value2;
			}
			TXLYKet85R = value;
			button = TXLYKet85R;
			if (button != null)
			{
				button.Click += value2;
			}
		}
	}

	internal virtual GroupBox grpInside
	{
		[CompilerGenerated]
		get
		{
			return groupBoxField_0865;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			groupBoxField_0865 = value;
		}
	}

	internal virtual ComboBox cboSelect
	{
		[CompilerGenerated]
		get
		{
			return comboBoxField_0866;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[CompilerGenerated]
		set
		{
			comboBoxField_0866 = value;
		}
	}

	public frmSelect_Combo()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		generatedMethod_0867();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if (disposing && iContainerField_0864 != null)
			{
				iContainerField_0864.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void generatedMethod_0867()
	{
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmSelect_Combo));
		butCancel = new Button();
		butOk = new Button();
		grpInside = new GroupBox();
		cboSelect = new ComboBox();
		grpInside.SuspendLayout();
		SuspendLayout();
		butCancel.FlatStyle = FlatStyle.Flat;
		butCancel.Image = (Image)componentResourceManager.GetObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30182));
		butCancel.ImageAlign = ContentAlignment.MiddleLeft;
		butCancel.Location = new Point(193, 163);
		butCancel.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30216);
		butCancel.Size = new Size(98, 42);
		butCancel.TabIndex = 1;
		butCancel.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30238);
		butCancel.TextAlign = ContentAlignment.MiddleRight;
		butCancel.UseVisualStyleBackColor = true;
		butOk.BackColor = Color.White;
		butOk.FlatStyle = FlatStyle.Flat;
		butOk.Image = (Image)componentResourceManager.GetObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30132));
		butOk.ImageAlign = ContentAlignment.MiddleLeft;
		butOk.Location = new Point(89, 163);
		butOk.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13514);
		butOk.Size = new Size(98, 42);
		butOk.TabIndex = 2;
		butOk.Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30158);
		butOk.TextAlign = ContentAlignment.MiddleRight;
		butOk.UseVisualStyleBackColor = false;
		grpInside.Controls.Add(cboSelect);
		grpInside.Location = new Point(12, 12);
		grpInside.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30512);
		grpInside.Size = new Size(357, 138);
		grpInside.TabIndex = 3;
		grpInside.TabStop = false;
		cboSelect.DropDownStyle = ComboBoxStyle.DropDownList;
		cboSelect.FormattingEnabled = true;
		cboSelect.Location = new Point(25, 36);
		cboSelect.Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30534);
		cboSelect.Size = new Size(313, 23);
		cboSelect.TabIndex = 0;
		AutoScaleDimensions = new SizeF(7f, 15f);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(381, 214);
		Controls.Add(grpInside);
		Controls.Add(butCancel);
		Controls.Add(butOk);
		Font = new Font(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13696), 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		Icon = (Icon)componentResourceManager.GetObject(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(13740));
		Margin = new Padding(4, 3, 4, 3);
		Name = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30556);
		StartPosition = FormStartPosition.CenterScreen;
		Text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30590);
		grpInside.ResumeLayout(performLayout: false);
		ResumeLayout(performLayout: false);
	}

	private void v0aYZxpxqc(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
	}

	private void generatedMethod_0868(object sender, EventArgs e)
	{
		if (cboSelect.SelectedIndex >= 0)
		{
			clsSYS_VAR.SYS_Dialog_Result_String_1 = Conversions.ToString(cboSelect.SelectedItem);
			DialogResult = DialogResult.OK;
		}
		else
		{
			clsFunc.MsgBox_Error(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(30626));
		}
	}

	static frmSelect_Combo()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool FUSRcX6eMn4nai4CikDL()
	{
		return RtYj7L6eAmYqtnEWiRYM == null;
	}

	internal static frmSelect_Combo EydDcq6eJyHqfbQ255U3()
	{
		return RtYj7L6eAmYqtnEWiRYM;
	}
}
