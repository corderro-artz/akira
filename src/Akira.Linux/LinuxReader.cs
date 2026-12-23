namespace Vaporsoft.Akira.Linux;

/// <summary>Reads values for one snapshot from a Linux system.</summary>
/// <param name="system">The system to read.</param>
/// <param name="cancellationToken">Stops the snapshot before the next value is read.</param>
internal sealed class LinuxReader(ILinuxSystem system, CancellationToken cancellationToken)
    : FileReader(cancellationToken)
{
    /// <summary>The system to read.</summary>
    public ILinuxSystem System => system;

    /// <summary>The name of the computer.</summary>
    public string? HostName => Text("/proc/sys/kernel/hostname");

    /// <summary>The current time zone. <see cref="TimeZoneInfo.Local"/> does not follow changes.</summary>
    public TimeZoneInfo TimeZone =>
        TimeZones.Current(system.ReadLink("/etc/localtime"), Environment.GetEnvironmentVariable("TZ"));

    /// <summary>Reads the bytes of a file.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The bytes, or <c>null</c> if there are none.</returns>
    public byte[]? Bytes(string path) =>
        Allowed(path, () => system.ReadBytes(path)) is { Length: > 0 } bytes ? bytes : null;

    /// <summary>Reads <c>key=value</c> lines of a file that any user can replace.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The values, by key.</returns>
    public Dictionary<string, string> UserKeyValues(string path) =>
        Parse.KeyValues(Allowed(path, () => system.ReadUserText(path))?.Split('\n') ?? [], '=');

    /// <summary>Returns the last segment of a link target, such as the driver a device links to.</summary>
    /// <param name="path">Full path of the link.</param>
    /// <returns>The name, or <c>null</c> if there is no such link.</returns>
    public string? LinkName(string path) => system.ReadLink(path)?.TrimEnd('/').Split('/')[^1];

    /// <summary>Reads a file that holds one number.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The number, or <c>null</c> if there is none.</returns>
    public ulong? Number(string path) => Parse.Number(Text(path));

    /// <summary>Reads what udev recorded about a block device, given its name in /sys/class/block.</summary>
    /// <param name="blockDevice">The name, such as <c>sda1</c>.</param>
    /// <returns>The values, by key.</returns>
    public Dictionary<string, string> Udev(string blockDevice)
    {
        var id = Text($"/sys/class/block/{blockDevice}/dev");
        return id is null
            ? []
            : Parse.KeyValues(
                Lines($"/run/udev/data/b{id}").Where(l => l.StartsWith("E:", StringComparison.Ordinal)).Select(l => l[2..]),
                '=');
    }

    /// <inheritdoc />
    protected override string? ReadFile(string path) => system.ReadText(path);

    /// <inheritdoc />
    protected override IReadOnlyList<string>? ListDirectory(string path) => system.List(path);
}
