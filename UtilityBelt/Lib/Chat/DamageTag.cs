using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Decal.Adapter;
using Decal.Adapter.Wrappers;

namespace UtilityBelt.Lib.Chat {
    class DamageTag {
        public D3DObj obj { get; set; }
        public DateTime time = DateTime.Now;
        public int position;
        public bool available;
        public float xoffset;
        public float yoffset;
        public float zoffset;
        public int damage;
        public int color;
    }
}
