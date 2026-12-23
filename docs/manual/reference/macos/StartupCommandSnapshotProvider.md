# StartupCommandSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/StartupCommandSnapshotProvider.cs)

```csharp
public sealed class StartupCommandSnapshotProvider : MacOSSnapshotProvider<StartupCommandSnapshot[]>, ISnapshotProvider<StartupCommandSnapshot[]>
```

Reads [`StartupCommandSnapshot`](../core/StartupCommandSnapshot.md) from the launch agents shared by all users, and those of each account. Leaves out the agents of macOS itself. Login items are not available.

## Constructors

### StartupCommandSnapshotProvider(IMacOSSystem?) { #startupcommandsnapshotprovider-imacossystem }

```csharp
public StartupCommandSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
