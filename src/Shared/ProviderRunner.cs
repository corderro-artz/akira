using System.Diagnostics;

namespace Vaporsoft.Akira.Shared;

/// <summary>Turns what a provider reads, or the error it ends with, into a result.</summary>
internal static class ProviderRunner
{
    /// <summary>
    /// Reads a snapshot. Warnings of the reader mark the result as partial. Only cancellation
    /// escapes; other errors become results.
    /// </summary>
    public static Task<SnapshotResult<T>> RunAsync<T, TReader>(
        string source, TReader reader, Func<TReader, T> read, CancellationToken cancellationToken)
        where TReader : FileReader
    {
        if (cancellationToken.IsCancellationRequested)
            return Task.FromCanceled<SnapshotResult<T>>(cancellationToken);

        var sw = Stopwatch.StartNew();
        try
        {
            var data = read(reader);
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(SnapshotResult<T>.Ok(
                data, source, sw.Elapsed.TotalMilliseconds, reader.Warnings));
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Task.FromCanceled<SnapshotResult<T>>(cancellationToken);
        }
        catch (SourceMissingException ex)
        {
            return Task.FromResult(SnapshotResult<T>.Unsupported(source, ex.Message, sw.Elapsed.TotalMilliseconds));
        }
        catch (UnauthorizedAccessException)
        {
            // Values that are only part of a snapshot become warnings. This is for the whole source.
            return Task.FromResult(SnapshotResult<T>.Fail(
                source, $"{source}: permission denied. Reading it needs root.", sw.Elapsed.TotalMilliseconds));
        }
        catch (Exception ex)
        {
            return Task.FromResult(SnapshotResult<T>.Fail(source, ex.Message, sw.Elapsed.TotalMilliseconds));
        }
    }
}
