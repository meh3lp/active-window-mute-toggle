using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Handles mute toggle functionality for the active window's application
    /// </summary>
    public class MuteFeature
    {
        private readonly AudioSessionHelper _audioHelper;
        private readonly Action<string, string, ToolTipIcon> _showNotification;

        public MuteFeature(AudioSessionHelper audioHelper, Action<string, string, ToolTipIcon> showNotification)
        {
            _audioHelper = audioHelper;
            _showNotification = showNotification;
        }

        /// <summary>
        /// Toggles mute for the foreground window's application
        /// </summary>
        public void ToggleMuteForForegroundApp()
        {
            uint pid = WindowHelper.GetForegroundWindowProcessId();
            if (pid == 0)
                return;

            var session = _audioHelper.FindSessionByProcessId(pid);
            if (session == null)
            {
                string processName = GetProcessName(pid);
                _showNotification("No audio session", 
                    $"No audio session found for {processName} (PID {pid}).", 
                    ToolTipIcon.Warning);
                return;
            }

            try
            {
                var vol = session.SimpleAudioVolume;
                bool current = vol.Mute;
                vol.Mute = !current;

                string processName = GetProcessName(pid);
                _showNotification("Mute toggled", 
                    $"{processName} (PID {pid}) is now {(vol.Mute ? "muted" : "unmuted")}.", 
                    ToolTipIcon.Info);
            }
            catch (Exception ex)
            {
                _showNotification("Mute error", ex.Message, ToolTipIcon.Error);
            }
        }

        private string GetProcessName(uint pid)
        {
            try
            {
                var proc = Process.GetProcessById((int)pid);
                return proc.ProcessName;
            }
            catch
            {
                return "Unknown";
            }
        }
    }
}
