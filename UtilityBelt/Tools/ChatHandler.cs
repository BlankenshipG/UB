using System;
using Decal.Adapter;
using Decal.Filters;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using VirindiViewService.Controls;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using UtilityBelt.Lib.Quests;
using UtilityBelt.Lib;
using UtilityBelt.Lib.Chat;
using uTank2;
using Decal.Adapter.Wrappers;


namespace UtilityBelt.Tools {
    public class MyBaseEventArgs : EventArgs {
        public ChatTextInterceptEventArgs DecalEvent { get; set; } // this is the original e, from decal chat handler
        public ChatType ChatMessageType { get; set; }

        public MyBaseEventArgs(ref ChatTextInterceptEventArgs e, ChatType chatMessageType) {
            DecalEvent = e;
            ChatMessageType = chatMessageType;
        }
    }

    public class MyDamageEventArgs : MyBaseEventArgs {
        public int Damage { get; set; }

        public MyDamageEventArgs(ref ChatTextInterceptEventArgs e, ChatType chatMessageType, int damage) : base(ref e, chatMessageType) {
            Damage = damage;
        }
    }

    [Name("ChatHandler")]
    public class ChatHandler : ToolBase {

        public string deathMessage = "";
        private List<string> deathMessages = new List<string>();
        public string filterme = "";
        private int killCount = 0;
        internal D3DObj damageTag;
        public event EventHandler<MyDamageEventArgs> DamageMessage;
        public event EventHandler<MyBaseEventArgs> DefaultMessage;
        private ChatType chatType = new ChatType();

        public string attackVerb = "";
        public string spell = "";
        string[] damages = new string[] { "hit", "mangle", "slash", "cut", "scratch", "gore", "impale", "stab", "nick", "crush", "smash", "bash", "graze", "incinerate", "burn", "scorch", "singe", "freeze", "frost", "chill", "numb", "dissolve", "corrode", "sear", "blister", "blast", "jolt", "shock", "spark", "eradicate", "wither", "twist", "scar", "deplete", "siphon", "exhaust", "drain" };
        string[] buffspells = new string[] { "Malar" };
        string[] damagespells = new string[] { "Volae", "Jevak", "Zojak", "Tugak" };
        Regex DamageOnTargetRegex = new Regex(@"^You (?<attackVerb>\S+) (?<targetMob>[\S\s]+?) for (?<damage>\d+) points? (with|of) (?<spell>.*)(\.|\!)$", RegexOptions.Compiled);
        Regex DamageSpellOnYouRegex = new Regex(@"^(?!You).*(?<attackVerb>.*) you for (?<damage>\d+) points with (?<spell>.*)\.$", RegexOptions.Compiled);
        Regex DamageMeleeOnYouRegex = new Regex(@"^(?!You).* your (?<location>.*) for (?<damage>\d+) points? of ?(?<damageType>.*) damage\!$", RegexOptions.Compiled);
        Regex YouEvadedRegex = new Regex(@"^You evaded (?<mob>[\s\S]+)\!$", RegexOptions.Compiled);
        Regex BurnedCompsRegex = new Regex(@"^The spell consumed the following components\:.*$", RegexOptions.Compiled);
        Regex YouCastRegex = new Regex(@"^You cast.*$", RegexOptions.Compiled);
        Regex YouResistSpellRegex = new Regex(@"^You resist.*$", RegexOptions.Compiled);
        Regex YourSpellResistedRegex = new Regex(@"^.* resists your spell.*$", RegexOptions.Compiled);
        Regex YouFailToAffectRegex = new Regex(@"^You failed to affect.*$", RegexOptions.Compiled);
        Regex FailsToAffectYouRegex = new Regex(@"^.* fails to affect you.*$", RegexOptions.Compiled);
        Regex DirtyFightingRegex = new Regex(@"^Dirty Fighting! .* delivers a .* to (?<targetMob>.*)\!$", RegexOptions.Compiled);
        Regex AetheriaSurgeRegex = new Regex(@"^Aetheria surges on.*$", RegexOptions.Compiled);
        Regex SpellFizzleRegex = new Regex(@"^Your spell fizzled.$", RegexOptions.Compiled);
        Regex HealKitRegex = new Regex(@"^You heal yourself for (?<points>\d+) Health points.Your (?<kit>.*) has 23 uses left.$", RegexOptions.Compiled);
        Regex TestTagRegex = new Regex(@"^.*test tag (?<damage>\d+).*$", RegexOptions.Compiled);
        Regex YouSayRegex = new Regex(@"^You say, ""(?<spell>.*)""$", RegexOptions.Compiled);


