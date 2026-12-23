namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Takes one property from another source, because WMI needs long to compute it. WMI does not
/// compute what a query does not ask for, so the query then lists every other property.
/// </summary>
/// <param name="executor">Runs the WMI queries, or <c>null</c> for WMI itself.</param>
/// <param name="property">The name of the property.</param>
/// <param name="read">Reads its value. Called once for each query that finds objects.</param>
internal sealed class FastPropertyExecutor(IWmiQueryExecutor? executor, string property, Func<object?> read)
    : IWmiQueryExecutor
{
    /// <summary>The start of every query that a provider sends.</summary>
    private const string AllProperties = "SELECT * FROM ";

    /// <summary>Runs the changed queries.</summary>
    private readonly IWmiQueryExecutor _executor = executor ?? new WmiQueryExecutor();

    /// <summary>The result of <see cref="Columns"/>, because the properties of a class do not change.</summary>
    private string? _columns;

    /// <summary>Runs the query without the slow property, and adds its value to every object.</summary>
    /// <param name="wmiNamespace">The namespace of the class.</param>
    /// <param name="wqlQuery">A query for all properties of a class.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The objects.</returns>
    public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(
        string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
    {
        var className = wqlQuery[AllProperties.Length..];
        _columns ??= Columns(wmiNamespace, className, cancellationToken);
        var rows = _executor.Query(wmiNamespace, $"SELECT {_columns} FROM {className}", cancellationToken);
        if (rows.Count == 0)
            return rows;

        var value = read();
        return [.. rows.Select(row =>
            new Dictionary<string, object?>(row, StringComparer.OrdinalIgnoreCase) { [property] = value })];
    }

    /// <summary>
    /// Lists the other properties. They come from the definition of the class, because older
    /// versions of Windows have fewer, and a query for an unknown one fails.
    /// </summary>
    /// <param name="wmiNamespace">The namespace of the class.</param>
    /// <param name="className">The name of the class.</param>
    /// <param name="cancellationToken">Cancels the query.</param>
    /// <returns>The names with commas between them, or <c>*</c> if there is no such class.</returns>
    private string Columns(string wmiNamespace, string className, CancellationToken cancellationToken) =>
        _executor.Query(wmiNamespace, $"SELECT * FROM meta_class WHERE __CLASS = '{className}'", cancellationToken)
            is [var definition, ..]
                ? string.Join(", ", definition.Keys.Where(name => name != property))
                : "*";
}
