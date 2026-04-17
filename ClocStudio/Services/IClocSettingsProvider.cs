using ClocStudio.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Services
{
    public interface IClocSettingsProvider
    {
        public ClocSettings GetClocSettings();

        public Task SaveClocSettingsAsync();

        public Task ReloadClocSettingsAsync();
    }
}
