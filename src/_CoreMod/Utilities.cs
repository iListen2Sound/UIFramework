using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using System.Text.RegularExpressions;

namespace UIFramework;

public static class Utilities
{

	internal static Dictionary<string, AssetBundle> LoadedBundles = new();
	public static string[] EmbeddedResources => typeof(Utilities).Assembly.GetManifestResourceNames();
	public static byte[] LoadEmbeddedResource(string resourcePath)
	{
		Stream resourceStream = typeof(Utilities).Assembly.GetManifestResourceStream(resourcePath);
		using (MemoryStream ms = new())
		{
			resourceStream.CopyTo(ms);
			return ms.ToArray();
		}
	}
	public static AssetBundle GetBundleFromEmbeddedResource(string resourcePath)
	{
		AssetBundle bundle;
		if (LoadedBundles.TryGetValue(resourcePath, out bundle))
		{
			return bundle;
		}

		bundle = AssetBundle.LoadFromMemory(Utilities.LoadEmbeddedResource(resourcePath));
		LoadedBundles.Add(resourcePath, bundle);
		return bundle;
	}

	public static string SanitizeName(string Input)
	{
		string pattern = @"<[^>]*>";
		return Regex.Replace(Input, pattern, string.Empty);
	}


}