using System;
using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Hidden form that receives global hotkey messages
    /// </summary>
    public class HotkeyForm : Form
    {
        public event Action? MuteHotkeyPressed;
        public event Action? PriorityHotkeyPressed;

        public HotkeyForm()
        {
            // Create invisible window to receive messages
            ShowInTaskbar = false;
            Visible = false;

            // Register global hotkeys
            RegisterHotkeys();
        }

        private void RegisterHotkeys()
        {
            var settings = Settings.Instance;
            
            // Register Ctrl + Alt + M for mute toggle
            bool muteOk = WindowHelper.RegisterGlobalHotkey(
                this.Handle, 
                Settings.HOTKEY_MUTE, 
                settings.MuteHotkeyModifiers, 
                (uint)settings.MuteHotkeyKey);

            if (!muteOk)
            {
                MessageBox.Show("Failed to register Ctrl+Alt+M hotkey. Another app might be using it.", 
                    "Hotkey Registration Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }

            // Register Ctrl + Alt + P for priority mode
            bool priorityOk = WindowHelper.RegisterGlobalHotkey(
                this.Handle, 
                Settings.HOTKEY_PRIORITY, 
                settings.PriorityHotkeyModifiers, 
                (uint)settings.PriorityHotkeyKey);

            if (!priorityOk)
            {
                MessageBox.Show("Failed to register Ctrl+Alt+P hotkey. Another app might be using it.", 
                    "Hotkey Registration Error", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Warning);
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WindowHelper.HotkeyMessage)
            {
                int hotkeyId = m.WParam.ToInt32();
                
                if (hotkeyId == Settings.HOTKEY_MUTE)
                {
                    MuteHotkeyPressed?.Invoke();
                }
                else if (hotkeyId == Settings.HOTKEY_PRIORITY)
                {
                    PriorityHotkeyPressed?.Invoke();
                }
            }
            
            base.WndProc(ref m);
        }

        protected override void Dispose(bool disposing)
        {
            WindowHelper.UnregisterGlobalHotkey(this.Handle, Settings.HOTKEY_MUTE);
            WindowHelper.UnregisterGlobalHotkey(this.Handle, Settings.HOTKEY_PRIORITY);
            base.Dispose(disposing);
        }
    }
}
