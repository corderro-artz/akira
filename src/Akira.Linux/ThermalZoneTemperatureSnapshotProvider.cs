namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="ThermalZoneTemperatureSnapshot"/> from /sys/class/thermal.</summary>
/// <param name="system">The system to read.</param>
public sealed class ThermalZoneTemperatureSnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<ThermalZoneTemperatureSnapshot[]>(system)
{
    private const string Zones = "/sys/class/thermal";

    /// <inheritdoc />
    protected override string SourceName => Zones;

    private protected override ThermalZoneTemperatureSnapshot[] Read(LinuxReader reader)
    {
        reader.RequireDirectory(Zones);
        return [.. reader.List(Zones)
            .Where(name => name.StartsWith("thermal_zone", StringComparison.Ordinal))
            .Select(name => Map(reader, name))];
    }

    private static ThermalZoneTemperatureSnapshot Map(LinuxReader reader, string name)
    {
        var path = $"{Zones}/{name}";
        var trips = reader.List(path)
            .Where(f => f.StartsWith("trip_point_", StringComparison.Ordinal) && f.EndsWith("_type", StringComparison.Ordinal))
            .Select(f => (
                Type: reader.Text($"{path}/{f}"),
                Temperature: TenthsKelvin(reader.Text($"{path}/{f[..^"type".Length]}temp"))))
            .Where(trip => trip.Temperature is not null)
            .ToArray();
        var active = trips.Where(t => t.Type == "active").Select(t => t.Temperature!.Value).ToArray();
        return new ThermalZoneTemperatureSnapshot
        {
            Active = reader.Text($"{path}/mode") switch { "enabled" => true, "disabled" => false, _ => null },
            ActiveTripPoint = active.Length == 0 ? null : active,
            ActiveTripPointCount = (uint)active.Length,
            CriticalTripPoint = trips.FirstOrDefault(t => t.Type == "critical").Temperature,
            CurrentTemperature = TenthsKelvin(reader.Text($"{path}/temp")),
            InstanceName = reader.Text($"{path}/type") is { } type ? $"{name} ({type})" : name,
            PassiveTripPoint = trips.FirstOrDefault(t => t.Type == "passive").Temperature,
        };
    }

    /// <summary>Converts thousandths of a degree Celsius. Values at or below absolute zero mean "not set".</summary>
    private static uint? TenthsKelvin(string? value) =>
        Parse.Signed(value) is { } celsius && celsius > -273_150 ? (uint)((celsius + 273_150) / 100) : null;
}
