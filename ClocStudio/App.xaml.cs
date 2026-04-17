using ClocStudio.Models;
using ClocStudio.Services;
using ClocStudio.Services.Implementations;
using ClocStudio.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using QuanLib.ClocAnalyzer.Services;
using QuanLib.ClocAnalyzer.Services.Implementations;
using QuanLib.Core;
using System.Configuration;
using System.Data;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;

namespace ClocStudio
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public const string ClocSettingsPath = "clocsettings.json";
        private static readonly JsonSerializerOptions JsonSerializerOptions = new() { WriteIndented = true };

        public static ClocSettings ClocSettings
        {
            get => field ?? throw new InvalidOperationException("ClocSettings has not been initialized.");
            set => field = value;
        }

        public App()
        {
            ServiceCollection serviceCollection = new();
            ConfigureServices(serviceCollection);
            ServiceProvider = serviceCollection.BuildServiceProvider();
        }

        public IServiceProvider ServiceProvider { get; }

        private static void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<IClocArgumentsProvider, ClocArgumentsProvider>();
            services.AddSingleton<IClocProcessProvider, ClocProcessProvider>();
            services.AddSingleton<IClocProcessService, ClocProcessService>();
            services.AddSingleton<IClocFileParseService, ClocCsvParseService>();
            services.AddSingleton<IFileStatsSummaryService, FileStatsSummaryService>();
            services.AddSingleton<IClocSettingsProvider, ClocSettingsProvider>();
            services.AddSingleton<IClocOptionsProvider, ClocOptionsProvider>();
            services.AddSingleton<IPathOpenService, PathOpenService>();

            services.AddTransient<MainViewModel>();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            await LoadClocSettingsAsync();

            MainWindow mainWindow = new()
            {
                DataContext = ServiceProvider.GetRequiredService<MainViewModel>()
            };

            mainWindow.Show();
        }

        public static async Task SaveClocSettingsAsync()
        {
            try
            {
                string json = JsonSerializer.Serialize(ClocSettings, JsonSerializerOptions);
                await File.WriteAllTextAsync(ClocSettingsPath, json, Encoding.UTF8);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cloc 配置文件保存失败: {Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static async Task LoadClocSettingsAsync()
        {
            try
            {
                if (File.Exists(ClocSettingsPath))
                {
                    string json = await File.ReadAllTextAsync(ClocSettingsPath, Encoding.UTF8);
                    ClocSettings = JsonSerializer.Deserialize<ClocSettings>(json, JsonSerializerOptions) ?? new ClocSettings();
                }
                else
                {
                    ClocSettings = new ClocSettings();
                    try
                    {
                        await SaveClocSettingsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Cloc 配置文件创建失败: {Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cloc 配置文件加载失败: {Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                ClocSettings = new ClocSettings();
            }
        }
    }
}
