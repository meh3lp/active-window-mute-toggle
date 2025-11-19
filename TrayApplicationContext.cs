using System;
using System.Windows.Forms;

namespace ActiveWindowMuteToggle
{
    /// <summary>
    /// Application context with system tray icon and feature coordination
    /// </summary>
    public class TrayApplicationContext : ApplicationContext
    {
        private readonly NotifyIcon _tray;
        private readonly HotkeyForm _hotkeyForm;
        private readonly AudioSessionHelper _audioHelper;
        private readonly MuteFeature _muteFeature;
        private readonly PriorityModeFeature _priorityFeature;
        private MainWindow? _mainWindow;

        public TrayApplicationContext()
        {
            // Setup audio helper
            _audioHelper = new AudioSessionHelper();

            // Setup features
            _muteFeature = new MuteFeature(_audioHelper, ShowNotification);
            _priorityFeature = new PriorityModeFeature(_audioHelper, ShowNotification);

            // Create tray icon and menu
            _tray = new NotifyIcon
            {
                Icon = System.Drawing.SystemIcons.Application,
                Text = Settings.AppName + "\nCtrl+Alt+M: Mute Toggle\nCtrl+Alt+P: Priority Mode",
                Visible = true,
                ContextMenuStrip = CreateContextMenu()
            };

            // Setup double-click to show UI
            _tray.DoubleClick += (s, e) => ShowMainWindow();

            // Setup hotkey form and event handlers
            _hotkeyForm = new HotkeyForm();
            _hotkeyForm.MuteHotkeyPressed += OnMuteHotkey;
            _hotkeyForm.PriorityHotkeyPressed += OnPriorityHotkey;

            // Show startup notification
            _tray.ShowBalloonTip(2000, 
                Settings.AppName, 
                "Ready!\n• Ctrl+Alt+M: Toggle mute for active window\n• Ctrl+Alt+P: Toggle priority mode", 
                ToolTipIcon.Info);
        }

        private ContextMenuStrip CreateContextMenu()
        {
            var menu = new ContextMenuStrip();

            menu.Items.Add("Show Control Panel", null, (s, e) => ShowMainWindow());
            menu.Items.Add(new ToolStripSeparator());
            
            var helpItem = new ToolStripMenuItem("Hotkeys");
            helpItem.DropDownItems.Add(new ToolStripMenuItem("Ctrl+Alt+M - Toggle Mute") { Enabled = false });
            helpItem.DropDownItems.Add(new ToolStripMenuItem("Ctrl+Alt+P - Priority Mode") { Enabled = false });
            menu.Items.Add(helpItem);
            
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit", null, OnExit);
            
            return menu;
        }

        private void ShowMainWindow()
        {
            if (_mainWindow == null)
            {
                _mainWindow = new MainWindow(_audioHelper, _priorityFeature);
            }

            _mainWindow.Show();
            _mainWindow.Activate();
        }

        private void OnMuteHotkey()
        {
            try
            {
                _muteFeature.ToggleMuteForForegroundApp();
            }
            catch (Exception ex)
            {
                ShowNotification("Mute Toggle Error", ex.Message, ToolTipIcon.Error);
            }
        }

        private void OnPriorityHotkey()
        {
            try
            {
                _priorityFeature.TogglePriorityMode();
            }
            catch (Exception ex)
            {
                ShowNotification("Priority Mode Error", ex.Message, ToolTipIcon.Error);
            }
        }

        private void ShowNotification(string title, string message, ToolTipIcon icon)
        {
            _tray.ShowBalloonTip(Settings.Instance.NotificationDurationMs, title, message, icon);
        }

        private void OnExit(object? sender, EventArgs e)
        {
            _tray.Visible = false;
            _tray.Dispose();
            _hotkeyForm?.Dispose();
            _priorityFeature?.Dispose();
            _audioHelper?.Dispose();
            Application.Exit();
        }
    }
}
