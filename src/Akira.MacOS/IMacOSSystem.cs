using System.Net;

namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// The parts of macOS that the providers read. Behind an interface so tests can supply values
/// without a real machine.
/// </summary>
/// <remarks>A new version can add members, so an implementation may need changes to update.</remarks>
public interface IMacOSSystem
{
    /// <summary>Returns the text of a file, or <c>null</c> if it does not exist.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The text.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not read the file.</exception>
    string? ReadText(string path);

    /// <summary>Returns the names in a directory, sorted, or <c>null</c> if it does not exist.</summary>
    /// <param name="directory">Full path of the directory.</param>
    /// <returns>The names of the files and directories in it, without their path.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not list the directory.</exception>
    IReadOnlyList<string>? List(string directory);

    /// <summary>Follows all links in a path.</summary>
    /// <param name="path">Full path of a file.</param>
    /// <returns>The path of the real file, or <paramref name="path"/> itself if there is none.</returns>
    string ResolvePath(string path);

    /// <summary>
    /// Returns the values in a property list file, or <c>null</c> if it does not exist, is not valid
    /// or is larger than 1 MB. The values have the same types as those of <see cref="RegistryEntry.Properties"/>.
    /// </summary>
    /// <param name="path">Full path of the file, in XML or binary format.</param>
    /// <returns>The values by key.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not read the file.</exception>
    IReadOnlyDictionary<string, object?>? ReadPropertyList(string path);

    /// <summary>Returns a value of the kernel, or <c>null</c> if it has none with this name.</summary>
    /// <param name="name">Name as in the <c>sysctl</c> command, such as <c>hw.memsize</c>.</param>
    /// <returns>The value as stored by the kernel.</returns>
    byte[]? ReadKernelValue(string name);

    /// <summary>Reads cumulative processor ticks for the whole machine from Mach.</summary>
    /// <returns>Ticks by state, or <c>null</c> if unavailable.</returns>
    (uint User, uint System, uint Idle, uint Nice)? ReadProcessorTicks() => null;

    /// <summary>Returns the devices and drivers of a class, or of one derived from it.</summary>
    /// <param name="className">Class name, such as <c>IOMedia</c>.</param>
    /// <returns>The entries in the IOKit registry.</returns>
    IReadOnlyList<RegistryEntry> GetRegistryEntries(string className);

    /// <summary>Returns the entry at a path in the IOKit registry, or <c>null</c> if there is none.</summary>
    /// <param name="path">Path with its plane, such as <c>IODeviceTree:/chosen</c>.</param>
    /// <returns>The entry, without its parents.</returns>
    RegistryEntry? GetRegistryEntry(string path);

    /// <summary>
    /// Returns the values of the sensors whose key starts with a letter, or <c>null</c> if the
    /// machine has no system management controller that can be read.
    /// </summary>
    /// <param name="prefix">First letter: <c>F</c> for fans, <c>T</c> for temperatures.</param>
    /// <returns>The values by key.</returns>
    IReadOnlyDictionary<string, double>? ReadSensors(char prefix);

    /// <summary>Returns the mounted file systems.</summary>
    /// <returns>One item for each mount point.</returns>
    IReadOnlyList<MountedFileSystem> GetMounts();

    /// <summary>Returns the network interfaces.</summary>
    /// <returns>One item for each interface, including loopback.</returns>
    IReadOnlyList<NetworkInterfaceInfo> GetNetworkInterfaces();

    /// <summary>Returns the running processes.</summary>
    /// <param name="includeArguments">Whether to read command line arguments, which can contain secrets.</param>
    /// <returns>One item for each process.</returns>
    IReadOnlyList<ProcessInfo> GetProcesses(bool includeArguments);

    /// <summary>Returns the user accounts.</summary>
    /// <returns>One item for each account, including those of the system.</returns>
    IReadOnlyList<UserInfo> GetUsers();

