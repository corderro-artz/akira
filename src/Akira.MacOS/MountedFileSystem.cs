namespace Vaporsoft.Akira.MacOS;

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
