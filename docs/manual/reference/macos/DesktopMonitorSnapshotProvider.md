# DesktopMonitorSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/DesktopMonitorSnapshotProvider.cs)

```csharp
public sealed class DesktopMonitorSnapshotProvider : MacOSSnapshotProvider<DesktopMonitorSnapshot[]>, ISnapshotProvider<DesktopMonitorSnapshot[]>
```

Reads [`DesktopMonitorSnapshot`](../core/DesktopMonitorSnapshot.md) for each connected display.

## Constructors

### DesktopMonitorSnapshotProvider(IMacOSSystem?) { #desktopmonitorsnapshotprovider-imacossystem }

```csharp
public DesktopMonitorSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
