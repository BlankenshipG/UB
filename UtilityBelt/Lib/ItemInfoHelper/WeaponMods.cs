using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.Data;

namespace UtilityBelt.Lib.ItemInfoHelper {
    class BestValuesDatatable {

        public static void Main() {
            DataTable table = GetTable();
        }

        public static DataTable GetTable() {
            DataTable table = new DataTable();
            table.Columns.Add("Skill", typeof(double));
            table.Columns.Add("Mastery", typeof(double));
            table.Columns.Add("MultiStrike", typeof(double));
            table.Columns.Add("WieldReq", typeof(double));
            table.Columns.Add("MaxDmg", typeof(double));
            table.Columns.Add("MaxVar", typeof(double));
            table.Columns.Add("MaxDmgMod", typeof(double));
            table.Columns.Add("MaxElementalDmgBonus", typeof(double));
            table.Columns.Add("MaxElementalDmgVsMonsters", typeof(double));

            // Wield requirements for standard weapons
            var wieldReqs = new[] { 0, 250, 300, 325, 350, 370, 400, 420, 430, 500, 525, 550, 575, 650, 725, 800 };

            // Missile weapons have different wield requirements
            var missileWieldReqs = new[] { 0, 250, 270, 290, 315, 335, 360, 375, 385, 500 };

            // Wand wield requirements
            var wandWieldReqs = new[] { 290, 315, 335, 360, 375, 385, 500 };

            // Define weapon configurations with actual damage values
            var weaponConfigs = new[]
            {
                // Heavy Weaponry (44)
                new { Skill = 44, Mastery = 3, MultiStrike = 0, DamageValues = new[] { 26, 33, 40, 47, 54, 61, 68, 71, 74, 90, 94, 98, 102, 133, 145, 157 }, Variance = 0.90 }, // axe
                new { Skill = 44, Mastery = 6, MultiStrike = 0, DamageValues = new[] { 24, 31, 38, 45, 51, 58, 65, 68, 71, 87, 91, 95,  99, 129, 141, 153 }, Variance = 0.47 }, // dagger
                new { Skill = 44, Mastery = 6, MultiStrike = 1, DamageValues = new[] { 13, 16, 20, 23, 26, 30, 33, 36, 38, 51, 54, 57,  59,  68,  72,  76 }, Variance = 0.40 }, // msdagger
                new { Skill = 44, Mastery = 4, MultiStrike = 0, DamageValues = new[] { 22, 29, 36, 43, 49, 56, 63, 66, 69, 85, 89, 93,  95, 124, 136, 148 }, Variance = 0.30 }, // mace
                new { Skill = 44, Mastery = 5, MultiStrike = 0, DamageValues = new[] { 25, 32, 39, 46, 52, 59, 66, 69, 72, 88, 92, 96, 100, 130, 142, 154 }, Variance = 0.59 }, // spear
                new { Skill = 44, Mastery = 2, MultiStrike = 0, DamageValues = new[] { 24, 31, 38, 45, 51, 58, 65, 68, 71, 87, 91, 95,  98, 128, 140, 152 }, Variance = 0.47 }, // sword
                new { Skill = 44, Mastery = 2, MultiStrike = 1, DamageValues = new[] { 12, 16, 19, 23, 26, 30, 33, 36, 38, 52, 55, 58,  60,  69,  73,  77 }, Variance = 0.40 }, // mssword
                new { Skill = 44, Mastery = 7, MultiStrike = 0, DamageValues = new[] { 23, 30, 36, 43, 50, 56, 63, 66, 70, 75, 79, 83,  86, 112, 124, 136 }, Variance = 0.38 }, // staff
                new { Skill = 44, Mastery = 1, MultiStrike = 0, DamageValues = new[] { 20, 26, 31, 37, 43, 48, 54, 56, 59, 75, 79, 81,  83, 108, 120, 132 }, Variance = 0.44 }, // ua

                // Light Weaponry (45)
                new { Skill = 45, Mastery = 3, MultiStrike = 0, DamageValues = new[] { 22, 28, 33, 39, 44, 50, 55, 58, 61, 77, 81, 85, 89, 116, 128, 140 }, Variance = 0.80 }, // axe
                new { Skill = 45, Mastery = 6, MultiStrike = 0, DamageValues = new[] { 18, 24, 29, 35, 40, 46, 51, 54, 58, 74, 78, 82, 86, 112, 124, 136 }, Variance = 0.42 }, // dagger
                new { Skill = 45, Mastery = 6, MultiStrike = 1, DamageValues = new[] {  7, 10, 13, 16, 18, 21, 24, 27, 28, 44, 48, 52, 56,  64,  68,  72 }, Variance = 0.24 }, // msdagger
                new { Skill = 45, Mastery = 4, MultiStrike = 0, DamageValues = new[] { 19, 24, 29, 35, 40, 45, 50, 53, 57, 72, 75, 79, 83, 108, 120, 132 }, Variance = 0.23 }, // mace
                new { Skill = 45, Mastery = 5, MultiStrike = 0, DamageValues = new[] { 21, 26, 32, 37, 43, 48, 53, 56, 60, 76, 80, 84, 88, 114, 126, 138 }, Variance = 0.65 }, // spear
                new { Skill = 45, Mastery = 2, MultiStrike = 0, DamageValues = new[] { 20, 25, 31, 36, 41, 47, 52, 55, 58, 74, 78, 82, 86, 112, 124, 136 }, Variance = 0.42 }, // sword
                new { Skill = 45, Mastery = 2, MultiStrike = 1, DamageValues = new[] {  7, 10, 13, 16, 18, 21, 24, 25, 28, 44, 48, 52, 56,  64,  68,  72 }, Variance = 0.24 }, // mssword
                new { Skill = 45, Mastery = 7, MultiStrike = 0, DamageValues = new[] { 19, 24, 30, 35, 40, 46, 51, 54, 57, 73, 77, 81, 85, 111, 123, 135 }, Variance = 0.325 }, // staff
                new { Skill = 45, Mastery = 1, MultiStrike = 0, DamageValues = new[] { 17, 22, 26, 31, 35, 40, 44, 46, 48, 64, 68, 72, 76,  99, 111, 123 }, Variance = 0.43 }, // ua

                // Finesse Weaponry (46) - Same as Light
                new { Skill = 46, Mastery = 3, MultiStrike = 0, DamageValues = new[] { 22, 28, 33, 39, 44, 50, 55, 58, 61, 77, 81, 85, 89, 116, 128, 140 }, Variance = 0.80 }, // axe
                new { Skill = 46, Mastery = 6, MultiStrike = 0, DamageValues = new[] { 18, 24, 29, 35, 40, 46, 51, 54, 58, 74, 78, 82, 86, 112, 124, 136 }, Variance = 0.42 }, // dagger
                new { Skill = 46, Mastery = 6, MultiStrike = 1, DamageValues = new[] {  7, 10, 13, 16, 18, 21, 24, 27, 28, 44, 48, 52, 56,  64,  68,  72 }, Variance = 0.24 }, // msdagger
                new { Skill = 46, Mastery = 4, MultiStrike = 0, DamageValues = new[] { 19, 24, 29, 35, 40, 45, 50, 53, 57, 72, 75, 79, 83, 108, 120, 132 }, Variance = 0.23 }, // mace
                new { Skill = 46, Mastery = 5, MultiStrike = 0, DamageValues = new[] { 21, 26, 32, 37, 43, 48, 53, 56, 60, 76, 80, 84, 88, 114, 126, 138 }, Variance = 0.65 }, // spear
                new { Skill = 46, Mastery = 2, MultiStrike = 0, DamageValues = new[] { 20, 25, 31, 36, 41, 47, 52, 55, 58, 74, 78, 82, 86, 112, 124, 136 }, Variance = 0.42 }, // sword
                new { Skill = 46, Mastery = 2, MultiStrike = 1, DamageValues = new[] {  7, 10, 13, 16, 18, 21, 24, 25, 28, 44, 48, 52, 56,  64,  68,  72 }, Variance = 0.24 }, // mssword
                new { Skill = 46, Mastery = 7, MultiStrike = 0, DamageValues = new[] { 19, 24, 30, 35, 40, 46, 51, 54, 57, 73, 77, 81, 85, 111, 123, 135 }, Variance = 0.325 }, // staff
                new { Skill = 46, Mastery = 1, MultiStrike = 0, DamageValues = new[] { 17, 22, 26, 31, 35, 40, 44, 46, 48, 64, 68, 72, 76,  99, 111, 123 }, Variance = 0.43 }, // ua

                // Two Handed (41)
                new { Skill = 41, Mastery = 11, MultiStrike = 1, DamageValues = new[] { 13, 17, 22, 26, 30, 35, 39, 42, 45, 61, 65, 69, 73, 95, 107, 119 }, Variance = 0.30 }, // cleaver
                new { Skill = 41, Mastery = 11, MultiStrike = 0, DamageValues = new[] { 14, 19, 23, 28, 33, 37, 42, 45, 48, 64, 68, 72, 76, 99, 111, 123 }, Variance = 0.35 }, // spear
            };

            // Generate standard weapon rows
            foreach (var config in weaponConfigs) {
                for (int i = 0; i < wieldReqs.Length && i < config.DamageValues.Length; i++) {
                    table.Rows.Add(config.Skill, config.Mastery, config.MultiStrike, wieldReqs[i], config.DamageValues[i], config.Variance);
                }
            }

            // Missile weapons - using MaxDmgMod and MaxElementalDmgVsMonsters
            var missileConfigs = new[]
            {
                new { Skill = 47, Mastery = 8, DmgModValues = new[] { 110, 110, 120, 130, 140, 140, 140, 140, 140, 175, 175, 175, 258, 258, 258 },
                      ElemDmgValues = new[] { 0, 0, 0, 0, 5, 9, 16, 19, 22, 21, 23, 25, 27, 27, 27 } }, // bow
                new { Skill = 47, Mastery = 9, DmgModValues = new[] { 140, 140, 150, 155, 165, 165, 165, 165, 165, 200, 200, 200, 290, 290, 290 },
                      ElemDmgValues = new[] { 0, 0, 0, 0, 5, 9, 16, 19, 22, 21, 23, 25, 27, 27, 27 } }, // xbow
                new { Skill = 47, Mastery = 10, DmgModValues = new[] { 130, 130, 140, 150, 160, 160, 160, 160, 160, 195, 195, 195, 284, 284, 284 },
                      ElemDmgValues = new[] { 0, 0, 0, 0, 5, 9, 16, 19, 22, 21, 23, 25, 27, 27, 27 } }, // thrown
            };

            foreach (var config in missileConfigs) {
                for (int i = 0; i < missileWieldReqs.Length && i < config.DmgModValues.Length; i++) {
                    table.Rows.Add(config.Skill, config.Mastery, 0, missileWieldReqs[i], 0, 0, config.DmgModValues[i], 0, config.ElemDmgValues[i]);
                }
            }

            // Wands - using MaxElementalDmgVsMonsters only
            var wandConfigs = new[]
            {
                new { Skill = 34, ElemVsMonValues = new[] { 1.03, 1.06, 1.09, 1.13, 1.16, 1.18, 1.22 } }, // war
                new { Skill = 43, ElemVsMonValues = new[] { 1.03, 1.06, 1.09, 1.13, 1.16, 1.18, 1.22 } }, // void
            };

            foreach (var config in wandConfigs) {
                for (int i = 0; i < wandWieldReqs.Length && i < config.ElemVsMonValues.Length; i++) {
                    table.Rows.Add(config.Skill, 0, 0, wandWieldReqs[i], 0, 0, 0, 0, config.ElemVsMonValues[i]);
                }
            }

            // Special void VR wand entry
            table.Rows.Add(43, 12, 0, 385, 0, 0, 0, 0, 1.18);

            return table;
        }
    }
}