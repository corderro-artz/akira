using System.Buffers.Binary;
using System.Text;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads values for one snapshot from a macOS system.</summary>
internal sealed class MacOSReader(IMacOSSystem system, CancellationToken cancellationToken)
    : FileReader(cancellationToken)
{
    public IMacOSSystem System => system;

    public string? HostName => KernelText("kern.hostname");

    public TimeZoneInfo TimeZone =>
        TimeZones.Current(system.ResolvePath("/etc/localtime"), Environment.GetEnvironmentVariable("TZ"));

    /// <summary>The device that stands for the machine itself.</summary>
    public RegistryEntry Platform => system.GetRegistryEntries("IOPlatformExpertDevice") is [var platform, ..]
        ? platform
        : throw new SourceMissingException("IOPlatformExpertDevice");

    public string? KernelText(string name) => system.ReadKernelValue(name) is { } value ? Properties.Text(value) : null;

    public ulong? KernelNumber(string name) => KernelNumbers(name) is [var number, ..] ? number : null;

    /// <summary>Reads a value made of 64-bit numbers, or of one 32-bit number.</summary>
    public ulong[] KernelNumbers(string name) => system.ReadKernelValue(name) switch
    {
        null => [],
        { Length: 4 } value => [BinaryPrimitives.ReadUInt32LittleEndian(value)],
        var value => [.. value.Chunk(8).Where(c => c.Length == 8).Select(c => BinaryPrimitives.ReadUInt64LittleEndian(c))],
    };

    public IReadOnlyDictionary<string, object?>? PropertyList(string path) =>
        Allowed(path, () => system.ReadPropertyList(path));

    protected override string? ReadFile(string path) => system.ReadText(path);

    protected override IReadOnlyList<string>? ListDirectory(string path) => system.List(path);
}

/// <summary>Reads values from property lists and the registry. A missing value is <c>null</c>.</summary>
internal static class Properties
{
    /// <summary>Returns text, which the registry stores as a string or as bytes that end with zero.</summary>
    public static string? Text(this IReadOnlyDictionary<string, object?> properties, string key) => properties.GetValueOrDefault(key) switch
    {
        string text => text.Trim() is { Length: > 0 } trimmed ? trimmed : null,
        byte[] bytes => Text(bytes),
        _ => null,
    };

    public static string? Text(byte[] bytes)
    {
        var end = Array.IndexOf(bytes, (byte)0);
        var text = Encoding.UTF8.GetString(bytes, 0, end < 0 ? bytes.Length : end).Trim();
        return text.Length > 0 ? text : null;
    }

    public static ulong? Number(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.GetValueOrDefault(key) is long number and >= 0 ? (ulong)number : null;

    public static bool? Flag(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.GetValueOrDefault(key) as bool?;

    public static IReadOnlyDictionary<string, object?> Group(this IReadOnlyDictionary<string, object?> properties, string key) =>
        properties.GetValueOrDefault(key) as IReadOnlyDictionary<string, object?> ?? new Dictionary<string, object?>();

    /// <summary>Returns the entry and the devices and drivers above it, nearest first.</summary>
    public static IEnumerable<RegistryEntry> WithParents(this RegistryEntry entry)
    {
        for (var current = entry; current is not null; current = current.Parent)
            yield return current;
    }
}
