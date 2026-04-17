using Microsoft.Win32;
using QuanLib.Core;
using System;
using System.Diagnostics;
using System.IO;
using System.Windows;

namespace ClocStudio
{
    public partial class SetClocDialog : Window
    {
        private const string ClocReleaseUrl = "https://github.com/AlDanial/cloc/releases";

        public SetClocDialog()
        {
            InitializeComponent();
        }

        public string SelectedFilePath { get; private set; } = string.Empty;

        public static string ShowAndGetPath(Window? owner = null)
        {
            SetClocDialog dialog = new()
            {
                Owner = owner
            };

            bool? result = dialog.ShowDialog();
            return result == true ? dialog.SelectedFilePath : string.Empty;
        }

        private void ReleaseLink_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo(ClocReleaseUrl)
                {
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"无法打开下载页面:{Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SelectFileButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new()
            {
                Title = "选择 Cloc 可执行文件",
                Filter = "可执行文件 (*.exe)|*.exe|所有文件 (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

            bool? result = dialog.ShowDialog(this);
            if (result != true)
                return;

            string filePath = dialog.FileName;
            if (!File.Exists(filePath))
                return;

            SelectedFilePath = filePath;
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedFilePath = string.Empty;
            DialogResult = false;
        }
    }
}
