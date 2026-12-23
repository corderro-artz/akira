# IWmiQueryExecutor

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/IWmiQueryExecutor.cs)

```csharp
public interface IWmiQueryExecutor
```

Executes WMI queries and returns each result as a property dictionary. Extracted behind an interface to support unit-test mocking.

## Methods

### Query(string, string, CancellationToken) { #query-string-string-cancellationtoken }

```csharp
IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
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
