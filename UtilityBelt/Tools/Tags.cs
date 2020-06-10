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

namespace UtilityBelt.Tools {
    [Name("Tags")]
    [Summary("Shows damage tags when character receives damage")]
    [FullDescription(@"
When enabled, this will draw damage received above your character.
    ")]
    public class Tags : ToolBase {

        private List<DamageTag> damageTags = new List<DamageTag>();
        private D3DObj damageTag;
        private WorldObject me;
        private float lugianOffset;
        private string damage;

        public Tags(UtilityBeltPlugin ub, string name) : base(ub, name) {
            UB.Core.RenderFrame += Core_RenderFrame;
        }

        public override void Init() {
            base.Init();
            UB.ChatHandler.DamageMessage += Current_DamageMessage;
        }


        #region Config

        [Summary("Minimum amount of time for each damage tag animation")]
        [DefaultValue(1000f)]
        public float DamageTagMinDuration {
            get { return (float)GetSetting("DamageTagMinDuration"); }
            set { UpdateSetting("DamageTagMinDuration", value); }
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
            set { UpdateSetting("DamageTagMinTextSize", value); }
        }
        [Summary("DamageTagMaxTextSize")]
        [DefaultValue(.6f)]
        public float DamageTagMaxTextSize {
            get { return (float)GetSetting("DamageTagMaxTextSize"); }
            set {
                if (DamageTagMinTextSize > value)
                    DamageTagMinTextSize = value;
                UpdateSetting("DamageTagMaxTextSize", value);
            }
        }

        #endregion



        private float GetOffset() {
            me = CoreManager.Current.WorldFilter[CoreManager.Current.CharacterFilter.Id];
            var heritage = me.Values(LongValueKey.Heritage, -1);
            //Logger.WriteToChat(heritage.ToString());
            if (me.ObjectClass == ObjectClass.Player && heritage > 5 && heritage < 10) lugianOffset = 0.20f;
            return lugianOffset;
        }

        private void Current_DamageMessage(object sender, MyDamageEventArgs e) {
            
            SendTag(e.Damage);
            //Logger.WriteToChat("chatfilter" + e.Damage.ToString());
        }

        public void SendTag(int d) {
            lugianOffset = GetOffset();
            CreateTag(d);


            if (damageTags.Count < 0) return;

        }

        private float GetZOffset(int position) {
            if (position == 1) {
                return 0f;
            }
            else if (position == 2) {
                return .3f;
            }
            else if (position ==3) {
                return .6f;
            }
            else {
                return 0f;
            }
        }

        private float GetXOffset(int position) {
            if (position == 1) {
                return 0f;
            }
            else if (position == 2) {
                return .3f;
            }
            else if (position == 3) {
                return -.3f;
            }
            else {
                return 0f;
            }
        }


        private void MoveUp(D3DObj tag, float XOffset, float ZOffSet, int d) {
            tag.Color = -65536;
            tag.Color2 = 0x000000;
            //get scale size based on damage received
            tag.Scale(GetTagSize(d));
            //Logger.WriteToChat(lugianOffset.ToString());
            tag.Anchor(me.Id, lugianOffset + 1.12f, XOffset, .0f, ZOffSet);
            //damageTag.OrientToCamera(true);
            tag.OrientToCamera(true);
            //damageTag.OrientToCoords((float)me.RawCoordinates().X, (float)me.RawCoordinates().Y, (float)me.RawCoordinates().Z, false);
            //damageTag.HBounce = 5.0f;
            tag.SetText(D3DTextType.Text3D, d.ToString(), "Arial", 0);
            //return tag;
        }


        private void SetPosition(int position) {
            switch (position) {
                case 1:
                    damageTag.Anchor(me.Id, lugianOffset + 1.22f, .0f, .001f, 0f);
                    break;
                case 2:
                    damageTag.Anchor(me.Id, lugianOffset + 1.22f, .3f, .0002f, 0f);
                    break;
                case 3:
                    damageTag.Anchor(me.Id, lugianOffset + 1.22f, -.3f, .0003f, 0f);
                    break;
                default:
                    Logger.WriteToChat("didn't match a position");
                    break;
            }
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
            //double.TryParse(damage, out double d);
            //Logger.WriteToChat("damage: " + d.ToString());
            double maxHealth = CoreManager.Current.CharacterFilter.EffectiveVital[CharFilterVitalType.Health];
            double PofHealth = ((float)d / maxHealth);
            //Logger.WriteToChat("maxHealth: " + maxHealth.ToString());
            //Logger.WriteToChat("PofHealth: " + PofHealth.ToString());
            
            //float maxSize = 0.50f;
            float calcSize = (float)(DamageTagMaxTextSize * PofHealth);
            //Logger.WriteToChat("calcSize: " + calcSize);
            float finalSize = Math.Max(DamageTagMinTextSize, calcSize);
            //Logger.WriteToChat("final size: " + finalSize);
            return finalSize;
        }

        private float GetTagDuration(int d) {
            double maxHealth = CoreManager.Current.CharacterFilter.EffectiveVital[CharFilterVitalType.Health];
            double PofHealth = ((double)d / maxHealth);
            //Logger.WriteToChat(PofHealth.ToString());
            //Logger.WriteToChat(d.ToString());
            double calcSize = (double)(DamageTagMaxDuration * PofHealth);
            //Logger.WriteToChat("calcSize: " + calcSize);
            double finalSize = Math.Max(DamageTagMinDuration, calcSize);
            return (float)finalSize;
        }

        private int GetNextPosition() {
            int pos = 1;
            if (damageTags.Count > 0) {
                for (int i = 1; i <= 3; i++) {
                    var check = damageTags.FirstOrDefault(x => x.position == i);
                    if (check == null) {
                        pos = i;
                        break;
                    }
                }
            }
            return pos;
        }

        private void CreateTag(int d) {
            //int pos = 0;
            int pos = GetNextPosition();
            //Logger.WriteToChat(pos.ToString());
            //Logger.WriteToChat("position: " + pos.ToString());
            //pos = damageTags.Count + 1;
            damageTag = CoreManager.Current.D3DService.MarkObjectWith3DText(me.Id, d.ToString(), "Arial", 3);

            damageTag.Color = -65536;
            //get scale size based on damage received
            damageTag.Scale(GetTagSize(d));
            //damageTag.Scale(0.50f);
            //get position here
            SetPosition(pos);
            //damageTag.Anchor(me.Id, lugianOffset + 1.22f, .2f, .2f, 0f);
            damageTag.OrientToCamera(false);
            //damageTag.OrientToPlayer(true);
            damageTag.SetText(D3DTextType.Text3D, d.ToString(), "Arial", 3);
            damageTag.DrawBackface = true;
            damageTag.Visible = true;
            Logger.Debug("created tag for " + d);
            //damageTag.HBounce = 5f;
            damageTags.Add(new DamageTag() {
                tag = damageTag,
                time = DateTime.Now,
                position = pos,
                damage = d
            });
        }

        private void Core_RenderFrame(object sender, EventArgs e) {
            foreach (DamageTag d in damageTags) {
                TimeSpan span = DateTime.Now - d.time;
                float ms = (int)span.TotalMilliseconds;
                float duration = GetTagDuration(d.damage);
                //Logger.WriteToChat(duration.ToString());
                
                double progress = 1- ((duration/*duration*/ - ms) / duration/*duration*/);
                if (progress > 0 && progress <= 1) {
                    double ZOffset = easeOutBounce(progress);
                    double Zstart = GetZOffset(d.position);
                    float XOffset = GetXOffset(d.position);
                    //Logger.WriteToChat("YOffset: " + YOffset.ToString());
                    MoveUp(d.tag, XOffset, (float)(ZOffset * .2), d.damage);
                }


                if ((DateTime.Now - d.time) > TimeSpan.FromMilliseconds(duration)) {
                    d.tag.Dispose();
                    damageTags.Remove(d);
                }
            }
        }

        private void UpdateTag(DamageTag tag, string d) {

        }

        private void DeleteTag() {

        }

        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    UB.ChatHandler.DamageMessage -= Current_DamageMessage;
                    UB.Core.RenderFrame -= Core_RenderFrame;
                    base.Dispose(disposing);
                }
                disposedValue = true;
            }
        }
    }
}
