# OperatingSystemSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/OperatingSystemSnapshotProvider.cs)

```csharp
public sealed class OperatingSystemSnapshotProvider : MacOSSnapshotProvider<OperatingSystemSnapshot>, ISnapshotProvider<OperatingSystemSnapshot>
```

Reads [`OperatingSystemSnapshot`](../core/OperatingSystemSnapshot.md) from the version file and the kernel.

## Constructors

### OperatingSystemSnapshotProvider(IMacOSSystem?) { #operatingsystemsnapshotprovider-imacossystem }

```csharp
public OperatingSystemSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
