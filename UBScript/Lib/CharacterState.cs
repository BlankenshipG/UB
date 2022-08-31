using ACE.DatLoader;
using ACE.Entity.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.DataTypes;
using UBCommon.Enums;
using UBCommon.HandlerEventArgs;
using UBScript.EventArgs;
using UBScript.Interfaces;
using CharacterOptions1 = UBCommon.Enums.CharacterOptions1;
using Enchantment = UBScript.Interfaces.Enchantment;
using MagicSchool = UBCommon.Enums.MagicSchool;
using SpellId = ACE.Entity.Enum.SpellId;
using CombatMode = UBCommon.Enums.CombatMode;

namespace UBScript.Lib {
    public class CharacterState : IDisposable {
        private const uint VITAE_SPELL_ID = 666;

        private readonly WeakReference _gameStateRef;
        private readonly WeakReference _managerRef;
        private readonly PortalDatDatabase _portalDat;
        private readonly MessageHandler _messages;
        private GameState _gameState => (GameState)_gameStateRef.Target;
        private ScriptManager _manager => (ScriptManager)_managerRef.Target;
        private ILogger _log;
        private Dictionary<LayeredSpellID, Enchantment> _enchantments = new Dictionary<LayeredSpellID, Enchantment>();
        private ClientActions _clientActions;


        /// <summary>
        /// Fired when active enchantments change
        /// </summary>
        public EventHandler<EnchantmentsChangedEventArgs> EnchantmentsChanged;

        public uint CharacterId { get; }

        public Weenie Weenie => _gameState.WorldState.CharacterWeenie;

        /// <summary>
        /// 1 = no vitea, 0.95 = 5% vitae
        /// </summary>
        public float Vitae { get; private set; } = 1.0f;

        public CharacterOptions1 CharacterOptions1 { get; private set; }

        public Interfaces.SpellBook SpellBook { get; }
        public Interfaces.Fellowship Fellowship { get; }
        public Interfaces.Trade Trade { get; }

        public IEnumerable<Enchantment> AllEnchantments => _enchantments.Values;
        public IEnumerable<Enchantment> ActiveEnchantments {
            get {
                // logic from ACE
                return AllEnchantments
                    .GroupBy(enchantment => enchantment.Category)
                    .Select(category => {
                        return category
                        .OrderByDescending(enchantment => enchantment.Power)
                        .ThenByDescending(enchantment => Level8AuraSelfSpells.Contains(enchantment.SpellId))
                        .ThenByDescending(c => SetSpells.Contains(c.SpellId) ? c.SpellId : c.StartTime)
                        .First();
                    });
            }
        }

        public IEnumerable<Enchantment> GetActiveEnchantments(SkillID skillId) {
            return AllEnchantments
                .Where(enchantment => (enchantment.Flags & EnchantmentFlags.Skill) != 0 && enchantment.StatKey == (uint)skillId)
                .GroupBy(enchantment => enchantment.Category)
                .Select(category => {
                    return category
                    .OrderByDescending(enchantment => enchantment.Power)
                    .ThenByDescending(enchantment => Level8AuraSelfSpells.Contains(enchantment.SpellId))
                    .ThenByDescending(c => SetSpells.Contains(c.SpellId) ? c.SpellId : c.StartTime)
                    .First();
                });
        }

        public IEnumerable<Enchantment> GetActiveEnchantments(AttributeID attributeId) {
            return AllEnchantments
                .Where(enchantment => (enchantment.Flags & EnchantmentFlags.Attribute) != 0 && enchantment.StatKey == (uint)attributeId)
                .GroupBy(enchantment => enchantment.Category)
                .Select(category => {
                    return category
                    .OrderByDescending(enchantment => enchantment.Power)
                    .ThenByDescending(enchantment => Level8AuraSelfSpells.Contains(enchantment.SpellId))
                    .ThenByDescending(c => SetSpells.Contains(c.SpellId) ? c.SpellId : c.StartTime)
                    .First();
                });
        }

