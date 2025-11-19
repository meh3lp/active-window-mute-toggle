using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Application settings and configuration
    /// </summary>
    public class Settings : INotifyPropertyChanged
    {
        private static Settings? _instance;
        public static Settings Instance => _instance ??= new Settings();

        // Hotkey IDs
        public const int HOTKEY_MUTE = 1;
        public const int HOTKEY_PRIORITY = 2;

        // Hotkey modifiers
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;

        // App name
        public const string AppName = "ActiveWindow Mute Toggle";

        // Hotkey definitions
        public uint MuteHotkeyModifiers { get; set; } = MOD_CONTROL | MOD_ALT;
        public Keys MuteHotkeyKey { get; set; } = Keys.M;
        
        public uint PriorityHotkeyModifiers { get; set; } = MOD_CONTROL | MOD_ALT;
        public Keys PriorityHotkeyKey { get; set; } = Keys.P;

        // Priority Mode settings
        public static readonly int VOLUME_FADE_TIMER_MS = 10;
        private float _duckedVolumePercent = 0.15f;
        private int _audioMonitorIntervalMs = 200;
        private int _notificationDurationMs = 800;
        private int _volumeFadeDurationMs = 500;
        private bool _fadeRestoreVolume = true;
        // Priority Mode fade calculated values
        // private float _cachedLinearVolumeFadeSteps;


        public float DuckedVolumePercent
        {
            get => _duckedVolumePercent;
            set
            {
                if (Math.Abs(_duckedVolumePercent - value) > 0.001f)
                {
                    _duckedVolumePercent = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DuckedVolumePercentInt));
                }
            }
        }

        public int DuckedVolumePercentInt
        {
            get => (int)(_duckedVolumePercent * 100);
            set
            {
                DuckedVolumePercent = value / 100f;
            }
        }

        public int AudioMonitorIntervalMs
        {
            get => _audioMonitorIntervalMs;
            set
            {
                if (_audioMonitorIntervalMs != value)
                {
                    _audioMonitorIntervalMs = value;
                    OnPropertyChanged();
                }
            }
        }

        public int NotificationDurationMs
        {
            get => _notificationDurationMs;
            set
            {
                if (_notificationDurationMs != value)
                {
                    _notificationDurationMs = value;
                    OnPropertyChanged();
                }
            }
        }

        public int VolumeFadeDurationMs
        {
            get => _volumeFadeDurationMs;
            set
            {
                if (_volumeFadeDurationMs != value)
                {
                    _volumeFadeDurationMs = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool FadeRestoreVolume
        {
            get => _fadeRestoreVolume;
            set
            {
                if (_fadeRestoreVolume != value)
                {
                    _fadeRestoreVolume = value;
                    OnPropertyChanged();
                }
            }
        }

        // public float VolumeFadeStep
        // {
        //     get
        //     {
        //         if (_cachedLinearVolumeFadeSteps == 0)
        //         {
        //             // totalValueChange = 1 - DuckedVolumePercent
        //             // totalSteps = VolumeFadeDurationMs / VOLUME_FADE_TIMER_MS
        //             _cachedLinearVolumeFadeSteps = (1 - DuckedVolumePercent) / (VolumeFadeDurationMs / VOLUME_FADE_TIMER_MS);
        //         }
        //         return _cachedLinearVolumeFadeSteps;
        //     }
        // }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
