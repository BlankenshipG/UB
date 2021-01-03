using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLauncher.Models {
    public class Settings {
        [PrimaryKey]
        public int Id { get; set; } = 1;

        public bool ShouldEatClients { get; set; } = false;

        public string ACClientPath { get; set; } = @"C:\Turbine\Asheron's Call\acclient.exe";

        public string ACClientPrefsPath { get; set; }

        public int ClientRelaunchDelayMilliseconds { get; set; } = 10000;

        public int ClientLaunchIntervalMilliseconds { get; set; } = 5000;

        public Settings() {
            ACClientPrefsPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Asheron's Call", "UserPreferences.ini");
        }
    }
}
