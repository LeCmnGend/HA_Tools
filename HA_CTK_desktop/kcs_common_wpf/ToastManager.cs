using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class ToastManager
{
	public enum ENUM_ToastType
	{
		Info,
		Success,
		Warning,
		Error
	}

	private static Dictionary<Window, Grid> LeEawg1c9c;

	private static Dictionary<Window, StackPanel> x1Nazy1IT9;

	private static ToastManager Pt2hMn6zvk3mdLwhvGts;

	static ToastManager()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		LeEawg1c9c = new Dictionary<Window, Grid>();
		x1Nazy1IT9 = new Dictionary<Window, StackPanel>();
	}

	public ToastManager()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void Show(Window window, string message, ENUM_ToastType type = ENUM_ToastType.Info, int offsetY = 0, int durationSeconds = 3, Action onClosed = null)
	{
		Grid grid = qL6arhas6I(window);
		ctrToastControl ctrToastControl2 = new ctrToastControl();
		ctrToastControl2.HorizontalAlignment = HorizontalAlignment.Right;
		ctrToastControl2.Margin = new Thickness(0.0, offsetY, 0.0, 0.0);
		if (!x1Nazy1IT9.TryGetValue(window, out var value))
		{
			value = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Right,
				Margin = new Thickness(0.0, 5.0, 5.0, 0.0)
			};
			grid.Children.Add(value);
			x1Nazy1IT9[window] = value;
		}
		value.Children.Add(ctrToastControl2);
		ctrToastControl2.Show(message, (int)type, (ENUM_ToastType)durationSeconds, onClosed);
	}

	private static Grid qL6arhas6I(object P_0)
	{
		if (!LeEawg1c9c.ContainsKey((Window)P_0))
		{
			UIElement uIElement = ((ContentControl)P_0).Content as UIElement;
			((ContentControl)P_0).Content = null;
			Grid grid = new Grid();
			if (uIElement != null)
			{
				grid.Children.Add(uIElement);
			}
			((ContentControl)P_0).Content = grid;
			LeEawg1c9c[(Window)P_0] = grid;
			return grid;
		}
		return LeEawg1c9c[(Window)P_0];
	}

	internal static bool bhdsWw6zDP4InjvpC5nC()
	{
		return Pt2hMn6zvk3mdLwhvGts == null;
	}

	internal static ToastManager gp5Lbi6zZqC41IrCvAlB()
	{
		return Pt2hMn6zvk3mdLwhvGts;
	}
}
