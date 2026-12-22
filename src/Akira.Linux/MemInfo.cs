namespace Vaporsoft.Akira.Linux;

internal static class MemInfo
{
    public static Dictionary<string, string> Read(LinuxReader reader) => reader.KeyValues("/proc/meminfo", ':');

    public static ulong? Kilobytes(Dictionary<string, string> values, string key) =>
        Parse.LeadingNumber(values.Get(key));
}
