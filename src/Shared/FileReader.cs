namespace Vaporsoft.Akira.Shared;

/// <summary>
/// Reads values for one snapshot from files. A missing value is <c>null</c>. A value the current
/// user may not read is also <c>null</c>, and adds a warning that marks the result as partial.
/// </summary>
internal abstract class FileReader(CancellationToken cancellationToken)
{
    private readonly SortedSet<string> _denied = new(StringComparer.Ordinal);
    private readonly List<string> _warnings = [];

    public IReadOnlyList<string> Warnings =>
        [.. _denied.Select(path => $"{path}: permission denied"), .. _warnings];

    public void Warn(string warning) => _warnings.Add(warning);

    /// <summary>Stops with an unsupported result if the system does not have a directory.</summary>
    public void RequireDirectory(string path)
    {
        if (ListDirectory(path) is null)
            throw new SourceMissingException(path);
    }

    public string? Text(string path)
    {
        var text = Allowed(path, () => ReadFile(path))?.Trim('\0', ' ', '\t', '\r', '\n');
        return string.IsNullOrEmpty(text) ? null : text;
    }

    public string[] Lines(string path) =>
        Text(path)?.Split('\n').Select(line => line.TrimEnd('\r')).ToArray() ?? [];

    public IReadOnlyList<string> List(string directory) => Allowed(directory, () => ListDirectory(directory)) ?? [];

    /// <summary>Reads <c>key=value</c> or <c>key: value</c> lines. The first of a repeated key wins.</summary>
    public Dictionary<string, string> KeyValues(string path, char separator) =>
        Parse.KeyValues(Lines(path), separator);

    protected abstract string? ReadFile(string path);

    protected abstract IReadOnlyList<string>? ListDirectory(string path);

    /// <summary>Reads a path, or adds a warning and returns <c>null</c> if that is denied.</summary>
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
