using System;
using System.Collections.Generic;
using UBScript;
using UBScript.Enums;
using UBScript.EventArgs;
using UBScript.Interfaces;
using UBCommon.HandlerEventArgs;
using UBCommon.Enums;
using UBScript.Lib;

namespace UBLoader.Lib.ScriptInterface {
    public class ACCharacterInterface {
        private GameState _gameState;
        private string _lastDeathMessage;
        private uint _lastDeathKiller;

        private Weenie _weenie => _gameState.WorldState.GetWeenie(Id);

        public uint Id { get; private set; }

        public string Name => _weenie.Value(StringPropertyID.Name);

        public long TotalXP => _weenie.Value(Int64PropertyID.TotalExperience);

        public long UnassignedXP => _weenie.Value(Int64PropertyID.AvailableExperience);

        public int Vitae => throw new NotImplementedException();

        public int Followers => _weenie.Value(IntPropertyID.AllegianceFollowers);

        public int MonarchFollowers => _weenie.Value(IntPropertyID.AllegianceFollowers);

        public int SkillPoints => _weenie.Value(IntPropertyID.AvailableSkillCredits);

        public long XPToNextLevel => throw new NotImplementedException();

        public IEnumerable<int> KnownSpells => throw new NotImplementedException();

        public int Rank => _weenie.Value(IntPropertyID.AllegianceRank);

        public string Race => _weenie.Value(StringPropertyID.HeritageGroup);

        public int Age => _weenie.Value(IntPropertyID.Age);

        public DateTime Birth => throw new NotImplementedException();

        public int BurdenUnits => throw new NotImplementedException();

        public float BurdenPercent => throw new NotImplementedException();

        public CharacterOptions1 CharacterOptions1 {
            get => _gameState.CharacterState.CharacterOptions1;
            set {
                throw new NotImplementedException();
            }
        }

        public CharacterOptions2 CharacterOptions2 => throw new NotImplementedException();

        public string ClassTemplate => throw new NotImplementedException();

        public int Deaths => _weenie.Value(IntPropertyID.NumDeaths);

        public string Gender => _weenie.Value(StringPropertyID.Sex);

        public int Level => _weenie.Value(IntPropertyID.Level);

        public event EventHandler<ExperienceChangedEventArgs> OnExperienceChanged;
        public event EventHandler<VitalsChangedEventArgs> OnVitalsChanged;
        public event EventHandler<EnchantmentsChangedEventArgs> OnEnchantmentsChanged;
        public event EventHandler<FellowshipChangedEventArgs> OnFellowshipChanged;
        public event EventHandler<PortalModeChangedEventArgs> OnPortalModeChanged;
        public event EventHandler<DeathEventArgs> OnDeath;
        public event EventHandler<KnownSpellsChangedEventArgs> OnKnownSpellsChanged;
        public event EventHandler<SpellCastEventArgs> OnSpellCast;


        public ACCharacterInterface(uint gid, GameState gameState) {
            Id = gid;
            _gameState = gameState;

            //_gameState.MessageHandler.Combat_HandlePlayerDeathEvent_S2C += MessageHandler_Combat_HandlePlayerDeathEvent_S2C;
        }

        private void MessageHandler_Combat_HandlePlayerDeathEvent_S2C(object sender, Combat_HandlePlayerDeathEvent_S2C_EventArgs e) {
            if (e.Data.killed == Id) {
                _lastDeathMessage = e.Data.msg;
                _lastDeathKiller = e.Data.killer;
            }
        }

        public void Dispose() {
            //_gameState.MessageHandler.Combat_HandlePlayerDeathEvent_S2C -= MessageHandler_Combat_HandlePlayerDeathEvent_S2C;
        }
    }
}