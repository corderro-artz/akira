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
    /// <param name="wmiNamespace">The namespace, such as <c>root\CIMV2</c>.</param>
    /// <param name="wqlQuery">The query, such as <c>SELECT * FROM Win32_BIOS</c>.</param>
    /// <returns>One dictionary for each object, from property name to value.</returns>
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery);

    /// <summary>
    /// Executes a WQL query that can be cancelled. The default implementation ignores the
    /// token; callers still check it before and after the query.
    /// </summary>
    /// <param name="wmiNamespace">The namespace, such as <c>root\CIMV2</c>.</param>
    /// <param name="wqlQuery">The query, such as <c>SELECT * FROM Win32_BIOS</c>.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>One dictionary for each object, from property name to value.</returns>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
        string wmiNamespace, string wqlQuery, CancellationToken cancellationToken) =>
        Query(wmiNamespace, wqlQuery);
}
