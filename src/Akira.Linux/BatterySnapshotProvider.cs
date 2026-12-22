namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="BatterySnapshot"/> from /sys/class/power_supply.</summary>
/// <param name="system">The system to read.</param>
public sealed class BatterySnapshotProvider(ILinuxSystem system) : LinuxSnapshotProvider<BatterySnapshot[]>(system)
{
    private const string Supplies = "/sys/class/power_supply";

    /// <inheritdoc />
    protected override string SourceName => Supplies;

    private protected override BatterySnapshot[] Read(LinuxReader reader) =>
        [.. from name in reader.List(Supplies)
            let path = $"{Supplies}/{name}"
            where reader.Text($"{path}/type") == "Battery"
            // Batteries of wireless mice and similar devices do not power the machine.
            where reader.Text($"{path}/scope") != "Device"
            select Map(reader, name, path)];

    private static BatterySnapshot Map(LinuxReader reader, string name, string path)
    {
        var status = reader.Text($"{path}/status");
        var voltage = reader.Number($"{path}/voltage_min_design");
        var now = Energy("now");
        var full = Energy("full");
        var power = reader.Number($"{path}/power_now")
            ?? reader.Number($"{path}/current_now") * reader.Number($"{path}/voltage_now") / 1_000_000;
        return new BatterySnapshot
        {
            BatteryStatus = status switch
            {
                "Discharging" => 1,
                "Not charging" => 2,
                "Full" => 3,
                "Charging" => 6,
                _ => null,
            },
            Caption = reader.Text($"{path}/model_name"),
            Chemistry = reader.Text($"{path}/technology") switch
            {
                "NiCd" => 4,
                "NiMH" => 5,
                "Li-ion" => 6,
                "Li-poly" => 8,
                _ => null,
            },
            DesignCapacity = Parse.UInt(Energy("full_design") / 1000),
            DesignVoltage = voltage / 1000,
            DeviceID = name,
            EstimatedChargeRemaining = Parse.UShort(reader.Number($"{path}/capacity")),
            EstimatedRunTime = status == "Discharging" ? Minutes(now) : null,
            FullChargeCapacity = Parse.UInt(full / 1000),
            Name = reader.Text($"{path}/model_name"),
            SystemName = reader.HostName,
            TimeToFullCharge = status == "Charging" && full >= now ? Minutes(full - now) : null,
        };

        // In microwatt-hours. Some batteries report charge in microampere-hours instead.
        ulong? Energy(string kind) =>
            reader.Number($"{path}/energy_{kind}") ?? reader.Number($"{path}/charge_{kind}") * voltage / 1_000_000;

        uint? Minutes(ulong? energy) => power is null or 0 ? null : Parse.UInt(energy * 60 / power);
    }
}
