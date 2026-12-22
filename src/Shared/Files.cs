namespace Vaporsoft.Akira.Shared;

internal static class Files
{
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
