using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace GhostScreenGuard
{
    public class DetectedMonitorInfo
    {
        public string DeviceName { get; set; }
        public string Description { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsConnected { get; set; }
        public Program.RECT Bounds { get; set; }
        public bool DdcSupported { get; set; }
        public uint VcpPowerValue { get; set; }
        public bool IsConsideredActive { get; set; }
    }

    public static class Program
    {
        private const int WH_MOUSE_LL = 14;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;

        private const uint MONITORINFOF_PRIMARY = 0x00000001;

        private const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        private const uint WINEVENT_SKIPOWNPROCESS = 0x0002;
        private const uint EVENT_SYSTEM_MOVESIZESTART = 0x000A;
        private const uint EVENT_SYSTEM_MOVESIZEEND = 0x000B;
        private const uint EVENT_OBJECT_LOCATIONCHANGE = 0x800B;

        private const uint SWP_NOZORDER = 0x0004;
        private const uint SWP_NOACTIVATE = 0x0010;

        private const int VK_LBUTTON = 0x01;
        private const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
        private const int SW_MAXIMIZE = 3;
        private const int SW_RESTORE = 9;
        private const uint GA_ROOT = 2;

        private static GuardConfig _config;
        private static SettingsForm _settingsForm;

        private static IntPtr _mouseHookId = IntPtr.Zero;
        private static LowLevelMouseProc _mouseProc = HookCallback;
        private static IntPtr _winEventHookMoveId = IntPtr.Zero;
        private static IntPtr _winEventHookLocId = IntPtr.Zero;
        private static WinEventDelegate _winEventProc = WinEventCallback;

        private static volatile bool _isPaused = false;
        private static volatile bool _hasGhostMonitors = false;
        private static volatile int _ghostMonitorCount = 0;
        private static volatile int _offMonitorCount = 0;
        private static volatile int _lastGhostMonitorCount = 0;

        private static volatile int _activeLeft = 0;
        private static volatile int _activeTop = 0;
        private static volatile int _activeRight = 5120;
        private static volatile int _activeBottom = 1440;

        private static volatile bool _guardTopEdge = false;
        private static volatile bool _guardBottomEdge = false;
        private static volatile bool _guardLeftEdge = false;
        private static volatile bool _guardRightEdge = false;

        private static volatile bool _clipApplied = false;
        private static volatile bool _inClampWindow = false;

        private static Icon _iconActiveGuard;
        private static Icon _iconReady;
        private static Icon _iconPaused;

        private static NotifyIcon _trayIcon;
        private static ToolStripMenuItem _statusItem;
        private static ToolStripMenuItem _boundsInfoItem;
        private static System.Threading.Timer _pollTimer;
        private static System.Windows.Forms.Timer _guardTimer;
        private static readonly object _pollLock = new object();
        private static List<DetectedMonitorInfo> _lastDetectedMonitors = new List<DetectedMonitorInfo>();
        private static readonly Dictionary<string, DetectedMonitorInfo> _knownSecondaryMonitors = new Dictionary<string, DetectedMonitorInfo>(StringComparer.OrdinalIgnoreCase);

        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
        private delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);
        private delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, IntPtr lprcMonitor, IntPtr dwData);
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int left, top, right, bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MONITORINFOEX
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct PHYSICAL_MONITOR
        {
            public IntPtr hPhysicalMonitor;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szPhysicalMonitorDescription;
        }

        [DllImport("user32.dll")]
        private static extern bool SetProcessDPIAware();

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetCursorPos(int X, int Y);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ClipCursor(ref RECT lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ClipCursor(IntPtr lpRect);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool GetClipCursor(out RECT lprc);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFOEX lpmi);

        [DllImport("user32.dll")]
        private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, out uint pdwNumberOfPhysicalMonitors);

        [DllImport("dxva2.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr hMonitor, uint dwPhysicalMonitorArraySize, [Out] PHYSICAL_MONITOR[] pPhysicalMonitorArray);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool GetVCPFeatureAndVCPFeatureReply(IntPtr hMonitor, byte bVCPCode, IntPtr pvct, out uint pdwCurrentValue, out uint pdwMaximumValue);

        [DllImport("dxva2.dll", SetLastError = true)]
        private static extern bool DestroyPhysicalMonitors(uint dwPhysicalMonitorArraySize, [In] PHYSICAL_MONITOR[] pPhysicalMonitorArray);

        [DllImport("user32.dll")]
        private static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);

        [DllImport("user32.dll")]
        private static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("dwmapi.dll")]
        private static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out RECT pvAttribute, int cbAttribute);

        [DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll")]
        private static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool IsZoomed(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);

        [STAThread]
        static void Main()
        {
            SetProcessDPIAware();

            bool createdNew;
            using (Mutex mutex = new Mutex(true, "GhostScreenGuard_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                _iconActiveGuard = CreateMonitorBadgeIcon(Color.FromArgb(0, 210, 170), Color.FromArgb(16, 185, 129), true);
                _iconReady = CreateMonitorBadgeIcon(Color.FromArgb(56, 189, 248), Color.FromArgb(37, 99, 235), false);
                _iconPaused = CreateMonitorBadgeIcon(Color.FromArgb(251, 191, 36), Color.FromArgb(217, 119, 6), false);

                _config = GuardConfig.Load();
                if (_config.KnownMonitors != null)
                {
                    foreach (var km in _config.KnownMonitors)
                    {
                        if (!string.IsNullOrEmpty(km.DeviceName))
                        {
                            _knownSecondaryMonitors[km.DeviceName] = new DetectedMonitorInfo
                            {
                                DeviceName = km.DeviceName,
                                Description = km.Description,
                                IsPrimary = false,
                                IsConnected = false,
                                Bounds = new RECT { left = km.Left, top = km.Top, right = km.Right, bottom = km.Bottom },
                                DdcSupported = true,
                                VcpPowerValue = 5,
                                IsConsideredActive = false
                            };
                        }
                    }
                }
                UpdateMonitorState(null);

                _statusItem = new ToolStripMenuItem("Checking status...") { Enabled = false };
                _boundsInfoItem = new ToolStripMenuItem("Active Bounds: -") { Enabled = false };

                var settingsItem = new ToolStripMenuItem("Settings && Screen Bounds...");
                settingsItem.Font = new Font(settingsItem.Font, FontStyle.Bold);
                settingsItem.Click += (s, e) => OpenSettingsDialog();

                var rescueItem = new ToolStripMenuItem("Rescue All Windows to Primary Monitor");
                rescueItem.Click += (s, e) => RescueAllWindows();

                var rescanItem = new ToolStripMenuItem("Rescan Monitors Now (DDC/CI)");
                rescanItem.Click += (s, e) => ThreadPool.QueueUserWorkItem(_ => UpdateMonitorState(null));

                var pauseItem = new ToolStripMenuItem("Pause Guard Temporarily") { CheckOnClick = true, Checked = false };
                pauseItem.CheckedChanged += (s, e) =>
                {
                    _isPaused = pauseItem.Checked;
                    if (_isPaused)
                    {
                        ClipCursor(IntPtr.Zero);
                        _clipApplied = false;
                    }
                    else
                    {
                        ApplyCursorClip();
                        RescueAllWindows();
                    }
                    UpdateTrayStatus();
                };

                var exitItem = new ToolStripMenuItem("Exit");
                exitItem.Click += (s, e) =>
                {
                    ClipCursor(IntPtr.Zero);
                    _trayIcon.Visible = false;
                    Application.Exit();
                };

                var menu = new ContextMenuStrip();
                menu.Items.Add(_statusItem);
                menu.Items.Add(_boundsInfoItem);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(settingsItem);
                menu.Items.Add(rescueItem);
                menu.Items.Add(rescanItem);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(pauseItem);
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add(exitItem);

                _trayIcon = new NotifyIcon
                {
                    Icon = _iconReady,
                    Text = "GhostScreenGuard: Initializing...",
                    ContextMenuStrip = menu,
                    Visible = true
                };
                _trayIcon.DoubleClick += (s, e) => OpenSettingsDialog();

                UpdateTrayStatus();
                ApplyCursorClip();
                RescueAllWindows();

                _mouseHookId = SetHook(_mouseProc);

                _winEventHookMoveId = SetWinEventHook(
                    EVENT_SYSTEM_MOVESIZESTART,
                    EVENT_SYSTEM_MOVESIZEEND,
                    IntPtr.Zero,
                    _winEventProc,
                    0,
                    0,
                    WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS
                );

                _winEventHookLocId = SetWinEventHook(
                    EVENT_OBJECT_LOCATIONCHANGE,
                    EVENT_OBJECT_LOCATIONCHANGE,
                    IntPtr.Zero,
                    _winEventProc,
                    0,
                    0,
                    WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS
                );

                // Lightweight 500ms timer only to maintain kernel ClipCursor if reset by Windows (0.00% CPU load)
                _guardTimer = new System.Windows.Forms.Timer { Interval = 500 };
                _guardTimer.Tick += GuardTimer_Tick;
                _guardTimer.Start();

                int pollMs = Math.Max(1500, _config.PollIntervalMs);
                _pollTimer = new System.Threading.Timer(UpdateMonitorState, null, pollMs, pollMs);

                Application.Run();

                ClipCursor(IntPtr.Zero);
                _guardTimer.Stop();
                _pollTimer.Dispose();
                if (_mouseHookId != IntPtr.Zero)
                {
                    UnhookWindowsHookEx(_mouseHookId);
                }
                if (_winEventHookMoveId != IntPtr.Zero)
                {
                    UnhookWinEvent(_winEventHookMoveId);
                }
                if (_winEventHookLocId != IntPtr.Zero)
                {
                    UnhookWinEvent(_winEventHookLocId);
                }
            }
        }

        public static Icon CreateMonitorBadgeIcon(Color borderColor, Color fillColor, bool drawLockShield)
        {
            using (Bitmap bmp = new Bitmap(32, 32))
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Monitor screen body
                using (SolidBrush bodyBrush = new SolidBrush(Color.FromArgb(24, 30, 42)))
                using (Pen borderPen = new Pen(borderColor, 2.5f))
                {
                    g.FillRectangle(bodyBrush, 3, 4, 26, 17);
                    g.DrawRectangle(borderPen, 3, 4, 26, 17);

                    // Stand neck & base
                    g.DrawLine(borderPen, 16, 21, 16, 26);
                    g.DrawLine(borderPen, 10, 26, 22, 26);
                }

                // Inner screen glow / shield badge
                using (SolidBrush badgeBrush = new SolidBrush(fillColor))
                {
                    if (drawLockShield)
                    {
                        Point[] shieldPts = new Point[]
                        {
                            new Point(16, 7),
                            new Point(22, 9),
                            new Point(22, 14),
                            new Point(16, 18),
                            new Point(10, 14),
                            new Point(10, 9)
                        };
                        g.FillPolygon(badgeBrush, shieldPts);
                    }
                    else
                    {
                        g.FillEllipse(badgeBrush, 12, 8, 8, 8);
                    }
                }

                IntPtr hIcon = bmp.GetHicon();
                Icon cloned = (Icon)Icon.FromHandle(hIcon).Clone();
                DestroyIcon(hIcon);
                return cloned;
            }
        }

        private static void OpenSettingsDialog()
        {
            if (_settingsForm != null && !_settingsForm.IsDisposed)
            {
                _settingsForm.BringToFront();
                _settingsForm.Activate();
                return;
            }

            _settingsForm = new SettingsForm(
                _config,
                _iconActiveGuard,
                (forcePoll) =>
                {
                    if (forcePoll)
                    {
                        ThreadPool.QueueUserWorkItem(_ => UpdateMonitorState(null));
                    }
                    lock (_pollLock)
                    {
                        return new List<DetectedMonitorInfo>(_lastDetectedMonitors);
                    }
                },
                () =>
                {
                    int pollMs = Math.Max(1000, _config.PollIntervalMs);
                    _pollTimer.Change(0, pollMs);
                    ClipCursor(IntPtr.Zero);
                    _clipApplied = false;
                    ThreadPool.QueueUserWorkItem(_ => UpdateMonitorState(null));
                    ApplyCursorClip();
                    RescueAllWindows();
                },
                () => RescueAllWindows()
            );
            _settingsForm.Show();
        }

        private static IntPtr SetHook(LowLevelMouseProc proc)
        {
            using (var curProcess = System.Diagnostics.Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(WH_MOUSE_LL, proc, GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private static bool IsGuardCurrentlyEnforcing()
        {
            if (_isPaused) return false;
            return _hasGhostMonitors || _config.CustomBoundsEnabled;
        }

        private static bool IsLeftButtonDown()
        {
            return (GetAsyncKeyState(VK_LBUTTON) & 0x8000) != 0;
        }

        private static bool GetVisibleWindowRect(IntPtr hWnd, out RECT rect)
        {
            rect = new RECT();
            if (hWnd == IntPtr.Zero) return false;
            if (DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out rect, Marshal.SizeOf(typeof(RECT))) == 0)
            {
                return true;
            }
            return GetWindowRect(hWnd, out rect);
        }

        private static void ApplyCursorClip()
        {
            if (!IsGuardCurrentlyEnforcing() || !_config.UseKernelClipCursor)
            {
                if (_clipApplied)
                {
                    ClipCursor(IntPtr.Zero);
                    _clipApplied = false;
                }
                return;
            }

            RECT curClip;
            if (GetClipCursor(out curClip))
            {
                bool needsClip = false;
                if (_guardTopEdge && curClip.top < _activeTop) needsClip = true;
                if (_guardBottomEdge && curClip.bottom > _activeBottom) needsClip = true;
                if (_guardLeftEdge && curClip.left < _activeLeft) needsClip = true;
                if (_guardRightEdge && curClip.right > _activeRight) needsClip = true;

                if (needsClip)
                {
                    RECT newClip = new RECT
                    {
                        left = _guardLeftEdge ? Math.Max(curClip.left, _activeLeft) : curClip.left,
                        top = _guardTopEdge ? Math.Max(curClip.top, _activeTop) : curClip.top,
                        right = _guardRightEdge ? Math.Min(curClip.right, _activeRight) : curClip.right,
                        bottom = _guardBottomEdge ? Math.Min(curClip.bottom, _activeBottom) : curClip.bottom
                    };
                    ClipCursor(ref newClip);
                    _clipApplied = true;
                }
            }
        }

        private static void WinEventCallback(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (!IsGuardCurrentlyEnforcing() || !_config.BlockWindowsOnGhostScreens)
                return;

            if (eventType == EVENT_SYSTEM_MOVESIZEEND)
            {
                if (hwnd != IntPtr.Zero)
                {
                    ClampWindowToActiveBounds(hwnd);
                }
            }
            else if (eventType == EVENT_OBJECT_LOCATIONCHANGE)
            {
                if (idObject != 0 || idChild != 0 || hwnd == IntPtr.Zero)
                    return;

                // Fast memory check via GetWindowRect before doing any deeper inspection (zero CPU / zero DWM IPC overhead)
                RECT fastRect;
                if (!GetWindowRect(hwnd, out fastRect))
                    return;

                bool mightViolate =
                    (_guardTopEdge && fastRect.top < _activeTop - 12) ||
                    (_guardBottomEdge && fastRect.bottom > _activeBottom + 12) ||
                    (_guardLeftEdge && fastRect.left < _activeLeft - 12) ||
                    (_guardRightEdge && fastRect.right > _activeRight + 12);

                if (!mightViolate)
                    return;

                if (GetAncestor(hwnd, GA_ROOT) != hwnd)
                    return;

                if (!_config.AllowSnapLayoutsBar || !IsLeftButtonDown())
                {
                    ClampWindowToActiveBounds(hwnd);
                }
            }
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && IsGuardCurrentlyEnforcing() && _config.UseLowLevelMouseHook)
            {
                int msg = wParam.ToInt32();
                if (msg == WM_MOUSEMOVE || msg == WM_LBUTTONDOWN || msg == WM_LBUTTONUP)
                {
                    MSLLHOOKSTRUCT hookStruct = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));

                    int x = hookStruct.pt.x;
                    int y = hookStruct.pt.y;
                    bool outOfBounds = false;

                    if (_guardTopEdge && y < _activeTop) { y = _activeTop; outOfBounds = true; }
                    if (_guardBottomEdge && y >= _activeBottom) { y = _activeBottom - 1; outOfBounds = true; }
                    if (_guardLeftEdge && x < _activeLeft) { x = _activeLeft; outOfBounds = true; }
                    if (_guardRightEdge && x >= _activeRight) { x = _activeRight - 1; outOfBounds = true; }

                    if (outOfBounds)
                    {
                        if (x < _activeLeft) x = _activeLeft;
                        if (x >= _activeRight) x = _activeRight - 1;
                        if (y < _activeTop) y = _activeTop;
                        if (y >= _activeBottom) y = _activeBottom - 1;

                        SetCursorPos(x, y);

                        if (msg == WM_MOUSEMOVE)
                        {
                            return (IntPtr)1;
                        }
                    }
                }
            }
            return CallNextHookEx(_mouseHookId, nCode, wParam, lParam);
        }

        private static void GuardTimer_Tick(object sender, EventArgs e)
        {
            ApplyCursorClip();
        }

        private static bool IsSystemOrShellWindow(IntPtr hWnd)
        {
            StringBuilder sb = new StringBuilder(256);
            GetClassName(hWnd, sb, 256);
            string className = sb.ToString();
            if (className == "Shell_TrayWnd" ||
                className == "Shell_SecondaryTrayWnd" ||
                className == "Progman" ||
                className == "WorkerW" ||
                className == "Windows.UI.Core.CoreWindow" ||
                className == "XamlExplorerHostIslandWindow" ||
                className.StartsWith("HwndWrapper[PowerToys"))
            {
                return true;
            }
            return false;
        }

        private static bool IsPointOutsideGuardedBounds(int x, int y)
        {
            if (_guardTopEdge && y < _activeTop) return true;
            if (_guardBottomEdge && y >= _activeBottom) return true;
            if (_guardLeftEdge && x < _activeLeft) return true;
            if (_guardRightEdge && x >= _activeRight) return true;
            return false;
        }

        private static void ClampWindowToActiveBounds(IntPtr hWnd)
        {
            if (_inClampWindow) return;
            if (hWnd == IntPtr.Zero || !IsWindowVisible(hWnd) || IsIconic(hWnd))
                return;

            if (IsSystemOrShellWindow(hWnd))
                return;

            RECT visibleRect;
            if (!GetVisibleWindowRect(hWnd, out visibleRect))
                return;

            try
            {
                _inClampWindow = true;

                int centerX = (visibleRect.left + visibleRect.right) / 2;
                int centerY = (visibleRect.top + visibleRect.bottom) / 2;

                if (IsZoomed(hWnd))
                {
                    if (_config.RedirectAeroSnapMaximize && IsPointOutsideGuardedBounds(centerX, centerY))
                    {
                        ShowWindow(hWnd, SW_RESTORE);
                        RECT restoredRect;
                        GetWindowRect(hWnd, out restoredRect);
                        int rw = Math.Min(restoredRect.right - restoredRect.left, (_activeRight - _activeLeft) - 100);
                        int rh = Math.Min(restoredRect.bottom - restoredRect.top, (_activeBottom - _activeTop) - 100);
                        if (rw < 400) rw = 1000;
                        if (rh < 300) rh = 700;

                        int targetX = restoredRect.left;
                        if (targetX < _activeLeft + 50) targetX = _activeLeft + 50;
                        if (targetX + rw > _activeRight - 50) targetX = _activeRight - rw - 50;

                        int targetY = _activeTop + 50;
                        SetWindowPos(hWnd, IntPtr.Zero, targetX, targetY, rw, rh, SWP_NOZORDER | SWP_NOACTIVATE);
                        ShowWindow(hWnd, SW_MAXIMIZE);
                    }
                    return;
                }

                bool violatesTop = _guardTopEdge && visibleRect.top < _activeTop;
                bool violatesBottom = _guardBottomEdge && visibleRect.bottom > _activeBottom && centerY > _activeBottom;
                bool violatesLeft = _guardLeftEdge && visibleRect.left < _activeLeft && centerX < _activeLeft;
                bool violatesRight = _guardRightEdge && visibleRect.right > _activeRight && centerX > _activeRight;

                if (violatesTop || violatesBottom || violatesLeft || violatesRight)
                {
                    RECT fullRect;
                    GetWindowRect(hWnd, out fullRect);
                    int width = fullRect.right - fullRect.left;
                    int height = fullRect.bottom - fullRect.top;
                    if (width <= 0 || height <= 0) return;

                    int visWidth = visibleRect.right - visibleRect.left;

                    if (_config.RedirectAeroSnapMaximize && violatesTop && visibleRect.top <= (_activeTop - 900) && visWidth >= 1800)
                    {
                        SetWindowPos(hWnd, IntPtr.Zero, _activeLeft + 100, _activeTop + 50, 1200, 800, SWP_NOZORDER | SWP_NOACTIVATE);
                        ShowWindow(hWnd, SW_MAXIMIZE);
                        return;
                    }

                    int newLeft = fullRect.left;
                    int newTop = fullRect.top;

                    if (violatesTop)
                    {
                        if (visibleRect.bottom <= _activeTop + 40)
                        {
                            newTop = _activeTop;
                            if (newLeft < _activeLeft) newLeft = _activeLeft;
                            if (newLeft + width > _activeRight) newLeft = Math.Max(_activeLeft, _activeRight - width);
                        }
                        else
                        {
                            int deltaY = _activeTop - visibleRect.top;
                            newTop = fullRect.top + deltaY;
                        }
                    }
                    else if (violatesBottom)
                    {
                        newTop = Math.Max(_activeTop, _activeBottom - height - 48);
                    }

                    if (violatesLeft)
                    {
                        newLeft = _activeLeft;
                    }
                    else if (violatesRight)
                    {
                        newLeft = Math.Max(_activeLeft, _activeRight - width);
                    }

                    SetWindowPos(hWnd, IntPtr.Zero, newLeft, newTop, width, height, SWP_NOZORDER | SWP_NOACTIVATE);
                }
            }
            finally
            {
                _inClampWindow = false;
            }
        }

        private static void CheckAllWindows()
        {
            EnumWindows(delegate (IntPtr hWnd, IntPtr lParam)
            {
                if (IsWindowVisible(hWnd) && !IsIconic(hWnd))
                {
                    RECT fastRect;
                    if (GetWindowRect(hWnd, out fastRect))
                    {
                        int cx = (fastRect.left + fastRect.right) / 2;
                        int cy = (fastRect.top + fastRect.bottom) / 2;
                        if ((_guardTopEdge && fastRect.top < _activeTop - 12) || IsPointOutsideGuardedBounds(cx, cy))
                        {
                            ClampWindowToActiveBounds(hWnd);
                        }
                    }
                }
                return true;
            }, IntPtr.Zero);
        }

        public static void RescueAllWindows()
        {
            CheckAllWindows();
        }

        private static void UpdateMonitorState(object state)
        {
            if (!Monitor.TryEnter(_pollLock)) return;
            try
            {
                List<DetectedMonitorInfo> detected = new List<DetectedMonitorInfo>();
                HashSet<string> connectedDevices = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, delegate (IntPtr hMon, IntPtr hdc, IntPtr lprc, IntPtr data)
                {
                    MONITORINFOEX mi = new MONITORINFOEX();
                    mi.cbSize = Marshal.SizeOf(typeof(MONITORINFOEX));
                    if (GetMonitorInfo(hMon, ref mi))
                    {
                        bool isPrimary = (mi.dwFlags & MONITORINFOF_PRIMARY) != 0 || (mi.rcMonitor.left == 0 && mi.rcMonitor.top == 0);
                        string desc = mi.szDevice;
                        bool ddcOk = false;
                        uint vcpVal = _config.VcpActiveValue;

                        MonitorGuardMode mode = _config.GetModeForMonitor(mi.szDevice);

                        // Performance optimization: Only query DDC/CI over the GPU I2C bus on SECONDARY monitors!
                        // Skipping DDC/CI polling on the Primary monitor completely eliminates DisplayPort AUX channel stalls on 240Hz displays.
                        if (isPrimary && mode == MonitorGuardMode.AutoDdcCi)
                        {
                            ddcOk = true;
                            vcpVal = _config.VcpActiveValue;
                        }
                        else
                        {
                            uint count = 0;
                            if (GetNumberOfPhysicalMonitorsFromHMONITOR(hMon, out count) && count > 0)
                            {
                                var mons = new PHYSICAL_MONITOR[count];
                                if (GetPhysicalMonitorsFromHMONITOR(hMon, count, mons))
                                {
                                    foreach (var m in mons)
                                    {
                                        if (!string.IsNullOrEmpty(m.szPhysicalMonitorDescription))
                                        {
                                            desc = m.szPhysicalMonitorDescription;
                                        }
                                        uint cur = 0, max = 0;
                                        if (GetVCPFeatureAndVCPFeatureReply(m.hPhysicalMonitor, _config.VcpPowerCode, IntPtr.Zero, out cur, out max))
                                        {
                                            ddcOk = true;
                                            vcpVal = cur;
                                        }
                                    }
                                    DestroyPhysicalMonitors(count, mons);
                                }
                            }
                        }

                        bool isActive;
                        if (mode == MonitorGuardMode.AlwaysActive)
                        {
                            isActive = true;
                        }
                        else if (mode == MonitorGuardMode.AlwaysGhost)
                        {
                            isActive = false;
                        }
                        else
                        {
                            if (ddcOk)
                            {
                                isActive = (vcpVal == _config.VcpActiveValue);
                            }
                            else
                            {
                                isActive = isPrimary;
                            }
                        }

                        var info = new DetectedMonitorInfo
                        {
                            DeviceName = mi.szDevice,
                            Description = desc,
                            IsPrimary = isPrimary,
                            IsConnected = true,
                            Bounds = mi.rcMonitor,
                            DdcSupported = ddcOk,
                            VcpPowerValue = vcpVal,
                            IsConsideredActive = isActive
                        };

                        detected.Add(info);
                        connectedDevices.Add(mi.szDevice);

                        if (!isPrimary)
                        {
                            if (_knownSecondaryMonitors.ContainsKey(mi.szDevice) &&
                                !string.IsNullOrEmpty(_knownSecondaryMonitors[mi.szDevice].Description) &&
                                (string.IsNullOrEmpty(info.Description) || info.Description == "Generic PnP Monitor" || info.Description == mi.szDevice))
                            {
                                info.Description = _knownSecondaryMonitors[mi.szDevice].Description;
                            }
                            _knownSecondaryMonitors[mi.szDevice] = info;
                            if (_config.UpsertKnownMonitor(mi.szDevice, info.Description, mi.rcMonitor.left, mi.rcMonitor.top, mi.rcMonitor.right, mi.rcMonitor.bottom))
                            {
                                _config.Save();
                            }
                        }
                    }
                    return true;
                }, IntPtr.Zero);

                // Ensure at least one monitor is active
                bool anyActive = false;
                foreach (var d in detected)
                {
                    if (d.IsConsideredActive) { anyActive = true; break; }
                }
                if (!anyActive && detected.Count > 0)
                {
                    foreach (var d in detected)
                    {
                        if (d.IsPrimary) { d.IsConsideredActive = true; anyActive = true; break; }
                    }
                    if (!anyActive) detected[0].IsConsideredActive = true;
                }

                int minX = int.MaxValue, minY = int.MaxValue, maxX = int.MinValue, maxY = int.MinValue;
                int ghostCount = 0;
                int totalOffCount = 0;

                foreach (var d in detected)
                {
                    if (d.IsConsideredActive)
                    {
                        if (d.Bounds.left < minX) minX = d.Bounds.left;
                        if (d.Bounds.top < minY) minY = d.Bounds.top;
                        if (d.Bounds.right > maxX) maxX = d.Bounds.right;
                        if (d.Bounds.bottom > maxY) maxY = d.Bounds.bottom;
                    }
                    else
                    {
                        ghostCount++;
                        totalOffCount++;
                    }
                }

                // Append any previously known secondary monitors that are currently Hard-Off (HPD disconnected in Windows)
                foreach (var kvp in _knownSecondaryMonitors)
                {
                    if (!connectedDevices.Contains(kvp.Key))
                    {
                        var prev = kvp.Value;
                        MonitorGuardMode discMode = _config.GetModeForMonitor(prev.DeviceName);
                        bool discActive = (discMode == MonitorGuardMode.AlwaysActive);
                        if (!discActive)
                        {
                            totalOffCount++;
                        }
                        detected.Add(new DetectedMonitorInfo
                        {
                            DeviceName = prev.DeviceName,
                            Description = prev.Description,
                            IsPrimary = false,
                            IsConnected = false,
                            Bounds = prev.Bounds,
                            DdcSupported = true,
                            VcpPowerValue = 5,
                            IsConsideredActive = discActive
                        });
                    }
                }

                if (_config.CustomBoundsEnabled)
                {
                    _activeLeft = _config.CustomLeft;
                    _activeTop = _config.CustomTop;
                    _activeRight = _config.CustomRight;
                    _activeBottom = _config.CustomBottom;
                    _guardTopEdge = true;
                    _guardBottomEdge = true;
                    _guardLeftEdge = true;
                    _guardRightEdge = true;
                }
                else if (minX != int.MaxValue)
                {
                    _activeLeft = minX;
                    _activeTop = minY;
                    _activeRight = maxX;
                    _activeBottom = maxY;

                    bool gTop = false, gBottom = false, gLeft = false, gRight = false;
                    foreach (var d in detected)
                    {
                        if (d.IsConnected && !d.IsConsideredActive)
                        {
                            if (d.Bounds.top < _activeTop) gTop = true;
                            if (d.Bounds.bottom > _activeBottom) gBottom = true;
                            if (d.Bounds.left < _activeLeft) gLeft = true;
                            if (d.Bounds.right > _activeRight) gRight = true;
                        }
                    }
                    _guardTopEdge = gTop;
                    _guardBottomEdge = gBottom;
                    _guardLeftEdge = gLeft;
                    _guardRightEdge = gRight;
                }

                _lastDetectedMonitors = detected;
                _ghostMonitorCount = ghostCount;
                _offMonitorCount = totalOffCount;
                _hasGhostMonitors = (ghostCount > 0);

                if (_config.AutoRescueWindowsOnPowerOff && _ghostMonitorCount > _lastGhostMonitorCount)
                {
                    RescueAllWindows();
                }
                _lastGhostMonitorCount = _ghostMonitorCount;

                UpdateTrayStatus();
            }
            catch
            {
            }
            finally
            {
                Monitor.Exit(_pollLock);
            }
        }

        private static void UpdateTrayStatus()
        {
            if (_trayIcon == null || _statusItem == null || _boundsInfoItem == null) return;

            string statusText;
            string tooltipText;
            Icon targetIcon;

            if (_isPaused)
            {
                statusText = "Status: PAUSED (All Monitors unlocked)";
                tooltipText = "GhostScreenGuard: PAUSED";
                targetIcon = _iconPaused;
            }
            else if (_hasGhostMonitors || _offMonitorCount > 0 || _config.CustomBoundsEnabled)
            {
                int offCnt = Math.Max(_ghostMonitorCount, _offMonitorCount);
                string monLabel = (offCnt <= 1) ? "1 Monitor off" : (offCnt + " Monitors off");
                statusText = "Status: ACTIVE (" + monLabel + " - Guarding)";
                tooltipText = "GhostScreenGuard: ACTIVE (" + monLabel + ")";
                targetIcon = _iconActiveGuard;
            }
            else
            {
                statusText = "Status: READY (All Monitors on)";
                tooltipText = "GhostScreenGuard: READY (Monitor on)";
                targetIcon = _iconReady;
            }

            string boundsText = "Active Bounds: [" + _activeLeft + ", " + _activeTop + "] to [" + _activeRight + ", " + _activeBottom + "]";

            if (tooltipText.Length > 63)
            {
                tooltipText = tooltipText.Substring(0, 63);
            }

            if (_statusItem.Owner != null && _statusItem.Owner.InvokeRequired)
            {
                _statusItem.Owner.BeginInvoke((MethodInvoker)delegate
                {
                    _trayIcon.Text = tooltipText;
                    if (targetIcon != null && _trayIcon.Icon != targetIcon) _trayIcon.Icon = targetIcon;
                    _statusItem.Text = statusText;
                    _boundsInfoItem.Text = boundsText;
                });
            }
            else
            {
                _trayIcon.Text = tooltipText;
                if (targetIcon != null && _trayIcon.Icon != targetIcon) _trayIcon.Icon = targetIcon;
                _statusItem.Text = statusText;
                _boundsInfoItem.Text = boundsText;
            }
        }
    }
}
