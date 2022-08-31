using MoonSharp.Interpreter.Interop;
using MoonSharp.Interpreter;
using System;
using UBScript.Interfaces;

namespace UBScript.ScriptEnvs.Lua {
    public class LuaEventFacade : IUserDataType {
        Func<object, ScriptExecutionContext, CallbackArguments, DynValue> m_AddCallback;
        Func<object, ScriptExecutionContext, CallbackArguments, DynValue> m_RemoveCallback;
        Func<object, ScriptExecutionContext, CallbackArguments, DynValue> m_OnceCallback;
        object m_Object;
        private readonly ILogger logger;

        public LuaEventFacade(LuaEventDescriptor parent, object obj, ILogger logger) {
            m_Object = obj;
            this.logger = logger;
            m_AddCallback = parent.AddCallback;
            m_RemoveCallback = parent.RemoveCallback;
            m_OnceCallback = parent.OnceCallback;
        }

        public LuaEventFacade(Func<object, ScriptExecutionContext, CallbackArguments, DynValue> addCallback, Func<object, ScriptExecutionContext, CallbackArguments, DynValue> removeCallback, Func<object, ScriptExecutionContext, CallbackArguments, DynValue> onceCallback, object obj) {
            m_Object = obj;
            m_AddCallback = addCallback;
            m_RemoveCallback = removeCallback;
            m_OnceCallback = onceCallback;
        }

        public DynValue Index(Script script, DynValue index, bool isDirectIndexing) {
            if (index.Type == DataType.String) {
                if (index.String == "add")
                    return DynValue.NewCallback((c, a) => m_AddCallback(m_Object, c, a));
                else if (index.String == "remove")
                    return DynValue.NewCallback((c, a) => m_RemoveCallback(m_Object, c, a));
                else if (index.String == "once")
                    return DynValue.NewCallback((c, a) => m_OnceCallback(m_Object, c, a));
            }

            throw new ScriptRuntimeException("Events only support add, remove, once methods");
        }

        public bool SetIndex(Script script, DynValue index, DynValue value, bool isDirectIndexing) {
            throw new ScriptRuntimeException("Events do not have settable fields");
        }

        public DynValue MetaIndex(Script script, string metaname) {
            return null;
        }
    }
}