using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="ComputerSystemSnapshot"/> from the platform device and the kernel.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ComputerSystemSnapshotProvider(IMacOSSystem? system = null)
    : MacOSSnapshotProvider<ComputerSystemSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "IOPlatformExpertDevice";

    /// <inheritdoc />
    private protected override ComputerSystemSnapshot Read(MacOSReader reader)
    {
        var platform = reader.Platform.Properties;
        var host = reader.HostName;
        return new ComputerSystemSnapshot
        {
            Caption = host,
            CurrentTimeZone = (short)reader.TimeZone.GetUtcOffset(DateTime.UtcNow).TotalMinutes,
            DnsHostName = host,
            HypervisorPresent = reader.KernelNumber("kern.hv_vmm_present") is { } present ? present != 0 : null,
            Manufacturer = platform.Text("manufacturer"),
            Model = platform.Text("model"),
            Name = host,
            NumberOfLogicalProcessors = Parse.UInt(reader.KernelNumber("hw.logicalcpu")),
            NumberOfProcessors = Parse.UInt(reader.KernelNumber("hw.packages")),
            // Newer model names no longer say which one it is.
            PCSystemType = BatterySnapshotProvider.Batteries(reader).Any() ? PCSystemType.Mobile : PCSystemType.Desktop,
            SystemType = RuntimeInformation.OSArchitecture.ToString(),
            TotalPhysicalMemory = reader.KernelNumber("hw.memsize"),
        };
    }
}
