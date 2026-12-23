namespace Vaporsoft.Akira.Linux;

/// <summary>A mounted file system.</summary>
/// <param name="Device">The device or the address of the share.</param>
/// <param name="Path">Where it is mounted.</param>
/// <param name="FileSystem">The type of the file system, such as <c>ext4</c>.</param>
/// <param name="ReadOnly">Whether it can only be read.</param>
/// <param name="Remote">Whether it is on a server.</param>
internal sealed record Mount(string Device, string Path, string FileSystem, bool ReadOnly, bool Remote);
