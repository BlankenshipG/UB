using ACE.DatLoader;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBCommon.HandlerEventArgs;
using UBScript.Lib;

namespace UBScript.Interfaces {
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
                
                var newSpell = Spell.FromSpellBase(spellId, _portalDat.SpellTable.Spells[spellId], _manager);
                _spellCache.Add(spellId, newSpell);

                return newSpell;
            }
        }

        #region public api
        /// <summary>
        /// Try and get a spell by id
        /// </summary>
        /// <param name="spellId">The spell id to get</param>
        /// <param name="spell">The spell, if found</param>
        /// <returns>true if found, false otherwise</returns>
        public virtual bool TryGetSpell(uint spellId, out Spell spell) {
            spell = this[spellId];

            return spell != null;
        }

        /// <summary>
        /// Check if the specified spell id is known by your character
        /// </summary>
        /// <param name="spellId">The spell id to check</param>
        /// <returns>true if your character knows this spell, false otherwise</returns>
        public virtual bool IsKnown(uint spellId) {
            return _knownSpells.Contains(spellId);
        }

        /// <summary>
        /// Check if a spell id is valid
        /// </summary>
        /// <param name="spellId">The spell id to check</param>
        /// <returns>true if this is a valid spell, false otherwise</returns>
        public virtual bool IsValid(uint spellId) {
            return this[spellId] != null;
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
