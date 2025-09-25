using Microsoft.Win32;
using System;
using System.Windows;

namespace windowsDesktopTodolist
{
    public partial class SettingsWindow : Window
    {
        private const string AppName = "TimedownApp"; 
        private static readonly string AppPath = System.Reflection.Assembly.GetExecutingAssembly().Location;

        public SettingsWindow()
        {
            InitializeComponent();
            LoadSettings();
        }

        private void LoadSettings()
        {
            TargetDatePicker.SelectedDate = Properties.Settings.Default.TargetDate;
            TargetTimeTextBox.Text = Properties.Settings.Default.TargetDate.ToString("HH:mm");
            StartOnBootCheckBox.IsChecked = Properties.Settings.Default.StartOnBoot;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (TargetDatePicker.SelectedDate.HasValue && TimeSpan.TryParse(TargetTimeTextBox.Text, out TimeSpan time))
            {
                
                DateTime newTargetDate = TargetDatePicker.SelectedDate.Value.Date + time;

                Properties.Settings.Default.TargetDate = newTargetDate;
                Properties.Settings.Default.StartOnBoot = StartOnBootCheckBox.IsChecked ?? false;
                Properties.Settings.Default.Save();

                SetStartup(Properties.Settings.Default.StartOnBoot);

                this.DialogResult = true;
                this.Close();
            }
            else
            {
                System.Windows.MessageBox.Show("日期或时间格式无效。请使用 'HH:mm' 格式输入时间。", "输入错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        
        private void SetStartup(bool enable)
        {
            try
            {
                // 打开注册表项
                RegistryKey rk = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true);

                if (enable)
                {
                    // 添加一个值，指向我们的应用程序路径
                    rk.SetValue(AppName, AppPath);
                }
                else
                {
                    // 删除该值
                    rk.DeleteValue(AppName, false);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"操作注册表失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
