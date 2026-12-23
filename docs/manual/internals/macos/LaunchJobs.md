# LaunchJobs

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira.MacOS/Sources/LaunchJobs.cs)

```csharp
internal static class LaunchJobs
```

The programs that launchd starts.

## Methods

### Read(MacOSReader, string) { #read-macosreader-string }

```csharp
public static IEnumerable<LaunchJob> Read(MacOSReader reader, string directory)
```

Reads the property list of each job in a directory.

**Parameters**

- `reader` - Reads the files.
- `directory` - Full path of the directory.

**Returns**

The jobs.
