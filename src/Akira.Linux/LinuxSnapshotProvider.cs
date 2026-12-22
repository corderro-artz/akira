namespace Vaporsoft.Akira.Linux;

/// <summary>
/// Base class for the Linux providers. Turns errors into results: a source the system does not
/// have is unsupported, and values the current user may not read make the result partial.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot type returned by the provider.</typeparam>
public abstract class LinuxSnapshotProvider<TSnapshot> : ISnapshotProvider<TSnapshot>
{
    private readonly ILinuxSystem _system;

    private protected LinuxSnapshotProvider(ILinuxSystem system)
    {
        _system = system;
    }

    /// <summary>The main path the provider reads, reported in <see cref="SnapshotResult{T}.Source"/>.</summary>
    protected abstract string SourceName { get; }

    private protected abstract TSnapshot Read(LinuxReader reader);

    /// <inheritdoc />
    public Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(CancellationToken cancellationToken = default) =>
        ProviderRunner.RunAsync(SourceName, new LinuxReader(_system, cancellationToken), Read, cancellationToken);
}
