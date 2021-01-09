using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBNetworking.Messages {
    [ProtoContract]
    [ProtoInclude(100001, typeof(CastAttemptMessage))]
    [ProtoInclude(100002, typeof(CastSuccessMessage))]
    [ProtoInclude(100003, typeof(ClientInitMessage))]
    [ProtoInclude(100004, typeof(CommandBroadcastMessage))]
    [ProtoInclude(100005, typeof(LoginMessage))]
    [ProtoInclude(100006, typeof(LoginCompleteMessage))]
    [ProtoInclude(100007, typeof(LogoffMessage))]
    [ProtoInclude(100008, typeof(PlayerUpdateMessage))]
    public class BaseMessage {
    }
}
