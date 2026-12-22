using System.Net.NetworkInformation;

namespace Vaporsoft.Akira.Linux;

/// <summary>Default <see cref="ILinuxSystem"/> implementation that reads the running system.</summary>
public sealed class LinuxSystem : ILinuxSystem
{
    /// <inheritdoc />
    public string? ReadText(string path) => IgnoreMissing(() => File.ReadAllText(path));

    /// <inheritdoc />
    public byte[]? ReadBytes(string path) => IgnoreMissing(() =>
    {
        // Files in /sys report a size that differs from their content, so read to the end instead.
        using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var content = new MemoryStream();
        file.CopyTo(content);
        return content.ToArray();
    });

    /// <inheritdoc />
    public IReadOnlyList<string>? List(string directory) => IgnoreMissing(() =>
    {
        var names = Directory.EnumerateFileSystemEntries(directory).Select(p => Path.GetFileName(p)).ToArray();
        Array.Sort(names, StringComparer.Ordinal);
        return names;
    });

    /// <inheritdoc />
    public string? ReadLink(string path) => IgnoreMissing(() => new FileInfo(path).LinkTarget);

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

    // Besides missing files, this covers processes that exit while being read, and /sys files
    // that return an error when the hardware has no value, such as the speed of an unplugged port.
    private static T? IgnoreMissing<T>(Func<T?> read) where T : class
    {
        try
        {
            return read();
        }
        catch (IOException)
        {
            return null;
        }
    }
}
