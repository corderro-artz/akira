using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="ComputerSystemSnapshot"/> from /proc and /sys/class/dmi/id.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
public sealed class ComputerSystemSnapshotProvider(ILinuxSystem? system = null)
    : LinuxSnapshotProvider<ComputerSystemSnapshot>(system)
{
    /// <inheritdoc />
    protected override string SourceName => Dmi.Path;

    /// <inheritdoc />
    private protected override ComputerSystemSnapshot Read(LinuxReader reader)
    {
        var host = reader.HostName;
        var domain = reader.Text("/proc/sys/kernel/domainname");
        var packages = CpuInfo.Read(reader);
        return new ComputerSystemSnapshot
        {
            Caption = host,
            ChassisSkuNumber = Dmi.Value(reader, "chassis_sku"),
            CurrentTimeZone = (short)reader.TimeZone.GetUtcOffset(DateTime.UtcNow).TotalMinutes,
            DnsHostName = host,
            Domain = domain is "(none)" ? null : domain,
            // Only x86 processors report this.
            HypervisorPresent = packages is [var first, ..] && first["flags"] is not null ? first.HasFlag("hypervisor") : null,
            Manufacturer = Dmi.Value(reader, "sys_vendor"),
            // ARM boards often describe themselves in the device tree instead of SMBIOS.
            Model = Dmi.Value(reader, "product_name") ?? reader.Text("/proc/device-tree/model"),
            Name = host,
            NumberOfLogicalProcessors = packages.Count == 0 ? null : (uint)packages.Sum(p => p.Processors.Count),
            NumberOfProcessors = packages.Count == 0 || packages.Any(package => package.Id == "?") ? null : (uint)packages.Count,
            PCSystemType = SystemType(reader.Number($"{Dmi.Path}/chassis_type")),
            SystemFamily = Dmi.Value(reader, "product_family"),
            SystemSkuNumber = Dmi.Value(reader, "product_sku"),
            SystemType = RuntimeInformation.OSArchitecture.ToString(),
            TotalPhysicalMemory = MemInfo.Bytes(MemInfo.Read(reader), "MemTotal"),
        };
    }

    /// <summary>Finds the kind of computer from the type of its case in the SMBIOS table.</summary>
    /// <param name="chassis">The chassis type.</param>
    /// <returns>The kind of computer, or <c>null</c> if the case does not show it.</returns>
    private static PCSystemType? SystemType(ulong? chassis) => chassis switch
    {
        3 or 4 or 5 or 6 or 7 or 13 or 15 or 16 or 35 or 36 => PCSystemType.Desktop,
        8 or 9 or 10 or 11 or 14 or 30 or 31 or 32 => PCSystemType.Mobile,
        17 or 23 or 28 or 29 => PCSystemType.EnterpriseServer,
        _ => null,
    };
}
