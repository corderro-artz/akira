using System.Buffers.Binary;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads values for one snapshot from a macOS system.</summary>
/// <param name="system">The system to read.</param>
/// <param name="cancellationToken">Stops the snapshot before the next value is read.</param>
internal sealed class MacOSReader(IMacOSSystem system, CancellationToken cancellationToken)
    : FileReader(cancellationToken)
{
    /// <summary>The system to read.</summary>
    public IMacOSSystem System => system;

    /// <summary>The name of the computer.</summary>
    public string? HostName => KernelText("kern.hostname");

    /// <summary>The current time zone. <see cref="TimeZoneInfo.Local"/> does not follow changes.</summary>
    public TimeZoneInfo TimeZone =>
        TimeZones.Current(system.ResolvePath("/etc/localtime"), Environment.GetEnvironmentVariable("TZ"));

    /// <summary>The device that stands for the machine itself.</summary>
    public RegistryEntry Platform => system.GetRegistryEntries("IOPlatformExpertDevice") is [var platform, ..]
        ? platform
        : throw new SourceMissingException("IOPlatformExpertDevice");

    /// <summary>Reads a text of the kernel.</summary>
    /// <param name="name">The name of the value, such as <c>kern.hostname</c>.</param>
    /// <returns>The text, or <c>null</c> if there is none.</returns>
    public string? KernelText(string name) => system.ReadKernelValue(name) is { } value ? Properties.Text(value) : null;

    /// <summary>Reads a number of the kernel.</summary>
    /// <param name="name">The name of the value, such as <c>hw.memsize</c>.</param>
    /// <returns>The number, or <c>null</c> if there is none.</returns>
    public ulong? KernelNumber(string name) => KernelNumbers(name) is [var number, ..] ? number : null;

    /// <summary>Reads a value made of 64-bit numbers, or of one 32-bit number.</summary>
    /// <param name="name">The name of the value, such as <c>vm.swapusage</c>.</param>
    /// <returns>The numbers, or none if the kernel does not have the value.</returns>
    public ulong[] KernelNumbers(string name) => system.ReadKernelValue(name) switch
    {
        null => [],
        { Length: 4 } value => [BinaryPrimitives.ReadUInt32LittleEndian(value)],
        var value => [.. value.Chunk(8).Where(c => c.Length == 8).Select(c => BinaryPrimitives.ReadUInt64LittleEndian(c))],
    };

    /// <summary>Reads a property list.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The values, or <c>null</c> if there is no such file.</returns>
    public IReadOnlyDictionary<string, object?>? PropertyList(string path) =>
        Allowed(path, () => system.ReadPropertyList(path));

    /// <inheritdoc />
    protected override string? ReadFile(string path) => system.ReadText(path);

    /// <inheritdoc />
    protected override IReadOnlyList<string>? ListDirectory(string path) => system.List(path);
}
