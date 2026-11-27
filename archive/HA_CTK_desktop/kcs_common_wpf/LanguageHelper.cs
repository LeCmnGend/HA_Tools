using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Windows;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;
using kcs_common;

namespace kcs_common_wpf;

public class LanguageHelper
{
	private static LanguageHelper vqs6HY6zN0y6U8PY4B4c;

	public LanguageHelper()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static void ApplyLanguage(clsSYS_TYPE.ENUM_Language langCode)
	{
		string uriString = "";
		switch (langCode)
		{
		case clsSYS_TYPE.ENUM_Language.English:
			uriString = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34594);
			break;
		case clsSYS_TYPE.ENUM_Language.Vietnamese:
			uriString = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34758);
			break;
		}
		ResourceDictionary resourceDictionary = new ResourceDictionary
		{
			Source = new Uri(uriString.Replace("/CTK;component/", "/HA_CTK;component/"))
		};
		IDictionaryEnumerator enumerator = resourceDictionary.GetEnumerator();
		while (enumerator.MoveNext())
		{
			object objectValue = RuntimeHelpers.GetObjectValue(enumerator.Current);
			if (!Application.Current.Resources.Contains(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34922), new object[0], null, null, null))))
			{
				Application.Current.Resources.Add(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34922), new object[0], null, null, null)), RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null)));
			}
			else
			{
				Application.Current.Resources[RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34922), new object[0], null, null, null))] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null));
			}
		}
		clsSYS_VAR.SYS_Language = langCode;
	}

	public static void ApplyLanguage_Local(clsSYS_TYPE.ENUM_Language langCode, FrameworkElement target)
	{
		string uriString = "";
		switch (langCode)
		{
		case clsSYS_TYPE.ENUM_Language.English:
			uriString = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34594);
			break;
		case clsSYS_TYPE.ENUM_Language.Vietnamese:
			uriString = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34758);
			break;
		}
		ResourceDictionary resourceDictionary = new ResourceDictionary
		{
			Source = new Uri(uriString.Replace("/CTK;component/", "/HA_CTK;component/"))
		};
		IDictionaryEnumerator enumerator = resourceDictionary.GetEnumerator();
		while (enumerator.MoveNext())
		{
			object objectValue = RuntimeHelpers.GetObjectValue(enumerator.Current);
			bool flag = false;
			foreach (ResourceDictionary mergedDictionary in target.Resources.MergedDictionaries)
			{
				if (mergedDictionary.Contains(RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34922), new object[0], null, null, null))))
				{
					mergedDictionary[RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34922), new object[0], null, null, null))] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null));
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				target.Resources.MergedDictionaries[0][RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(34922), new object[0], null, null, null))] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(objectValue, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21396), new object[0], null, null, null));
			}
		}
		clsSYS_VAR.SYS_Language = langCode;
	}

	static LanguageHelper()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool ioYfpa6z0ITFe6HU6WGP()
	{
		return vqs6HY6zN0y6U8PY4B4c == null;
	}

	internal static LanguageHelper G4PQNE6zPPyFmYvOwrhw()
	{
		return vqs6HY6zN0y6U8PY4B4c;
	}
}
