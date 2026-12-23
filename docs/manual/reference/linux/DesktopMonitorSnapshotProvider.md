# DesktopMonitorSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/DesktopMonitorSnapshotProvider.cs)

```csharp
public sealed class DesktopMonitorSnapshotProvider : LinuxSnapshotProvider<DesktopMonitorSnapshot[]>, ISnapshotProvider<DesktopMonitorSnapshot[]>
```

Reads [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md) from the connected outputs in /sys/class/drm.

## Constructors

### DesktopMonitorSnapshotProvider(ILinuxSystem?) { #desktopmonitorsnapshotprovider-ilinuxsystem }

```csharp
public DesktopMonitorSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
