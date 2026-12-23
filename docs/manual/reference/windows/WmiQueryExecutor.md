# WmiQueryExecutor

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiQueryExecutor.cs)

```csharp
public sealed class WmiQueryExecutor : IWmiQueryExecutor
```

Default [`IWmiQueryExecutor`](IWmiQueryExecutor.md) implementation that calls real WMI.

## Methods

### Query(string, string, CancellationToken) { #query-string-string-cancellationtoken }

```csharp
public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
```

Executes a WQL query against the specified WMI namespace and returns the resulting property sets as dictionaries.

**Parameters**

- `wmiNamespace` - The namespace, such as `root\CIMV2`.
- `wqlQuery` - The query, such as `SELECT * FROM Win32_BIOS`.
- `cancellationToken` - Cancels the query.

**Returns**

One dictionary for each object, from property name to value.

**Exceptions**

- `OperationCanceledException` - The token was cancelled.

The token is checked between results. WMI itself cannot be interrupted while it produces the next one.
