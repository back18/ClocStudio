using System;
using System.Collections.Generic;
using System.Text;

namespace ClocStudio.Services
{
    public interface IPathOpenService
    {
        public void OpenDirectory(string directoryPath);

        public void OpenFile(string filePath);
    }
}
