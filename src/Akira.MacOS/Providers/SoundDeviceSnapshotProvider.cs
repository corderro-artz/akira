namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="SoundDeviceSnapshot"/>, including virtual devices added by applications.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class SoundDeviceSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<SoundDeviceSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "CoreAudio";

    /// <inheritdoc />
    private protected override SoundDeviceSnapshot[] Read(MacOSReader reader) =>
        [.. reader.System.GetAudioDevices().Select(device => new SoundDeviceSnapshot
        {
            Caption = device.Name,
            DeviceId = device.Id,
            Manufacturer = device.Manufacturer,
            Name = device.Name,
            ProductName = device.Name,
            SystemName = reader.HostName,
        })];
}
