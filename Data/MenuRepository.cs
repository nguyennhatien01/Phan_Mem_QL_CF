using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Linq;
using System.Windows.Forms;

namespace LOGIN.Data
{
    public class MenuRepository
    {
        public string StorageFolder { get; }
        public string FilePath => Path.Combine(StorageFolder, "menu.json");

        // default: %AppData%\CafeApp
        public MenuRepository(string appFolderName = "CafeApp")
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            StorageFolder = Path.Combine(appData, appFolderName);
            if (!Directory.Exists(StorageFolder))
                Directory.CreateDirectory(StorageFolder);

            TryMigrateFromLegacyText();
        }

        // For tests or custom location
        public MenuRepository(string storageFolder, bool forTests)
        {
            StorageFolder = storageFolder;
            if (!Directory.Exists(StorageFolder))
                Directory.CreateDirectory(StorageFolder);
        }

        public List<Food> Load()
        {
            if (!File.Exists(FilePath)) return new List<Food>();
            try
            {
                using (var fs = File.OpenRead(FilePath))
                {
                    var ser = new DataContractJsonSerializer(typeof(List<Food>));
                    var obj = ser.ReadObject(fs) as List<Food>;
                    return obj ?? new List<Food>();
                }
            }
            catch
            {
                return new List<Food>();
            }
        }

        public void Save(IEnumerable<Food> menu)
        {
            try
            {
                using (var ms = new MemoryStream())
                {
                    var ser = new DataContractJsonSerializer(typeof(List<Food>));
                    ser.WriteObject(ms, new List<Food>(menu));
                    File.WriteAllBytes(FilePath, ms.ToArray());
                }
            }
            catch (Exception ex)
            {
                throw new IOException("Failed to save menu.json", ex);
            }
        }

        // If an old menu.txt exists in Application.StartupPath, convert it to menu.json and backup original.
        void TryMigrateFromLegacyText()
        {
            try
            {
                var legacy = Path.Combine(Application.StartupPath, "menu.txt");
                if (!File.Exists(legacy)) return;

                var lines = File.ReadAllLines(legacy);
                var list = new List<Food>();
                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var parts = line.Split(new[] { '|' }, 2);
                    if (parts.Length != 2) continue;
                    var name = parts[0].Trim();
                    if (decimal.TryParse(parts[1], out decimal price))
                        list.Add(new Food(name, price));
                }

                if (list.Count > 0)
                {
                    // backup original
                    var bak = legacy + ".bak";
                    try { File.Copy(legacy, bak, true); } catch { }
                    try { Save(list); } catch { }
                }
            }
            catch
            {
                // ignore migration failures
            }
        }
    }
}