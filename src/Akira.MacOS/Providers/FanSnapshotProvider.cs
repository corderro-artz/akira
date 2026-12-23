namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="FanSnapshot"/> from the system management controller.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class FanSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<FanSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "AppleSMC";

    /// <inheritdoc />
    private protected override FanSnapshot[] Read(MacOSReader reader)
    {
        var sensors = reader.System.ReadSensors('F') ?? throw new SourceMissingException(SourceName);
        // Each fan has keys such as F0Ac for its actual speed. Fans that do not exist have none.
        return [.. Enumerable.Range(0, 10).Where(n => sensors.ContainsKey($"F{n}Ac")).Select(number =>
        {
            var name = $"Fan {number}";
            return new FanSnapshot
            {
                ActiveCooling = true,
                Caption = name,
                DesiredSpeed = Speed("Tg"),
                DeviceId = $"F{number}",
                Name = name,
                SystemName = reader.HostName,
                VariableSpeed = Speed("Mn") is { } minimum && Speed("Mx") is { } maximum ? minimum < maximum : null,
            };

            ulong? Speed(string kind) =>
                sensors.TryGetValue($"F{number}{kind}", out var value) && value >= 0 ? (ulong)value : null;
        })];
    }
}
