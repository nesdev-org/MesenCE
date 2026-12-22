using Mesen.Utilities;
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;

namespace Mesen.Config;

public static partial class DataMigrationHelper
{
	private readonly record struct ConsoleInfo(string Console, string Extension);

	[GeneratedRegex("_\\d+$")]
	private static partial Regex SaveStateRegex { get; }

	private static string _lockFilePath = Path.Combine(ConfigManager.HomeFolder, "DataMigration.lock");

	public static void MoveData()
	{
		MoveRecentGameFiles();
		MoveSaveStates();
	}

	public static IDisposable AcquireLock()
	{
		Stopwatch sw = Stopwatch.StartNew();
		while(true) {
			try {
				return new MigrationLock(new FileStream(_lockFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None));
			} catch(IOException) when(sw.Elapsed < TimeSpan.FromSeconds(20)) {
				Thread.Sleep(100);
			} catch {
				return new MigrationLock(null);
			}
		}
	}

	private sealed class MigrationLock(FileStream? lockFile) : IDisposable
	{
		public void Dispose()
		{
			if(lockFile == null) {
				return;
			}

			lockFile.Dispose();
			lockFile = null;
			try {
				File.Delete(_lockFilePath);
			} catch { }
		}
	}

	public static bool IsMigrationDone(string configFile)
	{
		try {
			using FileStream stream = File.OpenRead(configFile);
			using JsonDocument doc = JsonDocument.Parse(stream);
			return doc.RootElement.TryGetProperty(nameof(Configuration.DataMigrated), out JsonElement value) && value.ValueKind == JsonValueKind.True;
		} catch {
			return false;
		}
	}

	private static void MoveRecentGameFiles()
	{
		foreach(string file in Directory.GetFiles(ConfigManager.RecentGamesFolder, "*.rgd")) {
			string? romName = GetRecentGameRomName(file);
			if(romName == null) {
				continue;
			}

			string extension = GetConsoleInfo(romName).Extension;
			string name = Path.GetFileNameWithoutExtension(file);
			if(!name.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) {
				MoveFile(file, Path.Combine(ConfigManager.RecentGamesFolder, name + extension + ".rgd"));
			}
		}
	}

	private static void MoveSaveStates()
	{
		foreach(string file in Directory.GetFiles(ConfigManager.SaveStateFolder, "*.mss")) {
			string name = Path.GetFileNameWithoutExtension(file);
			if(!SaveStateRegex.IsMatch(name)) {
				continue;
			}

			string? romName = GetSaveStateRomName(file);
			if(romName == null) {
				continue;
			}

			ConsoleInfo info = GetConsoleInfo(romName);
			MoveFile(file, Path.Combine(ConfigManager.SaveStateFolder, info.Console, name + info.Extension + Path.GetExtension(file)));
		}
	}

	private static string? GetRecentGameRomName(string file)
	{
		try {
			using FileStream fs = File.OpenRead(file);
			using ZipArchive zip = new ZipArchive(fs);
			ZipArchiveEntry? entry = zip.GetEntry("RomInfo.txt");
			if(entry == null) {
				return null;
			}

			using StreamReader reader = new StreamReader(entry.Open());
			return reader.ReadLine();
		} catch {
			return null;
		}
	}

	private static string? GetSaveStateRomName(string file)
	{
		try {
			using FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
			using BinaryReader reader = new BinaryReader(stream);

			if(Encoding.ASCII.GetString(reader.ReadBytes(3)) != "MSS") {
				return null;
			}

			reader.ReadUInt32(); //emu version
			uint formatVersion = reader.ReadUInt32();
			if(formatVersion <= 3) {
				//Skip over old SHA1 field
				stream.Seek(40, SeekOrigin.Current);
			}

			reader.ReadUInt32(); //console type
			reader.ReadUInt32(); //frame buffer size
			reader.ReadUInt32(); //width
			reader.ReadUInt32(); //height
			reader.ReadUInt32(); //scale
			uint compressedFrameSize = reader.ReadUInt32();
			if(compressedFrameSize > stream.Length - stream.Position) {
				return null;
			}
			stream.Seek(compressedFrameSize, SeekOrigin.Current);

			uint fileNameLength = reader.ReadUInt32();
			if(fileNameLength == 0 || fileNameLength > 1024 || fileNameLength > stream.Length - stream.Position) {
				return null;
			}
			return Encoding.UTF8.GetString(reader.ReadBytes((int)fileNameLength));
		} catch {
			return null;
		}
	}

	private static ConsoleInfo GetConsoleInfo(string romName)
	{
		string ext = Path.GetExtension(romName).ToLowerInvariant();
		return new ConsoleInfo(FolderHelper.GetConsoleName(ext), ext);
	}

	private static void MoveFile(string src, string dst)
	{
		try {
			string? folder = Path.GetDirectoryName(dst);
			if(folder != null) {
				Directory.CreateDirectory(folder);
				File.Move(src, dst);
			}
		} catch {
		}
	}
}
