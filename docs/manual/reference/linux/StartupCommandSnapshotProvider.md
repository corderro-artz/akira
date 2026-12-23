# StartupCommandSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/StartupCommandSnapshotProvider.cs)

```csharp
public sealed class StartupCommandSnapshotProvider : LinuxSnapshotProvider<StartupCommandSnapshot[]>, ISnapshotProvider<StartupCommandSnapshot[]>
```

Reads [`StartupCommandSnapshot`](../core/StartupCommandSnapshot.md) from the desktop autostart entries shared by all users, and those of each local account. Without root, only those of the current user are available.

## Constructors

### StartupCommandSnapshotProvider(ILinuxSystem?) { #startupcommandsnapshotprovider-ilinuxsystem }

```csharp
public StartupCommandSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
