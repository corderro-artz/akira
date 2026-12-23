# PrinterSnapshotProvider

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Providers/PrinterSnapshotProvider.cs)

```csharp
public sealed class PrinterSnapshotProvider : MacOSSnapshotProvider<PrinterSnapshot[]>, ISnapshotProvider<PrinterSnapshot[]>
```

Reads [`PrinterSnapshot`](../core/PrinterSnapshot.md) from the CUPS configuration. Needs root.

## Constructors

### PrinterSnapshotProvider(IMacOSSystem?) { #printersnapshotprovider-imacossystem }

```csharp
public PrinterSnapshotProvider(IMacOSSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main source the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
