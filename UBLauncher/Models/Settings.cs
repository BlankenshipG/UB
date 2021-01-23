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

        public bool RememberClientPosition { get; set; } = true;

        public string ACClientPath { get; set; } = @"C:\Turbine\Asheron's Call\acclient.exe";

        public string ACClientPrefsPath { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Asheron's Call", "UserPreferences.ini");

        public int MaxClients { get; set; } = 9;

        public Settings() {

        }
    }
}
