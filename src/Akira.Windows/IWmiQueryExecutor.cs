namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Executes WMI queries and returns each result as a property dictionary.
/// Extracted behind an interface to support unit-test mocking.
/// </summary>
public interface IWmiQueryExecutor
{
    /// <summary>
    /// Executes a WQL query against the specified WMI namespace and returns
    /// the resulting property sets as dictionaries.
    /// </summary>
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery);

    /// <summary>
    /// Executes a WQL query that can be cancelled. The default implementation ignores the
    /// token; callers still check it before and after the query.
    /// </summary>
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
        string wmiNamespace, string wqlQuery, CancellationToken cancellationToken) =>
        Query(wmiNamespace, wqlQuery);
}
