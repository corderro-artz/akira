namespace Vaporsoft.Akira.Shared;

internal static class Files
{
    /// <summary>Largest file read by <see cref="ReadUserFile"/>, in bytes.</summary>
    public const int LargestUserFile = 1024 * 1024;

    /// <summary>
    /// Reads a file that any user can replace, for example with a pipe or a link to a device that
    /// never ends. Returns <c>null</c> if it is missing, empty or too large. Pipes and devices have
    /// no length, and neither do files in /proc.
    /// </summary>
    public static byte[]? ReadUserFile(string path) => IgnoreMissing(() =>
    {
        var file = File.ResolveLinkTarget(path, returnFinalTarget: true) ?? new FileInfo(path);
        if (file is not FileInfo { Length: > 0 and <= LargestUserFile and var length })
            return null;

        using var stream = new FileStream(file.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var content = new byte[length];
        return content[..stream.ReadAtLeast(content, content.Length, throwOnEndOfStream: false)];
    });

    /// <summary>Returns the names in a directory, sorted, or <c>null</c> if it does not exist.</summary>
    public static IReadOnlyList<string>? List(string directory) => IgnoreMissing(() =>
    {
        var names = Directory.EnumerateFileSystemEntries(directory).Select(p => Path.GetFileName(p)).ToArray();
        Array.Sort(names, StringComparer.Ordinal);
        return names;
    });

    /// <summary>
    /// Returns <c>null</c> for files that are missing or cannot be read for another reason than
    /// permissions, such as a process in /proc that ended, or hardware without a value in /sys.
    /// </summary>
    public static T? IgnoreMissing<T>(Func<T?> read) where T : class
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
