using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(2, false)]
    public partial class LeatherDyeTub : DyeTub
    {
        [Constructible]
        public LeatherDyeTub() => LootType = LootType.Blessed;

        public override bool AllowDyables => false;
        public override bool AllowLeather => true;
        public override int TargetMessage => 1042416; // Select the leather item to dye.
        public override int FailMessage => 1042418;   // You can only dye leather with this tub.
        public override int LabelNumber => 1041284;   // Leather Dye Tub
        public override CustomHuePicker CustomHuePicker => CustomHuePicker.LeatherDyeTub;

        private void Deserialize(IGenericReader reader, int version)
        {
            if (LootType == LootType.Regular)
            {
                LootType = LootType.Blessed;
            }
        }

        private void MigrateFrom(V1Content content)
        {
            // The previous version stored only the retired item flag.
        }
    }
}
