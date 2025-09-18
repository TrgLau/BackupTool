using System;
using System.IO;

namespace BackupTool
{
    public class SaveItem
    {
        public string FilePath { get; }
        public string Display { get; }

        public SaveItem(string path)
        {
            FilePath = path;
            DateTime lastWrite = File.GetLastWriteTime(path);
            Display = $"{Path.GetFileName(path)}  —  {lastWrite:dd/MM/yyyy HH:mm:ss}";
        }

        public override string ToString()
        {
            return Display;
        }
    }
}