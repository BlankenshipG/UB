using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.DataTypes;
using UBCommon.Enums;
using UBCommon.MessageTypes;

namespace UBScript.Interfaces {
    public class Enchantment {
        public LayeredSpellID LayeredId { get; }

        public uint SpellId => LayeredId.id;
        public ushort SpellLayer => LayeredId.layer;

        public bool HasSpellSetId { get; internal set; }

        public SpellCategory Category { get; internal set; }

        public uint Power { get; internal set; }

        public double StartTime { get; internal set; }

        public double Duration { get; internal set; }

        public uint CasterId { get; internal set; }
        
        public float DegradeModifier { get; internal set; }

        public float DegradeLimit { get; internal set; }

        public double LastTimeDegraded { get; internal set; }

        public EnchantmentFlags Flags { get; internal set; }
        public uint StatKey { get; internal set; }
        public float StatValue { get; internal set; }
        public uint SpellSetId { get; internal set; }

        public SpellFlags Effect { get; internal set; }

        public DateTime ExpiresAt => (Duration < 0) ? DateTime.MaxValue : clientReceivedAt + TimeSpan.FromSeconds(Duration) - TimeSpan.FromSeconds(StartTime);

        private DateTime clientReceivedAt;

        public Enchantment(LayeredSpellID layeredId) {
            LayeredId = layeredId;
            clientReceivedAt = DateTime.UtcNow;
        }

        internal static Enchantment FromMessage(UBCommon.DataTypes.Enchantment enchantmentData) {
            var enchantment = new Enchantment(enchantmentData.id);

            enchantment.StartTime = enchantmentData.startTime;
            enchantment.Power = enchantmentData.powerLevel;
            enchantment.CasterId = enchantmentData.caster;
            enchantment.DegradeLimit = enchantmentData.degradeLimit;
            enchantment.DegradeModifier = enchantmentData.degradeModifier;
            enchantment.Duration = enchantmentData.duration;
            enchantment.HasSpellSetId = enchantmentData.hasSpellSetID > 0;
            enchantment.LastTimeDegraded = enchantmentData.lastTimeDegraded;
            enchantment.Power = enchantmentData.powerLevel;
            enchantment.Category = (SpellCategory)(uint)enchantmentData.spellCategory;
            enchantment.StartTime = enchantmentData.startTime;
            enchantment.Flags = enchantmentData.smod.type;
            enchantment.StatKey = enchantmentData.smod.key;
            enchantment.StatValue = enchantmentData.smod.value;

            return enchantment;
        }
    }
}
