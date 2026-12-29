using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Functions of the macOS system libraries, named as in their documentation.</summary>
internal static unsafe partial class NativeMethods
{
    /// <summary>The library with the functions of the kernel and of C.</summary>
    private const string System = "libSystem.dylib";

    /// <summary>The directory of all frameworks.</summary>
    private const string Frameworks = "/System/Library/Frameworks/";
    /// <summary>Full path of the Core Foundation library.</summary>
    public const string CoreFoundation = Frameworks + "CoreFoundation.framework/CoreFoundation";

    /// <summary>Full path of the library for devices and their drivers.</summary>
    private const string IOKit = Frameworks + "IOKit.framework/IOKit";

    /// <summary>Full path of the library for displays.</summary>
    private const string CoreGraphics = Frameworks + "CoreGraphics.framework/CoreGraphics";

    /// <summary>Full path of the library for sound devices.</summary>
    private const string CoreAudio = Frameworks + "CoreAudio.framework/CoreAudio";

    /// <summary>Full path of the library for the network settings.</summary>
    private const string SystemConfiguration = Frameworks + "SystemConfiguration.framework/SystemConfiguration";

    // Kernel, processes, file systems and users.

    /// <summary>Reads a value of the kernel by name.</summary>
    /// <param name="name">The name of the value.</param>
    /// <param name="value">Receives the value, or null to get only its size.</param>
    /// <param name="size">The size of the value, in bytes.</param>
    /// <param name="newValue">A new value, or null to only read.</param>
    /// <param name="newSize">The size of the new value.</param>
    /// <returns>0, or -1 if it failed.</returns>
    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int sysctlbyname(string name, byte* value, ref nuint size, void* newValue, nuint newSize);

    /// <summary>Converts the name of a kernel value to its numeric form.</summary>
    /// <param name="name">The name of the value.</param>
    /// <param name="mib">Receives the numeric form.</param>
    /// <param name="count">The number of parts in the numeric form.</param>
    /// <returns>0, or -1 if there is no such value.</returns>
    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int sysctlnametomib(string name, int* mib, ref nuint count);

    /// <summary>Reads a value of the kernel by its numeric form.</summary>
    /// <param name="mib">The numeric form.</param>
    /// <param name="count">The number of parts in the numeric form.</param>
    /// <param name="value">Receives the value, or null to get only its size.</param>
    /// <param name="size">The size of the value, in bytes.</param>
    /// <param name="newValue">A new value, or null to only read.</param>
    /// <param name="newSize">The size of the new value.</param>
    /// <returns>0, or -1 if it failed.</returns>
    [LibraryImport(System)]
    public static partial int sysctl(int* mib, uint count, byte* value, ref nuint size, void* newValue, nuint newSize);

    /// <summary>Reads information about a process.</summary>
    /// <param name="pid">The process ID.</param>
    /// <param name="flavor">What to read.</param>
    /// <param name="argument">Depends on what is read.</param>
    /// <param name="buffer">Receives the data.</param>
    /// <param name="size">The size of the buffer, in bytes.</param>
    /// <returns>The number of bytes written, or 0 if it failed.</returns>
    [LibraryImport(System)]
    public static partial int proc_pidinfo(int pid, int flavor, ulong argument, byte* buffer, int size);

    /// <summary>Reads the path of the program that a process runs.</summary>
    /// <param name="pid">The process ID.</param>
    /// <param name="buffer">Receives the path.</param>
    /// <param name="size">The size of the buffer, in bytes.</param>
    /// <returns>The length of the path, or 0 if it failed.</returns>
    [LibraryImport(System)]
    public static partial int proc_pidpath(int pid, byte* buffer, uint size);

    /// <summary>Returns the session of a process.</summary>
    /// <param name="pid">The process ID.</param>
    /// <returns>The session ID, or -1 if it failed.</returns>
    [LibraryImport(System)]
    public static partial int getsid(int pid);

    /// <summary>Reads the unit of the times that the kernel reports.</summary>
    /// <param name="numeratorAndDenominator">Receives two numbers: nanoseconds = ticks * first /
    /// second.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(System)]
    public static partial int mach_timebase_info(uint* numeratorAndDenominator);

    /// <summary>Returns the port that stands for this process.</summary>
    /// <returns>The port.</returns>
    [LibraryImport(System)]
    public static partial uint mach_task_self();

    /// <summary>Acquires a send right for the host.</summary>
    /// <returns>The host port.</returns>
    [LibraryImport(System)]
    public static partial uint mach_host_self();

