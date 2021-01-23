using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UBLauncher.Lib;

namespace UBLauncher.ViewModels.Settings {
    class GlobalDefaultsViewModel : Caliburn.Micro.Screen {

        public string ACClientPath {
            get {
                return Database.Settings.ACClientPath;
            }
            set {
                Database.Settings.ACClientPath = value;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => ACClientPath);
            }
        }

        public string ACClientPrefsPath {
            get {
                return Database.Settings.ACClientPrefsPath;
            }
            set {
                Database.Settings.ACClientPrefsPath = value;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => ACClientPrefsPath);
            }
        }

        public bool RememberClientPosition {
            get {
                return Database.Settings.RememberClientPosition;
            }
            set {
                Database.Settings.RememberClientPosition = value;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => RememberClientPosition);
            }
        }

        public int MaxClients {
            get {
                return Database.Settings.MaxClients;
            }
            set {
                Database.Settings.MaxClients = value;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => MaxClients);
            }
        }

        public void BrowseACClientPath() {
            OpenFileDialog openFileDialog = new OpenFileDialog() {
                FileName = Path.GetFileName(ACClientPath),
                InitialDirectory = Path.GetDirectoryName(ACClientPath)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ACClientPath = openFileDialog.FileName;

            openFileDialog.Dispose();
        }

        public void BrowseACClientPrefsPath() {
            OpenFileDialog openFileDialog = new OpenFileDialog() {
                FileName = Path.GetFileName(ACClientPrefsPath),
                InitialDirectory = Path.GetDirectoryName(ACClientPrefsPath)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ACClientPrefsPath = openFileDialog.FileName;

            openFileDialog.Dispose();
        }
    }
}
