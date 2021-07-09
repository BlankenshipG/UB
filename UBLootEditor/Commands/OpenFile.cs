using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using UBLootEditor.Lib;
using UBLootEditor.Models;
using UBLootEditor.ViewModels;

namespace UBLootEditor.Commands {
    public class OpenFile : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public OpenFile(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            AppViewModel.Instance.Profile.IsSearchFocused = true;
            if (AppViewModel.Instance.HasUnsavedChanges) {
                var res = MessageBox.Show("You have unsaved changes, are you sure you want to open a new file? Unsaved changes will be lost!", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                if (res != DialogResult.OK)
                    return;
            }
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "All Loot Files (*.ubl;*.utl)|*.ubl;*.utl|UB Loot Files (*.ubl)|*.ubl|VTClassic Loot Files (*.utl)|*.utl";
            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                AppViewModel.Instance.ShouldUndoRedoActions = false;
                var profile = LootProfile.FromUtl(openFileDialog.FileName);
                AppViewModel.UndoRedo.Clear();
                appViewModel.Profile = (LootProfileViewModel)profile;
                AppViewModel.Instance.ShouldUndoRedoActions = true;
                AppViewModel.Instance.OpenedFileName = openFileDialog.FileName;
                AppViewModel.Instance.StatusText = $"Opened File: {openFileDialog.FileName}";
            }
        }
    }
}
