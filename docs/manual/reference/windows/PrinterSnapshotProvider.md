# PrinterSnapshotProvider

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/Providers/PrinterSnapshotProvider.cs)

```csharp
public sealed class PrinterSnapshotProvider : WmiCollectionSnapshotProvider<PrinterSnapshot>, ISnapshotProvider<PrinterSnapshot[]>
```

WMI provider for [`PrinterSnapshot`](../core/PrinterSnapshot.md). Queries Win32_Printer.

## Constructors

### PrinterSnapshotProvider(IWmiQueryExecutor?) { #printersnapshotprovider-iwmiqueryexecutor }

```csharp
public PrinterSnapshotProvider(IWmiQueryExecutor? executor = null)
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
protected override PrinterSnapshot Map(WmiRow row)
```

Creates the snapshot of one WMI object.

**Parameters**

- `row` - The properties of the object.

**Returns**

The snapshot.
