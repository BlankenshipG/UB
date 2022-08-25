using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using UtilityBelt.Lib.Settings;
using VirindiViewService;
using VirindiViewService.Controls;
using UBLoader.Lib.Settings;
using UtilityBelt.Tools;
using Decal.Filters;

namespace UtilityBelt.Views {

    public class HudComponentEditor : IDisposable {
        public VirindiViewService.ViewProperties properties;
        public VirindiViewService.ControlGroup controls;
        public VirindiViewService.HudView view;
        bool disposed = false;

        private HudList ChildList;
        private HudFixedLayout SettingsFormLayout;
        private HudCombo ComponentType;
        private HudStaticText BodyLabel;
        private HudTextBox BodyValue;
        private HudTextBox FriendlyName;
        private HudButton Cancel;
        private HudButton AddOrUpdate;
        private HudButton Duplicate;
        private HudButton ClearAll;

        private MainView mainView;
        private int selectedIndex = -1;
        private SettingsForm form;
        private ISetting Setting;
        private ObservableCollection<IHudComponent> Collection;

        //Used for combo of unique component types. Could sort before .Distinct by length, but easy enough to handle that in the order of the enum
        private HudComponentType[] uniqueTypes = ((HudComponentType[])Enum.GetValues(typeof(HudComponentType))).Distinct().ToArray();

        public HudComponentEditor(MainView mainView, ISetting setting) {
            this.mainView = mainView;
            Setting = setting;
            Collection = setting.GetValue() as ObservableCollection<IHudComponent>;

            VirindiViewService.XMLParsers.Decal3XMLParser parser = new VirindiViewService.XMLParsers.Decal3XMLParser();
            parser.ParseFromResource("UtilityBelt.Views.HudComponentEditor.xml", out properties, out controls);

            view = new VirindiViewService.HudView(properties, controls);

            view.Title = $"Editing HudComponent {Setting.Name}";

            int x = (mainView.view.Location.X + (mainView.view.Width / 2)) - (view.Width / 2);
            int y = (mainView.view.Location.Y + (mainView.view.Height / 2)) - (view.Height / 2);

            view.Location = new System.Drawing.Point(x, y);

            view.ForcedZOrder = 9999;
            view.Visible = true;

            ChildList = (HudList)view["ChildList"];
            SettingsFormLayout = (HudFixedLayout)view["SettingsForm"];

            ComponentType = (HudCombo)view["ComponentType"];
            BodyLabel = (HudStaticText)view["BodyLabel"];
            BodyValue = (HudTextBox)view["BodyValue"];
            FriendlyName = (HudTextBox)view["FriendlyName"];

            Cancel = (HudButton)view["Cancel"];
            AddOrUpdate = (HudButton)view["AddOrUpdate"];
            Duplicate = (HudButton)view["Duplicate"];
            ClearAll = (HudButton)view["ClearAll"];


            for (var i = 0; i < uniqueTypes.Length; i++)
                ComponentType.AddItem(uniqueTypes[i].ToString(), uniqueTypes[i]);

            Cancel.Visible = false;

            Cancel.Hit += Cancel_Hit;
            AddOrUpdate.Hit += AddOrUpdate_Hit;
            Duplicate.Hit += Duplicate_Hit;
            ClearAll.Hit += ClearAll_Hit;
            ChildList.Click += ChildList_Click;

            view.VisibleChanged += View_VisibleChanged;
            Redraw();
        }

        private void View_VisibleChanged(object sender, EventArgs e) {
            Dispose();
        }

