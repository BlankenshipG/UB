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
            EnablePanel();
            //var qualities = &(*CPhysicsObj.player_object)->weenie_obj->m_pQualities->a0.a1;
            //for (int i = 0; i < (int)eChatTypes.eTextTypeTotalNumChannels; i++) {
            //    ClientSystem.AddTextToScroll($"{(eChatTypes)i}", (eChatTypes)i, 0, 0);
            //}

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
            hud = UBService.Views.HudManager.CreateHud("Player Qualities");
            hud.ShowInBar = false;
            hud.PreRender += Hud_PreRender;
            hud.Render += Hud_Render;
            //hud.WindowSettings |= ImGuiWindowFlags.AlwaysAutoResize;
            //hud.WindowSettings &= ~ImGuiWindowFlags.NoResize;
            //hud.WindowSettings |= ImGuiWindowFlags.NoResize;
        }
        public void Hud_Hide() {
            if (hud != null) {
                hud.PreRender -= Hud_PreRender;
                hud.Render -= Hud_Render;
                hud.Dispose();
                hud = null;
            }
        }
        #endregion
        #region Hud Events
        private void Hud_PreRender(object sender, EventArgs e) {
            try {
                //ImGui.SetNextWindowSize(new Vector2(510, -1));
                ImGui.SetNextWindowSizeConstraints(new Vector2(300, 200), new Vector2(800, 600));
            }
            catch (Exception ex) { UBLoader.FilterCore.LogException(ex); }
        }
        private unsafe void Hud_Render(object sender, EventArgs e) {
            if (ImGui.BeginTabBar("Player Qualities", ImGuiTabBarFlags.None)) {
                RenderGroup<STypeInt, int>("int");
                RenderGroup<STypeInt64, Int64>("int64");
                RenderGroup<STypeBool, bool>("bool");
                RenderGroup<STypeFloat, Double>("float");
                RenderGroup<STypeString, AC1Legacy.PStringBase<char>>("str");
                RenderGroup<STypeIID, UInt32>("iid");
                RenderGroup<STypeDID, UInt32>("did");
                RenderGroup<STypePosition, Position>("pos");
                ImGui.EndTabBar();
            }
        }

        private unsafe void RenderGroup<SType, RType>(string name) where SType : unmanaged where RType : unmanaged {
            int cnt = Enum.GetValues(typeof(SType)).Length;
            System.Collections.Generic.Dictionary<uint, object> qualities = (*CPhysicsObj.player_object)->weenie_obj->m_pQualities->a0.a1.GetDict<SType>();

            if (qualities == null) return;
            if (ImGui.BeginTabItem(name.ToUpper())) {

                ImGui.BeginGroup();
                //ImGui.BeginChild($"player {name}c", new Vector2(300, 200), true, ImGuiWindowFlags.None);
                if (ImGui.BeginTable($"player {name}s", 3, ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg | ImGuiTableFlags.NoPadOuterX | ImGuiTableFlags.Sortable | ImGuiTableFlags.NoPadInnerX)) {
                    RenderHeaderRow();
                    foreach (var r in qualities.OrderBy(key => key.Key)) {
                        uint k = r.Key;
                        if (typeof(RType) == typeof(uint))
                            RenderRow($"{k}", $"{*(SType*)&k}", $"0x{r.Value:X8}");
                        else if (typeof(RType) == typeof(Int64))
                            RenderRow($"{k}", $"{*(SType*)&k}", $"{r.Value:n0}");
                        else
                            RenderRow($"{k}", $"{*(SType*)&k}", $"{r.Value}");
                    }
                    ImGui.EndTable();
                }
                //ImGui.EndChild();
                ImGui.EndGroup();
                ImGui.EndTabItem();

            }
        }

        private void RenderHeaderRow() {
            ImGui.TableSetupColumn("id", ImGuiTableColumnFlags.WidthFixed, 50);
            ImGui.TableSetupColumn("name", ImGuiTableColumnFlags.WidthStretch, 150);
            ImGui.TableSetupColumn("value", ImGuiTableColumnFlags.WidthStretch, 400);
            ImGui.TableHeadersRow();
        }
        private void RenderRow(string a, string b, string c) {
            ImGui.TableNextRow(ImGuiTableRowFlags.None);
            ImGui.TableNextColumn();
            ImGui.Text(a);
            ImGui.TableNextColumn();
            ImGui.Text(b);
            ImGui.TableNextColumn();
            ImGui.Text(c);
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

