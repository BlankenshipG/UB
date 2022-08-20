using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.Lib {

    public class FakePromise<T> : FakePromise {

        public FakePromise(ILogger logger, ScriptManager manager) : base(logger, manager) {

        }
    }

    public  class FakePromise {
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

        public Action CleanupAction { get; set; }
        public Action HandleTimeout { get; set; }

        public List<ResolveRejectHandler> ResolveHandlers = new List<ResolveRejectHandler>();
        public List<ResolveRejectHandler> RejectHandlers = new List<ResolveRejectHandler>();

        public DateTime StartedAt { get; set; }

        // todo: whats a good default timeout?
        public TimeSpan Timeout { get; set; } = TimeSpan.FromSeconds(5);

        public bool WasRejected { get; private set; } = false;
        public bool WasResolved { get; private set; } = false;

        public FakePromise(ILogger logger, ScriptManager manager, FakePromise parent=null) {
            _log = logger;
            _manager = manager;
            Parent = parent;
            StartedAt = DateTime.UtcNow;
        }

        public FakePromise Next(Func<object, object> resolveAction) {
            if (WasResolved) {
                return Resolved(resolvedValue);
            }

            var resolvePromise = new FakePromise(_log, _manager, this);
            resolvePromise.Catch((res) => Reject(res));

            ResolveHandlers.Add(new ResolveRejectHandler(resolveAction, resolvePromise));

            return resolvePromise;
        }

        public FakePromise Catch(Func<object, object> rejectAction) {
            if (WasRejected) {
                return Rejected(rejectedValue);
            }

            var rejectPromise = new FakePromise(_log, _manager, this);
            rejectPromise.Catch((res) => Reject(res));

            RejectHandlers.Add(new ResolveRejectHandler(rejectAction, rejectPromise));

            return this;
        }

        public object Resolve(object arg) {
            if (WasResolved || WasRejected)
                return arg;

            resolvedValue = arg;

            var argObj = new object[] { arg };

            foreach (var handler in ResolveHandlers) {
                try {
                    var ret = handler.Func?.DynamicInvoke(argObj);
                    handler.Promise?.Resolve(ret);
                }
                catch (Exception ex) { _log.Log(ex); }
            }

            CleanupAction?.Invoke();
            WasResolved = true;

            return arg;
        }

        public object Reject(object arg) {
            if (WasResolved || WasRejected)
                return arg;

            rejectedValue = arg;

            var argObj = new object[] { arg };


            foreach (var handler in ResolveHandlers) {
                try {
                    if (Parent != null) {
                        Parent.Reject(arg);
                    }
                    var ret = handler.Func?.DynamicInvoke(argObj);
                    handler.Promise?.Reject(ret);
                }
                catch (Exception ex) { _log.Log(ex); }
            }

            CleanupAction?.Invoke();
            WasRejected = true;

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
