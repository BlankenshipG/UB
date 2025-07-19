using UtilityBelt.Service.Lib.Settings;

namespace UtilityBelt.Lib.Settings {
    public class OverlayPerformanceOptions : ISetting {
        [Summary("Enable frustum culling for performance")]
        public readonly Setting<bool> EnableFrustumCulling = new Setting<bool>(true);

        [Summary("Enable distance culling for performance")]
        public readonly Setting<bool> EnableDistanceCulling = new Setting<bool>(true);

        [Summary("Maximum culling distance (meters)")]
        public readonly Setting<float> MaxCullingDistance = new Setting<float>(150.0f);

        [Summary("Monster grouping update interval (ms)")]
        public readonly Setting<int> MonsterGroupingUpdateIntervalMs = new Setting<int>(200);

        [Summary("Show performance metrics in chat")]
        public readonly Setting<bool> ShowPerformanceMetrics = new Setting<bool>(false);
    }
} 