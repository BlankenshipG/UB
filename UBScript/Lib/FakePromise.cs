using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using UBScript.EventArgs;
using UBScript.Interfaces;

namespace UBScript.Lib {
    public class FakePromise<T> : FakePromise {

        public FakePromise(ILogger logger, ScriptManager manager) : base(logger, manager) {

        }
    }

    public  class FakePromise {
        // /ub lexec game.actions.castSpell(6).next(function(res) print("next:",res) end).catch(function(res) print("catch:",res) end).finally(function(res) print("finally:",res) end)
        public struct ResolveRejectHandler {
            public Func<object, object> Func;
            public FakePromise Promise;

            public ResolveRejectHandler(Func<object, object> func, FakePromise promise) {
                Func = func;
                Promise = promise;
            }
        }
        private static ScriptManager _manager;

        public FakePromise Parent { get; }

        private static ILogger _log;
        private object resolvedValue;
        private object rejectedValue;

        public string Name { get; set; } = "UnknownPromise";

        public Action CleanupAction { get; set; }
        public Action HandleTimeout { get; set; }

        public List<ResolveRejectHandler> ResolveHandlers = new List<ResolveRejectHandler>();
        public List<ResolveRejectHandler> RejectHandlers = new List<ResolveRejectHandler>();
        public List<ResolveRejectHandler> FinallyHandlers = new List<ResolveRejectHandler>();

        public DateTime StartedAt { get; set; }

        // todo: whats a good default timeout?
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(5);

        public bool WasRejected { get; private set; } = false;
        public bool WasResolved { get; private set; } = false;

        public List<FakePromise> children = new List<FakePromise>();

        private static uint _i = 0;

        public FakePromise(ILogger logger, ScriptManager manager, FakePromise parent=null) {
            _log = logger;
            _manager = manager;
            Parent = parent;
            StartedAt = DateTime.UtcNow;
            //Catch((res) => { _log.Log($"Catch: {Name}"); return null; });
        }

        public FakePromise Next(Func<object, object> resolveAction) {
            //_log.Log($"Add Next to: {Name} //  {WasResolved} || {WasRejected}");
            if (WasResolved) {
                resolveAction?.Invoke(resolvedValue);
                return Resolved(resolvedValue);
            }

            var resolvePromise = new FakePromise(_log, _manager, this);
            resolvePromise.Name = $"{++_i}{Name}.Child";
            //resolvePromise.Catch((res) => { _log.Log($"Catch: {resolvePromise.Name}"); return null; });

            children.Add(resolvePromise);

            ResolveHandlers.Add(new ResolveRejectHandler(resolveAction, resolvePromise));

            if (WasRejected) {
                resolvePromise.Reject(rejectedValue);
            }

            return resolvePromise;
        }

        public FakePromise Catch(Func<object, object> rejectAction) {
            //_log.Log($"Add Catch to: {Name}");
            if (WasRejected) {
                rejectAction?.Invoke(rejectedValue);
                return this;
            }

            //var rejectPromise = new FakePromise(_log, _manager, this);
            //rejectPromise.Catch((res) => Reject(res));

            //children.Add(rejectPromise);

            RejectHandlers.Add(new ResolveRejectHandler(rejectAction, null));

            return this;
        }

        public FakePromise Finally(Func<object, object> finallyAction) {
            if (WasRejected) {
                finallyAction?.Invoke(rejectedValue);
                return this;
            }
            if (WasResolved) {
                finallyAction?.Invoke(resolvedValue);
                return this;
            }

            FinallyHandlers.Add(new ResolveRejectHandler(finallyAction, null));

            return this;
        }

        public object DoFinally(object arg) {
            try {
                if (WasResolved || WasRejected) {
                    return arg;
                }

                foreach (var handler in FinallyHandlers) {
                    try {
                        handler.Func?.Invoke(arg);
                    }
                    catch (Exception ex) { _log.Log(ex); }
                }
            }
            catch (Exception ex) { _log.Log(ex); }
            return arg;
        }

        public object Resolve(object arg) {
            try {
                //_log.Log($"Resolve: {Name} // {WasResolved} || {WasRejected}");
                if (WasResolved || WasRejected) {
                    _log.Log($"Tried to resolve promise twice!");
                    return arg;
                }

                resolvedValue = arg;

                foreach (var handler in ResolveHandlers) {
                    object innerRet = null;
                    try {
                        innerRet = handler.Func?.Invoke(arg);
                    }
                    catch (Exception ex) {
                        Reject(new ActionResult(-1, false) {
                            ErrorString = ex.ToString(),
                            ActionType = "Exception"
                        });
                        _log.Log(ex);
                    }

                    if (innerRet != null && innerRet is DynValue dyn && dyn.ToObject() is FakePromise innerPromise) {
                        var resolvePromise = handler.Promise;
                        innerPromise.Next((res) => {
                            return resolvePromise.Resolve(res);
                        }).Catch((res) => {
                            return resolvePromise.Reject(res);
                        });
                    }
                }

                foreach (var child in children) {
                    try {
                        child?.Resolve(arg);
                    }
                    catch (Exception ex) { _log.Log(ex); }
                }

                DoFinally(arg);

                CleanupAction?.Invoke();
                WasResolved = true;
            }
            catch (Exception ex) { _log.Log(ex); }

            return arg;
        }

        public object Reject(object arg) {
            //_log.Log($"Reject: {Name} ({arg})");
            try {
                if (WasResolved || WasRejected)
                    return arg;

                rejectedValue = arg;

                foreach (var handler in RejectHandlers) {
                    try {
                        handler.Func?.Invoke(arg);
                        handler.Promise?.Reject(arg);
                    }
                    catch (Exception ex) { _log.Log(ex); }
                }

                foreach (var child in children) {
                    try {
                        child?.Reject(arg);
                    }
                    catch (Exception ex) { _log.Log(ex); }
                }

                DoFinally(arg);

                CleanupAction?.Invoke();
                WasRejected = true;
            }
            catch (Exception ex) { _log.Log(ex); }
            return arg;
        }

        public static FakePromise Resolved(object value) {
            var fake = new FakePromise(_log, _manager);

            fake.Resolve(value);

            return fake;
        }

        public static FakePromise Rejected(object value) {
            var fake = new FakePromise(_log, _manager);

            fake.Reject(value);

            return fake;
        }
    }
}
