<div align="center">

<img src="./assets/banner.svg" alt="GhostScreenGuard — Blocks cursor and windows from powered-off monitors via DDC/CI" width="100%">

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest"><img src="https://img.shields.io/github/v/release/Kinimod9/GhostScreenGuard?style=flat-square&label=release&labelColor=161b22&color=1f6feb" alt="Latest release" height="26"></a>&nbsp;&nbsp;<a href="https://github.com/Kinimod9/GhostScreenGuard/actions/workflows/build.yml"><img src="https://img.shields.io/github/actions/workflow/status/Kinimod9/GhostScreenGuard/build.yml?branch=main&style=flat-square&label=build&labelColor=161b22" alt="Build status" height="26"></a>&nbsp;&nbsp;<img src="./assets/badge-win.svg" alt="Windows 10 / 11" width="136" height="26">&nbsp;&nbsp;<a href="LICENSE"><img src="./assets/badge-license.svg" alt="MIT License" width="107" height="26"></a>
</p>

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe"><img src="./assets/btn-download.svg" alt="Download latest (.exe)" width="214" height="38"></a><br>
  <sub><a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip">Portable (.zip)</a> · <a href="#quick-start">Quick Start</a> · <a href="https://github.com/Kinimod9/GhostScreenGuard/releases">All Releases</a> · <a href="https://github.com/Kinimod9/GhostScreenGuard/actions/workflows/build.yml">Build Status</a></sub>
</p>

</div>

## The Problem

Modern DisplayPort and HDMI monitors (as well as connected TVs) maintain their Hotplug Detect (HPD) signal even when switched off or in standby mode. As a result, Windows continues to treat the powered-off monitor as an active desktop surface:
1. Your **mouse cursor** accidentally wanders off onto the dark screen.
2. **Windows and dialogs** get pushed onto the powered-off screen and cannot be seen.
3. Dragging a window to the top edge triggers **Windows Aero Snap (Maximize)** onto the dark upper monitor instead of your main display.

## Key Features

- **Detects switched-off monitors automatically:** asks each monitor for its power state over DDC/CI (`VCP 0xD6`). Turn a monitor on and its border opens; turn it off and the barrier is back at once.
- **Keeps the cursor on visible screens:** the cursor is limited to the active monitors (`ClipCursor`), backed up by a low-level mouse hook.
- **Keeps windows visible:** windows cannot be dragged onto a dark monitor, and windows left there are moved back when a screen turns off.
- **Fixes Aero Snap:** if Snap tries to maximize a window onto a dark monitor above your main screen, it is maximized on the active screen instead.
- **Works with Windows 11 Snap Layouts:** the top edge stays reachable while dragging.
- **Per-monitor settings:** double-click the tray icon to see the detected displays and choose `Auto DDC/CI`, `Always Active` or `Always Ghost`, or set custom pixel bounds.
- **Small and self-contained:** a ~48 KB `.exe`, no installation, no admin rights, no network access, about 0 % CPU when idle.

## Quick Start

Standalone Windows 10/11 tray executable — pure C# / Win32, no installation, no admin rights, and no network access.

> **Tip:** Make sure **DDC/CI** is enabled in your monitor's OSD menu for automatic power detection. For displays without DDC/CI support, double-click the tray icon and set the monitor to `Always Ghost`.

### Option A: Download Executable (Recommended)
Download and launch [`GhostScreenGuard.exe`](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe) (or [`GhostScreenGuard-Windows-x64.zip`](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip)). It starts directly in your system tray beside the Windows clock.

### Option B: Build from Source
Clone the repository and run the PowerShell build script:
```powershell
git clone https://github.com/Kinimod9/GhostScreenGuard.git
cd GhostScreenGuard
.\build.ps1 -Run
```

## Windows SmartScreen & Verification

Because `GhostScreenGuard.exe` is an unsigned open-source executable using Win32 mouse hooks (`WH_MOUSE_LL`), **Windows SmartScreen** may initially display an *"Unknown publisher"* prompt on first run (*More info → Run anyway*).

- The complete C# source code is open in [`src/`](src/) and can be compiled locally in ~1 second via `.\build.ps1`.
- Releases are built automatically via [GitHub Actions](.github/workflows/build.yml).

## License

Licensed under the [MIT License](LICENSE).
