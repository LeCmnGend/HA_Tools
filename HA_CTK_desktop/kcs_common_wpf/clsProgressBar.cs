using System;
using System.Runtime.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class clsProgressBar
{
	private vProgressBar uN7bHWnccT;

	private decimal JoUb8WACpI;

	private decimal HjcbO5XiTT;

	private string AuOb4nnoLI;

	private bool w7BblQuVHa;

	private static clsProgressBar Lrf8fk6wHQn3lh2jEgEE;

	public decimal Max_Value
	{
		get
		{
			return HjcbO5XiTT;
		}
		set
		{
			HjcbO5XiTT = value;
			uN7bHWnccT.Dispatcher.Invoke([SpecialName] () =>
			{
				uN7bHWnccT.progressBar.Maximum = Convert.ToDouble(Max_Value);
			});
		}
	}

	public decimal Current_Value
	{
		get
		{
			return JoUb8WACpI;
		}
		set
		{
			JoUb8WACpI = value;
			uN7bHWnccT.Dispatcher.Invoke([SpecialName] () =>
			{
				uN7bHWnccT.progressBar.Value = Convert.ToDouble(Current_Value);
			});
		}
	}

	public string Progress_Label
	{
		get
		{
			return AuOb4nnoLI;
		}
		set
		{
			AuOb4nnoLI = value;
			uN7bHWnccT.Dispatcher.Invoke([SpecialName] () =>
			{
				uN7bHWnccT.lblProgress.Text = Progress_Label;
			});
		}
	}

	public bool IsIndeterminate
	{
		get
		{
			return w7BblQuVHa;
		}
		set
		{
			w7BblQuVHa = value;
			uN7bHWnccT.progressBar.IsIndeterminate = value;
		}
	}

	public clsProgressBar(string AppName = "Đang thực hiện")
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		uN7bHWnccT = new vProgressBar();
		uN7bHWnccT.lblForm_Title.Text = AppName;
	}

	public void Show()
	{
		uN7bHWnccT.Show();
	}

	public void Hide()
	{
		uN7bHWnccT.Close();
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
