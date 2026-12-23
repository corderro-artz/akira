using System.Runtime.InteropServices;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Converts the values that macOS frameworks return.</summary>
internal static unsafe class CoreFoundation
{
    /// <summary>Asks for a number as <see cref="long"/> (kCFNumberSInt64Type).</summary>
    private const int NumberInt64 = 4;

    /// <summary>Asks for a number as <see cref="double"/> (kCFNumberDoubleType).</summary>
    private const int NumberDouble = 13;

    /// <summary>The loaded library, to find its constants.</summary>
    private static readonly nint Library = NativeLibrary.Load(NativeMethods.CoreFoundation);

    /// <summary>Converts a value and releases it, as functions with Create or Copy in their name require.</summary>
    /// <param name="value">The value, or zero.</param>
    /// <returns>The converted value, or <c>null</c>.</returns>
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
    /// <param name="value">The value, or zero.</param>
    /// <returns>The converted value, or <c>null</c>.</returns>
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
    /// <param name="content">The content of the file.</param>
    /// <returns>The values.</returns>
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
    /// <returns>The text, or <c>null</c> if the volume does not have it.</returns>
    public static string? VolumeProperty(ReadOnlySpan<byte> path, string key)
    {
        fixed (byte* bytes = path)
        {
            var url = CFURLCreateFromFileSystemRepresentation(0, bytes, path.Length, 1);
            if (url == 0)
                return null;

            var constant = *(nint*)NativeLibrary.GetExport(Library, key);
            nint value = 0;
            var found = CFURLCopyResourcePropertyForKey(url, constant, &value, null) != 0;
            CFRelease(url);
            return found ? Take(value) as string : null;
        }
    }

    /// <summary>Converts a dictionary, without the keys that are not text.</summary>
    /// <param name="value">The dictionary.</param>
    /// <returns>The converted values, by key.</returns>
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
