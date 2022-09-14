using System;
using System.Drawing;
using UtilityBelt.Lib;
using UBService.Lib.Settings;
using AcClient;
using ImGuiNET;
using System.Linq;

namespace UtilityBelt.Tools {
    [Name("Qualities")]
    [Summary("Weenie Qualities panel")]
    [FullDescription(@"TODO: Write this.")]
    public class Qualities : ToolBase {
        private UBService.Views.Hud hud;
        #region Commands
        #region /ub qualities
        [Summary("Open Weenie Qualities panel")]
        [Usage("/ub qualities")]
        [CommandPattern("qualities", @"^$", false)]
        public unsafe void DoQualities(string _, System.Text.RegularExpressions.Match _2) {
            // EnablePanel();
            var qualities = &(*CPhysicsObj.player_object)->weenie_obj->m_pQualities->a0.a1;


            //var myUI = (gmSpellcastingUI*)GlobalEventHandler.geh->ResolveHandler(5100110);
            //SpellCastSubMenu* menu = (SpellCastSubMenu*)((&(myUI->m_subMenus)) + ((_tab) * (sizeof(SpellCastSubMenu) / 4)));

            //ClientSystem.AddTextToScroll("Hello World", 1, 0, 0);

            //var ItemList = CObjectMaint.Weenie_object_table.GetWeenieList();
            //ItemList.Sort((b, a) => a.pwd._type.CompareTo(b.pwd._type));
            //var typesList = new System.Collections.Generic.Dictionary<ITEM_TYPE, System.Collections.Generic.List<ACCWeenieObject>>();
            //for (int i = 0; i < ItemList.Count; i++) {
            //    if (!typesList.ContainsKey(ItemList[i].pwd._type)) typesList.Add(ItemList[i].pwd._type, new System.Collections.Generic.List<ACCWeenieObject>() { ItemList[i] });
            //    else typesList[ItemList[i].pwd._type].Add(ItemList[i]);
            //    //WriteToChat($"{i+1}: 0x{ItemList[i].a0.a0.a0.id:X8}: {ItemList[i].pwd._type} {ItemList[i].pwd._name}");

            //}
            //foreach (var type in typesList.OrderBy(i => i.Key)) {
            //    WriteToChat($"[0x{(int)type.Key:X8}] {type.Key} ({type.Value.Count})");
            //    type.Value.Sort((a, b) => a.pwd._name.ToString().CompareTo(b.pwd._name.ToString()));
            //    foreach (var item in type.Value) {
            //        WriteToChat($"    0x{item.a0.a0.a0.id:X8}: {item.pwd._name} (phy:{(int)item._phys_obj:X8})({(item.pwd)})");
            //    }
            //}

            //WriteToChat($"weenie count {ItemList.Count} your id {*CPhysicsPart.player_iid:X8}");

            //WriteToChat($"your pwd: {CObjectMaint.GetWeenieObject(*CPhysicsPart.player_iid)->pwd}");
            //WriteToChat($"your qualities: {*CObjectMaint.GetWeenieObject(*CPhysicsPart.player_iid)->m_pQualities}");
        }
        #endregion
        #region /ub properties
        [Summary("(TODO) Open Weenie Properties panel")]
        [Usage("/ub properties")]
        [CommandPattern("properties", @"^$", false)]
        public unsafe void DoProperties(string _, System.Text.RegularExpressions.Match _2) {
            // EnablePanel();
            var ItemList = CObjectMaint.Weenie_object_table.GetWeenieList();
            ItemList.Sort((b, a) => a.pwd._type.CompareTo(b.pwd._type));
            var typesList = new System.Collections.Generic.Dictionary<ITEM_TYPE, System.Collections.Generic.List<ACCWeenieObject>>();
            for (int i = 0; i < ItemList.Count; i++) {
                if (!typesList.ContainsKey(ItemList[i].pwd._type)) typesList.Add(ItemList[i].pwd._type, new System.Collections.Generic.List<ACCWeenieObject>() { ItemList[i] });
                else typesList[ItemList[i].pwd._type].Add(ItemList[i]);
                //WriteToChat($"{i+1}: 0x{ItemList[i].a0.a0.a0.id:X8}: {ItemList[i].pwd._type} {ItemList[i].pwd._name}");

            }
            foreach (var type in typesList.OrderBy(i => i.Key)) {
                WriteToChat($"[0x{(int)type.Key:X8}] {type.Key} ({type.Value.Count})");
                type.Value.Sort((a, b) => a.pwd._name.ToString().CompareTo(b.pwd._name.ToString()));
                foreach (var item in type.Value) {
                    WriteToChat($"    0x{item.a0.a0.a0.id:X8}: {item.pwd._name} (phy:{(int)item._phys_obj:X8})({(item.pwd)})");
                }
            }

            WriteToChat($"weenie count {ItemList.Count} your id {*CPhysicsPart.player_iid:X8}");

            //WriteToChat($"your pwd: {CObjectMaint.GetWeenieObject(*CPhysicsPart.player_iid)->pwd}");
            //WriteToChat($"your qualities: {*CObjectMaint.GetWeenieObject(*CPhysicsPart.player_iid)->m_pQualities}");
        }
        #endregion
        #endregion
        #region Initialization
        public Qualities(UtilityBeltPlugin ub, string name) : base(ub, name) { }
        public override void Init() {
            base.Init();
        }
        #endregion
        #region Overall Enable/Disable
        public unsafe void EnablePanel() {
            Hud_Show();
        }
        public void DisablePanel() {
            Hud_Hide();
        }
        #endregion
        #region Hud Show/Hide
        internal void Hud_Show() {
            Hud_Hide();



            hud = UBService.Views.HudManager.CreateHud("Weenie Qualities");
            hud.ShowInBar = false;
            hud.Render += Hud_Render;
            hud.WindowSettings |= ImGuiWindowFlags.AlwaysAutoResize;
            hud.WindowSettings |= ImGuiWindowFlags.NoResize;
        }
        public void Hud_Hide() {
            if (hud != null) {
                hud.Render -= Hud_Render;
                hud.Dispose();
                hud = null;
            }
        }
        #endregion
        #region Hud Events
        private unsafe void Hud_Render(object sender, EventArgs e) {
            //ImGui.Combo()
            //    if (ImGui.Button("Reset", new Vector2(100, 20))) {
            //        ResetMeter();
            //    }
            //    ImGui.SameLine();
            //    if (ImGui.Button("/say", new Vector2(50, 20))) {
            //        AC1Legacy.PStringBase<char> text = Gloat();
            //        CM_Communication.Event_Talk(&text);
            //    }
        }

        #endregion
        #region IDisposable Support
        protected override void Dispose(bool disposing) {
            if (!disposedValue) {
                if (disposing) {
                    DisablePanel();
                }
                disposedValue = true;
            }
        }
        #endregion

    }


}

