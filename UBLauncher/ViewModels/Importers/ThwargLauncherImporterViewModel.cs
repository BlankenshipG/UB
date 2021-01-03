using Caliburn.Micro;
using Newtonsoft.Json.Linq;
using SQLiteNetExtensionsAsync.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;
using System.Xml;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Importers {
    class ThwargLauncherImporterViewModel : Screen {
        private bool _isLoading = true;
        public bool IsLoading {
            get { return _isLoading; }
            set { _isLoading = value; NotifyOfPropertyChange(() => IsLoading); }
        }

        private bool _hasError;
        public bool HasError {
            get { return _hasError; }
            set { _hasError = value; NotifyOfPropertyChange(() => HasError); }
        }

        private string _error = "";
        public string Error {
            get { return _error; }
            set { _error = value; NotifyOfPropertyChange(() => Error); }
        }
        private bool _isImporting = false;
        public bool CanImport {
            get { return !_isImporting; }
            set { _isImporting = !value; NotifyOfPropertyChange(() => CanImport); }
        }

        public BindableCollection<ImportedServer> Servers { get; set; }

        private Dictionary<string, string> accountLookup = new Dictionary<string, string>();
        private Dictionary<string, string> passwords = new Dictionary<string, string>();

        public ThwargLauncherImporterViewModel() {
            try {
                LoadAccountPasswords();
                LoadAllServers();

                foreach (ImportedServer server in Servers) {
                    foreach (ImportedAccount account in server.Accounts) {
                        account.SetValue(ItemHelper.ParentProperty, server);
                        if (account.Characters != null && account.Characters.Count > 0) {
                            ItemHelper.SetIsChecked(account, true);
                        }
                    }
                }
            }
            catch (Exception ex) {
                MessageBox.Show(ex.ToString());
            }
        }

        private void LoadAccountPasswords() {
            var thwargPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ThwargLauncher", "accounts.txt");
            var lines = File.ReadAllLines(thwargPath).Skip(2);

            foreach (var line in lines) {
                var parts = line.Split(',');
                var account = "";
                var password = "";
                foreach (var part in parts) {
                    var kvparts = part.Split('=');
                    if (kvparts[0] == "Name") {
                        account = kvparts[1];
                    }
                    if (kvparts[0] == "Password") {
                        password = kvparts[1];
                    }
                }
                if (!passwords.ContainsKey(account)) {
                    passwords.Add(account, password);
                    accountLookup.Add(account.ToLower(), account);
                }
            }
        }

        async public void Finish() {
            CanImport = false;

            var count = 0;
            var watch = new System.Diagnostics.Stopwatch();
            watch.Start();

            foreach (ImportedServer server in Servers) {
                if (ItemHelper.GetIsChecked(server) == false)
                    continue;

                server.ShouldImport = true;

                foreach (ImportedAccount account in server.Accounts) {
                    if (ItemHelper.GetIsChecked(account) == true) {
                        account.ShouldImport = true;
                    }
                }
            }

            var servers = new List<Server>();
            await Database.db.RunInTransactionAsync((d) => {
                foreach (var server in Servers) {
                    if (!server.ShouldImport)
                        continue;
                    var newServer = new Server() {
                        Host = server.Host,
                        Port = server.Port,
                        Name = server.Name,
                        Guid = server.Guid,
                        ServerType = server.ServerType
                    };
                    d.Insert(newServer);

                    var accounts = new List<Account>();
                    foreach (var a in server.Accounts) {
                        if (!a.ShouldImport)
                            continue;
                        var account = new Account() {
                            FriendlyName = a.FriendlyName,
                            Username = a.Username,
                            Password = a.Password,
                            ServerId = newServer.Id
                        };
                        d.Insert(account);
                        var characters = new List<Character>();
                        foreach (var c in a.Characters) {
                            var character = new Character() {
                                AccountId = account.Id,
                                CharacterId = c.CharacterId,
                                Name = c.Name
                            };
                            d.Insert(character);
                        }
                        count++;
                    }
                }
            });
            await Database.Initialize();
            watch.Stop();
            MessageBox.Show($"Added {count} accounts in {Math.Round((double)watch.ElapsedTicks/10000, 3)}ms");
            TryClose();
        }

        private void LoadAllServers() {
            var thwargPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ThwargLauncher", "Servers");
            var servers = new List<ImportedServer>();
            servers.AddRange(LoadServers(Path.Combine(thwargPath, "PublishedACEACServerList.xml")));
            servers.AddRange(LoadServers(Path.Combine(thwargPath, "PublishedGDLServerList.xml")));
            servers.AddRange(LoadServers(Path.Combine(thwargPath, "PublishedWildWestServerList.xml")));
            servers.AddRange(LoadServers(Path.Combine(thwargPath, "UserServerList.xml")));

            servers.Sort((a, b) => {
                if (a.ShouldImport && !b.ShouldImport)
                    return -1;
                if (!a.ShouldImport && b.ShouldImport)
                    return 1;
                return a.Name.ToLower().Trim().CompareTo(b.Name.ToLower().Trim());
            });
            Servers = new BindableCollection<ImportedServer>(servers.GroupBy(x => x.Name).Select(y => y.First()));
            NotifyOfPropertyChange(() => Servers);
        }

        private List<ImportedServer> LoadServers(string serverListXMLPath) {
            try {
                XmlDocument doc = new XmlDocument();
                doc.Load(serverListXMLPath);

                var parsedServers = new List<ImportedServer>();
                var nodes = doc.DocumentElement.SelectNodes("/ArrayOfServerItem/ServerItem");

                foreach (XmlNode el in nodes) {
                    Guid guid = new Guid();
                    try {
                        guid = Guid.Parse(el.SelectSingleNode("id").InnerText);
                    }
                    catch  {
                        //MessageBox.Show(el.SelectSingleNode("id").InnerText);
                    }

                    var emu = ServerType.ACE;
                    if (el.SelectSingleNode("emu").InnerText.ToLower().Trim() != "ace")
                        emu = ServerType.GDLE;

                    int port = 9000;
                    string host = "";

                    if (el.SelectSingleNode("connect_string") != null) {
                        var connectStringParts = el.SelectSingleNode("connect_string").InnerText.Split(':');
                        port = Int32.Parse(connectStringParts[1]);
                        host = connectStringParts[0];
                    }
                    else {
                        port = Int32.Parse(el.SelectSingleNode("server_port").InnerText);
                        host = el.SelectSingleNode("server_host").InnerText;
                    }
                    var parsedServer = new ImportedServer() {
                        Name = el.SelectSingleNode("name").InnerText,
                        Description = el.SelectSingleNode("description").InnerText,
                        Guid = guid,
                        ServerType = emu,
                        Host = host,
                        Port = port
                    };

                    LoadAccounts(parsedServer);
                    parsedServers.Add(parsedServer);
                }
                return parsedServers;
            }
            catch (Exception ex) {
                MessageBox.Show($"There was a problem loading the server list: {ex.ToString()}");
            }
            finally {
                IsLoading = false;
            }

            return new List<ImportedServer>();
        }

        private void LoadAccounts(ImportedServer parsedServer) {
            var thwargPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ThwargLauncher", "characters");
            List<ImportedAccount> accounts = new List<ImportedAccount>();
            foreach (var file in Directory.GetFiles(thwargPath)) {
                var fileName = file.Replace(thwargPath, "").Replace(@"\", "");
                if (fileName.StartsWith($"characters_{parsedServer.Name}_")) {
                    var jsonData = File.ReadAllText(file);
                    var details = JObject.Parse(jsonData);
                    var root = details.First.First;

                    if (!accountLookup.ContainsKey(root["ZoneId"].ToString().ToLower())) {
                        //var accountss = string.Join(", ", passwords.Keys.ToList());
                        //MessageBox.Show($"Could not find password for: {root["ZoneId"].ToString()}\nKnown accounts: {accountss}");
                        continue;
                    }

                    var accountName = accountLookup[root["ZoneId"].ToString().ToLower()];
                    var account = new ImportedAccount() {
                        FriendlyName = accountName,
                        Username = accountName,
                        Password = passwords[accountName]
                    };
                    var characters = new List<ImportedCharacter>();

                    foreach (var token in root["CharacterList"].Children()) {
                        if (token["DeleteTimeout"].ToString() != "00:00:00")
                            continue;
                        characters.Add(new ImportedCharacter() {
                            Name = token["Name"].ToString(),
                            CharacterId = Int32.Parse(token["Id"].ToString())
                        });
                    }

                    if (characters.Count > 0) {
                        account.Characters = characters;
                        accounts.Add(account);
                        parsedServer.ActiveAccounts++;
                        parsedServer.ActiveCharacters += characters.Count;
                        parsedServer.ShouldImport = true;
                    }
                }
            }
            parsedServer.Accounts.AddRange(accounts);
        }
    }
}
