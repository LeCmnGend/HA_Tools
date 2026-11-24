using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using ctk_common;

namespace GeneratedNamespace_0072;

[StandardModule]
internal sealed class GeneratedType_0020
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

	private static object threadField_0209;

	private static object dispatcherField_0210;

	private static object VBLlwmmtq3;

	private static object xktE1J6hWgAnSbkSW42y;

	public static void M1qlfn4JXJ()
	{
		if (VBLlwmmtq3 == null)
		{
			threadField_0209 = new Thread([SpecialName] () =>
			{
				VBLlwmmtq3 = new vExportStatus();
				dispatcherField_0210 = Dispatcher.CurrentDispatcher;
				((Window)VBLlwmmtq3).Show();
				Dispatcher.Run();
			});
			((Thread)threadField_0209).SetApartmentState(ApartmentState.STA);
			((Thread)threadField_0209).IsBackground = true;
			((Thread)threadField_0209).Start();
			while (dispatcherField_0210 == null)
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
		if (dispatcherField_0210 == null)
		{
			return;
		}
		((Dispatcher)dispatcherField_0210).Invoke((Action)([SpecialName] () =>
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
		if (dispatcherField_0210 == null)
		{
			return;
		}
		((Dispatcher)dispatcherField_0210).Invoke((Action)([SpecialName] () =>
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
		if (dispatcherField_0210 == null)
		{
			return;
		}
		((Dispatcher)dispatcherField_0210).Invoke((Action)([SpecialName] () =>
		{
			if (VBLlwmmtq3 != null)
			{
				((vExportStatus)VBLlwmmtq3).ExportProgressBar.IsIndeterminate = true;
			}
		}));
	}

	public static void Close()
	{
		if (dispatcherField_0210 == null)
		{
			return;
		}
		((Dispatcher)dispatcherField_0210).Invoke((Action)([SpecialName] () =>
		{
			if (VBLlwmmtq3 != null)
			{
				((Window)VBLlwmmtq3).Close();
			}
		}));
		VBLlwmmtq3 = null;
		dispatcherField_0210 = null;
		threadField_0209 = null;
	}

	static GeneratedType_0020()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool oaoLLG6hYflILq5y1KsM()
	{
		return xktE1J6hWgAnSbkSW42y == null;
	}

	internal static GeneratedType_0020 HKWMr66hnV13doMKLJ4H()
	{
		return (GeneratedType_0020)xktE1J6hWgAnSbkSW42y;
	}
}
