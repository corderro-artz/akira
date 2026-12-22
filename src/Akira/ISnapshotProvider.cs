namespace Vaporsoft.Akira;

/// <summary>
/// Defines a provider that collects a typed system snapshot.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot type returned by the provider.</typeparam>
public interface ISnapshotProvider<TSnapshot>
{
    /// <summary>
    /// Collects a snapshot and returns it wrapped in a <see cref="SnapshotResult{T}"/>
    /// containing the data, timing, and success/failure metadata.
    /// </summary>
    /// <param name="cancellationToken">Cancels the collection.</param>
    /// <returns>The result. Errors other than cancellation are reported in it, not thrown.</returns>
    /// <exception cref="OperationCanceledException">The token was cancelled.</exception>
    Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(CancellationToken cancellationToken = default);
}
