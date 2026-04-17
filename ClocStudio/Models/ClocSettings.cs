using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Models
{
    public class ClocSettings
    {
        public string ClocExecutablePath { get; set; } = string.Empty;

        public List<string> ExcludeDir { get; set; } = [];

        public List<string> ExcludeLang { get; set; } = [];

        public List<string> ExcludeExt { get; set; } = [];

        public List<string> IncludeLang { get; set; } = [];

        public List<string> IncludeExt { get; set; } = [];

        public List<string> OtherOptions { get; set; } = [];
    }
}
