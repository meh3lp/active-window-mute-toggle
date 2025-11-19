using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using WpfButton = System.Windows.Controls.Button;
using WpfMessageBox = System.Windows.MessageBox;
using WpfMessageBoxButton = System.Windows.MessageBoxButton;
using WpfMessageBoxImage = System.Windows.MessageBoxImage;
using WpfTabControl = System.Windows.Controls.TabControl;
using WpfTabItem = System.Windows.Controls.TabItem;

namespace ActiveWindowMuteToggle
{
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private readonly AudioSessionHelper _audioHelper;
        private readonly PriorityModeFeature _priorityFeature;
        private readonly DispatcherTimer _updateTimer;

        public ObservableCollection<AudioSessionViewModel> AudioSessions { get; }

        private bool _isPriorityModeActive;
        public bool IsPriorityModeActive
        {
            get => _isPriorityModeActive;
            set
            {
                if (_isPriorityModeActive != value)
                {
                    _isPriorityModeActive = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PriorityModeText));
                    OnPropertyChanged(nameof(PriorityModeIndicatorColor));
                    OnPropertyChanged(nameof(PriorityModeBackground));
                }
            }
        }

        public string PriorityModeText => IsPriorityModeActive ? "Priority Mode: ON" : "Priority Mode: OFF";
        public System.Windows.Media.Brush PriorityModeIndicatorColor => IsPriorityModeActive ? System.Windows.Media.Brushes.LimeGreen : System.Windows.Media.Brushes.Gray;
        public System.Windows.Media.Brush PriorityModeBackground => IsPriorityModeActive ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(230, 255, 230)) : new SolidColorBrush(System.Windows.Media.Color.FromRgb(240, 240, 240));

        public MainWindow(AudioSessionHelper audioHelper, PriorityModeFeature priorityFeature)
        {
            InitializeComponent();
            
            _audioHelper = audioHelper;
            _priorityFeature = priorityFeature;
            AudioSessions = new ObservableCollection<AudioSessionViewModel>();

            // Set DataContext for bindings
            DataContext = this;

            // Subscribe to priority mode changes
            _priorityFeature.PriorityModeChanged += OnPriorityModeChanged;

            // Setup update timer
            _updateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(100)
            };
            _updateTimer.Tick += UpdateTimer_Tick;
            _updateTimer.Start();

            // Initial load
            RefreshAudioSessions();

            // Set settings panel data context
            var settingsTab = ((WpfTabControl)((System.Windows.Controls.Grid)Content).Children[0]).Items[1] as WpfTabItem;
            if (settingsTab != null)
            {
                settingsTab.DataContext = Settings.Instance;
            }
        }

        private void OnPriorityModeChanged(bool isActive, uint priorityPid)
        {
            Dispatcher.Invoke(() =>
            {
                IsPriorityModeActive = isActive;
                
                foreach (var session in AudioSessions)
                {
                    session.IsPriority = isActive && session.ProcessId == priorityPid;
                }
            });
        }

        private void UpdateTimer_Tick(object? sender, EventArgs e)
        {
            foreach (var sessionVm in AudioSessions)
            {
                sessionVm.UpdateVolume();
                sessionVm.UpdatePeakLevel();
            }
        }

        private void RefreshAudioSessions()
        {
            AudioSessions.Clear();

            var sessions = _audioHelper.GetAllSessionsExcept(0);
            foreach (var session in sessions)
            {
                try
                {
                    uint pid = session.GetProcessID;
                    string processName = GetProcessName(pid);
                    
                    var sessionVm = new AudioSessionViewModel(session, pid, processName);
                    sessionVm.IsPriority = _priorityFeature.IsPrioritySession(pid);
                    AudioSessions.Add(sessionVm);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error adding session: {ex.Message}");
                }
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

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            RefreshAudioSessions();
        }

        private void PriorityButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as System.Windows.Controls.Button;
            var sessionVm = button?.Tag as AudioSessionViewModel;
            if (sessionVm == null) return;

            _priorityFeature.SetPriorityByProcessId(sessionVm.ProcessId);
        }

        private void ApplySettings_Click(object sender, RoutedEventArgs e)
        {
            WpfMessageBox.Show("Settings applied successfully!\n\nNote: Some changes may require restarting the application.", 
                "Settings Applied", 
                WpfMessageBoxButton.OK, 
                WpfMessageBoxImage.Information);
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            // Don't close, just hide
            e.Cancel = true;
            Hide();
        }

        protected override void OnClosed(EventArgs e)
        {
            _updateTimer?.Stop();
            _priorityFeature.PriorityModeChanged -= OnPriorityModeChanged;
            base.OnClosed(e);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // Value converters for XAML bindings
    public class PriorityBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? new SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 200)) : System.Windows.Media.Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PriorityFontWeightConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? FontWeights.Bold : FontWeights.Normal;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PriorityButtonTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? "Remove Priority" : "Set Priority";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
