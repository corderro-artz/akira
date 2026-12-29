# Linux

`Vaporsoft.Akira.Linux` reads `/proc`, `/sys` and `/etc` directly.

- **Root** is needed for serial numbers, memory modules, printers, and the handle count, I/O and executable
  path of other users' processes. See [Ask for elevated rights](../guide/elevation.md).
- **Missing sources** set `IsSupported` to `false`. Virtual machines and containers often have no firmware
  tables, and services need systemd.
- **Startup commands** are listed for all users. Without root, only for the current one.
- **Network shares** are listed without their size, because asking a server that does not respond would
  block.
- **Processor load** comes from two readings of the aggregate CPU counters in `/proc/stat`. Akira counts
  I/O wait as idle time and includes guest time once.

[Reference →](../reference/linux/index.md)
