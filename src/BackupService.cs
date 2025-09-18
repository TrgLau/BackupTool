using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace BackupTool
{

    public class BackupService
    {
        private readonly string _sourcePath;
        private readonly string _outputDirectory;
        private readonly BackupType _backupType;
        private readonly string _profileName;

        public BackupService(string sourcePath, string outputDirectory, BackupType backupType, string profileName)
        {
            _sourcePath = sourcePath ?? throw new ArgumentNullException(nameof(sourcePath));
            _outputDirectory = outputDirectory ?? throw new ArgumentNullException(nameof(outputDirectory));
            _backupType = backupType;
            _profileName = profileName;
        }
        public IEnumerable<SaveItem> GetBackupItems()
        {
            Directory.CreateDirectory(_outputDirectory);

            var saves = Directory.GetFiles(_outputDirectory, $"*{AppSettings.FileSuffix}")
                                .Where(f => !Path.GetFileName(f).StartsWith("before_overwrite_"));

            var beforeOverwrites = Directory.GetFiles(_outputDirectory, $"before_overwrite_*{AppSettings.FileSuffix}");

            var files = saves.Concat(beforeOverwrites)
                            .OrderByDescending(File.GetLastWriteTime);

            return files.Select(file => new SaveItem(file));
        }
        public void RenameBackup(string filePath, string newName)
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException("Le fichier à renommer n'existe pas.", filePath);

            string newFilePath = Path.Combine(_outputDirectory, newName + AppSettings.FileSuffix);

            if (File.Exists(newFilePath))
                throw new IOException("Un fichier avec ce nom existe déjà.");

            File.Move(filePath, newFilePath);
        }
        public void CreateBackup()
        {
            Directory.CreateDirectory(_outputDirectory);
            int newCounter = GetNextBackupNumber();
            string destinationZipFile = Path.Combine(
                                                    _outputDirectory,
                                                    $"{_profileName}_{newCounter}{AppSettings.FileSuffix}"
                                                );

            if (_backupType == BackupType.Directory)
            {
                if (!Directory.Exists(_sourcePath))
                    throw new DirectoryNotFoundException($"Le dossier source n'existe pas : {_sourcePath}");

                ZipFile.CreateFromDirectory(_sourcePath, destinationZipFile);
            }
            else
            {
                if (!File.Exists(_sourcePath))
                    throw new FileNotFoundException($"Le fichier source n'existe pas : {_sourcePath}", _sourcePath);

                using (var zip = ZipFile.Open(destinationZipFile, ZipArchiveMode.Create))
                {

                    zip.CreateEntryFromFile(_sourcePath, Path.GetFileName(_sourcePath));
                }
            }


            string screenshotPath = null;
            try
            {
                screenshotPath = ScreenCapture.Capture();
                if (screenshotPath != null && File.Exists(destinationZipFile))
                {
                    string entryName = Path.GetFileNameWithoutExtension(screenshotPath) + AppSettings.ScreenshotEntryExtension;
                    using (var zip = ZipFile.Open(destinationZipFile, ZipArchiveMode.Update))
                    {
                        zip.CreateEntryFromFile(screenshotPath, entryName);
                    }
                }
            }
            finally
            {
                if (screenshotPath != null && File.Exists(screenshotPath))
                {
                    File.Delete(screenshotPath);
                }
            }
        }
        public void RestoreSelectedSave(string zipFilePath)
        {
            if (!File.Exists(zipFilePath))
                throw new FileNotFoundException("Le fichier ZIP n'existe pas.", zipFilePath);

            string beforeFile = Path.Combine(_outputDirectory, $"before_overwrite_{GetNextBeforeOverwriteNumber()}{AppSettings.FileSuffix}");

            if (_backupType == BackupType.Directory)
            {
                if (Directory.Exists(_sourcePath))
                    ZipFile.CreateFromDirectory(_sourcePath, beforeFile);
            }
            else
            {
                if (File.Exists(_sourcePath))
                {
                    using (var zip = ZipFile.Open(beforeFile, ZipArchiveMode.Create))
                    {
                        zip.CreateEntryFromFile(_sourcePath, Path.GetFileName(_sourcePath));
                    }
                }
            }

            if (_backupType == BackupType.Directory)
            {
                Directory.CreateDirectory(_sourcePath);
                using (var zip = ZipFile.OpenRead(zipFilePath))
                {
                    foreach (var entry in zip.Entries
                            .Where(e => !e.FullName.EndsWith(AppSettings.ScreenshotEntryExtension, StringComparison.OrdinalIgnoreCase)))
                    {
                        string destinationPath = Path.Combine(_sourcePath, entry.FullName);
                        Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));

                        if (!string.IsNullOrEmpty(entry.Name))
                            entry.ExtractToFile(destinationPath, true);
                    }
                }
            }
            else
            {
                string destinationDirectory = Path.GetDirectoryName(_sourcePath);
                Directory.CreateDirectory(destinationDirectory);

                using (var zip = ZipFile.OpenRead(zipFilePath))
                {
                    var saveEntry = zip.Entries.FirstOrDefault(e =>
                        !e.FullName.EndsWith(AppSettings.ScreenshotEntryExtension, StringComparison.OrdinalIgnoreCase));

                    if (saveEntry != null)
                        saveEntry.ExtractToFile(_sourcePath, true);
                    else
                        throw new InvalidDataException("L'archive ne contient pas de fichier de sauvegarde valide à restaurer.");
                }
            }
        }
        public void DeleteBackup(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            else
            {
                throw new FileNotFoundException("Le fichier à supprimer n'existe pas.", filePath);
            }
        }
        private int GetNextBeforeOverwriteNumber()
        {
            var beforeFiles = Directory.GetFiles(_outputDirectory, $"before_overwrite_*{AppSettings.FileSuffix}");

            if (!beforeFiles.Any())
                return 1;

            int max = 0;
            foreach (var filePath in beforeFiles)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);
                string numberPart = fileName.Replace("before_overwrite_", "");

                if (int.TryParse(numberPart, out int n) && n > max)
                    max = n;
            }

            return max + 1;
        }
        private int GetNextBackupNumber()
        {
            var existingSaves = Directory.GetFiles(_outputDirectory, $"{_profileName}_*{AppSettings.FileSuffix}")
                                        .Where(f => !Path.GetFileName(f).StartsWith("before_overwrite_"))
                                        .ToArray();

            if (!existingSaves.Any())
                return 1;

            int maxCounter = 0;
            foreach (var filePath in existingSaves)
            {
                string fileName = Path.GetFileNameWithoutExtension(filePath);

                var parts = fileName.Split('_');
                if (parts.Length < 2) continue;

                string numberPart = parts[^1];

                if (int.TryParse(numberPart, out int currentNumber) && currentNumber > maxCounter)
                    maxCounter = currentNumber;
            }

            return maxCounter + 1;
        }
    }
}