    /// <summary>Releases a port right.</summary>
    /// <param name="task">The task owning the right.</param>
    /// <param name="port">The port name.</param>
    /// <returns>Zero on success.</returns>
    [LibraryImport(System)]
    public static partial int mach_port_deallocate(uint task, uint port);

    /// <summary>Reads host statistics.</summary>
    /// <param name="host">The host port.</param>
    /// <param name="flavor">The statistics to read.</param>
    /// <param name="info">Receives the requested structure.</param>
    /// <param name="count">The capacity and then the result size in 32-bit words.</param>
    /// <returns>Zero on success.</returns>
    [LibraryImport(System)]
    public static partial int host_statistics(uint host, int flavor, uint* info, ref uint count);

    /// <summary>Lists the mounted file systems.</summary>
    /// <param name="buffer">Receives the data.</param>
    /// <param name="size">The size of the buffer, in bytes.</param>
    /// <param name="flags">Whether to ask servers for current values.</param>
    /// <returns>The number of file systems, or -1 if it failed.</returns>
    [LibraryImport(System)]
    public static partial int getfsstat(byte* buffer, int size, int flags);

    /// <summary>
    /// Lists the mounted file systems on Intel, where the plain name is an older version with a smaller
    /// structure.
    /// </summary>
    /// <param name="buffer">Receives the data.</param>
    /// <param name="size">The size of the buffer, in bytes.</param>
    /// <param name="flags">Whether to ask servers for current values.</param>
    /// <returns>The number of file systems, or -1 if it failed.</returns>
    [LibraryImport(System, EntryPoint = "getfsstat$INODE64")]
    public static partial int getfsstat_x64(byte* buffer, int size, int flags);

    /// <summary>Goes to the first user account.</summary>
    [LibraryImport(System)]
    public static partial void setpwent();

    /// <summary>Returns the next user account.</summary>
    /// <returns>The account, which is valid until the next call, or null after the last one.</returns>
    [LibraryImport(System)]
    public static partial Password* getpwent();

    /// <summary>Ends reading the user accounts.</summary>
    [LibraryImport(System)]
    public static partial void endpwent();

    /// <summary>Returns the number of a network interface.</summary>
    /// <param name="name">The name of the interface.</param>
    /// <returns>The number, or 0 if there is no such interface.</returns>
    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial uint if_nametoindex(string name);

    /// <summary>Follows all links in a path.</summary>
    /// <param name="path">The path.</param>
    /// <param name="resolved">Receives the path, or null to get a new buffer.</param>
    /// <returns>The path, to be released with <c>free</c> if <paramref name="resolved"/> is null, or
    /// null if it failed.</returns>
    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial byte* realpath(string path, byte* resolved);

    // Values shared by the frameworks.

    /// <summary>Releases a value.</summary>
    /// <param name="value">The value.</param>
    [LibraryImport(CoreFoundation)]
    public static partial void CFRelease(nint value);

    /// <summary>Returns the type of a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFGetTypeID(nint value);

    /// <summary>Returns the type of texts.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFStringGetTypeID();

    /// <summary>Returns the type of numbers.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFNumberGetTypeID();

    /// <summary>Returns the type of true and false.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFBooleanGetTypeID();

    /// <summary>Returns the type of bytes.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFDataGetTypeID();

    /// <summary>Returns the type of dates.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFDateGetTypeID();

    /// <summary>Returns the type of lists.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFArrayGetTypeID();

    /// <summary>Returns the type of dictionaries.</summary>
    /// <returns>The type.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nuint CFDictionaryGetTypeID();

    /// <summary>Returns the length of a text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number of UTF-16 characters.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFStringGetLength(nint text);

    /// <summary>Copies the characters of a text.</summary>
    /// <param name="text">The text.</param>
    /// <param name="range">The part to copy.</param>
    /// <param name="buffer">Receives the characters.</param>
    [LibraryImport(CoreFoundation)]
    public static partial void CFStringGetCharacters(nint text, TextRange range, char* buffer);

    /// <summary>Returns whether a number has a decimal point.</summary>
    /// <param name="number">The number.</param>
    /// <returns>0 for an integer.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial byte CFNumberIsFloatType(nint number);

    /// <summary>Converts a number.</summary>
    /// <param name="number">The number.</param>
    /// <param name="type">The type to convert to.</param>
    /// <param name="value">Receives the number.</param>
    /// <returns>0 if the number does not fit exactly.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial byte CFNumberGetValue(nint number, nint type, void* value);

    /// <summary>Converts true or false.</summary>
    /// <param name="boolean">The value.</param>
    /// <returns>0 for false.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial byte CFBooleanGetValue(nint boolean);

