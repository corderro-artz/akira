# UserAccountSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/UserAccountSnapshotProvider.cs)

```csharp
public sealed class UserAccountSnapshotProvider : LinuxSnapshotProvider<UserAccountSnapshot[]>, ISnapshotProvider<UserAccountSnapshot[]>
```

Reads [`UserAccountSnapshot`](../core/UserAccountSnapshot.md) from the local accounts in /etc/passwd.

## Constructors

### UserAccountSnapshotProvider(ILinuxSystem?) { #useraccountsnapshotprovider-ilinuxsystem }

```csharp
public UserAccountSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
