using System.IO;

namespace Server.Mobiles
{
    [TypeAlias("Server.Mobiles.Polarbear")]
    public class PolarBear : BaseMount
    {
        private const int RidingGraphic = 0x3EC5;
        // Old records begin with Mobile's non-negative version. New records contain the full BaseMount payload.
        private const int MountedSaveFormat = -1;

        public PolarBear(Serial serial) : base(serial) { }

        [Constructible]
        public PolarBear() : base(213, RidingGraphic, AIType.AI_Animal, FightMode.Aggressor)
        {
            BaseSoundID = 0xA3;

            SetStr(116, 140);
            SetDex(81, 105);
            SetInt(26, 50);

            SetHits(70, 84);
            SetMana(0);

            SetDamage(7, 12);

            SetDamageType(ResistanceType.Physical, 100);

            SetResistance(ResistanceType.Physical, 25, 35);
            SetResistance(ResistanceType.Cold, 60, 80);
            SetResistance(ResistanceType.Poison, 15, 25);
            SetResistance(ResistanceType.Energy, 10, 15);

            SetSkill(SkillName.MagicResist, 45.1, 60.0);
            SetSkill(SkillName.Tactics, 60.1, 90.0);
            SetSkill(SkillName.Wrestling, 45.1, 70.0);

            Fame = 1500;
            Karma = 0;

            VirtualArmor = 18;

            Tamable = true;
            ControlSlots = 1;
            MinTameSkill = 100.0;
        }

        public override void Serialize(IGenericWriter writer)
        {
            writer.Write(MountedSaveFormat);
            base.Serialize(writer);
        }

        public override void Deserialize(IGenericReader reader)
        {
            if (reader.ReadInt() == MountedSaveFormat)
            {
                base.Deserialize(reader);
                return;
            }

            reader.Seek(-sizeof(int), SeekOrigin.Current);
            DeserializeFormerCreature(reader);
            reader.ReadInt(); // PolarBear version 0 stored no fields.
            Timer.DelayCall(() =>
            {
                if (Deleted) return;
                InternalItem = new MountItem(this, RidingGraphic) { Hue = Hue };
                MinTameSkill = 100.0;
                this.MarkDirty();
            });
        }

        public override string CorpseName => "a polar bear corpse";
        public override string DefaultName => "a polar bear";

        public override int Meat => 2;
        public override int Hides => 16;
        public override FoodType FavoriteFood => FoodType.Fish | FoodType.FruitsAndVeggies | FoodType.Meat;
        public override PackInstinct PackInstinct => PackInstinct.Bear;
    }
}
