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