    /// <summary>Copies bytes to a value.</summary>
    /// <param name="allocator">Always 0, for the default memory.</param>
    /// <param name="bytes">The bytes.</param>
    /// <param name="length">The number of bytes.</param>
    /// <returns>The value, to be released.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFDataCreate(nint allocator, byte* bytes, nint length);

    /// <summary>Returns how many bytes a value has.</summary>
    /// <param name="data">The bytes.</param>
    /// <returns>The number of bytes.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFDataGetLength(nint data);

    /// <summary>Returns the bytes of a value.</summary>
    /// <param name="data">The bytes.</param>
    /// <returns>The bytes, which belong to the value.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial byte* CFDataGetBytePtr(nint data);

    /// <summary>Converts a date.</summary>
    /// <param name="date">The date.</param>
    /// <returns>The seconds since the start of 2001 in UTC.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial double CFDateGetAbsoluteTime(nint date);

    /// <summary>Returns the length of a list.</summary>
    /// <param name="array">The list.</param>
    /// <returns>The number of items.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFArrayGetCount(nint array);

    /// <summary>Returns an item of a list.</summary>
    /// <param name="array">The list.</param>
    /// <param name="index">The position of the item.</param>
    /// <returns>The item, which belongs to the list.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFArrayGetValueAtIndex(nint array, nint index);

    /// <summary>Returns the size of a dictionary.</summary>
    /// <param name="dictionary">The dictionary.</param>
    /// <returns>The number of keys.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFDictionaryGetCount(nint dictionary);

    /// <summary>Copies all keys and values of a dictionary, which still own them.</summary>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="keys">Receives the keys.</param>
    /// <param name="values">Receives the values.</param>
    [LibraryImport(CoreFoundation)]
    public static partial void CFDictionaryGetKeysAndValues(nint dictionary, nint* keys, nint* values);

