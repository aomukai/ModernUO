using ModernUO.Serialization;

namespace Server.Items
{
    [SerializationGenerator(2, false)]
    public partial class RunebookDyeTub : DyeTub
    {
        [Constructible]
        public RunebookDyeTub() => LootType = LootType.Blessed;

        public override bool AllowDyables => false;
        public override bool AllowRunebooks => true;
        public override int TargetMessage => 1049774; // Target the runebook or runestone to dye
        public override int FailMessage => 1049775;   // You can only dye runestones or runebooks with this tub.
        public override int LabelNumber => 1049740;   // Runebook Dye Tub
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
