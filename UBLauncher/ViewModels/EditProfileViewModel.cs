using Caliburn.Micro;
using GongSolutions.Wpf.DragDrop;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using UBLauncher.Events;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels {
    class EditProfileViewModel : Caliburn.Micro.Screen, GongSolutions.Wpf.DragDrop.IDropTarget, IHandle<SelectCharactersEvent>, IHandle<SaveLoginCommandEvent>, IHandle<SaveJobEvent> {
        private string _windowTitle = "New Profile";
        private IWindowManager windowManager;
        private IEventAggregator eventAggregator;
        private readonly SimpleContainer container;

        public string WindowTitle {
            get { return _windowTitle; }
            set { _windowTitle = value; NotifyOfPropertyChange(() => WindowTitle); }
        }

        private Profile _profile = new Profile();
        public Profile Profile {
            get { return _profile; }
            set {
                _profile = value;
                Name = _profile.Name;
                UseCaptureACClientWindows = _profile.UseShouldEatClients;
                CaptureACClientWindows = _profile.ShouldEatClients;
                UseACClientPath = _profile.UseACClientPath;
                ACClientPath = _profile.ACClientPath;
                UseACClientPrefsPath = _profile.UseACClientPrefsPath;
                UseClientLaunchIntervalMilliseconds = _profile.UseClientLaunchIntervalMilliseconds;
                ClientLaunchIntervalMilliseconds = _profile.ClientLaunchIntervalMilliseconds;
                UseClientRelaunchDelayMilliseconds = _profile.UseClientRelaunchDelayMilliseconds;
                ClientRelaunchDelayMilliseconds = _profile.ClientRelaunchDelayMilliseconds;
                LoginCommands.Clear();
                LoginCommands.AddRange(_profile.LoginCommands);
                ProfileCharacters.Clear();
                ProfileCharacters.AddRange(_profile.ProfileCharacters);
                DecalPlugins.Clear();
                DecalPlugins.AddRange(_profile.DecalPlugins);
                DecalNetworkFilters.Clear();
                DecalNetworkFilters.AddRange(_profile.DecalNetworkFilters);
                Jobs.Clear();
                Jobs.AddRange(_profile.Jobs);

                SetupDecalPlugins();

                WindowTitle = "Edit Profile";
                NotifyOfPropertyChange(() => Profile);
            }
        }

        public BindableCollection<ProfileCharacter> ProfileCharacters { get; set; } = new BindableCollection<ProfileCharacter>();
        public BindableCollection<Job> Jobs { get; set; } = new BindableCollection<Job>();
        public BindableCollection<LoginCommand> LoginCommands { get; private set; } = new BindableCollection<LoginCommand>();
        public BindableCollection<DecalPlugin> DecalPlugins { get; private set; } = new BindableCollection<DecalPlugin>();
        public BindableCollection<DecalNetworkFilter> DecalNetworkFilters { get; private set; } = new BindableCollection<DecalNetworkFilter>();

        private string _name = "New Profile";
        public string Name {
            get { return _name; }
            set { _name = value; NotifyOfPropertyChange(() => Name); }
        }

        #region profile settings
        private bool _useACClientPath = false;
        public bool UseACClientPath {
            get { return _useACClientPath; }
            set {
                _useACClientPath = value;
                NotifyOfPropertyChange(() => UseACClientPath);
                NotifyOfPropertyChange(() => ACClientPath);
            }
        }

        private string _acClientPath = Database.Settings.ACClientPath;
        public string ACClientPath {
            get {
                if (UseACClientPath)
                    return _acClientPath;
                else
                    return Database.Settings.ACClientPath;
            }
            set {
                _acClientPath = value;
                NotifyOfPropertyChange(() => ACClientPath);
            }
        }

        private bool _useACClientPrefsPath = false;
        public bool UseACClientPrefsPath {
            get { return _useACClientPrefsPath; }
            set {
                _useACClientPrefsPath = value;
                NotifyOfPropertyChange(() => UseACClientPrefsPath);
                NotifyOfPropertyChange(() => ACClientPrefsPath);
            }
        }

        private string _acClientPrefsPath = Database.Settings.ACClientPrefsPath;
        public string ACClientPrefsPath {
            get {
                if (UseACClientPrefsPath)
                    return _acClientPrefsPath;
                else
                    return Database.Settings.ACClientPrefsPath;
            }
            set {
                _acClientPrefsPath = value;
                NotifyOfPropertyChange(() => ACClientPrefsPath);
            }
        }

        private bool _useCaptureACClientWindows = false;
        public bool UseCaptureACClientWindows {
            get { return _useCaptureACClientWindows; }
            set {
                _useCaptureACClientWindows = value;
                NotifyOfPropertyChange(() => UseCaptureACClientWindows);
                NotifyOfPropertyChange(() => CaptureACClientWindows);
            }
        }
        private bool _captureACClientWindows = Database.Settings.ShouldEatClients;
        public bool CaptureACClientWindows {
            get {
                if (UseCaptureACClientWindows)
                    return _captureACClientWindows;
                else
                    return Database.Settings.ShouldEatClients;
            }
            set {
                _captureACClientWindows = value;
                NotifyOfPropertyChange(() => CaptureACClientWindows);
            }
        }

        private bool _useClientRelaunchDelayMilliseconds = false;
        public bool UseClientRelaunchDelayMilliseconds {
            get { return _useClientRelaunchDelayMilliseconds; }
            set {
                _useClientRelaunchDelayMilliseconds = value;
                NotifyOfPropertyChange(() => UseClientRelaunchDelayMilliseconds);
                NotifyOfPropertyChange(() => ClientRelaunchDelayMilliseconds);
            }
        }
        private int _clientRelaunchDelayMilliseconds = Database.Settings.ClientRelaunchDelayMilliseconds;
        public int ClientRelaunchDelayMilliseconds {
            get {
                if (UseClientRelaunchDelayMilliseconds)
                    return _clientRelaunchDelayMilliseconds;
                else
                    return Database.Settings.ClientRelaunchDelayMilliseconds;
            }
            set {
                _clientRelaunchDelayMilliseconds = value;
                NotifyOfPropertyChange(() => ClientRelaunchDelayMilliseconds);
            }
        }

        private bool _useClientLaunchIntervalMilliseconds = false;
        public bool UseClientLaunchIntervalMilliseconds {
            get { return _useClientLaunchIntervalMilliseconds; }
            set {
                _useClientLaunchIntervalMilliseconds = value;
                NotifyOfPropertyChange(() => UseClientLaunchIntervalMilliseconds);
                NotifyOfPropertyChange(() => ClientLaunchIntervalMilliseconds);
            }
        }
        private int _clientLaunchIntervalMilliseconds = Database.Settings.ClientLaunchIntervalMilliseconds;
        public int ClientLaunchIntervalMilliseconds {
            get {
                if (UseClientLaunchIntervalMilliseconds)
                    return _clientLaunchIntervalMilliseconds;
                else
                    return Database.Settings.ClientLaunchIntervalMilliseconds;
            }
            set {
                _clientLaunchIntervalMilliseconds = value;
                NotifyOfPropertyChange(() => ClientLaunchIntervalMilliseconds);
            }
        }
        #endregion

        public EditProfileViewModel(IWindowManager windowManager, IEventAggregator eventAggregator, SimpleContainer container) {
            this.windowManager = windowManager;
            this.eventAggregator = eventAggregator;
            this.container = container;
        }

        protected override void OnActivate() {
            eventAggregator.Subscribe(this);
            SetupDecalPlugins();

            base.OnActivate();
        }

        protected override void OnDeactivate(bool close) {
            eventAggregator.Unsubscribe(this);
            base.OnDeactivate(close);
        }

        private void SetupDecalPlugins() {
            var existingPluginBlacklistNames = DecalPlugins.Select(dp => dp.Name);
            foreach (var decalPlugin in DecalHelpers.GetPlugins()) {
                if (!existingPluginBlacklistNames.Contains(decalPlugin.Name)) {
                    DecalPlugins.Add(decalPlugin);
                }
            }

            var existingFilterBlacklistNames = DecalNetworkFilters.Select(dnf => dnf.Name);
            foreach (var decalFilter in DecalHelpers.GetNetworkFilters()) {
                if (!existingFilterBlacklistNames.Contains(decalFilter.Name)) {
                    DecalNetworkFilters.Add(decalFilter);
                }
            }

            NotifyOfPropertyChange(() => DecalPlugins);
            NotifyOfPropertyChange(() => DecalNetworkFilters);
        }

        public void ManageCharacters() {
            var model = container.GetInstance<SelectCharactersViewModel>();
            model.ExistingCharacters = ProfileCharacters.Select(pc => pc.Character).ToList();
            model.WindowTitle = $"Managing characters for profile: {Profile.Name}";
            
            windowManager.ShowDialog(model);
        }

        void GongSolutions.Wpf.DragDrop.IDropTarget.DragOver(IDropInfo dropInfo) {
            dropInfo.DropTargetAdorner = DropTargetAdorners.Insert;
            dropInfo.Effects = System.Windows.DragDropEffects.All;
        }

        void GongSolutions.Wpf.DragDrop.IDropTarget.Drop(IDropInfo dropInfo) {
            if (dropInfo.Data is LoginCommand) {
                LoginCommand sourceItem = null;

                sourceItem = dropInfo.Data as LoginCommand;

                if (sourceItem == null)
                    return;

                var currentPos = LoginCommands.IndexOf(sourceItem);
                LoginCommands.Remove(sourceItem);
                LoginCommands.Insert(currentPos < dropInfo.InsertIndex ? dropInfo.InsertIndex - 1 : dropInfo.InsertIndex, sourceItem);
                UpdateLoginCommandOrder();
            }
            if (dropInfo.Data is Job) {
                Job sourceItem = null;

                sourceItem = dropInfo.Data as Job;

                if (sourceItem == null)
                    return;

                var currentPos = Jobs.IndexOf(sourceItem);
                Jobs.Remove(sourceItem);
                Jobs.Insert(currentPos < dropInfo.InsertIndex ? dropInfo.InsertIndex - 1 : dropInfo.InsertIndex, sourceItem);
                UpdateJobOrder();
            }
        }

        #region Jobs
        public void NewJob() {
            var model = container.GetInstance<Forms.JobFormViewModel>();
            model.WindowTitle = $"Managing job for profile: {Profile.Name}";
            windowManager.ShowDialog(model);
        }

        public void EditJob(Job job) {
            var model = container.GetInstance<Forms.JobFormViewModel>();
            model.Job = job;
            windowManager.ShowDialog(model);
        }

        public void RemoveJob(Job job) {
            var title = "Delete Confirmation";
            var text = $"Are you sure you want to delete the job {job.Name}?";
            MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                Jobs.Remove(job);
            }
        }

        private void UpdateJobOrder() {
            for (var i = 0; i < Jobs.Count; i++) {
                Jobs[i].Order = i;
            }
        }
        #endregion

        #region LoginCommands
        public void NewLoginCommand() {
            var model = container.GetInstance<Forms.LoginCommandFormViewModel>();
            windowManager.ShowDialog(model);
        }

        public void EditLoginCommand(LoginCommand loginCommand) {
            var model = container.GetInstance<Forms.LoginCommandFormViewModel>();
            model.LoginCommand = loginCommand;
            windowManager.ShowDialog(model);
        }

        public void RemoveLoginCommand(LoginCommand loginCommand) {
            var title = "Delete Confirmation";
            var text = $"Are you sure you want to delete the login command {loginCommand.Command}?";
            MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(text, title, MessageBoxButton.YesNo);
            if (messageBoxResult == MessageBoxResult.Yes) {
                LoginCommands.Remove(loginCommand);
            }
        }

        private void UpdateLoginCommandOrder() {
            for (var i = 0; i < LoginCommands.Count; i++) {
                LoginCommands[i].Order = i;
            }
        }
        #endregion

        #region Event Handlers
        public void Handle(SelectCharactersEvent message) {
            var pcChars = ProfileCharacters.Select(c => c.Character);
            foreach (var pc in message.Characters) {
                if (!pcChars.Contains(pc)) {
                    ProfileCharacters.Add(new ProfileCharacter() {
                        Enabled = true,
                        ProfileId = Profile.Id,
                        Character = pc,
                        CharacterId = pc.Id
                    });
                }
            }

            var profileCharacters = ProfileCharacters.ToArray();
            foreach (var pc in profileCharacters) {
                if (!message.Characters.Contains(pc.Character)) {
                    ProfileCharacters.Remove(pc);
                }
            }

            NotifyOfPropertyChange(() => ProfileCharacters);
        }

        public void Handle(SaveLoginCommandEvent message) {
            if (!LoginCommands.Contains(message.LoginCommand))
                LoginCommands.Add(message.LoginCommand);
        }

        public void Handle(SaveJobEvent message) {
            if (!Jobs.Contains(message.Job))
                Jobs.Add(message.Job);
        }
        #endregion

        public void BrowseACClientPath() {
            OpenFileDialog openFileDialog = new OpenFileDialog() {
                FileName = Path.GetFileName(ACClientPath),
                InitialDirectory = Path.GetDirectoryName(ACClientPath)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ACClientPath = openFileDialog.FileName;

            openFileDialog.Dispose();
        }

        public void BrowseACClientPrefsPath() {
            OpenFileDialog openFileDialog = new OpenFileDialog() {
                FileName = Path.GetFileName(ACClientPrefsPath),
                InitialDirectory = Path.GetDirectoryName(ACClientPrefsPath)
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK)
                ACClientPrefsPath = openFileDialog.FileName;

            openFileDialog.Dispose();
        }

        public async void Save() {
            Profile.Name = Name;
            Profile.UseACClientPath = UseACClientPath;
            Profile.ACClientPath = ACClientPath;
            Profile.UseACClientPrefsPath = UseACClientPrefsPath;
            Profile.ACClientPrefsPath = ACClientPrefsPath;
            Profile.UseShouldEatClients = UseCaptureACClientWindows;
            Profile.ShouldEatClients = CaptureACClientWindows;
            Profile.UseClientLaunchIntervalMilliseconds = UseClientLaunchIntervalMilliseconds;
            Profile.ClientLaunchIntervalMilliseconds = ClientLaunchIntervalMilliseconds;
            Profile.UseClientRelaunchDelayMilliseconds = UseClientRelaunchDelayMilliseconds;
            Profile.ClientRelaunchDelayMilliseconds = ClientRelaunchDelayMilliseconds;

            var error = Profile.Validate();
            if (!string.IsNullOrEmpty(error)) {
                var title = "Validation Error";
                MessageBoxResult messageBoxResult = System.Windows.MessageBox.Show(error, title, MessageBoxButton.OK);
                return;
            }

            await Database.Profiles.Upsert(Profile);

            foreach (var plugin in DecalPlugins.ToArray()) {
                if (Profile.DecalPlugins.Contains(plugin) && !plugin.Blacklisted && plugin.Id != 0)
                    await Database.DecalPlugins.Remove(plugin);
                else if (!Profile.DecalPlugins.Contains(plugin) && plugin.Blacklisted) {
                    plugin.ProfileId = Profile.Id;
                    await Database.DecalPlugins.Upsert(plugin);
                }
            }

            foreach (var filter in DecalNetworkFilters.ToArray()) {
                if (Profile.DecalNetworkFilters.Contains(filter) && !filter.Blacklisted && filter.Id != 0)
                    await Database.DecalNetworkFilters.Remove(filter);
                else if (!Profile.DecalNetworkFilters.Contains(filter) && filter.Blacklisted) {
                    filter.ProfileId = Profile.Id;
                    await Database.DecalNetworkFilters.Upsert(filter);
                }
            }

            foreach (var loginCommand in Profile.LoginCommands.ToArray()) {
                if (!LoginCommands.Contains(loginCommand))
                    await Database.LoginCommands.Remove(loginCommand);
            }
            foreach (var loginCommand in LoginCommands.ToArray()) {
                loginCommand.ProfileId = Profile.Id;
                await Database.LoginCommands.Upsert(loginCommand);
            }

            foreach (var profileCharacter in Profile.ProfileCharacters.ToArray()) {
                if (!ProfileCharacters.Contains(profileCharacter))
                    await Database.ProfileCharacters.Remove(profileCharacter);
            }
            foreach (var profileCharacter in ProfileCharacters.ToArray()) {
                profileCharacter.ProfileId = Profile.Id;
                await Database.ProfileCharacters.Upsert(profileCharacter);
            }

            foreach (var job in Profile.Jobs.ToArray()) {
                if (!Jobs.Contains(job))
                    await Database.Jobs.Remove(job);
            }
            foreach (var job in Jobs.ToArray()) {
                job.ProfileId = Profile.Id;
                await Database.Jobs.Upsert(job);
            }

            TryClose();
        }
    }
}
