using System.Text;
using Vaporsoft.Akira.MacOS;

namespace Vaporsoft.Akira.Tests.MacOS;

/// <summary>An <see cref="IMacOSSystem"/> held in memory. Directories exist when something is in them.</summary>
internal sealed class FakeMacOSSystem : IMacOSSystem
{
    private readonly HashSet<string> _denied = [];

    public Dictionary<string, string> Files { get; init; } = [];

    public Dictionary<string, Dictionary<string, object?>> PropertyLists { get; init; } = [];

    /// <summary>Values are a string, an int, a long, or bytes.</summary>
    public Dictionary<string, object> Kernel { get; init; } = [];

    /// <summary>Entries by the class they are asked for.</summary>
    public Dictionary<string, RegistryEntry[]> Registry { get; init; } = [];

    public Dictionary<string, RegistryEntry> RegistryPaths { get; init; } = [];

    public Dictionary<string, double>? Sensors { get; init; }

    public MountedFileSystem[] Mounts { get; init; } = [];

    public NetworkInterfaceInfo[] Interfaces { get; init; } = [];

    public ProcessInfo[] Processes { get; init; } = [];

    public UserInfo[] Users { get; init; } = [];

    public DisplayInfo[] Displays { get; init; } = [];

    public AudioDeviceInfo[] AudioDevices { get; init; } = [];

    public Dictionary<string, string> Environment { get; init; } = [];

    /// <summary>The real paths of files that are links.</summary>
    public Dictionary<string, string> Links { get; init; } = [];

    public FakeMacOSSystem Deny(string path)
    {
        _denied.Add(path);
        return this;
    }

    public string ResolvePath(string path) => Links.GetValueOrDefault(path, path);

    public string? ReadText(string path)
    {
        Check(path);
        return Files.GetValueOrDefault(path);
    }

    public IReadOnlyDictionary<string, object?>? ReadPropertyList(string path)
    {
        Check(path);
        return PropertyLists.GetValueOrDefault(path);
    }

    public IReadOnlyList<string>? List(string directory)
    {
        Check(directory);
        var prefix = directory + "/";
        var names = Files.Keys.Concat(PropertyLists.Keys).Concat(_denied)
            .Where(path => path.StartsWith(prefix, StringComparison.Ordinal))
            .Select(path => path[prefix.Length..].Split('/')[0])
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
        return names.Length == 0 ? null : names;
    }

    public Func<(uint User, uint System, uint Idle, uint Nice)?>? ProcessorTicks { get; set; }

    public (uint User, uint System, uint Idle, uint Nice)? ReadProcessorTicks() => ProcessorTicks?.Invoke();

    public byte[]? ReadKernelValue(string name) => Kernel.GetValueOrDefault(name) switch
    {
        null => null,
        string text => Encoding.UTF8.GetBytes(text + "\0"),
        int number => BitConverter.GetBytes(number),
        long number => BitConverter.GetBytes(number),
        var bytes => (byte[])bytes,
    };

    public IReadOnlyList<RegistryEntry> GetRegistryEntries(string className) =>
        Registry.GetValueOrDefault(className) ?? [];

    public RegistryEntry? GetRegistryEntry(string path) => RegistryPaths.GetValueOrDefault(path);

    public IReadOnlyDictionary<string, double>? ReadSensors(char prefix) =>
        Sensors?.Where(s => s.Key[0] == prefix).ToDictionary();

    public IReadOnlyList<MountedFileSystem> GetMounts() => Mounts;

    public IReadOnlyList<NetworkInterfaceInfo> GetNetworkInterfaces() => Interfaces;

    public IReadOnlyList<ProcessInfo> GetProcesses(bool includeArguments) =>
        includeArguments ? Processes : [.. Processes.Select(p => p with { Arguments = null })];

    public IReadOnlyList<UserInfo> GetUsers() => Users;

    public IReadOnlyList<DisplayInfo> GetDisplays() => Displays;

    public IReadOnlyList<AudioDeviceInfo> GetAudioDevices() => AudioDevices;

    public IReadOnlyDictionary<string, string> GetEnvironment() => Environment;

    private void Check(string path)
    {
        if (_denied.Contains(path))
            throw new UnauthorizedAccessException($"Access to the path '{path}' is denied.");
    }
}
