using System.Numerics;
using System.Reflection;

namespace Vaporsoft.Akira.Tests;

/// <summary>These fail if a new snapshot type is added without a flag, or without a category.</summary>
public class SnapshotTypesTests
{
    private static readonly SnapshotTypes[] Types =
        [.. Enum.GetValues<SnapshotTypes>().Where(value => BitOperations.PopCount((ulong)value) == 1)];

    private static readonly SnapshotTypes[] Categories =
        [.. Enum.GetValues<SnapshotTypes>().Except([SnapshotTypes.None, SnapshotTypes.All]).Except(Types)];

    /// <summary>The properties of <see cref="MachineSnapshot"/> that hold a snapshot.</summary>
    internal static IEnumerable<PropertyInfo> Snapshots() =>
        typeof(MachineSnapshot).GetProperties().Where(property => property.PropertyType.IsGenericType
            && property.PropertyType.GetGenericTypeDefinition() == typeof(SnapshotResult<>));

    [Fact]
    public void Every_snapshot_has_a_type_with_its_name()
    {
        var snapshots = Snapshots().Select(property => property.Name);

        Assert.Equal(snapshots.Order(), Types.Select(type => type.ToString()).Order());
    }

    [Fact]
    public void Every_type_is_in_exactly_one_category()
    {
        Assert.NotEmpty(Categories);
        Assert.All(Types, type => Assert.Single(Categories, category => category.HasFlag(type)));
    }

    /// <summary>
    /// Applications contain the numbers, and depend on what a category collects. Only add to these lists.
    /// </summary>
    [Fact]
    public void Numbers_do_not_change()
    {
        string[] byNumber =
        [
            "BIOS", "BaseBoard", "Batteries", "ComputerSystem", "ComputerSystemProduct", "DesktopMonitors",
            "DiskDrives", "DiskPartitions", "EnvironmentVariables", "Fans", "LogicalDisks", "NetworkAdapters",
            "NetworkAdapterConfigurations", "OperatingSystem", "PhysicalMemory", "Printers", "Processors",
            "Processes", "Services", "SoundDevices", "StartupCommands", "ThermalZones", "TimeZone",
            "UserAccounts", "VideoControllers", "Volumes",
        ];

        Assert.Equal(byNumber, Types.OrderBy(type => type).Select(type => type.ToString()));
        Assert.Equal(byNumber.Select((_, bit) => 1L << bit), Types.Order().Select(type => (long)type));
    }

    [Theory]
    [InlineData(SnapshotTypes.Hardware, "BIOS BaseBoard ComputerSystem ComputerSystemProduct PhysicalMemory Processors VideoControllers")]
    [InlineData(SnapshotTypes.Sensors, "Batteries Fans ThermalZones")]
    [InlineData(SnapshotTypes.Storage, "DiskDrives DiskPartitions LogicalDisks Volumes")]
    [InlineData(SnapshotTypes.Network, "NetworkAdapters NetworkAdapterConfigurations")]
    [InlineData(SnapshotTypes.Peripherals, "DesktopMonitors Printers SoundDevices")]
    [InlineData(SnapshotTypes.System, "EnvironmentVariables OperatingSystem TimeZone UserAccounts")]
    [InlineData(SnapshotTypes.Software, "Processes Services StartupCommands")]
    public void Categories_keep_their_types(SnapshotTypes category, string types) =>
        Assert.Equal(types, string.Join(' ', Types.Where(type => category.HasFlag(type)).Order()));

    [Fact]
    public void All_is_every_type() =>
        Assert.Equal(SnapshotTypes.All, Types.Aggregate((all, type) => all | type));
}
