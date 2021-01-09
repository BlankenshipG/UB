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
    [ProtoInclude(1005, typeof(LoginMessage))]
    [ProtoInclude(1007, typeof(LogoffMessage))]
    [ProtoInclude(1008, typeof(PlayerUpdateMessage))]
    [ProtoInclude(1009, typeof(LoginCharacterCommandMessage))]
    [ProtoInclude(1010, typeof(GameStateChangeMessage))]
    [ProtoInclude(1011, typeof(ClientPartedMessage))]
    [ProtoInclude(1012, typeof(ServerInfoMessage))]
    [ProtoInclude(1013, typeof(ChatCommandMessage))]
    public class BaseMessage {
    }
}
