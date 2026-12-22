using System.Runtime.InteropServices;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Converts the values that macOS frameworks return.</summary>
internal static unsafe class CoreFoundation
{
    private const int NumberInt64 = 4;
    private const int NumberDouble = 13;

    /// <summary>Converts a value and releases it, as functions with Create or Copy in their name require.</summary>
    public static object? Take(nint value)
    {
        if (value == 0)
            return null;

        try
        {
            return Convert(value);
        }
        finally
        {
            CFRelease(value);
        }
    }

    /// <summary>
    /// Converts a value to the types listed at <see cref="RegistryEntry.Properties"/>. Returns
    /// <c>null</c> for other types.
    /// </summary>
    public static object? Convert(nint value)
    {
        if (value == 0)
            return null;

        var type = CFGetTypeID(value);
        if (type == CFStringGetTypeID())
        {
            return string.Create((int)CFStringGetLength(value), value, (buffer, text) =>
            {
                fixed (char* characters = buffer)
                    CFStringGetCharacters(text, new TextRange(0, buffer.Length), characters);
            });
        }

        if (type == CFNumberGetTypeID())
        {
            if (CFNumberIsFloatType(value) != 0)
            {
                double number;
                CFNumberGetValue(value, NumberDouble, &number);
                return number;
            }

            long integer;
            CFNumberGetValue(value, NumberInt64, &integer);
            return integer;
        }

        if (type == CFBooleanGetTypeID())
            return CFBooleanGetValue(value) != 0;
        if (type == CFDataGetTypeID())
            return new ReadOnlySpan<byte>(CFDataGetBytePtr(value), (int)CFDataGetLength(value)).ToArray();
        if (type == CFDateGetTypeID())
            return new DateTime(2001, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(CFDateGetAbsoluteTime(value));

        if (type == CFArrayGetTypeID())
        {
            var items = new object?[CFArrayGetCount(value)];
            for (var i = 0; i < items.Length; i++)
                items[i] = Convert(CFArrayGetValueAtIndex(value, i));
            return items;
        }

        return type == CFDictionaryGetTypeID() ? Dictionary(value) : null;
    }

    /// <summary>Reads a property list in XML or binary format. Returns <c>null</c> if it is not valid.</summary>
    public static IReadOnlyDictionary<string, object?>? ParsePropertyList(byte[] content)
    {
        fixed (byte* bytes = content)
        {
            var data = CFDataCreate(0, bytes, content.Length);
            try
            {
                return Take(CFPropertyListCreateWithData(0, data, 0, null, null)) as IReadOnlyDictionary<string, object?>;
            }
            finally
            {
                CFRelease(data);
            }
        }
    }

    /// <summary>Returns a text property of the volume mounted at a path.</summary>
    /// <param name="path">The mount point.</param>
    /// <param name="key">Name of the constant that stands for the property.</param>
    public static string? VolumeProperty(ReadOnlySpan<byte> path, string key)
    {
        fixed (byte* bytes = path)
        {
            var url = CFURLCreateFromFileSystemRepresentation(0, bytes, path.Length, 1);
            if (url == 0)
                return null;

            var constant = *(nint*)NativeLibrary.GetExport(NativeLibrary.Load(NativeMethods.CoreFoundation), key);
            nint value = 0;
            var found = CFURLCopyResourcePropertyForKey(url, constant, &value, null) != 0;
            CFRelease(url);
            return found ? Take(value) as string : null;
        }
    }

    private static Dictionary<string, object?> Dictionary(nint value)
    {
        var count = (int)CFDictionaryGetCount(value);
        var (keys, values) = (new nint[count], new nint[count]);
        fixed (nint* k = keys, v = values)
            CFDictionaryGetKeysAndValues(value, k, v);

        var result = new Dictionary<string, object?>(count, StringComparer.Ordinal);
        for (var i = 0; i < count; i++)
        {
            if (Convert(keys[i]) is string key)
                result[key] = Convert(values[i]);
        }

        return result;
    }
}
