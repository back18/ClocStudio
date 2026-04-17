using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Models
{
    public record Stats(int CodeLines, int CommentLines, int BlankLines) : IStats
    {
        public Stats(int totalLines) : this(totalLines, totalLines, totalLines) { }
    }
}
