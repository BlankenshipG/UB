using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    public interface IPhysicsDescription {
        uint ObjectId { get; }
        PhysicsDescriptionFlag Flags { get; }
        IVector3 Acceleration { get; }
        IVector3 Omega { get; }
        uint DefaultScript { get; }
        float DefaultScriptIntensity { get; }
        ushort ObjectPositionSequence { get; }
        ushort ObjectStateSequence { get; }
        ushort ObjectVectorSequence { get; }
        ushort ObjectTeleportSequence { get; }
        ushort ObjectServerControlSequence { get; }
        ushort ObjectForcePositionSequence { get; }
        ushort ObjectVisualDescSequence { get; }
        ushort ObjectInstanceSequence { get; }
        ushort ObjectMovementSequence { get; }

        IVector3 Velocity { get; }
        uint PhysicsScriptTableID { get; }
        IEnumerable<byte> Bytes { get; }
        bool Autonomous { get; }
        uint AnimationFrame { get; }
        IPosition Position { get; }
        uint MotionTableID { get; }
        uint SoundTableID { get; }
        uint MovementByteCount { get; }
        uint SetupTableID { get; }
        uint LocationID { get; }
        uint NumChildren { get; }
        IEnumerable<IPhysicsChild> Children { get; }
        float Scale { get; }
        float Friction { get; }
        float Elasticity { get; }
        float Translucency { get; }
        uint Parent { get; }
        PhysicsState State { get; }
    }
}
