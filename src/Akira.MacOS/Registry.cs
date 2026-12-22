using System.Runtime.InteropServices;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads the IOKit registry, which holds the devices and their drivers.</summary>
internal static unsafe class Registry
{
    private const int NameSize = 128;

    public static IReadOnlyList<RegistryEntry> Find(string className)
    {
        if (IOServiceGetMatchingServices(0, IOServiceMatching(className), out var iterator) != 0)
            return [];

        var entries = new List<RegistryEntry>();
        // Entries share most of their parents.
        var known = new Dictionary<ulong, RegistryEntry>();
        while (IOIteratorNext(iterator) is not 0 and var handle)
            entries.Add(TakeWithParents(handle, known));

        _ = IOObjectRelease(iterator);
        return entries;
    }

    public static RegistryEntry? Get(string path)
    {
        var handle = IORegistryEntryFromPath(0, path);
        if (handle == 0)
            return null;

        var entry = Read(handle);
        _ = IOObjectRelease(handle);
        return entry;
    }

    private static RegistryEntry TakeWithParents(uint handle, Dictionary<ulong, RegistryEntry> known)
    {
        _ = IORegistryEntryGetRegistryEntryID(handle, out var id);
        if (!known.TryGetValue(id, out var entry))
        {
            entry = Read(handle);
            // Above the machine itself there is only a root with statistics.
            if (entry.ClassName != "IOPlatformExpertDevice" &&
                IORegistryEntryGetParentEntry(handle, "IOService", out var parent) == 0)
                entry = entry with { Parent = TakeWithParents(parent, known) };
            known[id] = entry;
        }

        _ = IOObjectRelease(handle);
        return entry;
    }

    private static RegistryEntry Read(uint handle)
    {
        var name = stackalloc byte[NameSize];
        var className = stackalloc byte[NameSize];
        _ = IORegistryEntryGetName(handle, name);
        _ = IOObjectGetClass(handle, className);
        _ = IORegistryEntryCreateCFProperties(handle, out var properties, 0, 0);
        return new RegistryEntry(
            Marshal.PtrToStringUTF8((nint)name) ?? "",
            Marshal.PtrToStringUTF8((nint)className) ?? "",
            CoreFoundation.Take(properties) as IReadOnlyDictionary<string, object?> ?? new Dictionary<string, object?>());
    }
}
