using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Forms; // 用于 NotifyIcon
using System.Drawing;       // 用于 SystemIcons

namespace windowsDesktopTodolist
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;
        private DateTime targetDate;
        private NotifyIcon notifyIcon;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_loaded;
            this.Closing += MainWindow_Closing;
        }

        private void MainWindow_loaded(object sender, RoutedEventArgs e)
        {
            if (Properties.Settings.Default.TargetDate < DateTime.Now)
            {
                Properties.Settings.Default.TargetDate = new DateTime(2026, 12, 1, 0, 0, 0);
                Properties.Settings.Default.Save();
            }

            LoadSettings();
            InitializeNotifyIcon(); 

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            UpdateCountdown();
        }

        private void LoadSettings()
        {
            targetDate = Properties.Settings.Default.TargetDate;
        }

        private void InitializeNotifyIcon()
        {
            notifyIcon = new NotifyIcon();

            var iconUri = new Uri("pack://application:,,,/Assets/clock.png", UriKind.RelativeOrAbsolute);

            try
            {
                var resourceStream = System.Windows.Application.GetResourceStream(iconUri);
                if (resourceStream != null)
                {
                    // 创建System.Drawing.Bitmap而不是Icon
                    var bitmap = new System.Drawing.Bitmap(resourceStream.Stream);

                    // 将Bitmap转换为Icon
                    notifyIcon.Icon = System.Drawing.Icon.FromHandle(bitmap.GetHicon());
                }
            }
            catch
            {
                // 如果加载失败，使用一个系统默认图标作为后备
                notifyIcon.Icon = SystemIcons.Application;
            }

            notifyIcon.Text = "倒计时小组件";
            notifyIcon.Visible = true;

            notifyIcon.DoubleClick += (s, args) => ToggleWindowVisibility();

            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("显示/隐藏", null, (s, e) => ToggleWindowVisibility());
            contextMenu.Items.Add("设置", null, (s, e) => OpenSettings());
            contextMenu.Items.Add("-");
            contextMenu.Items.Add("退出", null, (s, e) => this.Close()); 
            notifyIcon.ContextMenuStrip = contextMenu;
        }

        private void ToggleWindowVisibility()
        {
            if (this.IsVisible)
            {
                this.Hide();
            }
            else
            {
                this.Show();
                this.WindowState = WindowState.Normal;
                this.Activate();
            }
        }

        private void OpenSettings()
        {
            
            bool wasHidden = !this.IsVisible;
            if (wasHidden) { this.Show(); }

            SettingMenu_Click(null, null);

            if (wasHidden) { this.Hide(); }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            UpdateCountdown();
        }

        private void UpdateCountdown()
        {
            TimeSpan timeRemaining = targetDate - DateTime.Now;
            if (timeRemaining.TotalSeconds <= 0)
            {
                CountdownText.Text = "倒计时结束";
                timer.Stop();
            }
            else
            {
                string countdownString = $"{timeRemaining.Days}天 {timeRemaining.Hours}小时 {timeRemaining.Minutes}分钟 {timeRemaining.Seconds}秒";
                CountdownText.Text = countdownString;
            }
        }

        private void MainWindow_Closing(object sender, CancelEventArgs e)
        {
            if (notifyIcon != null)
            {
                notifyIcon.Dispose();
                notifyIcon = null;
            }
        }

        private void MainWindow_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        private void CloseMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close(); 
        }

        private void SettingMenu_Click(object sender, RoutedEventArgs e)
        {
            SettingsWindow settingsWindow = new SettingsWindow();
            settingsWindow.Owner = this;

            if (settingsWindow.ShowDialog() == true)
            {
                LoadSettings();
                UpdateCountdown();
                System.Windows.MessageBox.Show("设置已保存！");
            }
        }
    }
}
