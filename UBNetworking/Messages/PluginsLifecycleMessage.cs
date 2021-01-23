using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    /// <summary>
    /// Sent immediately when a character is attempting to cast a spell
    /// </summary>
    [ProtoContract]
    public class PluginsLifcycleMessage : BaseMessage {
        public enum EventType {
            Startup,
            Shutdown
        }
        [ProtoMember(1)]
        public EventType Event { get; set; }

        public PluginsLifcycleMessage() { }

        public PluginsLifcycleMessage(EventType ev) {
            Event = ev;
        }
    }
}
