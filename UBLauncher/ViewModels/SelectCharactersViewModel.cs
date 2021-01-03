using Caliburn.Micro;
using SQLiteNetExtensionsAsync.Extensions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels {
    class SelectableCharacter {
        public Character Character { get; set; }

        public bool Selected { get; set; }
    }

    class SelectCharactersViewModel : Screen {
        private IEventAggregator eventAggregator;

        public BindableCollection<SelectableCharacter> Characters = new BindableCollection<SelectableCharacter>();
        public BindableCollection<SelectableCharacter> FilteredCharacters { get; set; } = new BindableCollection<SelectableCharacter>();

        private List<Character> _existingCharacters = new List<Character>();
        public List<Character> ExistingCharacters {
            get { return _existingCharacters; }
            set {
                _existingCharacters = value;
                NotifyOfPropertyChange(() => ExistingCharacters);
            }
        }

        private string _windowTitle = "Select Characters";
        public string WindowTitle {
            get { return _windowTitle; }
            set { _windowTitle = value; NotifyOfPropertyChange(() => WindowTitle); }
        }

        private string _characterFilterText = "";
        public string CharacterFilterText {
            get { return _characterFilterText; }
            set {
                _characterFilterText = value;
                NotifyOfPropertyChange(() => CharacterFilterText);

                Filter();
            }
        }

        private int _selectedCount;
        public int SelectedCount {
            get {
                return _selectedCount;
            }
            set {
                _selectedCount = value;
                NotifyOfPropertyChange(() => SelectedCount);
                NotifyOfPropertyChange(() => AddedCharacters);
                NotifyOfPropertyChange(() => RemovedCharacters);
                NotifyOfPropertyChange(() => HasAddedCharacters);
                NotifyOfPropertyChange(() => HasRemovedCharacters);
            }
        }

        public bool HasAddedCharacters {
            get { return Characters.Where(c => c.Selected && !ExistingCharacters.Contains(c.Character)).Count() > 0; }
        }

        public bool HasRemovedCharacters {
            get { return ExistingCharacters.Where(ec => !Characters.Where(c => c.Selected).Select(c => c.Character).ToList().Contains(ec)).Count() > 0; }
        }

        public string AddedCharacters {
            get {
                return "Adding Characters: " + string.Join(", ", Characters.Where(c => c.Selected && ExistingCharacters.Where(p => p.Id == c.Character.Id).Count() == 0).Select(c => c.Character.Name));
            }
        }

        public string RemovedCharacters {
            get {
                return "Removing Characters: " + string.Join(", ", Characters.Where(c => {
                        return !c.Selected && ExistingCharacters.FindIndex(pc => pc.Id == c.Character.Id) >= 0;
                    }).Select(c => c.Character.Name));
            }
        }

        public SelectCharactersViewModel(IEventAggregator eventAggregator) {
            this.eventAggregator = eventAggregator;
        }

        protected override void OnActivate() {
            foreach (var character in Database.Characters.Items) {
                Characters.Add(new SelectableCharacter() {
                    Character = character,
                    Selected = ExistingCharacters.Where(c => c.Id==character.Id).Count() > 0
                });
            }
            
            Filter();
        }

        private void Filter() {
            FilteredCharacters.Clear();
            foreach (var character in Characters) {
                if (character.Character.Name.ToLower().Contains(CharacterFilterText)) {
                    FilteredCharacters.Add(character);
                }
            }
            NotifyOfPropertyChange(() => FilteredCharacters);
        }

        public void SelectionChanged() {
            SelectedCount = Characters.Where(c => c.Selected).Count();
        }

        public void Cancel() {
            TryClose();
        }

        public void SaveCharacters() {
            var selectedCharacters = Characters.Where(c => c.Selected).Select(c => c.Character).ToList();
            eventAggregator.PublishOnUIThread(new SelectCharactersEvent(selectedCharacters));
            TryClose();
        }
    }
}
