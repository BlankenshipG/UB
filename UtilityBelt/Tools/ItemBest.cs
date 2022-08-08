using Decal.Adapter.Wrappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace UtilityBelt.Tools {
    /// <summary>
    /// Find best equivalent to a WorldObject
    /// </summary>
    public static class ItemBest {
        public enum Skill { None = 0, Armor, Caster, Heavy, Finesse, TH, Etc, };
        public enum Category { None = 0, Axe, Rapier, Amuli, Celadon, Etc, };

        //Either hard code this or load it
        static List<BestData> bests = new List<BestData>() {
            new BestData {Skill = Skill.Finesse, Variance = .9f, MaxDamage = 30},   //You can instantiate just the values you want, leaving the rest as their default
            new BestData {Category = Category.Celadon, AL = 240},
            new BestData {Category = Category.Celadon, LevelReq = 180, AL = 320},
            //etc.
        };
        //Look for the last-entered record of an item that is still easier to wield than the given WO
        public static BestData BestEquivalent(WorldObject wo) => bests.Where(x => x.HasLowerRequirementsThan(wo)).LastOrDefault();

        //BestData holds general information about what could be the "best" about an item and a way of comparing a WO to a record
        public class BestData {
            //Restrictions
            public Skill Skill = Skill.None;
            public Category Category = Category.None;
            public int LevelReq = -1;
            public int SkillReq = -1;

            //Records of a "best"
            public float Variance = -1;
            public int MaxDamage = -1;
            public int AL = -1;
            //You can also use nullable types instead of having a "magic number" which lets you see if they have a value with HasValue / checking for null
            public int? NullableExample = null;
            //etc.

            public BestData() { }
            //
            public bool HasLowerRequirementsThan(WorldObject wo) {
                if (wo is null) return false;
                if (Skill != Skill.None) {
                    //...Match by the Skill/Masty if there is one
                    return false;
                }
                if (Category != Category.None) {
                    //...Match by some subcategory like Axe or Amuli
                }
                //Test for other reqs.  Assuming the WO has a higher default than the default for a BestData record is a way to ignore this check
                int lReq = 0; //Find the requirements for an item, higher than the defaults they're compared to?
                int sReq = 0;

                //...this record is easier to wield than the wo it's compared to 
                return true;
            }

            //Used elsewhere liked:
            //var best = ItemBest.BestEquivalent(someWo);
            //if(best is not null)
            //...dump the best in slot items
        }
    }
}
