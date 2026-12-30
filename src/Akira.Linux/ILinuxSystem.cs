using System.Net;

namespace Vaporsoft.Akira.Linux;

/// <summary>
/// The parts of a Linux system that the providers read. Behind an interface so tests can
/// supply files without a real machine.
/// </summary>
/// <remarks>A new version can add members, so an implementation may need changes to update.</remarks>
public interface ILinuxSystem
{
    /// <summary>Returns the text of a file, or <c>null</c> if it does not exist or has no value.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The text.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not read the file.</exception>
    string? ReadText(string path);

    /// <summary>
    /// Returns the text of a file that any user can replace, or <c>null</c> if it does not exist, is
    /// empty or larger than 1 MB, or is not a normal file.
    /// </summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The text.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not read the file.</exception>
    string? ReadUserText(string path);

    /// <summary>Returns the bytes of a file, or <c>null</c> if it does not exist or has no value.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not read the file.</exception>
    byte[]? ReadBytes(string path);

    /// <summary>Returns the names in a directory, sorted, or <c>null</c> if it does not exist.</summary>
    /// <param name="directory">Full path of the directory.</param>
    /// <returns>The names of the files and directories in it, without their path.</returns>
    /// <exception cref="UnauthorizedAccessException">The current user may not list the directory.</exception>
    IReadOnlyList<string>? List(string directory);

    /// <summary>Returns the target of a symbolic link, or <c>null</c> if it is not a readable link.</summary>
    /// <param name="path">Full path of the link.</param>
    /// <returns>The target as stored in the link, which can be relative.</returns>
    string? ReadLink(string path);

    /// <summary>Returns the size of a mounted file system, or <c>null</c> if it cannot be read.</summary>
    /// <param name="mountPoint">Path where the file system is mounted.</param>
    /// <returns>The size.</returns>
    FileSystemSpace? GetSpace(string mountPoint);

    /// <summary>Returns the IP addresses assigned to the network interfaces.</summary>
    /// <returns>One item for each address.</returns>
    IReadOnlyList<InterfaceAddress> GetInterfaceAddresses();

    /// <summary>Reads the active mode of a DRM connector when a primary card node is accessible.</summary>
    /// <param name="card">The DRM card name, such as card0.</param>
    /// <param name="connectorId">The kernel connector ID.</param>
    /// <returns>Current mode and source, or null when no current mode is evidenced.</returns>
    LinuxDisplayMode? GetDisplayMode(string card, uint connectorId) => null;

}

/// <summary>Size of a mounted file system in bytes.</summary>
/// <param name="Total">Total size.</param>
/// <param name="Free">Space available to the current user.</param>
public readonly record struct FileSystemSpace(ulong Total, ulong Free);

/// <summary>An IP address assigned to a network interface.</summary>
/// <param name="Interface">Interface name, such as <c>eth0</c>.</param>
/// <param name="Address">The address.</param>
/// <param name="PrefixLength">Length of the network prefix in bits.</param>
public sealed record InterfaceAddress(string Interface, IPAddress Address, int PrefixLength);


/// <summary>An active display signal mode read from DRM, not from the advertised mode list.</summary>
/// <param name="Width">Signal width.</param>
/// <param name="Height">Signal height.</param>
/// <param name="RefreshNumerator">Refresh numerator, if known.</param>
/// <param name="RefreshDenominator">Refresh denominator, if known.</param>
/// <param name="CrtcId">Current scanout source ID.</param>
public sealed record LinuxDisplayMode(uint Width, uint Height, uint? RefreshNumerator, uint? RefreshDenominator, uint CrtcId)
{
    /// <summary>Preferred signal width, only when DRM flags the mode as preferred.</summary>
    public uint? PreferredWidth { get; init; }

    /// <summary>Preferred signal height, only when DRM flags the mode as preferred.</summary>
    public uint? PreferredHeight { get; init; }
}
