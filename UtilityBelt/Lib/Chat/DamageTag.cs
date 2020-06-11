using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Decal.Adapter;
using Decal.Adapter.Wrappers;

namespace UtilityBelt.Lib.Chat {
    class DamageTag {
        public D3DObj tag { get; set; }
        public DateTime time = DateTime.Now;
        public int position;
        public int damage;
        public int color;
    }
}
