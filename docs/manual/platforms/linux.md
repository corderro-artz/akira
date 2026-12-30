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


### Display and storage topology

DRM sysfs identifies connected outputs and their advertised modes. Akira optionally queries the existing encoder/CRTC using libdrm on a readable primary card node. This supplies an actual pixel mode and nominal timing rational, with preferred mode only when explicitly flagged by DRM. If access or libdrm is unavailable, current modes remain unknown; no modesetting is performed. Kernel CRTC origins are not a compositor's global desktop coordinates, so logical position and primary-display roles remain unknown. The older screen dimensions retain their advertised fallback for compatibility.

The volume inventory groups repeated mounts by the observed kernel filesystem device and includes the mount aliases. A capacity is therefore not repeated merely for a bind mount. Processor package counts are unknown when the physical package identifiers are missing.
