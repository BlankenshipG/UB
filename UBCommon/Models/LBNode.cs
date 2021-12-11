using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Lib.UtilityBelt.Lib;

namespace UBCommon.Models {
    [Serializable]
    public class LBNode {
        public enum NodeType : byte {
            Dungeon = 0x1,
            Landblock = 0x2,
            Portal = 0x3
        }

        public uint Id { get; set; }
        public uint Landcell { get; set; }
        public float LocalX { get; set; }
        public float LocalY { get; set; }
        public float LocalZ { get; set; }
        public NodeType Type { get; set; }
        public List<LBEdge> Edges { get; set; } = new List<LBEdge>();
        public string FriendlyName { get; set; } = "";
        public uint WeenieId { get; set; }

        public UseRequirements Requirements { get; set; }

        [NonSerialized]
        public List<LBNode> EdgeNodes;

        public Frame Frame { get => new Frame(Landcell, LocalX, LocalY, LocalZ); }

        public float DistanceTo(LBNode b) {
            if (Type == LBNode.NodeType.Portal)
                return 0;
            var cellSize = Type == LBNode.NodeType.Dungeon ? 10.0f : 24.0f;
            var ax = ACGeometry.LandblockToEW(Landcell >> 16 << 16, LocalX);
            var bx = ACGeometry.LandblockToEW(b.Landcell >> 16 << 16, b.LocalX);
            var ay = ACGeometry.LandblockToNS(Landcell >> 16 << 16, LocalY);
            var by = ACGeometry.LandblockToNS(b.Landcell >> 16 << 16, b.LocalY);
            var dist = (float)Math.Sqrt(Math.Pow(Math.Abs(ax - bx), 2) + Math.Pow(Math.Abs(ay - by), 2));
            //Program.Log($"Dist: {a.Landcell:X8}({a.Type}) -> {b.Landcell:X8}({b.Type}) is {dist} -- {ax},{ay}  {bx},{by}");

            return dist;
        }
    }
}
