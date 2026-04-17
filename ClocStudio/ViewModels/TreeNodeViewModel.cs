using ClocStudio.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ClocStudio.ViewModels
{
    public abstract partial class TreeNodeViewModel : ObservableObject, IStats
    {
        protected TreeNodeViewModel()
        {
            FullPath = string.Empty;
            Icon = "\xE9CE";
        }

        public abstract TreeNodeViewModel? ParentNode { get; }

        public virtual TreeNodeViewModel? RootNode => GetRootNode(this);

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Name))]
        public partial string FullPath { get; set; }

        public virtual string Name => Path.GetFileName(FullPath);

        [ObservableProperty]
        public partial string Icon { get; set; }

        [ObservableProperty]
        public partial bool IsSelected { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalLines))]
        [NotifyPropertyChangedFor(nameof(ProportionInTotal))]
        [NotifyPropertyChangedFor(nameof(ProportionInParent))]
        [NotifyPropertyChangedFor(nameof(ProportionInRoot))]
        public partial int CodeLines { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalLines))]
        [NotifyPropertyChangedFor(nameof(ProportionInTotal))]
        [NotifyPropertyChangedFor(nameof(ProportionInParent))]
        [NotifyPropertyChangedFor(nameof(ProportionInRoot))]
        public partial int CommentLines { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(TotalLines))]
        [NotifyPropertyChangedFor(nameof(ProportionInTotal))]
        [NotifyPropertyChangedFor(nameof(ProportionInParent))]
        [NotifyPropertyChangedFor(nameof(ProportionInRoot))]
        public partial int BlankLines { get; set; }

        public virtual int TotalLines => CodeLines + CommentLines + BlankLines;

        public virtual ProportionStats ProportionInTotal => new(this, new Stats(TotalLines));

        public virtual ProportionStats ProportionInParent => new(this, ParentNode);

        public virtual ProportionStats ProportionInRoot => new(this, RootNode);

        public static TreeNodeViewModel? GetRootNode(TreeNodeViewModel? node)
        {
            if (node is null)
                return null;

            TreeNodeViewModel current = node;
            while (current.ParentNode is not null)
                current = current.ParentNode;

            return current;
        }
    }
}