    /// <summary>Returns the connected displays.</summary>
    /// <returns>One item for each display.</returns>
    IReadOnlyList<DisplayInfo> GetDisplays();

    /// <summary>Returns the devices that play or record sound.</summary>
    /// <returns>One item for each device.</returns>
    IReadOnlyList<AudioDeviceInfo> GetAudioDevices();

    /// <summary>Returns the environment variables of this process.</summary>
    /// <returns>The values by name.</returns>
    IReadOnlyDictionary<string, string> GetEnvironment();
}

/// <summary>A device or driver in the IOKit registry.</summary>
/// <param name="Name">Name of the entry.</param>
/// <param name="ClassName">Class of the driver object.</param>
/// <param name="Properties">
/// Values by key. Each is a <see cref="string"/>, <see cref="bool"/>, <see cref="long"/>,
/// <see cref="double"/>, <see cref="DateTime"/>, byte array, object array, or a dictionary like this one.
/// </param>
/// <param name="Parent">The device or driver that provides this one, or <c>null</c> at the top.</param>
public sealed record RegistryEntry(
    string Name, string ClassName, IReadOnlyDictionary<string, object?> Properties, RegistryEntry? Parent = null);

/// <summary>A mounted file system.</summary>
/// <param name="Device">What is mounted, such as <c>/dev/disk1s1</c> or the address of a share.</param>
/// <param name="Path">Where it is mounted.</param>
/// <param name="FileSystem">Type, such as <c>apfs</c>.</param>
public sealed record MountedFileSystem(string Device, string Path, string FileSystem)
{
    /// <summary>Whether files can only be read.</summary>
    public bool ReadOnly { get; init; }

    /// <summary>Whether it is on this machine, and not on a server.</summary>
    public bool Local { get; init; } = true;

    /// <summary>Whether macOS hides it from the user, as it does for its own volumes.</summary>
    public bool Hidden { get; init; }

    /// <summary>Block size in bytes.</summary>
    public ulong BlockSize { get; init; }

    /// <summary>Total size in bytes.</summary>
    public ulong Total { get; init; }

    /// <summary>Space available to the current user in bytes.</summary>
    public ulong Free { get; init; }

    /// <summary>Volume name, or <c>null</c> if it has none or is on a server.</summary>
    public string? VolumeName { get; init; }

    /// <summary>Volume UUID, or <c>null</c> if it has none or is on a server.</summary>
    public string? VolumeId { get; init; }
}

/// <summary>A network interface.</summary>
/// <param name="Name">Interface name, such as <c>en0</c>.</param>
public sealed record NetworkInterfaceInfo(string Name)
{
    /// <summary>Name shown in the system settings, such as <c>Wi-Fi</c>, or <c>null</c> if it is not there.</summary>
    public string? DisplayName { get; init; }

    /// <summary>Type in the system settings, such as <c>Ethernet</c> or <c>IEEE80211</c>.</summary>
    public string? Type { get; init; }

    /// <summary>Interface index.</summary>
    public uint? Index { get; init; }

    /// <summary>Hardware address, or <c>null</c> if it has none.</summary>
    public string? MacAddress { get; init; }

    /// <summary>Largest packet in bytes.</summary>
    public uint? Mtu { get; init; }

    /// <summary>Link speed in bits per second, or <c>null</c> if it is not known.</summary>
    public ulong? Speed { get; init; }

    /// <summary>Whether the interface is connected.</summary>
    public bool Up { get; init; }

    /// <summary>Whether this is the loopback interface.</summary>
    public bool Loopback { get; init; }

    /// <summary>The IP addresses, each with the length of its network prefix in bits.</summary>
    public IReadOnlyList<(IPAddress Address, int PrefixLength)> Addresses { get; init; } = [];

    /// <summary>The routers used to reach other networks.</summary>
    public IReadOnlyList<IPAddress> Gateways { get; init; } = [];
}

