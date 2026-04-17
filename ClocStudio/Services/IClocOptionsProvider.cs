using ClocStudio.Models;
using QuanLib.ClocAnalyzer;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Services
{
    public interface IClocOptionsProvider
    {
        public ClocOptions CreateFromClocSettings(ClocSettings clocSettings);
    }
}
