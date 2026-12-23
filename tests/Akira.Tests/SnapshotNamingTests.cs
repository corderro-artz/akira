using System.Text.RegularExpressions;

namespace Vaporsoft.Akira.Tests;

/// <summary>
/// Names follow .NET and not WMI: only the first letter of a word is a capital, as in MacAddress,
/// except in abbreviations of two letters, as in IPAddress.
/// </summary>
public partial class SnapshotNamingTests
{
    [Fact]
    public void Properties_are_named_as_in_dotnet()
    {
        var names = SnapshotTypesTests.Snapshots()
            .Select(property => property.PropertyType.GenericTypeArguments[0])
            .Select(type => type.GetElementType() ?? type)
            .SelectMany(type => type.GetProperties().Select(property => $"{type.Name}.{property.Name}"));

        Assert.DoesNotContain(names, name => WmiStyle().IsMatch(name));
    }

    [Theory]
    [InlineData("MACAddress", true)]
    [InlineData("DeviceID", true)]
    [InlineData("MTU", true)]
    [InlineData("MPU401Address", true)]
    [InlineData("Prevention_Available", true)]
    [InlineData("MacAddress", false)]
    [InlineData("IPAddress", false)]
    [InlineData("DeviceId", false)]
    public void Wmi_names_are_recognized(string name, bool expected) =>
        Assert.Equal(expected, WmiStyle().IsMatch(name));

    /// <summary>Each snapshot type is named after its property, such as Fans and FanSnapshot.</summary>
    [Fact]
    public void Snapshots_are_named_after_their_property()
    {
        foreach (var property in SnapshotTypesTests.Snapshots())
        {
            var type = property.PropertyType.GenericTypeArguments[0];
            var singular = type.IsArray && property.Name != nameof(MachineSnapshot.PhysicalMemory)
                ? Singular(property.Name)
                : property.Name;

            Assert.Equal(singular + "Snapshot", (type.GetElementType() ?? type).Name);
        }

        static string Singular(string name) =>
            name.EndsWith("ies", StringComparison.Ordinal) ? name[..^3] + "y"
            : name.EndsWith("sses", StringComparison.Ordinal) ? name[..^2]
            : name[..^1];
    }

    [GeneratedRegex("_|[A-Z]{4,}|[A-Z]{3}(?![a-z])|ID$")]
    private static partial Regex WmiStyle();
}
