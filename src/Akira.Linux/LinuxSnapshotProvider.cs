using System.Diagnostics;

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
    public Task<SnapshotResult<TSnapshot>> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<SnapshotResult<TSnapshot>>(cancellationToken);

        var sw = Stopwatch.StartNew();
        try
        {
            var reader = new LinuxReader(_system, cancellationToken);
            var data = Read(reader);
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult(SnapshotResult<TSnapshot>.Ok(
                data, SourceName, sw.Elapsed.TotalMilliseconds, reader.Warnings));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<SnapshotResult<TSnapshot>>(cancellationToken);
        }
        catch (LinuxSourceMissingException ex)
        {
            return Task.FromResult(SnapshotResult<TSnapshot>.Unsupported(
                SourceName, ex.Message, sw.Elapsed.TotalMilliseconds));
        }
        catch (UnauthorizedAccessException)
        {
            // Values that are only part of a snapshot become warnings. This is for the whole source.
            return Task.FromResult(SnapshotResult<TSnapshot>.Fail(
                SourceName, $"{SourceName}: permission denied. Reading it needs root.", sw.Elapsed.TotalMilliseconds));
        }
        catch (Exception ex)
        {
            return Task.FromResult(
                SnapshotResult<TSnapshot>.Fail(SourceName, ex.Message, sw.Elapsed.TotalMilliseconds));
        }
    }
}
