using ACMessageDefs.DataTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Lib {
    public static class Character {
        public static double GetJumpPowerFromTargetVelocity(Vector3 velocity) {
            double jumpSkill = (double)UtilityBeltPlugin.Instance.VTank.Getcharskill_buffed((double)Decal.Interop.Filters.eSkillID.eSkillJump);
            double burden = UtilityBeltPlugin.Instance.Core.CharacterFilter.Burden / 200.0;
            double burdenMod = 1;

            if (burden >= 1.0 && burden < 2.0)
                burdenMod = 2.0 - burden;
            else if (burden >= 2.0)
                burdenMod = 0;

            var power = Math.Pow(velocity.z, 2) / 19.6 / (burdenMod * (jumpSkill / (jumpSkill + 1300.0) * 22.2 + 0.05));
            if (power > 1)
                Logger.WriteToChat($"I dont have enough power to do that jump... trying anyways.  needed power: {power:N2}");
            return Math.Min(power, 1.0);
        }
    }
}
