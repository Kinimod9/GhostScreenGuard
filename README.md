# 🛡️ GhostScreenGuard

**Stop your mouse cursor, windows, and Windows Aero Snap from wandering onto powered-off secondary monitors ("Ghost Screens") by automatically detecting monitor power states via DDC/CI.**

*(🇩🇪 [Deutsche Beschreibung & Direkt-Download weiter unten](#-deutsche-beschreibung))*

---

<div align="center">

### 📥 Direct Download (Precompiled Standalone Executable)

Click below to download the latest executable directly — ready to run with zero installation:

[![Download GhostScreenGuard.exe](https://img.shields.io/badge/Download-GhostScreenGuard.exe_(Direct)-22c55e?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe)
[![Download ZIP](https://img.shields.io/badge/Download-.ZIP_Archive-38bdf8?style=for-the-badge&logo=zip&logoColor=white)](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip)
[![Latest Release](https://img.shields.io/github/v/release/Kinimod9/GhostScreenGuard?style=for-the-badge&color=blue)](https://github.com/Kinimod9/GhostScreenGuard/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=for-the-badge)](LICENSE)

*~48 KB portable standalone executable • No installer or administrator rights required • 0.00% idle CPU.*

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

### 📥 Direkt-Download (Fertige .exe)

Klicke einfach auf den Download-Button, um die fertige Anwendung herunterzuladen:

[![GhostScreenGuard.exe herunterladen](https://img.shields.io/badge/Download-GhostScreenGuard.exe_(Kostenlos)-22c55e?style=for-the-badge&logo=windows&logoColor=white)](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard.exe)
[![ZIP Archiv herunterladen](https://img.shields.io/badge/Download-.ZIP_Archiv-38bdf8?style=for-the-badge&logo=zip&logoColor=white)](https://github.com/Kinimod9/GhostScreenGuard/releases/latest/download/GhostScreenGuard-Windows-x64.zip)

*(Sofort startklar als portable .exe — keine Installation und keine Administratorrechte nötig).*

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

## 👥 Contributors

| Contributor | Role |
|---|---|
| [**Kinimod9**](https://github.com/Kinimod9) | Author & maintainer – idea, hardware testing, project direction |
| [**Antigravity CLI**](https://antigravity.google) (Google) | AI coding assistant – implementation, debugging & documentation support |

*🇩🇪 GhostScreenGuard wurde von Kinimod9 mit Unterstützung des KI-Coding-Assistenten **Antigravity CLI** von Google entwickelt.*

---

## 📄 License

Licensed under the [MIT License](LICENSE).
