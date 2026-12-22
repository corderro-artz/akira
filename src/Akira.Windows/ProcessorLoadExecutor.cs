using System.Management;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Replaces the <c>LoadPercentage</c> of Win32_Processor, which is often far too high, with the
/// load between a reading of the processor counters before the query and one after it. WMI takes
/// about a second for the query, so this is the average of that second.
/// </summary>
/// <param name="executor">Runs the WMI queries.</param>
internal sealed class ProcessorLoadExecutor(IWmiQueryExecutor executor) : IWmiQueryExecutor
{
    // Despite its name, the raw PercentProcessorTime counts the time the processors were idle.
    private const string Counters =
        "SELECT PercentProcessorTime, Timestamp_Sys100NS FROM Win32_PerfRawData_Counters_ProcessorInformation WHERE Name = '_Total'";

    /// <inheritdoc />
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery) =>
        Query(wmiNamespace, wqlQuery, CancellationToken.None);

    /// <inheritdoc />
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
        string wmiNamespace, string wqlQuery, CancellationToken cancellationToken)
    {
        var before = ReadCounters(wmiNamespace, cancellationToken);
        var rows = executor.Query(wmiNamespace, wqlQuery, cancellationToken);
        var load = Load(before, ReadCounters(wmiNamespace, cancellationToken));

        return [.. rows.Select(row =>
            new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase) { ["LoadPercentage"] = load })];
    }

    /// <summary>Returns <c>null</c> values if the machine does not have the counters.</summary>
    private (ulong? Idle, ulong? Time) ReadCounters(string wmiNamespace, CancellationToken cancellationToken)
    {
        try
        {
            var row = executor.Query(wmiNamespace, Counters, cancellationToken).FirstOrDefault();
            return (WmiValueConverter.AsUInt64(row?.GetValueOrDefault("PercentProcessorTime")),
                WmiValueConverter.AsUInt64(row?.GetValueOrDefault("Timestamp_Sys100NS")));
        }
        catch (ManagementException)
        {
            return default;
        }
    }

    private static ushort? Load((ulong? Idle, ulong? Time) before, (ulong? Idle, ulong? Time) after)
    {
        var time = (double?)after.Time - before.Time;
        var idle = (double?)after.Idle - before.Idle;
        return time > 0 && idle is not null
            ? (ushort)Math.Round(100 * Math.Clamp(1 - idle.Value / time.Value, 0, 1))
            : null;
    }
}