        public IEnumerable<Enchantment> GetActiveEnchantments(VitalID vitalId) {
            return AllEnchantments
                .Where(enchantment => (enchantment.Flags & EnchantmentFlags.Attribute2nd) != 0 && enchantment.StatKey == (uint)vitalId)
                .GroupBy(enchantment => enchantment.Category)
                .Select(category => {
                    return category
                    .OrderByDescending(enchantment => enchantment.Power)
                    .ThenByDescending(enchantment => Level8AuraSelfSpells.Contains(enchantment.SpellId))
                    .ThenByDescending(c => SetSpells.Contains(c.SpellId) ? c.SpellId : c.StartTime)
                    .First();
                });
        }

        // this ensures level 8 item self spells always take precedence over level 8 item other spells
        private static HashSet<uint> Level8AuraSelfSpells = new HashSet<uint>
        {
            (uint)SpellId.BloodDrinkerSelf8,
            (uint)SpellId.DefenderSelf8,
            (uint)SpellId.HeartSeekerSelf8,
            (uint)SpellId.SpiritDrinkerSelf8,
            (uint)SpellId.SwiftKillerSelf8,
            (uint)SpellId.HermeticLinkSelf8,
        };

        // from ACE
        private HashSet<uint> _setSpells = null;
        private HashSet<uint> SetSpells {
            get {
                if (_setSpells == null) {
                    _setSpells = new HashSet<uint>();
                    foreach (var spellSet in _portalDat.SpellTable.SpellSet.Values) {
                        foreach (var tier in spellSet.SpellSetTiers.Values) {
                            foreach (var spell in tier.Spells) {
                                // cutoff for enchantment manager bug fix sorting
                                if (spell >= (uint)SpellId.SetCoordination1)
                                    _setSpells.Add(spell);
                            }
                        }
                    }
                }

                return _setSpells;
            }
        }

        public CharacterState(uint characterId, GameState gameState, ScriptManager scriptManager, ILogger logger, PortalDatDatabase portalDat, ClientActions clientActions) {
            CharacterId = characterId;
            _gameStateRef = new WeakReference(gameState);
            _managerRef = new WeakReference(scriptManager);
            _portalDat = portalDat;
            _log = logger;
            _clientActions = clientActions;
            SpellBook = _manager.Resolve<Interfaces.SpellBook>();
            Fellowship = _manager.Resolve<Interfaces.Fellowship>();
            Trade = _manager.Resolve<Interfaces.Trade>();

            _manager.MessageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;

            _manager.MessageHandler.Qualities_PrivateRemoveBoolEvent_S2C += MessageHandler_Qualities_PrivateRemoveBoolEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateBool_S2C += MessageHandler_Qualities_PrivateUpdateBool_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveIntEvent_S2C += MessageHandler_Qualities_PrivateRemoveIntEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateInt_S2C += MessageHandler_Qualities_PrivateUpdateInt_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveInt64Event_S2C += MessageHandler_Qualities_PrivateRemoveInt64Event_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateInt64_S2C += MessageHandler_Qualities_PrivateUpdateInt64_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveFloatEvent_S2C += MessageHandler_Qualities_PrivateRemoveFloatEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateFloat_S2C += MessageHandler_Qualities_PrivateUpdateFloat_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveStringEvent_S2C += MessageHandler_Qualities_PrivateRemoveStringEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateString_S2C += MessageHandler_Qualities_PrivateUpdateString_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveInstanceIDEvent_S2C += MessageHandler_Qualities_PrivateRemoveInstanceIDEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateInstanceID_S2C += MessageHandler_Qualities_PrivateUpdateInstanceID_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveDataIDEvent_S2C += MessageHandler_Qualities_PrivateRemoveDataIDEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateDataID_S2C += MessageHandler_Qualities_PrivateUpdateDataID_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttribute2ndLevel_S2C += MessageHandler_Qualities_PrivateUpdateAttribute2ndLevel_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttribute2nd_S2C += MessageHandler_Qualities_PrivateUpdateAttribute2nd_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttributeLevel_S2C += MessageHandler_Qualities_PrivateUpdateAttributeLevel_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttribute_S2C += MessageHandler_Qualities_PrivateUpdateAttribute_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateSkillAC_S2C += MessageHandler_Qualities_PrivateUpdateSkillAC_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateSkillLevel_S2C += MessageHandler_Qualities_PrivateUpdateSkillLevel_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateSkill_S2C += MessageHandler_Qualities_PrivateUpdateSkill_S2C;
            _manager.MessageHandler.Qualities_PrivateRemovePositionEvent_S2C += MessageHandler_Qualities_PrivateRemovePositionEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdatePosition_S2C += MessageHandler_Qualities_PrivateUpdatePosition_S2C;

            _manager.MessageHandler.Magic_DispelEnchantment_S2C += MessageHandler_Magic_DispelEnchantment_S2C;
            _manager.MessageHandler.Magic_DispelMultipleEnchantments_S2C += MessageHandler_Magic_DispelMultipleEnchantments_S2C;
            _manager.MessageHandler.Magic_PurgeBadEnchantments_S2C += MessageHandler_Magic_PurgeBadEnchantments_S2C;
            _manager.MessageHandler.Magic_PurgeEnchantments_S2C += MessageHandler_Magic_PurgeEnchantments_S2C;
            _manager.MessageHandler.Magic_RemoveEnchantment_S2C += MessageHandler_Magic_RemoveEnchantment_S2C;
            _manager.MessageHandler.Magic_RemoveMultipleEnchantments_S2C += MessageHandler_Magic_RemoveMultipleEnchantments_S2C;
            _manager.MessageHandler.Magic_UpdateEnchantment_S2C += MessageHandler_Magic_UpdateEnchantment_S2C;
            _manager.MessageHandler.Magic_UpdateMultipleEnchantments_S2C += MessageHandler_Magic_UpdateMultipleEnchantments_S2C;
        }

