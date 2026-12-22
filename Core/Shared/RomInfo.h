#pragma once
#include "pch.h"
#include "Utilities/VirtualFile.h"

enum class RomFormat
{
	Unknown,

	Sfc,
	Spc,

	Gb,
	Gbs,

	iNes,
	Unif,
	Fds,
	VsSystem,
	VsDualSystem,
	Nsf,
	StudyBox,

	Pce,
	PceCdRom,
	PceHes,

	Sms,
	GameGear,
	Sg,
	ColecoVision,

	Gba,

	Ws,
};

struct DipSwitchInfo
{
	uint32_t DatabaseId = 0;
	uint32_t DipSwitchCount = 0;
};

struct RomInfo
{
	VirtualFile RomFile;
	VirtualFile PatchFile;
	RomFormat Format = RomFormat::Unknown;
	DipSwitchInfo DipSwitches = {};

	static string GetConsoleName(string ext)
	{
		// clang-format off
		static const std::unordered_map<string, string> extensionMap = {
			{".sfc", "SNES"}, {".smc", "SNES"}, {".fig", "SNES"}, {".swc", "SNES"}, {".bs", "SNES"}, {".st", "SNES"},
			{".gb", "Game Boy"}, {".gbc", "Game Boy"}, {".gbx", "Game Boy"},
			{".nes", "NES"}, {".unif", "NES"}, {".unf", "NES"}, {".fds", "NES"}, {".qd", "NES"}, {".studybox", "NES"},
			{".pce", "PC Engine"}, {".sgx", "PC Engine"}, {".cue", "PC Engine"},
			{".sms", "SMS"},
			{".gg", "Game Gear"},
			{".sg", "SG-1000"},
			{".col", "ColecoVision"},
			{".gba", "GBA"},
			{".ws", "WonderSwan"}, {".wsc", "WonderSwan"}, {".pc2", "WonderSwan"}
		};
		// clang-format on

		auto result = extensionMap.find(ext);
		if(result != extensionMap.end()) {
			return result->second;
		}

		return "Other";
	}
};
