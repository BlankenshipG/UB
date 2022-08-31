using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Interfaces;

namespace UBScript.Interfaces {
    /// <summary>
    /// Information about the character's current fellowship
    /// </summary>
    public class Fellowship : IDisposable {
        private readonly ScriptManager _manager;
        private readonly ILogger _log;

        /// <summary>
        /// Maximum number of fellowship members allowed
        /// </summary>
        public static readonly int MAX_FELLOW_COUNT = 9;

        /// <summary>
        /// Maximum distance you can recruit a new fellow member from
        /// </summary>
        public static readonly int MAX_RECRUIT_DISTANCE = 9;

        /// <summary>
        /// Fired when a fellowship is joined by this character (including when you create it)
        /// </summary>
        public event EventHandler<System.EventArgs> OnFellowshipCreated;

        /// <summary>
        /// Fired when you are no long a part of the fellowship. The fellowship may still exist, you
        /// are just no longer a part of it at this point (quit, disbanded, or dismissed).
        /// </summary>
        public event EventHandler<System.EventArgs> OnFellowshipDisbanded;

        /// <summary>
        /// Check if your character is in a fellowship
        /// </summary>
        public bool Exists { get; private set; }

        /// <summary>
        /// Check if a fellowship is open
        /// </summary>
        public bool IsOpen { get; private set; }

        /// <summary>
        /// Name of the fellowship
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// The id of the fellowship leader
        /// </summary>
        public uint LeaderId { get; private set; }

        /// <summary>
        /// Wether or not this fellowship has experience sharing enabled
        /// </summary>
        public bool ShareExp { get; private set; }

        /// <summary>
        /// Wethere or not this fellowship has even experience sharing
        /// </summary>
        public bool EvenExpSharing { get; private set; }

        /// <summary>
        /// Wether or not this fellowship is locked. Locked fellowships do not accept new members.
        /// </summary>
        public bool Locked { get; private set; }

        /// <summary>
        /// A list of members in this fellowship. Includes things like current/max vitals of each member.
        /// </summary>
        public Dictionary<uint, FellowshipMember> Members { get; } = new Dictionary<uint, FellowshipMember>();

        public Fellowship(ScriptManager manager, ILogger logger) {
            _manager = manager;
            _log = logger;

            _manager.MessageHandler.Fellowship_Disband_S2C += MessageHandler_Fellowship_Disband_S2C;
            _manager.MessageHandler.Fellowship_Dismiss_S2C += MessageHandler_Fellowship_Dismiss_S2C;
            _manager.MessageHandler.Fellowship_FellowStatsDone_S2C += MessageHandler_Fellowship_FellowStatsDone_S2C;
            _manager.MessageHandler.Fellowship_FullUpdate_S2C += MessageHandler_Fellowship_FullUpdate_S2C;
            _manager.MessageHandler.Fellowship_Quit_S2C += MessageHandler_Fellowship_Quit_S2C;
            _manager.MessageHandler.Fellowship_UpdateFellow_S2C += MessageHandler_Fellowship_UpdateFellow_S2C;
        }

        private void ClearFellow() {
            Exists = false;
            Name = "";
        }

        private void MessageHandler_Fellowship_UpdateFellow_S2C(object sender, UBCommon.HandlerEventArgs.Fellowship_UpdateFellow_S2C_EventArgs e) {
            Exists = true;
            FellowshipMember member = null;

            if (!Members.TryGetValue(e.Data.objectId, out member)) {
                member = new FellowshipMember() {
                    Id = e.Data.objectId
                };
                Members.Add(member.Id, member);
            }

            switch (e.Data.updateType) {
                case UBCommon.Enums.FellowUpdateType.FullUpdate:
                    member.Level = e.Data.fellow.level;
                    member.Name = e.Data.fellow.name;
                    member.CurrentHealth = e.Data.fellow.currentHealth;
                    member.CurrentStamina = e.Data.fellow.currentStamina;
                    member.CurrentMana = e.Data.fellow.currentMana;
                    member.MaxHealth = e.Data.fellow.maxHealth;
                    member.MaxStamina = e.Data.fellow.maxStamina;
                    member.MaxMana = e.Data.fellow.maxMana;
                    break;
                case UBCommon.Enums.FellowUpdateType.UpdateVitals:
                    member.CurrentHealth = e.Data.fellow.currentHealth;
                    member.CurrentStamina = e.Data.fellow.currentStamina;
                    member.CurrentMana = e.Data.fellow.currentMana;
                    member.MaxHealth = e.Data.fellow.maxHealth;
                    member.MaxStamina = e.Data.fellow.maxStamina;
                    member.MaxMana = e.Data.fellow.maxMana;
                    break;
                case UBCommon.Enums.FellowUpdateType.UpdateStats:
                    // todo: what stats?
                    break;
            }
        }

