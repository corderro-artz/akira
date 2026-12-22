using System.Runtime.InteropServices;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Functions of the macOS system libraries, named as in their documentation.</summary>
internal static unsafe partial class NativeMethods
{
    private const string System = "libSystem.dylib";
    private const string Frameworks = "/System/Library/Frameworks/";
    public const string CoreFoundation = Frameworks + "CoreFoundation.framework/CoreFoundation";
    private const string IOKit = Frameworks + "IOKit.framework/IOKit";
    private const string CoreGraphics = Frameworks + "CoreGraphics.framework/CoreGraphics";
    private const string CoreAudio = Frameworks + "CoreAudio.framework/CoreAudio";
    private const string SystemConfiguration = Frameworks + "SystemConfiguration.framework/SystemConfiguration";

    // Kernel, processes, file systems and users.

    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int sysctlbyname(string name, byte* value, ref nuint size, void* newValue, nuint newSize);

    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int sysctlnametomib(string name, int* mib, ref nuint count);

    [LibraryImport(System)]
    public static partial int sysctl(int* mib, uint count, byte* value, ref nuint size, void* newValue, nuint newSize);

    [LibraryImport(System)]
    public static partial int proc_pidinfo(int pid, int flavor, ulong argument, byte* buffer, int size);

    [LibraryImport(System)]
    public static partial int proc_pidpath(int pid, byte* buffer, uint size);

    [LibraryImport(System)]
    public static partial int getsid(int pid);

    [LibraryImport(System)]
    public static partial int mach_timebase_info(uint* numeratorAndDenominator);

    [LibraryImport(System)]
    public static partial uint mach_task_self();

    [LibraryImport(System)]
    public static partial int getfsstat(byte* buffer, int size, int flags);

    /// <summary>On Intel, the plain name is an older version with a smaller structure.</summary>
    [LibraryImport(System, EntryPoint = "getfsstat$INODE64")]
    public static partial int getfsstat_x64(byte* buffer, int size, int flags);

    [LibraryImport(System)]
    public static partial void setpwent();

    [LibraryImport(System)]
    public static partial Password* getpwent();

    [LibraryImport(System)]
    public static partial void endpwent();

    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial uint if_nametoindex(string name);

    [LibraryImport(System, StringMarshalling = StringMarshalling.Utf8)]
    public static partial byte* realpath(string path, byte* resolved);

    // Values shared by the frameworks.

    [LibraryImport(CoreFoundation)]
    public static partial void CFRelease(nint value);

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFGetTypeID(nint value);

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFStringGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFNumberGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFBooleanGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFDataGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFDateGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFArrayGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nuint CFDictionaryGetTypeID();

    [LibraryImport(CoreFoundation)]
    public static partial nint CFStringGetLength(nint text);

    [LibraryImport(CoreFoundation)]
    public static partial void CFStringGetCharacters(nint text, TextRange range, char* buffer);

    [LibraryImport(CoreFoundation)]
    public static partial byte CFNumberIsFloatType(nint number);

    [LibraryImport(CoreFoundation)]
    public static partial byte CFNumberGetValue(nint number, nint type, void* value);

    [LibraryImport(CoreFoundation)]
    public static partial byte CFBooleanGetValue(nint boolean);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFDataCreate(nint allocator, byte* bytes, nint length);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFDataGetLength(nint data);

    [LibraryImport(CoreFoundation)]
    public static partial byte* CFDataGetBytePtr(nint data);

    [LibraryImport(CoreFoundation)]
    public static partial double CFDateGetAbsoluteTime(nint date);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFArrayGetCount(nint array);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFArrayGetValueAtIndex(nint array, nint index);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFDictionaryGetCount(nint dictionary);

    [LibraryImport(CoreFoundation)]
    public static partial void CFDictionaryGetKeysAndValues(nint dictionary, nint* keys, nint* values);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFPropertyListCreateWithData(
        nint allocator, nint data, nuint options, nint* format, nint* error);

    [LibraryImport(CoreFoundation)]
    public static partial nint CFURLCreateFromFileSystemRepresentation(
        nint allocator, byte* path, nint length, byte isDirectory);

    [LibraryImport(CoreFoundation)]
    public static partial byte CFURLCopyResourcePropertyForKey(nint url, nint key, nint* value, nint* error);

    // Devices.

    [LibraryImport(IOKit, StringMarshalling = StringMarshalling.Utf8)]
    public static partial nint IOServiceMatching(string className);

