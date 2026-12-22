namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="SoundDeviceSnapshot"/>, including virtual devices added by applications.</summary>
/// <param name="system">The system to read.</param>
public sealed class SoundDeviceSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<SoundDeviceSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "CoreAudio";

    private protected override SoundDeviceSnapshot[] Read(MacOSReader reader) =>
        [.. reader.System.GetAudioDevices().Select(device => new SoundDeviceSnapshot
        {
            Caption = device.Name,
            DeviceID = device.Id,
            Manufacturer = device.Manufacturer,
            Name = device.Name,
            ProductName = device.Name,
            SystemName = reader.HostName,
        })];
}
