using Caliburn.Micro;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Xml;
using UBLauncher.Lib;
using UBLauncher.Models;

namespace UBLauncher.ViewModels.Settings {
    class ServerBrowserViewModel : Screen {
        private readonly IWindowManager windowManager;
        public string ServerListXmlUrl = "https://gitlab.com/trevis/serverslist/-/raw/master/Servers.xml";

        public BindableCollection<RemoteServer> RemoteServers { get; set; } = new BindableCollection<RemoteServer>();

        private RemoteServer _selectedItem;

        public RemoteServer SelectedItem {
            get { return _selectedItem; }
            set {
                _selectedItem = value;
                NotifyOfPropertyChange(() => SelectedItem);
            }
        }

        private bool _isDownloading;
        public bool IsDownloading {
            get { return _isDownloading; }
            set {
                _isDownloading = value;
                NotifyOfPropertyChange(() => IsDownloading);
                NotifyOfPropertyChange(() => HasData);
            }
        }

        public bool HasData { get { return !IsDownloading && RemoteServers.Count > 0; } }

        public ServerBrowserViewModel(IWindowManager windowManager) {
            this.windowManager = windowManager;

            RefreshServers().AsResult();
        }

        async public Task ImportServer() {
            var server = new Server() {
                Name = SelectedItem.Name,
                Host = SelectedItem.Host,
                Port = SelectedItem.Port,
                ReadOnlyDat = true,
                ServerType = SelectedItem.ServerType,
                Guid = SelectedItem.Guid
            };

            var error = server.Validate();
            if (!string.IsNullOrEmpty(error)) {
                MessageBoxResult messageBoxResult = MessageBox.Show(error, "Cannot import server", MessageBoxButton.OK);
                return;
            }

            await Database.Servers.Add(server);
            NotifyOfPropertyChange(() => RemoteServers);
        }

        async private Task RefreshServers() {
            IsDownloading = true;

            await Task.Run(() => {
                try {
                    XmlDocument doc = new XmlDocument();
                    doc.Load(ServerListXmlUrl);

                    var parsedServers = new List<RemoteServer>();
                    var nodes = doc.DocumentElement.SelectNodes("/ArrayOfServerItem/ServerItem");

                    foreach (XmlNode el in nodes) {
                        try {
                            var guid = Guid.Parse(el.SelectSingleNode("id").InnerText);
                            var port = Int32.Parse(el.SelectSingleNode("server_port").InnerText);
                            var emu = ServerType.ACE;
                            if (el.SelectSingleNode("emu").InnerText.ToLower().Trim() != "ace")
                                emu = ServerType.GDLE;

                            var parsedServer = new RemoteServer() {
                                Name = el.SelectSingleNode("name").InnerText,
                                Description = el.SelectSingleNode("description").InnerText,
                                Guid = guid,
                                ServerType = emu,
                                Host = el.SelectSingleNode("server_host").InnerText,
                                Port = port,
                                WebsiteUrl = el.SelectSingleNode("website_url").InnerText,
                                DiscordUrl = el.SelectSingleNode("discord_url").InnerText
                            };

                            parsedServers.Add(parsedServer);
                        }
                        catch { }
                    }

                    parsedServers.Sort((a, b) => a.Name.ToLower().Trim().CompareTo(b.Name.ToLower().Trim()));
                    RemoteServers.AddRange(parsedServers);
                }
                catch (Exception ex) {
                    MessageBox.Show($"There was a problem loading the remote server list: {ex.Message}");
                }
                finally {
                    IsDownloading = false;
                }
            });

            return;
        }

        public void OnClose() {
        }
    }
}