    /// <summary>Releases <paramref name="matching"/>.</summary>
    [LibraryImport(IOKit)]
    public static partial int IOServiceGetMatchingServices(uint mainPort, nint matching, out uint iterator);

    /// <summary>Releases <paramref name="matching"/>.</summary>
    [LibraryImport(IOKit)]
    public static partial uint IOServiceGetMatchingService(uint mainPort, nint matching);

    [LibraryImport(IOKit)]
    public static partial uint IOIteratorNext(uint iterator);

    [LibraryImport(IOKit)]
    public static partial int IOObjectRelease(uint value);

    [LibraryImport(IOKit)]
    public static partial int IOObjectGetClass(uint value, byte* name);

    [LibraryImport(IOKit)]
    public static partial int IORegistryEntryGetName(uint entry, byte* name);

    [LibraryImport(IOKit)]
    public static partial int IORegistryEntryGetRegistryEntryID(uint entry, out ulong id);

    [LibraryImport(IOKit, StringMarshalling = StringMarshalling.Utf8)]
    public static partial uint IORegistryEntryFromPath(uint mainPort, string path);

    [LibraryImport(IOKit, StringMarshalling = StringMarshalling.Utf8)]
    public static partial int IORegistryEntryGetParentEntry(uint entry, string plane, out uint parent);

    [LibraryImport(IOKit)]
    public static partial int IORegistryEntryCreateCFProperties(
        uint entry, out nint properties, nint allocator, uint options);

    [LibraryImport(IOKit)]
    public static partial int IOServiceOpen(uint service, uint task, uint type, out uint connection);

    [LibraryImport(IOKit)]
    public static partial int IOServiceClose(uint connection);

    [LibraryImport(IOKit)]
    public static partial int IOConnectCallStructMethod(
        uint connection, uint selector, byte* input, nuint inputSize, byte* output, ref nuint outputSize);

    // Displays.

    [LibraryImport(CoreGraphics)]
    public static partial int CGGetOnlineDisplayList(uint maximum, uint* displays, out uint count);

    [LibraryImport(CoreGraphics)]
    public static partial uint CGMainDisplayID();

    [LibraryImport(CoreGraphics)]
    public static partial uint CGDisplayVendorNumber(uint display);

    [LibraryImport(CoreGraphics)]
    public static partial uint CGDisplayModelNumber(uint display);

    [LibraryImport(CoreGraphics)]
    public static partial int CGDisplayIsBuiltin(uint display);

    [LibraryImport(CoreGraphics)]
    public static partial nint CGDisplayCopyDisplayMode(uint display);

    [LibraryImport(CoreGraphics)]
    public static partial nuint CGDisplayModeGetPixelWidth(nint mode);

    [LibraryImport(CoreGraphics)]
    public static partial nuint CGDisplayModeGetPixelHeight(nint mode);

    [LibraryImport(CoreGraphics)]
    public static partial double CGDisplayModeGetRefreshRate(nint mode);

    [LibraryImport(CoreGraphics)]
    public static partial void CGDisplayModeRelease(nint mode);

    // Sound.

    [LibraryImport(CoreAudio)]
    public static partial int AudioObjectGetPropertyDataSize(
        uint device, in AudioProperty property, uint qualifierSize, void* qualifier, out uint size);

    [LibraryImport(CoreAudio)]
    public static partial int AudioObjectGetPropertyData(
        uint device, in AudioProperty property, uint qualifierSize, void* qualifier, ref uint size, void* data);

    // Network settings.

    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceCopyAll();

    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceGetBSDName(nint networkInterface);

    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceGetInterfaceType(nint networkInterface);

    [LibraryImport(SystemConfiguration)]
    public static partial nint SCNetworkInterfaceGetLocalizedDisplayName(nint networkInterface);

    /// <summary>CFRange.</summary>
    public readonly record struct TextRange(nint Location, nint Length);

    /// <summary>AudioObjectPropertyAddress.</summary>
    public readonly record struct AudioProperty(uint Selector, uint Scope, uint Element);

    /// <summary>struct passwd.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct Password
    {
        public byte* Name;
        public byte* Hash;
        public uint UserId;
        public uint GroupId;
        public long PasswordChanged;
        public byte* AccessClass;
        public byte* FullName;
        public byte* Home;
        public byte* Shell;
        public long Expires;
    }
}
