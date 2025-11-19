using System;
using System.Collections.Generic;
using NAudio.CoreAudioApi;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Helper class for managing audio sessions
    /// </summary>
    public class AudioSessionHelper : IDisposable
    {
        private readonly MMDeviceEnumerator _deviceEnum;
        private readonly MMDevice _defaultDevice;
        private readonly Dictionary<uint, AudioSessionControl> _sessionCache = new();

        public AudioSessionHelper()
        {
            _deviceEnum = new MMDeviceEnumerator();
            _defaultDevice = _deviceEnum.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
        }

        /// <summary>
        /// Finds an audio session for a specific process ID
        /// </summary>
        public AudioSessionControl? FindSessionByProcessId(uint processId)
        {
            if (_sessionCache.TryGetValue(processId, out var cachedSession))
            {
                return cachedSession;
            }
            var sessions = _defaultDevice.AudioSessionManager.Sessions;
            for (int i = 0; i < sessions.Count; i++)
            {
                var session = sessions[i];
                try
                {
                    uint sessionPid = session.GetProcessID;
                    if (sessionPid == processId)
                    {
                        return session;
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to get PID for session {i}: {ex.Message}");
                }
            }
            return null;
        }

        /// <summary>
        /// Gets all audio sessions except for the specified process ID
        /// </summary>
        public List<AudioSessionControl> GetAllSessionsExcept(uint excludeProcessId)
        {
            var result = new List<AudioSessionControl>();
            _defaultDevice.AudioSessionManager.RefreshSessions();
            var sessions = _defaultDevice.AudioSessionManager.Sessions;
            
            for (int i = 0; i < sessions.Count; i++)
            {
                var session = sessions[i];
                try
                {
                    uint sessionPid = session.GetProcessID;
                    _sessionCache[sessionPid] = session;
                    if (sessionPid != excludeProcessId && sessionPid != 0)
                    {
                        result.Add(session);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Failed to get PID for session {i}: {ex.Message}");
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the current peak volume level of a session (0.0 to 1.0)
        /// </summary>
        public float GetSessionPeakVolume(AudioSessionControl session)
        {
            try
            {
                var meter = session.AudioMeterInformation;
                return meter.MasterPeakValue;
            }
            catch
            {
                return 0f;
            }
        }

        public void Dispose()
        {
            _defaultDevice?.Dispose();
            _deviceEnum?.Dispose();
        }
    }
}
