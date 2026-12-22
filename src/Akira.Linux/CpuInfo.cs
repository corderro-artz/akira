namespace Vaporsoft.Akira.Linux;

/// <summary>One physical processor, with the /proc/cpuinfo entry of each logical processor in it.</summary>
internal sealed record CpuPackage(string Id, IReadOnlyList<Dictionary<string, string>> Processors)
{
    private readonly HashSet<string> _flags =
        [.. (Processors[0].Get("flags") ?? Processors[0].Get("Features") ?? "").Split(' ')];

    public string? this[string key] => Processors[0].Get(key);

    public bool HasFlag(string flag) => _flags.Contains(flag);
}

internal static class CpuInfo
{
    public const string Path = "/proc/cpuinfo";

    public static IReadOnlyList<CpuPackage> Read(LinuxReader reader) =>
        [.. (reader.Text(Path) ?? "")
            .Split("\n\n", StringSplitOptions.RemoveEmptyEntries)
            .Select(block => Parse.KeyValues(block.Split('\n'), ':'))
            // ARM kernels end with a block about the board, which has no processor number.
            .Where(entry => entry.ContainsKey("processor"))
            .GroupBy(entry => entry.Get("physical id")
                ?? reader.Text($"/sys/devices/system/cpu/cpu{entry["processor"]}/topology/physical_package_id")
                ?? "0")
            .Select(group => new CpuPackage(group.Key, [.. group]))];
}
