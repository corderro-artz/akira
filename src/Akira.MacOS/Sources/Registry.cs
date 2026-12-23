using System.Runtime.InteropServices;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads the IOKit registry, which holds the devices and their drivers.</summary>
internal static unsafe class Registry
{
    /// <summary>The longest name of an entry or class (io_name_t).</summary>
    private const int NameSize = 128;

    /// <summary>Lists the entries of a class, with the entries above them.</summary>
    /// <param name="className">The name of the class, such as <c>IOMedia</c>.</param>
    /// <returns>The entries.</returns>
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

    /// <summary>Returns one entry.</summary>
    /// <param name="path">The path in the registry, starting with the name of the plane.</param>
    /// <returns>The entry, or <c>null</c> if there is none.</returns>
    public static RegistryEntry? Get(string path)
    {
        var handle = IORegistryEntryFromPath(0, path);
        if (handle == 0)
            return null;

        var entry = Read(handle);
        _ = IOObjectRelease(handle);
        return entry;
    }

    /// <summary>Reads an entry and those above it, and releases the handle.</summary>
    /// <param name="handle">The handle of the entry.</param>
    /// <param name="known">The entries that were read before, by ID.</param>
    /// <returns>The entry.</returns>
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

    /// <summary>Reads an entry without those above it.</summary>
    /// <param name="handle">The handle of the entry.</param>
    /// <returns>The entry.</returns>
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
