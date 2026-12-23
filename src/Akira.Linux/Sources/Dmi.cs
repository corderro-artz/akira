namespace Vaporsoft.Akira.Linux;

/// <summary>Firmware (SMBIOS) values the kernel exposes. Serial numbers need root.</summary>
internal static class Dmi
{
    /// <summary>The directory with one file for each value.</summary>
    public const string Path = "/sys/class/dmi/id";

    /// <summary>Reads one value.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <param name="name">The name of the file, such as <c>product_name</c>.</param>
    /// <returns>The value, or <c>null</c> if there is none.</returns>
    public static string? Value(LinuxReader reader, string name) => reader.Text($"{Path}/{name}");
}
