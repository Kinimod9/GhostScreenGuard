# 🛡️ GhostScreenGuard

**Prevents your mouse cursor, windows, and Windows Aero Snap from disappearing onto powered-off secondary monitors ("Ghost Screens") by automatically detecting monitor power states via DDC/CI.**

*(🇩🇪 [Deutsche Beschreibung weiter unten](#-deutsche-beschreibung))*

---

## 💡 The Problem

Modern DisplayPort and HDMI monitors (as well as connected TVs) maintain their Hotplug Detect (HPD) signal even when switched off or in standby mode. As a result, Windows continues to treat the powered-off monitor as an active desktop surface:
1. Your **mouse cursor** accidentally wanders off onto the dark screen.
2. **Windows and dialogs** get pushed onto the powered-off screen and cannot be seen.
3. Dragging a window to the top edge triggers **Windows Aero Snap (Maximize)** onto the dark upper monitor instead of your main display.

## ✨ Key Features

- **🔌 Automatic DDC/CI Power Detection (`VCP 0xD6`):**  
  Queries hardware monitor power states (`dxva2.dll`) every 2 seconds. As soon as you turn your secondary monitor **ON**, the border unlocks automatically. Turn it **OFF**, and the barrier activates immediately.
- **🔒 Dual-Layer Cursor Lock (`ClipCursor` + `WH_MOUSE_LL`):**  
  Locks the cursor inside your active monitor bounds directly inside the Windows kernel (`ClipCursor`), backed by a low-level mouse hook.
- **🪟 Active Window Guard & Auto-Rescue:**  
  Prevents windows from being dragged or dropped onto powered-off monitors. When a secondary monitor is turned off, any windows left on it are automatically rescued back onto your main screen.
- **🚀 Smart Aero Snap Redirection:**  
  If Windows Aero Snap attempts to maximize a window onto a powered-off monitor above your primary screen, GhostScreenGuard intercepts it in real time (`EVENT_OBJECT_LOCATIONCHANGE`) and maximizes the window on your active primary screen instead.
- **📐 Windows 11 Snap Layouts Compatible:**  
  Allows your cursor to reach the exact top edge (`Y = 0`) while dragging so the **Windows 11 Snap Layouts bar** at the top of your screen remains 100% functional.
- **⚙️ Configurable Screen Values & Per-Monitor Modes (GUI):**  
  Double-click the tray icon to inspect all detected displays, override modes (`Auto DDC/CI`, `Always Active`, `Always Ghost`), or configure custom pixel boundary coordinates (`Min X`, `Min Y`, `Max X`, `Max Y`).
- **🪶 Zero Dependencies:**  
  Written in pure C# / Win32 P/Invoke (~25 KB executable). Compiles out-of-the-box on any Windows 10/11 PC using the built-in .NET compiler—no Visual Studio or third-party installers required.

---

## 🚀 Quick Start (Build & Run)

Clone the repository and run the included PowerShell build script:

```powershell
git clone https://github.com/Kinimod9/GhostScreenGuard.git
cd GhostScreenGuard
.\build.ps1 -Run
```

The compiled executable is placed in `dist\GhostScreenGuard.exe`.

---

## 🇩🇪 Deutsche Beschreibung

### 💡 Das Problem
Moderne Monitore und Fernseher (über DisplayPort oder HDMI) halten das Signal für Windows auch dann aufrecht, wenn sie am Gerät ausgeschaltet sind oder im Standby schlafen. Für Windows existiert dieser „Geister-Bildschirm“ weiter:
- Der **Mauszeiger** verschwindet im Nichts.
- **Fenster** rutschen auf den dunklen Bildschirm.
- Die **Windows-Großmach-Funktion (Aero Snap)** schiebt Fenster beim Ziehen an den oberen Rand versehentlich auf den ausgeschalteten oberen Bildschirm.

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

### 🛠️ Kompilieren & Starten
Auf jedem Windows 10/11 PC ohne Zusatzsoftware direkt in PowerShell ausführbar:

```powershell
git clone https://github.com/Kinimod9/GhostScreenGuard.git
cd GhostScreenGuard
.\build.ps1 -Run
```

---

## 📄 License

Licensed under the [MIT License](LICENSE).
