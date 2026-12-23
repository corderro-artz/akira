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
