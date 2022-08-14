using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    /// <summary>
    /// The InstancePropertyID identifies a specific Character or Object instance property.
    /// </summary>
    public enum InstancePropertyID : uint {
        /// <summary>
        /// TODO
        /// </summary>
        Undef = 0x0000,

        /// <summary>
        /// TODO
        /// </summary>
        Owner = 0x0001,

        /// <summary>
        /// TODO
        /// </summary>
        Container = 0x0002,

        /// <summary>
        /// TODO
        /// </summary>
        Wielder = 0x0003,

        /// <summary>
        /// TODO
        /// </summary>
        Freezer = 0x0004,

        /// <summary>
        /// TODO
        /// </summary>
        Viewer = 0x0005,

        /// <summary>
        /// TODO
        /// </summary>
        Generator = 0x0006,

        /// <summary>
        /// TODO
        /// </summary>
        Scribe = 0x0007,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentCombatTarget = 0x0008,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentEnemy = 0x0009,

        /// <summary>
        /// TODO
        /// </summary>
        ProjectileLauncher = 0x000A,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentAttacker = 0x000B,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentDamager = 0x000C,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentFollowTarget = 0x000D,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentAppraisalTarget = 0x000E,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentFellowshipAppraisalTarget = 0x000F,

        /// <summary>
        /// TODO
        /// </summary>
        ActivationTarget = 0x0010,

        /// <summary>
        /// TODO
        /// </summary>
        Creator = 0x0011,

        /// <summary>
        /// TODO
        /// </summary>
        Victim = 0x0012,

        /// <summary>
        /// TODO
        /// </summary>
        Killer = 0x0013,

        /// <summary>
        /// TODO
        /// </summary>
        Vendor = 0x0014,

        /// <summary>
        /// TODO
        /// </summary>
        Customer = 0x0015,

        /// <summary>
        /// TODO
        /// </summary>
        Bonded = 0x0016,

        /// <summary>
        /// TODO
        /// </summary>
        Wounder = 0x0017,

        /// <summary>
        /// TODO
        /// </summary>
        Allegiance = 0x0018,

        /// <summary>
        /// TODO
        /// </summary>
        Patron = 0x0019,

        /// <summary>
        /// TODO
        /// </summary>
        Monarch = 0x001A,

        /// <summary>
        /// TODO
        /// </summary>
        CombatTarget = 0x001B,

        /// <summary>
        /// TODO
        /// </summary>
        HealthQueryTarget = 0x001C,

        /// <summary>
        /// TODO
        /// </summary>
        LastUnlocker = 0x001D,

        /// <summary>
        /// TODO
        /// </summary>
        CrashAndTurnTarget = 0x001E,

        /// <summary>
        /// TODO
        /// </summary>
        AllowedActivator = 0x001F,

        /// <summary>
        /// TODO
        /// </summary>
        HouseOwner = 0x0020,

        /// <summary>
        /// TODO
        /// </summary>
        House = 0x0021,

        /// <summary>
        /// TODO
        /// </summary>
        Slumlord = 0x0022,

        /// <summary>
        /// TODO
        /// </summary>
        ManaQueryTarget = 0x0023,

        /// <summary>
        /// TODO
        /// </summary>
        CurrentGame = 0x0024,

        /// <summary>
        /// TODO
        /// </summary>
        RequestedAppraisalTarget = 0x0025,

        /// <summary>
        /// TODO
        /// </summary>
        AllowedWielder = 0x0026,

        /// <summary>
        /// TODO
        /// </summary>
        AssignedTarget = 0x0027,

        /// <summary>
        /// TODO
        /// </summary>
        LimboSource = 0x0028,

        /// <summary>
        /// TODO
        /// </summary>
        Snooper = 0x0029,

        /// <summary>
        /// TODO
        /// </summary>
        TeleportedCharacter = 0x002A,

        /// <summary>
        /// TODO
        /// </summary>
        Pet = 0x002B,

        /// <summary>
        /// TODO
        /// </summary>
        PetOwner = 0x002C,

        /// <summary>
        /// TODO
        /// </summary>
        PetDevice = 0x002D,

    }
}
