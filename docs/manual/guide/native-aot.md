# Native AOT

| Package | Native AOT | Why |
| --- | --- | --- |
| `Vaporsoft.Akira` | Yes | The snapshots and their JSON conversion use no reflection or code generation at run time |
| `Vaporsoft.Akira.Linux` | Yes | Reads files in managed code |
| `Vaporsoft.Akira.MacOS` | Yes | Calls the system libraries through source-generated P/Invoke |
| `Vaporsoft.Akira.Windows` | No | `System.Management` needs built-in COM, which Native AOT does not have |

A Native AOT application on Windows can still use `Vaporsoft.Akira` to read and write snapshots that
another process collected.
