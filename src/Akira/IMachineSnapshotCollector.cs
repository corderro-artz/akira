namespace Vaporsoft.Akira;

/// <summary>
/// Collects every snapshot available on the current platform into one
/// <see cref="MachineSnapshot"/>. Each platform package provides an implementation.
/// </summary>
public interface IMachineSnapshotCollector
{
    /// <summary>
    /// Collects a complete snapshot. A snapshot type that fails or is unsupported is
    /// reported in its own <see cref="SnapshotResult{T}"/> and does not stop the others.
    /// </summary>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    Task<MachineSnapshot> CollectAsync(CancellationToken cancellationToken = default);
}
