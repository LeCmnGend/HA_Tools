using System;
using System.Runtime.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class clsProgressBar
{
	private vProgressBar vProgressBarField_0910;

	private decimal decimalField_0911;

	private decimal decimalField_0912;

	private string stringField_0913;

	private bool booleanField_0914;

	private static clsProgressBar Lrf8fk6wHQn3lh2jEgEE;

	public decimal Max_Value
	{
		get
		{
			return decimalField_0912;
		}
		set
		{
			decimalField_0912 = value;
			vProgressBarField_0910.Dispatcher.Invoke([SpecialName] () =>
			{
				vProgressBarField_0910.progressBar.Maximum = Convert.ToDouble(Max_Value);
			});
		}
	}

	public decimal Current_Value
	{
		get
		{
			return decimalField_0911;
		}
		set
		{
			decimalField_0911 = value;
			vProgressBarField_0910.Dispatcher.Invoke([SpecialName] () =>
			{
				vProgressBarField_0910.progressBar.Value = Convert.ToDouble(Current_Value);
			});
		}
	}

	public string Progress_Label
	{
		get
		{
			return stringField_0913;
		}
		set
		{
			stringField_0913 = value;
			vProgressBarField_0910.Dispatcher.Invoke([SpecialName] () =>
			{
				vProgressBarField_0910.lblProgress.Text = Progress_Label;
			});
		}
	}

	public bool IsIndeterminate
	{
		get
		{
			return booleanField_0914;
		}
		set
		{
			booleanField_0914 = value;
			vProgressBarField_0910.progressBar.IsIndeterminate = value;
		}
	}

	public clsProgressBar(string AppName = "Đang thực hiện")
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		vProgressBarField_0910 = new vProgressBar();
		vProgressBarField_0910.lblForm_Title.Text = AppName;
	}

	public void Show()
	{
		vProgressBarField_0910.Show();
	}

	public void Hide()
	{
		vProgressBarField_0910.Close();
	}

	static clsProgressBar()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool U8xNS66w858o98LwLLmg()
	{
		return Lrf8fk6wHQn3lh2jEgEE == null;
	}

	internal static clsProgressBar Rl8ULJ6wO9WVyVR8LhxR()
	{
		return Lrf8fk6wHQn3lh2jEgEE;
	}
}
