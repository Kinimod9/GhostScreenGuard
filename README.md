<div align="center">

<img src="./assets/banner.svg" alt="GhostScreenGuard — Blocks cursor and windows from powered-off monitors via DDC/CI" width="100%">

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest"><img src="./assets/badge-release.svg" alt="Release v1.0.0" width="74" height="26"></a>&nbsp;&nbsp;<img src="./assets/badge-win.svg" alt="Windows 10 / 11" width="136" height="26">&nbsp;&nbsp;<a href="LICENSE"><img src="./assets/badge-license.svg" alt="MIT License" width="107" height="26"></a>
</p>

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe"><img src="./assets/btn-download.svg" alt="Download v1.0.0 (.exe)" width="214" height="38"></a><br>
  <sub><a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip">Portable (.zip)</a> · <a href="#quick-start">Quick Start</a> · <a href="https://github.com/Kinimod9/GhostScreenGuard/releases">All Releases</a> · <a href="https://github.com/Kinimod9/GhostScreenGuard/actions/workflows/build.yml">Build Status</a></sub>
</p>

</div>

## The Problem

Modern DisplayPort and HDMI monitors (as well as connected TVs) maintain their Hotplug Detect (HPD) signal even when switched off or in standby mode. As a result, Windows continues to treat the powered-off monitor as an active desktop surface:
1. Your **mouse cursor** accidentally wanders off onto the dark screen.
2. **Windows and dialogs** get pushed onto the powered-off screen and cannot be seen.
3. Dragging a window to the top edge triggers **Windows Aero Snap (Maximize)** onto the dark upper monitor instead of your main display.

## Key Features

| Feature | Details |
| :--- | :--- |
| **Automatic DDC/CI Detection (`VCP 0xD6`)** | Queries hardware monitor power states (`dxva2.dll`) over the DisplayPort/HDMI AUX channel. Turning a monitor **ON** unlocks the border automatically; turning it **OFF** activates the barrier immediately. |
| **Dual-Layer Cursor Lock** | Locks the cursor inside active monitor bounds in the Windows kernel (`ClipCursor`), backed by an asynchronous low-level mouse hook (`WH_MOUSE_LL`). |
| **Active Window Guard & Auto-Rescue** | Prevents windows from being dragged onto powered-off monitors and automatically rescues any windows left behind when a secondary display turns off. |
| **Smart Aero Snap Redirection** | Intercepts `EVENT_OBJECT_LOCATIONCHANGE` when Aero Snap tries to maximize onto a dark monitor above your primary screen and maximizes on your active display instead. |
| **Windows 11 Snap Layouts Compatible** | Keeps the top edge (`Y = 0`) reachable while dragging so the Windows 11 Snap Layouts bar remains 100% functional. |
| **Per-Monitor Settings GUI** | Double-click the tray icon to inspect detected displays, override modes (`Auto DDC/CI`, `Always Active`, `Always Ghost`), or tune custom pixel bounds (`Min/Max X, Y`). |
| **Ultra-Lightweight & Zero Dependencies** | Pure C# / Win32 P/Invoke (~48 KB standalone `.exe`, ~21 KB `.zip`), `0.00%` idle CPU, ~24 MB RAM, no installation or admin rights required. |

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
