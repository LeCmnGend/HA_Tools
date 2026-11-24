using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using ctk_common;

namespace v7ZOVmlo7poK9ErYZcc;

[StandardModule]
internal sealed class XqF9IjlqPHaU6rQmj2u
{
	[CompilerGenerated]
	internal sealed class _Closure_0024__4_002D0
	{
		public string _0024VB_0024Local_text;

		public int _0024VB_0024Local_xValueMax;

		internal static _Closure_0024__4_002D0 QBxZoj6XfMZl2trcQWhQ;

		public _Closure_0024__4_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal void _Lambda_0024__0()
		{
			if (VBLlwmmtq3 != null)
			{
				((vExportStatus)VBLlwmmtq3).StatusTextBlock.Text = _0024VB_0024Local_text;
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.Maximum = _0024VB_0024Local_xValueMax;
			}
		}

		static _Closure_0024__4_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool Vnix9J6Xu0PpsBdq3aYt()
		{
			return QBxZoj6XfMZl2trcQWhQ == null;
		}

		internal static _Closure_0024__4_002D0 qoSSn36XAJadbdN5hamQ()
		{
			return QBxZoj6XfMZl2trcQWhQ;
		}
	}

	[CompilerGenerated]
	internal sealed class _Closure_0024__5_002D0
	{
		public double _0024VB_0024Local_percent;

		public string _0024VB_0024Local_xText;

		internal static _Closure_0024__5_002D0 cvUnpL6XMFmI8EvYFbL5;

		public _Closure_0024__5_002D0()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[SpecialName]
		internal void _Lambda_0024__0()
		{
			if (VBLlwmmtq3 != null)
			{
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.IsIndeterminate = false;
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.Value = _0024VB_0024Local_percent;
				((vExportStatus)VBLlwmmtq3).StatusTextBlock.Text = _0024VB_0024Local_xText;
			}
		}

		static _Closure_0024__5_002D0()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool iU3aAw6XJ3Otu1GIulx0()
		{
			return cvUnpL6XMFmI8EvYFbL5 == null;
		}

		internal static _Closure_0024__5_002D0 pLqFoX6XrAaGjZEGHXjg()
		{
			return cvUnpL6XMFmI8EvYFbL5;
		}
	}

	private static object wYXlJQbKBh;

	private static object Ff4lrrPOdm;

	private static object VBLlwmmtq3;

	private static object xktE1J6hWgAnSbkSW42y;

	public static void M1qlfn4JXJ()
	{
		if (VBLlwmmtq3 == null)
		{
			wYXlJQbKBh = new Thread([SpecialName] () =>
			{
				VBLlwmmtq3 = new vExportStatus();
				Ff4lrrPOdm = Dispatcher.CurrentDispatcher;
				((Window)VBLlwmmtq3).Show();
				Dispatcher.Run();
			});
			((Thread)wYXlJQbKBh).SetApartmentState(ApartmentState.STA);
			((Thread)wYXlJQbKBh).IsBackground = true;
			((Thread)wYXlJQbKBh).Start();
			while (Ff4lrrPOdm == null)
			{
				Thread.Sleep(10);
			}
		}
	}

	public static void SRkluD4cj3(object P_0, int P_1)
	{
		_Closure_0024__4_002D0 CS_0024_003C_003E8__locals4 = new _Closure_0024__4_002D0();
		CS_0024_003C_003E8__locals4._0024VB_0024Local_text = (string)P_0;
		CS_0024_003C_003E8__locals4._0024VB_0024Local_xValueMax = P_1;
		if (Ff4lrrPOdm == null)
		{
			return;
		}
		((Dispatcher)Ff4lrrPOdm).Invoke((Action)([SpecialName] () =>
		{
			if (VBLlwmmtq3 != null)
			{
				((vExportStatus)VBLlwmmtq3).StatusTextBlock.Text = CS_0024_003C_003E8__locals4._0024VB_0024Local_text;
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.Maximum = CS_0024_003C_003E8__locals4._0024VB_0024Local_xValueMax;
			}
		}));
	}

	public static void u29lA1cUW2(double P_0, object P_1)
	{
		_Closure_0024__5_002D0 CS_0024_003C_003E8__locals4 = new _Closure_0024__5_002D0();
		CS_0024_003C_003E8__locals4._0024VB_0024Local_percent = P_0;
		CS_0024_003C_003E8__locals4._0024VB_0024Local_xText = (string)P_1;
		if (Ff4lrrPOdm == null)
		{
			return;
		}
		((Dispatcher)Ff4lrrPOdm).Invoke((Action)([SpecialName] () =>
		{
			if (VBLlwmmtq3 != null)
			{
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.IsIndeterminate = false;
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.Value = CS_0024_003C_003E8__locals4._0024VB_0024Local_percent;
				((vExportStatus)VBLlwmmtq3).StatusTextBlock.Text = CS_0024_003C_003E8__locals4._0024VB_0024Local_xText;
			}
		}));
	}

	public static void M1llMcSyWd()
	{
		if (Ff4lrrPOdm == null)
		{
			return;
		}
		((Dispatcher)Ff4lrrPOdm).Invoke((Action)([SpecialName] () =>
		{
			if (VBLlwmmtq3 != null)
			{
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.IsIndeterminate = true;
			}
		}));
	}

	public static void Close()
	{
		if (Ff4lrrPOdm == null)
		{
			return;
		}
		((Dispatcher)Ff4lrrPOdm).Invoke((Action)([SpecialName] () =>
		{
			if (VBLlwmmtq3 != null)
			{
				((Window)VBLlwmmtq3).Close();
			}
		}));
		VBLlwmmtq3 = null;
		Ff4lrrPOdm = null;
		wYXlJQbKBh = null;
	}

	static XqF9IjlqPHaU6rQmj2u()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool oaoLLG6hYflILq5y1KsM()
	{
		return xktE1J6hWgAnSbkSW42y == null;
	}

	internal static XqF9IjlqPHaU6rQmj2u HKWMr66hnV13doMKLJ4H()
	{
		return (XqF9IjlqPHaU6rQmj2u)xktE1J6hWgAnSbkSW42y;
	}
}
