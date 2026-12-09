using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(2, false)]
    public partial class FurnitureDyeTub : DyeTub
    {
        [Constructible]
        public FurnitureDyeTub() => LootType = LootType.Blessed;

        public override bool AllowDyables => false;
        public override bool AllowFurniture => true;
        public override int TargetMessage => 501019; // Select the furniture to dye.
        public override int FailMessage => 501021;   // That is not a piece of furniture.
        public override int LabelNumber => 1041246;  // Furniture Dye Tub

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
