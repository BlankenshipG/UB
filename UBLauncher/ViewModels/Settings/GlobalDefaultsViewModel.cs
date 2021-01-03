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

        public bool CaptureACClientWindows {
            get {
                return Database.Settings.ShouldEatClients;
            }
            set {
                Database.Settings.ShouldEatClients = value;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => CaptureACClientWindows);
            }
        }

        public string ClientRelaunchDelayMilliseconds {
            get {
                return Database.Settings.ClientRelaunchDelayMilliseconds.ToString();
            }
            set {
                if (!Int32.TryParse(value, out int result))
                    return;
                Database.Settings.ClientRelaunchDelayMilliseconds = result;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => ClientRelaunchDelayMilliseconds);
            }
        }

        public string ClientLaunchIntervalMilliseconds {
            get {
                return Database.Settings.ClientLaunchIntervalMilliseconds.ToString();
            }
            set {
                if (!Int32.TryParse(value, out int result))
                    return;
                Database.Settings.ClientLaunchIntervalMilliseconds = result;
                Database.SaveSettings().AsResult();
                NotifyOfPropertyChange(() => ClientLaunchIntervalMilliseconds);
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
