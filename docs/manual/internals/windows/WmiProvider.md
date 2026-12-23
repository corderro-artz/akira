# WmiProvider&lt;TSnapshot, TResult&gt;

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiProvider.cs)

The internal and private members of [`WmiProvider<TSnapshot, TResult>`](../../reference/windows/WmiProvider.md).

## Constructors

### WmiProvider(IWmiQueryExecutor?) { #wmiprovider-iwmiqueryexecutor }

```csharp
private protected WmiProvider(IWmiQueryExecutor? executor)
```

Initializes the provider.

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_executor` | [`IWmiQueryExecutor`](../../reference/windows/IWmiQueryExecutor.md) | Runs the query. |

## Methods

### Combine(TSnapshot[]) { #combine-tsnapshot }

```csharp
private protected abstract TResult Combine(TSnapshot[] snapshots)
```

Turns the snapshots of all objects into the result.

**Parameters**

- `snapshots` - The snapshots, in the order of WMI.

**Returns**

The data of the result.
