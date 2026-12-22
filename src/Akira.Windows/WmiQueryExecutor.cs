using System.Management;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Default <see cref="IWmiQueryExecutor"/> implementation that calls real WMI.
/// </summary>
public sealed class WmiQueryExecutor : IWmiQueryExecutor
{
    /// <inheritdoc />
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery) =>
        Query(wmiNamespace, wqlQuery, CancellationToken.None);

    /// <inheritdoc />
    /// <remarks>
    /// The token is checked between results. WMI itself cannot be interrupted while it
    /// produces the next one.
    /// </remarks>
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
        string wmiNamespace, string wqlQuery, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var searcher = new ManagementObjectSearcher(
            new ManagementScope(wmiNamespace),
            new ObjectQuery(wqlQuery));

        var results = new List<Dictionary<string, object?>>();

        using var objects = searcher.Get();
        foreach (ManagementBaseObject obj in objects)
        {
            using var _ = obj;
            cancellationToken.ThrowIfCancellationRequested();

            var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            foreach (var prop in obj.Properties)
            {
                dict[prop.Name] = prop.Value;
            }
            results.Add(dict);
        }

        return results;
    }
}
