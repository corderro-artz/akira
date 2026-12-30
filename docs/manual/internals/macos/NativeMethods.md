# NativeMethods

Namespace `Vaporsoft.Akira.MacOS` · [Source](https://github.com/vaporsoft-dev/akira/blob/main/src/Akira.MacOS/Sources/NativeMethods.cs)

```csharp
internal static class NativeMethods
```

Functions of the macOS system libraries, named as in their documentation.

## Fields

| Name | Type | Description |
| --- | --- | --- |
| `CoreAudio = "/System/Library/Frameworks/CoreAudio.framework/CoreAudio"` | `string` | Full path of the library for sound devices. |
| `CoreFoundation = "/System/Library/Frameworks/CoreFoundation.framework/CoreFoundation"` | `string` | Full path of the Core Foundation library. |
| `CoreGraphics = "/System/Library/Frameworks/CoreGraphics.framework/CoreGraphics"` | `string` | Full path of the library for displays. |
| `Frameworks = "/System/Library/Frameworks/"` | `string` | The directory of all frameworks. |
| `IOKit = "/System/Library/Frameworks/IOKit.framework/IOKit"` | `string` | Full path of the library for devices and their drivers. |
| `System = "libSystem.dylib"` | `string` | The library with the functions of the kernel and of C. |
| `SystemConfiguration = "/System/Library/Frameworks/SystemConfiguration.framework/SystemConfiguration"` | `string` | Full path of the library for the network settings. |

## Methods

### AudioObjectGetPropertyData(uint, in AudioProperty, uint, void*, ref uint, void*) { #audioobjectgetpropertydata-uint-in-audioproperty-uint-void-ref-uint-void }

```csharp
public static int AudioObjectGetPropertyData(uint device, in NativeMethods.AudioProperty property, uint qualifierSize, void* qualifier, ref uint size, void* data)
```

Reads a property of a sound device.

**Parameters**

- `device` - The device.
- `property` - The property.
- `qualifierSize` - Always 0.
- `qualifier` - Always null.
- `size` - The size of the value, in bytes.
- `data` - Receives the value.

**Returns**

0, or an error code.

### AudioObjectGetPropertyDataSize(uint, in AudioProperty, uint, void*, out uint) { #audioobjectgetpropertydatasize-uint-in-audioproperty-uint-void-out-uint }

```csharp
public static int AudioObjectGetPropertyDataSize(uint device, in NativeMethods.AudioProperty property, uint qualifierSize, void* qualifier, out uint size)
```

Returns the size of a property of a sound device.

**Parameters**

- `device` - The device.
- `property` - The property.
- `qualifierSize` - Always 0.
- `qualifier` - Always null.
- `size` - Receives the size, in bytes.

**Returns**

0, or an error code.

### CFArrayGetCount(nint) { #cfarraygetcount-nint }

```csharp
public static extern nint CFArrayGetCount(nint array)
```

Returns the length of a list.

**Parameters**

- `array` - The list.

**Returns**

The number of items.

### CFArrayGetTypeID() { #cfarraygettypeid }

```csharp
public static extern nuint CFArrayGetTypeID()
```

Returns the type of lists.

**Returns**

The type.

### CFArrayGetValueAtIndex(nint, nint) { #cfarraygetvalueatindex-nint-nint }

```csharp
public static extern nint CFArrayGetValueAtIndex(nint array, nint index)
```

Returns an item of a list.

**Parameters**

- `array` - The list.
- `index` - The position of the item.

**Returns**

The item, which belongs to the list.

### CFBooleanGetTypeID() { #cfbooleangettypeid }

```csharp
public static extern nuint CFBooleanGetTypeID()
```

Returns the type of true and false.

**Returns**

The type.

### CFBooleanGetValue(nint) { #cfbooleangetvalue-nint }

```csharp
public static extern byte CFBooleanGetValue(nint boolean)
```

Converts true or false.

**Parameters**

- `boolean` - The value.

**Returns**

0 for false.

### CFDataCreate(nint, byte*, nint) { #cfdatacreate-nint-byte-nint }

```csharp
public static extern nint CFDataCreate(nint allocator, byte* bytes, nint length)
```

Copies bytes to a value.

**Parameters**

- `allocator` - Always 0, for the default memory.
- `bytes` - The bytes.
- `length` - The number of bytes.

**Returns**

The value, to be released.

### CFDataGetBytePtr(nint) { #cfdatagetbyteptr-nint }

```csharp
public static extern byte* CFDataGetBytePtr(nint data)
```

Returns the bytes of a value.

**Parameters**

- `data` - The bytes.

**Returns**

The bytes, which belong to the value.

### CFDataGetLength(nint) { #cfdatagetlength-nint }

```csharp
public static extern nint CFDataGetLength(nint data)
```

Returns how many bytes a value has.

**Parameters**

- `data` - The bytes.

**Returns**

The number of bytes.

### CFDataGetTypeID() { #cfdatagettypeid }

```csharp
public static extern nuint CFDataGetTypeID()
```

Returns the type of bytes.

**Returns**

The type.

### CFDateGetAbsoluteTime(nint) { #cfdategetabsolutetime-nint }

```csharp
public static extern double CFDateGetAbsoluteTime(nint date)
```

Converts a date.

**Parameters**

- `date` - The date.

**Returns**

The seconds since the start of 2001 in UTC.

### CFDateGetTypeID() { #cfdategettypeid }

```csharp
public static extern nuint CFDateGetTypeID()
```

Returns the type of dates.

**Returns**

The type.

### CFDictionaryGetCount(nint) { #cfdictionarygetcount-nint }

```csharp
public static extern nint CFDictionaryGetCount(nint dictionary)
```

Returns the size of a dictionary.

**Parameters**

- `dictionary` - The dictionary.

**Returns**

The number of keys.

### CFDictionaryGetKeysAndValues(nint, nint*, nint*) { #cfdictionarygetkeysandvalues-nint-nint-nint }

```csharp
public static extern void CFDictionaryGetKeysAndValues(nint dictionary, nint* keys, nint* values)
```

Copies all keys and values of a dictionary, which still own them.

**Parameters**

- `dictionary` - The dictionary.
- `keys` - Receives the keys.
- `values` - Receives the values.

### CFDictionaryGetTypeID() { #cfdictionarygettypeid }

```csharp
public static extern nuint CFDictionaryGetTypeID()
```

Returns the type of dictionaries.

**Returns**

The type.

### CFGetTypeID(nint) { #cfgettypeid-nint }

```csharp
public static extern nuint CFGetTypeID(nint value)
```

Returns the type of a value.

**Parameters**

- `value` - The value.

**Returns**

The type.

### CFNumberGetTypeID() { #cfnumbergettypeid }

```csharp
public static extern nuint CFNumberGetTypeID()
```

Returns the type of numbers.

**Returns**

The type.

### CFNumberGetValue(nint, nint, void*) { #cfnumbergetvalue-nint-nint-void }

```csharp
public static extern byte CFNumberGetValue(nint number, nint type, void* value)
```

Converts a number.

**Parameters**

- `number` - The number.
- `type` - The type to convert to.
- `value` - Receives the number.

**Returns**

0 if the number does not fit exactly.

### CFNumberIsFloatType(nint) { #cfnumberisfloattype-nint }

```csharp
public static extern byte CFNumberIsFloatType(nint number)
```

Returns whether a number has a decimal point.

**Parameters**

- `number` - The number.

**Returns**

0 for an integer.

### CFPropertyListCreateWithData(nint, nint, nuint, nint*, nint*) { #cfpropertylistcreatewithdata-nint-nint-nuint-nint-nint }

```csharp
public static extern nint CFPropertyListCreateWithData(nint allocator, nint data, nuint options, nint* format, nint* error)
```

Reads a property list.

**Parameters**

- `allocator` - Always 0, for the default memory.
- `data` - The bytes.
- `options` - Always 0.
- `format` - Receives the format, or null.
- `error` - Receives an error, or null.

**Returns**

The value, to be released, or 0 if it is not valid.

### CFRelease(nint) { #cfrelease-nint }

```csharp
public static extern void CFRelease(nint value)
```

Releases a value.

**Parameters**

- `value` - The value.

### CFStringGetCharacters(nint, TextRange, char*) { #cfstringgetcharacters-nint-textrange-char }

```csharp
public static extern void CFStringGetCharacters(nint text, NativeMethods.TextRange range, char* buffer)
```

Copies the characters of a text.

**Parameters**

- `text` - The text.
- `range` - The part to copy.
- `buffer` - Receives the characters.

### CFStringGetLength(nint) { #cfstringgetlength-nint }

```csharp
public static extern nint CFStringGetLength(nint text)
```

Returns the length of a text.

**Parameters**

- `text` - The text.

**Returns**

The number of UTF-16 characters.

### CFStringGetTypeID() { #cfstringgettypeid }

```csharp
public static extern nuint CFStringGetTypeID()
```

Returns the type of texts.

**Returns**

The type.

### CFURLCopyResourcePropertyForKey(nint, nint, nint*, nint*) { #cfurlcopyresourcepropertyforkey-nint-nint-nint-nint }

```csharp
public static extern byte CFURLCopyResourcePropertyForKey(nint url, nint key, nint* value, nint* error)
```

Reads a property of a file or volume.

**Parameters**

- `url` - The URL.
- `key` - The name of the property.
- `value` - Receives the value, to be released.
- `error` - Receives an error, or null.

**Returns**

0 if it failed.

### CFURLCreateFromFileSystemRepresentation(nint, byte*, nint, byte) { #cfurlcreatefromfilesystemrepresentation-nint-byte-nint-byte }

```csharp
public static extern nint CFURLCreateFromFileSystemRepresentation(nint allocator, byte* path, nint length, byte isDirectory)
```

Converts a path to a URL.

**Parameters**

- `allocator` - Always 0, for the default memory.
- `path` - The path.
- `length` - The number of bytes.
- `isDirectory` - Whether the path is a directory.

**Returns**

The URL, to be released, or 0 if it failed.

### CGDisplayBounds(uint) { #cgdisplaybounds-uint }

```csharp
public static extern NativeMethods.DisplayBounds CGDisplayBounds(uint display)
```

Returns the bounds in global desktop coordinates.

**Parameters**

- `display` - The display.

**Returns**

The native rectangle.

### CGDisplayCopyDisplayMode(uint) { #cgdisplaycopydisplaymode-uint }

```csharp
public static extern nint CGDisplayCopyDisplayMode(uint display)
```

Returns the current mode of a display.

**Parameters**

- `display` - The display.

**Returns**

The mode, to be released, or 0 if it failed.

### CGDisplayIsActive(uint) { #cgdisplayisactive-uint }

```csharp
public static extern int CGDisplayIsActive(uint display)
```

Returns whether an online display is drawable.

**Parameters**

- `display` - The display.

**Returns**

Nonzero when active.

### CGDisplayIsBuiltin(uint) { #cgdisplayisbuiltin-uint }

```csharp
public static extern int CGDisplayIsBuiltin(uint display)
```

Returns whether a display is part of the computer.

**Parameters**

- `display` - The display.

**Returns**

0 if it is not.

### CGDisplayIsInMirrorSet(uint) { #cgdisplayisinmirrorset-uint }

```csharp
public static extern int CGDisplayIsInMirrorSet(uint display)
```

Returns whether a display participates in a mirror set.

**Parameters**

- `display` - The display.

**Returns**

Nonzero when mirrored.

### CGDisplayMirrorsDisplay(uint) { #cgdisplaymirrorsdisplay-uint }

```csharp
public static extern uint CGDisplayMirrorsDisplay(uint display)
```

Finds the display mirrored by a target.

**Parameters**

- `display` - The display.

**Returns**

The source display, or zero.

### CGDisplayModeGetPixelHeight(nint) { #cgdisplaymodegetpixelheight-nint }

```csharp
public static extern nuint CGDisplayModeGetPixelHeight(nint mode)
```

Returns the height of a mode.

**Parameters**

- `mode` - The mode.

**Returns**

The height in pixels.

### CGDisplayModeGetPixelWidth(nint) { #cgdisplaymodegetpixelwidth-nint }

```csharp
public static extern nuint CGDisplayModeGetPixelWidth(nint mode)
```

Returns the width of a mode.

**Parameters**

- `mode` - The mode.

**Returns**

The width in pixels.

### CGDisplayModeGetRefreshRate(nint) { #cgdisplaymodegetrefreshrate-nint }

```csharp
public static extern double CGDisplayModeGetRefreshRate(nint mode)
```

Returns the refresh rate of a mode.

**Parameters**

- `mode` - The mode.

**Returns**

The rate in hertz, or 0 if it is not known.

### CGDisplayModelNumber(uint) { #cgdisplaymodelnumber-uint }

```csharp
public static extern uint CGDisplayModelNumber(uint display)
```

Returns the model of a display.

**Parameters**

- `display` - The display.

**Returns**

The number.

### CGDisplayModeRelease(nint) { #cgdisplaymoderelease-nint }

```csharp
public static extern void CGDisplayModeRelease(nint mode)
```

Releases a mode.

**Parameters**

- `mode` - The mode.

### CGDisplayRotation(uint) { #cgdisplayrotation-uint }

```csharp
public static extern double CGDisplayRotation(uint display)
```

Returns the display rotation.

**Parameters**

- `display` - The display.

**Returns**

Degrees.

### CGDisplayVendorNumber(uint) { #cgdisplayvendornumber-uint }

```csharp
public static extern uint CGDisplayVendorNumber(uint display)
```

Returns the manufacturer of a display.

**Parameters**

- `display` - The display.

**Returns**

The number.

### CGGetOnlineDisplayList(uint, uint*, out uint) { #cggetonlinedisplaylist-uint-uint-out-uint }

```csharp
public static int CGGetOnlineDisplayList(uint maximum, uint* displays, out uint count)
```

Lists the connected displays.

**Parameters**

- `maximum` - The size of the list.
- `displays` - Receives the displays.
- `count` - Receives the number of displays.

**Returns**

0, or an error code.

### CGMainDisplayID() { #cgmaindisplayid }

```csharp
public static extern uint CGMainDisplayID()
```

Returns the display with the menu bar.

**Returns**

The display.

### endpwent() { #endpwent }

```csharp
public static extern void endpwent()
```

Ends reading the user accounts.

### getfsstat_x64(byte*, int, int) { #getfsstat-x64-byte-int-int }

```csharp
public static extern int getfsstat_x64(byte* buffer, int size, int flags)
```

Lists the mounted file systems on Intel, where the plain name is an older version with a smaller structure.

**Parameters**

- `buffer` - Receives the data.
- `size` - The size of the buffer, in bytes.
- `flags` - Whether to ask servers for current values.

**Returns**

The number of file systems, or -1 if it failed.

### getfsstat(byte*, int, int) { #getfsstat-byte-int-int }

```csharp
public static extern int getfsstat(byte* buffer, int size, int flags)
```

Lists the mounted file systems.

**Parameters**

- `buffer` - Receives the data.
- `size` - The size of the buffer, in bytes.
- `flags` - Whether to ask servers for current values.

**Returns**

The number of file systems, or -1 if it failed.

### getpwent() { #getpwent }

```csharp
public static extern NativeMethods.Password* getpwent()
```

Returns the next user account.

**Returns**

The account, which is valid until the next call, or null after the last one.

### getsid(int) { #getsid-int }

```csharp
public static extern int getsid(int pid)
```

Returns the session of a process.

**Parameters**

- `pid` - The process ID.

**Returns**

The session ID, or -1 if it failed.

### host_statistics(uint, int, uint*, ref uint) { #host-statistics-uint-int-uint-ref-uint }

```csharp
public static int host_statistics(uint host, int flavor, uint* info, ref uint count)
```

Reads host statistics.

**Parameters**

- `host` - The host port.
- `flavor` - The statistics to read.
- `info` - Receives the requested structure.
- `count` - The capacity and then the result size in 32-bit words.

**Returns**

Zero on success.

### if_nametoindex(string) { #if-nametoindex-string }

```csharp
public static uint if_nametoindex(string name)
```

Returns the number of a network interface.

**Parameters**

- `name` - The name of the interface.

**Returns**

The number, or 0 if there is no such interface.

### IOConnectCallStructMethod(uint, uint, byte*, nuint, byte*, ref nuint) { #ioconnectcallstructmethod-uint-uint-byte-nuint-byte-ref-nuint }

```csharp
public static int IOConnectCallStructMethod(uint connection, uint selector, byte* input, nuint inputSize, byte* output, ref nuint outputSize)
```

Calls a function of a driver with a structure.

**Parameters**

- `connection` - The connection.
- `selector` - The number of the function.
- `input` - The structure to send.
- `inputSize` - Its size, in bytes.
- `output` - Receives the answer.
- `outputSize` - The size of the answer, in bytes.

**Returns**

0, or an error code.

### IOIteratorNext(uint) { #ioiteratornext-uint }

```csharp
public static extern uint IOIteratorNext(uint iterator)
```

Returns the next entry.

**Parameters**

- `iterator` - The list of entries.

**Returns**

The entry, to be released, or 0 after the last one.

### IOObjectGetClass(uint, byte*) { #ioobjectgetclass-uint-byte }

```csharp
public static extern int IOObjectGetClass(uint value, byte* name)
```

Reads the class of an entry.

**Parameters**

- `value` - The entry.
- `name` - Receives the name, with up to 128 bytes.

**Returns**

0, or an error code.

### IOObjectRelease(uint) { #ioobjectrelease-uint }

```csharp
public static extern int IOObjectRelease(uint value)
```

Releases an entry or a list of entries.

**Parameters**

- `value` - The entry or list.

**Returns**

0, or an error code.

### IORegistryEntryCreateCFProperties(uint, out nint, nint, uint) { #ioregistryentrycreatecfproperties-uint-out-nint-nint-uint }

```csharp
public static int IORegistryEntryCreateCFProperties(uint entry, out nint properties, nint allocator, uint options)
```

Reads all properties of an entry.

**Parameters**

- `entry` - The entry.
- `properties` - Receives the dictionary, to be released.
- `allocator` - Always 0, for the default memory.
- `options` - Always 0.

**Returns**

0, or an error code.

### IORegistryEntryFromPath(uint, string) { #ioregistryentryfrompath-uint-string }

```csharp
public static uint IORegistryEntryFromPath(uint mainPort, string path)
```

Finds an entry by its path.

**Parameters**

- `mainPort` - Always 0, for the default port.
- `path` - The path.

**Returns**

The entry, to be released, or 0 if there is none.

### IORegistryEntryGetName(uint, byte*) { #ioregistryentrygetname-uint-byte }

```csharp
public static extern int IORegistryEntryGetName(uint entry, byte* name)
```

Reads the name of an entry.

**Parameters**

- `entry` - The entry.
- `name` - Receives the name, with up to 128 bytes.

**Returns**

0, or an error code.

### IORegistryEntryGetParentEntry(uint, string, out uint) { #ioregistryentrygetparententry-uint-string-out-uint }

```csharp
public static int IORegistryEntryGetParentEntry(uint entry, string plane, out uint parent)
```

Returns the entry above another one.

**Parameters**

- `entry` - The entry.
- `plane` - The name of the plane, which decides what is above an entry.
- `parent` - Receives the entry, to be released.

**Returns**

0, or an error code.

### IORegistryEntryGetRegistryEntryID(uint, out ulong) { #ioregistryentrygetregistryentryid-uint-out-ulong }

```csharp
public static int IORegistryEntryGetRegistryEntryID(uint entry, out ulong id)
```

Reads the unique ID of an entry.

**Parameters**

- `entry` - The entry.
- `id` - Receives the ID.

**Returns**

0, or an error code.

### IOServiceClose(uint) { #ioserviceclose-uint }

```csharp
public static extern int IOServiceClose(uint connection)
```

Ends the connection to a driver.

**Parameters**

- `connection` - The connection.

**Returns**

0, or an error code.

### IOServiceGetMatchingService(uint, nint) { #ioservicegetmatchingservice-uint-nint }

```csharp
public static extern uint IOServiceGetMatchingService(uint mainPort, nint matching)
```

Searches for one entry. Releases <code class="paramref">matching</code>.

**Parameters**

- `mainPort` - Always 0, for the default port.
- `matching` - The description of the entries.

**Returns**

The entry, to be released, or 0 if there is none.

### IOServiceGetMatchingServices(uint, nint, out uint) { #ioservicegetmatchingservices-uint-nint-out-uint }

```csharp
public static int IOServiceGetMatchingServices(uint mainPort, nint matching, out uint iterator)
```

Searches for entries. Releases <code class="paramref">matching</code>.

**Parameters**

- `mainPort` - Always 0, for the default port.
- `matching` - The description of the entries.
- `iterator` - Receives the list, to be released.

**Returns**

0, or an error code.

### IOServiceMatching(string) { #ioservicematching-string }

```csharp
public static nint IOServiceMatching(string className)
```

Describes the entries of a class, to search for them.

**Parameters**

- `className` - The name of the class.

**Returns**

The description, which the search releases.

### IOServiceOpen(uint, uint, uint, out uint) { #ioserviceopen-uint-uint-uint-out-uint }

```csharp
public static int IOServiceOpen(uint service, uint task, uint type, out uint connection)
```

Connects to a driver.

**Parameters**

- `service` - The entry of the driver.
- `task` - The port of this process.
- `type` - Always 0.
- `connection` - Receives the connection, to be closed.

**Returns**

0, or an error code.

### mach_host_self() { #mach-host-self }

```csharp
public static extern uint mach_host_self()
```

Acquires a send right for the host.

**Returns**

The host port.

### mach_port_deallocate(uint, uint) { #mach-port-deallocate-uint-uint }

```csharp
public static extern int mach_port_deallocate(uint task, uint port)
```

Releases a port right.

**Parameters**

- `task` - The task owning the right.
- `port` - The port name.

**Returns**

Zero on success.

### mach_task_self() { #mach-task-self }

```csharp
public static extern uint mach_task_self()
```

Returns the port that stands for this process.

**Returns**

The port.

### mach_timebase_info(uint*) { #mach-timebase-info-uint }

```csharp
public static extern int mach_timebase_info(uint* numeratorAndDenominator)
```

Reads the unit of the times that the kernel reports.

**Parameters**

- `numeratorAndDenominator` - Receives two numbers: nanoseconds = ticks * first / second.

**Returns**

0, or an error code.

### proc_pidinfo(int, int, ulong, byte*, int) { #proc-pidinfo-int-int-ulong-byte-int }

```csharp
public static extern int proc_pidinfo(int pid, int flavor, ulong argument, byte* buffer, int size)
```

Reads information about a process.

**Parameters**

- `pid` - The process ID.
- `flavor` - What to read.
- `argument` - Depends on what is read.
- `buffer` - Receives the data.
- `size` - The size of the buffer, in bytes.

**Returns**

The number of bytes written, or 0 if it failed.

### proc_pidpath(int, byte*, uint) { #proc-pidpath-int-byte-uint }

```csharp
public static extern int proc_pidpath(int pid, byte* buffer, uint size)
```

Reads the path of the program that a process runs.

**Parameters**

- `pid` - The process ID.
- `buffer` - Receives the path.
- `size` - The size of the buffer, in bytes.

**Returns**

The length of the path, or 0 if it failed.

### realpath(string, byte*) { #realpath-string-byte }

```csharp
public static byte* realpath(string path, byte* resolved)
```

Follows all links in a path.

**Parameters**

- `path` - The path.
- `resolved` - Receives the path, or null to get a new buffer.

**Returns**

The path, to be released with `free` if <code class="paramref">resolved</code> is null, or null if it failed.

### SCNetworkInterfaceCopyAll() { #scnetworkinterfacecopyall }

```csharp
public static extern nint SCNetworkInterfaceCopyAll()
```

Lists the network interfaces that can be configured.

**Returns**

The list, to be released.

### SCNetworkInterfaceGetBSDName(nint) { #scnetworkinterfacegetbsdname-nint }

```csharp
public static extern nint SCNetworkInterfaceGetBSDName(nint networkInterface)
```

Returns the name of a network interface, such as en0.

**Parameters**

- `networkInterface` - The interface.

**Returns**

The text, which belongs to the interface, or 0.

### SCNetworkInterfaceGetInterfaceType(nint) { #scnetworkinterfacegetinterfacetype-nint }

```csharp
public static extern nint SCNetworkInterfaceGetInterfaceType(nint networkInterface)
```

Returns the type of a network interface, such as Ethernet.

**Parameters**

- `networkInterface` - The interface.

**Returns**

The text, which belongs to the interface, or 0.

### SCNetworkInterfaceGetLocalizedDisplayName(nint) { #scnetworkinterfacegetlocalizeddisplayname-nint }

```csharp
public static extern nint SCNetworkInterfaceGetLocalizedDisplayName(nint networkInterface)
```

Returns the name of a network interface that the settings show.

**Parameters**

- `networkInterface` - The interface.

**Returns**

The text, which belongs to the interface, or 0.

### setpwent() { #setpwent }

```csharp
public static extern void setpwent()
```

Goes to the first user account.

### sysctl(int*, uint, byte*, ref nuint, void*, nuint) { #sysctl-int-uint-byte-ref-nuint-void-nuint }

```csharp
public static int sysctl(int* mib, uint count, byte* value, ref nuint size, void* newValue, nuint newSize)
```

Reads a value of the kernel by its numeric form.

**Parameters**

- `mib` - The numeric form.
- `count` - The number of parts in the numeric form.
- `value` - Receives the value, or null to get only its size.
- `size` - The size of the value, in bytes.
- `newValue` - A new value, or null to only read.
- `newSize` - The size of the new value.

**Returns**

0, or -1 if it failed.

### sysctlbyname(string, byte*, ref nuint, void*, nuint) { #sysctlbyname-string-byte-ref-nuint-void-nuint }

```csharp
public static int sysctlbyname(string name, byte* value, ref nuint size, void* newValue, nuint newSize)
```

Reads a value of the kernel by name.

**Parameters**

- `name` - The name of the value.
- `value` - Receives the value, or null to get only its size.
- `size` - The size of the value, in bytes.
- `newValue` - A new value, or null to only read.
- `newSize` - The size of the new value.

**Returns**

0, or -1 if it failed.

### sysctlnametomib(string, int*, ref nuint) { #sysctlnametomib-string-int-ref-nuint }

```csharp
public static int sysctlnametomib(string name, int* mib, ref nuint count)
```

Converts the name of a kernel value to its numeric form.

**Parameters**

- `name` - The name of the value.
- `mib` - Receives the numeric form.
- `count` - The number of parts in the numeric form.

**Returns**

0, or -1 if there is no such value.
