using ModernUO.Serialization;

namespace Server.Mobiles;

// These types read statuettes from existing saves, including ones equipped on the mount layer.
[SerializationGenerator(6, false)]
public partial class EtherealMount : Item
{
    private void MigrateFrom(V5Content content) { }
    private void MigrateFrom(V4Content content) { }

    private void Deserialize(IGenericReader reader, int version)
    {
        reader.ReadBool();
        reader.ReadBool();
        reader.ReadInt();
        reader.ReadInt();
        reader.ReadEntity<Mobile>();
    }

    [AfterDeserialization]
    private void Retire() => Delete();
}

[SerializationGenerator(0, false)]
public partial class EtherealHorse : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealLlama : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealOstard : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealRidgeback : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealUnicorn : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealBeetle : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealKirin : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class EtherealSwampDragon : EtherealMount { }

[SerializationGenerator(0)]
public partial class RideablePolarBear : EtherealMount { }

[SerializationGenerator(0)]
public partial class EtherealCuSidhe : EtherealMount { }

[SerializationGenerator(0)]
public partial class EtherealHiryu : EtherealMount { }

[SerializationGenerator(0)]
public partial class EtherealReptalon : EtherealMount { }

[SerializationGenerator(0, false)]
public partial class ChargerOfTheFallen : EtherealMount { }
