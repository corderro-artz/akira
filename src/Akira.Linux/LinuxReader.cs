using System.Globalization;

namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Reads values for one snapshot. A missing value is <c>null</c>. A value the current user
/// may not read is also <c>null</c>, and adds a warning that marks the result as partial.
/// </summary>
internal sealed class LinuxReader(ILinuxSystem system, CancellationToken cancellationToken)
{
    private readonly SortedSet<string> _denied = new(StringComparer.Ordinal);
    private readonly List<string> _warnings = [];

    public ILinuxSystem System => system;

    public IReadOnlyList<string> Warnings =>
        [.. _denied.Select(path => $"{path}: permission denied"), .. _warnings];

    public string? HostName => Text("/proc/sys/kernel/hostname");

    public void Warn(string warning) => _warnings.Add(warning);

    /// <summary>Stops with an unsupported result if the kernel or system does not provide a path.</summary>
    public void RequireDirectory(string path)
    {
        if (system.List(path) is null)
            throw new LinuxSourceMissingException(path);
    }

    public string? Text(string path)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            var text = system.ReadText(path)?.Trim('\0', ' ', '\t', '\r', '\n');
            return string.IsNullOrEmpty(text) ? null : text;
        }
        catch (UnauthorizedAccessException)
        {
            _denied.Add(path);
            return null;
        }
    }

    public string[] Lines(string path) =>
        Text(path)?.Split('\n').Select(line => line.TrimEnd('\r')).ToArray() ?? [];

    public byte[]? Bytes(string path)
    {
        try
        {
            return system.ReadBytes(path) is { Length: > 0 } bytes ? bytes : null;
        }
        catch (UnauthorizedAccessException)
        {
            _denied.Add(path);
            return null;
        }
    }

    public IReadOnlyList<string> List(string directory)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            return system.List(directory) ?? [];
        }
        catch (UnauthorizedAccessException)
        {
            _denied.Add(directory);
            return [];
        }
    }

    /// <summary>Returns the last segment of a link target, such as the driver a device links to.</summary>
    public string? LinkName(string path) => system.ReadLink(path)?.TrimEnd('/').Split('/')[^1];

    public ulong? Number(string path) => Parse.Number(Text(path));

    /// <summary>Reads <c>key=value</c> or <c>key: value</c> lines. The first of a repeated key wins.</summary>
    public Dictionary<string, string> KeyValues(string path, char separator) =>
        Parse.KeyValues(Lines(path), separator);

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
}

/// <summary>The system does not provide the source a provider needs.</summary>
internal sealed class LinuxSourceMissingException(string path)
    : Exception($"{path} is not available on this system.");

internal static class Parse
{
    public static ulong? Number(string? text) =>
        ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;

    public static long? Signed(string? text) =>
        long.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>Parses the number at the start of a value with a unit, such as <c>512 KB</c> or <c>512K</c>.</summary>
    public static ulong? LeadingNumber(string? text)
    {
        if (text is null) return null;
        var length = text.TakeWhile(char.IsAsciiDigit).Count();
        return Number(text[..length]);
    }

    /// <summary>Converts to <see cref="uint"/>, using its largest value when the number does not fit.</summary>
    public static uint? UInt(ulong? value) => value is { } v ? (uint)Math.Min(v, uint.MaxValue) : null;

    public static ushort? UShort(ulong? value) => value is { } v ? (ushort)Math.Min(v, ushort.MaxValue) : null;

    public static Dictionary<string, string> KeyValues(IEnumerable<string> lines, char separator)
    {
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var line in lines)
        {
            var index = line.IndexOf(separator);
            if (index > 0 && !line.StartsWith('#'))
                values.TryAdd(line[..index].Trim(), line[(index + 1)..].Trim());
        }

        return values;
    }

    public static string? Get(this Dictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var value) && value.Length > 0 ? value : null;

    /// <summary>Removes the shell quotes used by files such as /etc/os-release.</summary>
    public static string? Unquote(string? text) =>
        text is ['"' or '\'', .., var last] && last == text[0] ? text[1..^1] : text;
}
