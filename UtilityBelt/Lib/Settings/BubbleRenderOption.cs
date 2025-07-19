using UtilityBelt.Service.Lib.Settings;

namespace UtilityBelt.Lib.Settings {
    public class BubbleRenderOption : ColorToggleRenderOption {
        [Summary("Ground circles conform to terrain height")]
        public readonly Setting<bool> GroundCirclesConformToTerrain = new Setting<bool>(true);

        [Summary("Default aggro range (meters)")]
        public readonly Setting<float> DefaultAggroRange = new Setting<float>(8.0f);

        [Summary("Range display type: 0 = Sphere, 1 = Ground Circle")]
        public readonly Setting<int> MonsterRangeDisplayType = new Setting<int>(0);

        [Summary("Monster grouping distance (meters)")]
        public readonly Setting<float> MonsterGroupingDistance = new Setting<float>(4.0f);

        [Summary("Bubble detail level (segments per circle)")]
        public readonly Setting<int> BubbleDetailLevel = new Setting<int>(32);

        [Summary("Hide monsters when within their aggro range")]
        public readonly Setting<bool> HideMonstersWithinAggroRange = new Setting<bool>(false);

        public BubbleRenderOption(
            bool enabled,
            int defaultColor,
            bool drawWireFrame,
            bool drawSolid,
            bool groundCirclesConformToTerrain,
            float defaultAggroRange,
            int monsterRangeDisplayType,
            float monsterGroupingDistance,
            int bubbleDetailLevel
        ) : base(enabled, defaultColor, drawWireFrame, drawSolid) {
            GroundCirclesConformToTerrain.Value = groundCirclesConformToTerrain;
            DefaultAggroRange.Value = defaultAggroRange;
            MonsterRangeDisplayType.Value = monsterRangeDisplayType;
            MonsterGroupingDistance.Value = monsterGroupingDistance;
            BubbleDetailLevel.Value = bubbleDetailLevel;
        }
    }
} 