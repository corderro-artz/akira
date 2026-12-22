namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="BatterySnapshot"/> from the battery driver. Capacities are left out, because
/// macOS reports them in milliampere-hours, without the voltage needed to convert them.
/// </summary>
/// <param name="system">The system to read.</param>
public sealed class BatterySnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<BatterySnapshot[]>(system)
{
    private const string Battery = "AppleSmartBattery";

    /// <inheritdoc />
    protected override string SourceName => Battery;

    /// <summary>Returns the installed batteries. Desktops can have the entry without a battery in it.</summary>
    internal static IEnumerable<RegistryEntry> Batteries(MacOSReader reader) =>
        reader.System.GetRegistryEntries(Battery).Where(b => b.Properties.Flag("BatteryInstalled") == true);

    private protected override BatterySnapshot[] Read(MacOSReader reader) =>
        [.. Batteries(reader).Select(battery => Map(battery.Properties, reader.HostName))];

    private static BatterySnapshot Map(IReadOnlyDictionary<string, object?> battery, string? host)
    {
        var charging = battery.Flag("IsCharging");
        var external = battery.Flag("ExternalConnected");
        var name = battery.Text("DeviceName");
        return new BatterySnapshot
        {
            // 1 = discharging, 2 = on external power, 3 = full, 6 = charging.
            BatteryStatus = battery.Flag("FullyCharged") == true ? 3
                : charging == true ? 6
                : external switch { true => 2, false => 1, _ => (ushort?)null },
            Caption = name,
            DeviceID = battery.Text("Serial") ?? battery.Text("BatterySerialNumber") ?? name,
            // Both are in milliampere-hours on Intel, and in percent on Apple silicon.
            EstimatedChargeRemaining = battery.Number("MaxCapacity") is > 0 and var full
                ? Parse.UShort(battery.Number("CurrentCapacity") * 100 / full)
                : null,
            EstimatedRunTime = external == false ? Minutes("AvgTimeToEmpty") : null,
            Name = name,
            SystemName = host,
            TimeToFullCharge = charging == true ? Minutes("AvgTimeToFull") : null,
        };

        // The largest value means that the time is not known yet.
        uint? Minutes(string key) => battery.Number(key) is { } minutes and < ushort.MaxValue ? (uint)minutes : null;
    }
}
