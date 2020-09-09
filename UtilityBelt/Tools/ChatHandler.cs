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
using System.Windows.Forms.VisualStyles;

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


    public class MyRechargeEventArgs : MyBaseEventArgs {
        public int Points { get; set; }
        public string RechargeType { get; set; }

        public MyRechargeEventArgs(ref ChatTextInterceptEventArgs e, ChatType chatMessageType, string rechargeType, int points) : base(ref e, chatMessageType) {
            Points = points;
            RechargeType = rechargeType;
        }
    }

    [Name("ChatHandler")]
    public class ChatHandler : ToolBase {

        public string deathMessage = "";
        private List<string> deathMessages = new List<string>();
        public string filterme = "";
        private int killCount = 0;
        internal D3DObj damageTag;
        private Match match;
        public event EventHandler<MyDamageEventArgs> DamageMessage;
        public event EventHandler<MyBaseEventArgs> DefaultMessage;
        public event EventHandler<MyRechargeEventArgs> RechargeMessage;
        private ChatType chatType = new ChatType();

        public string attackVerb = "";
        public string spell = "";
        string[] damages = new string[] { "hit", "mangle", "slash", "cut", "scratch", "gore", "impale", "stab", "nick", "crush", "smash", "bash", "graze", "incinerate", "burn", "scorch", "singe", "freeze", "frost", "chill", "numb", "dissolve", "corrode", "sear", "blister", "blast", "jolt", "shock", "spark", "eradicate", "wither", "twist", "scar", "deplete", "siphon", "exhaust", "drain" };
        string[] debuffs = new string[] { "Cruath", "Equin", "Yanoi"     };
        string[] buffspells = new string[] { "Malar", "Helkas", "Boquar", "Puish" };
        string[] damagespells = new string[] { "Volae", "Jevak", "Zojak", "Tugak", "Slavu", "Feazh", "Quavosh" };
        string[] regens = new string[] { "Malar Zhapaj", "Malar Zhavik" };
        string stamregen = "Puish";

        //Attacks/Damage on you
        Regex DamageSpellOnYouRegex = new Regex(@"^(?!You ).*(?<attackVerb>.*) you for (?<damage>\d+) points with (?<spell>.*)\.$", RegexOptions.Compiled);
        Regex DamageMeleeOnYouRegex = new Regex(@"^((Sneak Attack!|Recklessness!|Critical (H|h)it!|\s+)+)?((?!says).)*(?!You ) your (?<location>.*) for (?<damage>\d+) points? of ?(?<damageType>.*) damage\!.*$", RegexOptions.Compiled);
        Regex YouEvadedRegex = new Regex(@"^You evaded (?<mob>[\s\S]+)\!$", RegexOptions.Compiled);
        Regex YouResistSpellRegex = new Regex(@"^You resist.*$", RegexOptions.Compiled);
        Regex FailsToAffectYouRegex = new Regex(@"^.* fails to affect you.*$", RegexOptions.Compiled);
        Regex OthersCastRegex = new Regex(@"^(?!You ).*casts? .* you.*$", RegexOptions.Compiled);
        Regex PeriodicDamageRegex = new Regex(@"^You receive (?<damage>\d+) points of periodic.*damage.*$", RegexOptions.Compiled);

        //Your attacks on target
        Regex DamageOnTargetRegex = new Regex(@"^((Sneak Attack!|Recklessness!|Critical (H|h)it!|\s+)+)?You (?<attackVerb>\S+) (?<targetMob>[\S\s]+?) for (?<damage>\d+) points? (with|of) (?<spell>.*)(\.|\!)$", RegexOptions.Compiled);
        Regex YourSpellResistedRegex = new Regex(@"^.* resists your spell.*$", RegexOptions.Compiled);
        Regex MissileAttackMissedRegex = new Regex(@"^Your missile attack hit the environment\.$", RegexOptions.Compiled);

        //Misc
        Regex BurnedCompsRegex = new Regex(@"^The spell consumed the following components\:.*$", RegexOptions.Compiled);
        Regex DirtyFightingRegex = new Regex(@"^Dirty Fighting! .* delivers a .* to (?<targetMob>.*)\!$", RegexOptions.Compiled);
        Regex AetheriaSurgeRegex = new Regex(@"^Aetheria surges on.*$", RegexOptions.Compiled);
        Regex SpellExpiredRegex = new Regex(@".* has expired\.$", RegexOptions.Compiled);
        Regex CloakRegex = new Regex(@"^The cloak of.*$", RegexOptions.Compiled);
        Regex SalvageRegex = new Regex(@"^You obtain \d+ .* using your knowledge of Salvaging\.$", RegexOptions.Compiled);

        //You cast spells
        Regex YouSayRegex = new Regex(@"^You say, ""(?<spell>.*)""$", RegexOptions.Compiled);
        Regex YouCastRegex = new Regex(@"^You cast.*$", RegexOptions.Compiled);
        Regex YouFailToAffectRegex = new Regex(@"^You failed to affect.*$", RegexOptions.Compiled);
        Regex SpellFizzleRegex = new Regex(@"^Your spell fizzled.$", RegexOptions.Compiled);

        //Others cast spell
        Regex OthersSayRegex = new Regex(@"^(?<name>.*) says, ""(?<spell>.*)""$", RegexOptions.Compiled);

        //Recharge
        Regex GiveAndTakeRegex = new Regex(@"^You cast (?<spell>.*) on yourself and lose (?<givePoints>\d+) points of (?<give>.*) and also gain (?<takePoints>\d+) points of (?<take>.*)$", RegexOptions.Compiled);
        Regex HealKitRegex = new Regex(@"^You heal yourself for (?<points>\d+) Health points. Your (?<kit>.*) has \d+ uses left.$", RegexOptions.Compiled);
        Regex PeriodicHealingRegex = new Regex(@"You receive (?<points>\d+) points of periodic healing.$", RegexOptions.Compiled);
        Regex HealedByOtherRegex = new Regex(@"(?<charName>.*) casts (?<spell>.*) and restores (?<points>\d+) points of your (?<gain>.*).$", RegexOptions.Compiled);
        Regex ConsumableRegex = new Regex(@"The (?<consumable>.*) restores (?<points>\d+) points of your (?<gain>.*).$", RegexOptions.Compiled);
        Regex HealSelfRegex = new Regex(@"^You cast (?<spell>.*) and restore (?<points>\d+) points of your (?<gain>.*).$", RegexOptions.Compiled);
        
        //Testing
        Regex TestTagRegex = new Regex(@"^.*test tag (?<damage>\d+).*$", RegexOptions.Compiled);
        //Regex PhiltreRegex = new Regex(@"The .* Philtre restores (?<points>\d+) points of your .*$", RegexOptions.Compiled);
        //Regex FieldRationRegex = new Regex(@"The .* restores (?<points>\d+) points of your .*$", RegexOptions.Compiled);


        public ChatHandler(UtilityBeltPlugin ub, string name) : base(ub, name) {
        }


        public override void Init() {
            base.Init();

            UB.Core.ChatBoxMessage += Current_ChatBoxMessage;
            UB.Core.EchoFilter.ServerDispatch += EchoFilter_ServerDispatch;
            UB.Core.EchoFilter.ClientDispatch += EchoFilter_ClientDispatch;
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

                    case 0xF755: // Physics Change
                        int obj = e.Message.Value<int>("object");
                        int eff = e.Message.Value<int>("effect");
                        float speed = e.Message.Value<int>("speed");
                        //Logger.WriteToChat("obj: " + obj.ToString() + " eff: " + eff.ToString() + " speed: " + speed.ToString());
                        //Logger.WriteToChat("event: " + filterme + "chatType: " + messageType.ToString());
                        break;

                    case 0xF7B1:
                        //Logger.WriteToChat("found action");
                        //Logger.WriteToChat(e.Message.Value<int>("action").ToString());
                        switch (e.Message.Value<int>("action")) {
                            case 0x004A: // Physics Change
                                int target = e.Message.Value<int>("target");
                                int spell = e.Message.Value<int>("spell");
                                //Logger.WriteToChat("target: " + target.ToString() + " spell: " + spell.ToString());
                                //Logger.WriteToChat("event: " + filterme + "chatType: " + messageType.ToString());
                                break;
                        }
                        break;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        private void EchoFilter_ClientDispatch(object sender, Decal.Adapter.NetworkMessageEventArgs e) {
            try {
                switch (e.Message.Type) {
                    case 0xF7B1:
                        //Logger.WriteToChat("found action");
                        //Logger.WriteToChat(e.Message.Value<int>("action").ToString());
                        switch (e.Message.Value<int>("action")) {
                            case 0x004A: // Physics Change
                                int target = e.Message.Value<int>("target");
                                int spell = e.Message.Value<int>("spell");
                                //Logger.WriteToChat("target: " + target.ToString() + " spell: " + spell.ToString());
                                //Logger.WriteToChat("event: " + filterme + "chatType: " + messageType.ToString());
                                break;
                        }
                        break;
                }
            }
            catch (Exception ex) {
                Logger.LogException(ex);
            }
        }

        public void Current_ChatBoxMessage(object sender, ChatTextInterceptEventArgs e) {
            try {
                chatType = ChatType.Unknown;
                if (GetChatType(e.Text) == ChatType.TestTag) {
                    match = TestTagRegex.Match(e.Text.Trim());
                    chatType = ChatType.TestTag;
                    //Logger.WriteToChat("test tag");
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //Logger.WriteToChat("Chat Handler: damage on target");
                }
                if (GetChatType(e.Text) == ChatType.DamageSpellOnYou) {
                    //Logger.Debug("damage spell on you tag");
                    match = DamageSpellOnYouRegex.Match(e.Text.Trim());
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    chatType = ChatType.DamageSpellOnYou;
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //e.Eat = true;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.DamageMeleeOnYou) {
                    match = DamageMeleeOnYouRegex.Match(e.Text.Trim());
                    //Logger.Debug("damage melee on you tag");
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    chatType = ChatType.DamageMeleeOnYou;
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //e.Eat = true;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.PeriodicDamage) {
                    match = PeriodicDamageRegex.Match(e.Text.Trim());
                    //Logger.Debug("damage melee on you tag");
                    string damage = match.Groups["damage"].Value;
                    int.TryParse(damage, out int d);
                    chatType = ChatType.PeriodicDamage;
                    DamageMessage?.Invoke(this, new MyDamageEventArgs(ref e, chatType, d));
                    //e.Eat = true;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.PeriodicHealing) {
                    chatType = ChatType.PeriodicHealing;
                    match = PeriodicHealingRegex.Match(e.Text.Trim());
                }
                if (GetChatType(e.Text) == ChatType.Consumable) {
                    chatType = ChatType.Consumable;
                    match = ConsumableRegex.Match(e.Text.Trim());
                    //Logger.WriteToChat("Consumable");
                }
                if (GetChatType(e.Text) == ChatType.HealedByOther) {
                    chatType = ChatType.HealedByOther;
                    match = HealedByOtherRegex.Match(e.Text.Trim());
                }
                if (GetChatType(e.Text) == ChatType.HealSelf) {
                    chatType = ChatType.HealSelf;
                    match = HealSelfRegex.Match(e.Text.Trim());
                    //Logger.WriteToChat("heal self");
                }
                if (GetChatType(e.Text) == ChatType.DamageOnTarget) {
                    chatType = ChatType.DamageOnTarget;
                    match = DamageOnTargetRegex.Match(e.Text.Trim());
                }
                if (GetChatType(e.Text) == ChatType.HealKit) {
                    chatType = ChatType.HealKit;
                    Match match = HealKitRegex.Match(e.Text.Trim());
                }
                if (GetChatType(e.Text) == ChatType.HealKit || GetChatType(e.Text) == ChatType.FieldRation ||
                    GetChatType(e.Text) == ChatType.PeriodicHealing || GetChatType(e.Text) == ChatType.Philtre ||
                    GetChatType(e.Text) == ChatType.HealedByOther || GetChatType(e.Text) == ChatType.HealSelf ||
                    GetChatType(e.Text) == ChatType.Consumable) {
                    //Logger.WriteToChat(e.Text.ToString());
                    string rechargeType = "";
                    string points = match.Groups["points"].Value;
                    string gain = match.Groups["gain"].Value;
                    int.TryParse(points, out int p);
                    string message = e.Text.ToLower();
                    if (message.Contains("heal") || gain.Contains("heal")) {
                        rechargeType = "health";
                    }
                    else if (message.Contains("stam") || gain.Contains("stam")) {
                        rechargeType = "stamina";
                    }
                    else if (message.Contains("mana") || gain.Contains("mana")) {
                        rechargeType = "mana";
                    }
                    else {
                        Logger.WriteToChat("didn't find recharge type");
                    }
                    if (!string.IsNullOrEmpty(rechargeType)) {
                        RechargeMessage?.Invoke(this, new MyRechargeEventArgs(ref e, chatType, rechargeType, p));
                    }
                }
                if (GetChatType(e.Text) == ChatType.GiveAndTake) {
                    chatType = ChatType.GiveAndTake;
                    string giveName = match.Groups["give"].Value;
                    string givePoints = match.Groups["givePoints"].Value;
                    int.TryParse(givePoints, out int give);
                    string takeName = match.Groups["take"].Value;
                    string takePoints = match.Groups["takePoints"].Value;
                    int.TryParse(takePoints, out int take);

                    RechargeMessage?.Invoke(this, new MyRechargeEventArgs(ref e, chatType, giveName, -give));
                    RechargeMessage?.Invoke(this, new MyRechargeEventArgs(ref e, chatType, takeName, take));
                    //Logger.WriteToChat("Chat Handler: what?");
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
                if (GetChatType(e.Text) == ChatType.OthersCast) {
                    chatType = ChatType.OthersCast;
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
                if (GetChatType(e.Text) == ChatType.Cloak) {
                    chatType = ChatType.Cloak;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.MissileAttackMissed) {
                    chatType = ChatType.MissileAttackMissed;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.Salvage) {
                    chatType = ChatType.Salvage;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.SelfBuffs) {
                    chatType = ChatType.SelfBuffs;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.Debuff) {
                    chatType = ChatType.Debuff;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.OtherBuffs) {
                    chatType = ChatType.OtherBuffs;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.RegenSpell) {
                    chatType = ChatType.RegenSpell;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.StamRegenSpell) {
                    chatType = ChatType.StamRegenSpell;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.YouCastDamageSpell) {
                    chatType = ChatType.YouCastDamageSpell;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.OtherCastsDamageSpell) {
                    chatType = ChatType.OtherCastsDamageSpell;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.SpellFizzle) {
                    chatType = ChatType.SpellFizzle;
                    //Logger.WriteToChat("Chat Handler: what?");
                }
                if (GetChatType(e.Text) == ChatType.Death) {
                    chatType = ChatType.Death;
                    //Logger.WriteToChat("Chat Handler: death");
                }
                if (GetChatType(e.Text) == ChatType.SpellExpired) {
                    chatType = ChatType.SpellExpired;
                    //Logger.WriteToChat("Chat Handler: death");
                }
                if (GetChatType(e.Text) != ChatType.Unknown) {
                    //chatType = ChatType.DamageSpells;
                    DefaultMessage?.Invoke(this, new MyBaseEventArgs(ref e, chatType));
                }
                else {
                    //Logger.WriteToChat(e.Text.ToString());
                }

            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        

        public ChatType GetChatType(string message) {
            if (DamageMeleeOnYouRegex.IsMatch(message)) {
                return ChatType.DamageMeleeOnYou;
            }
            if (PeriodicDamageRegex.IsMatch(message)) {
                return ChatType.PeriodicDamage;
            }
            if (DamageOnTargetRegex.IsMatch(message)) {
                match = DamageOnTargetRegex.Match(message.Trim());
                attackVerb = match.Groups["attackVerb"].Value;
                if (damages.Contains(attackVerb)) {
                    return ChatType.DamageOnTarget;
                }
                //Logger.WriteToChat("matched DamageOnTarget regex");
                return ChatType.Unknown;
            }
            //selfbuff
            if (TestTagRegex.IsMatch(message)) {
                return ChatType.TestTag;
            }
            if (YouSayRegex.IsMatch(message)) {
                match = YouSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string buffspell in buffspells) {
                    if (spell.Contains(buffspell)) {
                        //foreach (string regen in regens) {
                        //    if (!spell.Contains(regen)) {
                        //        return ChatType.SelfBuffs;
                        //    }
                        //    else {
                                return ChatType.SelfBuffs;
                        //    }
                        //}
                    }
                }
            }
            if (YouSayRegex.IsMatch(message)) {
                match = YouSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string debuff in debuffs) {
                    if (spell.Contains(debuff)) {
                        return ChatType.Debuff;
                    }
                }
            }
            //warspells
            if (YouSayRegex.IsMatch(message)) {
                //Logger.WriteToChat("cast a spell");
                match = YouSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string damagespell in damagespells) {
                    if (spell.Contains(damagespell)) {
                        //Logger.WriteToChat("you cast damage spell");
                        return ChatType.YouCastDamageSpell;
                    }
                }
            }
            //otherbuff
            if (OthersSayRegex.IsMatch(message)) {
                match = OthersSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string buffspell in buffspells) {
                    if (spell.Contains(buffspell)) {
                        foreach (string regen in regens) {
                            if (spell.Contains(regen)) {
                                return ChatType.RegenSpell;
                            }
                            else if (spell.Contains(stamregen)) {
                                return ChatType.StamRegenSpell;
                            }
                            else {
                                return ChatType.OtherBuffs;
                            }
                        }
                    }
                }
            }
            //otherdamage
            if (OthersSayRegex.IsMatch(message)) {
                //Logger.WriteToChat("cast a spell");
                match = OthersSayRegex.Match(message.Trim());
                spell = match.Groups["spell"].Value;
                foreach (string damagespell in damagespells) {
                    if (spell.Contains(damagespell)) {
                        return ChatType.OtherCastsDamageSpell;
                    }
                }
            }
            if (DamageSpellOnYouRegex.IsMatch(message)) {
                return ChatType.DamageSpellOnYou;
            }
            if (HealKitRegex.IsMatch(message)) {
                match = HealKitRegex.Match(message.Trim());
                return ChatType.HealKit;
            }
            if (YouEvadedRegex.IsMatch(message)) {
                match = YouEvadedRegex.Match(message.Trim());
                return ChatType.YouEvaded;
            }
            if (BurnedCompsRegex.IsMatch(message)) {
                match = BurnedCompsRegex.Match(message.Trim());
                return ChatType.BurnedComps;
            }
            if (YouResistSpellRegex.IsMatch(message)) {
                match = YouResistSpellRegex.Match(message.Trim());
                return ChatType.YouResistSpell;
            }
            if (GiveAndTakeRegex.IsMatch(message)) {
                match = GiveAndTakeRegex.Match(message.Trim());
                return ChatType.GiveAndTake;
            }
            if (ConsumableRegex.IsMatch(message)) {
                match = ConsumableRegex.Match(message.Trim());
                return ChatType.Consumable;
            }
            if (HealedByOtherRegex.IsMatch(message)) {
                match = HealedByOtherRegex.Match(message.Trim());
                return ChatType.HealedByOther;
            }
            if (HealSelfRegex.IsMatch(message)) {
                match = HealSelfRegex.Match(message.Trim());
                return ChatType.HealSelf;
            }
            if (YouCastRegex.IsMatch(message)) {
                match = YouCastRegex.Match(message.Trim());
                return ChatType.YouCast;
            }
            if (OthersCastRegex.IsMatch(message)) {
                match = OthersCastRegex.Match(message.Trim());
                return ChatType.OthersCast;
            }
            if (YourSpellResistedRegex.IsMatch(message)) {
                match = YourSpellResistedRegex.Match(message.Trim());
                return ChatType.YourSpellResisted;
            }
            if (MissileAttackMissedRegex.IsMatch(message)) {
                match = MissileAttackMissedRegex.Match(message.Trim());
                return ChatType.MissileAttackMissed;
            }
            if (YouFailToAffectRegex.IsMatch(message)) {
                match = YouFailToAffectRegex.Match(message.Trim());
                return ChatType.YouFailToAffect;
            }
            if (FailsToAffectYouRegex.IsMatch(message)) {
                match = FailsToAffectYouRegex.Match(message.Trim());
                return ChatType.FailsToAffectYou;
            }
            if (SpellFizzleRegex.IsMatch(message)) {
                match = SpellFizzleRegex.Match(message.Trim());
                return ChatType.SpellFizzle;
            }
            if (DirtyFightingRegex.IsMatch(message)) {
                match = DirtyFightingRegex.Match(message.Trim());
                return ChatType.DirtyFighting;
            }
            if (AetheriaSurgeRegex.IsMatch(message)) {
                match = AetheriaSurgeRegex.Match(message.Trim());
                return ChatType.AetheriaSurge;
            }
            if (SpellExpiredRegex.IsMatch(message)) {
                match = SpellExpiredRegex.Match(message.Trim());
                return ChatType.SpellExpired;
            }
            if (CloakRegex.IsMatch(message)) {
                match = CloakRegex.Match(message.Trim());
                return ChatType.Cloak;
            }
            if (SalvageRegex.IsMatch(message)) {
                match = SalvageRegex.Match(message.Trim());
                return ChatType.Salvage;
            }
            if (PeriodicHealingRegex.IsMatch(message)) {
                match = PeriodicHealingRegex.Match(message.Trim());
                return ChatType.PeriodicHealing;
            }
            if (deathMessages.Count != 0 && deathMessages.Contains(message.Trim())) {
                //Logger.WriteToChat("chat death message: " + message.Trim());
                return ChatType.Death;
            }

            //Logger.WriteToChat("unknown");
            return ChatType.Unknown;
        }

        //PeriodicHealingRegex
        //PhiltreRegex
        //FieldRationRegex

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
