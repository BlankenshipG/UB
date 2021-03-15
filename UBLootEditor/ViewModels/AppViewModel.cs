using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using UBLootEditor.Lib;

namespace UBLootEditor.ViewModels {
    public class AppViewModel : INotifyPropertyChanged {
        private LootProfileViewModel profile;
        public LootProfileViewModel Profile {
            get => profile;
            set {
                profile = value;
                OnPropertyChanged("Profile");
            }
        }

        private bool canUndo;
        public bool CanUndo {
            get => canUndo;
            set {
                canUndo = value;
                OnPropertyChanged("CanUndo");
            }
        }

        private bool canRedo;
        public bool CanRedo {
            get => canRedo;
            set {
                canRedo = value;
                OnPropertyChanged("CanRedo");
            }
        }

        private string statusText = "This is some test status text";
        public string StatusText {
            get => statusText;
            set {
                if (statusText == value)
                    return;
                statusText = value;
                OnPropertyChanged("StatusText");
            }
        }

        public AppViewModel() {
            var parser = new UTLParser(@"C:\Games\VirindiPlugins\VirindiTank\LootSnobV4.utl");
            var profile = parser.Parse();
            Profile = new LootProfileViewModel(profile);
            //Profile = new LootProfileViewModel(new Models.LootProfile());
        }

        #region NewFile Command
        private ICommand mNewFile;
        public ICommand NewFileCommand {
            get {
                if (mNewFile == null)
                    mNewFile = new NewFile(this);
                return mNewFile;
            }
            set {
                mNewFile = value;
            }
        }

        private class NewFile : ICommand {
            public event EventHandler CanExecuteChanged;
            private AppViewModel appViewModel;

            public NewFile(AppViewModel appViewModel) {
                this.appViewModel = appViewModel;
            }

            public bool CanExecute(object parameter) {
                return true;
            }

            public void Execute(object parameter) {
                appViewModel.Profile = new LootProfileViewModel(new Models.LootProfile());
            }
        }
        #endregion NewFile Command

        #region OpenFile Command
        private ICommand mOpenFile;
        public ICommand OpenFileCommand {
            get {
                if (mOpenFile == null)
                    mOpenFile = new OpenFile(this);
                return mOpenFile;
            }
            set {
                mOpenFile = value;
            }
        }

        private class OpenFile : ICommand {
            public event EventHandler CanExecuteChanged;
            private AppViewModel appViewModel;

            public OpenFile(AppViewModel appViewModel) {
                this.appViewModel = appViewModel;
            }

            public bool CanExecute(object parameter) {
                return true;
            }

            public void Execute(object parameter) {
                OpenFileDialog openFileDialog = new OpenFileDialog();
                openFileDialog.Filter = "All Loot Files (*.ubl;*.utl)|*.ubl;*.utl|UB Loot Files (*.ubl)|*.ubl|VTClassic Loot Files (*.utl)|*.utl";
                if (openFileDialog.ShowDialog() == DialogResult.OK) {
                    var parser = new UTLParser(openFileDialog.FileName);
                    var profile = parser.Parse();
                    appViewModel.Profile = new LootProfileViewModel(profile);
                }
            }
        }
        #endregion NewFile Command

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
