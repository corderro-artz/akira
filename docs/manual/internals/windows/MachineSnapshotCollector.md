---
hide:
  - toc
---

# MachineSnapshotCollector

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.Windows/MachineSnapshotCollector.cs)

The internal and private members of [`MachineSnapshotCollector`](../../reference/windows/MachineSnapshotCollector.md).

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `_executor` | [`IWmiQueryExecutor`](../../reference/windows/IWmiQueryExecutor.md) | Runs the queries of all providers. |
| `_nativeDisplay` | `bool` | Use native display data only for the actual machine, not an injected WMI fixture. |
