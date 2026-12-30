namespace Vaporsoft.Akira.Shared;

/// <summary>
/// Reads values for one snapshot from files. A missing value is <c>null</c>. A value the current
/// user may not read is also <c>null</c>, and adds a warning that marks the result as partial.
/// </summary>
/// <param name="cancellationToken">Stops the snapshot before the next value is read.</param>
internal abstract class FileReader(CancellationToken cancellationToken)
{
    /// <summary>The paths that the current user may not read.</summary>
    private readonly SortedSet<string> _denied = new(StringComparer.Ordinal);

    /// <summary>The other warnings.</summary>
    private readonly List<string> _warnings = [];

    /// <summary>What could not be read, for <see cref="SnapshotResult{T}.Warnings"/>.</summary>
    public IReadOnlyList<string> Warnings =>
        [.. _denied.Select(path => $"{path}: permission denied"), .. _warnings];

    /// <summary>Adds a warning.</summary>
    /// <param name="warning">The text.</param>
    public void Warn(string warning) => _warnings.Add(warning);

    /// <summary>Samples system-wide processor time once for all physical processors.</summary>
    /// <typeparam name="T">The native counters.</typeparam>
    /// <param name="source">The source to name in warnings.</param>
    /// <param name="read">Reads cumulative counters.</param>
    /// <param name="between">Converts two samples into a percentage.</param>
    /// <returns>The percentage, or <c>null</c> when the counters are unavailable.</returns>
    public ushort? MeasureLoad<T>(string source, Func<T?> read, Func<T, T, ushort?> between) where T : struct
    {
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (read() is not { } before)
                return null;

            // Match the Windows sample window. Each poll is independent of earlier calls.
            if (cancellationToken.WaitHandle.WaitOne(200))
                cancellationToken.ThrowIfCancellationRequested();

            return read() is { } after ? between(before, after) : null;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            Warn($"{source}: {ex.Message}");
            return null;
        }
    }

    /// <summary>Stops with an unsupported result if the system does not have a directory.</summary>
    /// <param name="path">Full path of the directory.</param>
    public void RequireDirectory(string path)
    {
        if (ListDirectory(path) is null)
            throw new SourceMissingException(path);
    }

    /// <summary>Reads the text of a file, without spaces and line breaks around it.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The text, or <c>null</c> if there is none.</returns>
    public string? Text(string path)
    {
        var text = Allowed(path, () => ReadFile(path))?.Trim('\0', ' ', '\t', '\r', '\n');
        return string.IsNullOrEmpty(text) ? null : text;
    }

    /// <summary>Reads the lines of a file.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The lines, or none if the file is missing.</returns>
    public string[] Lines(string path) =>
        Text(path)?.Split('\n').Select(line => line.TrimEnd('\r')).ToArray() ?? [];

    /// <summary>Lists a directory.</summary>
    /// <param name="directory">Full path of the directory.</param>
    /// <returns>The names in it, or none if it is missing.</returns>
    public IReadOnlyList<string> List(string directory) => Allowed(directory, () => ListDirectory(directory)) ?? [];

    /// <summary>Reads <c>key=value</c> or <c>key: value</c> lines. The first of a repeated key wins.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <param name="separator">The character between key and value.</param>
    /// <returns>The values, by key.</returns>
    public Dictionary<string, string> KeyValues(string path, char separator) =>
        Parse.KeyValues(Lines(path), separator);

    /// <summary>Reads the text of a file.</summary>
    /// <param name="path">Full path of the file.</param>
    /// <returns>The text, or <c>null</c> if the file is missing.</returns>
    protected abstract string? ReadFile(string path);

    /// <summary>Lists a directory.</summary>
    /// <param name="path">Full path of the directory.</param>
    /// <returns>The names in it, or <c>null</c> if it is missing.</returns>
    protected abstract IReadOnlyList<string>? ListDirectory(string path);

    /// <summary>Reads a path, or adds a warning and returns <c>null</c> if that is denied.</summary>
    /// <typeparam name="T">The type of the content.</typeparam>
    /// <param name="path">The path to name in the warning.</param>
    /// <param name="read">Reads the path.</param>
    /// <returns>What <c>read</c> returned, or <c>null</c>.</returns>
    protected T? Allowed<T>(string path, Func<T?> read) where T : class
    {
        cancellationToken.ThrowIfCancellationRequested();
        try
        {
            return read();
        }
        catch (UnauthorizedAccessException)
        {
            _denied.Add(path);
            return null;
        }
    }
}
