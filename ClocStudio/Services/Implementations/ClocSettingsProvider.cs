using ClocStudio.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Services.Implementations
{
    public class ClocSettingsProvider : IClocSettingsProvider
    {
        public ClocSettings GetClocSettings()
        {
            return App.ClocSettings;
        }

        public Task SaveClocSettingsAsync()
        {
            return App.SaveClocSettingsAsync();
        }

        public Task ReloadClocSettingsAsync()
        {
            return App.LoadClocSettingsAsync();
        }
    }
}
