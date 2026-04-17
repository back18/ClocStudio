using CommunityToolkit.Mvvm.ComponentModel;
using QuanLib.ClocAnalyzer;
using QuanLib.ClocAnalyzer.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace ClocStudio.ViewModels
{
    public partial class FolderNodeViewModel : TreeNodeViewModel
    {
        public FolderNodeViewModel(FolderStats folderStats, TreeNodeViewModel? parentNode = null)
        {
            ArgumentNullException.ThrowIfNull(folderStats, nameof(folderStats));

            FullPath = folderStats.FolderPath;
            CodeLines = folderStats.CodeLines;
            CommentLines = folderStats.CommentLines;
            BlankLines = folderStats.BlankLines;
            FileCount = folderStats.FileCount;

            ParentNode = parentNode;
            Icon = "\xE8B7";

            IEnumerable<LanguageStatsViewModel> languageStats = folderStats.LanguageStats.Values
                .Select(s => new LanguageStatsViewModel(s, this))
                .OrderByDescending(s => s.GetTotalLines());

            LanguageStats = new ObservableCollection<LanguageStatsViewModel>(languageStats);
            Children = [];
        }

        public override TreeNodeViewModel? ParentNode { get; }

        [ObservableProperty]
        public partial bool IsExpanded { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AverageFileLines))]
        public partial int FileCount { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<TreeNodeViewModel> Children { get; set; }

        [ObservableProperty]
        public partial ObservableCollection<LanguageStatsViewModel> LanguageStats { get; set; }

        public double AverageFileLines => FileCount == 0 ? 0 : (double)TotalLines / FileCount;

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);

            if (e.PropertyName == nameof(TotalLines))
                OnPropertyChanged(nameof(AverageFileLines));
        }

        public override string ToString()
        {
            return $"Folder: {Name} ({ProportionInParent.TotalLines * 100:F2}%)";
        }
    }
}
