using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Timers;
using System.Windows.Forms;
using NAudio.CoreAudioApi;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Manages priority mode: ducks other apps' volume when priority app is playing audio
    /// </summary>
    public class PriorityModeFeature : IDisposable
    {
        private readonly AudioSessionHelper _audioHelper;
        private readonly Action<string, string, ToolTipIcon> _showNotification;
        private readonly System.Timers.Timer _monitorTimer;
        private readonly System.Timers.Timer _fadeTimer;

        private uint _priorityProcessId;
        private bool _isEnabled;
        private readonly Dictionary<AudioSessionControl, float> _originalVolumes = new Dictionary<AudioSessionControl, float>();
        private bool _isDucked;

        public event Action<bool, uint>? PriorityModeChanged;

        public PriorityModeFeature(AudioSessionHelper audioHelper, Action<string, string, ToolTipIcon> showNotification)
        {
            _audioHelper = audioHelper;
            _showNotification = showNotification;

            _monitorTimer = new System.Timers.Timer(Settings.Instance.AudioMonitorIntervalMs);
            _monitorTimer.Elapsed += MonitorAudio;

            _fadeTimer = new System.Timers.Timer(Settings.VOLUME_FADE_TIMER_MS);
        }

        /// <summary>
        /// Toggles priority mode for the foreground window's application
        /// </summary>
        public void TogglePriorityMode()
        {
            if (_isEnabled)
            {
                DisablePriorityMode();
            }
            else
            {
                EnablePriorityMode();
            }
        }

        private void EnablePriorityMode()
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

            _priorityProcessId = pid;
            _isEnabled = true;
            _isDucked = false;
            _originalVolumes.Clear();

            string priorityProcessName = GetProcessName(pid);
            _showNotification("Priority Mode Enabled",
                $"{priorityProcessName} is now the priority app. Other apps will be ducked to {(Settings.Instance.DuckedVolumePercent * 100):F0}% when it plays audio.",
                ToolTipIcon.Info);

            _monitorTimer.Interval = Settings.Instance.AudioMonitorIntervalMs;
            _monitorTimer.Start();

            PriorityModeChanged?.Invoke(true, _priorityProcessId);
        }

        private void DisablePriorityMode()
        {
            _monitorTimer.Stop();
            _isEnabled = false;

            // Restore all volumes
            RestoreAllVolumes();

            string priorityProcessName = GetProcessName(_priorityProcessId);
            _showNotification("Priority Mode Disabled",
                $"{priorityProcessName} is no longer the priority app. All volumes restored.",
                ToolTipIcon.Info);

            uint oldPid = _priorityProcessId;
            _priorityProcessId = 0;

            PriorityModeChanged?.Invoke(false, oldPid);
        }

        private void MonitorAudio(object? sender, ElapsedEventArgs e)
        {
            try
            {
                var prioritySession = _audioHelper.FindSessionByProcessId(_priorityProcessId);
                if (prioritySession == null)
                {
                    // Priority app's audio session is gone, disable priority mode
                    DisablePriorityMode();
                    return;
                }

                // Check if priority app is playing audio using peak meter
                float peakVolume = _audioHelper.GetSessionPeakVolume(prioritySession);
                bool isPlayingAudio = peakVolume > 0.001f; // Small threshold to detect audio

                if (isPlayingAudio && !_isDucked)
                {
                    // Priority app started playing, duck other apps
                    DuckOtherApps();
                }
                else if (!isPlayingAudio && _isDucked)
                {
                    // Priority app stopped playing, restore other apps
                    RestoreAllVolumes();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error in priority mode monitor: {ex.Message}");
            }
        }

                private void DuckOtherApps()
        {
            _originalVolumes.Clear();
            var otherSessions = _audioHelper.GetAllSessionsExcept(_priorityProcessId);

            foreach (var session in otherSessions)
            {
                try
                {
                    var vol = session.SimpleAudioVolume;
                    // Store original volume
                    _originalVolumes[session] = vol.Volume;
                    // Set to ducked volume
                    vol.Volume = Settings.Instance.DuckedVolumePercent;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to duck session: {ex.Message}");
                }
            }

            _isDucked = true;
            Debug.WriteLine($"Ducked {otherSessions.Count} apps to {Settings.Instance.DuckedVolumePercent * 100}%");
        }

        private void RestoreAllVolumes()
        {
            foreach (var kvp in _originalVolumes)
            {
                try
                {
                    var session = kvp.Key;
                    var originalVolume = kvp.Value;
                    session.SimpleAudioVolume.Volume = originalVolume;
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Failed to restore session volume: {ex.Message}");
                }
            }

            _originalVolumes.Clear();
            _isDucked = false;
            Debug.WriteLine("Restored all volumes");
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

        /// <summary>
        /// Check if a process ID is the current priority session
        /// </summary>
        public bool IsPrioritySession(uint pid)
        {
            return _isEnabled && _priorityProcessId == pid;
        }

        /// <summary>
        /// Set priority mode by process ID (for UI control)
        /// </summary>
        public void SetPriorityByProcessId(uint pid)
        {
            if (_isEnabled && _priorityProcessId == pid)
            {
                // Same process - disable priority mode
                DisablePriorityMode();
            }
            else
            {
                // Different process or priority mode off - set new priority
                if (_isEnabled)
                {
                    // Already enabled for another app, switch
                    RestoreAllVolumes();
                }

                var session = _audioHelper.FindSessionByProcessId(pid);
                if (session == null)
                {
                    string processName = GetProcessName(pid);
                    _showNotification("No audio session",
                        $"No audio session found for {processName} (PID {pid}).",
                        ToolTipIcon.Warning);
                    return;
                }

                _priorityProcessId = pid;
                _isEnabled = true;
                _isDucked = false;
                _originalVolumes.Clear();

                string priorityProcessName = GetProcessName(pid);
                _showNotification("Priority Mode Enabled",
                    $"{priorityProcessName} is now the priority app. Other apps will be ducked to {(Settings.Instance.DuckedVolumePercent * 100):F0}% when it plays audio.",
                    ToolTipIcon.Info);

                _monitorTimer.Interval = Settings.Instance.AudioMonitorIntervalMs;
                if (!_monitorTimer.Enabled)
                {
                    _monitorTimer.Start();
                }

                PriorityModeChanged?.Invoke(true, _priorityProcessId);
            }
        }

        public void Dispose()
        {
            _monitorTimer?.Stop();
            _monitorTimer?.Dispose();
            
            if (_isEnabled)
            {
                RestoreAllVolumes();
            }
        }
    }
}
