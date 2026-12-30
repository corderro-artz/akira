# DisplayConfig

Namespace `Vaporsoft.Akira.Windows` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.Windows/Sources/DisplayConfig.cs)

```csharp
internal static class DisplayConfig
```

Reads the applied display topology without changing it.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `AllPaths = 1` | `uint` | CCD all paths. |
| `InsufficientBuffer = 122` | `int` | CCD insufficient buffer. |
| `InvalidIndex = 4294967295` | `uint` | CCD invalid index. |
| `InvalidParameter = 87` | `int` | CCD invalid parameter. |
| `MaximumEntries = 16384` | `uint` | CCD maximum entries. |
| `OnlyActivePaths = 2` | `uint` | CCD only active paths. |
| `PathActive = 1` | `uint` | CCD path active. |
| `PathBoostRefreshRate = 16` | `uint` | CCD path boost refresh rate. |
| `PathSupportsVirtualMode = 8` | `uint` | CCD path supports virtual mode. |
| `SourceType = 1` | `uint` | CCD source type. |
| `TargetType = 2` | `uint` | CCD target type. |
| `VirtualModeAware = 16` | `uint` | CCD virtual mode aware. |
| `VirtualRefreshAware = 64` | `uint` | CCD virtual refresh aware. |

## Methods

### AdapterFor(string?) { #adapterfor-string }

```csharp
internal static string? AdapterFor(string? device)
```

Finds an adapter in the current topology by an exact normalized PnP instance match.

**Parameters**

- `device` - A WMI Plug and Play instance identifier.

**Returns**

A session adapter key, or null if it cannot be proven.

### AdapterInstance(Luid) { #adapterinstance-luid }

```csharp
private static string? AdapterInstance(DisplayConfig.Luid adapter)
```

Returns an adapter instance ID only for the documented device interface path format.

**Parameters**

- `adapter` - Native adapter ID.

**Returns**

A normalized device instance identifier if the path is recognized.

### AdapterPath() { #adapterpath }

```csharp
private static Regex AdapterPath()
```

### FriendlyName(Luid, uint) { #friendlyname-luid-uint }

```csharp
private static string? FriendlyName(DisplayConfig.Luid adapter, uint id)
```

Gets the reported target name, not its private device path.

**Parameters**

- `adapter` - The target adapter.
- `id` - The target ID.

**Returns**

The friendly name, or null.

### GetDeviceInfo(void*) { #getdeviceinfo-void }

```csharp
private static extern int GetDeviceInfo(void* request)
```

Invokes the native GetDeviceInfo operation.

**Parameters**

- `request` - Native request argument.

**Returns**

The native result.

### GetDisplayConfigBufferSizes(uint, out uint, out uint) { #getdisplayconfigbuffersizes-uint-out-uint-out-uint }

```csharp
private static int GetDisplayConfigBufferSizes(uint flags, out uint pathCount, out uint modeCount)
```

Invokes the native GetDisplayConfigBufferSizes operation.

**Parameters**

- `flags` - Native flags argument.
- `pathCount` - Native pathCount argument.
- `modeCount` - Native modeCount argument.

**Returns**

The native result.

### Index(uint, bool) { #index-uint-bool }

```csharp
private static uint Index(uint index, bool virtualAware)
```

Translates a path's mode-table index, including the virtual-mode union layout.

**Parameters**

- `index` - Raw mode index.
- `virtualAware` - Whether split virtual-mode indices are used.

**Returns**

The table index or invalid sentinel.

### IsActive(Path) { #isactive-path }

```csharp
private static bool IsActive(DisplayConfig.Path path)
```

Checks that the path participates in the applied topology.

**Parameters**

- `path` - The path.

**Returns**

Whether active.

### Key(Luid) { #key-luid }

```csharp
private static string Key(DisplayConfig.Luid adapter)
```

Formats a nonsecret adapter key scoped to this session.

**Parameters**

- `adapter` - The native adapter ID.

**Returns**

The session key.

### Positive(uint?) { #positive-uint }

```csharp
private static uint? Positive(uint? value)
```

Turns zero dimensions into unknown.

**Parameters**

- `value` - Reported dimension.

**Returns**

Positive dimension or null.

### Preferred(Luid, uint) { #preferred-luid-uint }

```csharp
private static (uint Width, uint Height)? Preferred(DisplayConfig.Luid adapter, uint id)
```

Gets the explicitly preferred target dimensions from CCD.

**Parameters**

- `adapter` - The target adapter.
- `id` - The target ID.

**Returns**

The preferred mode dimensions, or null.

### Project(IReadOnlyList&lt;Path&gt;, IReadOnlyList&lt;Mode&gt;, bool, Func&lt;Luid, uint, string?&gt;, Func&lt;Luid, uint, (uint Width, uint Height)?&gt;, List&lt;string&gt;) { #project-ireadonlylist-path-ireadonlylist-mode-bool-func-luid-uint-string-func-luid-uint-uint-width-uint-height-list-string }

```csharp
internal static DesktopMonitorSnapshot[] Project(IReadOnlyList<DisplayConfig.Path> paths, IReadOnlyList<DisplayConfig.Mode> modes, bool virtualAware, Func<DisplayConfig.Luid, uint, string?> name, Func<DisplayConfig.Luid, uint, (uint Width, uint Height)?> preferred, List<string> warnings)
```

Projects one row per target, not per source, driver, or candidate path.

**Parameters**

- `paths` - Native candidate paths.
- `modes` - Native modes table.
- `virtualAware` - Whether the mode-index unions are in use.
- `name` - Reads a target's friendly name.
- `preferred` - Reads a target's preferred mode.
- `warnings` - Incomplete evidence.

**Returns**

The deduplicated display inventory.

### Query(uint, CancellationToken) { #query-uint-cancellationtoken }

```csharp
private static (DisplayConfig.Path[] Paths, DisplayConfig.Mode[] Modes, bool VirtualAware) Query(uint kind, CancellationToken cancellationToken)
```

Retries changing display inventories and falls back from unsupported virtual flags.

**Parameters**

- `kind` - The path-query scope.
- `cancellationToken` - Cancels the query.

**Returns**

Paths, mode table and virtual-awareness.

### QueryDisplayConfig(uint, ref uint, Path*, ref uint, Mode*, void*) { #querydisplayconfig-uint-ref-uint-path-ref-uint-mode-void }

```csharp
private static int QueryDisplayConfig(uint flags, ref uint pathCount, DisplayConfig.Path* paths, ref uint modeCount, DisplayConfig.Mode* modes, void* topology)
```

Invokes the native QueryDisplayConfig operation.

**Parameters**

- `flags` - Native flags argument.
- `pathCount` - Native pathCount argument.
- `paths` - Native paths argument.
- `modeCount` - Native modeCount argument.
- `modes` - Native modes argument.
- `topology` - Native topology argument.

**Returns**

The native result.

### Read(CancellationToken) { #read-cancellationtoken }

```csharp
internal static (DesktopMonitorSnapshot[] Displays, string[] Warnings) Read(CancellationToken cancellationToken)
```

Reads all connected targets, including active forced or virtual outputs.

**Parameters**

- `cancellationToken` - Stops a retry before the next native request.

**Returns**

Display inventory and any incomplete evidence.

### Technology(uint) { #technology-uint }

```csharp
private static string? Technology(uint value)
```

Returns a human-readable native connection technology, without guessing unknown values.

**Parameters**

- `value` - Output technology code.

**Returns**

Connector label if recognized.
