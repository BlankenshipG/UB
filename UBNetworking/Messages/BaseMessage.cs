using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    [ProtoInclude(1001, typeof(CastAttemptMessage))]
    [ProtoInclude(1002, typeof(CastSuccessMessage))]
    [ProtoInclude(1003, typeof(ClientInitMessage))]
    [ProtoInclude(1004, typeof(ChatCommandBroadcastMessage))]
    [ProtoInclude(1005, typeof(PlayerUpdateMessage))]
    [ProtoInclude(1006, typeof(LoginCharacterCommandMessage))]
    [ProtoInclude(1007, typeof(ClientPartedMessage))]
    [ProtoInclude(1008, typeof(ChatCommandMessage))]
    [ProtoInclude(1009, typeof(ACClientStateMessage))]
    [ProtoInclude(1010, typeof(PluginsLifcycleMessage))]
    [ProtoInclude(1011, typeof(ClientPositionMessage))]
    public class BaseMessage {
    }
}
