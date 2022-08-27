using ACE.DatLoader;
using ACE.DatLoader.FileTypes;
using ACE.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBCommon.Lib;
using UBScript.Interfaces;

namespace UBScript.Lib {
    /// <summary>
    /// Allows access to information about the local physics environment.
    /// If in a dungeon, its the entire dungeon environment.
    /// If in a building, it will be the building and outside landblocks if they are visible.
    /// If outside, it will be all adjacent landblocks.
    /// </summary>
    public class PhysicsEnvironment {
        private readonly ScriptManager _manager;
        private readonly PortalDatDatabase _portalDat;
        private readonly CellDatDatabase _cellDat;
        private readonly ILogger _log;

        /// <summary>
        /// True if your character is inside a dungeon
        /// </summary>
        public bool IsDungeon { get; private set; }

        /// <summary>
        /// Current landcell your character is in
        /// </summary>
        public uint CurrentLandcell { get; private set; }

        /// <summary>
        /// Current landblock your character is in
        /// </summary>
        public uint CurrentLandblock => CurrentLandcell & 0xFFFF0000;

        public PhysicsEnvironment(ScriptManager manager) {
            _manager = manager;
            _portalDat = manager.Resolve<PortalDatDatabase>();
            _cellDat = manager.Resolve<CellDatDatabase>();
            _log = manager.Resolve<ILogger>();
        }

        [MoonSharp.Interpreter.MoonSharpHidden]
        internal void SetLocation(Position position) {
            var oldLandblock = CurrentLandblock;
            CurrentLandcell = position.Landcell;

            if (oldLandblock != CurrentLandblock) {
                LoadPhysicsEnvironment();
            }
        }

        private void LoadPhysicsEnvironment() {
            var lbInfoId = 0xFFFE + CurrentLandblock;
            var lbDataId = 0xFFFF + CurrentLandblock;
            _log.Log($"Attempting to load landblock: 0x{lbInfoId:X8} (Cell: 0x{CurrentLandcell:X8})");

            var landblockInfo = _cellDat.ReadFromDat<LandblockInfo>(lbInfoId);
            var landblockData = _cellDat.ReadFromDat<CellLandblock>(lbDataId);
            var frames = new List<Frame>();

            _log.Log($"  - Found {landblockInfo.NumCells} cells");
            for (var i = 0; i < landblockInfo.NumCells; i++) {
                EnvCell cell = _cellDat.ReadFromDat<EnvCell>((uint)((landblockInfo.Id >> 16 << 16) + 0x00000100 + i));
            }
        }
    }
}
