using System.Collections;
using System.Text;
using Vaporsoft.Akira.Linux;

namespace Vaporsoft.Akira.Tests.Linux;

/// <summary>
/// An <see cref="ILinuxSystem"/> held in memory. Directories exist when something is in them.
/// Add files with a collection initializer: <c>{ "/proc/version", "text" }</c>.
/// </summary>
internal sealed class FakeLinuxSystem : ILinuxSystem, IEnumerable<string>
{
    private readonly Dictionary<string, byte[]> _files = [];
    private readonly Dictionary<string, string> _links = [];
    private readonly HashSet<string> _denied = [];

    public Dictionary<string, FileSystemSpace> Spaces { get; } = [];

    public List<InterfaceAddress> Addresses { get; } = [];

    public Dictionary<(string Card, uint Id), LinuxDisplayMode> DisplayModes { get; } = [];
    public LinuxDisplayMode? GetDisplayMode(string card, uint connectorId) => DisplayModes.GetValueOrDefault((card, connectorId));

    public void Add(string path, string text) => _files[path] = Encoding.UTF8.GetBytes(text);

    public void Add(string path, byte[] bytes) => _files[path] = bytes;

    public FakeLinuxSystem Link(string path, string target)
    {
        _links[path] = target;
        return this;
    }

    public FakeLinuxSystem Deny(string path)
    {
        _denied.Add(path);
        return this;
    }

    public byte[]? ReadBytes(string path)
    {
        Check(path);
        return _files.GetValueOrDefault(path);
    }

    public Func<string?>? ReadStat { get; set; }

    public string? ReadText(string path)
    {
        if (path == "/proc/stat" && ReadStat is not null)
            return ReadStat();
        return ReadBytes(path) is { } bytes ? Encoding.UTF8.GetString(bytes) : null;
    }

    public string? ReadUserText(string path) => ReadText(path);

    public IReadOnlyList<string>? List(string directory)
    {
        Check(directory);
        var prefix = directory + "/";
        var names = _files.Keys.Concat(_links.Keys).Concat(_denied)
            .Where(path => path.StartsWith(prefix, StringComparison.Ordinal))
            .Select(path => path[prefix.Length..].Split('/')[0])
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
        return names.Length == 0 ? null : names;
    }

    public string? ReadLink(string path) => _links.GetValueOrDefault(path);

    public FileSystemSpace? GetSpace(string mountPoint) =>
        Spaces.TryGetValue(mountPoint, out var space) ? space : null;

    public IReadOnlyList<InterfaceAddress> GetInterfaceAddresses() => Addresses;

    public IEnumerator<string> GetEnumerator() => _files.Keys.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    private void Check(string path)
    {
        if (_denied.Contains(path))
            throw new UnauthorizedAccessException($"Access to the path '{path}' is denied.");
    }
}
