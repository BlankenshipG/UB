using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Models.LoginRules;

namespace UBLauncher.Models {
    public enum JobConditionType {
        Multiple = 1,

        Always = 100,
        Never = 101,

        QuestFlag = 1000,
        CharacterLevel = 1001,
        CharacterName = 1002,
        LastLoginTime = 1003,
        PackSpace = 1004,
        ItemCount = 1005
    }

    public enum NumberComparisonOperator {
        LessThan = 1,
        EqualTo = 2,
        GreaterThan = 3
    }

    public class JobCondition {
        public MultipleCondition Parent { get; set; }

        public JobConditionType ConditionType { get; set; } = JobConditionType.Multiple;

        public JobCondition() {

        }

        public JobCondition(MultipleCondition pp) {
            Parent = pp;
        }

        public void Remove() {
            var title = "Delete Confirmation";
            var text = $"Are you sure you want to delete the {GetType().ToString().Split('.').Last()}?";
            MessageBoxResult messageBoxResult = MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                Parent?.Children.Remove(this);
            }
        }
    }
}
