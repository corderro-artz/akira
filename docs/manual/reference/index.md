# Reference

Every public type, with its members and the documentation from the code.

| Package | Contains |
| --- | --- |
| [`Vaporsoft.Akira`](core/index.md) | The snapshots, the codes, the options and the results |
| [`Vaporsoft.Akira.Windows`](windows/index.md) | The collector and the 26 providers for Windows |
| [`Vaporsoft.Akira.Linux`](linux/index.md) | The collector and the 26 providers for Linux |
| [`Vaporsoft.Akira.MacOS`](macos/index.md) | The collector and the 26 providers for macOS |

Start with these:

- [`MachineSnapshotCollector`](windows/MachineSnapshotCollector.md) collects the snapshots
- [`MachineSnapshotOptions`](core/MachineSnapshotOptions.md) says what to include
- [`MachineSnapshot`](core/MachineSnapshot.md) is what you get
- [`SnapshotResult<T>`](core/SnapshotResult.md) wraps each type in it

For what is not public, see [Internals](../internals/index.md).
