using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using UBLootEditor.Lib;
using UBLootEditor.Lib.UndoRedo;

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

        public UnDoRedo UndoRedo { get; } = new UnDoRedo();

        public AppViewModel() {
            var parser = new UTLParser(@"C:\Games\VirindiPlugins\VirindiTank\loottest.utl");
            var profile = parser.Parse();
            Profile = new LootProfileViewModel(profile);
            //Profile = new LootProfileViewModel(new Models.LootProfile());
        }

        #region Commands
        #region NewFile Command
        private ICommand mNewFile;
        public ICommand NewFileCommand {
            get {
                if (mNewFile == null)
                    mNewFile = new Commands.NewFile(this);
                return mNewFile;
            }
            set {
                mNewFile = value;
            }
        }
        #endregion NewFile Command
        #region OpenFile Command
        private ICommand mOpenFile;
        public ICommand OpenFileCommand {
            get {
                if (mOpenFile == null)
                    mOpenFile = new Commands.OpenFile(this);
                return mOpenFile;
            }
            set {
                mOpenFile = value;
            }
        }
        #endregion OpenFile Command

        #region Undo Command
        private ICommand mUndo;
        public ICommand UndoCommand {
            get {
                if (mUndo == null)
                    mUndo = new Commands.Undo(this);
                return mUndo;
            }
            set {
                mUndo = value;
            }
        }
        #endregion Undo Command
        #region Redo Command
        private ICommand mRedo;
        public ICommand RedoCommand {
            get {
                if (mRedo == null)
                    mRedo = new Commands.Redo(this);
                return mRedo;
            }
            set {
                mRedo = value;
            }
        }
        #endregion Redo Command
        #endregion Commands

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
