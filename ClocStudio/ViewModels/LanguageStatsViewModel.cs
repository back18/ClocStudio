using ClocStudio.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.ViewModels
{
    public partial class LanguageStatsViewModel : ObservableObject, IStats
    {
        public LanguageStatsViewModel(LanguageStats languageStats, FolderNodeViewModel folderNode)
        {
            ArgumentNullException.ThrowIfNull(languageStats, nameof(languageStats));
            ArgumentNullException.ThrowIfNull(folderNode, nameof(folderNode));

            Language = languageStats.Language;
            CodeLines = languageStats.CodeLines;
            CommentLines = languageStats.CommentLines;
            BlankLines = languageStats.BlankLines;
            FileCount = languageStats.FileCount;

            FolderNode = folderNode;
        }

        public FolderNodeViewModel FolderNode { get; }

        [ObservableProperty]
        public partial string Language { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalLines))]
        [NotifyPropertyChangedFor(nameof(AverageFileLines))]
        [NotifyPropertyChangedFor(nameof(ProportionInFolder))]
        public partial int CodeLines { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalLines))]
        [NotifyPropertyChangedFor(nameof(AverageFileLines))]
        [NotifyPropertyChangedFor(nameof(ProportionInFolder))]
        public partial int CommentLines { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalLines))]
        [NotifyPropertyChangedFor(nameof(AverageFileLines))]
        [NotifyPropertyChangedFor(nameof(ProportionInFolder))]
        public partial int BlankLines { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AverageFileLines))]
        public partial int FileCount { get; set; }

        public int TotalLines => CodeLines + CommentLines + BlankLines;

        public double AverageFileLines => FileCount == 0 ? 0 : (double)TotalLines / FileCount;

        public virtual ProportionStats ProportionInFolder => new(this, FolderNode);

        public override string ToString()
        {
            return $"Language: {Language} ({ProportionInFolder.TotalLines * 100:F2}%)";
        }
    }
}
