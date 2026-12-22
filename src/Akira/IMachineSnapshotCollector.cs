namespace Vaporsoft.Akira;

/// <summary>
/// Collects the snapshots available on the current platform into one
/// <see cref="MachineSnapshot"/>. Each platform package provides an implementation.
/// </summary>
public interface IMachineSnapshotCollector
{
    /// <summary>
    /// Collects one snapshot of the selected <see cref="MachineSnapshotOptions.Types"/>. A type
    /// that fails or is unsupported is reported in its own <see cref="SnapshotResult{T}"/> and
    /// does not stop the others.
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
    /// Collects a snapshot at once, and then one every <paramref name="interval"/>, until the token
    /// is cancelled or the caller leaves the loop. Failed and unsupported types are reported as in
    /// <see cref="CollectAsync"/> and do not end the poll.
    /// </summary>
    /// <remarks>
    /// Snapshots never overlap. If collecting one, or the work of the caller between two, takes
    /// longer than the interval, the missed ticks become one, and the next snapshot starts at once.
    /// Every enumeration is a poll of its own, and polls can run side by side.
    /// </remarks>
    /// <param name="interval">
    /// The time from the start of one snapshot to the start of the next: 1 millisecond to 49 days.
    /// </param>
    /// <param name="cancellationToken">Ends the poll.</param>
    /// <returns>The snapshots. The caller's thread is not blocked while they are collected.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The interval is too short or too long.</exception>
    /// <exception cref="InvalidOperationException">
    /// <see cref="MachineSnapshotOptions.RequestElevation"/> is set and the application does not run
    /// as administrator or root, so every snapshot would ask the user again.
    /// </exception>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    /// <exception cref="NotSupportedException">The collector does not implement polling.</exception>
    IAsyncEnumerable<MachineSnapshot> PollAsync(TimeSpan interval, CancellationToken cancellationToken = default) =>
        throw new NotSupportedException($"{GetType()} does not implement {nameof(PollAsync)}.");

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
