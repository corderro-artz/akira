# OperatingSystemSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/OperatingSystemSnapshotProvider.cs)

```csharp
public sealed class OperatingSystemSnapshotProvider : LinuxSnapshotProvider<OperatingSystemSnapshot>, ISnapshotProvider<OperatingSystemSnapshot>
```

Reads [`OperatingSystemSnapshot`](../core/OperatingSystemSnapshot.md) from /etc/os-release and /proc.

## Constructors

### OperatingSystemSnapshotProvider(ILinuxSystem?) { #operatingsystemsnapshotprovider-ilinuxsystem }

```csharp
public OperatingSystemSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
