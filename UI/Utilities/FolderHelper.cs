using Mesen.Config;
using Mesen.Interop;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesen.Utilities
{
	public static class FolderHelper
	{
		private static HashSet<string> _romExtensions = new HashSet<string>() {
			".sfc", ".smc", ".fig", ".swc", ".bs", ".st",
			".gb", ".gbc", ".gbx",
			".nes", ".unif", ".unf", ".fds", ".qd", ".studybox",
			".pce", ".sgx", ".cue",
			".sms", ".gg", ".sg", ".col",
			".gba",
			".ws", ".wsc", ".pc2"
		};

		public static bool IsRomFile(string path)
		{
			string ext = Path.GetExtension(path).ToLower();
			return _romExtensions.Contains(ext);
		}

		public static string GetConsoleName(string ext)
		{
			return ext.ToLowerInvariant() switch {
				".sfc" or ".smc" or ".fig" or ".swc" or ".bs" or ".st" => "SNES",
				".gb" or ".gbc" or ".gbx" => "Game Boy",
				".nes" or ".unif" or ".unf" or ".fds" or ".qd" or ".studybox" => "NES",
				".pce" or ".sgx" or ".cue" => "PC Engine",
				".sms" => "SMS",
				".gg" => "Game Gear",
				".sg" => "SG-1000",
				".col" => "ColecoVision",
				".gba" => "GBA",
				".ws" or ".wsc" or ".pc2" => "WonderSwan",
				_ => "Other"
			};
		}

		public static string GetGameFilePath(string folder, RomInfo romInfo, string fileExt)
		{
			string romName = romInfo.GetRomName(true);
			string path = Path.Combine(folder, GetConsoleName(Path.GetExtension(romName)), romName + fileExt);
			string oldPath = Path.Combine(folder, romInfo.GetRomName(false) + fileExt);

			if(!File.Exists(path) && File.Exists(oldPath)) {
				try {
					Directory.CreateDirectory(Path.GetDirectoryName(path)!);
					File.Move(oldPath, path);
				} catch {
					return oldPath;
				}
			}

			return path;
		}

		public static string GetSaveStatePath(RomInfo romInfo, int slot)
		{
			string romExt = Path.GetExtension(romInfo.GetRomName(true));
			string slotName = romInfo.GetRomName(false) + "_" + slot;
			string path = Path.Combine(ConfigManager.SaveStateFolder, GetConsoleName(romExt), slotName + romExt + "." + FileDialogHelper.MesenSaveStateExt);
			if(!File.Exists(path)) {
				string oldPath = Path.Combine(ConfigManager.SaveStateFolder, slotName + "." + FileDialogHelper.MesenSaveStateExt);
				if(File.Exists(oldPath)) {
					return oldPath;
				}
			}
			return path;
		}

		public static string GetRecentGamePath(RomInfo romInfo)
		{
			return Path.Combine(ConfigManager.RecentGamesFolder, romInfo.GetRomName(true) + ".rgd");
		}

		public static bool IsArchiveFile(string path)
		{
			string ext = Path.GetExtension(path).ToLower();
			return ext == ".7z" || ext == ".zip";
		}

		public static bool CheckFolderPermissions(string folder, bool checkWritePermission = true)
		{
			if(!Directory.Exists(folder)) {
				try {
					if(string.IsNullOrWhiteSpace(folder)) {
						return false;
					}
					Directory.CreateDirectory(folder);
				} catch {
					return false;
				}
			}
			if(checkWritePermission) {
				try {
					string fileName = Guid.NewGuid().ToString() + ".txt";
					File.WriteAllText(Path.Combine(folder, fileName), "");
					File.Delete(Path.Combine(folder, fileName));
				} catch {
					return false;
				}
			}
			return true;
		}
	}
}
