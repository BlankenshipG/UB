using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib.Models {
    class CharacterSkill {
        public int Id { get; set; }

        public TrainingType Training { get; set; }
        public int Base { get; set; }
    }
}
