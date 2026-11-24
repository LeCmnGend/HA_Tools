using System.Collections.ObjectModel;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common_wpf;

public class MainViewModel
{
	public static MainViewModel vmMain;

	private ObservableCollection<mdUserList> tfPCTyQYdv;

	private ObservableCollection<mdUserList> observableCollectionField_1102;

	private ObservableCollection<string> observableCollectionField_1103;

	private ObservableCollection<mdSoftVersions> observableCollectionField_1104;

	private static MainViewModel cIL0qF6zKYy1QuYoN3vd;

	public ObservableCollection<mdUserList> User_SearchList
	{
		get
		{
			return tfPCTyQYdv;
		}
		set
		{
			tfPCTyQYdv = value;
		}
	}

	public ObservableCollection<mdUserList> User_SelectedList
	{
		get
		{
			return observableCollectionField_1102;
		}
		set
		{
			observableCollectionField_1102 = value;
		}
	}

	public ObservableCollection<string> List_Of_String
	{
		get
		{
			return observableCollectionField_1103;
		}
		set
		{
			observableCollectionField_1103 = value;
		}
	}

	public ObservableCollection<mdSoftVersions> Soft_Versions
	{
		get
		{
			return observableCollectionField_1104;
		}
		set
		{
			observableCollectionField_1104 = value;
		}
	}

	static MainViewModel()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		vmMain = new MainViewModel();
	}

	public MainViewModel()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

		User_SearchList = new ObservableCollection<mdUserList>();
		User_SelectedList = new ObservableCollection<mdUserList>();
		List_Of_String = new ObservableCollection<string>();
		Soft_Versions = new ObservableCollection<mdSoftVersions>();
	}

	internal static bool lP3HZu6z5Ay4uRS7yLZW()
	{
		return cIL0qF6zKYy1QuYoN3vd == null;
	}

	internal static MainViewModel hs0n7j6zm84CVHWtvIge()
	{
		return cIL0qF6zKYy1QuYoN3vd;
	}
}
