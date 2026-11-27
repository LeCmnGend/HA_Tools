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

	private static Dictionary<Window, Grid> dictionaryField_1099;

	private static Dictionary<Window, StackPanel> dictionaryField_1100;

	private static ToastManager Pt2hMn6zvk3mdLwhvGts;

	static ToastManager()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		dictionaryField_1099 = new Dictionary<Window, Grid>();
		dictionaryField_1100 = new Dictionary<Window, StackPanel>();
	}

	public ToastManager()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void Show(Window window, string message, ENUM_ToastType type = ENUM_ToastType.Info, int offsetY = 0, int durationSeconds = 3, Action onClosed = null)
	{
		Grid grid = generatedMethod_1101(window);
		ctrToastControl ctrToastControl2 = new ctrToastControl();
		ctrToastControl2.HorizontalAlignment = HorizontalAlignment.Right;
		ctrToastControl2.Margin = new Thickness(0.0, offsetY, 0.0, 0.0);
		if (!dictionaryField_1100.TryGetValue(window, out var value))
		{
			value = new StackPanel
			{
				VerticalAlignment = VerticalAlignment.Top,
				HorizontalAlignment = HorizontalAlignment.Right,
				Margin = new Thickness(0.0, 5.0, 5.0, 0.0)
			};
			grid.Children.Add(value);
			dictionaryField_1100[window] = value;
		}
		value.Children.Add(ctrToastControl2);
		ctrToastControl2.Show(message, (int)type, (ENUM_ToastType)durationSeconds, onClosed);
	}

	private static Grid generatedMethod_1101(object P_0)
	{
		if (!dictionaryField_1099.ContainsKey((Window)P_0))
		{
			UIElement uIElement = ((ContentControl)P_0).Content as UIElement;
			((ContentControl)P_0).Content = null;
			Grid grid = new Grid();
			if (uIElement != null)
			{
				grid.Children.Add(uIElement);
			}
			((ContentControl)P_0).Content = grid;
			dictionaryField_1099[(Window)P_0] = grid;
			return grid;
		}
		return dictionaryField_1099[(Window)P_0];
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
