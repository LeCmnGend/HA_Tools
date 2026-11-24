using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace lv4WlsfORgoRF4o35HP;

[Obfuscation(Feature = "EZNRMERM", Exclude = false, StripAfterObfuscation = false)]
internal class rKkgW4f8YpdaXX4OmbV : ResourceManager
{
	private object laaf4yxqpN;

	private Type aIDflUZgLf;

	private object wobfyoD2ML;

	private static Dictionary<string, Assembly> pq8fFAaNCM;

	internal static object fyecT97yEyhEDEwARB8m;

	public rKkgW4f8YpdaXX4OmbV(string P_0, Assembly P_1) : base(P_0, P_1)
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		wobfyoD2ML = new Hashtable();
		try
		{
			aIDflUZgLf = P_1.GetType(P_0);
		}
		catch
		{
		}
	}

	static rKkgW4f8YpdaXX4OmbV()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		pq8fFAaNCM = new Dictionary<string, Assembly>();
		string text = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(42940);
		int num = 0;
		while (true)
		{
			Stream manifestResourceStream = typeof(rKkgW4f8YpdaXX4OmbV).Assembly.GetManifestResourceStream(text + num);
			num++;
			if (manifestResourceStream == null)
			{
				break;
			}
			BinaryReader binaryReader = new BinaryReader(manifestResourceStream);
			binaryReader.BaseStream.Position = 0L;
			byte[] array = new byte[manifestResourceStream.Length];
			binaryReader.Read(array, 0, array.Length);
			binaryReader.Close();
			try
			{
				Assembly assembly = Assembly.Load(array);
				string[] manifestResourceNames = assembly.GetManifestResourceNames();
				foreach (string key in manifestResourceNames)
				{
					pq8fFAaNCM[key] = assembly;
				}
			}
			catch
			{
			}
		}
	}

	protected override ResourceSet InternalGetResourceSet(CultureInfo P_0, bool P_1, bool P_2)
	{
		ResourceSet resourceSet = ((Hashtable)wobfyoD2ML)[(object)P_0] as ResourceSet;
		if (resourceSet == null)
		{
			string text = null;
			if (laaf4yxqpN == null)
			{
				laaf4yxqpN = ResourceManager.GetNeutralResourcesLanguage(MainAssembly);
			}
			if (laaf4yxqpN.Equals(P_0))
			{
				P_0 = CultureInfo.InvariantCulture;
			}
			text = GetResourceFileName(P_0);
			Stream manifestResourceStream = MainAssembly.GetManifestResourceStream(text);
			if (manifestResourceStream == null && aIDflUZgLf != null)
			{
				manifestResourceStream = MainAssembly.GetManifestResourceStream(aIDflUZgLf, text);
			}
			if (manifestResourceStream == null)
			{
				Assembly value = null;
				pq8fFAaNCM.TryGetValue(text, out value);
				if (value != null)
				{
					manifestResourceStream = value.GetManifestResourceStream(text);
					if (manifestResourceStream == null && aIDflUZgLf != null)
					{
						manifestResourceStream = value.GetManifestResourceStream(aIDflUZgLf, text);
					}
				}
			}
			if (manifestResourceStream != null)
			{
				resourceSet = new ResourceSet(manifestResourceStream);
				lock (wobfyoD2ML)
				{
					if (!(((Hashtable)wobfyoD2ML)[(object)P_0] is ResourceSet resourceSet2))
					{
						((Hashtable)wobfyoD2ML).Add((object)P_0, (object)resourceSet);
					}
					else if (!object.Equals(resourceSet2, resourceSet))
					{
						resourceSet.Dispose();
						resourceSet = resourceSet2;
					}
				}
			}
			else
			{
				resourceSet = base.InternalGetResourceSet(P_0, P_1, P_2);
			}
		}
		return resourceSet;
	}

	internal static bool AZTC9q7yinjgjxUxWyvK()
	{
		return fyecT97yEyhEDEwARB8m == null;
	}

	internal static rKkgW4f8YpdaXX4OmbV felwCr7yUW6suL2MEqxR()
	{
		return (rKkgW4f8YpdaXX4OmbV)fyecT97yEyhEDEwARB8m;
	}
}
