using System;
using System.Runtime.CompilerServices;
using ModernUO.Serialization;
using Server.Gumps;
using Server.Multis;

namespace Server.Items;

[SerializationGenerator(2)]
public partial class TreeStump : BaseAddon
{
    [InvalidateProperties]
    [SerializableField(0)]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private int _logs;

    [SerializableField(1)]
    [SerializedCommandProperty(AccessLevel.GameMaster, AccessLevel.Administrator)]
    private DateTime _lastChecked;

    [Constructible]
    public TreeStump(int itemID)
    {
        AddComponent(new AddonComponent(itemID), 0, 0, 0);
        _lastChecked = Core.Now;
    }

    public override BaseAddonDeed Deed =>
        new TreeStumpDeed
        {
            Logs = _logs
        };

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void UpdateLogs()
    {
        var now = Core.Now;
        var daysSince = (now - _lastChecked).Days;
        _logs = Math.Min(100, _logs + daysSince * 10);
        _lastChecked = now;
    }

    public override void OnComponentUsed(AddonComponent c, Mobile from)
    {
        var house = BaseHouse.FindHouseAt(this);


        if (!from.InRange(GetWorldLocation(), 2) || !from.InLOS(this) || !(from.Z - Z > -3 && from.Z - Z < 3))
        {
            from.LocalOverheadMessage(MessageType.Regular, 0x3B2, 1019045); // I can't reach that.
            return;
        }

        if (house?.HasSecureAccess(from, SecureLevel.Friends) != true)
        {
            from.SendLocalizedMessage(1061637); // You are not allowed to access this.
            return;
        }

        UpdateLogs();

        if (_logs <= 0)
        {
            from.SendLocalizedMessage(1094720); // There are no more logs available.
            return;
        }

        var logs = Utility.Random(7) switch
        {
            0 => new Log(),
            1 => new AshLog(),
            2 => new OakLog(),
            3 => new YewLog(),
            4 => new HeartwoodLog(),
            5 => new BloodwoodLog(),
            _ => new FrostwoodLog()
        };

        var amount = Math.Min(10, _logs);
        logs.Amount = amount;

        if (!from.PlaceInBackpack(logs))
        {
            logs.Delete();
            from.SendLocalizedMessage(1078837); // Your backpack is full! Please make room and try again.
        }
        else
        {
            _logs -= amount;
            PublicOverheadMessage(MessageType.Regular, 0, 1094719, _logs.ToString()); // Logs: ~1_COUNT~
        }
    }

    private void Deserialize(IGenericReader reader, int version)
    {
        reader.ReadBool(); // Retired item flag.
        _logs = reader.ReadInt();

        var next = reader.ReadDateTime();

        if (next < Core.Now)
        {
            next = Core.Now;
        }

        _lastChecked = next - TimeSpan.FromDays(1);
    }

    private void MigrateFrom(V1Content content)
    {
        _logs = content.Logs;
        _lastChecked = content.LastChecked;
    }
}

[SerializationGenerator(1)]
public partial class TreeStumpDeed : BaseAddonDeed, IRewardOption
{
    [InvalidateProperties]
    [SerializableField(0)]
    [SerializedCommandProperty(AccessLevel.GameMaster)]
    private int _logs;

    private int _itemID;

    [Constructible]
    public TreeStumpDeed() => LootType = LootType.Blessed;

    public override int LabelNumber => 1080406; // a deed for a tree stump decoration

    public override BaseAddon Addon =>
        new TreeStump(_itemID)
        {
            Logs = _logs
        };

    public void GetOptions(RewardOptionList list)
    {
        list.Add(1, 1080403); // Tree Stump with Axe West
        list.Add(2, 1080404); // Tree Stump with Axe North
        list.Add(3, 1080401); // Tree Stump East
        list.Add(4, 1080402); // Tree Stump South
    }

    public void OnOptionSelected(Mobile from, int option)
    {
        _itemID = option switch
        {
            1 => 0xE56,
            2 => 0xE58,
            3 => 0xE57,
            4 => 0xE59,
            _ => _itemID
        };

        if (!Deleted)
        {
            base.OnDoubleClick(from);
        }
    }

    public override void OnDoubleClick(Mobile from)
    {
        if (IsChildOf(from.Backpack))
        {
            RewardOptionGump.DisplayTo(from, this);
        }
        else
        {
            from.SendLocalizedMessage(1062334); // This item must be in your backpack to be used.
        }
    }

    private void MigrateFrom(V0Content content)
    {
        _logs = content.Logs;
    }
}