        private void MessageHandler_Fellowship_Quit_S2C(object sender, UBCommon.HandlerEventArgs.Fellowship_Quit_S2C_EventArgs e) {
            ClearFellow();
            OnFellowshipDisbanded?.Invoke(this, System.EventArgs.Empty);
        }

        private void MessageHandler_Fellowship_FullUpdate_S2C(object sender, UBCommon.HandlerEventArgs.Fellowship_FullUpdate_S2C_EventArgs e) {
            IsOpen = e.Data.fellowship.openFellow;
            Name = e.Data.fellowship.name;
            LeaderId = e.Data.fellowship.leader;
            ShareExp = e.Data.fellowship.shareXp;
            EvenExpSharing = e.Data.fellowship.evenXpSplit;
            Locked = e.Data.fellowship.locked;

            foreach (var kv in e.Data.fellowship.fellowshipTable.table) {
                FellowshipMember member = null;
                if (!Members.TryGetValue(kv.Key, out member)) {
                    member = new FellowshipMember() {
                        Id = kv.Key
                    };
                    Members.Add(member.Id, member);
                }
                member.Level = kv.Value.level;
                member.Name = kv.Value.name;
                member.CurrentHealth = kv.Value.currentHealth;
                member.CurrentStamina = kv.Value.currentStamina;
                member.CurrentMana = kv.Value.currentMana;
                member.MaxHealth = kv.Value.maxHealth;
                member.MaxStamina = kv.Value.maxStamina;
                member.MaxMana = kv.Value.maxMana;
            }

            if (Exists == false) {
                Exists = true;
                OnFellowshipCreated?.Invoke(this, System.EventArgs.Empty);
            }
        }

        private void MessageHandler_Fellowship_FellowStatsDone_S2C(object sender, UBCommon.HandlerEventArgs.Fellowship_FellowStatsDone_S2C_EventArgs e) {
            
        }

        private void MessageHandler_Fellowship_Dismiss_S2C(object sender, UBCommon.HandlerEventArgs.Fellowship_Dismiss_S2C_EventArgs e) {
            if (e.Data.target == _manager.GameState.CharacterId) {
                ClearFellow();
                OnFellowshipDisbanded?.Invoke(this, System.EventArgs.Empty);
            }
            else {
                Members.Remove(e.Data.target);
            }
        }

        private void MessageHandler_Fellowship_Disband_S2C(object sender, UBCommon.HandlerEventArgs.Fellowship_Disband_S2C_EventArgs e) {
            ClearFellow();
            OnFellowshipDisbanded?.Invoke(this, System.EventArgs.Empty);
        }

        public void Dispose() {
            _manager.MessageHandler.Fellowship_Disband_S2C -= MessageHandler_Fellowship_Disband_S2C;
            _manager.MessageHandler.Fellowship_Dismiss_S2C -= MessageHandler_Fellowship_Dismiss_S2C;
            _manager.MessageHandler.Fellowship_FellowStatsDone_S2C -= MessageHandler_Fellowship_FellowStatsDone_S2C;
            _manager.MessageHandler.Fellowship_FullUpdate_S2C -= MessageHandler_Fellowship_FullUpdate_S2C;
            _manager.MessageHandler.Fellowship_Quit_S2C -= MessageHandler_Fellowship_Quit_S2C;
            _manager.MessageHandler.Fellowship_UpdateFellow_S2C -= MessageHandler_Fellowship_UpdateFellow_S2C;
        }
    }
}
