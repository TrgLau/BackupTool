using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Forms;

namespace BackupTool
{
    public class ConfigurationService
    {
        private static readonly string ConfigFile = Path.Combine(AppSettings._baseBackupDirectory, "config.json");

        public bool AutoBackupEnabled { get; set; }
        public int AutoBackupIntervalMinutes { get; set; } = 5;
        public List<GameProfile> GameProfiles { get; set; } = new List<GameProfile>();

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public Keys ShortcutKey { get; set; } = Keys.F12;

        public void Save()
        {
            Directory.CreateDirectory(AppSettings._baseBackupDirectory);

            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(ConfigFile, json);
        }

        public static ConfigurationService Load()
        {
            if (!File.Exists(ConfigFile))
                return new ConfigurationService();

            try
            {
                var options = new JsonSerializerOptions
                {
                    Converters = { new JsonStringEnumConverter() }
                };

                string json = File.ReadAllText(ConfigFile);
                return JsonSerializer.Deserialize<ConfigurationService>(json, options)
                       ?? new ConfigurationService();
            }
            catch
            {
                return new ConfigurationService();
            }
        }
    }
}
