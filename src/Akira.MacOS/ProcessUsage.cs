namespace Vaporsoft.Akira.MacOS;

/// <summary>The resources a process uses.</summary>
/// <param name="Threads">Number of threads.</param>
/// <param name="Priority">Priority of the process.</param>
/// <param name="PageFaults">Number of page faults.</param>
/// <param name="VirtualSize">Address space in bytes.</param>
/// <param name="ResidentSize">Physical memory in bytes.</param>
/// <param name="UserTime">Processor time in the program.</param>
/// <param name="KernelTime">Processor time in the kernel.</param>
/// <param name="OpenFiles">Number of open files, or <c>null</c> if it cannot be read.</param>
public sealed record ProcessUsage(
    uint Threads, uint Priority, uint PageFaults, ulong VirtualSize, ulong ResidentSize,
    TimeSpan UserTime, TimeSpan KernelTime, uint? OpenFiles);
