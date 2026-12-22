namespace Vaporsoft.Akira.MacOS;

/// <summary>
/// Base class for the macOS providers. Turns errors into results: a source the system does not
/// have is unsupported, and values the current user may not read make the result partial.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot type returned by the provider.</typeparam>
public abstract class MacOSSnapshotProvider<TSnapshot> : ISnapshotProvider<TSnapshot>
{
    private readonly IMacOSSystem _system;

    private protected MacOSSnapshotProvider(IMacOSSystem system)
    {
        _system = system;
    }

    /// <summary>The main source the provider reads, reported in <see cref="SnapshotResult{T}.Source"/>.</summary>
    protected abstract string SourceName { get; }

    private protected abstract TSnapshot Read(MacOSReader reader);

    /// <inheritdoc />
    public Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(CancellationToken cancellationToken = default) =>
        ProviderRunner.RunAsync(SourceName, new MacOSReader(_system, cancellationToken), Read, cancellationToken);
}
