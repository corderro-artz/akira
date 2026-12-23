namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Base class for providers of a WMI class with one object, such as Win32_OperatingSystem. The
/// result fails if WMI has no object.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot type returned by the provider.</typeparam>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public abstract class WmiSnapshotProvider<TSnapshot>(IWmiQueryExecutor? executor = null)
    : WmiProvider<TSnapshot, TSnapshot>(executor)
{
    /// <inheritdoc />
    private protected override TSnapshot Combine(TSnapshot[] snapshots) =>
        snapshots is [var snapshot, ..]
            ? snapshot
            : throw new InvalidOperationException($"No instances returned from {WmiClassName}.");
}
