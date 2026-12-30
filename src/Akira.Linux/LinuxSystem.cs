using System.Buffers;
using System.Net.NetworkInformation;
using System.Text;

namespace Vaporsoft.Akira.Linux;

/// <summary>Default <see cref="ILinuxSystem"/> implementation that reads the running system.</summary>
public sealed class LinuxSystem : ILinuxSystem
{
    /// <summary>The first size of the read buffer. Almost every file in /proc and /sys is smaller.</summary>
    private const int BufferSize = 64 * 1024;

    /// <inheritdoc />
    public string? ReadText(string path) => Read(path, Encoding.UTF8.GetString);

    /// <inheritdoc />
    public string? ReadUserText(string path) =>
        Files.ReadUserFile(path) is { } content ? Encoding.UTF8.GetString(content) : null;

    /// <inheritdoc />
    public byte[]? ReadBytes(string path) => Read(path, content => content.ToArray());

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

    /// <inheritdoc />
    public LinuxDisplayMode? GetDisplayMode(string card, uint connectorId) => DrmMode.Read(card, connectorId);

    /// <summary>
    /// Reads a file to its end, because those in /proc and /sys report a size that differs from
    /// their content. The buffer is shared, because a snapshot reads hundreds of small files.
    /// </summary>
    /// <typeparam name="T">The type of the result.</typeparam>
    /// <param name="path">Full path of the file.</param>
    /// <param name="convert">Converts the content, which is only valid during the call.</param>
    /// <returns>The result, or <c>null</c> if the file does not exist or has no value.</returns>
    private static T? Read<T>(string path, Func<ReadOnlySpan<byte>, T> convert) where T : class =>
        Files.IgnoreMissing(() =>
        {
            using var file = File.OpenHandle(path, share: FileShare.ReadWrite);
            var buffer = ArrayPool<byte>.Shared.Rent(BufferSize);
            try
            {
                var length = 0;
                while (RandomAccess.Read(file, buffer.AsSpan(length), length) is > 0 and var count)
                {
                    length += count;
                    if (length == buffer.Length)
                        Grow(ref buffer);
                }

                return convert(buffer.AsSpan(0, length));
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        });

    /// <summary>Replaces a full buffer with one of twice the size and the same content.</summary>
    /// <param name="buffer">The buffer to replace.</param>
    private static void Grow(ref byte[] buffer)
    {
        var larger = ArrayPool<byte>.Shared.Rent(2 * buffer.Length);
        buffer.CopyTo(larger, 0);
        ArrayPool<byte>.Shared.Return(buffer);
        buffer = larger;
    }
}
