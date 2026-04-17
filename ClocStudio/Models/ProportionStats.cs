using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Models
{
    public readonly struct ProportionStats
    {
        public ProportionStats(IStats current, IStats? total)
        {
            ArgumentNullException.ThrowIfNull(current, nameof(current));

            _current = current;
            _total = total;
        }

        private readonly IStats? _total;
        private readonly IStats _current;

        public readonly double CodeLines
        {
            get
            {
                if (_total is null)
                    return 1;
                
                if (_total.CodeLines == 0)
                    return 0;

                return (double)_current.CodeLines / _total.CodeLines;
            }
        }

        public readonly double CommentLines
        {
            get
            {
                if (_total is null)
                    return 1;
                
                if (_total.CommentLines == 0)
                    return 0;

                return (double)_current.CommentLines / _total.CommentLines;
            }
        }

        public readonly double BlankLines
        {
            get
            {
                if (_total is null)
                    return 1;
                
                if (_total.BlankLines == 0)
                    return 0;

                return (double)_current.BlankLines / _total.BlankLines;
            }
        }

        public readonly double TotalLines
        {
            get
            {
                if (_total is null)
                    return 1;

                int totalLines = _total.CodeLines + _total.CommentLines + _total.BlankLines;
                if (totalLines == 0)
                    return 0;

                int currentLines = _current.CodeLines + _current.CommentLines + _current.BlankLines;
                return (double)currentLines / totalLines;
            }
        }
    }
}
