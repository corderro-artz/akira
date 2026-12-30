namespace Vaporsoft.Akira.Linux;

/// <summary>Size of a mounted file system in bytes.</summary>
/// <param name="Total">Total size.</param>
/// <param name="Free">Space available to the current user.</param>
public readonly record struct FileSystemSpace(ulong Total, ulong Free);
