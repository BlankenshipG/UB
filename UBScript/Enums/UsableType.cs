using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UBScript.Enums {
    [Flags]
    public enum UsableType : uint {
        SourceUnusable = 1,
        SourceSelf = 2,
        SourceWielded = 4,
        SourceContained = 8,
        SourceViewed = 16,
        SourceRemote = 32,
        SourceNoApproach = 64,
        SourceObjectSelf = 128,
        TargetUnusable = 65536,
        TargetSelf = 131072,
        TargetWielded = 262144,
        TargetContained = 524288,
        TargetViewed = 1048576,
        TargetRemote = 2097152,
        TargetNoApproach = 4194304,
        TargetObjectSelf = 8388608
    }
}
