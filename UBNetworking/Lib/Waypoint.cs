using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using UBCommon.Enums;

namespace UBNetworking.Lib {

    public enum WaypointFlags : ushort {
        WALK = 0x0001,     // Ability to walk (ground, grass, road)
        SWIM = 0x0002,     // Ability to swim (water).
        DOOR = 0x0004,     // Ability to move through doors.
        JUMP = 0x0008,     // Ability to jump.
        DISABLED = 0x0010,     // Disabled polygon
        JUMP_WALK_FORWARD = 0x0020,
        JUMP_WALK_BACKWARD = 0x0040,
        JUMP_WALK_SIDESTEP = 0x0080,
        JUMP_RUN_FORWARD = 0x0100,
        SAMPLE_POLYFLAGS_END = 0x8000,
        SAMPLE_POLYFLAGS_ALL = 0xffff   // All abilities.
    };

    [Serializable]
    public struct Waypoint {
        public float X;
        public float Y;
        public float Z;
        public uint Landblock;
        public LocationType LocationType;
        public WaypointFlags Flags;
        public uint UseId;
        public string Name;
    }
}
