namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="FanSnapshot"/> from the hardware monitors in /sys/class/hwmon.</summary>
/// <param name="system">The system to read.</param>
public sealed class FanSnapshotProvider(ILinuxSystem system) : LinuxSnapshotProvider<FanSnapshot[]>(system)
{
    private const string Monitors = "/sys/class/hwmon";

    /// <inheritdoc />
    protected override string SourceName => Monitors;

    private protected override FanSnapshot[] Read(LinuxReader reader)
    {
        var fans = new List<FanSnapshot>();
        foreach (var monitor in reader.List(Monitors))
        {
            var path = $"{Monitors}/{monitor}";
            var files = reader.List(path);
            foreach (var file in files.Where(f =>
                f.StartsWith("fan", StringComparison.Ordinal) && f.EndsWith("_input", StringComparison.Ordinal)))
            {
                var fan = file[..^"_input".Length];
                var name = reader.Text($"{path}/{fan}_label") ?? $"{reader.Text($"{path}/name") ?? monitor} {fan}";
                fans.Add(new FanSnapshot
                {
                    ActiveCooling = true,
                    Caption = name,
                    DesiredSpeed = reader.Number($"{path}/{fan}_target"),
                    DeviceID = $"{monitor}/{fan}",
                    Name = name,
                    SystemName = reader.HostName,
                    VariableSpeed = files.Contains($"pwm{fan["fan".Length..]}"),
                });
            }
        }

        return [.. fans];
    }
}