    /// <summary>Reads a property list.</summary>
    /// <param name="allocator">Always 0, for the default memory.</param>
    /// <param name="data">The bytes.</param>
    /// <param name="options">Always 0.</param>
    /// <param name="format">Receives the format, or null.</param>
    /// <param name="error">Receives an error, or null.</param>
    /// <returns>The value, to be released, or 0 if it is not valid.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFPropertyListCreateWithData(
        nint allocator, nint data, nuint options, nint* format, nint* error);

    /// <summary>Converts a path to a URL.</summary>
    /// <param name="allocator">Always 0, for the default memory.</param>
    /// <param name="path">The path.</param>
    /// <param name="length">The number of bytes.</param>
    /// <param name="isDirectory">Whether the path is a directory.</param>
    /// <returns>The URL, to be released, or 0 if it failed.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial nint CFURLCreateFromFileSystemRepresentation(
        nint allocator, byte* path, nint length, byte isDirectory);

    /// <summary>Reads a property of a file or volume.</summary>
    /// <param name="url">The URL.</param>
    /// <param name="key">The name of the property.</param>
    /// <param name="value">Receives the value, to be released.</param>
    /// <param name="error">Receives an error, or null.</param>
    /// <returns>0 if it failed.</returns>
    [LibraryImport(CoreFoundation)]
    public static partial byte CFURLCopyResourcePropertyForKey(nint url, nint key, nint* value, nint* error);

    // Devices.

    /// <summary>Describes the entries of a class, to search for them.</summary>
    /// <param name="className">The name of the class.</param>
    /// <returns>The description, which the search releases.</returns>
    [LibraryImport(IOKit, StringMarshalling = StringMarshalling.Utf8)]
    public static partial nint IOServiceMatching(string className);

    /// <summary>Searches for entries. Releases <paramref name="matching"/>.</summary>
    /// <param name="mainPort">Always 0, for the default port.</param>
    /// <param name="matching">The description of the entries.</param>
    /// <param name="iterator">Receives the list, to be released.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IOServiceGetMatchingServices(uint mainPort, nint matching, out uint iterator);

    /// <summary>Searches for one entry. Releases <paramref name="matching"/>.</summary>
    /// <param name="mainPort">Always 0, for the default port.</param>
    /// <param name="matching">The description of the entries.</param>
    /// <returns>The entry, to be released, or 0 if there is none.</returns>
    [LibraryImport(IOKit)]
    public static partial uint IOServiceGetMatchingService(uint mainPort, nint matching);

    /// <summary>Returns the next entry.</summary>
    /// <param name="iterator">The list of entries.</param>
    /// <returns>The entry, to be released, or 0 after the last one.</returns>
    [LibraryImport(IOKit)]
    public static partial uint IOIteratorNext(uint iterator);

    /// <summary>Releases an entry or a list of entries.</summary>
    /// <param name="value">The entry or list.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IOObjectRelease(uint value);

    /// <summary>Reads the class of an entry.</summary>
    /// <param name="value">The entry.</param>
    /// <param name="name">Receives the name, with up to 128 bytes.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IOObjectGetClass(uint value, byte* name);

    /// <summary>Reads the name of an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="name">Receives the name, with up to 128 bytes.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IORegistryEntryGetName(uint entry, byte* name);

    /// <summary>Reads the unique ID of an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="id">Receives the ID.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IORegistryEntryGetRegistryEntryID(uint entry, out ulong id);

    /// <summary>Finds an entry by its path.</summary>
    /// <param name="mainPort">Always 0, for the default port.</param>
    /// <param name="path">The path.</param>
    /// <returns>The entry, to be released, or 0 if there is none.</returns>
    [LibraryImport(IOKit, StringMarshalling = StringMarshalling.Utf8)]
    public static partial uint IORegistryEntryFromPath(uint mainPort, string path);

    /// <summary>Returns the entry above another one.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="plane">The name of the plane, which decides what is above an entry.</param>
    /// <param name="parent">Receives the entry, to be released.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int IORegistryEntryGetParentEntry(uint entry, string plane, out uint parent);

    /// <summary>Reads all properties of an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="properties">Receives the dictionary, to be released.</param>
    /// <param name="allocator">Always 0, for the default memory.</param>
    /// <param name="options">Always 0.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IORegistryEntryCreateCFProperties(
        uint entry, out nint properties, nint allocator, uint options);

    /// <summary>Connects to a driver.</summary>
    /// <param name="service">The entry of the driver.</param>
    /// <param name="task">The port of this process.</param>
    /// <param name="type">Always 0.</param>
    /// <param name="connection">Receives the connection, to be closed.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IOServiceOpen(uint service, uint task, uint type, out uint connection);

    /// <summary>Ends the connection to a driver.</summary>
    /// <param name="connection">The connection.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IOServiceClose(uint connection);

    /// <summary>Calls a function of a driver with a structure.</summary>
    /// <param name="connection">The connection.</param>
    /// <param name="selector">The number of the function.</param>
    /// <param name="input">The structure to send.</param>
    /// <param name="inputSize">Its size, in bytes.</param>
    /// <param name="output">Receives the answer.</param>
    /// <param name="outputSize">The size of the answer, in bytes.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(IOKit)]
    public static partial int IOConnectCallStructMethod(
        uint connection, uint selector, byte* input, nuint inputSize, byte* output, ref nuint outputSize);

    // Displays.

    /// <summary>Lists the connected displays.</summary>
    /// <param name="maximum">The size of the list.</param>
    /// <param name="displays">Receives the displays.</param>
    /// <param name="count">Receives the number of displays.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial int CGGetOnlineDisplayList(uint maximum, uint* displays, out uint count);

    /// <summary>Returns the display with the menu bar.</summary>
    /// <returns>The display.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial uint CGMainDisplayID();

    /// <summary>Returns the manufacturer of a display.</summary>
    /// <param name="display">The display.</param>
    /// <returns>The number.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial uint CGDisplayVendorNumber(uint display);

    /// <summary>Returns the model of a display.</summary>
    /// <param name="display">The display.</param>
    /// <returns>The number.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial uint CGDisplayModelNumber(uint display);

    /// <summary>Returns whether a display is part of the computer.</summary>
    /// <param name="display">The display.</param>
    /// <returns>0 if it is not.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial int CGDisplayIsBuiltin(uint display);

    /// <summary>Returns the current mode of a display.</summary>
    /// <param name="display">The display.</param>
    /// <returns>The mode, to be released, or 0 if it failed.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial nint CGDisplayCopyDisplayMode(uint display);

    /// <summary>Returns the width of a mode.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>The width in pixels.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial nuint CGDisplayModeGetPixelWidth(nint mode);

    /// <summary>Returns the height of a mode.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>The height in pixels.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial nuint CGDisplayModeGetPixelHeight(nint mode);

    /// <summary>Returns the refresh rate of a mode.</summary>
    /// <param name="mode">The mode.</param>
    /// <returns>The rate in hertz, or 0 if it is not known.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial double CGDisplayModeGetRefreshRate(nint mode);

    /// <summary>Releases a mode.</summary>
    /// <param name="mode">The mode.</param>
    [LibraryImport(CoreGraphics)]
    public static partial void CGDisplayModeRelease(nint mode);

    /// <summary>Returns whether an online display is drawable.</summary>
    /// <param name="display">The display.</param>
    /// <returns>Nonzero when active.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial int CGDisplayIsActive(uint display);

    /// <summary>Returns whether a display participates in a mirror set.</summary>
    /// <param name="display">The display.</param>
    /// <returns>Nonzero when mirrored.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial int CGDisplayIsInMirrorSet(uint display);

    /// <summary>Finds the display mirrored by a target.</summary>
    /// <param name="display">The display.</param>
    /// <returns>The source display, or zero.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial uint CGDisplayMirrorsDisplay(uint display);

    /// <summary>Returns the bounds in global desktop coordinates.</summary>
    /// <param name="display">The display.</param>
    /// <returns>The native rectangle.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial DisplayBounds CGDisplayBounds(uint display);

    /// <summary>Returns the display rotation.</summary>
    /// <param name="display">The display.</param>
    /// <returns>Degrees.</returns>
    [LibraryImport(CoreGraphics)]
    public static partial double CGDisplayRotation(uint display);

    /// <summary>Native CGRect on supported 64-bit macOS architectures.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct DisplayBounds
    {
        /// <summary>Left.</summary>
        public double X;

        /// <summary>Top.</summary>
        public double Y;

        /// <summary>Width.</summary>
        public double Width;

        /// <summary>Height.</summary>
        public double Height;
    }

    // Sound.

    /// <summary>Returns the size of a property of a sound device.</summary>
    /// <param name="device">The device.</param>
    /// <param name="property">The property.</param>
    /// <param name="qualifierSize">Always 0.</param>
    /// <param name="qualifier">Always null.</param>
    /// <param name="size">Receives the size, in bytes.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(CoreAudio)]
    public static partial int AudioObjectGetPropertyDataSize(
        uint device, in AudioProperty property, uint qualifierSize, void* qualifier, out uint size);

    /// <summary>Reads a property of a sound device.</summary>
    /// <param name="device">The device.</param>
    /// <param name="property">The property.</param>
    /// <param name="qualifierSize">Always 0.</param>
    /// <param name="qualifier">Always null.</param>
    /// <param name="size">The size of the value, in bytes.</param>
    /// <param name="data">Receives the value.</param>
    /// <returns>0, or an error code.</returns>
    [LibraryImport(CoreAudio)]
    public static partial int AudioObjectGetPropertyData(
        uint device, in AudioProperty property, uint qualifierSize, void* qualifier, ref uint size, void* data);

    // Network settings.

    /// <summary>Lists the network interfaces that can be configured.</summary>
    /// <returns>The list, to be released.</returns>
    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceCopyAll();

    /// <summary>Returns the name of a network interface, such as en0.</summary>
    /// <param name="networkInterface">The interface.</param>
    /// <returns>The text, which belongs to the interface, or 0.</returns>
    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceGetBSDName(nint networkInterface);

    /// <summary>Returns the type of a network interface, such as Ethernet.</summary>
    /// <param name="networkInterface">The interface.</param>
    /// <returns>The text, which belongs to the interface, or 0.</returns>
    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceGetInterfaceType(nint networkInterface);

    /// <summary>Returns the name of a network interface that the settings show.</summary>
    /// <param name="networkInterface">The interface.</param>
    /// <returns>The text, which belongs to the interface, or 0.</returns>
    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceGetLocalizedDisplayName(nint networkInterface);

    /// <summary>A part of a text (CFRange).</summary>
    /// <param name="Location">The position of the first character.</param>
    /// <param name="Length">The number of characters.</param>
    public readonly record struct TextRange(nint Location, nint Length);

    /// <summary>A property of a sound device (AudioObjectPropertyAddress).</summary>
    /// <param name="Selector">Which property.</param>
    /// <param name="Scope">Whether it is about input, output or the whole device.</param>
    /// <param name="Element">The channel, or 0 for all.</param>
    public readonly record struct AudioProperty(uint Selector, uint Scope, uint Element);

    /// <summary>A user account (struct passwd). The texts end with zero.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Password
    {
        /// <summary>The user name.</summary>
        public byte* Name;

        /// <summary>A placeholder for the password.</summary>
        public byte* Hash;

        /// <summary>The user ID.</summary>
        public uint UserId;

        /// <summary>The ID of the main group.</summary>
        public uint GroupId;

        /// <summary>When the password was changed.</summary>
        public long PasswordChanged;

        /// <summary>The access class, which macOS does not use.</summary>
        public byte* AccessClass;

        /// <summary>The full name.</summary>
        public byte* FullName;

        /// <summary>Full path of the home directory.</summary>
        public byte* Home;

        /// <summary>Full path of the shell.</summary>
        public byte* Shell;

        /// <summary>When the account expires.</summary>
        public long Expires;
    }
}