        private void ChildList_Click(object sender, int row, int col) {
            try {
                switch (col) {
                    case 0 or 1: // name / body
                        if (selectedIndex != -1) {
                            ((HudStaticText)((HudList.HudListRowAccessor)ChildList[selectedIndex])[0]).TextColor = view.Theme.GetColor("ListText");
                            ((HudStaticText)((HudList.HudListRowAccessor)ChildList[selectedIndex])[1]).TextColor = view.Theme.GetColor("ListText");
                        }

                        selectedIndex = row;
                        ((HudStaticText)((HudList.HudListRowAccessor)ChildList[selectedIndex])[0]).TextColor = Color.Red;
                        ((HudStaticText)((HudList.HudListRowAccessor)ChildList[selectedIndex])[1]).TextColor = Color.Red;
                        form.SetValue(((HudStaticText)((HudList.HudListRowAccessor)ChildList[selectedIndex])[0]).Text);
                        form.SetValue(((HudStaticText)((HudList.HudListRowAccessor)ChildList[selectedIndex])[1]).Text);

                        AddOrUpdate.Text = "Update";
                        Cancel.Visible = true;
                        Duplicate.Visible = true;

                        if (selectedIndex >= 0 && selectedIndex < Collection.Count) {
                            BodyValue.Text = Collection[selectedIndex].Body;
                            FriendlyName.Text = Collection[selectedIndex].FriendlyName;
                            ComponentType.Current = (int)Collection[selectedIndex].Type;
                        }
                        Redraw();
                        break;

                    case 2: // delete
                        Collection.RemoveAt(row);
                        ResetForm();
                        break;

                    case 3: // up
                        if (row > 0)
                            Collection.Move(row, row - 1);
                        ResetForm();
                        break;

                    case 4: // down
                        if (row < Collection.Count - 1)
                            Collection.Move(row, row + 1);
                        ResetForm();
                        break;

                    case 5: // visible
                        Collection[row].Visible = !Collection[row].Visible;
                        ResetForm();
                        break;

                    case 6: // enabled
                        Collection[row].Enabled = !Collection[row].Enabled;
                        ResetForm();
                        break;
                }
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void AddOrUpdate_Hit(object sender, EventArgs e) {
            try {
                var type = uniqueTypes[ComponentType.Current];
                var name = FriendlyName.Text;
                var body = BodyValue.Text;
                var header = IHudComponent.CreateHeader(type, name: name);

                if (!HudComponentFactory.TryParseFromString(type, header + body, out var component, silent: true)) {
                    Logger.WriteToChat($"Unable to create component:\n  Header: {header}\n    Body: {body}");
                    return;
                }

                if (selectedIndex != -1) {
                    Collection[selectedIndex]?.Dispose();
                    Collection.RemoveAt(selectedIndex);
                    Collection.Insert(selectedIndex, component);
                }
                else {
                    Collection.Add(component);
                }

                ResetForm();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Cancel_Hit(object sender, EventArgs e) {
            try {
                ResetForm();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void ClearAll_Hit(object sender, EventArgs e) {
            try {
                foreach (var comp in Collection) {
                    comp.Dispose();
                }
                Collection.Clear();
                ResetForm();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void Duplicate_Hit(object sender, EventArgs e) {
            try {
                if (selectedIndex != -1) {  //Check shouldn't be needed
                    if (HudComponentFactory.TryParseFromString(Collection[selectedIndex]?.ToString(), out var dupe, silent: true))
                        Collection.Insert(selectedIndex, dupe);
                }
                ResetForm();
            }
            catch (Exception ex) { Logger.LogException(ex); }
        }

        private void ResetForm() {
            Cancel.Visible = false;
            Duplicate.Visible = false;
            AddOrUpdate.Text = "Add";
            selectedIndex = -1;
            Redraw();
        }

        private void Redraw() {
            //Re-render?
            UtilityBeltPlugin.Instance.HudHost.RequestRender();

            var i = 0;
            var scrollPosition = ChildList.ScrollPosition;
            ChildList.ClearRows();

            if (form != null) {
                form.Dispose();
                form = null;
            }

            foreach (var child in Collection) {
                var row = ChildList.AddRow();

                if (selectedIndex == i) {
                    ((HudStaticText)row[0]).TextColor = Color.Red;
                    form = new SettingsForm(Setting, SettingsFormLayout, typeof(IHudComponent), Collection[selectedIndex]);
                }

                //((HudStaticText)row[0]).Text = child.ToString();
                ((HudStaticText)row[0]).Text = $"{child.FriendlyName}";
                ((HudStaticText)row[1]).Text = $"{child.Body}";
                ((HudPictureBox)row[2]).Image = 0x060011F8; // delete
                ((HudPictureBox)row[3]).Image = 100673788;  // up arrow
                ((HudPictureBox)row[4]).Image = 100673789;  // down arrow
                ((HudPictureBox)row[5]).Image = child.Visible ? 0x060011F9 : 0x060011FA; // green empty circle vs green plus
                ((HudPictureBox)row[6]).Image = child.Enabled ? 0x060011F9 : 0x06001122; // green empty circle vs green arm flexing

                i++;
            }
            ChildList.ScrollPosition = scrollPosition;

            if (form is null) {
                form = new SettingsForm(Setting, SettingsFormLayout, typeof(IHudComponent), "");
            }
        }

        public void Dispose() {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing) {
            if (!disposed) {
                if (disposing) {
                    view.VisibleChanged -= View_VisibleChanged;

                    if (view != null) view.Dispose();
                    if (Cancel != null) Cancel.Hit -= Cancel_Hit;
                    if (AddOrUpdate != null) AddOrUpdate.Hit += AddOrUpdate_Hit;
                    if (ChildList != null) ChildList.Click += ChildList_Click;
                }
                disposed = true;
            }
        }
    }
}
