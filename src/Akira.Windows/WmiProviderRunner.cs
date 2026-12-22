using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Management;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Query, error and mapping behavior shared by the singleton and collection provider base classes.
/// </summary>
internal static class WmiProviderRunner
{
    /// <summary>
    /// Queries a WMI class and maps its rows. Warnings added by <paramref name="mapRows"/>
    /// mark the result as partial. Only cancellation escapes; other errors become results.
    /// </summary>
    public static Task<SnapshotResult<T>> RunAsync<T>(
        IWmiQueryExecutor executor,
        string wmiNamespace,
        string wmiClassName,
        string source,
        Func<IReadOnlyList<IReadOnlyDictionary<string, object?>>, List<string>, T> mapRows,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<SnapshotResult<T>>(cancellationToken);

        var sw = Stopwatch.StartNew();
        try
        {
            var rows = executor.Query(wmiNamespace, $"SELECT * FROM {wmiClassName}", cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();

            var warnings = new List<string>();
            var data = mapRows(rows, warnings);
            return Task.FromResult(new SnapshotResult<T>
            {
                Data = data,
                Success = true,
                Source = source,
                CollectedAtUtc = DateTimeOffset.UtcNow,
                DurationMs = sw.Elapsed.TotalMilliseconds,
                IsPartial = warnings.Count > 0,
                Warnings = warnings.Count > 0 ? warnings.ToArray() : null,
            });
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<SnapshotResult<T>>(cancellationToken);
        }
        catch (ManagementException ex) when (ex.ErrorCode is ManagementStatus.InvalidClass
            or ManagementStatus.InvalidNamespace or ManagementStatus.NotSupported)
        {
            // Built by hand rather than with Unsupported() to keep the WMI message,
            // so a mistyped class name can still be told apart from missing hardware.
            return Task.FromResult(new SnapshotResult<T>
            {
                IsSupported = false,
                Source = source,
                Error = ex.Message,
                CollectedAtUtc = DateTimeOffset.UtcNow,
                DurationMs = sw.Elapsed.TotalMilliseconds,
            });
        }
        catch (Exception ex)
        {
            return Task.FromResult(SnapshotResult<T>.Fail(source, ex.Message, sw.Elapsed.TotalMilliseconds));
        }
    }

    /// <summary>
    /// Maps one row. If that fails, finds the properties that cannot be converted, leaves them
    /// out with a warning each, and maps the rest. Returns <c>false</c> if the row still fails.
    /// </summary>
    public static bool TryMapRow<T>(
        IReadOnlyDictionary<string, object?> row,
        int index,
        Func<IReadOnlyDictionary<string, object?>, T> map,
        List<string> warnings,
        [MaybeNullWhen(false)] out T snapshot)
    {
        Exception rowError;
        try
        {
            snapshot = map(row);
            return true;
        }
        catch (Exception ex)
        {
            rowError = ex;
        }

        // Map() converts properties independently, so mapping each one alone shows which fail.
        var readable = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        var propertyWarnings = new List<string>();
        foreach (var (name, value) in row)
        {
            try
            {
                map(new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase) { [name] = value });
                readable[name] = value;
            }
            catch (Exception ex)
            {
                propertyWarnings.Add($"Row {index}: skipped {name}: {ex.Message}");
            }
        }

        try
        {
            snapshot = map(readable);
            warnings.AddRange(propertyWarnings);
            return true;
        }
        catch (Exception)
        {
            warnings.Add($"Row {index}: skipped: {rowError.Message}");
            snapshot = default;
            return false;
        }
    }
}
