using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace GhostScreenGuard
{
    public enum MonitorGuardMode
    {
        AutoDdcCi = 0,
        AlwaysActive = 1,
        AlwaysGhost = 2
    }

    public class MonitorRule
    {
        public string DeviceName { get; set; }
        public string FriendlyName { get; set; }
        public MonitorGuardMode Mode { get; set; }

        public MonitorRule()
        {
            DeviceName = "";
            FriendlyName = "";
            Mode = MonitorGuardMode.AutoDdcCi;
        }
    }

    public class KnownMonitorEntry
    {
        public string DeviceName { get; set; }
        public string Description { get; set; }
        public int Left { get; set; }
        public int Top { get; set; }
        public int Right { get; set; }
        public int Bottom { get; set; }

        public KnownMonitorEntry()
        {
            DeviceName = "";
            Description = "Generic PnP Monitor";
        }
    }

    public class GuardConfig
    {
        public int PollIntervalMs { get; set; }
        public int GuardTickIntervalMs { get; set; }
        public byte VcpPowerCode { get; set; }
        public uint VcpActiveValue { get; set; }

        public bool UseKernelClipCursor { get; set; }
        public bool UseLowLevelMouseHook { get; set; }
        public bool BlockWindowsOnGhostScreens { get; set; }
        public bool RedirectAeroSnapMaximize { get; set; }
        public bool AllowSnapLayoutsBar { get; set; }
        public bool AutoRescueWindowsOnPowerOff { get; set; }

        public bool CustomBoundsEnabled { get; set; }
        public int CustomLeft { get; set; }
        public int CustomTop { get; set; }
        public int CustomRight { get; set; }
        public int CustomBottom { get; set; }

        public List<MonitorRule> MonitorRules { get; set; }
        public List<KnownMonitorEntry> KnownMonitors { get; set; }

        public GuardConfig()
        {
            PollIntervalMs = 1000;
            GuardTickIntervalMs = 15;
            VcpPowerCode = 0xD6;
            VcpActiveValue = 1;

            UseKernelClipCursor = true;
            UseLowLevelMouseHook = true;
            BlockWindowsOnGhostScreens = true;
            RedirectAeroSnapMaximize = true;
            AllowSnapLayoutsBar = true;
            AutoRescueWindowsOnPowerOff = true;

            CustomBoundsEnabled = false;
            CustomLeft = 0;
            CustomTop = 0;
            CustomRight = 5120;
            CustomBottom = 1440;

            MonitorRules = new List<MonitorRule>();
            KnownMonitors = new List<KnownMonitorEntry>();
        }

        public static string GetConfigFilePath()
        {
            string exeDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(exeDir, "settings.json");
        }

        public MonitorGuardMode GetModeForMonitor(string deviceName)
        {
            if (MonitorRules != null)
            {
                foreach (var r in MonitorRules)
                {
                    if (string.Equals(r.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        return r.Mode;
                    }
                }
            }
            return MonitorGuardMode.AutoDdcCi;
        }

        public void SetModeForMonitor(string deviceName, string friendlyName, MonitorGuardMode mode)
        {
            if (MonitorRules == null)
            {
                MonitorRules = new List<MonitorRule>();
            }
            foreach (var r in MonitorRules)
            {
                if (string.Equals(r.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase))
                {
                    r.FriendlyName = friendlyName;
                    r.Mode = mode;
                    return;
                }
            }
            MonitorRules.Add(new MonitorRule
            {
                DeviceName = deviceName,
                FriendlyName = friendlyName,
                Mode = mode
            });
        }

        public bool UpsertKnownMonitor(string deviceName, string description, int left, int top, int right, int bottom)
        {
            if (KnownMonitors == null)
            {
                KnownMonitors = new List<KnownMonitorEntry>();
            }
            foreach (var k in KnownMonitors)
            {
                if (string.Equals(k.DeviceName, deviceName, StringComparison.OrdinalIgnoreCase))
                {
                    bool changed = (k.Left != left || k.Top != top || k.Right != right || k.Bottom != bottom);
                    if (!string.IsNullOrEmpty(description) && description != "Generic PnP Monitor" && k.Description != description)
                    {
                        k.Description = description;
                        changed = true;
                    }
                    k.Left = left;
                    k.Top = top;
                    k.Right = right;
                    k.Bottom = bottom;
                    return changed;
                }
            }
            KnownMonitors.Add(new KnownMonitorEntry
            {
                DeviceName = deviceName,
                Description = string.IsNullOrEmpty(description) ? "Secondary Monitor" : description,
                Left = left,
                Top = top,
                Right = right,
                Bottom = bottom
            });
            return true;
        }

        public void Save()
        {
            try
            {
                string path = GetConfigFilePath();
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"PollIntervalMs\": " + PollIntervalMs + ",");
                sb.AppendLine("  \"GuardTickIntervalMs\": " + GuardTickIntervalMs + ",");
                sb.AppendLine("  \"VcpPowerCode\": " + VcpPowerCode + ",");
                sb.AppendLine("  \"VcpActiveValue\": " + VcpActiveValue + ",");
                sb.AppendLine("  \"UseKernelClipCursor\": " + (UseKernelClipCursor ? "true" : "false") + ",");
                sb.AppendLine("  \"UseLowLevelMouseHook\": " + (UseLowLevelMouseHook ? "true" : "false") + ",");
                sb.AppendLine("  \"BlockWindowsOnGhostScreens\": " + (BlockWindowsOnGhostScreens ? "true" : "false") + ",");
                sb.AppendLine("  \"RedirectAeroSnapMaximize\": " + (RedirectAeroSnapMaximize ? "true" : "false") + ",");
                sb.AppendLine("  \"AllowSnapLayoutsBar\": " + (AllowSnapLayoutsBar ? "true" : "false") + ",");
                sb.AppendLine("  \"AutoRescueWindowsOnPowerOff\": " + (AutoRescueWindowsOnPowerOff ? "true" : "false") + ",");
                sb.AppendLine("  \"CustomBoundsEnabled\": " + (CustomBoundsEnabled ? "true" : "false") + ",");
                sb.AppendLine("  \"CustomLeft\": " + CustomLeft + ",");
                sb.AppendLine("  \"CustomTop\": " + CustomTop + ",");
                sb.AppendLine("  \"CustomRight\": " + CustomRight + ",");
                sb.AppendLine("  \"CustomBottom\": " + CustomBottom + ",");
                sb.AppendLine("  \"MonitorModes\": {");
                if (MonitorRules != null)
                {
                    for (int i = 0; i < MonitorRules.Count; i++)
                    {
                        var r = MonitorRules[i];
                        string comma = (i < MonitorRules.Count - 1) ? "," : "";
                        sb.AppendLine("    \"" + EscapeJson(r.DeviceName) + "\": \"" + r.Mode.ToString() + "\"" + comma);
                    }
                }
                sb.AppendLine("  },");
                sb.AppendLine("  \"KnownMonitors\": {");
                if (KnownMonitors != null)
                {
                    for (int i = 0; i < KnownMonitors.Count; i++)
                    {
                        var k = KnownMonitors[i];
                        string comma = (i < KnownMonitors.Count - 1) ? "," : "";
                        string val = k.Left + "," + k.Top + "," + k.Right + "," + k.Bottom + "|" + (k.Description ?? "Secondary Monitor");
                        sb.AppendLine("    \"" + EscapeJson(k.DeviceName) + "\": \"" + EscapeJson(val) + "\"" + comma);
                    }
                }
                sb.AppendLine("  }");
                sb.AppendLine("}");
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch
            {
            }
        }

        public static GuardConfig Load()
        {
            GuardConfig cfg = new GuardConfig();
            try
            {
                string path = GetConfigFilePath();
                if (!File.Exists(path))
                {
                    return cfg;
                }

                string[] lines = File.ReadAllLines(path, Encoding.UTF8);
                bool inMonitorModes = false;
                bool inKnownMonitors = false;

                foreach (string rawLine in lines)
                {
                    string line = rawLine.Trim();
                    if (line.StartsWith("\"MonitorModes\""))
                    {
                        inMonitorModes = true;
                        inKnownMonitors = false;
                        continue;
                    }
                    if (line.StartsWith("\"KnownMonitors\""))
                    {
                        inKnownMonitors = true;
                        inMonitorModes = false;
                        continue;
                    }
                    if (inMonitorModes)
                    {
                        if (line.StartsWith("}"))
                        {
                            inMonitorModes = false;
                            continue;
                        }
                        int colonIdx = line.IndexOf(':');
                        if (colonIdx > 0)
                        {
                            string k = Unquote(line.Substring(0, colonIdx).Trim());
                            string v = Unquote(line.Substring(colonIdx + 1).Trim().TrimEnd(','));
                            MonitorGuardMode parsedMode;
                            if (Enum.TryParse(v, true, out parsedMode))
                            {
                                cfg.SetModeForMonitor(k, k, parsedMode);
                            }
                        }
                        continue;
                    }
                    if (inKnownMonitors)
                    {
                        if (line.StartsWith("}"))
                        {
                            inKnownMonitors = false;
                            continue;
                        }
                        int colonIdx = line.IndexOf(':');
                        if (colonIdx > 0)
                        {
                            string devName = Unquote(line.Substring(0, colonIdx).Trim());
                            string rawVal = Unquote(line.Substring(colonIdx + 1).Trim().TrimEnd(','));
                            string coordsPart = rawVal;
                            string descPart = "Secondary Monitor";
                            int pipeIdx = rawVal.IndexOf('|');
                            if (pipeIdx >= 0)
                            {
                                coordsPart = rawVal.Substring(0, pipeIdx);
                                descPart = rawVal.Substring(pipeIdx + 1);
                            }
                            string[] parts = coordsPart.Split(',');
                            if (parts.Length == 4)
                            {
                                int l, t, r, b;
                                if (int.TryParse(parts[0], out l) &&
                                    int.TryParse(parts[1], out t) &&
                                    int.TryParse(parts[2], out r) &&
                                    int.TryParse(parts[3], out b))
                                {
                                    cfg.UpsertKnownMonitor(devName, descPart, l, t, r, b);
                                }
                            }
                        }
                        continue;
                    }

                    int idx = line.IndexOf(':');
                    if (idx > 0)
                    {
                        string key = Unquote(line.Substring(0, idx).Trim());
                        string val = line.Substring(idx + 1).Trim().TrimEnd(',');

                        int intVal;
                        bool boolVal;
                        switch (key)
                        {
                            case "PollIntervalMs":
                                if (int.TryParse(val, out intVal)) cfg.PollIntervalMs = Math.Max(500, Math.Min(60000, intVal));
                                break;
                            case "GuardTickIntervalMs":
                                if (int.TryParse(val, out intVal)) cfg.GuardTickIntervalMs = Math.Max(5, Math.Min(500, intVal));
                                break;
                            case "VcpPowerCode":
                                if (int.TryParse(val, out intVal)) cfg.VcpPowerCode = (byte)Math.Max(0, Math.Min(255, intVal));
                                break;
                            case "VcpActiveValue":
                                if (int.TryParse(val, out intVal)) cfg.VcpActiveValue = (uint)Math.Max(0, intVal);
                                break;
                            case "UseKernelClipCursor":
                                if (bool.TryParse(val, out boolVal)) cfg.UseKernelClipCursor = boolVal;
                                break;
                            case "UseLowLevelMouseHook":
                                if (bool.TryParse(val, out boolVal)) cfg.UseLowLevelMouseHook = boolVal;
                                break;
                            case "BlockWindowsOnGhostScreens":
                                if (bool.TryParse(val, out boolVal)) cfg.BlockWindowsOnGhostScreens = boolVal;
                                break;
                            case "RedirectAeroSnapMaximize":
                                if (bool.TryParse(val, out boolVal)) cfg.RedirectAeroSnapMaximize = boolVal;
                                break;
                            case "AllowSnapLayoutsBar":
                                if (bool.TryParse(val, out boolVal)) cfg.AllowSnapLayoutsBar = boolVal;
                                break;
                            case "AutoRescueWindowsOnPowerOff":
                                if (bool.TryParse(val, out boolVal)) cfg.AutoRescueWindowsOnPowerOff = boolVal;
                                break;
                            case "CustomBoundsEnabled":
                                if (bool.TryParse(val, out boolVal)) cfg.CustomBoundsEnabled = boolVal;
                                break;
                            case "CustomLeft":
                                if (int.TryParse(val, out intVal)) cfg.CustomLeft = intVal;
                                break;
                            case "CustomTop":
                                if (int.TryParse(val, out intVal)) cfg.CustomTop = intVal;
                                break;
                            case "CustomRight":
                                if (int.TryParse(val, out intVal)) cfg.CustomRight = intVal;
                                break;
                            case "CustomBottom":
                                if (int.TryParse(val, out intVal)) cfg.CustomBottom = intVal;
                                break;
                        }
                    }
                }
            }
            catch
            {
            }
            return cfg;
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string Unquote(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Trim();
            if (s.StartsWith("\"") && s.EndsWith("\"") && s.Length >= 2)
            {
                s = s.Substring(1, s.Length - 2);
            }
            return s.Replace("\\\"", "\"").Replace("\\\\", "\\");
        }
    }
}
