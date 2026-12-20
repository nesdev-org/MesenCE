using Avalonia.Media;
using SkiaSharp;
using System;

namespace Mesen.Utilities;

public static class FontHelper
{
	private static bool IsUsableFont(string? familyName)
	{
		if(string.IsNullOrWhiteSpace(familyName)) {
			return false;
		}

		try {
			//Avalonia can't load a font without cmap data, exclude them
			uint cmapTableTag = ('c' << 24) | ('m' << 16) | ('a' << 8) | 'p';
			using SKTypeface? typeface = SKFontManager.Default.MatchFamily(familyName);
			return typeface != null && typeface.GetTableSize(cmapTableTag) > 0;
		} catch {
			return false;
		}
	}

	public static FontManagerOptions? GetFontManagerOptions()
	{
		//On Linux, make sure the default/fallback font can be loaded
		if(!OperatingSystem.IsLinux()) {
			return null;
		}

		try {
			if(IsUsableFont(SKTypeface.Default.FamilyName)) {
				return null;
			}

			foreach(string name in new string[] { "FreeSans", "DejaVu Sans", "Noto Sans", "Liberation Sans" }) {
				if(IsUsableFont(name)) {
					return new FontManagerOptions() { DefaultFamilyName = name };
				}
			}

			foreach(string name in SKFontManager.Default.GetFontFamilies()) {
				if(IsUsableFont(name)) {
					return new FontManagerOptions() { DefaultFamilyName = name };
				}
			}
		} catch { }

		return null;
	}
}