/// <summary>A running process.</summary>
/// <param name="Id">Process ID.</param>
/// <param name="ParentId">ID of the process that started it.</param>
/// <param name="Name">File name of the program. The kernel can cut it to 16 characters.</param>
public sealed record ProcessInfo(int Id, int ParentId, string Name)
{
    /// <summary>When it started.</summary>
    public DateTimeOffset? Started { get; init; }

    /// <summary>ID of the user it runs as.</summary>
    public uint? UserId { get; init; }

    /// <summary>Session ID.</summary>
    public int? SessionId { get; init; }

    /// <summary>Full path of the program.</summary>
    public string? Path { get; init; }

    /// <summary>Command line, starting with the program. <c>null</c> if not asked for, or not allowed.</summary>
    public IReadOnlyList<string>? Arguments { get; init; }

    /// <summary>Resource use, or <c>null</c> if the current user may not read it.</summary>
    public ProcessUsage? Usage { get; init; }
}

/// <summary>The resources a process uses.</summary>
/// <param name="Threads">Number of threads.</param>
/// <param name="Priority">Priority of the process.</param>
/// <param name="PageFaults">Number of page faults.</param>
/// <param name="VirtualSize">Address space in bytes.</param>
/// <param name="ResidentSize">Physical memory in bytes.</param>
/// <param name="UserTime">Processor time in the program.</param>
/// <param name="KernelTime">Processor time in the kernel.</param>
/// <param name="OpenFiles">Number of open files, or <c>null</c> if it cannot be read.</param>
public sealed record ProcessUsage(
    uint Threads, uint Priority, uint PageFaults, ulong VirtualSize, ulong ResidentSize,
    TimeSpan UserTime, TimeSpan KernelTime, uint? OpenFiles);

/// <summary>A user account.</summary>
/// <param name="Name">Account name.</param>
/// <param name="Id">User ID.</param>
/// <param name="FullName">Full name.</param>
/// <param name="Home">Home directory.</param>
public sealed record UserInfo(string Name, uint Id, string FullName, string Home);

/// <summary>A connected display.</summary>
/// <param name="Id">Display ID.</param>
/// <param name="Vendor">Manufacturer, as a number that stands for three letters.</param>
/// <param name="Model">Model number.</param>
/// <param name="Width">Width in pixels.</param>
/// <param name="Height">Height in pixels.</param>
/// <param name="RefreshRate">Refresh rate in hertz, or 0 if the display has no fixed one.</param>
/// <param name="BuiltIn">Whether it is part of the machine.</param>
/// <param name="Main">Whether it shows the menu bar.</param>
public sealed record DisplayInfo(
    uint Id, uint Vendor, uint Model, uint Width, uint Height, double RefreshRate, bool BuiltIn, bool Main)
{
    /// <summary>Whether the online display is drawable.</summary>
    public bool? Active { get; init; }

    /// <summary>Whether the display participates in a mirror set.</summary>
    public bool? Mirrored { get; init; }

    /// <summary>The mirror source, or null when unknown or not a mirror target.</summary>
    public uint? MirrorSource { get; init; }

    /// <summary>Desktop bounds left position.</summary>
    public int? X { get; init; }

    /// <summary>Desktop bounds top position.</summary>
    public int? Y { get; init; }

    /// <summary>Width in desktop coordinates.</summary>
    public uint? LogicalWidth { get; init; }

    /// <summary>Height in desktop coordinates.</summary>
    public uint? LogicalHeight { get; init; }

    /// <summary>Display rotation in degrees.</summary>
    public int? Rotation { get; init; }
}

/// <summary>A device that plays or records sound.</summary>
/// <param name="Id">Identifier that stays the same when the machine restarts.</param>
/// <param name="Name">Name.</param>
/// <param name="Manufacturer">Manufacturer.</param>
public sealed record AudioDeviceInfo(string Id, string? Name, string? Manufacturer);
