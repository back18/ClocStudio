using ClocStudio.Models;
using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Services.Implementations
{
    public class ClocOptionsProvider : IClocOptionsProvider
    {
        public ClocOptions CreateFromClocSettings(ClocSettings clocSettings)
        {
            return new ClocOptions()
            {
                OutputContentFormat = OutputContentFormat.ByFile,
                OutputFileFormat = OutputFileFormat.Csv,
                CsvDelimiter = ';',
                IsQuiet = true,
                ExcludeDir = clocSettings.ExcludeDir,
                ExcludeLang = clocSettings.ExcludeLang,
                ExcludeExt = clocSettings.ExcludeExt,
                IncludeLang = clocSettings.IncludeLang,
                IncludeExt = clocSettings.IncludeExt
            };
        }
    }
}
