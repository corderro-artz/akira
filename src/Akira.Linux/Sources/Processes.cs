namespace Vaporsoft.Akira.Linux;

/// <summary>The processes and the start time of the system, from /proc.</summary>
internal static class Processes
{
    /// <summary>Lists the running processes.</summary>
    /// <param name="reader">Reads the directory.</param>
    /// <returns>The process IDs, as text.</returns>
    public static IEnumerable<string> Ids(LinuxReader reader) =>
        reader.List("/proc").Where(name => name.All(char.IsAsciiDigit));

    /// <summary>Reads when the system started.</summary>
    /// <param name="reader">Reads the file.</param>
    /// <returns>The time, or <c>null</c> if it is not known.</returns>
    public static DateTimeOffset? BootTime(LinuxReader reader) =>
        Parse.Signed(reader.KeyValues("/proc/stat", ' ').Get("btime")) is { } seconds
            ? DateTimeOffset.FromUnixTimeSeconds(seconds)
            : null;
}
