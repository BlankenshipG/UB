using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using UBLootEditor.Lib;
using UBLootEditor.Lib.UndoRedo;
using UBLootEditor.Models;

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

        public bool HasUnsavedChanges {
            get => UndoRedo.LastAction > LastSaveTime;
        }

        public static UnDoRedo UndoRedo { get; } = new UnDoRedo();
        public static AppViewModel Instance { get; private set; }

        public bool ShouldUndoRedoActions { get; internal set; } = false;

        public DateTime LastSaveTime { get; set; } = DateTime.MinValue;
        public string OpenedFileName { get; set; } = "";

        public AppViewModel() {
            Instance = this;
            Profile = new LootProfileViewModel();
            if (File.Exists(@"C:\Games\VirindiPlugins\VirindiTank\loot.utl")) {
                var profile = LootProfile.FromUtl(@"C:\Games\VirindiPlugins\VirindiTank\loot.utl");
                Profile = (LootProfileViewModel)profile;
            }
            UndoRedo.ActionPerformed += UndoRedo_ActionPerformed;
            ShouldUndoRedoActions = true;
        }

        private void UndoRedo_ActionPerformed(object sender, UndoRedoEventArgs e) {
            if (!string.IsNullOrEmpty(e.Command.LastActionText()))
                StatusText = e.Command.LastActionText();

            OnPropertyChanged("HasUnsavedChanges");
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
        #region SaveFile Command
        private ICommand mSaveFile;
        public ICommand SaveFileCommand {
            get {
                if (mSaveFile == null)
                    mSaveFile = new Commands.SaveFile(this);
                return mSaveFile;
            }
            set {
                mSaveFile = value;
            }
        }
        #endregion SaveFile Command
        #region SaveFileAs Command
        private ICommand mSaveFileAs;
        public ICommand SaveFileAsCommand {
            get {
                if (mSaveFileAs == null)
                    mSaveFileAs = new Commands.SaveFileAs(this);
                return mSaveFileAs;
            }
            set {
                mSaveFileAs = value;
            }
        }
        #endregion SaveFileAs Command
        #region ExitApplication Command
        private ICommand mExitApplication;
        public ICommand ExitApplicationCommand {
            get {
                if (mExitApplication == null)
                    mExitApplication = new Commands.ExitApplication();
                return mExitApplication;
            }
            set {
                mExitApplication = value;
            }
        }
        #endregion ExitApplication Command

        #region OpenSalvageCombinationRules Command
        private ICommand mOpenSalvageCombinationRules;
        public ICommand OpenSalvageCombinationRulesCommand {
            get {
                if (mOpenSalvageCombinationRules == null)
                    mOpenSalvageCombinationRules = new Commands.OpenSalvageCombinationRules();
                return mOpenSalvageCombinationRules;
            }
            set {
                mOpenSalvageCombinationRules = value;
            }
        }
        #endregion OpenSalvageCombinationRules Command

        #region OpenDocumentation Command
        private ICommand mOpenDocumentation;
        public ICommand OpenDocumentationCommand {
            get {
                if (mOpenDocumentation == null)
                    mOpenDocumentation = new Commands.OpenDocumentation();
                return mOpenDocumentation;
            }
            set {
                mOpenDocumentation = value;
            }
        }
        #endregion OpenDocumentation Command
        #region OpenReportBug Command
        private ICommand mOpenReportBug;
        public ICommand OpenReportBugCommand {
            get {
                if (mOpenReportBug == null)
                    mOpenReportBug = new Commands.OpenReportBug();
                return mOpenReportBug;
            }
            set {
                mOpenReportBug = value;
            }
        }
        #endregion OpenReportBug Command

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

        #region Find Command
        [NonSerialized]
        private ICommand mFind;

        [IgnoreDataMember]
        public ICommand FindCommand {
            get {
                if (mFind == null) {
                    mFind = new Commands.Find();
                }
                return mFind;
            }
            set {
                mFind = value;
            }
        }
        #endregion Find Command
        #endregion Commands

        #region INotifyPropertyChanged Members
        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion INotifyPropertyChanged Members
    }
}
