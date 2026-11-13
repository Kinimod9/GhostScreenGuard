<div align="center">

# 🛡️ GhostScreenGuard

**Stop your mouse cursor, windows, and Windows Aero Snap from wandering onto powered-off secondary monitors ("Ghost Screens") by automatically detecting monitor power states via DDC/CI.**

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest">
    <img src="https://img.shields.io/github/v/release/Kinimod9/GhostScreenGuard?style=flat-square&logo=github&label=Release&color=2563eb" alt="Latest Release">
  </a>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases">
    <img src="https://img.shields.io/github/downloads/Kinimod9/GhostScreenGuard/total?style=flat-square&logo=github&label=Downloads&color=16a34a" alt="Total Downloads">
  </a>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/actions/workflows/build.yml">
    <img src="https://img.shields.io/github/actions/workflow/status/Kinimod9/GhostScreenGuard/build.yml?style=flat-square&logo=githubactions&logoColor=white&label=Build" alt="Build Status">
  </a>
  <img src="https://img.shields.io/badge/Windows-10_%2F_11-0078d4?style=flat-square&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0id2hpdGUiPjxwYXRoIGQ9Ik0zIDNoOC41djguNUgzVjN6bTkuNSAwSDIxdjguNWgtOC41VjN6TTMgMTIuNWg4LjVWMjFIM3YtOC41em05LjUgMEgyMVYyMWgtOC41di04LjV6Ii8%2BPC9zdmc%2B" alt="Windows 10 / 11">
  <a href="LICENSE">
    <img src="https://img.shields.io/badge/License-MIT-eab308?style=flat-square" alt="License: MIT">
  </a>
</p>

