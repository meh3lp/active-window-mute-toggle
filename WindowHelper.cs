using System;
using System.Runtime.InteropServices;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Helper class for Windows API calls related to window management
    /// </summary>
    public static class WindowHelper
    {
        private const int WM_HOTKEY = 0x0312;

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        /// <summary>
        /// Gets the process ID of the currently active foreground window
        /// </summary>
        /// <returns>Process ID, or 0 if no window is active</returns>
        public static uint GetForegroundWindowProcessId()
        {
            IntPtr hwnd = GetForegroundWindow();
            if (hwnd == IntPtr.Zero)
                return 0;

            GetWindowThreadProcessId(hwnd, out uint pid);
            return pid;
        }

        /// <summary>
        /// Registers a global hotkey
        /// </summary>
        public static bool RegisterGlobalHotkey(IntPtr windowHandle, int hotkeyId, uint modifiers, uint virtualKey)
        {
            return RegisterHotKey(windowHandle, hotkeyId, modifiers, virtualKey);
        }

        /// <summary>
        /// Unregisters a global hotkey
        /// </summary>
        public static bool UnregisterGlobalHotkey(IntPtr windowHandle, int hotkeyId)
        {
            return UnregisterHotKey(windowHandle, hotkeyId);
        }

        /// <summary>
        /// The Windows message ID for hotkey events
        /// </summary>
        public static int HotkeyMessage => WM_HOTKEY;
    }
}
