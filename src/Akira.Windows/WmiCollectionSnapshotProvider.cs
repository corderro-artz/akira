namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Base class for WMI providers that return an array of snapshot instances
/// (e.g. Win32_Processor, Win32_DiskDrive — classes with multiple instances).
/// </summary>
/// <typeparam name="TSnapshot">The snapshot DTO type.</typeparam>
public abstract class WmiCollectionSnapshotProvider<TSnapshot> : ISnapshotProvider<TSnapshot[]>
    where TSnapshot : new()
{
    private readonly IWmiQueryExecutor _executor;

    /// <summary>Initializes a new instance with the specified WMI query executor.</summary>
    /// <param name="executor">Runs the WMI query.</param>
    protected WmiCollectionSnapshotProvider(IWmiQueryExecutor executor)
    {
        _executor = executor;
    }

    /// <summary>The WMI namespace to query (default: <c>root\CIMV2</c>).</summary>
    protected virtual string WmiNamespace => @"root\CIMV2";

    /// <summary>The WMI class name to query (e.g. <c>Win32_Processor</c>).</summary>
    protected abstract string WmiClassName { get; }

    /// <summary>The source name used in <see cref="SnapshotResult{T}"/>.</summary>
    protected virtual string SourceName => $"WMI:{WmiClassName}";

    /// <summary>Maps a WMI property dictionary to a snapshot DTO instance.</summary>
    /// <param name="properties">The properties of one WMI object, by name.</param>
    /// <returns>The snapshot. Each property must be converted independently of the others.</returns>
    protected abstract TSnapshot Map(IReadOnlyDictionary<string, object?> properties);

    /// <inheritdoc />
    public Task<SnapshotResult<TSnapshot[]>> GetSnapshotAsync(CancellationToken cancellationToken = default) =>
        WmiProviderRunner.RunAsync(
            _executor, WmiNamespace, WmiClassName, SourceName, MapAllRows, cancellationToken);

    private TSnapshot[] MapAllRows(IReadOnlyList<IReadOnlyDictionary<string, object?>> rows, List<string> warnings)
    {
        var snapshots = new List<TSnapshot>(rows.Count);
        for (var i = 0; i < rows.Count; i++)
        {
            if (WmiProviderRunner.TryMapRow(rows[i], i, Map, warnings, out var snapshot))
                snapshots.Add(snapshot);
        }

        if (rows.Count > 0 && snapshots.Count == 0)
            throw new InvalidOperationException(warnings[0]);

        return snapshots.ToArray();
    }
}
