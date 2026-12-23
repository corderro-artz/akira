namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads <see cref="BatterySnapshot"/> from the battery driver. Capacities are left out, because
/// macOS reports them in milliampere-hours, without the voltage needed to convert them.
/// </summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class BatterySnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<BatterySnapshot[]>(system)
{
    /// <summary>The registry class of the battery driver.</summary>
    private const string Battery = "AppleSmartBattery";

    /// <inheritdoc />
    protected override string SourceName => Battery;

    /// <summary>Returns the installed batteries. Desktops can have the entry without a battery in it.</summary>
    /// <param name="reader">Reads the registry.</param>
    /// <returns>The batteries.</returns>
    internal static IEnumerable<RegistryEntry> Batteries(MacOSReader reader) =>
        reader.System.GetRegistryEntries(Battery).Where(b => b.Properties.Flag("BatteryInstalled") == true);

    /// <inheritdoc />
    private protected override BatterySnapshot[] Read(MacOSReader reader) =>
        [.. Batteries(reader).Select(battery => Map(battery.Properties, reader.HostName))];

    /// <summary>Reads one battery.</summary>
    /// <param name="battery">The properties of its driver.</param>
    /// <param name="host">The name of the computer.</param>
    /// <returns>The snapshot.</returns>
    private static BatterySnapshot Map(IReadOnlyDictionary<string, object?> battery, string? host)
    {
        var charging = battery.Flag("IsCharging");
        var external = battery.Flag("ExternalConnected");
        var name = battery.Text("DeviceName");
        return new BatterySnapshot
        {
            BatteryStatus = battery.Flag("FullyCharged") == true ? BatteryStatus.FullyCharged
                : charging == true ? BatteryStatus.Charging
                : external switch { true => BatteryStatus.ExternalPower, false => BatteryStatus.Discharging, _ => null },
            Caption = name,
            DeviceId = battery.Text("Serial") ?? battery.Text("BatterySerialNumber") ?? name,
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
