# VideoControllerSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/Providers/VideoControllerSnapshotProvider.cs)

The internal and private members of [`VideoControllerSnapshotProvider`](../../reference/windows/VideoControllerSnapshotProvider.md).

## Constructors

### VideoControllerSnapshotProvider(IWmiQueryExecutor?, Func&lt;string, ulong?&gt;) { #videocontrollersnapshotprovider-iwmiqueryexecutor-func-string-ulong }

```csharp
internal VideoControllerSnapshotProvider(IWmiQueryExecutor? executor, Func<string, ulong?> readMemory)
```

Initializes the provider with another source for the memory size, for tests.

**Parameters**

- `executor` - Runs the WMI query, or `null` for WMI itself.
- `readMemory` - Reads the memory size of the device with the given PNP device ID.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_native` | `bool` | Whether to correlate native adapter paths on a real host. |
| `_readMemory` | `Func<string, ulong?>` | Reads the video memory of a device that WMI cannot report. |
