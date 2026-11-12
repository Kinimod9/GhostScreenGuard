using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace GhostScreenGuard
{
    public class SettingsForm : Form
    {
        private readonly GuardConfig _config;
        private readonly Action _onConfigSaved;
        private readonly Action _onRescueRequested;
        private readonly Func<bool, List<DetectedMonitorInfo>> _getMonitorsFunc;
        private Timer _autoRefreshTimer;

        private ListView _monitorListView;
        private ComboBox _modeComboBox;
        private Button _applyModeBtn;
        private Button _refreshMonitorsBtn;

        private CheckBox _customBoundsCheck;
        private NumericUpDown _numLeft;
        private NumericUpDown _numTop;
        private NumericUpDown _numRight;
        private NumericUpDown _numBottom;
        private Button _fillPrimaryBoundsBtn;

        private NumericUpDown _numPollInterval;
        private CheckBox _chkKernelClip;
        private CheckBox _chkMouseHook;
        private CheckBox _chkBlockWindows;
        private CheckBox _chkRedirectAeroSnap;
        private CheckBox _chkAllowSnapLayouts;
        private CheckBox _chkAutoRescue;
        private CheckBox _chkAutostart;

        public SettingsForm(
            GuardConfig config,
            Icon appIcon,
            Func<bool, List<DetectedMonitorInfo>> getMonitorsFunc,
            Action onConfigSaved,
            Action onRescueRequested)
        {
            _config = config;
            _getMonitorsFunc = getMonitorsFunc;
            _onConfigSaved = onConfigSaved;
            _onRescueRequested = onRescueRequested;

            if (appIcon != null)
            {
                Icon = appIcon;
            }

            InitializeUi();
            LoadValuesFromConfig();
            RefreshMonitorList(false);

            _autoRefreshTimer = new Timer { Interval = 1000 };
            _autoRefreshTimer.Tick += (s, e) => RefreshMonitorList(false);
            _autoRefreshTimer.Start();

            FormClosed += (s, e) =>
            {
                if (_autoRefreshTimer != null)
                {
                    _autoRefreshTimer.Stop();
                    _autoRefreshTimer.Dispose();
                }
            };
        }

        private void InitializeUi()
        {
            Text = "GhostScreenGuard – Settings & Screen Bounds";
            Size = new Size(760, 650);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // 1. Monitors Group
            GroupBox grpMonitors = new GroupBox
            {
                Text = "1. Detected Monitors & Guard Mode",
                Location = new Point(14, 12),
                Size = new Size(716, 205)
            };

            _monitorListView = new ListView
            {
                Location = new Point(12, 24),
                Size = new Size(692, 130),
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                MultiSelect = false
            };
            _monitorListView.Columns.Add("Display", 110);
            _monitorListView.Columns.Add("Role", 80);
            _monitorListView.Columns.Add("Position (X, Y)", 115);
            _monitorListView.Columns.Add("Resolution (W × H)", 120);
            _monitorListView.Columns.Add("DDC/CI Power", 120);
            _monitorListView.Columns.Add("Guard Mode", 135);
            _monitorListView.SelectedIndexChanged += MonitorListView_SelectedIndexChanged;

            Label lblMode = new Label
            {
                Text = "Mode for selected monitor:",
                Location = new Point(12, 166),
                AutoSize = true
            };

            _modeComboBox = new ComboBox
            {
                Location = new Point(180, 162),
                Size = new Size(215, 24),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _modeComboBox.Items.Add("Auto (DDC/CI Power)");
            _modeComboBox.Items.Add("Always Active (Unlocked)");
            _modeComboBox.Items.Add("Always Ghost (Monitor off)");
            _modeComboBox.SelectedIndex = 0;

            _applyModeBtn = new Button
            {
                Text = "Apply Mode",
                Location = new Point(405, 161),
                Size = new Size(110, 26)
            };
            _applyModeBtn.Click += ApplyModeBtn_Click;

            _refreshMonitorsBtn = new Button
            {
                Text = "Rescan (Auto 1s)",
                Location = new Point(594, 161),
                Size = new Size(110, 26)
            };
            _refreshMonitorsBtn.Click += (s, e) => RefreshMonitorList(true);

            grpMonitors.Controls.Add(_monitorListView);
            grpMonitors.Controls.Add(lblMode);
            grpMonitors.Controls.Add(_modeComboBox);
            grpMonitors.Controls.Add(_applyModeBtn);
            grpMonitors.Controls.Add(_refreshMonitorsBtn);

            // 2. Screen Boundary Values Group
            GroupBox grpBounds = new GroupBox
            {
                Text = "2. Configurable Screen Boundaries (Allowed Area for Mouse & Windows)",
                Location = new Point(14, 226),
                Size = new Size(716, 118)
            };

            _customBoundsCheck = new CheckBox
            {
                Text = "Enforce custom screen coordinates (instead of auto-calculating from active monitors)",
                Location = new Point(14, 25),
                AutoSize = true
            };
            _customBoundsCheck.CheckedChanged += (s, e) => UpdateBoundsInputsState();

            Label lblLeft = new Label { Text = "Left (Min X):", Location = new Point(14, 62), AutoSize = true };
            _numLeft = CreateCoordNumeric(new Point(95, 59));

            Label lblTop = new Label { Text = "Top (Min Y):", Location = new Point(190, 62), AutoSize = true };
            _numTop = CreateCoordNumeric(new Point(272, 59));

            Label lblRight = new Label { Text = "Right (Max X):", Location = new Point(368, 62), AutoSize = true };
            _numRight = CreateCoordNumeric(new Point(460, 59));

            Label lblBottom = new Label { Text = "Bottom (Max Y):", Location = new Point(550, 62), AutoSize = true };
            _numBottom = CreateCoordNumeric(new Point(646, 59), 58);

            _fillPrimaryBoundsBtn = new Button
            {
                Text = "Load Primary Monitor Bounds",
                Location = new Point(14, 86),
                Size = new Size(240, 24)
            };
            _fillPrimaryBoundsBtn.Click += FillPrimaryBoundsBtn_Click;

            grpBounds.Controls.Add(_customBoundsCheck);
            grpBounds.Controls.Add(lblLeft);
            grpBounds.Controls.Add(_numLeft);
            grpBounds.Controls.Add(lblTop);
            grpBounds.Controls.Add(_numTop);
            grpBounds.Controls.Add(lblRight);
            grpBounds.Controls.Add(_numRight);
            grpBounds.Controls.Add(lblBottom);
            grpBounds.Controls.Add(_numBottom);
            grpBounds.Controls.Add(_fillPrimaryBoundsBtn);

            // 3. Behavior & Protection Options Group
            GroupBox grpOptions = new GroupBox
            {
                Text = "3. Protection Behavior & Windows Integration",
                Location = new Point(14, 352),
                Size = new Size(716, 205)
            };

            _chkKernelClip = new CheckBox
            {
                Text = "Enable Kernel ClipCursor (locks mouse cursor inside active monitor bounds at kernel level)",
                Location = new Point(14, 26),
                AutoSize = true
            };

            _chkMouseHook = new CheckBox
            {
                Text = "Enable Low-Level Mouse Hook (additional edge bounce protection)",
                Location = new Point(14, 52),
                AutoSize = true
            };

            _chkBlockWindows = new CheckBox
            {
                Text = "Prevent windows from being moved onto powered-off Ghost Screens",
                Location = new Point(14, 78),
                AutoSize = true
            };

            _chkRedirectAeroSnap = new CheckBox
            {
                Text = "Redirect Windows Aero Snap (Maximize) from Ghost Screens back to Primary Monitor",
                Location = new Point(14, 104),
                AutoSize = true
            };

            _chkAllowSnapLayouts = new CheckBox
            {
                Text = "Keep Windows 11 Snap Layouts bar (top edge Y=0) accessible while dragging",
                Location = new Point(14, 130),
                AutoSize = true
            };

            _chkAutoRescue = new CheckBox
            {
                Text = "Automatically rescue open windows to Primary Monitor when a monitor turns off",
                Location = new Point(14, 156),
                AutoSize = true
            };

            Label lblPoll = new Label
            {
                Text = "DDC/CI Poll Interval (ms):",
                Location = new Point(445, 180),
                AutoSize = true
            };

            _numPollInterval = new NumericUpDown
            {
                Location = new Point(610, 176),
                Size = new Size(90, 24),
                Minimum = 500,
                Maximum = 30000,
                Increment = 500,
                Value = 2000
            };

            _chkAutostart = new CheckBox
            {
                Text = "Start automatically with Windows (Autostart)",
                Location = new Point(14, 180),
                AutoSize = true
            };

            grpOptions.Controls.Add(_chkKernelClip);
            grpOptions.Controls.Add(_chkMouseHook);
            grpOptions.Controls.Add(_chkBlockWindows);
            grpOptions.Controls.Add(_chkRedirectAeroSnap);
            grpOptions.Controls.Add(_chkAllowSnapLayouts);
            grpOptions.Controls.Add(_chkAutoRescue);
            grpOptions.Controls.Add(_chkAutostart);
            grpOptions.Controls.Add(lblPoll);
            grpOptions.Controls.Add(_numPollInterval);

            // 4. Bottom Action Buttons
            Button rescueNowBtn = new Button
            {
                Text = "Rescue Windows Now",
                Location = new Point(14, 568),
                Size = new Size(190, 32)
            };
            rescueNowBtn.Click += (s, e) =>
            {
                if (_onRescueRequested != null) _onRescueRequested();
            };

            Button saveBtn = new Button
            {
                Text = "Save && Apply",
                Location = new Point(410, 568),
                Size = new Size(165, 32),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            saveBtn.Click += SaveBtn_Click;

            Button closeBtn = new Button
            {
                Text = "Close",
                Location = new Point(585, 568),
                Size = new Size(145, 32)
            };
            closeBtn.Click += (s, e) => Close();

            Controls.Add(grpMonitors);
            Controls.Add(grpBounds);
            Controls.Add(grpOptions);
            Controls.Add(rescueNowBtn);
            Controls.Add(saveBtn);
            Controls.Add(closeBtn);
        }

        private NumericUpDown CreateCoordNumeric(Point location, int width = 80)
        {
            return new NumericUpDown
            {
                Location = location,
                Size = new Size(width, 24),
                Minimum = -32000,
                Maximum = 32000,
                Increment = 10
            };
        }

        private void UpdateBoundsInputsState()
        {
            bool enabled = _customBoundsCheck.Checked;
            _numLeft.Enabled = enabled;
            _numTop.Enabled = enabled;
            _numRight.Enabled = enabled;
            _numBottom.Enabled = enabled;
        }

        private void LoadValuesFromConfig()
        {
            _customBoundsCheck.Checked = _config.CustomBoundsEnabled;
            _numLeft.Value = ClampDec(_config.CustomLeft, -32000, 32000);
            _numTop.Value = ClampDec(_config.CustomTop, -32000, 32000);
            _numRight.Value = ClampDec(_config.CustomRight, -32000, 32000);
            _numBottom.Value = ClampDec(_config.CustomBottom, -32000, 32000);
            UpdateBoundsInputsState();

            _chkKernelClip.Checked = _config.UseKernelClipCursor;
            _chkMouseHook.Checked = _config.UseLowLevelMouseHook;
            _chkBlockWindows.Checked = _config.BlockWindowsOnGhostScreens;
            _chkRedirectAeroSnap.Checked = _config.RedirectAeroSnapMaximize;
            _chkAllowSnapLayouts.Checked = _config.AllowSnapLayoutsBar;
            _chkAutoRescue.Checked = _config.AutoRescueWindowsOnPowerOff;
            _numPollInterval.Value = ClampDec(_config.PollIntervalMs, 500, 30000);

            _chkAutostart.Checked = IsAutostartEnabled();
        }

        private decimal ClampDec(int val, int min, int max)
        {
            if (val < min) return min;
            if (val > max) return max;
            return val;
        }

        public void RefreshMonitorList(bool forcePoll = false)
        {
            if (_getMonitorsFunc == null) return;
            var list = _getMonitorsFunc(forcePoll);

            // Update in-place if count matches to prevent any UI flicker and preserve selection during 1s auto-rescan
            if (_monitorListView.Items.Count == list.Count)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    var m = list[i];
                    var item = _monitorListView.Items[i];
                    int w = m.Bounds.right - m.Bounds.left;
                    int h = m.Bounds.bottom - m.Bounds.top;
                    string ddcText = GetDdcStatusText(m);
                    string modeText = FormatMode(_config.GetModeForMonitor(m.DeviceName));

                    if (item.Text != m.DeviceName) item.Text = m.DeviceName;
                    string roleText = m.IsPrimary ? "Primary" : "Secondary";
                    if (item.SubItems[1].Text != roleText) item.SubItems[1].Text = roleText;
                    string posText = m.Bounds.left + ", " + m.Bounds.top;
                    if (item.SubItems[2].Text != posText) item.SubItems[2].Text = posText;
                    string resText = w + " × " + h;
                    if (item.SubItems[3].Text != resText) item.SubItems[3].Text = resText;
                    if (item.SubItems[4].Text != ddcText) item.SubItems[4].Text = ddcText;
                    if (item.SubItems[5].Text != modeText) item.SubItems[5].Text = modeText;
                    item.Tag = m;
                }
                return;
            }

            _monitorListView.BeginUpdate();
            _monitorListView.Items.Clear();
            foreach (var m in list)
            {
                var item = new ListViewItem(m.DeviceName);
                item.SubItems.Add(m.IsPrimary ? "Primary" : "Secondary");
                item.SubItems.Add(m.Bounds.left + ", " + m.Bounds.top);
                int w = m.Bounds.right - m.Bounds.left;
                int h = m.Bounds.bottom - m.Bounds.top;
                item.SubItems.Add(w + " × " + h);
                item.SubItems.Add(GetDdcStatusText(m));
                MonitorGuardMode mode = _config.GetModeForMonitor(m.DeviceName);
                item.SubItems.Add(FormatMode(mode));
                item.Tag = m;
                _monitorListView.Items.Add(item);
            }

            if (_monitorListView.Items.Count > 0)
            {
                _monitorListView.Items[0].Selected = true;
            }
            _monitorListView.EndUpdate();
        }

        private string GetDdcStatusText(DetectedMonitorInfo m)
        {
            if (!m.IsConnected)
            {
                return "Monitor off (Disconnected)";
            }
            if (!m.DdcSupported)
            {
                return "No DDC/CI";
            }
            if (m.VcpPowerValue == _config.VcpActiveValue)
            {
                return "Monitor on (0x" + m.VcpPowerValue.ToString("X2") + ")";
            }
            return "Monitor off (0x" + m.VcpPowerValue.ToString("X2") + ")";
        }

        private string FormatMode(MonitorGuardMode mode)
        {
            switch (mode)
            {
                case MonitorGuardMode.AlwaysActive:
                    return "Always Active";
                case MonitorGuardMode.AlwaysGhost:
                    return "Always Ghost (Off)";
                default:
                    return "Auto (DDC/CI)";
            }
        }

        private void MonitorListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_monitorListView.SelectedItems.Count == 0) return;
            var info = _monitorListView.SelectedItems[0].Tag as DetectedMonitorInfo;
            if (info == null) return;

            MonitorGuardMode mode = _config.GetModeForMonitor(info.DeviceName);
            _modeComboBox.SelectedIndex = (int)mode;
        }

        private void ApplyModeBtn_Click(object sender, EventArgs e)
        {
            if (_monitorListView.SelectedItems.Count == 0) return;
            var info = _monitorListView.SelectedItems[0].Tag as DetectedMonitorInfo;
            if (info == null) return;

            MonitorGuardMode selectedMode = (MonitorGuardMode)_modeComboBox.SelectedIndex;
            _config.SetModeForMonitor(info.DeviceName, info.Description, selectedMode);
            RefreshMonitorList();
        }

        private void FillPrimaryBoundsBtn_Click(object sender, EventArgs e)
        {
            Screen primary = Screen.PrimaryScreen;
            if (primary != null)
            {
                _numLeft.Value = primary.Bounds.Left;
                _numTop.Value = primary.Bounds.Top;
                _numRight.Value = primary.Bounds.Right;
                _numBottom.Value = primary.Bounds.Bottom;
            }
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            int left = (int)_numLeft.Value;
            int top = (int)_numTop.Value;
            int right = (int)_numRight.Value;
            int bottom = (int)_numBottom.Value;

            if (_customBoundsCheck.Checked && (right - left < 200 || bottom - top < 200))
            {
                MessageBox.Show(
                    "The custom screen boundary area must be at least 200 × 200 pixels.",
                    "Invalid Bounds",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            _config.CustomBoundsEnabled = _customBoundsCheck.Checked;
            _config.CustomLeft = left;
            _config.CustomTop = top;
            _config.CustomRight = right;
            _config.CustomBottom = bottom;

            _config.UseKernelClipCursor = _chkKernelClip.Checked;
            _config.UseLowLevelMouseHook = _chkMouseHook.Checked;
            _config.BlockWindowsOnGhostScreens = _chkBlockWindows.Checked;
            _config.RedirectAeroSnapMaximize = _chkRedirectAeroSnap.Checked;
            _config.AllowSnapLayoutsBar = _chkAllowSnapLayouts.Checked;
            _config.AutoRescueWindowsOnPowerOff = _chkAutoRescue.Checked;
            _config.PollIntervalMs = (int)_numPollInterval.Value;

            SetAutostart(_chkAutostart.Checked);
            _config.Save();

            if (_onConfigSaved != null)
            {
                _onConfigSaved();
            }

            MessageBox.Show(
                "Settings saved and applied immediately!",
                "GhostScreenGuard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private static bool IsAutostartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", false))
                {
                    if (key != null)
                    {
                        object val = key.GetValue("GhostScreenGuard");
                        return val != null;
                    }
                }
            }
            catch
            {
            }
            return false;
        }

        private static void SetAutostart(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true))
                {
                    if (key != null)
                    {
                        if (enable)
                        {
                            string exePath = Application.ExecutablePath;
                            key.SetValue("GhostScreenGuard", "\"" + exePath + "\"");
                        }
                        else
                        {
                            key.DeleteValue("GhostScreenGuard", false);
                        }
                    }
                }
            }
            catch
            {
            }
        }
    }
}
