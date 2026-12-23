# WmiSnapshotProvider&lt;TSnapshot&gt;

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/WmiSnapshotProvider.cs)

```csharp
public abstract class WmiSnapshotProvider<TSnapshot> : WmiProvider<TSnapshot, TSnapshot>, ISnapshotProvider<TSnapshot>
```

Base class for providers of a WMI class with one object, such as Win32_OperatingSystem. The result fails if WMI has no object.

**Type parameters**

- `TSnapshot` - The snapshot type returned by the provider.

## Constructors

### WmiSnapshotProvider(IWmiQueryExecutor?) { #wmisnapshotprovider-iwmiqueryexecutor }

```csharp
protected WmiSnapshotProvider(IWmiQueryExecutor? executor = null)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.
