namespace Vaporsoft.Akira.Windows;

/// <summary>
/// Base class for providers of a WMI class that can have several objects, such as Win32_DiskDrive.
/// The array is empty if WMI has no object.
/// </summary>
/// <typeparam name="TSnapshot">The snapshot type of one object.</typeparam>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public abstract class WmiCollectionSnapshotProvider<TSnapshot>(IWmiQueryExecutor? executor = null)
    : WmiProvider<TSnapshot, TSnapshot[]>(executor)
{
    /// <inheritdoc />
    private protected override TSnapshot[] Combine(TSnapshot[] snapshots) => snapshots;
}
