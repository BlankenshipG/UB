using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript {
    public class ScriptContext {
        public IGameInterface GameInterface { get; set; }

        public Dictionary<string, DynValue> Globals { get; } = new Dictionary<string, DynValue>();
    }
}
