using Decal.Adapter;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.EventArgs;
using UBCommon;
using UBCommon.DataTypes;
using UBCommon.HandlerEventArgs;
using UBCommon.Enums;

namespace UBLoader.Lib.ScriptInterface {
    public class GameState : IDisposable {
        public MessageHandler MessageHandler { get; }

        public List<CharacterIdentity> CharacterSet { get; private set; }
        public string ServerName { get; private set; }
        public uint CharacterId { get; private set; }
        public CharacterState CharacterState { get; private set; }
        public WorldState WorldState { get; private set; }
        public string AccountName { get; private set; }

        public ClientState CurrentState => (ClientState)UBHelper.Core.GameState;

        public event EventHandler<CharacterSelectScreenEventArgs> OnCharacterSelectScreen;
        public event EventHandler<LoginEventArgs> OnLogin;
        public event EventHandler<LoginCompleteEventArgs> OnLoginComplete;
        public event EventHandler<EventArgs> OnLogout;
        public event EventHandler<EventArgs> OnShutdown;

        public GameState() {
            MessageHandler = new MessageHandler();

            FilterCore._ClientDispatch += EchoFilter_ClientDispatch;
            FilterCore._ServerDispatch += EchoFilter_ServerDispatch;

            MessageHandler.Login_LoginCharacterSet_S2C += MessageHandler_Login_LoginCharacterSet_S2C;
            MessageHandler.Login_WorldInfo_S2C += MessageHandler_Login_WorldInfo_S2C;
            MessageHandler.Login_PlayerDescription_S2C += MessageHandler_Login_PlayerDescription_S2C;
            MessageHandler.Login_EnterGame_ServerReady_S2C += MessageHandler_Login_EnterGame_ServerReady_S2C;
            MessageHandler.Login_SendEnterWorld_C2S += MessageHandler_Login_SendEnterWorld_C2S;
            MessageHandler.Login_LogOffCharacter_S2C += MessageHandler_Login_LogOffCharacter_S2C;
            MessageHandler.Character_LoginCompleteNotification_C2S += MessageHandler_Character_LoginCompleteNotification_C2S;
        }


        private void MessageHandler_Character_LoginCompleteNotification_C2S(object sender, Character_LoginCompleteNotification_C2S_EventArgs e) {
            OnLoginComplete?.Invoke(this, new LoginCompleteEventArgs() {
                Id = CharacterId
            });
        }

        private void EchoFilter_ServerDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            using (MemoryStream stream = new MemoryStream(e.Message.RawData))
            using (BinaryReader buffer = new BinaryReader(stream)) {
                try {
                    MessageHandler.HandleIncomingMessageData(buffer);
                }
                catch (EndOfStreamException ex) {
                    var data = new StringBuilder();
                    for (var i = 0; i < e.Message.RawData.Length; i++) {
                        data.Append($"{e.Message.RawData[i]:X2} ");
                    }
                    FilterCore.LogError($"Error reading incoming data at offset {buffer.BaseStream.Position}/{buffer.BaseStream.Length}. Message was: {e.Message.Type:X4} Data was: {data}");
                    FilterCore.LogException(ex);
                }
                catch (Exception ex) {
                    FilterCore.LogException(ex);
                }
            }
        }

        private void EchoFilter_ClientDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            using (MemoryStream stream = new MemoryStream(e.Message.RawData))
            using (BinaryReader buffer = new BinaryReader(stream)) {
                try {
                    MessageHandler.HandleOutgoingMessageData(buffer);
                }
                catch (EndOfStreamException ex) {
                    var data = new StringBuilder();
                    for (var i = 0; i < e.Message.RawData.Length; i++) {
                        data.Append($"{e.Message.RawData[i]:X2} ");
                    }
                    FilterCore.LogError($"Error reading incoming data at offset {buffer.BaseStream.Position}/{buffer.BaseStream.Length}. Message was: {e.Message.Type:X4} Data was: {data}");
                    FilterCore.LogException(ex);
                }
                catch (Exception ex) {
                    FilterCore.LogException(ex);
                }
            }
        }

        #region Message Handlers
        private void MessageHandler_Login_LogOffCharacter_S2C(object sender, Login_LogOffCharacter_S2C_EventArgs e) {
            CharacterId = 0;
            CharacterState?.Dispose();
            CharacterState = null;
            WorldState?.Dispose();
            WorldState = null;
            OnLogout?.Invoke(this, EventArgs.Empty);
        }

        private void MessageHandler_Login_SendEnterWorld_C2S(object sender, Login_SendEnterWorld_C2S_EventArgs e) {
            FilterCore.LogError($"Got MessageHandler_Login_SendEnterWorld_C2S");
            CharacterId = e.Data.gid;
            WorldState = new WorldState(MessageHandler);
            CharacterState = new CharacterState(CharacterId, MessageHandler);
        }

        private void MessageHandler_Login_EnterGame_ServerReady_S2C(object sender, Login_EnterGame_ServerReady_S2C_EventArgs e) {
            FilterCore.LogError($"Got MessageHandler_Login_EnterGame_ServerReady_S2C");
            OnLogin?.Invoke(this, new LoginEventArgs() {
                Id = CharacterId
            });
        }

        private void MessageHandler_Login_PlayerDescription_S2C(object sender, Login_PlayerDescription_S2C_EventArgs e) {
            FilterCore.LogError($"Got MessageHandler_Login_PlayerDescription_S2C");

        }

        private void MessageHandler_Login_WorldInfo_S2C(object sender, Login_WorldInfo_S2C_EventArgs e) {
            FilterCore.LogError($"Got MessageHandler_Login_WorldInfo_S2C");
            ServerName = e.Data.worldName;
            FilterCore.LogError($"Setting world name: {ServerName}");
        }

        private void MessageHandler_Login_LoginCharacterSet_S2C(object sender, Login_LoginCharacterSet_S2C_EventArgs e) {
            FilterCore.LogError($"Got MessageHandler_Login_LoginCharacterSet_S2C");
            AccountName = e.Data.account;
            FilterCore.LogError($"Setting AccountName: {AccountName}");
            OnCharacterSelectScreen.Invoke(this, new CharacterSelectScreenEventArgs() {
                AccountName = e.Data.account,
                NumberAllowedCharacters = e.Data.numAllowedCharacters,
                Characters = e.Data.set.Select(c => new CharacterInfo() {
                    Id = c.gid,
                    Name = c.name,
                    SecondsGreyedOut = c.secondsGreyedOut
                }).ToList()
            });
        }
        #endregion // Message Handlers

        public void Dispose() {
            FilterCore._ClientDispatch -= EchoFilter_ClientDispatch;
            FilterCore._ServerDispatch -= EchoFilter_ServerDispatch;

            MessageHandler.Login_LoginCharacterSet_S2C -= MessageHandler_Login_LoginCharacterSet_S2C;
            MessageHandler.Login_WorldInfo_S2C -= MessageHandler_Login_WorldInfo_S2C;
            MessageHandler.Login_PlayerDescription_S2C -= MessageHandler_Login_PlayerDescription_S2C;
            MessageHandler.Login_EnterGame_ServerReady_S2C -= MessageHandler_Login_EnterGame_ServerReady_S2C;
            MessageHandler.Login_SendEnterWorld_C2S -= MessageHandler_Login_SendEnterWorld_C2S;
            MessageHandler.Login_LogOffCharacter_S2C -= MessageHandler_Login_LogOffCharacter_S2C;
            MessageHandler.Character_LoginCompleteNotification_C2S -= MessageHandler_Character_LoginCompleteNotification_C2S;
        }
    }
}
