using CommunityToolkit.Mvvm.ComponentModel;
using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.ViewModels
{
    public partial class FileNodeViewModel : TreeNodeViewModel
    {
        public FileNodeViewModel(FileStats fileStats, TreeNodeViewModel? parentNode = null)
        {
            ArgumentNullException.ThrowIfNull(fileStats, nameof(fileStats));

            Language = fileStats.Language;
            FullPath = fileStats.FilePath;
            CodeLines = fileStats.CodeLines;
            CommentLines = fileStats.CommentLines;
            BlankLines = fileStats.BlankLines;

            ParentNode = parentNode;
            Icon = "\xE8A5";
        }

        public override TreeNodeViewModel? ParentNode { get; }

        [ObservableProperty]
        public partial string Language { get; set; }

        public override string ToString()
        {
            return $"File: {Name} ({ProportionInParent.TotalLines * 100:F2}%)";
        }
    }
}
