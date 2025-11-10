using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Application settings and configuration constants
    /// </summary>
    public static class Settings
    {
        // Hotkey IDs
        public const int HOTKEY_MUTE = 1;
        public const int HOTKEY_PRIORITY = 2;

        // Hotkey modifiers
        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;

        // Hotkey definitions
        public static readonly uint MuteHotkeyModifiers = MOD_CONTROL | MOD_ALT;
        public static readonly Keys MuteHotkeyKey = Keys.M;
        
        public static readonly uint PriorityHotkeyModifiers = MOD_CONTROL | MOD_ALT;
        public static readonly Keys PriorityHotkeyKey = Keys.P;

        // Priority Mode settings
        public const float DuckedVolumePercent = 0.1f; // 10% volume for other apps
        public const int AudioMonitorIntervalMs = 200; // Check audio every 200ms

        // Notification settings
        public const int NotificationDurationMs = 800;
        public const string AppName = "ActiveWindow Mute Toggle";
    }
}
