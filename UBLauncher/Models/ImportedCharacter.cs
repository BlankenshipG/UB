using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UBLauncher.Models {
    public class ImportedCharacter : DependencyObject {
        public int Id { get; set; }

        public int CharacterId { get; set; }
        
        public string Name { get; set; }
    }
}
