using Newtonsoft.Json;
using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UBLauncher.Lib;
using UBLauncher.Models.LoginRules;

namespace UBLauncher.Models {
    public class Job : ModelBase {
        private string _name = "New Job";
        public string Name {
            get => _name;
            set {
                _name = value;
                NotifyOfPropertyChange("Name");
            }
        }
        private bool _enabled = true;
        public bool Enabled {
            get => _enabled;
            set {
                _enabled = value;
                NotifyOfPropertyChange("Enabled");
            }
        }

        private int _order;
        public int Order {
            get => _order;
            set {
                _order = value;
                NotifyOfPropertyChange("Order");
            }
        }

        private int _profileId;
        [ForeignKey(typeof(Profile))]
        public int ProfileId {
            get => _profileId;
            set {
                _profileId = value;
                NotifyOfPropertyChange("ProfileId");
                NotifyOfPropertyChange("Profile");
            }
        }

        [Ignore]
        public Profile Profile { get => Database.Profiles.Items.Where(p => p.Id == _profileId).FirstOrDefault(); }

        [Ignore]
        public MultipleCondition RootCondition { get; set; } = new MultipleCondition(null);

        [Ignore]
        public ObservableCollection<JobAction> Actions { get; set; } = new ObservableCollection<JobAction>();

        [JsonIgnore]
        public string SerializedConditions { get; set; }

        [JsonIgnore]
        public string SerializedActions { get; set; }

        private static JsonSerializerSettings serializersettings = new JsonSerializerSettings() {
            TypeNameHandling = TypeNameHandling.Objects,
            PreserveReferencesHandling = PreserveReferencesHandling.Objects
        };

        internal override void Init() {
            if (!string.IsNullOrWhiteSpace(SerializedConditions))
                RootCondition = JsonConvert.DeserializeObject<MultipleCondition>(SerializedConditions, serializersettings);

            if (!string.IsNullOrWhiteSpace(SerializedActions)) {
                var items = JsonConvert.DeserializeObject<List<JobAction>>(SerializedActions, serializersettings);
                foreach (var item in items)
                    Actions.Add(item);
            }

            SetParent(RootCondition);
        }

        private void SetParent(MultipleCondition condition) {
            foreach (var child in condition.Children) {
                child.Parent = condition;
                if (child is MultipleCondition)
                    SetParent(child as MultipleCondition);
            }
        }

        internal override void SavePrep() {
            base.SavePrep();
            SerializedActions = JsonConvert.SerializeObject(Actions, Formatting.Indented, serializersettings);
            SerializedConditions = JsonConvert.SerializeObject(RootCondition, Formatting.Indented, serializersettings);
        }
    }
}
