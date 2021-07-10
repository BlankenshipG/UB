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
    public class SaveFile : ICommand {
        public event EventHandler CanExecuteChanged;
        private AppViewModel appViewModel;

        public SaveFile(AppViewModel appViewModel) {
            this.appViewModel = appViewModel;
        }

        public bool CanExecute(object parameter) {
            return true;
        }

        public void Execute(object parameter) {
            // this is needed to force changes on any text inputs before doing our save
            AppViewModel.Instance.Profile.IsSearchFocused = true;
            if (string.IsNullOrWhiteSpace(AppViewModel.Instance.OpenedFileName)) {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "VTClassic Loot Files (*.utl)|*.utl";
                saveFileDialog.DefaultExt = "utl";

                if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                    WriteFile(saveFileDialog.FileName);
                    AppViewModel.Instance.OpenedFileName = saveFileDialog.FileName;
                }
            }
            else {
                WriteFile(AppViewModel.Instance.OpenedFileName);
            }
        }

        private void WriteFile(string filePath) {
            AppViewModel.Instance.StatusText = $"Saved File: {filePath}";
            AppViewModel.Instance.LastSaveTime = DateTime.UtcNow;
            var profile = (LootProfile)AppViewModel.Instance.Profile;
            profile.WriteUtl(filePath);
        }
    }
}
