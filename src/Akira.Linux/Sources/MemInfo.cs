namespace Vaporsoft.Akira.Linux;

/// <summary>Reads /proc/meminfo.</summary>
internal static class MemInfo
{
    /// <summary>Reads all values.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>The values as text, by name.</returns>
    public static Dictionary<string, string> Read(LinuxReader reader) => reader.KeyValues("/proc/meminfo", ':');

    /// <summary>Returns a size. The file has them in kilobytes, such as <c>16384 kB</c>.</summary>
    /// <param name="values">The values that <see cref="Read"/> returned.</param>
    /// <param name="key">The name of the value, such as <c>MemTotal</c>.</param>
    /// <returns>The size in bytes, or <c>null</c> if the file does not have it.</returns>
    public static ulong? Bytes(Dictionary<string, string> values, string key) =>
        Parse.LeadingNumber(values.Get(key)) * 1024;
}
