using Decal.Adapter;
using Decal.Adapter.Wrappers;
using Decal.Filters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UBLoader.Lib.Settings;
using UtilityBelt.Lib;

namespace UtilityBelt.Tools {
    [Name("CharacterTracker")]
    public class CharacterTracker : ToolBase {
        bool isRunning = false;
        public class SkillInfo {
            private static FileService fs = CoreManager.Current.Filter<FileService>();

            public CharFilterSkillType SkillType { get; set; }
            public TrainingType Training { get; set; }
            public short Raised { get; set; }
            public int Bonus { get; set; }

            public int Base {
                get {
                    var attrBase = 0;
                    if (DatSkill.IsAttribute1Valid)
                        attrBase += CoreManager.Current.CharacterFilter.Attributes[(CharFilterAttributeType)DatSkill.Attribute1Id].Base;
                    if (DatSkill.IsAttribute2Valid)
                        attrBase += CoreManager.Current.CharacterFilter.Attributes[(CharFilterAttributeType)DatSkill.Attribute2Id].Base;

                    return Bonus + Raised + (attrBase / DatSkill.AttributeDivisor);
                }
            }

            // TODO: this needs work, off by one on some weapon mastery skills on classic?
            public int Buffed {
                get {
                    var attrBase = 0;
                    if (DatSkill.IsAttribute1Valid)
                        attrBase += CoreManager.Current.CharacterFilter.Attributes[(CharFilterAttributeType)DatSkill.Attribute1Id].Buffed;
                    if (DatSkill.IsAttribute2Valid)
                        attrBase += CoreManager.Current.CharacterFilter.Attributes[(CharFilterAttributeType)DatSkill.Attribute2Id].Buffed;

                    // todo: monitor enchantment changes and recaluate cache?
                    var buffed = 0;
                    foreach (var enchantment in CoreManager.Current.CharacterFilter.Enchantments) {
                        if (enchantment.Affected == (int)SkillType) {
                            buffed = (int)enchantment.Adjustment;
                        }
                    }

                    return Bonus + Raised + (attrBase / DatSkill.AttributeDivisor) + buffed;
                }
            }

            private Skill DatSkill {
                get {
                    // this is a bit dirty, but we map old skills to new skills, to use the formulas
                    switch (SkillType) {
                        case CharFilterSkillType.Axe:
                        case CharFilterSkillType.Spear:
                        case CharFilterSkillType.Staff:
                        case CharFilterSkillType.Mace:
                        case CharFilterSkillType.Sword:
                        case CharFilterSkillType.Unarmed:
                            return fs.SkillTable.GetById((int)CharFilterSkillType.HeavyWeapons);
                        case CharFilterSkillType.Bow:
                        case CharFilterSkillType.Crossbow:
                        case CharFilterSkillType.ThrownWeapons:
                            return fs.SkillTable.GetById((int)CharFilterSkillType.MissileWeapons);
                        case CharFilterSkillType.Dagger:
                            return fs.SkillTable.GetById((int)CharFilterSkillType.FinesseWeapons);
                        default:
                            return fs.SkillTable.GetById((int)SkillType);
                    }
                }
            }

            public SkillInfo(CharFilterSkillType skillType) {
                SkillType = skillType;
            }
        }
        public Dictionary<int, SkillInfo> Skills { get; private set; } = new Dictionary<int, SkillInfo>();

        #region Config
        [Summary("Enabled")]
        public Setting<bool> Enabled = new Setting<bool>(true);
        #endregion // Config

        public CharacterTracker(UtilityBeltPlugin ub, string name) : base(ub, name) {

        }

        public override void Init() {
            base.Init();
            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;

            if (UBHelper.Core.GameState != UBHelper.GameState.In_Game)
                UBHelper.Core.GameStateChanged += Core_GameStateChanged;
            else
                TryEnable();
        }

