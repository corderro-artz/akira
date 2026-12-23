# WmiSnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiSnapshotProvider.cs)

The internal and private members of [`WmiSnapshotProvider<TSnapshot>`](../../reference/windows/WmiSnapshotProvider.md).

## Methods

### Combine(TSnapshot[]) { #combine-tsnapshot }

```csharp
private protected override TSnapshot Combine(TSnapshot[] snapshots)
```

Turns the snapshots of all objects into the result.

**Parameters**

- `snapshots` - The snapshots, in the order of WMI.

**Returns**

The data of the result.
