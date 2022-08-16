using System.Collections.Generic;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;

namespace UBLoader.Lib.ScriptInterface {
    internal class PhysicsDescription : IPhysicsDescription {
        public uint ObjectId { get; set; }

        public PhysicsDescriptionFlag Flags { get; set; }

        internal Vector3 _Acceleration { get; } = new Vector3();
        public IVector3 Acceleration => _Acceleration;
        internal Vector3 _Omega { get; } = new Vector3();
        public IVector3 Omega => _Omega;
        internal Vector3 _Velocity { get; } = new Vector3();
        public IVector3 Velocity => _Velocity;

        public uint DefaultScript { get; set; }

        public float DefaultScriptIntensity { get; set; }

        public ushort ObjectPositionSequence { get; set; }

        public ushort ObjectStateSequence { get; set; }

        public ushort ObjectVectorSequence { get; set; }

        public ushort ObjectTeleportSequence { get; set; }

        public ushort ObjectServerControlSequence { get; set; }

        public ushort ObjectForcePositionSequence { get; set; }

        public ushort ObjectVisualDescSequence { get; set; }

        public ushort ObjectInstanceSequence { get; set; }

        public ushort ObjectMovementSequence { get; set; }

        public uint PhysicsScriptTableID { get; set; }

        public IEnumerable<byte> Bytes { get; } = new List<byte>();

        public bool Autonomous { get; set; }

        public uint AnimationFrame { get; set; }

        internal Position _Position { get; } = new Position();
        public IPosition Position => _Position;

        public uint MotionTableID { get; set; }

        public uint SoundTableID { get; set; }

        public uint MovementByteCount { get; set; }

        public uint SetupTableID { get; set; }

        public uint LocationID { get; set; }

        public uint NumChildren { get; set; }

        internal List<PhysicsChild> _Children { get; } = new List<PhysicsChild>();
        public IEnumerable<IPhysicsChild> Children => (IEnumerable<IPhysicsChild>)_Children;

        public float Scale { get; set; }

        public float Friction { get; set; }

        public float Elasticity { get; set; }

        public float Translucency { get; set; }

        public uint Parent { get; set; }

        public PhysicsState State { get; set; }
    }
}