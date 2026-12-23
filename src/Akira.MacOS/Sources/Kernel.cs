using static Vaporsoft.Akira.MacOS.NativeMethods;

namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads values of the kernel, as the <c>sysctl</c> command does.</summary>
internal static unsafe class Kernel
{
    /// <summary>Asks the kernel for a value, or only for its size.</summary>
    /// <param name="value">Receives the value, or null to get only the size.</param>
    /// <param name="size">The size of the value, in bytes.</param>
    /// <returns>0, or -1 if the kernel does not have the value.</returns>
    private delegate int Query(byte* value, ref nuint size);

    /// <summary>Reads a value.</summary>
    /// <param name="name">The name of the value, such as <c>kern.hostname</c>.</param>
    /// <returns>The bytes, or <c>null</c> if the kernel does not have the value.</returns>
    public static byte[]? Read(string name) =>
        Read((byte* value, ref nuint size) => sysctlbyname(name, value, ref size, null, 0));

    /// <summary>Reads a value that takes a process ID after its name.</summary>
    /// <param name="name">The name of the value.</param>
    /// <param name="processId">The process ID.</param>
    /// <returns>The bytes, or <c>null</c> if the kernel does not have the value.</returns>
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

    /// <summary>
    /// Reads a value. It can grow between asking for its size and reading it, such as the list of
    /// processes, so a value that does not fit is read again.
    /// </summary>
    /// <param name="query">Asks the kernel.</param>
    /// <returns>The bytes, or <c>null</c> if the kernel does not have the value.</returns>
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
