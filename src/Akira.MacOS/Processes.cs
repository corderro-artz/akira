using System.Buffers.Binary;
using System.Text;
using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Lists processes. The structures are in the headers sys/sysctl.h and sys/proc_info.h.</summary>
internal static unsafe class Processes
{
    /// <summary>Name of the kernel value that holds one entry for each process.</summary>
    public const string Table = "kern.proc.all";

    /// <summary>Size of an entry in the table, a kinfo_proc.</summary>
    public const int EntrySize = 648;

    private const byte Zombie = 5;
    private const int OpenFiles = 1;
    private const int TaskInfo = 4;
    private const int TaskInfoSize = 96;
    private const int OpenFileSize = 8;
    private const int PathSize = 4096;

    public static IReadOnlyList<ProcessInfo> Read(bool includeArguments)
    {
        var ratio = stackalloc uint[2];
        mach_timebase_info(ratio);
        var nanosecondsPerTick = (double)ratio[0] / ratio[1];

        return [.. ParseTable(Kernel.Read(Table) ?? []).Select(process => process with
        {
            SessionId = getsid(process.Id) is > 0 and var session ? session : null,
            Path = ReadPath(process.Id),
            Arguments = includeArguments && Kernel.Read("kern.procargs2", process.Id) is { } data ? ParseArguments(data) : null,
            Usage = ReadUsage(process.Id, nanosecondsPerTick),
        })];
    }

    /// <summary>Reads the kernel table, without processes that have ended.</summary>
    public static List<ProcessInfo> ParseTable(ReadOnlySpan<byte> table)
    {
        var processes = new List<ProcessInfo>(table.Length / EntrySize);
        for (; table.Length >= EntrySize; table = table[EntrySize..])
        {
            if (table[36] == Zombie)
                continue;

            var started = DateTimeOffset.FromUnixTimeSeconds(BinaryPrimitives.ReadInt64LittleEndian(table))
                .AddMicroseconds(BinaryPrimitives.ReadInt32LittleEndian(table[8..]));
            processes.Add(new ProcessInfo(
                BinaryPrimitives.ReadInt32LittleEndian(table[40..]),
                BinaryPrimitives.ReadInt32LittleEndian(table[560..]),
                Text(table.Slice(243, 17)))
            {
                Started = started,
                UserId = BinaryPrimitives.ReadUInt32LittleEndian(table[420..]),
            });
        }

        return processes;
    }

    /// <summary>
    /// Reads the number of arguments, the path of the program, zeros for alignment, and then the
    /// arguments. The environment follows, which can contain secrets and is left out.
    /// </summary>
    public static string[]? ParseArguments(ReadOnlySpan<byte> data)
    {
        if (data.Length < 4)
            return null;

        var arguments = new string[Math.Clamp(BinaryPrimitives.ReadInt32LittleEndian(data), 0, data.Length)];
        data = data[4..];
        data = data[Math.Max(data.IndexOf((byte)0), 0)..].TrimStart((byte)0);
        for (var i = 0; i < arguments.Length; i++)
        {
            arguments[i] = Text(data);
            var end = data.IndexOf((byte)0);
            data = end < 0 ? [] : data[(end + 1)..];
        }

        return arguments;
    }

    private static string? ReadPath(int id)
    {
        var path = stackalloc byte[PathSize];
        var length = proc_pidpath(id, path, PathSize);
        return length > 0 ? Encoding.UTF8.GetString(path, length) : null;
    }

    private static ProcessUsage? ReadUsage(int id, double nanosecondsPerTick)
    {
        var buffer = stackalloc byte[TaskInfoSize];
        if (proc_pidinfo(id, TaskInfo, 0, buffer, TaskInfoSize) != TaskInfoSize)
            return null;

        var info = new ReadOnlySpan<byte>(buffer, TaskInfoSize);
        return new ProcessUsage(
            Threads: BinaryPrimitives.ReadUInt32LittleEndian(info[84..]),
            Priority: BinaryPrimitives.ReadUInt32LittleEndian(info[92..]),
            PageFaults: BinaryPrimitives.ReadUInt32LittleEndian(info[52..]),
            VirtualSize: BinaryPrimitives.ReadUInt64LittleEndian(info),
            ResidentSize: BinaryPrimitives.ReadUInt64LittleEndian(info[8..]),
            UserTime: Time(info[16..]),
            KernelTime: Time(info[24..]),
            OpenFiles: CountOpenFiles(id));

        TimeSpan Time(ReadOnlySpan<byte> ticks) => TimeSpan.FromTicks((long)(
            BinaryPrimitives.ReadUInt64LittleEndian(ticks) * nanosecondsPerTick / TimeSpan.NanosecondsPerTick));
    }

    private static uint? CountOpenFiles(int id)
    {
        // Without a buffer, this returns a size with room for more files.
        var size = proc_pidinfo(id, OpenFiles, 0, null, 0);
        if (size <= 0)
            return null;

        fixed (byte* buffer = new byte[size])
            return (uint)(Math.Max(proc_pidinfo(id, OpenFiles, 0, buffer, size), 0) / OpenFileSize);
    }

    private static string Text(ReadOnlySpan<byte> bytes) =>
        Encoding.UTF8.GetString(bytes.IndexOf((byte)0) is >= 0 and var end ? bytes[..end] : bytes);
}
