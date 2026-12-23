# UserAccountSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/UserAccountSnapshotProvider.cs)

```csharp
public sealed class UserAccountSnapshotProvider : WmiCollectionSnapshotProvider<UserAccountSnapshot>, ISnapshotProvider<UserAccountSnapshot[]>
```

WMI provider for [`UserAccountSnapshot`](../core/UserAccountSnapshot.md). Queries Win32_UserAccount.

## Constructors

### UserAccountSnapshotProvider(IWmiQueryExecutor?) { #useraccountsnapshotprovider-iwmiqueryexecutor }

```csharp
public UserAccountSnapshotProvider(IWmiQueryExecutor? executor = null)
```

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.

## Properties

### WmiClassName { #wmiclassname }

```csharp
protected override string WmiClassName { get; }
```

The WMI class to query, such as `Win32_Processor`.

## Methods

### Map(WmiRow) { #map-wmirow }

```csharp
protected override UserAccountSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
