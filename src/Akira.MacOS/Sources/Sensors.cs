using System.Buffers.Binary;
using System.Text;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Reads the system management controller (SMC), which measures temperatures and controls the
/// fans. Apple does not document it. Its driver takes and returns one structure of 80 bytes.
/// </summary>
internal static unsafe class Sensors
{
    /// <summary>Size of the structure.</summary>
    private const int Size = 80;

    /// <summary>The number of the driver function that takes the structure.</summary>
    private const uint CallMethod = 2;

    /// <summary>The command that reads the value of a key.</summary>
    private const byte ReadValue = 5;

    /// <summary>The command that returns the key at a position.</summary>
    private const byte ReadKeyAtIndex = 8;

    /// <summary>The command that returns the type and size of a key.</summary>
    private const byte ReadKeyInfo = 9;

    /// <summary>Offset of the key.</summary>
    private const int Key = 0;

    /// <summary>Offset of the size of the value.</summary>
    private const int DataSize = 28;

    /// <summary>Offset of the type of the value.</summary>
    private const int DataType = 32;

    /// <summary>Offset of the result, which is 0 if the command worked.</summary>
    private const int Result = 40;

    /// <summary>Offset of the command.</summary>
    private const int Command = 42;

    /// <summary>Offset of the position, for <see cref="ReadKeyAtIndex"/>.</summary>
    private const int Index = 44;

    /// <summary>Offset of the value.</summary>
    private const int Data = 48;

    /// <summary>
    /// The keys that were found before. A machine always has the same ones, and finding them takes one
    /// call for each.
    /// </summary>
    private static uint[]? _keys;

    /// <summary>Returns the numeric values whose key starts with a letter, or <c>null</c> without a controller.</summary>
    /// <param name="prefix">The letter, such as <c>T</c> for temperatures.</param>
    /// <returns>The values, by key.</returns>
    public static IReadOnlyDictionary<string, double>? Read(char prefix)
    {
        var service = IOServiceGetMatchingService(0, IOServiceMatching("AppleSMC"));
        if (service == 0)
            return null;

        var opened = IOServiceOpen(service, mach_task_self(), 0, out var connection);
        _ = IOObjectRelease(service);
        if (opened != 0)
            return null;

        try
        {
            _keys ??= ReadKeys(connection);
            if (_keys is not { } keys)
                return null;

            var values = new Dictionary<string, double>(StringComparer.Ordinal);
            foreach (var key in keys)
            {
                if (key >> 24 == prefix && ReadKey(connection, key) is { } value)
                    values[Text(key)] = value;
            }

            return values;
        }
        finally
        {
            _ = IOServiceClose(connection);
        }
    }

    /// <summary>Converts a value. Returns <c>null</c> if its type is not a number.</summary>
    /// <param name="type">The type, as four letters.</param>
    /// <param name="bytes">The value.</param>
    /// <returns>The number.</returns>
    public static double? Convert(string type, ReadOnlySpan<byte> bytes) => (type, bytes.Length) switch
    {
        ("flt ", 4) => BinaryPrimitives.ReadSingleLittleEndian(bytes),
        ("sp78", 2) => BinaryPrimitives.ReadInt16BigEndian(bytes) / 256.0,
        ("fpe2", 2) => BinaryPrimitives.ReadUInt16BigEndian(bytes) / 4.0,
        ("ui8 ", 1) => bytes[0],
        ("ui16", 2) => BinaryPrimitives.ReadUInt16BigEndian(bytes),
        ("ui32", 4) => BinaryPrimitives.ReadUInt32BigEndian(bytes),
        _ => null,
    };

    /// <summary>Lists all keys.</summary>
    /// <param name="connection">The connection to the driver.</param>
    /// <returns>The keys, or <c>null</c> if the controller does not say how many it has.</returns>
    private static uint[]? ReadKeys(uint connection)
    {
        if (ReadKey(connection, Number("#KEY")) is not { } count)
            return null;

        var keys = new List<uint>();
        Span<byte> message = stackalloc byte[Size];
        for (var i = 0u; i < count; i++)
        {
            message.Clear();
            message[Command] = ReadKeyAtIndex;
            BinaryPrimitives.WriteUInt32LittleEndian(message[Index..], i);
            if (Call(connection, message))
                keys.Add(BinaryPrimitives.ReadUInt32LittleEndian(message));
        }

        return [.. keys];
    }

    /// <summary>Reads the value of a key.</summary>
    /// <param name="connection">The connection to the driver.</param>
    /// <param name="key">The key.</param>
    /// <returns>The value, or <c>null</c> if it is not a number or cannot be read.</returns>
    private static double? ReadKey(uint connection, uint key)
    {
        Span<byte> message = stackalloc byte[Size];
        BinaryPrimitives.WriteUInt32LittleEndian(message[Key..], key);
        message[Command] = ReadKeyInfo;
        if (!Call(connection, message))
            return null;

        var size = BinaryPrimitives.ReadUInt32LittleEndian(message[DataSize..]);
        var type = Text(BinaryPrimitives.ReadUInt32LittleEndian(message[DataType..]));
        if (size > Size - Data)
            return null;

        message.Clear();
        BinaryPrimitives.WriteUInt32LittleEndian(message[Key..], key);
        BinaryPrimitives.WriteUInt32LittleEndian(message[DataSize..], size);
        message[Command] = ReadValue;
        return Call(connection, message) ? Convert(type, message.Slice(Data, (int)size)) : null;
    }

    /// <summary>Sends a message to the driver.</summary>
    /// <param name="connection">The connection to the driver.</param>
    /// <param name="message">The message, which the answer replaces.</param>
    /// <returns>Whether it worked.</returns>
    private static bool Call(uint connection, Span<byte> message)
    {
        var output = stackalloc byte[Size];
        nuint size = Size;
        fixed (byte* input = message)
        {
            if (IOConnectCallStructMethod(connection, CallMethod, input, Size, output, ref size) != 0)
                return false;
        }

        new ReadOnlySpan<byte>(output, Size).CopyTo(message);
        return message[Result] == 0;
    }

    /// <summary>
    /// Converts a key or a type to a number. It is four letters, with the first in the highest byte.
    /// </summary>
    /// <param name="text">The letters.</param>
    /// <returns>The number.</returns>
    private static uint Number(string text) => BinaryPrimitives.ReadUInt32BigEndian(Encoding.ASCII.GetBytes(text));

    /// <summary>Converts a number to a key or a type.</summary>
    /// <param name="number">The number.</param>
    /// <returns>The four letters.</returns>
    private static string Text(uint number)
    {
        Span<byte> letters = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(letters, number);
        return Encoding.ASCII.GetString(letters);
    }
}
