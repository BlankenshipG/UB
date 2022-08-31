using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon;
using UBScript.Interfaces;

namespace UBScript {
    public class ScriptContext : IDisposable {
        private readonly ScriptManager _manager;

        public GameState GameState { get; private set; }
        public MessageHandler MessageHandler { get; private set; }
        public Dictionary<string, DynValue> Globals { get; } = new Dictionary<string, DynValue>();

        private static bool _hasCache = false;
        private static Dictionary<string, DynValue> _cachedGlobals = new Dictionary<string, DynValue>();

        public ScriptContext(ScriptManager manager) {
            _manager = manager;

            MessageHandler = manager.Resolve<MessageHandler>();
            GameState = manager.Resolve<GameState>(new Dictionary<object, object> {
                { typeof(MessageHandler), MessageHandler },
                { typeof(ScriptContext), this }
            });

            manager.OnIncomingData += Manager_OnIncomingData;
            manager.OnOutgoingData += Manager_OnOutgoingData;

            PopulateDefaultGlobals();
        }

        private void PopulateDefaultGlobals() {
            // these globals will be available to all scripts
            Globals.Add("game", UserData.Create(GameState));

            if (!_hasCache) {
                PopulateGlobalsCache();
            }

            foreach (var kv in _cachedGlobals) {
                Globals.Add(kv.Key, kv.Value);
            }
        }

        private void PopulateGlobalsCache() {
            // create statics
            var assembly = GetType().Assembly;
            foreach (var type in assembly.GetTypes()) {
                if (type.FullName.StartsWith("UBScript.Enums.")) {
                    _cachedGlobals.Add(type.Name, UserData.CreateStatic(type));
                }
            }

            var commonAssembly = typeof(MessageHandler).Assembly;
            foreach (var type in commonAssembly.GetTypes()) {
                if (type.FullName.StartsWith("UBCommon.Enums.")) {
                    _cachedGlobals.Add(type.Name, UserData.CreateStatic(type));
                }
                else if (type.FullName.StartsWith("UBCommon.HandlerEventArgs.")) {
                    _cachedGlobals.Add(type.Name, UserData.CreateStatic(type));
                }
            }

            _hasCache = true;
        }

        private void Manager_OnOutgoingData(object sender, EventArgs.MessageBytesEventArgs e) {
            MessageHandler.HandleOutgoingMessageData(e.Data);
        }

        private void Manager_OnIncomingData(object sender, EventArgs.MessageBytesEventArgs e) {
            MessageHandler.HandleIncomingMessageData(e.Data);
        }

        public void Dispose() {
            _manager.OnIncomingData -= Manager_OnIncomingData;
            _manager.OnOutgoingData -= Manager_OnOutgoingData;

            GameState.Dispose();
            GameState = null;
            MessageHandler = null;
        }
    }
}
