using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace ClocStudio.Services.Implementations
{
    public class PathOpenService : IPathOpenService
    {
        public void OpenDirectory(string directoryPath)
        {
            string fullPath = Path.GetFullPath(directoryPath);
            if (!Directory.Exists(fullPath))
                throw new DirectoryNotFoundException($"Directory not found: {fullPath}");

            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{fullPath}\"")
            {
                UseShellExecute = true
            });
        }

        public void OpenFile(string filePath)
        {
            string fullPath = Path.GetFullPath(filePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("File not found.", fullPath);

            Process.Start(new ProcessStartInfo(fullPath)
            {
                UseShellExecute = true
            });
        }
    }
}