*(🇩🇪 [Deutsche Beschreibung & Direkt-Download weiter unten](#-deutsche-beschreibung))*

---

### 📥 Direct Download

Ready to run — no installation or administrator rights required.

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe">
    <img src="https://img.shields.io/badge/Download-GhostScreenGuard.exe-16a34a?style=for-the-badge&labelColor=1f2937&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0id2hpdGUiPjxwYXRoIGQ9Ik0zIDNoOC41djguNUgzVjN6bTkuNSAwSDIxdjguNWgtOC41VjN6TTMgMTIuNWg4LjVWMjFIM3YtOC41em05LjUgMEgyMVYyMWgtOC41di04LjV6Ii8%2BPC9zdmc%2B" alt="Download GhostScreenGuard.exe" height="34">
  </a>
  &nbsp;
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip">
    <img src="https://img.shields.io/badge/Download-Portable_.zip-0284c7?style=for-the-badge&labelColor=1f2937&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0id2hpdGUiPjxwYXRoIGQ9Ik0yMCA2aC04bC0yLTJINGMtMS4xIDAtMiAuOS0yIDJ2MTJjMCAxLjEuOSAyIDIgMmgxNmMxLjEgMCAyLS45IDItMlY4YzAtMS4xLS45LTItMi0yem0tMiA2aC0ydjJoMnYyaC0ydjJoLTJ2LTJoMnYtMmgtMnYtMmgydi0yaC0yVjhoMnYyaDJ2MnoiLz48L3N2Zz4%3D" alt="Download Portable ZIP" height="34">
  </a>
</p>

<sub>~48 KB standalone <code>.exe</code> • ~21 KB <code>.zip</code> archive • 0.00% idle CPU • <a href="https://github.com/Kinimod9/GhostScreenGuard/releases">All Releases</a></sub>

</div>

---

## 💡 The Problem

Modern DisplayPort and HDMI monitors (as well as connected TVs) maintain their Hotplug Detect (HPD) signal even when switched off or in standby mode. As a result, Windows continues to treat the powered-off monitor as an active desktop surface:
1. Your **mouse cursor** accidentally wanders off onto the dark screen.
2. **Windows and dialogs** get pushed onto the powered-off screen and cannot be seen.
3. Dragging a window to the top edge triggers **Windows Aero Snap (Maximize)** onto the dark upper monitor instead of your main display.

---

## ✨ Key Features

- **🔌 Automatic DDC/CI Power Detection (`VCP 0xD6`):**  
  Queries hardware monitor power states (`dxva2.dll`) over the DisplayPort/HDMI AUX channel. As soon as you turn your secondary monitor **ON**, the border unlocks automatically. Turn it **OFF**, and the barrier activates immediately.
- **🔒 Dual-Layer Cursor Lock (`ClipCursor` + `WH_MOUSE_LL`):**  
  Locks the cursor inside your active monitor bounds directly inside the Windows kernel (`ClipCursor`), backed by an asynchronous low-level mouse hook.
- **🪟 Active Window Guard & Auto-Rescue:**  
  Prevents windows from being dragged or dropped onto powered-off monitors. When a secondary monitor turns off, any windows left on it are automatically rescued back onto your main screen.
- **🚀 Smart Aero Snap Redirection:**  
  If Windows Aero Snap attempts to maximize a window onto a powered-off monitor above your primary screen, GhostScreenGuard intercepts it in real time (`EVENT_OBJECT_LOCATIONCHANGE`) and maximizes the window on your active primary screen instead.
- **📐 Windows 11 Snap Layouts Compatible:**  
  Allows your cursor to reach the exact top edge (`Y = 0`) while dragging so the **Windows 11 Snap Layouts bar** at the top of your screen remains 100% functional.
- **⚙️ Configurable Screen Values & Per-Monitor Modes (GUI):**  
  Double-click the tray icon to inspect all detected displays, override modes (`Auto DDC/CI`, `Always Active`, `Always Ghost`), or configure custom pixel boundary coordinates (`Min X`, `Min Y`, `Max X`, `Max Y`).
- **🪶 Zero Dependencies & Lightweight:**  
  Written in pure C# / Win32 P/Invoke (~48 KB executable). CPU usage is `0.00%` at idle and uses only ~24 MB RAM.

---

## 🚀 Quick Start

### Option A: Download Executable (Recommended)
👉 **[Download GhostScreenGuard.exe](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe)**  
Just run the executable. It starts directly in your system tray beside the Windows clock.

### Option B: Build from Source
Clone the repository and run the PowerShell build script:
```powershell
git clone https://github.com/Kinimod9/GhostScreenGuard.git
cd GhostScreenGuard
.\build.ps1 -Run
```

---

## 🇩🇪 Deutsche Beschreibung

### 💡 Das Problem
Moderne Monitore und Fernseher (über DisplayPort oder HDMI) halten das Signal für Windows auch dann aufrecht, wenn sie am Gerät ausgeschaltet sind oder im Standby schlafen. Für Windows existiert dieser „Geister-Bildschirm“ weiter:
- Der **Mauszeiger** verschwindet im Nichts.
- **Fenster** rutschen auf den dunklen Bildschirm.
- Die **Windows-Großmach-Funktion (Aero Snap)** schiebt Fenster beim Ziehen an den oberen Rand versehentlich auf den ausgeschalteten oberen Bildschirm.

---

<div align="center">

### 📥 Direkt-Download

Sofort startklar — keine Installation und keine Administratorrechte nötig.

<p>
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe">
    <img src="https://img.shields.io/badge/Herunterladen-GhostScreenGuard.exe-16a34a?style=for-the-badge&labelColor=1f2937&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0id2hpdGUiPjxwYXRoIGQ9Ik0zIDNoOC41djguNUgzVjN6bTkuNSAwSDIxdjguNWgtOC41VjN6TTMgMTIuNWg4LjVWMjFIM3YtOC41em05LjUgMEgyMVYyMWgtOC41di04LjV6Ii8%2BPC9zdmc%2B" alt="GhostScreenGuard.exe herunterladen" height="34">
  </a>
  &nbsp;
  <a href="https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip">
    <img src="https://img.shields.io/badge/Herunterladen-Portable_.zip-0284c7?style=for-the-badge&labelColor=1f2937&logo=data%3Aimage%2Fsvg%2Bxml%3Bbase64%2CPHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9IjAgMCAyNCAyNCIgZmlsbD0id2hpdGUiPjxwYXRoIGQ9Ik0yMCA2aC04bC0yLTJINGMtMS4xIDAtMiAuOS0yIDJ2MTJjMCAxLjEuOSAyIDIgMmgxNmMxLjEgMCAyLS45IDItMlY4YzAtMS4xLS45LTItMi0yem0tMiA2aC0ydjJoMnYyaC0ydjJoLTJ2LTJoMnYtMmgtMnYtMmgydi0yaC0yVjhoMnYyaDJ2MnoiLz48L3N2Zz4%3D" alt="Portable .zip herunterladen" height="34">
  </a>
</p>

<sub>~48 KB eigenständige <code>.exe</code> • ~21 KB <code>.zip</code>-Archiv • 0,00 % CPU im Leerlauf • <a href="https://github.com/Kinimod9/GhostScreenGuard/releases">Alle Releases</a></sub>

</div>

---

### ✨ Funktionen von GhostScreenGuard
1. **Vollautomatische DDC/CI-Erkennung (`VCP 0xD6`):**  
   Erkennt hardwareseitig, ob dein Zweitmonitor eingeschaltet oder ausgeschaltet ist. Schaltest du ihn ein, ist der Übergang sofort frei – schaltest du ihn aus, ist die Grenze sofort verriegelt.
2. **Kernel-Maussperre & Fensterschutz:**  
   Hält Mauszeiger und Programmfenster zuverlässig auf den eingeschalteten Bildschirmen.
3. **Volle Kompatibilität mit der Windows 11 „Halbieren-Leiste“ (Snap Layouts):**  
   Du kannst Fenster weiterhin ganz bis an die obere Kante (`Y = 0`) ziehen, um die Windows-11-Snap-Leiste zum Halbieren/Dritteln zu nutzen. Erst beim Loslassen der Maustaste fängt GhostScreenGuard Fenster ab, die auf dem ausgeschalteten Bildschirm gelandet wären, und holt bzw. maximiert sie auf deinem Hauptbildschirm.
4. **Einstellbare Bildschirm-Werte (GUI):**  
   Per Doppelklick auf das Schild-Symbol im System-Tray (neben der Uhr) öffnet sich das Einstellungsfenster:
   - Live-Übersicht aller Monitore mit Position (`X, Y`), Auflösung (`Breite × Höhe`) und DDC/CI-Status.
   - Wahlweise automatischer Modus (`Auto DDC/CI`), dauerhafte Freigabe (`Immer Frei`) oder dauerhafte Sperre (`Immer Gesperrt`).
   - Frei einstellbare Bildschirm-Grenzwerte (`Links Min X`, `Oben Min Y`, `Rechts Max X`, `Unten Max Y`).
   - Autostart mit Windows per Klick aktivierbar.

---

## 📄 License

Licensed under the [MIT License](LICENSE).
