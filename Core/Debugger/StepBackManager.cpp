#include "pch.h"
#include "Debugger/StepBackManager.h"
#include "Debugger/IDebugger.h"
#include "Shared/Emulator.h"
#include "Shared/SaveStateManager.h"
#include "Shared/NotificationManager.h"
#include "Shared/RewindManager.h"
#include "Shared/BaseControlManager.h"
#include "Shared/Interfaces/IConsole.h"

StepBackManager::StepBackManager(Emulator* emu, IDebugger* debugger)
{
	_emu = emu;
	_rewindManager = emu->GetRewindManager();
	_debugger = debugger;
}

void StepBackManager::StepBack(StepBackType type)
{
	if(!_active) {
		StepBackConfig cfg = _debugger->GetStepBackConfig();

		int64_t target = 0;
		switch(type) {
			default:
			case StepBackType::Instruction: target = cfg.CurrentCycle; break;
			case StepBackType::Scanline: target = (int64_t)cfg.CurrentCycle - cfg.CyclesPerScanline; break;
			case StepBackType::Frame: target = (int64_t)cfg.CurrentCycle - cfg.CyclesPerFrame; break;
		}

		_targetClock = (uint64_t)std::max<int64_t>(0, target);

		_active = true;
		_allowRetry = true;
		_stateClockLimit = StepBackManager::DefaultClockLimit;
	}
}

void StepBackManager::LoadCachedState()
{
	//Calculate how many (if any) input polls and frames happened between
	//this instruction and the previous instruction (usually 0). These need to be removed
	//from the rewind history after the state is loaded, otherwise the history
	//won't be correct (some blocks will have too many inputs or too many frames in their data)
	shared_ptr<IConsole> console = _emu->GetConsole();
	BaseControlManager* controlManager = console->GetControlManager();

	uint32_t prevFrameCount = _emu->GetFrameCount();
	uint32_t prevPollCounter = controlManager->GetPollCounter();

	_emu->Deserialize(_cache.back().SaveState, SaveStateManager::FileFormatVersion, true, std::nullopt, false);
	_rewindManager->StopRewinding(true, true);

	uint32_t frameCount = _emu->GetFrameCount();
	uint32_t pollCounter = controlManager->GetPollCounter();
	_rewindManager->UndoRecordedProgress(
		prevFrameCount > frameCount ? prevFrameCount - frameCount : 0,
		prevPollCounter > pollCounter ? prevPollCounter - pollCounter : 0);
}

bool StepBackManager::CheckStepBack()
{
	if(!_active) {
		return false;
	}

	uint64_t clock = _debugger->GetStepBackConfig().CurrentCycle;

	if(!_rewindManager->IsStepBack()) {
		if(_cache.size() > 1) {
			//Check to see if previous instruction is already in cache
			if(_cache.back().Clock == _targetClock) {
				//End of cache is the current instruction, remove it first
				_cache.pop_back();
				if(_cache.size()) {
					//If cache isn't empty, load the last state
					LoadCachedState();
					_active = false;
					_prevClock = clock;
					return true;
				}
			} else {
				//On mismatch, clear cache and rewind normally instead
				_cache.clear();
			}
		}

		//Start rewinding on next instruction after StepBack() is called
		_cache.clear();
		_rewindManager->StartRewinding(true);
		clock = _debugger->GetStepBackConfig().CurrentCycle;
	}

	if(clock < _targetClock && _targetClock - clock < _stateClockLimit) {
		//Create a save state every instruction for the last X clocks
		_cache.push_back(StepBackCacheEntry());
		_cache.back().Clock = clock;
		_emu->Serialize(_cache.back().SaveState, true, 0);
	}

	if(clock >= _targetClock) {
		//If the CPU is back to where it was before step back, check if the cache contains data
		if(_cache.size() > 0) {
			LoadCachedState();
		} else if(_allowRetry && clock > _prevClock && (clock - _prevClock) > StepBackManager::DefaultClockLimit) {
			//Cache is empty, this can happen when a single instruction takes more than X clocks (e.g block transfers, dma)
			//In this case, re-run the step back process again but start recordings state earlier
			_rewindManager->StopRewinding(true);
			_rewindManager->StartRewinding(true);
			_stateClockLimit = (clock - _prevClock) + StepBackManager::DefaultClockLimit;
			_allowRetry = false;
			return false;
		} else {
			//Stop rewinding, even if the target was not found
			_rewindManager->StopRewinding(true, true);
		}
		_active = false;
		_prevClock = clock;
		return true;
	}

	_prevClock = clock;
	return false;
}
