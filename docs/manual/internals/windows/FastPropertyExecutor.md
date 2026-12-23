# FastPropertyExecutor

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Sources/FastPropertyExecutor.cs)

```csharp
internal sealed class FastPropertyExecutor : IWmiQueryExecutor
```

Takes one property from another source, because WMI needs long to compute it. WMI does not compute what a query does not ask for, so the query then lists every other property.

## Constructors

### FastPropertyExecutor(IWmiQueryExecutor?, string, Func&lt;object?&gt;) { #fastpropertyexecutor-iwmiqueryexecutor-string-func-object }

```csharp
public FastPropertyExecutor(IWmiQueryExecutor? executor, string property, Func<object?> read)
```

**Parameters**

- `executor` - Runs the WMI queries, or `null` for WMI itself.
- `property` - The name of the property.
- `read` - Reads its value. Called once for each query that finds objects.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_columns` | `string?` | The result of [`Columns`](#columns-string-string-cancellationtoken), because the properties of a class do not change. |
| `_executor` | [`IWmiQueryExecutor`](../../reference/windows/IWmiQueryExecutor.md) | Runs the changed queries. |
| `AllProperties = "SELECT * FROM "` | `string` | The start of every query that a provider sends. |

## Methods

### Columns(string, string, CancellationToken) { #columns-string-string-cancellationtoken }

```csharp
private string Columns(string wmiNamespace, string className, CancellationToken cancellationToken)
```

Lists the other properties. They come from the definition of the class, because older versions of Windows have fewer, and a query for an unknown one fails.

**Parameters**

- `wmiNamespace` - The namespace of the class.
- `className` - The name of the class.
- `cancellationToken` - Cancels the query.

**Returns**

The names with commas between them, or `*` if there is no such class.

### Query(string, string, CancellationToken) { #query-string-string-cancellationtoken }

```csharp
public IReadOnlyList<IReadOnlyDictionary<string, object?>> Query(string wmiNamespace, string wqlQuery, CancellationToken cancellationToken = default)
```

Runs the query without the slow property, and adds its value to every object.

**Parameters**

- `wmiNamespace` - The namespace of the class.
- `wqlQuery` - A query for all properties of a class.
- `cancellationToken` - Cancels the query.

**Returns**

The objects.
