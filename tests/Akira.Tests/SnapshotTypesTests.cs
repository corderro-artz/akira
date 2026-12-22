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

    /// <summary>Whoever polls the running programs should not read secrets and accounts each time.</summary>
    [Fact]
    public void Software_is_only_the_programs() =>
        Assert.Equal(SnapshotTypes.Processes | SnapshotTypes.Services | SnapshotTypes.StartupCommands, SnapshotTypes.Software);

    [Fact]
    public void All_is_every_type() =>
        Assert.Equal(SnapshotTypes.All, Types.Aggregate((all, type) => all | type));
}