        private void TryEnable() {
            if (Enabled && !isRunning) {
                isRunning = true;
                UB.Core.CharacterFilter.ChangeExperience += CharacterFilter_ChangeExperience;
                UB.Core.CharacterFilter.ChangePlayer += CharacterFilter_ChangePlayer;
                UpdateStats();
            }
            else if (!Enabled && isRunning) {
                UB.Core.CharacterFilter.ChangeExperience -= CharacterFilter_ChangeExperience;
                UB.Core.CharacterFilter.ChangePlayer -= CharacterFilter_ChangePlayer;
                isRunning = false;
            }
        }

        private void Core_GameStateChanged(UBHelper.GameState previous, UBHelper.GameState new_state) {
            if (new_state == UBHelper.GameState.In_Game) {
                UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
                TryEnable();
            }
        }

        private void UpdateStats() {
            UB.Database.Character.Name = UBHelper.Core.CharacterSet[UBHelper.Core.LoginCharacterID];
            UB.Database.Character.Level = UB.Core.CharacterFilter.Level;
            UB.Database.Character.WorldName = UBHelper.Core.WorldName;

            foreach (CharFilterVitalType type in Enum.GetValues(typeof(CharFilterVitalType))) {
                UB.Database.Character.Vitals[type] = UB.Core.CharacterFilter.Vitals[type].Base;
            }
            foreach (CharFilterAttributeType type in Enum.GetValues(typeof(CharFilterAttributeType))) {
                UB.Database.Character.Attributes[type] = UB.Core.CharacterFilter.Attributes[type].Base;
            }
            foreach (CharFilterSkillType type in Enum.GetValues(typeof(CharFilterSkillType))) {
                switch (type) {
                    // TODO: classic skills
                    case CharFilterSkillType.Axe:
                    case CharFilterSkillType.Bow:
                    case CharFilterSkillType.Dagger:
                    case CharFilterSkillType.Crossbow:
                    case CharFilterSkillType.Gearcraft:
                    case CharFilterSkillType.Mace:
                    case CharFilterSkillType.Spear:
                    case CharFilterSkillType.Staff:
                    case CharFilterSkillType.Sword:
                    case CharFilterSkillType.ThrownWeapons:
                    case CharFilterSkillType.Unarmed:
                        if (Skills.ContainsKey((int)type)) {
                            UB.Database.Character.Skills[type].Base = Skills[(int)type].Base;
                            UB.Database.Character.Skills[type].Training = Skills[(int)type].Training;
                        }
                        break;
                    default:
                        UB.Database.Character.Skills[type].Base = UB.Core.CharacterFilter.Skills[type].Base;
                        UB.Database.Character.Skills[type].Training = UB.Core.CharacterFilter.Skills[type].Training;
                        break;
                }
            }
            UB.Database.Character.KnownSpells = UB.Core.CharacterFilter.SpellBook.ToList();
            UB.Database.Character.LastLogin = DateTime.UtcNow;
            UB.Database.UpdateCharacter();
        }

