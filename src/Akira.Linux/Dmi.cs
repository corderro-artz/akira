namespace Vaporsoft.Akira.Linux;

/// <summary>Firmware (SMBIOS) values the kernel exposes. Serial numbers need root.</summary>
internal static class Dmi
{
    public const string Path = "/sys/class/dmi/id";

    public static string? Value(LinuxReader reader, string name) => reader.Text($"{Path}/{name}");
}
