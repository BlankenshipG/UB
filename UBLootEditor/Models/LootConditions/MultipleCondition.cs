using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UBLootEditor.Models.LootConditions {
    public enum MultipleConditionType : int {
        Any = 1,
        All = 2
    }

    public class MultipleCondition : LootConditionBase {
        public bool ExpectedResult { get; set; } = true;
        public MultipleConditionType MutipleConditionType { get; set; } = MultipleConditionType.All;

        public ObservableCollection<LootConditionBase> Children { get; set; } = new ObservableCollection<LootConditionBase>();

        public IReadOnlyList<MultipleConditionType> MutipleConditionTypes { get; } = Enum.GetValues(typeof(MultipleConditionType)).Cast<MultipleConditionType>().ToList();

        public IReadOnlyList<bool> ExpectedResultTypes { get; } = new List<bool>() { true, false };

        public MultipleCondition(MultipleCondition parent) : base(parent) {
            base.ConditionType = LootConditionType.Multiple;
    }
    }
}
