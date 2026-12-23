# BaseBoardSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/BaseBoardSnapshotProvider.cs)

```csharp
public sealed class BaseBoardSnapshotProvider : LinuxSnapshotProvider<BaseBoardSnapshot>, ISnapshotProvider<BaseBoardSnapshot>
```

Reads [`BaseBoardSnapshot`](../core/BaseBoardSnapshot.md) from the firmware tables in /sys/class/dmi/id.

## Constructors

### BaseBoardSnapshotProvider(ILinuxSystem?) { #baseboardsnapshotprovider-ilinuxsystem }

```csharp
public BaseBoardSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
