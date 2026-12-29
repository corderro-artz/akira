# Windows

`Vaporsoft.Akira.Windows` reads WMI through `System.Management`. Most types are in the namespace
`root\CIMV2`, and thermal zones are in `root\WMI`.

- **Two values do not come from WMI**, because it reports them wrongly: the processor load, which Akira
  measures itself, and video memory of 4 GB or more, which comes from the registry key of the driver.
- **Administrator rights** are needed for thermal zones, and for the path and command line of other users'
  processes. See [Ask for elevated rights](../guide/elevation.md).
- **Fans** are rarely reported by the firmware. The list is then empty.
- **Native AOT** is not supported. See [Native AOT](../guide/native-aot.md).

[Reference →](../reference/windows/index.md)


### Display topology

The monitor provider uses the read-only Windows CCD (QueryDisplayConfig) path and mode tables. Connected inactive targets and active virtual or forced targets are distinct from graphics adapters and desktop sources. Mirroring can give multiple targets the same source. Source desktop size and target signal size are distinct, and refresh is nominal (rational when reported), not instantaneous variable refresh. An exact adapter-device-instance match can associate a GPU; otherwise the association is unknown. When CCD is inaccessible, WMI is a partial legacy inventory and its dimensions are not verified current modes. The explicit WMI executor remains available for legacy collection and fixtures.

A processor load sample describes the entire host only when the Windows source covers one processor group. The value is unavailable on machines with multiple groups.
