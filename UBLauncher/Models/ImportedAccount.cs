using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UBLauncher.Models {
    public class ImportedAccount : DependencyObject {
        public int Id { get; set; }

        public bool ShouldImport { get; set; }

        public string Title {
            get {
                Characters.Sort((c1, c2) => {
                    return c1.Name.CompareTo(c2.Name);
                });
                var characters = string.Join(", ", Characters.Select(c => c.Name));
                return $"{FriendlyName} ({characters})";
            }
        }

        public string FriendlyName { get; set; } = "";

        public string Username { get; set; } = "";

        public string Password { get; set; } = "";

        public List<ImportedCharacter> Characters { get; set; } = new List<ImportedCharacter>();
    }
}
