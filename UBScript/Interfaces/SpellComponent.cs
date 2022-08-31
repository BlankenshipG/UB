using ACE.DatLoader;
using ACE.DatLoader.Entity;
using ACE.DatLoader.FileTypes;

namespace UBScript.Interfaces {
    public class SpellComponent {
        /// <summary>
        /// Name
        /// </summary>
        public string Name { get; private set; }
        public uint Category { get; private set; }
        public float CDM { get; private set; }
        public uint Gesture { get; private set; }

        /// <summary>
        /// Icon
        /// </summary>
        public uint Icon { get; private set; }
        public string Text { get; private set; }
        public float Time { get; private set; }

        public uint Id { get; private set; }

        private static DualDidMapper _dualDidMapper = null;
        private static PortalDatDatabase _portalDat = null;

        /// <summary>
        /// weenie class id of this component
        /// </summary>
        public uint ClassId {
            get {
                if (DualDidMapper.ClientEnumToID.TryGetValue(Id, out uint classId)) {
                    return classId;
                }
                return 0;
            }
        }

        private static DualDidMapper DualDidMapper {
            get {
                if (_dualDidMapper == null) {
                    _dualDidMapper = _portalDat.ReadFromDat<DualDidMapper>(0x27000002);
                }

                return _dualDidMapper;
            }
        }

        [MoonSharp.Interpreter.MoonSharpHidden]
        public static SpellComponent FromSpellComponentBase(uint id, ACE.DatLoader.Entity.SpellComponentBase spellComponentBase, PortalDatDatabase portalDat) {
            _portalDat = portalDat;
            var spellComponent = new SpellComponent();

            spellComponent.Id = id;
            spellComponent.Name = spellComponentBase.Name;
            spellComponent.Category = spellComponentBase.Category;
            spellComponent.CDM = spellComponentBase.CDM;
            spellComponent.Gesture = spellComponentBase.Gesture;
            spellComponent.Icon = spellComponentBase.Icon;
            spellComponent.Text = spellComponentBase.Text;
            spellComponent.Time = spellComponentBase.Time;

            return spellComponent;
        }

        public override int GetHashCode() {
            return Id.GetHashCode();
        }
    }
}