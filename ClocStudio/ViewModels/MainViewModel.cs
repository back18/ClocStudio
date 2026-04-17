using ClocStudio.Models;
using ClocStudio.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using QuanLib.ClocAnalyzer;
using QuanLib.ClocAnalyzer.Extensions;
using QuanLib.ClocAnalyzer.Services;
using QuanLib.Core;
using QuanLib.IO.FileSystem;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Text;
using System.Windows;

namespace ClocStudio.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public MainViewModel(IClocSettingsProvider clocSettingsProvider,
                             IClocOptionsProvider clocOptionsProvider,
                             IClocProcessProvider clocProcessProvider,
                             IClocFileParseService clocFileParseService,
                             IFileStatsSummaryService fileStatsSummaryService,
                             IPathOpenService pathOpenService)
        {
            ArgumentNullException.ThrowIfNull(clocSettingsProvider, nameof(clocSettingsProvider));
            ArgumentNullException.ThrowIfNull(clocOptionsProvider, nameof(clocOptionsProvider));
            ArgumentNullException.ThrowIfNull(clocProcessProvider, nameof(clocProcessProvider));
            ArgumentNullException.ThrowIfNull(clocFileParseService, nameof(clocFileParseService));
            ArgumentNullException.ThrowIfNull(fileStatsSummaryService, nameof(fileStatsSummaryService));
            ArgumentNullException.ThrowIfNull(pathOpenService, nameof(pathOpenService));

            _clocSettingsProvider = clocSettingsProvider;
            _clocOptionsProvider = clocOptionsProvider;
            _clocProcessProvider = clocProcessProvider;
            _clocFileParseService = clocFileParseService;
            _fileStatsSummaryService = fileStatsSummaryService;
            _pathOpenService = pathOpenService;

            TreeNodes = [];
        }

        private readonly IClocSettingsProvider _clocSettingsProvider;
        private readonly IClocOptionsProvider _clocOptionsProvider;
        private readonly IClocProcessProvider _clocProcessProvider;
        private readonly IClocFileParseService _clocFileParseService;
        private readonly IFileStatsSummaryService _fileStatsSummaryService;
        private readonly IPathOpenService _pathOpenService;

        [ObservableProperty]
        public partial ObservableCollection<TreeNodeViewModel> TreeNodes { get; set; }

        [ObservableProperty]
        public partial TreeNodeViewModel? SelectedNode { get; set; }

        [ObservableProperty]
        public partial int LoadedFileCount { get; set; }

        [RelayCommand]
        public async Task OpenAnalyze()
        {
            OpenFolderDialog dialog = new()
            {
                Title = "选择项目文件夹",
                Multiselect = true
            };

            bool? result = dialog.ShowDialog();
            if (result != true)
                return;

            foreach (string folder in dialog.FolderNames)
            {
                if (AnalyzeCommand.IsRunning && AnalyzeCommand.ExecutionTask is not null)
                    await AnalyzeCommand.ExecutionTask;
                if (AnalyzeCommand.CanExecute(folder))
                    await AnalyzeCommand.ExecuteAsync(folder);
            }
        }

        [RelayCommand]
        public async Task Analyze(string? targetFolder)
        {
            if (!Directory.Exists(targetFolder))
                return;

            targetFolder = Path.GetFullPath(targetFolder);
            if (TreeNodes.Any(s => s.FullPath == targetFolder))
                return;

            ClocSettings clocSettings = _clocSettingsProvider.GetClocSettings();
            if (!File.Exists(clocSettings.ClocExecutablePath))
            {
                string clocExePath = SetClocDialog.ShowAndGetPath(Application.Current.MainWindow);
                if (!File.Exists(clocExePath))
                    return;

                clocSettings.ClocExecutablePath = clocExePath;
                await _clocSettingsProvider.SaveClocSettingsAsync();
            }

            ClocOptions clocOptions = _clocOptionsProvider.CreateFromClocSettings(clocSettings);
            string clocExe = clocSettings.ClocExecutablePath;
            IClocProcessService clocProcessService = _clocProcessProvider.CreateService(clocExe);

            LoadedFileCount = 0;
            Progress<int> progress = new(value => LoadedFileCount = value);
            string[] clocOutput = await ExecuteAsync(clocProcessService, targetFolder, clocOptions, progress);
            if (clocOutput.Length == 0)
                return;

            FileStats[] fileStats = _clocFileParseService.Parse(clocOutput, clocOptions.CsvDelimiter);
            FolderStats[] folderStats = _fileStatsSummaryService.Summarize(targetFolder, fileStats);

            FolderNodeViewModel folderNode = BuildRootNode(targetFolder, folderStats, fileStats);
            TreeNodes.Add(folderNode);
            RemoveNodeCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanRemoveNode))]
        public void RemoveNode(FolderNodeViewModel? folderNode)
        {
            if (folderNode is null)
                return;

            if (!TreeNodes.Remove(folderNode))
                return;

            if (SelectedNode is not null && ReferenceEquals(TreeNodeViewModel.GetRootNode(SelectedNode), folderNode))
                SelectedNode = null;

            RemoveNodeCommand.NotifyCanExecuteChanged();
        }

        [RelayCommand(CanExecute = nameof(CanOpenFolderInExplorer))]
        public void OpenFolderInExplorer(FolderNodeViewModel? folderNode)
        {
            if (folderNode is null)
                return;

            try
            {
                _pathOpenService.OpenDirectory(folderNode.FullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"文件夹打开失败: {Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand(CanExecute = nameof(CanOpenFileInTextEditor))]
        public void OpenFileInTextEditor(FileNodeViewModel? fileNode)
        {
            if (fileNode is null)
                return;

            try
            {
                _pathOpenService.OpenFile(fileNode.FullPath);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"文件打开失败: {Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        [RelayCommand]
        public void Exit()
        {
            Application.Current.Shutdown();
        }

        private static FolderNodeViewModel BuildRootNode(string targetFolder, FolderStats[] folderStats, FileStats[] fileStats)
        {
            DeviceNode deviceNode = new(targetFolder, Path.DirectorySeparatorChar);
            Dictionary<string, FolderStats> folderStatsDict = [];
            Dictionary<string, FileStats> fileStatsDict = [];

            foreach (FolderStats folderStat in folderStats)
            {
                string folderPath = folderStat.FolderPath;
                folderStatsDict.Add(folderPath, folderStat);

                if (folderPath == targetFolder)
                    continue;

                deviceNode.CreateDirectoryNode(folderPath);
            }

            foreach (FileStats fileStat in fileStats)
            {
                string filePath = fileStat.FilePath;
                fileStatsDict.Add(filePath, fileStat);

                deviceNode.CreateFileNode(filePath);
            }

            return BuildFolderNode(targetFolder, null, deviceNode, folderStatsDict, fileStatsDict);
        }

        private static FolderNodeViewModel BuildFolderNode(
            string folderPath,
            FolderNodeViewModel? parentNode,
            DeviceNode deviceNode,
            Dictionary<string, FolderStats> folderStatsDict,
            Dictionary<string, FileStats> fileStatsDict)
        {
            FolderStats folderStats = folderStatsDict[folderPath];
            FolderNodeViewModel folderNode = new(folderStats, parentNode);

            IEnumerable<string> folders = deviceNode.GetDirectoryNodes(folderPath).Select(s => s.GetFullName(Path.DirectorySeparatorChar));
            IEnumerable<string> files = deviceNode.GetFileNodes(folderPath).Select(s => s.GetFullName(Path.DirectorySeparatorChar));
            IEnumerable<FolderStats> childrenFolders = folders.Select(s => folderStatsDict[s]).OrderByDescending(s => s.GetTotalLines());
            IEnumerable<FileStats> childrenFiles = files.Select(s => fileStatsDict[s]).OrderByDescending(s => s.GetTotalLines());

            foreach (FolderStats childrenFolder in childrenFolders)
            {
                FolderNodeViewModel childrenNode = BuildFolderNode(childrenFolder.FolderPath, folderNode, deviceNode, folderStatsDict, fileStatsDict);
                folderNode.Children.Add(childrenNode);
            }

            foreach (FileStats childrenFile in childrenFiles)
            {
                FileNodeViewModel fileNode = new(childrenFile, folderNode);
                folderNode.Children.Add(fileNode);
            }

            return folderNode;
        }

        private static async Task<string[]> ExecuteAsync(IClocProcessService clocProcessService, string targetFolder, ClocOptions clocOptions, IProgress<int> progress)
        {
            try
            {
                return await clocProcessService.ExecuteAsync(targetFolder, clocOptions, progress);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Cloc 分析器执行失败: {Environment.NewLine}{ObjectFormatter.Format(ex)}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return Array.Empty<string>();
            }
        }

        private bool CanRemoveNode(FolderNodeViewModel? folderNode)
        {
            return folderNode is not null && TreeNodes.Contains(folderNode);
        }

        private static bool CanOpenFolderInExplorer(FolderNodeViewModel? folderNode)
        {
            return folderNode is not null && Directory.Exists(folderNode.FullPath);
        }

        private static bool CanOpenFileInTextEditor(FileNodeViewModel? fileNode)
        {
            return fileNode is not null && File.Exists(fileNode.FullPath);
        }
    }
}
