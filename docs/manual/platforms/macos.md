# macOS

`Vaporsoft.Akira.MacOS` calls the system libraries, on Intel and Apple silicon.

- **Root** is needed for printers, and for the command line, memory, times and open files of other users'
  processes. See [Ask for elevated rights](../guide/elevation.md).
- **Memory modules** are listed only on Intel. Apple silicon has none: its memory is part of the processor.
- **Processor load** comes from two readings of the system-wide CPU counters returned by Mach
  `host_statistics`.
- **Fans and temperatures** come from the system management controller, which Apple does not document.
  Virtual machines often have none, which sets `IsSupported` to `false`.
- **Services** are the daemons of launchd. One counts as running if launchd has started a process with its
  program. `State` is `Unknown` if several services share that program.
- **Startup commands** are the launch agents in `/Library` and of each user. macOS has no public way to list
  the login items of other applications.

[Reference →](../reference/macos/index.md)


### Display topology

Each CoreGraphics online display is returned independently, including mirrors. Pixel dimensions, desktop bounds, primary/active roles and nominal refresh remain separate. Zero refresh means unknown, not zero hertz. Graphics-adapter association is left unknown because the provider cannot establish it. The inventory is sized dynamically and failed enumeration is an error, not an empty collection. With multiple physical CPU packages, global core, thread and cache totals are not split into assumed equal shares.
