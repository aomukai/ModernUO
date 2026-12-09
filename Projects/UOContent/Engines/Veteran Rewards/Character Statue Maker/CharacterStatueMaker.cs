using ModernUO.Serialization;
using Server.Mobiles;

namespace Server.Items;

[SerializationGenerator(2)]
public partial class CharacterStatueMaker : Item
{
    public CharacterStatueMaker(StatueType type) : base(0x32F0)
    {
        _statueType = type;

        InvalidateHue();

        LootType = LootType.Blessed;
    }

    public override double DefaultWeight => 5.0;

    public override int LabelNumber => 1076173; // Character Statue Maker

    [SerializableField(0, fieldChanged: nameof(OnStatueTypeChanged))]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private StatueType _statueType;

    private void OnStatueTypeChanged(StatueType oldValue, StatueType newValue)
    {
        InvalidateHue();
    }

    public override void OnDoubleClick(Mobile from)
    {
        if (IsChildOf(from.Backpack))
        {
            if (!from.IsBodyMod)
            {
                from.SendLocalizedMessage(1076194); // Select a place where you would like to put your statue.
                from.Target = new CharacterStatueTarget(this, _statueType);
            }
            else
            {
                from.SendLocalizedMessage(1073648); // You may only proceed while in your original state...
            }
        }
        else
        {
            from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
        }
    }

    private void Deserialize(IGenericReader reader, int version)
    {
        reader.ReadBool(); // Retired item flag.
        _statueType = (StatueType)reader.ReadInt();
    }

    public void InvalidateHue()
    {
        Hue = 0xB8F + (int)_statueType * 4;
    }

    private void MigrateFrom(V1Content content)
    {
        _statueType = content.StatueType;
    }
}

[SerializationGenerator(0)]
public partial class MarbleStatueMaker : CharacterStatueMaker
{
    [Constructible]
    public MarbleStatueMaker() : base(StatueType.Marble)
    {
    }
}

[SerializationGenerator(0)]
public partial class JadeStatueMaker : CharacterStatueMaker
{
    [Constructible]
    public JadeStatueMaker() : base(StatueType.Jade)
    {
    }
}

[SerializationGenerator(0)]
public partial class BronzeStatueMaker : CharacterStatueMaker
{
    [Constructible]
    public BronzeStatueMaker() : base(StatueType.Bronze)
    {
    }
}
