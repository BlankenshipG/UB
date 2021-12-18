using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UBCommon.Lib.UtilityBelt.Lib;

namespace UBCommon.Models {
    [Serializable]
    public class Frame {
        public uint Landblock { get; set; }
        public float LocalX { get; set; }
        public float LocalY { get; set; }
        public float LocalZ { get; set; }

        public float NS { get => ACGeometry.LandblockToNS(Landblock, LocalY); }
        public float EW { get => ACGeometry.LandblockToEW(Landblock, LocalY); }
        public float WorldZ { get => LocalZ / 240.0f; }

        public Frame() {
        
        }

        public Frame(uint landblock, float x, float y, float z) {
            Landblock = landblock;
            LocalX = x;
            LocalY = y;
            LocalZ = z;
        }

        public bool Serialize(BinaryWriter writer) {
            writer.Write(Landblock);
            writer.Write(LocalX);
            writer.Write(LocalY);
            writer.Write(LocalZ);

            return true;
        }

        public bool Deserialize(BinaryReader reader) {
            Landblock = reader.ReadUInt32();
            LocalX = reader.ReadSingle();
            LocalY = reader.ReadSingle();
            LocalZ = reader.ReadSingle();

            return true;
        }

        public double HeadingTo(Frame target) {
            var deltaY = target.NS - NS;
            var deltaX = target.EW - EW;
            return (360 - (Math.Atan2(deltaY, deltaX) * 180 / Math.PI) + 90) % 360;
        }

        public double DistanceTo(Frame other) {
            var nsdiff = (((NS * 10) + 1019.5) * 24) - (((other.NS * 10) + 1019.5) * 24);
            var ewdiff = (((EW * 10) + 1019.5) * 24) - (((other.EW * 10) + 1019.5) * 24);
            return Math.Abs(Math.Sqrt(Math.Pow(Math.Abs(nsdiff), 2) + Math.Pow(Math.Abs(ewdiff), 2) + Math.Pow(Math.Abs(WorldZ - other.WorldZ), 2)));
        }

        public double DistanceToFlat(Frame other) {
            var nsdiff = (((NS * 10) + 1019.5) * 24) - (((other.NS * 10) + 1019.5) * 24);
            var ewdiff = (((EW * 10) + 1019.5) * 24) - (((other.EW * 10) + 1019.5) * 24);
            return Math.Abs(Math.Sqrt(Math.Pow(Math.Abs(nsdiff), 2) + Math.Pow(Math.Abs(ewdiff), 2)));
        }

        public string ToCoordinatesString(int precision=3, bool showZ = true) {
            var pf = $"F{precision}";
            return $"{Math.Abs(NS).ToString(pf)}{(NS >= 0 ? "N" : "S")}, {Math.Abs(EW).ToString(pf)}{(EW >= 0 ? "E" : "W")}{(showZ ? $", {WorldZ.ToString(pf)}Z" : "")}";
        }

        public string ToLocalString() {
            return $"[0x{Landblock:X8} {LocalX:F3}, {LocalY:F3}, {LocalZ:F3}]";
        }

        public override string ToString() {
            return $"{ToCoordinatesString()} {ToLocalString()}";
        }
    }
}
