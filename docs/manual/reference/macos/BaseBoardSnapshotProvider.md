# BaseBoardSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/BaseBoardSnapshotProvider.cs)

```csharp
public sealed class BaseBoardSnapshotProvider : MacOSSnapshotProvider<BaseBoardSnapshot>, ISnapshotProvider<BaseBoardSnapshot>
```

Reads [`BaseBoardSnapshot`](../core/BaseBoardSnapshot.md) from the platform device.

## Constructors

### BaseBoardSnapshotProvider(IMacOSSystem?) { #baseboardsnapshotprovider-imacossystem }

```csharp
public BaseBoardSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
