using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBLoader.Lib.ScriptInterface {
    public class ACWorldInterface : IWorldInterface {
        private GameState _gameState => FilterCore.GameState;

        public IEnumerable<IWeenie> Weenies => _gameState.WorldState.Weenies.Values.Select(w => (IWeenie)w).ToList();

        public IWeenie GetWeenie(uint id) {
            if (_gameState.WorldState.Weenies.TryGetValue(id, out Weenie weenie)) {
                return weenie;
            }

            return null;
        }

        public bool WeenieExists(uint id) {
            return _gameState.WorldState.Weenies.ContainsKey(id);
        }
    }
}
