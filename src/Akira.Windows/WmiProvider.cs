using System.Diagnostics;
using System.Management;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// What <see cref="WmiSnapshotProvider{TSnapshot}"/> and
/// <see cref="WmiCollectionSnapshotProvider{TSnapshot}"/> have in common: they query a WMI class,
/// map its objects, and turn errors into results.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot of one WMI object.</typeparam>
/// <typeparam name="TResult">What the provider returns: one snapshot, or an array of them.</typeparam>
public abstract class WmiProvider<TSnapshot, TResult> : ISnapshotProvider<TResult>
{
    /// <summary>Runs the query.</summary>
    private readonly IWmiQueryExecutor _executor;

    /// <summary>Initializes the provider.</summary>
    /// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
    private protected WmiProvider(IWmiQueryExecutor? executor)
    {
        _executor = executor ?? new WmiQueryExecutor();
    }

    /// <summary>The WMI namespace to query (default: <c>root\CIMV2</c>).</summary>
    protected virtual string WmiNamespace => @"root\CIMV2";

    /// <summary>The WMI class to query, such as <c>Win32_Processor</c>.</summary>
    protected abstract string WmiClassName { get; }

    /// <summary>The name of the source in <see cref="SnapshotResult{T}.Source"/>.</summary>
    protected virtual string SourceName => $"WMI:{WmiClassName}";

    /// <inheritdoc />
    public virtual Task<SnapshotResult<TResult>> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<SnapshotResult<TResult>>(cancellationToken);

        var watch = Stopwatch.StartNew();
        try
        {
            var rows = _executor.Query(WmiNamespace, $"SELECT * FROM {WmiClassName}", cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            var warnings = new List<string>();
            if (typeof(TResult) == typeof(TSnapshot) && rows.Count > 1)
                warnings.Add($"WMI returned {rows.Count} {WmiClassName} instances; this singleton contract retains only the first.");
            var data = Combine([.. rows.Select((row, index) => Map(new WmiRow(row, index, warnings)))]);
            return Task.FromResult(SnapshotResult<TResult>.Ok(
                data, SourceName, watch.Elapsed.TotalMilliseconds, warnings));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<SnapshotResult<TResult>>(cancellationToken);
        }
        catch (ManagementException ex) when (ex.ErrorCode is ManagementStatus.InvalidClass
            or ManagementStatus.InvalidNamespace or ManagementStatus.NotSupported)
        {
            return Task.FromResult(SnapshotResult<TResult>.Unsupported(
                SourceName, ex.Message, watch.Elapsed.TotalMilliseconds));
        }
        catch (Exception ex)
        {
            return Task.FromResult(SnapshotResult<TResult>.Fail(
                SourceName, ex.Message, watch.Elapsed.TotalMilliseconds));
        }
    }

    /// <summary>Creates the snapshot of one WMI object.</summary>
    /// <param name="row">The properties of the object.</param>
    /// <returns>The snapshot.</returns>
    protected abstract TSnapshot Map(WmiRow row);

    /// <summary>Turns the snapshots of all objects into the result.</summary>
    /// <param name="snapshots">The snapshots, in the order of WMI.</param>
    /// <returns>The data of the result.</returns>
    private protected abstract TResult Combine(TSnapshot[] snapshots);
}
