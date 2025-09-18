using System;
using System.IO;

namespace BackupTool
{
    public static class AppSettings
    {
        internal static readonly string _baseBackupDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TrgBackupTool", "Saves");
        public const string FileSuffix = ".trg";
        public const string ScreenshotEntryExtension = ".trgdata";
        public static string GetOutputDirectoryForGame(string gameName)
        {
            
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                gameName = gameName.Replace(c.ToString(), "");
            }

            string gameSpecificPath = Path.Combine(_baseBackupDirectory, gameName);
            Directory.CreateDirectory(gameSpecificPath); 
            return gameSpecificPath;
        }
    }
}