        public void Tick() {
            ExpireEnchantments();
        }

        private void ApplyVitae(Enchantment enchantment) {
            Vitae = enchantment.StatValue;
        }

        private void RemoveVitae() {
            Vitae = 0;
        }

        private void ExpireEnchantments() {
            var enchantments = AllEnchantments.ToArray();
            foreach (var enchantment in enchantments) {
                if (enchantment.ExpiresAt <= DateTime.UtcNow) {
                    RemoveEnchantment(enchantment.LayeredId);
                }
            }
        }

        private void ApplyEnchantment(Enchantment enchantment) {
            if (enchantment.SpellId == VITAE_SPELL_ID) {
                ApplyVitae(enchantment);
                return;
            }

            if (_enchantments.ContainsKey(enchantment.LayeredId)) {
                _enchantments[enchantment.LayeredId] = enchantment;
            }
            else {
                _enchantments.Add(enchantment.LayeredId, enchantment);
            }
            EnchantmentsChanged?.Invoke(this, new EnchantmentsChangedEventArgs(Enums.AddRemoveEventType.Added, enchantment));
        }

        private void RemoveEnchantment(LayeredSpellID layeredSpellId) {
            if (layeredSpellId.id == VITAE_SPELL_ID) {
                RemoveVitae();
                return;
            }

            if (_enchantments.TryGetValue(layeredSpellId, out Enchantment enchantment)) {
                _enchantments.Remove(enchantment.LayeredId);
                EnchantmentsChanged?.Invoke(this, new EnchantmentsChangedEventArgs(Enums.AddRemoveEventType.Removed, enchantment));
            }
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            CharacterOptions1 = e.Data.playerModule.options;

            if ((e.Data.qualities.baseQualities.flags & 0x00000001) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.intStatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000080) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.int64StatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000002) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.boolStatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000004) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.floatStatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000010) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.strStatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000040) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.didStatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000008) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.iidStatsTable);
            }
            if ((e.Data.qualities.baseQualities.flags & 0x00000020) != 0) {
                Weenie.UpdateStatsTable(e.Data.qualities.baseQualities.posStatsTable);
            }

            // has attributes cache
            if ((e.Data.qualities.flags & 0x00000001) != 0) {
                var attribCache = e.Data.qualities.attribCache;

                Weenie.UpdateAttribute(AttributeID.Coordination, attribCache.coordination);
                Weenie.UpdateAttribute(AttributeID.Endurance, attribCache.endurance);
                Weenie.UpdateAttribute(AttributeID.Focus, attribCache.focus);
                Weenie.UpdateAttribute(AttributeID.Quickness, attribCache.quickness);
                Weenie.UpdateAttribute(AttributeID.Self, attribCache.self);
                Weenie.UpdateAttribute(AttributeID.Strength, attribCache.strength);

                Weenie.UpdateVital(VitalID.Health, attribCache.health);
                Weenie.UpdateVital(VitalID.Mana, attribCache.mana);
                Weenie.UpdateVital(VitalID.Stamina, attribCache.stamina);
            }

            // has skills table
            if ((e.Data.qualities.flags & 0x00000002) != 0) {
                foreach (var kv in e.Data.qualities.skillTable.table) {
                    Weenie.UpdateSkill(kv.Key, kv.Value);
                }
            }

            // has enchantment registry
            if ((e.Data.qualities.flags & 0x00000200) != 0) {
                var enchantmentRegistry = e.Data.qualities.enchantmentRegistry;
                // has life enchantments
                if ((enchantmentRegistry.enchantmentMask & 0x0001) != 0) {
                    foreach (var enchantment in enchantmentRegistry.lifeSpells.items) {
                        ApplyEnchantment(Enchantment.FromMessage(enchantment));
                    }
                }

                // has creature enchantments
                if ((enchantmentRegistry.enchantmentMask & 0x0002) != 0) {
                    foreach (var enchantment in enchantmentRegistry.creatureSpells.items) {
                        ApplyEnchantment(Enchantment.FromMessage(enchantment));
                    }
                }

                // has vitae
                if ((enchantmentRegistry.enchantmentMask & 0x0004) != 0) {
                    ApplyEnchantment(Enchantment.FromMessage(enchantmentRegistry.vitae));
                }

                // has cooldowns
                if ((enchantmentRegistry.enchantmentMask & 0x0008) != 0) {
                    foreach (var enchantment in enchantmentRegistry.cooldowns.items) {
                        ApplyEnchantment(Enchantment.FromMessage(enchantment));
                    }
                }
            }
        }

        #region Enchantment Message Handlers
        private void MessageHandler_Magic_UpdateMultipleEnchantments_S2C(object sender, Magic_UpdateMultipleEnchantments_S2C_EventArgs e) {
            foreach (var enchantment in e.Data.enchantments.items) {
                ApplyEnchantment(Enchantment.FromMessage(enchantment));
            }
        }

        private void MessageHandler_Magic_UpdateEnchantment_S2C(object sender, Magic_UpdateEnchantment_S2C_EventArgs e) {
            ApplyEnchantment(Enchantment.FromMessage(e.Data.enchantment));
        }

        private void MessageHandler_Magic_RemoveMultipleEnchantments_S2C(object sender, Magic_RemoveMultipleEnchantments_S2C_EventArgs e) {
            foreach (var enchantment in e.Data.enchantments.items) {
                RemoveEnchantment(enchantment);
            }
        }

        private void MessageHandler_Magic_RemoveEnchantment_S2C(object sender, Magic_RemoveEnchantment_S2C_EventArgs e) {
            RemoveEnchantment(e.Data.spell);
        }

        private void MessageHandler_Magic_PurgeEnchantments_S2C(object sender, Magic_PurgeEnchantments_S2C_EventArgs e) {
            var enchantments = AllEnchantments.ToArray();
            foreach (var enchantment in enchantments) {
                if (enchantment.Duration > 0) {
                    RemoveEnchantment(enchantment.LayeredId);
                }
            }
        }

        private void MessageHandler_Magic_PurgeBadEnchantments_S2C(object sender, Magic_PurgeBadEnchantments_S2C_EventArgs e) {
            var enchantments = AllEnchantments.ToArray();
            foreach (var enchantment in enchantments) {
                if (enchantment.Duration > 0 && enchantment.StatValue < 0) {
                    RemoveEnchantment(enchantment.LayeredId);
                }
            }
        }

        private void MessageHandler_Magic_DispelMultipleEnchantments_S2C(object sender, Magic_DispelMultipleEnchantments_S2C_EventArgs e) {
            foreach (var layeredId in e.Data.enchantments.items) {
                RemoveEnchantment(layeredId);
            }
        }

        private void MessageHandler_Magic_DispelEnchantment_S2C(object sender, Magic_DispelEnchantment_S2C_EventArgs e) {
            RemoveEnchantment(e.Data.spell);
        }
        #endregion // Enchantment Message Handlers

        #region Private Update Handlers (for your character)
        private void MessageHandler_Qualities_PrivateRemovePositionEvent_S2C(object sender, Qualities_PrivateRemovePositionEvent_S2C_EventArgs e) {
            /*
            CharacterWeenie._PhysicsDesc._Position.Landcell = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.X = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Y = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Z = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.X = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Y = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Z = 0;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.W = 0;
            */
        }

        private void MessageHandler_Qualities_PrivateUpdateSkill_S2C(object sender, Qualities_PrivateUpdateSkill_S2C_EventArgs e) {
            Weenie.UpdateSkill(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateSkillLevel_S2C(object sender, Qualities_PrivateUpdateSkillLevel_S2C_EventArgs e) {
            Weenie.UpdateSkillPointsRaised(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateSkillAC_S2C(object sender, Qualities_PrivateUpdateSkillAC_S2C_EventArgs e) {
            Weenie.UpdateSkillTraining(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttribute_S2C(object sender, Qualities_PrivateUpdateAttribute_S2C_EventArgs e) {
            Weenie.UpdateAttribute(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttributeLevel_S2C(object sender, Qualities_PrivateUpdateAttributeLevel_S2C_EventArgs e) {
            Weenie.UpdateAttributePointsRaised(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttribute2nd_S2C(object sender, Qualities_PrivateUpdateAttribute2nd_S2C_EventArgs e) {
            Weenie.UpdateVital(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateAttribute2ndLevel_S2C(object sender, Qualities_PrivateUpdateAttribute2ndLevel_S2C_EventArgs e) {
            Weenie.UpdateVitalCurrent((VitalID)e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateUpdateDataID_S2C(object sender, Qualities_PrivateUpdateDataID_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveDataIDEvent_S2C(object sender, Qualities_PrivateRemoveDataIDEvent_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateInstanceID_S2C(object sender, Qualities_PrivateUpdateInstanceID_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveInstanceIDEvent_S2C(object sender, Qualities_PrivateRemoveInstanceIDEvent_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateString_S2C(object sender, Qualities_PrivateUpdateString_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveStringEvent_S2C(object sender, Qualities_PrivateRemoveStringEvent_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateFloat_S2C(object sender, Qualities_PrivateUpdateFloat_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveFloatEvent_S2C(object sender, Qualities_PrivateRemoveFloatEvent_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateInt64_S2C(object sender, Qualities_PrivateUpdateInt64_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveInt64Event_S2C(object sender, Qualities_PrivateRemoveInt64Event_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateInt_S2C(object sender, Qualities_PrivateUpdateInt_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveIntEvent_S2C(object sender, Qualities_PrivateRemoveIntEvent_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdateBool_S2C(object sender, Qualities_PrivateUpdateBool_S2C_EventArgs e) {
            Weenie.AddOrUpdateValue(e.Data.key, e.Data.value);
        }

        private void MessageHandler_Qualities_PrivateRemoveBoolEvent_S2C(object sender, Qualities_PrivateRemoveBoolEvent_S2C_EventArgs e) {
            Weenie.RemoveValue(e.Data.type);
        }

        private void MessageHandler_Qualities_PrivateUpdatePosition_S2C(object sender, Qualities_PrivateUpdatePosition_S2C_EventArgs e) {
            _log.Log($"Qualities_PrivateUpdatePosition_S2C: 0x{(ushort)e.Data.key:X4} {e.Data.key} // landcell: 0x{e.Data.value.landcell:X8}");
            /*
            CharacterWeenie._PhysicsDesc._Position.Landcell = e.Data.value.landcell;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.X = e.Data.value.frame.origin.x;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Y = e.Data.value.frame.origin.y;
            CharacterWeenie._PhysicsDesc._Position._Frame._Origin.Z = e.Data.value.frame.origin.z;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.X = e.Data.value.frame.orientation.x;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Y = e.Data.value.frame.orientation.y;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.Z = e.Data.value.frame.orientation.z;
            CharacterWeenie._PhysicsDesc._Position._Frame._Orientation.W = e.Data.value.frame.orientation.w;
            */
        }
        #endregion // Private Update Handlers

        internal int GetMagicSkill(MagicSchool school) {
            Interfaces.Skill value = null;

            switch (school) {
                case MagicSchool.WarMagic:
                    if (Weenie.Skills.TryGetValue(SkillID.WarMagic, out value)) {
                        return value.Current;
                    }
                    return 0;
                case MagicSchool.LifeMagic:
                    if (Weenie.Skills.TryGetValue(SkillID.LifeMagic, out value)) {
                        return value.Current;
                    }
                    return 0;
                case MagicSchool.VoidMagic:
                    if (Weenie.Skills.TryGetValue(SkillID.VoidMagic, out value)) {
                        return value.Current;
                    }
                    return 0;
                case MagicSchool.CreatureEnchantment:
                    if (Weenie.Skills.TryGetValue(SkillID.CreatureEnchantment, out value)) {
                        return value.Current;
                    }
                    return 0;
                case MagicSchool.ItemEnchantment:
                    if (Weenie.Skills.TryGetValue(SkillID.ItemEnchantment, out value)) {
                        return value.Current;
                    }
                    return 0;
                default:
                    return 0;
            }
        }

        public int GetEnchantmentsAdditiveModifier(AttributeID type) {
            return GetActiveEnchantments(type).Where(e => (e.Flags & EnchantmentFlags.Additive) != 0).Sum(e => (int)e.StatValue);
        }

        public int GetEnchantmentsAdditiveModifier(SkillID type) {
            return GetActiveEnchantments(type).Where(e => (e.Flags & EnchantmentFlags.Additive) != 0).Sum(e => (int)e.StatValue);
        }

        public int GetEnchantmentsAdditiveModifier(VitalID type) {
            return GetActiveEnchantments(type).Where(e => (e.Flags & EnchantmentFlags.Additive) != 0).Sum(e => (int)e.StatValue);
        }

        public float GetEnchantmentsMultiplierModifier(AttributeID type) {
            var multiplier = 1.0f;
            foreach (var enchantment in GetActiveEnchantments(type).Where(e => (e.Flags & EnchantmentFlags.Multiplicative) != 0))
                multiplier *= enchantment.StatValue;

            return multiplier;
        }

        public float GetEnchantmentsMultiplierModifier(SkillID type) {
            var multiplier = 1.0f;
            foreach (var enchantment in GetActiveEnchantments(type).Where(e => (e.Flags & EnchantmentFlags.Multiplicative) != 0))
                multiplier *= enchantment.StatValue;

            return multiplier;
        }

        public float GetEnchantmentsMultiplierModifier(VitalID type) {
            var multiplier = 1.0f;
            foreach (var enchantment in GetActiveEnchantments(type).Where(e => (e.Flags & EnchantmentFlags.Multiplicative) != 0))
                multiplier *= enchantment.StatValue;

            return multiplier;
        }

        public void Dispose() {
            SpellBook?.Dispose();
            Fellowship?.Dispose();
            Trade?.Dispose();

            _manager.MessageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;

            _manager.MessageHandler.Qualities_PrivateRemoveBoolEvent_S2C -= MessageHandler_Qualities_PrivateRemoveBoolEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateBool_S2C -= MessageHandler_Qualities_PrivateUpdateBool_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveIntEvent_S2C -= MessageHandler_Qualities_PrivateRemoveIntEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateInt_S2C -= MessageHandler_Qualities_PrivateUpdateInt_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveInt64Event_S2C -= MessageHandler_Qualities_PrivateRemoveInt64Event_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateInt64_S2C -= MessageHandler_Qualities_PrivateUpdateInt64_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveFloatEvent_S2C -= MessageHandler_Qualities_PrivateRemoveFloatEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateFloat_S2C -= MessageHandler_Qualities_PrivateUpdateFloat_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveStringEvent_S2C -= MessageHandler_Qualities_PrivateRemoveStringEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateString_S2C -= MessageHandler_Qualities_PrivateUpdateString_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveInstanceIDEvent_S2C -= MessageHandler_Qualities_PrivateRemoveInstanceIDEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateInstanceID_S2C -= MessageHandler_Qualities_PrivateUpdateInstanceID_S2C;
            _manager.MessageHandler.Qualities_PrivateRemoveDataIDEvent_S2C -= MessageHandler_Qualities_PrivateRemoveDataIDEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateDataID_S2C -= MessageHandler_Qualities_PrivateUpdateDataID_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttribute2ndLevel_S2C -= MessageHandler_Qualities_PrivateUpdateAttribute2ndLevel_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttribute2nd_S2C -= MessageHandler_Qualities_PrivateUpdateAttribute2nd_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttributeLevel_S2C -= MessageHandler_Qualities_PrivateUpdateAttributeLevel_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateAttribute_S2C -= MessageHandler_Qualities_PrivateUpdateAttribute_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateSkillAC_S2C -= MessageHandler_Qualities_PrivateUpdateSkillAC_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateSkillLevel_S2C -= MessageHandler_Qualities_PrivateUpdateSkillLevel_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdateSkill_S2C -= MessageHandler_Qualities_PrivateUpdateSkill_S2C;
            _manager.MessageHandler.Qualities_PrivateRemovePositionEvent_S2C -= MessageHandler_Qualities_PrivateRemovePositionEvent_S2C;
            _manager.MessageHandler.Qualities_PrivateUpdatePosition_S2C -= MessageHandler_Qualities_PrivateUpdatePosition_S2C;

            _manager.MessageHandler.Magic_DispelEnchantment_S2C -= MessageHandler_Magic_DispelEnchantment_S2C;
            _manager.MessageHandler.Magic_DispelMultipleEnchantments_S2C -= MessageHandler_Magic_DispelMultipleEnchantments_S2C;
            _manager.MessageHandler.Magic_PurgeBadEnchantments_S2C += MessageHandler_Magic_PurgeBadEnchantments_S2C;
            _manager.MessageHandler.Magic_PurgeEnchantments_S2C -= MessageHandler_Magic_PurgeEnchantments_S2C;
            _manager.MessageHandler.Magic_RemoveEnchantment_S2C -= MessageHandler_Magic_RemoveEnchantment_S2C;
            _manager.MessageHandler.Magic_RemoveMultipleEnchantments_S2C -= MessageHandler_Magic_RemoveMultipleEnchantments_S2C;
            _manager.MessageHandler.Magic_UpdateEnchantment_S2C -= MessageHandler_Magic_UpdateEnchantment_S2C;
            _manager.MessageHandler.Magic_UpdateMultipleEnchantments_S2C -= MessageHandler_Magic_UpdateMultipleEnchantments_S2C;
        }
    }
}
