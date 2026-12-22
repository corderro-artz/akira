namespace Vaporsoft.Akira.Linux;

internal static class Processes
{
    public static IEnumerable<string> Ids(LinuxReader reader) =>
        reader.List("/proc").Where(name => name.All(char.IsAsciiDigit));

    public static DateTimeOffset? BootTime(LinuxReader reader) =>
        Parse.Signed(reader.KeyValues("/proc/stat", ' ').Get("btime")) is { } seconds
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;
}
