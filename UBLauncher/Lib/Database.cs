using SQLite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UBLauncher.Models;
using SQLiteNetExtensionsAsync.Extensions;
using System.Reflection;
using UBLauncher.Models.LoginRules;
using System.Windows;
using Caliburn.Micro;
using System.Collections.Specialized;
using UBLauncher.Collections;

namespace UBLauncher.Lib {
    public static class Database {
        private static readonly string databasePath;
        internal static SQLiteAsyncConnection db;

        public static bool IsLoading { get; private set; }
        public static Settings Settings { get; set; }

        internal static ServersCollection Servers { get; private set; }
        internal static AccountsCollection Accounts { get; private set; }
        internal static CharactersCollection Characters { get; private set; }
        internal static LoginCommandsCollection LoginCommands { get; private set; }
        internal static ProfilesCollection Profiles { get; private set; }
        internal static ProfileCharactersCollection ProfileCharacters { get; private set; }
        internal static JobsCollection Jobs { get; private set; }
        internal static DecalPluginsCollection DecalPlugins { get; private set; }
        internal static DecalNetworkFiltersCollection DecalNetworkFilters { get; private set; }

        static Database() {
            // TODO: app.config db path
            databasePath = Path.Combine(Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath), "ublauncher.db");
        }

        async public static Task<CreateTablesResult> Initialize() {
            if (db == null)
                db = new SQLiteAsyncConnection(databasePath);

            await db.EnableWriteAheadLoggingAsync();

            var t = await db.CreateTablesAsync(CreateFlags.None,
                typeof(Settings),
                typeof(LoginCommand),
                typeof(Server),
                typeof(Account),
                typeof(Character),
                typeof(Profile),
                typeof(ProfileCharacter),
                typeof(Job),
                typeof(DecalPlugin),
                typeof(DecalNetworkFilter)
            );

            await InitializeSettings();
            //LoadDecalPlugins();
            await LoadData();

            return t;
        }

        private static async Task LoadData() {
            IsLoading = true;

            LoginCommands = new LoginCommandsCollection();
            Servers = new ServersCollection();
            Accounts = new AccountsCollection();
            Characters = new CharactersCollection();
            Profiles = new ProfilesCollection();
            ProfileCharacters = new ProfileCharactersCollection();
            Jobs = new JobsCollection();
            DecalPlugins = new DecalPluginsCollection();
            DecalNetworkFilters = new DecalNetworkFiltersCollection();

            await LoginCommands.Load();
            await Servers.Load();
            await Accounts.Load();
            await Characters.Load();
            await Profiles.Load();
            await ProfileCharacters.Load();
            await Jobs.Load();
            await DecalPlugins.Load();
            await DecalNetworkFilters.Load();

            IsLoading = false;
        }

        async private static Task InitializeSettings() {
            try {
                var count = await db.Table<Settings>().Where(s => s.Id == 1).CountAsync();

                if (count == 0) {
                    var defaultSettings = new Settings();
                    await db.InsertAsync(defaultSettings);
                }

                Settings = await db.Table<Settings>().Where(s => s.Id == 1).Take(1).FirstAsync();
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }

        public static void Sort<T>(this ObservableCollection<T> collection, Comparison<T> comparison) {
            var sortableList = new List<T>(collection);
            sortableList.Sort(comparison);

            for (int i = 0; i < sortableList.Count; i++) {
                collection.Move(collection.IndexOf(sortableList[i]), i);
            }
        }

        #region Settings
        async internal static Task SaveSettings() {
            await db.UpdateAsync(Settings);
        }
        #endregion //Settings

        #region Decal Plugins
        //private static void LoadDecalPlugins() {
        //    DecalPlugins = new ObservableCollection<DecalPlugin>(DecalHelpers.GetPlugins());
        //    DecalNetworkFilters = new ObservableCollection<DecalNetworkFilter>(DecalHelpers.GetNetworkFilters());
        //}
        #endregion
    }
}
