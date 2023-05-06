using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UtilityBelt.Lib.Scripting.Actions;
using UtilityBelt.Scripting;
using UtilityBelt.Scripting.Actions;
using UtilityBelt.Scripting.Interop;

namespace UtilityBelt.Lib.Scripting.Interop {
    public class VTankActions {
        private ILogger _log;
        private readonly ScriptManager _manager;

        internal VTankActions() {
            _log = ScriptManager.Instance.Resolve<ILogger>();
            _manager = ScriptManager.Instance;
        }

        public void Dispose() {
        }

        //TODO refactor below because everyone wants promises
        #region CopiedFromClientActions

        internal bool EnqueueAction<T>(QueueAction action, Action<T> callback) {
            var isValid = action.IsValid();

            if (isValid) {
                EventHandler<EventArgs> onFinished = null;

                onFinished = (s, e) => {
                    callback?.Invoke((T)Convert.ChangeType(action, typeof(T)));
                    action.OnFinished -= onFinished;
                };

                action.OnFinished += onFinished;

                _manager.GameState.ActionQueue.Add(action);
            }
            else {
                callback?.Invoke((T)Convert.ChangeType(action, typeof(T)));
            }

            return isValid;
        }

        internal void TiePromiseToActionAndEnqueue<T>(Promise<T> promise, QueueAction action, Action<T> callback) where T : QueueAction {
            EnqueueAction(action, (T res) => {
                try {
                    if (res.Success)
                        promise.Resolve(res);
                    else
                        promise.Reject(res);

                    if (callback != null)
                        callback(res);
                }
                catch (Exception ex) { _log.LogError(ex, "Unable to tie promise to action and enqueue."); }
            });
        }

        internal string MakePromiseDescription<T>(Promise<T> promise, object[] args) {
            var name = new StringBuilder();
            name.Append(typeof(T).Name);

            if (args != null) {
                foreach (var arg in args) {
                    if (arg == null) {
                        name.Append(":null");
                    }
                    else if (arg.GetType() == typeof(uint)) {
                        name.Append($":0x{arg:X8}");
                    }
                    else {
                        name.Append($":{arg}");
                    }
                }
            }

            return name.ToString();
        }

        public T MakeAndEnqueuePromise<T>(T action, Action<T> callback, object[] args = null) where T : QueueAction {
            var promise = new Promise<T>(_log, _manager);
            promise.Name = MakePromiseDescription(promise, args);
            TiePromiseToActionAndEnqueue(promise, action, callback);

            return action;
        }

        #endregion

        /// <summary>
        /// Navigate to a specific point with VTank
        /// </summary>
        /// <param name="options">Action options</param>
        /// <param name="callback">Called when the action completes</param>
        /// <returns>A promise</returns>
        public VTNavigateToPoint RunAllOrdered(ActionOptions options, Action<VTNavigateToPoint> callback) {
            return MakeAndEnqueuePromise(new VTNavigateToPoint(options), callback);
        }
    }
}
