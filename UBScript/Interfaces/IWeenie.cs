using MoonSharp.Interpreter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UBScript.Enums;
using UBScript.Interfaces;
using UBCommon.Enums;

namespace UBScript.Interfaces {
    public interface IWeenie {
        /// <summary>
        /// Id of this weenie instance
        /// </summary>
        uint Id { get; }

        /// <summary>
        /// ObjectDescription for this weenie instance
        /// </summary>
        IObjectDesc ObjectDesc { get; }
        
        /// <summary>
        /// PhysicsDescription for this weenie instance
        /// </summary>
        IPhysicsDescription PhysicsDesc { get; }

        /// <summary>
        /// WeenieDescription for this weenie instance
        /// </summary>
        IWeenieDescription WeenieDesc { get; }

        /// <summary>
        /// Dictionary containing all Int Property values for this weenie instance
        /// </summary>
        IDictionary<IntPropertyID, int> IntValues { get; }

        /// <summary>
        /// Dictionary containing all Int Int64 values for this weenie instance
        /// </summary>
        IDictionary<Int64PropertyID, long> Int64Values { get; }

        /// <summary>
        /// Dictionary containing all String Property values for this weenie instance
        /// </summary>
        IDictionary<StringPropertyID, string> StringValues { get; }

        /// <summary>
        /// Dictionary containing all Boolean Property values for this weenie instance
        /// </summary>
        IDictionary<BoolPropertyID, bool> BoolValues { get; }

        /// <summary>
        /// Dictionary containing all Float Property values for this weenie instance
        /// </summary>
        IDictionary<FloatPropertyID, float> FloatValues { get; }

        /// <summary>
        /// Dictionary containing all InstanceId Property values for this weenie instance
        /// </summary>
        IDictionary<InstancePropertyID, uint> InstanceValues { get; }

        /// <summary>
        /// Dictionary containing all Data Id Property values for this weenie instance
        /// </summary>
        IDictionary<DataPropertyID, uint> DataValues { get; }

        /// <summary>
        /// Dictionary containing all skill data
        /// </summary>
        IDictionary<SkillID, Skill> Skills { get; }

        /// <summary>
        /// Dictionary containing all attribute data
        /// </summary>
        IDictionary<AttributeID, Attribute> Attributes { get; }

        /// <summary>
        /// Dictionary containing all attribute data
        /// </summary>
        IDictionary<VitalID, Lib.Vital> Vitals { get; }

        bool HasValue(IntPropertyID key);

        bool HasValue(Int64PropertyID key);

        bool HasValue(StringPropertyID key);

        bool HasValue(BoolPropertyID key);

        bool HasValue(FloatPropertyID key);

        bool HasValue(InstancePropertyID key);

        bool HasValue(DataPropertyID key);

        int Value(IntPropertyID key, int @default = 0);

        long Value(Int64PropertyID key, long @default = 0);

        string Value(StringPropertyID key, string @default = "");

        bool Value(BoolPropertyID key, bool @default = false);

        float Value(FloatPropertyID key, float @default = 0f);

        uint Value(InstancePropertyID key, uint @default = 0);

        uint Value(DataPropertyID key, uint @default = 0);
    }
}
