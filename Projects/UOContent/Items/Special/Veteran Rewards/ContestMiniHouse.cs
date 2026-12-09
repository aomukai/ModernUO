using ModernUO.Serialization;

namespace Server.Items;

[SerializationGenerator(1)]
public partial class ContestMiniHouse : MiniHouseAddon
{
    [Constructible]
    public ContestMiniHouse() : base(MiniHouseType.MalasMountainPass)
    {
    }

    [Constructible]
    public ContestMiniHouse(MiniHouseType type) : base(type)
    {
    }

    public override BaseAddonDeed Deed =>
        new ContestMiniHouseDeed(Type);

    private void MigrateFrom(V0Content content)
    {
        // The previous version stored only the retired item flag.
    }
}

[SerializationGenerator(1)]
public partial class ContestMiniHouseDeed : MiniHouseDeed
{
    [Constructible]
    public ContestMiniHouseDeed() : base(MiniHouseType.MalasMountainPass)
    {
    }

    [Constructible]
    public ContestMiniHouseDeed(MiniHouseType type) : base(type)
    {
    }

    public override BaseAddon Addon =>
        new ContestMiniHouse(Type);

    private void MigrateFrom(V0Content content)
    {
        // The previous version stored only the retired item flag.
    }
}
