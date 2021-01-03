using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using UBLauncher.Models;

namespace UBLauncher.Lib {
    class DecalHelpers {
        public static string DecalRegistryKey = "SOFTWARE\\Decal";

        public static string GetDecalLocation() {
            try {
                RegistryKey sk1 = Registry.LocalMachine.OpenSubKey(DecalRegistryKey + "\\Agent");
                if (sk1 == null) {
                    throw new Exception("Decal registry key not found: " + DecalRegistryKey);
                }

                string decalInjectionFile = (string)sk1.GetValue("AgentPath", "");
                if (string.IsNullOrEmpty(decalInjectionFile)) { throw new Exception("Decal AgentPath"); }

                decalInjectionFile += "Inject.dll";

                if (decalInjectionFile.Length > 5 && File.Exists(decalInjectionFile)) {
                    return decalInjectionFile;
                }
            }
            catch (Exception exc) {
                throw new Exception("No Decal in registry: " + exc.Message);
            }

            return "NoDecal";
        }

        public static List<DecalPlugin> GetPlugins() {
            var plugins = new List<DecalPlugin>();
            RegistryKey pluginKeys = Registry.LocalMachine.OpenSubKey(DecalRegistryKey + "\\Plugins");
            if (pluginKeys == null)
                return plugins;

            foreach (string pluginGuid in pluginKeys.GetSubKeyNames()) {
                var subKey = Registry.LocalMachine.OpenSubKey($"{DecalRegistryKey}\\Plugins\\{pluginGuid}");
                if (subKey == null)
                    continue;

                var name = subKey.GetValue($"");
                if (name == null)
                    continue;

                var dp = new DecalPlugin() {
                    Name = name.ToString(),
                    Guid = pluginGuid
                };
                plugins.Add(dp);
            }

            plugins.Sort((p1, p2) => p1.Name.CompareTo(p2.Name));

            return plugins;
        }

        public static List<DecalNetworkFilter> GetNetworkFilters() {
            var plugins = new List<DecalNetworkFilter>();
            RegistryKey filterKeys = Registry.LocalMachine.OpenSubKey(DecalRegistryKey + "\\NetworkFilters");
            if (filterKeys == null)
                return plugins;

            foreach (string pluginGuid in filterKeys.GetSubKeyNames()) {
                var subKey = Registry.LocalMachine.OpenSubKey($"{DecalRegistryKey}\\NetworkFilters\\{pluginGuid}");
                if (subKey == null)
                    continue;

                var name = subKey.GetValue($"");
                if (name == null)
                    continue;

                var dp = new DecalNetworkFilter() {
                    Name = name.ToString(),
                    Guid = pluginGuid
                };
                plugins.Add(dp);
            }

            plugins.Sort((p1, p2) => p1.Name.CompareTo(p2.Name));

            return plugins;
        }
    }
}
