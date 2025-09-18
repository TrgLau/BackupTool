namespace BackupTool
{
    public enum BackupType
    {
        Directory,
        File
    }

    public class GameProfile
    {
        public string Name { get; set; }
        public string SavePath { get; set; }
        public BackupType BackupType { get; set; }
    }
}