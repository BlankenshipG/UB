using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class Callback {
        private readonly ILogger _log;

        public Action CleanupAction { get; set; }
        public Action HandleTimeout { get; set; }

        public Action<object> CallbackFunc { get; set; }
        
        public DateTime StartedAt { get; set; }

        // todo: whats a good default timeout?
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(5);

        public bool WasCalled { get; private set; } = false;

        public Callback(ILogger logger, ScriptManager manager) {
            _log = logger;
            StartedAt = DateTime.UtcNow;
        }

        public void Invoke(object arg) {
            if (WasCalled)
                return;

            var argObj = new object[] { arg };

            foreach (var del in CallbackFunc.GetInvocationList()) {
                try {
                    del?.DynamicInvoke(argObj);
                }
                catch (Exception ex) { _log.Log(ex); }
            }

            CleanupAction?.Invoke();
            WasCalled = true;
        }
    }
}
