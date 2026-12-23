# PrinterSnapshotProvider

Namespace `Vaporsoft.Akira.Linux` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Linux/Providers/PrinterSnapshotProvider.cs)

```csharp
public sealed class PrinterSnapshotProvider : LinuxSnapshotProvider<PrinterSnapshot[]>, ISnapshotProvider<PrinterSnapshot[]>
```

Reads [`PrinterSnapshot`](../core/PrinterSnapshot.md) from the CUPS configuration. Needs root.

## Constructors

### PrinterSnapshotProvider(ILinuxSystem?) { #printersnapshotprovider-ilinuxsystem }

```csharp
public PrinterSnapshotProvider(ILinuxSystem? system = null)
```

**Parameters**

- `system` - The system to read, or `null` for the running one.

## Properties

### SourceName { #sourcename }

```csharp
protected override string SourceName { get; }
```

The main path the provider reads, reported in [`SnapshotResult<T>.Source`](../core/SnapshotResult.md#properties).
