using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(2, false)]
    public partial class RewardBlackDyeTub : DyeTub
    {
        [Constructible]
        public RewardBlackDyeTub()
        {
            Hue = DyedHue = 0x0001;
            Redyable = false;
            LootType = LootType.Blessed;
        }

        public override int LabelNumber => 1006008; // Black Dye Tub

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
