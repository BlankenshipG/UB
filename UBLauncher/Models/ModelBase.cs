using Caliburn.Micro;
using SQLite;
using System;
using System.ComponentModel;
using System.Threading.Tasks;
using UBLauncher.Collections;

namespace UBLauncher.Models {
    public abstract class ModelBase : INotifyPropertyChangedEx, IDisposable {
        private int _id;
        [PrimaryKey, AutoIncrement]
        public int Id {
            get => _id;
            set {
                _id = value;
                NotifyOfPropertyChange("Id");
            }
        }

        [Ignore]
        public bool IsNotifying { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        public ModelBase() {

        }

        public void NotifyOfPropertyChange(string propertyName) {
            IsNotifying = true;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            IsNotifying = false;
        }

        public void Refresh() {
            // what does this do, it's required by INotifyPropertyChangedEx
        }

        public virtual string Validate() {
            return null;
        }

        public virtual int CompareTo(ModelBase target) {
            return Id.CompareTo(target.Id);
        }

        internal virtual void Init() {

        }

        internal virtual void SavePrep() {

        }

        public virtual void Dispose() {

        }
    }
}