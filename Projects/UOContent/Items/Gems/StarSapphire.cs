using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class StarSapphire : Item
{
    [Constructible]
    public StarSapphire(int amount = 1) : base(0xF21)
    {
        Stackable = true;
        Amount = amount;
    }

    public override void GetProperties(IPropertyList list)
    {
        base.GetProperties(list);
        ClassGearHooks.Properties?.Invoke(this, list);
    }

    public override double DefaultWeight => 0.1;
}
