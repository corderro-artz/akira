---
hide:
  - toc
---

# Vaporsoft.Akira.Windows

Reads WMI.

## Main types

| Type | Description |
| --- | --- |
| [MachineSnapshotCollector](MachineSnapshotCollector.md) | Members that are not public. Collects a [`MachineSnapshot`](../../reference/core/MachineSnapshot.md) from WMI. |
| [WmiCollectionSnapshotProvider&lt;TSnapshot&gt;](WmiCollectionSnapshotProvider.md) | Members that are not public. Base class for providers of a WMI class that can have several objects, such as Win32_DiskDrive. |
| [WmiProvider&lt;TSnapshot, TResult&gt;](WmiProvider.md) | Members that are not public. What [`WmiSnapshotProvider<TSnapshot>`](../../reference/windows/WmiSnapshotProvider.md) and [`WmiCollectionSnapshotProvider<TSnapshot>`](../../reference/windows/WmiCollectionSnapshotProvider.md) have in common: they query a WMI class, map its objects, and turn errors into results. |
| [WmiRow](WmiRow.md) | Members that are not public. The properties of one WMI object, read by name as .NET values. |
| [WmiSnapshotProvider&lt;TSnapshot&gt;](WmiSnapshotProvider.md) | Members that are not public. Base class for providers of a WMI class with one object, such as Win32_OperatingSystem. |

## Providers

| Type | Description |
| --- | --- |
| [VideoControllerSnapshotProvider](VideoControllerSnapshotProvider.md) | Members that are not public. WMI provider for [`VideoControllerSnapshot`](../../reference/core/VideoControllerSnapshot.md). |

## Sources

| Type | Description |
| --- | --- |
| [FastPropertyExecutor](FastPropertyExecutor.md) | Takes one property from another source, because WMI needs long to compute it. |
| [NativeMethods](NativeMethods.md) | Functions of Windows. |
| [ProcessorLoad](ProcessorLoad.md) | Measures the load of all processors together. |
| [VideoMemory](VideoMemory.md) | Reads the memory size that a graphics driver stores in the registry. |
