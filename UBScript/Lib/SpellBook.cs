using ACE.DatLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.HandlerEventArgs;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class SpellBook : IDisposable {
        private ILogger _log;
        private PortalDatDatabase _portalDat;
        private List<uint> _knownSpells = new List<uint>();
        private Dictionary<uint, Spell> _spellCache = new Dictionary<uint, Spell>();

        private readonly WeakReference _gameStateRef;
        private readonly WeakReference _managerRef;
        private GameState _gameState => (GameState)_gameStateRef.Target;
        private ScriptManager _manager => (ScriptManager)_managerRef.Target;

        /// <summary>
        /// A list of known spell ids
        /// </summary>
        public virtual IEnumerable<uint> KnownSpellsIds => _knownSpells;

        public SpellBook(ScriptManager scriptManager, ILogger logger, PortalDatDatabase portalDat, GameState gameState) {
            _managerRef = new WeakReference(scriptManager);
            _log = logger;
            _portalDat = portalDat;
            _gameStateRef = new WeakReference(gameState);

            _manager.MessageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
            _manager.MessageHandler.Magic_RemoveSpell_S2C += MessageHandler_Magic_RemoveSpell_S2C;
            _manager.MessageHandler.Magic_UpdateSpell_S2C += MessageHandler_Magic_UpdateSpell_S2C;
        }

        public virtual Spell this[uint spellId] {
            get {
                if (_spellCache.TryGetValue(spellId, out Spell spell)) {
                    return spell;
                }
                
                var newSpell = Spell.FromSpellBase(_portalDat.SpellTable.Spells[spellId]);
                _spellCache.Add(spellId, newSpell);

                return newSpell;
            }
        }

        #region public api
        public virtual bool TryGetSpell(uint spellId, out Spell spell) {
            spell = this[spellId];

            return spell != null;
        }

        public virtual bool IsKnown(uint spellId) {
            return _knownSpells.Contains(spellId);
        }

        public virtual bool IsValid(uint spellId) {
            return this[spellId] != null;
        }

        public virtual bool HasSkill(uint spellId) {
            if (TryGetSpell(spellId, out Spell spell)) {
                _gameState.CharacterState.GetMagicSkill(spell.School);

                return true;
            }

            return false;
        }

        public virtual bool HasComponents(uint spellId) {
            throw new NotImplementedException();
        }

        public virtual bool CanCast(uint spellId) {
            return IsKnown(spellId) && HasSkill(spellId) && HasComponents(spellId);
        }
        #endregion // public api

        private void AddSpell(uint spellId) {
            if (!_knownSpells.Contains(spellId)) {
                _knownSpells.Add(spellId);
            }
        }

        private void RemoveSpell(uint spellId) {
            _knownSpells.Remove(spellId);
        }

        #region message handlers
        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            if ((e.Data.qualities.flags & 0x00000100) != 0) {
                foreach (var kv in e.Data.qualities.spellBook.spellBook.table) {
                    var spellId = kv.Key.id;
                    AddSpell(spellId);
                }
            }
        }

        private void MessageHandler_Magic_UpdateSpell_S2C(object sender, Magic_UpdateSpell_S2C_EventArgs e) {
            AddSpell(e.Data.spell.id);
        }

        private void MessageHandler_Magic_RemoveSpell_S2C(object sender, Magic_RemoveSpell_S2C_EventArgs e) {
            RemoveSpell(e.Data.spellID.id);
        }
        #endregion // message handlers

        public void Dispose() {
            _manager.MessageHandler.Magic_RemoveSpell_S2C -= MessageHandler_Magic_RemoveSpell_S2C;
            _manager.MessageHandler.Magic_UpdateSpell_S2C -= MessageHandler_Magic_UpdateSpell_S2C;
            _manager.MessageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
        }
    }
}
