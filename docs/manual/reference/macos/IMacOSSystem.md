# IMacOSSystem

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.MacOS/IMacOSSystem.cs)

```csharp
public interface IMacOSSystem
```

The parts of macOS that the providers read. Behind an interface so tests can supply values without a real machine.

A new version can add members, so an implementation may need changes to update.

## Methods

### GetAudioDevices() { #getaudiodevices }

```csharp
IReadOnlyList<AudioDeviceInfo> GetAudioDevices()
```

Returns the devices that play or record sound.

**Returns**

One item for each device.

### GetDisplays() { #getdisplays }

```csharp
IReadOnlyList<DisplayInfo> GetDisplays()
```

Returns the connected displays.

**Returns**

One item for each display.

### GetEnvironment() { #getenvironment }

```csharp
IReadOnlyDictionary<string, string> GetEnvironment()
```

Returns the environment variables of this process.

**Returns**

The values by name.

### GetMounts() { #getmounts }

```csharp
IReadOnlyList<MountedFileSystem> GetMounts()
```

Returns the mounted file systems.

**Returns**

One item for each mount point.

### GetNetworkInterfaces() { #getnetworkinterfaces }

```csharp
IReadOnlyList<NetworkInterfaceInfo> GetNetworkInterfaces()
```

Returns the network interfaces.

**Returns**

One item for each interface, including loopback.

### GetProcesses(bool) { #getprocesses-bool }

```csharp
IReadOnlyList<ProcessInfo> GetProcesses(bool includeArguments)
```

Returns the running processes.

**Parameters**

- `includeArguments` - Whether to read command line arguments, which can contain secrets.

**Returns**

One item for each process.

### GetRegistryEntries(string) { #getregistryentries-string }

```csharp
IReadOnlyList<RegistryEntry> GetRegistryEntries(string className)
```

Returns the devices and drivers of a class, or of one derived from it.

**Parameters**

- `className` - Class name, such as `IOMedia`.

**Returns**

The entries in the IOKit registry.

### GetRegistryEntry(string) { #getregistryentry-string }

```csharp
RegistryEntry? GetRegistryEntry(string path)
```

Returns the entry at a path in the IOKit registry, or `null` if there is none.

**Parameters**

- `path` - Path with its plane, such as `IODeviceTree:/chosen`.

**Returns**

The entry, without its parents.

### GetUsers() { #getusers }

```csharp
IReadOnlyList<UserInfo> GetUsers()
```

Returns the user accounts.

**Returns**

One item for each account, including those of the system.

### List(string) { #list-string }

```csharp
IReadOnlyList<string>? List(string directory)
```

Returns the names in a directory, sorted, or `null` if it does not exist.

**Parameters**

- `directory` - Full path of the directory.

**Returns**

The names of the files and directories in it, without their path.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not list the directory.

### ReadKernelValue(string) { #readkernelvalue-string }

```csharp
byte[]? ReadKernelValue(string name)
```

Returns a value of the kernel, or `null` if it has none with this name.

**Parameters**

- `name` - Name as in the `sysctl` command, such as `hw.memsize`.

**Returns**

The value as stored by the kernel.

### ReadProcessorTicks() { #readprocessorticks }

```csharp
(uint User, uint System, uint Idle, uint Nice)? ReadProcessorTicks()
```

Reads cumulative processor ticks for the whole machine from Mach.

**Returns**

Ticks by state, or `null` if unavailable.

### ReadPropertyList(string) { #readpropertylist-string }

```csharp
IReadOnlyDictionary<string, object?>? ReadPropertyList(string path)
```

Returns the values in a property list file, or `null` if it does not exist, is not valid or is larger than 1 MB. The values have the same types as those of [`RegistryEntry.Properties`](RegistryEntry.md#properties).

**Parameters**

- `path` - Full path of the file, in XML or binary format.

**Returns**

The values by key.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not read the file.

### ReadSensors(char) { #readsensors-char }

```csharp
IReadOnlyDictionary<string, double>? ReadSensors(char prefix)
```

Returns the values of the sensors whose key starts with a letter, or `null` if the machine has no system management controller that can be read.

**Parameters**

- `prefix` - First letter: `F` for fans, `T` for temperatures.

**Returns**

The values by key.

### ReadText(string) { #readtext-string }

```csharp
string? ReadText(string path)
```

Returns the text of a file, or `null` if it does not exist.

**Parameters**

- `path` - Full path of the file.

**Returns**

The text.

**Exceptions**

- `UnauthorizedAccessException` - The current user may not read the file.

### ResolvePath(string) { #resolvepath-string }

```csharp
string ResolvePath(string path)
```

Follows all links in a path.

**Parameters**

- `path` - Full path of a file.

**Returns**

The path of the real file, or <code class="paramref">path</code> itself if there is none.