        private void EchoFilter_ServerDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            switch (e.Message.Type) {
                case 0xf7b0: // sequenced
                    switch (e.Message.Value<int>("event")) {
                        case 0x02C1: // Magic_UpdateSpell
                            if (Enabled) {
                                UB.Database.Character.KnownSpells.Add(e.Message.Value<int>("spell"));
                                UB.Database.UpdateCharacter();
                            }
                            break;
                        case 0x01A8: // Magic_RemoveSpell
                            if (Enabled) {
                                UB.Database.Character.KnownSpells.Remove(e.Message.Value<int>("spell"));
                                UB.Database.UpdateCharacter();
                            }
                            break;
                        case 0x0013: // Login_PlayerDescription
                            // grabbing skills from here allows for classic server compatibility
                            var vectors = e.Message.Struct("vectors");
                            var flags = vectors.Value<int>("flags");
                            if ((flags & 0x00000002) != 0) {
                                var skillCount = vectors.Value<short>("skillCount");
                                var skills = vectors.Struct("skills");
                                for (var i = 0; i < skillCount; i++) {
                                    var key = skills.Struct(i).Value<short>("key");
                                    var skill = skills.Struct(i).Struct("value");
                                    if (Skills.ContainsKey(key)) {
                                        Skills[key].Raised = skill.Value<short>("raised");
                                        Skills[key].Bonus = skill.Value<int>("bonus");
                                        Skills[key].Training = (TrainingType)skill.Value<int>("state");
                                    }
                                    else
                                        Skills.Add(key, new SkillInfo((CharFilterSkillType)key) {
                                            Raised = skill.Value<short>("raised"),
                                            Bonus = skill.Value<int>("bonus"),
                                            Training = (TrainingType)skill.Value<int>("state")
                                        });
                                }
                                UpdateVTankSkills();
                            }
                            break;

                    }
                    break;
                case 0x02DD: // Qualities_PrivateUpdateSkill
                    var skey = e.Message.Value<int>("key");
                    var sskill = e.Message.Struct("value");
                    Logger.WriteToChat($"Update Skill: {sskill.Value<short>("raised")},{sskill.Value<int>("bonus")}");
                    if (Skills.ContainsKey(skey)) {
                        Skills[skey].Raised = sskill.Value<short>("raised");
                        Skills[skey].Bonus = sskill.Value<int>("bonus");
                        Skills[skey].Training = (TrainingType)sskill.Value<int>("state");
                    }
                    else
                        Skills.Add(skey, new SkillInfo((CharFilterSkillType)skey) {
                            Raised = sskill.Value<short>("raised"),
                            Bonus = sskill.Value<int>("bonus"),
                            Training = (TrainingType)sskill.Value<int>("state")
                        });
                    UpdateVTankSkills();
                    break;
            }
        }

        private void UpdateVTankSkills() {
            var vtankSkills = new Dictionary<int, int>();
            foreach (var kv in Skills)
                vtankSkills.Add(kv.Key, (int)kv.Value.Training);
            UBHelper.vTank.UpdateVTankClassicSkills(vtankSkills);
        }

        private void CharacterFilter_ChangePlayer(object sender, ChangePlayerEventArgs e) {
            try {
                var character = UB.Database.Character;
                var needsUpdate = false;
                switch (e.Type) {
                    case PlayerModifyEventType.Skill:
                        var s = (CharFilterSkillType)e.Stat;
                        if (character.Skills[s].Base != UB.Core.CharacterFilter.Skills[s].Base || character.Skills[s].Training != UB.Core.CharacterFilter.Skills[s].Training) {
                            character.Skills[s].Base = UB.Core.CharacterFilter.Skills[s].Base;
                            character.Skills[s].Training = UB.Core.CharacterFilter.Skills[s].Training;
                            needsUpdate = true;
                        }
                        break;
                    case PlayerModifyEventType.Attribute:
                        var a = (CharFilterAttributeType)e.Stat;
                        if (character.Attributes[a] != UB.Core.CharacterFilter.Attributes[a].Base) {
                            character.Attributes[a] = UB.Core.CharacterFilter.Attributes[a].Base;
                            needsUpdate = true;
                        }
                        break;
                    case PlayerModifyEventType.Vital:
                        var v = (CharFilterVitalType)e.Stat;
                        if (character.Vitals[v] != UB.Core.CharacterFilter.Vitals[v].Base) {
                            character.Vitals[v] = UB.Core.CharacterFilter.Vitals[v].Base;
                            needsUpdate = true;
                        }
                        break;
                }
                if (needsUpdate)
                    UB.Database.UpdateCharacter();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void CharacterFilter_ChangeExperience(object sender, ChangeExperienceEventArgs e) {
            try {
                if (UB.Database.Character.Level != UB.Core.CharacterFilter.Level) {
                    UB.Database.Character.Level = UB.Core.CharacterFilter.Level;
                    UB.Database.UpdateCharacter();
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        protected override void Dispose(bool disposing) {
            base.Dispose(disposing);
            UBHelper.Core.GameStateChanged -= Core_GameStateChanged;
            if (isRunning) {
                UB.Core.CharacterFilter.ChangeExperience -= CharacterFilter_ChangeExperience;
                UB.Core.CharacterFilter.ChangePlayer -= CharacterFilter_ChangePlayer;
                UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
            }
        }
    }
}
