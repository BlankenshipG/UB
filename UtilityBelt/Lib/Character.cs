using Decal.Adapter.Wrappers;
using Microsoft.DirectX;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib {
    public static class Character {
        public static double GetJumpPowerFromTargetVelocity(Vector3 velocity) {
            double jumpSkill = (double)UtilityBeltPlugin.Instance.VTank.Getcharskill_buffed((double)Decal.Interop.Filters.eSkillID.eSkillJump);
            double burdenMod = GetBurdenMod();

            var power = Math.Pow(velocity.Z, 2) / 19.6 / (burdenMod * (jumpSkill / (jumpSkill + 1300.0) * 22.2 + 0.05));
            return power;
        }

        // from ace
        public static float GetBurden(int capacity, int encumbrance) {
            if (capacity <= 0) return 3.0f;

            if (encumbrance >= 0)
                return (float)encumbrance / capacity;
            else
                return 0.0f;
        }

        // from ace
        public static float GetBurdenMod() {
            float burden = UtilityBeltPlugin.Instance.Core.CharacterFilter.Burden / 200.0f;
            if (burden < 1.0f)
                return 1.0f;
            else if (burden < 2.0f)
                return 2.0f - burden;
            else
                return 0.0f;
        }

        // from ace
        internal static float GetBaseSpeed() {
            var runSkill = UtilityBeltPlugin.Instance.Core.CharacterFilter.EffectiveSkill[CharFilterSkillType.Run];
            var speed = 1.0f;

            if (runSkill >= 800.0f)     // max run speed?
                speed = 18.0f / 4.0f;
            else
                speed = ((GetBurdenMod() * ((float)runSkill / (runSkill + 200f) * 11f) + 4f) / 1.0f) / 4.0f;

            return speed;
        }
    }
}
