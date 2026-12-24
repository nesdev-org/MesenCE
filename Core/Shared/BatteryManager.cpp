#include "pch.h"
#include "Shared/BatteryManager.h"
#include "Utilities/VirtualFile.h"
#include "Utilities/FolderUtilities.h"
#include "Utilities/StringUtilities.h"

void BatteryManager::Initialize(string romName, string folder, bool setBatteryFlag)
{
	_romName = romName;
	_folder = folder;
	_hasBattery = setBatteryFlag;
}

string BatteryManager::GetBasePath(string& extension)
{
	string saveFolder = FolderUtilities::GetSaveFolder();
	string filename = StringUtilities::StartsWith(extension, ".") ? (_romName + extension) : extension;
	string oldPath = FolderUtilities::CombinePath(saveFolder, filename);
	if(FolderUtilities::HasSaveFolderOverride()) {
		//Don't use subfolders if the user set a customized folder.
		//This folder could potentially be shared with other emulators.
		return oldPath;
	}

	string path = FolderUtilities::CombinePath(FolderUtilities::CombinePath(saveFolder, _folder), filename);
	if(!((VirtualFile)path).IsValid() && ((VirtualFile)oldPath).IsValid()) {
		if(!FolderUtilities::RenamePath(oldPath, path)) {
			//Couldn't move the file, keep using the old path
			return oldPath;
		}
	}

	return path;
}

void BatteryManager::SetBatteryProvider(shared_ptr<IBatteryProvider> provider)
{
	_provider = provider;
}

void BatteryManager::SetBatteryRecorder(shared_ptr<IBatteryRecorder> recorder)
{
	_recorder = recorder;
}

void BatteryManager::SaveBattery(string extension, uint8_t* data, uint32_t length)
{
	if(_romName.empty()) {
		//Battery saves are disabled (used by history viewer)
		return;
	}

	_hasBattery = true;
	string path = GetBasePath(extension);
	FolderUtilities::CreateFolder(FolderUtilities::GetFolderName(path));
	ofstream out(path, ios::binary);
	if(out) {
		out.write((char*)data, length);
	}
}

vector<uint8_t> BatteryManager::LoadBattery(string extension)
{
	if(_romName.empty()) {
		//Battery saves are disabled (used by history viewer)
		return {};
	}

	shared_ptr<IBatteryProvider> provider = _provider.lock();

	vector<uint8_t> batteryData;
	if(provider) {
		//Used by movie player to provider initial state of ram at startup
		batteryData = provider->LoadBattery(extension);
	} else {
		VirtualFile file = GetBasePath(extension);
		if(file.IsValid()) {
			file.ReadFile(batteryData);
		}
	}

	if(!batteryData.empty()) {
		shared_ptr<IBatteryRecorder> recorder = _recorder.lock();
		if(recorder) {
			//Used by movies to record initial state of battery-backed ram at power on
			recorder->OnLoadBattery(extension, batteryData);
		}
	}

	_hasBattery = true;
	return batteryData;
}

void BatteryManager::LoadBattery(string extension, uint8_t* data, uint32_t length)
{
	vector<uint8_t> batteryData = LoadBattery(extension);
	memcpy(data, batteryData.data(), std::min((uint32_t)batteryData.size(), length));
}

uint32_t BatteryManager::GetBatteryFileSize(string extension)
{
	return (uint32_t)LoadBattery(extension).size();
}