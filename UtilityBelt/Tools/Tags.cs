using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UtilityBelt.Lib;
using Decal.Adapter;
using Decal.Adapter.Wrappers;
using UtilityBelt.Lib.Chat;
using System.Runtime.Remoting.Channels;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.ComponentModel;
using UtilityBelt.Lib.Models;
using UBHelper;
using System.Drawing;
using System.Linq;

namespace UtilityBelt.Tools {
    [Name("Tags")]
    [Summary("Shows damage tags when character receives damage")]
    [FullDescription(@"
When enabled, this will draw damage received above your character.
    ")]
    public class Tags : ToolBase {

        private List<DamageTag> damageTags = new List<DamageTag>();
        private WorldObject me;
        private float lugianOffset;
        private bool mSubscribed;

        public Tags(UtilityBeltPlugin ub, string name) : base(ub, name) {
            UB.Core.RenderFrame += Core_RenderFrame;
        }

        public override void Init() {
            if (!ShowTags) return;
            base.Init();
            //UB.ChatHandler.DamageMessage += Current_DamageMessage;
            //UB.ChatHandler.RechargeMessage += Current_RechargeMessage;
        }

        private void Subscribe(bool enabled) {
            if (!enabled) {
                Logger.WriteToChat("unsubscribed");
                UB.ChatHandler.DamageMessage -= Current_DamageMessage;
                UB.ChatHandler.RechargeMessage -= Current_RechargeMessage;
            }
            else if (!mSubscribed) {
                Logger.WriteToChat("subscribed");
                UB.ChatHandler.DamageMessage += Current_DamageMessage;
                UB.ChatHandler.RechargeMessage += Current_RechargeMessage;
            }

            mSubscribed = enabled;
        }




        #region Config

        [Summary("ShowTags")]
        [DefaultValue(true)]
        public bool ShowTags {
            get {Subscribe((bool)GetSetting("ShowTags"));
                return (bool)GetSetting("ShowTags"); }
            set {
                Subscribe(value);
                UpdateSetting("ShowTags", value);
            }
        }
        [Summary("Minimum amount of time for each damage tag animation")]
        [DefaultValue(1000f)]
        public float DamageTagMinDuration {
            get { return (float)GetSetting("DamageTagMinDuration"); }
            set {
                if (DamageTagMaxDuration < value) {
                    DamageTagMaxDuration = value;
                }
                UpdateSetting("DamageTagMinDuration", value); }
        }
        [Summary("Max amount of time for each damage tag animation")]
        [DefaultValue(2000f)]
        public float DamageTagMaxDuration {
            get { return (float)GetSetting("DamageTagMaxDuration"); }
            set { UpdateSetting("DamageTagMaxDuration", value); }
        }
        [Summary("DamageTagMinTextSize")]
        [DefaultValue(.3f)]
        public float DamageTagMinTextSize {
            get { return (float)GetSetting("DamageTagMinTextSize"); }
            set { 
                if (DamageTagMaxTextSize < value) {
                    DamageTagMaxTextSize = value;
                }
                UpdateSetting("DamageTagMinTextSize", value); }
        }
        [Summary("DamageTagMaxTextSize")]
        [DefaultValue(.6f)]
        public float DamageTagMaxTextSize {
            get { return (float)GetSetting("DamageTagMaxTextSize"); }
            set {
                try {
                    UpdateSetting("DamageTagMaxTextSize", value);
                }
                catch (Exception ex) { Logger.LogException(ex); }
            }
        }
        [Summary("Ignore Zero's")]
        [DefaultValue(false)]
        public bool IgnoreZero {
            get { return (bool)GetSetting("IgnoreZero"); }
            set { UpdateSetting("IgnoreZero", value); }
        }
        [Summary("DamageSpacing")]
        [DefaultValue(.25f)]
        public float DamageSpacing {
            get { return (float)GetSetting("DamageSpacing"); }
            set { UpdateSetting("DamageSpacing", value); }
        }

        #endregion



        private float GetXOffset(int position) {
            if (position == 1) {
                return 0f;
            }
            else if (position == 2) {
                return DamageSpacing*2;
            }
            else if (position == 3) {
                return -DamageSpacing*2;
            }
            else if (position == 4) {
                return DamageSpacing;
            }
            else if (position == 5) {
                return -DamageSpacing;
            }
            else {
                return 0f;
            }
        }


        private void UpdateTag(DamageTag existingTag, float XOffset, float ZOffset) {
            double faceDirection = UB.Core.Actions.Heading;
            PointF rotatedPoint = Util.RotatePoint(new PointF(XOffset * 100, 0f), new PointF(0, 0), 360f - faceDirection);
            float TrevX = rotatedPoint.X / 100;
            float TrevY = rotatedPoint.Y / 100;
            existingTag.obj.Anchor(me.Id, lugianOffset + 1.12f, (float)TrevX, TrevY, ZOffset);
            existingTag.obj.OrientToCamera(true);
            existingTag.obj.SetText(D3DTextType.Text3D, existingTag.damage.ToString(), "Arial", 0);

        }

        private void UpdateTag(int damage, int position, int color) {
            try {
                float XOffset = 0;
                D3DObj targetTag = null;
                bool existing = false;
                //Logger.WriteToChat("UpdateTag position: " + position);
                if (position > 0) {
                    //Logger.WriteToChat("position is greater than 0s");
                    if (damageTags.Count > 0) {
                        //Logger.WriteToChat("damageTags count is greater than 0");
                        foreach (DamageTag t in damageTags) {
                            if (t.position == position) {
                                //Logger.WriteToChat("already exists");
                                targetTag = t.obj;
                                existing = true;
                                break;
                            }
                            else {
                                //Logger.WriteToChat("doesn't exist");
                            }
                        }
                        if (existing == false) {
                            Logger.WriteToChat("targetTag is nulls");
                            targetTag = CoreManager.Current.D3DService.MarkObjectWith3DText(me.Id, damage.ToString(), "Arial", 3);
                        }
                        else {
                            //Logger.WriteToChat("targetTag is not null");
                        }
                    }
                    else {
                        //Logger.WriteToChat("new tag");
                        targetTag = CoreManager.Current.D3DService.MarkObjectWith3DText(me.Id, damage.ToString(), "Arial", 3);
                    }
                    if (targetTag != null) Logger.WriteToChat("about to draw, targetTag is not null");
                    if (targetTag != null) {
                        //targetTag = CoreManager.Current.D3DService.MarkObjectWith3DText(me.Id, damage.ToString(), "Arial", 3);
                        targetTag.Color = color;
                        targetTag.Scale(GetTagSize(damage));
                        XOffset = GetXOffset(position);
                        targetTag.Anchor(me.Id, lugianOffset + 1.12f, XOffset, .0f, .0f);
                        targetTag.OrientToCamera(false);
                        targetTag.SetText(D3DTextType.Text3D, damage.ToString(), "Arial", 0);
                        targetTag.DrawBackface = true;
                        targetTag.Visible = true;
                        //Logger.Debug("created tag for " + damage);
                        if (!existing) {
                            //Logger.WriteToChat("new --- setting to falses");
                            damageTags.Add(new DamageTag() {
                                obj = targetTag,
                                time = DateTime.Now,
                                position = position,
                                available = false,
                                damage = damage,
                                color = color,
                                xoffset = XOffset
                            });
                            //Logger.WriteToChat("successsfully added to damageTags");
                        }
                        else {
                            //Logger.WriteToChat("existing --- ???");
                            DamageTag existingTag = damageTags.FirstOrDefault(x => x.position == position);
                            if (existingTag == null) Logger.WriteToChat("blarg");
                            existingTag.time = DateTime.Now;
                            //Logger.WriteToChat(existingTag.time.ToString());
                            existingTag.available = false;
                            existingTag.damage = damage;
                            existingTag.color = color;
                            existingTag.xoffset = XOffset;
                        }
                    }
                    else {
                        Logger.WriteToChat("targetTag is null");
                    }
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }
        private float GetOffset() {
            me = CoreManager.Current.WorldFilter[CoreManager.Current.CharacterFilter.Id];
            var heritage = me.Values(LongValueKey.Heritage, -1);
            //Logger.WriteToChat(heritage.ToString());
            if (me.ObjectClass == ObjectClass.Player && heritage > 5 && heritage < 10) lugianOffset = 0.20f;
            return lugianOffset;
        }

        private void Current_DamageMessage(object sender, MyDamageEventArgs e) {
            //Logger.WriteToChat("damage message");
            if (IgnoreZero && e.Damage == 0) {
                return;
            }
            NewTag(-e.Damage, -65536);
        }

        private void Current_RechargeMessage(object sender, MyRechargeEventArgs e) {
          
            if (IgnoreZero && e.Points == 0) {
                return;
            }
            int color = 0;
            if (e.RechargeType.ToLower() == "health") {
                color = -16711936;
            }
            else if (e.RechargeType.ToLower() == "stamina") {
                color = -256;
            }
            else if (e.RechargeType.ToLower() == "mana") {
                color = -16776961;
            }
            NewTag(e.Points, color);
        }

        public void NewTag(int d, int color) {
            if (IgnoreZero && d == 0) return;
            if (!ShowTags) return;
            lugianOffset = GetOffset();
            int pos = GetNextPosition();
            UpdateTag(d, pos, color);
            if (damageTags.Count < 0) return;
        }

        private double easeOutBounce(double progress) {
            double n1 = 7.5625;
            double d1 = 2.75;

            if (progress < 1 / d1) {
                return n1 * progress * progress;
            } else if (progress < 2 / d1) {
                return n1* (progress -= 1.5 / d1) * progress + 0.75;
            } else if (progress < 2.5 / d1) {
                return n1* (progress -= 2.25 / d1) * progress + 0.9375;
            } else {
                return n1* (progress -= 2.625 / d1) * progress + 0.984375;
            }
        }

        private float GetTagSize(int d) {
            double maxHealth = CoreManager.Current.CharacterFilter.EffectiveVital[CharFilterVitalType.Health];
            //Logger.WriteToChat(maxHealth.ToString());
            double PofHealth = ((float)Math.Abs(d) / maxHealth);
            //Logger.WriteToChat(PofHealth.ToString());
            float calcSize = (float)((DamageTagMaxTextSize * PofHealth) + DamageTagMinTextSize);
            //Logger.WriteToChat(calcSize.ToString());
            float finalSize = Math.Max(DamageTagMinTextSize, calcSize);
            //Logger.WriteToChat(finalSize.ToString());
            return finalSize;
        }

        private float GetTagDuration(int d) {
            double maxHealth = CoreManager.Current.CharacterFilter.EffectiveVital[CharFilterVitalType.Health];
            double PofHealth = ((double)Math.Abs(d) / maxHealth);
            double calcSize = (double)((DamageTagMaxDuration * PofHealth) + 1);
            double finalSize = Math.Max(DamageTagMinDuration, calcSize);
            return (float)finalSize;
        }

        private int GetNextPosition() {
            int position = 1;
            if (damageTags.Count() > 0 && damageTags.Count() < 5) {
                position = damageTags.Count() + 1;
                foreach (DamageTag t in damageTags) {
                    if (t.available == true) {
                        //Logger.WriteToChat("position " + t.position + " is not in use");
                        position = t.position;
                        break;
                    }
                }
            }
            //Logger.WriteToChat("position: " + position.ToString());
            return position;
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            foreach (DamageTag d in damageTags) {
                TimeSpan span = DateTime.Now - d.time;
                float ms = (int)span.TotalMilliseconds;
                float duration = GetTagDuration(d.damage);
                
                double progress = 1- ((duration/*duration*/ - ms) / duration/*duration*/);
                if (progress > 0 && progress <= 1) {
                    double ZOffset = easeOutBounce(progress);
                    float XOffset = GetXOffset(d.position);
                    UpdateTag(d, XOffset, (float)(ZOffset * .2));
                    Util.WriteToDebugLog(d.xoffset.ToString());
                }


                if (d.available == false && (DateTime.Now - d.time) > TimeSpan.FromMilliseconds(duration)) {
                    //d.obj.Dispose();
                    resetPosition(d);
                    //damageTags.Remove(d);
                }
            }
        }

        private void resetPosition(DamageTag tag) {
            tag.available = true;
            //Logger.WriteToChat("available changed to " + tag.available.ToString());
            tag.obj.Visible = false;
        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.ChatHandler.DamageMessage -= Current_DamageMessage;
                    UB.ChatHandler.RechargeMessage -= Current_RechargeMessage;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
