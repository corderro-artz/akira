using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="ComputerSystemSnapshot"/> from the platform device and the kernel.</summary>
/// <param name="system">The system to read.</param>
public sealed class ComputerSystemSnapshotProvider(IMacOSSystem system)
    : MacOSSnapshotProvider<ComputerSystemSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IOPlatformExpertDevice";

    private protected override ComputerSystemSnapshot Read(MacOSReader reader)
    {
        var platform = reader.Platform.Properties;
        var host = reader.HostName;
        return new ComputerSystemSnapshot
        {
            Caption = host,
            CurrentTimeZone = (short)TimeZoneInfo.Local.GetUtcOffset(DateTime.UtcNow).TotalMinutes,
            DNSHostName = host,
            HypervisorPresent = reader.KernelNumber("kern.hv_vmm_present") is { } present ? present != 0 : null,
            Manufacturer = platform.Text("manufacturer"),
            Model = platform.Text("model"),
            Name = host,
            NumberOfLogicalProcessors = Parse.UInt(reader.KernelNumber("hw.logicalcpu")),
            NumberOfProcessors = Parse.UInt(reader.KernelNumber("hw.packages")),
            // 1 = desktop, 2 = mobile. Newer model names no longer say which one it is.
            PCSystemType = BatterySnapshotProvider.Batteries(reader).Any() ? (ushort)2 : (ushort)1,
            SystemType = RuntimeInformation.OSArchitecture.ToString(),
            TotalPhysicalMemory = reader.KernelNumber("hw.memsize"),
        };
    }
}
