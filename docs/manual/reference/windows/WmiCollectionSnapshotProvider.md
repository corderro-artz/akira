# WmiCollectionSnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiCollectionSnapshotProvider.cs)

```csharp
public abstract class WmiCollectionSnapshotProvider<TSnapshot> : WmiProvider<TSnapshot, TSnapshot[]>, ISnapshotProvider<TSnapshot[]>
```

Base class for providers of a WMI class that can have several objects, such as Win32_DiskDrive. The array is empty if WMI has no object.

**Type parameters**

- `TSnapshot` - The snapshot type of one object.

## Constructors

### WmiCollectionSnapshotProvider(IWmiQueryExecutor?) { #wmicollectionsnapshotprovider-iwmiqueryexecutor }

```csharp
protected WmiCollectionSnapshotProvider(IWmiQueryExecutor? executor = null)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.
