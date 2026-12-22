using System.Buffers.Binary;
using System.Text;

namespace Vaporsoft.Akira.Linux;

/// <summary>Reads <see cref="PhysicalMemorySnapshot"/> from the SMBIOS table. Needs root.</summary>
/// <param name="system">The system to read.</param>
public sealed class PhysicalMemorySnapshotProvider(ILinuxSystem system)
    : LinuxSnapshotProvider<PhysicalMemorySnapshot[]>(system)
{
    private const string Table = "/sys/firmware/dmi/tables/DMI";
    private const byte MemoryDevice = 17;
    private const byte EndOfTable = 127;

    /// <inheritdoc />
    protected override string SourceName => Table;

    private protected override PhysicalMemorySnapshot[] Read(LinuxReader reader)
    {
        var table = reader.System.ReadBytes(Table) ?? throw new LinuxSourceMissingException(Table);
        var modules = new List<PhysicalMemorySnapshot>();
        var offset = 0;
        while (offset + 4 <= table.Length)
        {
            var type = table[offset];
            var length = table[offset + 1];
            if (length < 4 || offset + length > table.Length || type == EndOfTable)
                break;

            // Each structure is followed by its strings, ending with an empty one.
            var end = offset + length;
            while (end + 1 < table.Length && (table[end] != 0 || table[end + 1] != 0))
                end++;

            if (type == MemoryDevice)
            {
                var strings = Encoding.ASCII.GetString(table, offset + length, end - offset - length).Split('\0');
                if (Map(table.AsSpan(offset, length), strings, modules.Count) is { } module)
                    modules.Add(module);
            }

            offset = end + 2;
        }

        return [.. modules];
    }

    // Offsets are from "Memory Device (Type 17)" in the SMBIOS specification.
    private static PhysicalMemorySnapshot? Map(ReadOnlySpan<byte> data, string[] strings, int index)
    {
        var size = Word(data, 0x0C);
        if (size is null or 0)
            return null; // Empty slot.

        ulong? capacity = size switch
        {
            0xFFFF => null,
            0x7FFF => (ulong?)DoubleWord(data, 0x1C) << 20,
            >= 0x8000 => (ulong)(size.Value & 0x7FFF) << 10,
            _ => (ulong)size.Value << 20,
        };
        var part = Text(data, strings, 0x1A);
        return new PhysicalMemorySnapshot
        {
            Attributes = Byte(data, 0x1B),
            BankLabel = Text(data, strings, 0x11),
            Capacity = capacity,
            Caption = "Physical Memory",
            ConfiguredClockSpeed = Known(Word(data, 0x20)),
            ConfiguredVoltage = Known(Word(data, 0x26)),
            DataWidth = Known(Word(data, 0x0A)),
            DeviceLocator = Text(data, strings, 0x10),
            // Windows reports the CIM value, which is one less than SMBIOS for the common module types.
            FormFactor = Byte(data, 0x0E) switch { 9 => 8, 13 => 12, _ => null },
            Manufacturer = Text(data, strings, 0x17),
            MaxVoltage = Known(Word(data, 0x24)),
            MinVoltage = Known(Word(data, 0x22)),
            Name = "Physical Memory",
            PartNumber = part,
            SerialNumber = Text(data, strings, 0x18),
            SMBIOSMemoryType = Byte(data, 0x12),
            Speed = Known(Word(data, 0x15)),
            Tag = $"Physical Memory {index}",
            TotalWidth = Known(Word(data, 0x08)),
            TypeDetail = Word(data, 0x13),
        };
    }

    // Older SMBIOS versions have shorter structures.
    private static byte? Byte(ReadOnlySpan<byte> data, int offset) => offset < data.Length ? data[offset] : null;

    private static ushort? Word(ReadOnlySpan<byte> data, int offset) =>
        offset + 2 <= data.Length ? BinaryPrimitives.ReadUInt16LittleEndian(data[offset..]) : null;

    private static uint? DoubleWord(ReadOnlySpan<byte> data, int offset) =>
        offset + 4 <= data.Length ? BinaryPrimitives.ReadUInt32LittleEndian(data[offset..]) : null;

    private static ushort? Known(ushort? value) => value is 0 or 0xFFFF ? null : value;

    private static string? Text(ReadOnlySpan<byte> data, string[] strings, int offset) =>
        Byte(data, offset) is { } number && number > 0 && number <= strings.Length &&
        strings[number - 1].Trim() is { Length: > 0 } text
            ? text
            : null;
}
