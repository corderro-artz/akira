namespace Vaporsoft.Akira.Linux;

/// <summary>Reads values for one snapshot from a Linux system.</summary>
internal sealed class LinuxReader(ILinuxSystem system, CancellationToken cancellationToken)
    : FileReader(cancellationToken)
{
    public ILinuxSystem System => system;

    public string? HostName => Text("/proc/sys/kernel/hostname");

    public TimeZoneInfo TimeZone =>
        TimeZones.Current(system.ReadLink("/etc/localtime"), Environment.GetEnvironmentVariable("TZ"));

    public byte[]? Bytes(string path) =>
        Allowed(path, () => system.ReadBytes(path)) is { Length: > 0 } bytes ? bytes : null;

    /// <summary>Reads <c>key=value</c> lines of a file that any user can replace.</summary>
    public Dictionary<string, string> UserKeyValues(string path) =>
        Parse.KeyValues(Allowed(path, () => system.ReadUserText(path))?.Split('\n') ?? [], '=');

    /// <summary>Returns the last segment of a link target, such as the driver a device links to.</summary>
    public string? LinkName(string path) => system.ReadLink(path)?.TrimEnd('/').Split('/')[^1];

    public ulong? Number(string path) => Parse.Number(Text(path));

    /// <summary>Reads what udev recorded about a block device, given its name in /sys/class/block.</summary>
    public Dictionary<string, string> Udev(string blockDevice)
    {
        var id = Text($"/sys/class/block/{blockDevice}/dev");
        return id is null
            ? []
            : Parse.KeyValues(
                Lines($"/run/udev/data/b{id}").Where(l => l.StartsWith("E:", StringComparison.Ordinal)).Select(l => l[2..]),
                '=');
    }

    protected override string? ReadFile(string path) => system.ReadText(path);

    protected override IReadOnlyList<string>? ListDirectory(string path) => system.List(path);
}
