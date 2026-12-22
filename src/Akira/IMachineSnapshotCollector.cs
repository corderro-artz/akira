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
    /// <param name="cancellationToken">Cancels the collection.</param>
    /// <returns>The snapshot.</returns>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    /// <exception cref="InvalidOperationException">
    /// <see cref="MachineSnapshotOptions.RequestElevation"/> is set, but
    /// <see cref="TryRunHelperAsync"/> was not called first.
    /// </exception>
    Task<MachineSnapshot> CollectAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Lets the application act as its own elevated helper. Applications that set
    /// <see cref="MachineSnapshotOptions.RequestElevation"/> must call this before anything else,
    /// and exit if it returns <c>true</c>.
    /// </summary>
    /// <param name="cancellationToken">Cancels the collection.</param>
    /// <returns>
    /// <c>true</c> if this process was started as the helper and has done its work, or
    /// <c>false</c> if it is the application itself.
    /// </returns>
    Task<bool> TryRunHelperAsync(CancellationToken cancellationToken = default);
}
