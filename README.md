# Mesen Community Edition

Mesen is a multi-system emulator for Windows, Linux, and macOS. It supports NES, SNES, Game Boy (GB/SGB/GBC), Game Boy Advance, PC Engine, SMS/Game Gear, and WonderSwan (WS/WSC).

This is a community-managed fork, created to maintain and expand this emulator into the future.

## Releases

The latest stable version is available from the [releases page on GitHub](https://github.com/nesdev-org/MesenCE/releases).

## Development Builds

* [Windows](https://nightly.link/nesdev-org/MesenCE/workflows/build-windows/master/Mesen%20%28Windows%20-%20net10.0%20-%20AoT%29.zip)
  * Windows 7 or higher is required. Windows 7 users must use SP1 and have all updates installed.
* [Linux x64](https://nightly.link/nesdev-org/MesenCE/workflows/build-linux/master/Mesen%20%28Linux%20-%20ubuntu-22.04%20-%20clang_aot%29.zip)  (requires **SDL2**)  
* [Linux ARM64](https://nightly.link/nesdev-org/MesenCE/workflows/build-linux/master/Mesen%20%28Linux%20-%20ubuntu-22.04-arm%20-%20clang_aot%29.zip)  (requires **SDL2**)
* [Linux x64 - AppImage](https://nightly.link/nesdev-org/MesenCE/workflows/build-linux/master/Mesen%20(Linux%20x64%20-%20AppImage).zip)
* [Linux ARM64 - AppImage](https://nightly.link/nesdev-org/MesenCE/workflows/build-linux/master/Mesen%20%28Linux%20ARM64%20-%20AppImage%29.zip)
* [macOS - Intel](https://nightly.link/nesdev-org/MesenCE/workflows/build-macos/master/Mesen%20%28macOS%20-%20macos-15-intel%20-%20clang_aot%29.zip)  (requires **SDL2**)  
* [macOS - Apple Silicon](https://nightly.link/nesdev-org/MesenCE/workflows/build-macos/master/Mesen%20%28macOS%20-%20macos-15%20-%20clang_aot%29.zip)  (requires **SDL2**)  

#### <ins>Notes</ins> ####

* Other builds are also available in the Actions tab:  
  [![Windows](https://img.shields.io/github/actions/workflow/status/nesdev-org/MesenCE/build-windows.yml?branch=master&label=Windows)](https://github.com/nesdev-org/MesenCE/actions/workflows/build-windows.yml?query=branch%3Amaster)
  [![Linux](https://img.shields.io/github/actions/workflow/status/nesdev-org/MesenCE/build-linux.yml?branch=master&label=Linux)](https://github.com/nesdev-org/MesenCE/actions/workflows/build-linux.yml?query=branch%3Amaster)
  [![macOS](https://img.shields.io/github/actions/workflow/status/nesdev-org/MesenCE/build-macos.yml?branch=master&label=macOS)](https://github.com/nesdev-org/MesenCE/actions/workflows/build-macos.yml?query=branch%3Amaster)  

* **macOS**: Builds are self-signed and will require approval via Gatekeeper before they are able to be run.  
* **SteamOS**: See [SteamOS.md](SteamOS.md)  

## Compiling

See [COMPILING.md](COMPILING.md)

## Contributing

See [CONTRIBUTING.md](CONTRIBUTING.md)

## License

Mesen is available under the GPL V3 license.  Full text here: <http://www.gnu.org/licenses/gpl-3.0.en.html>

Copyright (C) 2014-2026 Sour, 2026 contributors

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <http://www.gnu.org/licenses/>.
