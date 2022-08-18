using System;
using System.Collections.Generic;
using System.Linq;
using UBScript.Lib;

namespace UBScript.Interfaces {
    public class WorldInterface : IDisposable {
        private GameState _gameState;
        private ILogger _log;
        private ScriptManager _manager;

        /// <summary>
        /// Information / events related to the logged in character.
        /// </summary>
        public virtual CharacterInterface Character { get; }

        /// <summary>
        /// A list of all weenies that the client knows about.
        /// </summary>
        public virtual IEnumerable<Weenie> Weenies => _gameState.WorldState.Weenies.Values.Select(w => (Weenie)w).ToList();

        /// <summary>
        /// Index access for weenies. Access with WorldInterface[weenieId].
        /// </summary>
        /// <param name="weenieId">The weenie id to look up</param>
        /// <returns>Returns the weenie with the specified weenieId, or null if it doesn't exist in the client.</returns>
        public Weenie this[uint weenieId] => GetWeenie(weenieId);

        public WorldInterface(ScriptManager scriptManager, GameState gameState, ILogger logger) {
            _log = logger;
            _manager = scriptManager;
            _gameState = gameState;
            Character = _manager.Resolve<CharacterInterface>(new Dictionary<object, object> {
                { "characterId", _gameState.CharacterId }
            });
        }

        public virtual Weenie GetWeenie(uint id) {
            if (_gameState.WorldState.Weenies.TryGetValue(id, out Weenie weenie)) {
                return weenie;
            }

            return null;
        }

        public virtual bool WeenieExists(uint id) {
            return _gameState.WorldState.Weenies.ContainsKey(id);
        }

        public void Dispose() {
            
        }
    }
}