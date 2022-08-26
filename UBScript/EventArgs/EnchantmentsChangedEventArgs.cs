using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.Interfaces;

namespace UBScript.EventArgs {
    public class EnchantmentsChangedEventArgs : System.EventArgs {

        public AddRemoveEventType Type { get; }
        public uint SpellId { get; }
        public Enchantment Enchantment { get; }

        public EnchantmentsChangedEventArgs(AddRemoveEventType type, Enchantment enchantment) {
            Type = type;
            SpellId = enchantment.SpellId;
            Enchantment = enchantment;
        }
    }
}
