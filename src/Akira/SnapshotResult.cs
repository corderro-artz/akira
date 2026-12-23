using System.Diagnostics.CodeAnalysis;

namespace Vaporsoft.Akira;

/// <summary>
/// Wraps the result of a snapshot collection attempt with metadata, timing, and error information.
/// </summary>
/// <typeparam name="T">The snapshot data type.</typeparam>
public sealed class SnapshotResult<T>
{
    /// <summary>The collected snapshot data, or <c>null</c> if collection failed.</summary>
    public T? Data { get; init; }

    /// <summary>Whether the platform and machine support the snapshot type.</summary>
    public bool IsSupported { get; init; } = true;

    /// <summary>
    /// Whether the collection completed successfully. If so, <see cref="Data"/> is set, and
    /// otherwise <see cref="Error"/>.
    /// </summary>
    [MemberNotNullWhen(true, nameof(Data))]
    [MemberNotNullWhen(false, nameof(Error))]
    public bool Success { get; init; }

    /// <summary>Error message if collection failed.</summary>
    public string? Error { get; init; }

    /// <summary>Non-fatal warnings encountered during collection.</summary>
    public string[]? Warnings { get; init; }

    /// <summary>Name identifying the provider, such as <c>WMI:Win32_BIOS</c> or <c>/proc/cpuinfo</c>.</summary>
    public string? Source { get; init; }

    /// <summary>UTC timestamp when the snapshot was collected.</summary>
    public DateTimeOffset CollectedAtUtc { get; init; }

    /// <summary>Time taken to collect the snapshot, in milliseconds.</summary>
    public double DurationMs { get; init; }

    /// <summary>Whether some values could not be read. <see cref="Warnings"/> says which.</summary>
    public bool IsPartial { get; init; }

    /// <summary>Creates a successful result, which is partial if there are warnings.</summary>
    /// <param name="data">The collected data.</param>
    /// <param name="source">Name identifying the provider.</param>
    /// <param name="durationMs">Time taken, in milliseconds.</param>
    /// <param name="warnings">Why some values could not be read, if any.</param>
    /// <returns>The result.</returns>
    public static SnapshotResult<T> Ok(
        T data, string source, double durationMs, IReadOnlyCollection<string>? warnings = null) => new()
        {
            Data = data,
            Success = true,
            Source = source,
            CollectedAtUtc = DateTimeOffset.UtcNow,
            DurationMs = durationMs,
            IsPartial = warnings is { Count: > 0 },
            Warnings = warnings is { Count: > 0 } ? [.. warnings] : null,
        };

    /// <summary>Creates a failed result.</summary>
    /// <param name="source">Name identifying the provider.</param>
    /// <param name="error">Why the collection failed.</param>
    /// <param name="durationMs">Time taken, in milliseconds.</param>
    /// <returns>The result.</returns>
    public static SnapshotResult<T> Fail(string source, string error, double durationMs) => new()
    {
        Source = source,
        Error = error,
        CollectedAtUtc = DateTimeOffset.UtcNow,
        DurationMs = durationMs,
    };

    /// <summary>Creates a result for a snapshot type that the platform or machine does not support.</summary>
    /// <param name="source">Name identifying the provider.</param>
    /// <param name="error">What is missing.</param>
    /// <param name="durationMs">Time taken, in milliseconds.</param>
    /// <returns>The result.</returns>
    public static SnapshotResult<T> Unsupported(
        string source, string error = "Not supported on the current platform.", double durationMs = 0) => new()
        {
            IsSupported = false,
            Source = source,
            Error = error,
            CollectedAtUtc = DateTimeOffset.UtcNow,
            DurationMs = durationMs,
        };
}
