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
    private const int Size = 80;
    private const uint CallMethod = 2;
    private const byte ReadValue = 5;
    private const byte ReadKeyAtIndex = 8;
    private const byte ReadKeyInfo = 9;

    // Offsets in the structure.
    private const int Key = 0;
    private const int DataSize = 28;
    private const int DataType = 32;
    private const int Result = 40;
    private const int Command = 42;
    private const int Index = 44;
    private const int Data = 48;

    // The machine always has the same keys, and finding them takes one call for each.
    private static uint[]? _keys;

    /// <summary>Returns the numeric values whose key starts with a letter, or <c>null</c> without a controller.</summary>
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

    // Keys and types are four letters in one number, with the first letter in the highest byte.
    private static uint Number(string text) => BinaryPrimitives.ReadUInt32BigEndian(Encoding.ASCII.GetBytes(text));

    private static string Text(uint number)
    {
        Span<byte> letters = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(letters, number);
        return Encoding.ASCII.GetString(letters);
    }
}
