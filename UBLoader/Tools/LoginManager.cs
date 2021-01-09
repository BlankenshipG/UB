using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBLoader.Lib;
using UBNetworking.Messages;

namespace UBLoader.Tools {
    public class LoginManager : IDisposable {
        private List<string> characterNames {
            get {
                var characters = UBHelper.Core.CharacterSet.Values.ToList();
                characters.Sort((s1, s2) => s1.Replace("+", "").ToLower().CompareTo(s2.Replace("+", "").ToLower()));
                return characters;
            }
        }

        public LoginManager() {
            FilterCore.UBNet.OnLoginCharacterCommandMessage += UBNet_OnLoginCommandMessage;
        }

        private void UBNet_OnLoginCommandMessage(object sender, UBNetworking.UBNetClient.NetworkMessageEventArgs e) {
            var loginCommand = e.Message as LoginCharacterCommandMessage;
            if (UBHelper.Core.GameState != UBHelper.GameState.Character_Select_Screen) {
                FilterCore.LogError($"LoginManager: Got LoginCommandMessage for {loginCommand.ClientId}//{loginCommand.CharacterId}//{loginCommand.CharacterName} when GameState=={UBHelper.Core.GameState}");
                return;
            }

            Login(loginCommand.CharacterName);
        }

        public bool Login(int characterId) {
            var charDict = UBHelper.Core.CharacterSet;
            if (!charDict.ContainsKey(characterId)) {
                FilterCore.LogError($"LoginManager: Tried to login to invalid character id: {characterId}");
                return false;
            }

            return LoginCharacterIndex(characterNames.IndexOf(charDict[characterId]));
        }

        public bool Login(string characterName) {
            var index = Array.IndexOf(characterNames.Select(c => c.ToLower()).ToArray(), characterName.ToLower());
            if (index == -1) {
                FilterCore.LogError($"LoginManager: Tried to login to invalid character name: {characterName}");
                return false;
            }

            return LoginCharacterIndex(index);
        }

        private bool LoginCharacterIndex(int index) {
            if (UBHelper.Core.GameState != UBHelper.GameState.Character_Select_Screen) {
                FilterCore.LogError($"LoginManager: Tried to login while GameState=={UBHelper.Core.GameState}");
                return false;
            }

            InputManager.LeftClick(130, 234 + (30 * index));
            InputManager.LeftClick(350, 390);
            return true;
        }

        public void Dispose() {
            FilterCore.UBNet.OnLoginCharacterCommandMessage -= UBNet_OnLoginCommandMessage;
        }
    }
}
