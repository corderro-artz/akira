using System.Net.NetworkInformation;
using System.Text;

namespace Vaporsoft.Akira.Linux;

/// <summary>Default <see cref="ILinuxSystem"/> implementation that reads the running system.</summary>
public sealed class LinuxSystem : ILinuxSystem
{
    /// <inheritdoc />
    public string? ReadText(string path) => Files.IgnoreMissing(() => File.ReadAllText(path));

    /// <inheritdoc />
    public string? ReadUserText(string path) =>
        Files.ReadUserFile(path) is { } content ? Encoding.UTF8.GetString(content) : null;

    /// <inheritdoc />
    public byte[]? ReadBytes(string path) => Files.IgnoreMissing(() =>
    {
        // Files in /sys report a size that differs from their content, so read to the end instead.
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var content = new MemoryStream();
        file.CopyTo(content);
        return content.ToArray();
    });

    /// <inheritdoc />
    public IReadOnlyList<string>? List(string directory) => Files.List(directory);

    /// <inheritdoc />
    public string? ReadLink(string path) => Files.IgnoreMissing(() => new FileInfo(path).LinkTarget);

    /// <inheritdoc />
    public FileSystemSpace? GetSpace(string mountPoint)
    {
        try
        {
            var drive = new DriveInfo(mountPoint);
            return new FileSystemSpace((ulong)drive.TotalSize, (ulong)drive.AvailableFreeSpace);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<InterfaceAddress> GetInterfaceAddresses() =>
        (from network in NetworkInterface.GetAllNetworkInterfaces()
         from unicast in network.GetIPProperties().UnicastAddresses
         select new InterfaceAddress(network.Name, unicast.Address, unicast.PrefixLength)).ToArray();
}
