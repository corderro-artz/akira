using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads values of the kernel, as the <c>sysctl</c> command does.</summary>
internal static unsafe class Kernel
{
    private delegate int Query(byte* value, ref nuint size);

    public static byte[]? Read(string name) =>
        Read((byte* value, ref nuint size) => sysctlbyname(name, value, ref size, null, 0));

    /// <summary>Reads a value that takes a process ID after its name.</summary>
    public static byte[]? Read(string name, int processId) =>
        Read((byte* value, ref nuint size) =>
        {
            var mib = stackalloc int[8];
            nuint count = 7;
            if (sysctlnametomib(name, mib, ref count) != 0)
                return -1;
            mib[count] = processId;
            return sysctl(mib, (uint)count + 1, value, ref size, null, 0);
        });

    private static byte[]? Read(Query query)
    {
        // The value can grow between asking for its size and reading it, such as the list of processes.
        for (var attempt = 0; attempt < 5; attempt++)
        {
            nuint size = 0;
            if (query(null, ref size) != 0)
                return null;

            size += size / 4;
            var value = new byte[size];
            fixed (byte* buffer = value)
            {
                if (query(buffer, ref size) == 0)
                    return value[..(int)size];
            }
        }

        return null;
    }
}