        public ChatHandler(UtilityBeltPlugin ub, string name) : base(ub, name) {
            UB.Core.ChatBoxMessage += Current_ChatBoxMessage;
            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
        }

        #region expressions
        #region countcorpseskilledbyme[]
        [ExpressionMethod("countcorpseskilledbyme")]
        [ExpressionReturn(typeof(int), "Returns a worldobject representing the current player")]
        [Summary("Gets a worldobject representing the current player")]
        [Example("countcorpseskilledbyme[]", "Returns a worldobject representing the current player")]
        public object Wobjectgetplayer() {
            return getcorpseskilledbyme();
        }
        #endregion //wobjectgetphysicscoordinates[worldobject wo]
        #endregion //expressions

        private int getcorpseskilledbyme() {
            var wos = UtilityBeltPlugin.Instance.Core.WorldFilter.GetByObjectClass(ObjectClass.Corpse);
            int corpseCount = 0;
            foreach (WorldObject wo in wos) {
                    Logger.WriteToChat("ID: " + wo.Id + " Name: " + wo.Name + " description: " + wo.Values(StringValueKey.FullDescription));
                    corpseCount++;
                }
            return corpseCount;
        }


        private void EchoFilter_ServerDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            try {
                switch (e.Message.Type) {
                    case 0xF7B0:
                        switch (e.Message.Value<int>("event")) {
                            case 0x01AD: // Combat_HandleAttackerNotificationEvent
                                deathMessage = e.Message.Value<string>("text").Trim();
                                //Logger.WriteToChat(deathMessage);
                                if (!deathMessages.Contains(deathMessage)) {
                                    deathMessages.Add(deathMessage);
                                    //Logger.WriteToChat("added death message");
                                }
                                break;
                        }
                        break;

                    case 0x02BB: // Communication_HearSpeech
                        int messageType = e.Message.Value<int>("type");
                        if (messageType == 17) {
                            filterme = e.Message.Value<string>("text").Trim();
                        }
                        //Logger.WriteToChat("event: " + filterme + "chatType: " + messageType.ToString());
                        break;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                //Logger.WriteToChat(e.Text.ToString());
                chatType = ChatType.Unknown;
                if (GetChatType(e.Text) == ChatType.TestTag) {
                    var match = TestTagRegex.Match(e.Text.Trim());
                    Logger.Debug("test tag");
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //Logger.WriteToChat("Chat Handler: damage on target");
                }
                if (GetChatType(e.Text) == ChatType.DamageSpellOnYou) {
                    Logger.Debug("damage spell on you tag");
                    var match = DamageSpellOnYouRegex.Match(e.Text.Trim());
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    chatType = ChatType.DamageSpellOnYou;
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //e.Eat = true;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.DamageMeleeOnYou) {
                    var match = DamageMeleeOnYouRegex.Match(e.Text.Trim());
                    Logger.Debug("damage melee on you tag");
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    chatType = ChatType.DamageMeleeOnYou;
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //e.Eat = true;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.DamageOnTarget) {
                    chatType = ChatType.DamageOnTarget;
                }
                if (GetChatType(e.Text) == ChatType.YouEvaded) {
                    chatType = ChatType.YouEvaded;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.BurnedComps) {
                    chatType = ChatType.BurnedComps;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.YouCast) {
                    chatType = ChatType.YouCast;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.YouResistSpell) {
                    chatType = ChatType.YouResistSpell;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.YourSpellResisted) {
                    chatType = ChatType.YourSpellResisted;
                }
                if (GetChatType(e.Text) == ChatType.YouFailToAffect) {
                    chatType = ChatType.YouFailToAffect;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.FailsToAffectYou) {
                    chatType = ChatType.FailsToAffectYou;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.DirtyFighting) {
                    chatType = ChatType.DirtyFighting;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.AetheriaSurge) {
                    chatType = ChatType.AetheriaSurge;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.Buffs) {
                    chatType = ChatType.Buffs;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.SpellFizzle) {
                    chatType = ChatType.SpellFizzle;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.DamageSpells) {
                    chatType = ChatType.DamageSpells;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.Death) {
                    chatType = ChatType.Death;
                    //Logger.WriteToChat("Chat Handler: death");
                }
                //if (string.IsNullOrEmpty(selfBuffMessage)) return;
                //if (!string.IsNullOrEmpty(filterme) && e.Text.Trim().Contains(filterme)) {
                //    chatType = ChatType.DamageMeleeOnYou;
                //    filterme = "";
                //    //Logger.WriteToChat("chat buff message: " + selfBuffMessage);
                //}
                if (GetChatType(e.Text) != ChatType.Unknown) {
                    //chatType = ChatType.DamageSpells;
                    //Logger.WriteToChat("Chat Handler: what?");
                    DefaultMessage?.Invoke(this, new MyBaseEventArgs(ref e, chatType));
                }

            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        

        public ChatType GetChatType(string message) {
            if (DamageMeleeOnYouRegex.IsMatch(message)) {
                return ChatType.DamageMeleeOnYou;
            }
            if (DamageOnTargetRegex.IsMatch(message)) {
                var match = DamageOnTargetRegex.Match(message.Trim());
                attackVerb = match.Groups["attackVerb"].Value;
                if (damages.Contains(attackVerb)) {
                    return ChatType.DamageOnTarget;
                }
                //Logger.WriteToChat("matched DamageOnTarget regex");
                return ChatType.Unknown;
            }
            //selfbuff
            if (YouSayRegex.IsMatch(message)) {
                var match = YouSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string buffspell in buffspells) {
                    if (spell.Contains(buffspell)) {
                        return ChatType.Buffs;
                    }
                }
            }
            //warspells
            if (YouSayRegex.IsMatch(message)) {
                //Logger.WriteToChat("cast a spell");
                var match = YouSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string damagespell in damagespells) {
                    if (spell.Contains(damagespell)) {
                        return ChatType.DamageSpells;
                    }
                }
            }
            if (DamageSpellOnYouRegex.IsMatch(message)) {
                return ChatType.DamageSpellOnYou;
            }
            if (HealKitRegex.IsMatch(message)) {
                var match = HealKitRegex.Match(message.Trim());
                return ChatType.HealKit;
            }
            if (TestTagRegex.IsMatch(message)) {
                return ChatType.TestTag;
            }
            if (YouEvadedRegex.IsMatch(message)) {
                var match = YouEvadedRegex.Match(message.Trim());
                return ChatType.YouEvaded;
            }
            if (BurnedCompsRegex.IsMatch(message)) {
                var match = BurnedCompsRegex.Match(message.Trim());
                return ChatType.BurnedComps;
            }
            if (YouResistSpellRegex.IsMatch(message)) {
                var match = YouResistSpellRegex.Match(message.Trim());
                return ChatType.YouResistSpell;
            }
            if (YouCastRegex.IsMatch(message)) {
                var match = YouCastRegex.Match(message.Trim());
                return ChatType.YouCast;
            }
            if (YourSpellResistedRegex.IsMatch(message)) {
                var match = YourSpellResistedRegex.Match(message.Trim());
                return ChatType.YourSpellResisted;
            }
            if (YouFailToAffectRegex.IsMatch(message)) {
                var match = YouFailToAffectRegex.Match(message.Trim());
                return ChatType.YouFailToAffect;
            }
            if (FailsToAffectYouRegex.IsMatch(message)) {
                var match = FailsToAffectYouRegex.Match(message.Trim());
                return ChatType.FailsToAffectYou;
            }
            if (SpellFizzleRegex.IsMatch(message)) {
                var match = SpellFizzleRegex.Match(message.Trim());
                return ChatType.SpellFizzle;
            }
            if (DirtyFightingRegex.IsMatch(message)) {
                var match = DirtyFightingRegex.Match(message.Trim());
                return ChatType.DirtyFighting;
            }
            if (AetheriaSurgeRegex.IsMatch(message)) {
                var match = AetheriaSurgeRegex.Match(message.Trim());
                return ChatType.AetheriaSurge;
            }
            if (deathMessages.Count != 0 && deathMessages.Contains(message.Trim())) {
                //Logger.WriteToChat("chat death message: " + message.Trim());
                return ChatType.Death;
            }

            //Logger.WriteToChat("unknown");
            return ChatType.Unknown;
        }


        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {

                    UB.Core.ChatBoxMessage -= Current_ChatBoxMessage;
                    UB.Core.EchoFilter.ServerDispatch -= EchoFilter_ServerDispatch;
                    base.Dispose(disposing);
                    damageTag?.Dispose();
                }
                disposedValue = true;
            }
        }
    }
}
