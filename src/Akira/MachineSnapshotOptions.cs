namespace Vaporsoft.Akira;

/// <summary>
/// Controls what a <see cref="MachineSnapshot"/> includes: values that often hold secrets, such as
/// passwords and access tokens, and values that need administrator or root rights. A value that
/// is left out is <c>null</c>.
/// </summary>
public sealed class MachineSnapshotOptions
{
    /// <summary>
    /// Whether to include the values of environment variables. Names are always included.
    /// Default: <c>true</c>.
    /// </summary>
    public bool IncludeEnvironmentValues { get; init; } = true;

    /// <summary>
    /// Whether to include the full command line of each process. Default: <c>false</c>.
    /// </summary>
    public bool IncludeProcessCommandLines { get; init; }

    /// <summary>
    /// Whether to ask the user for administrator or root rights to read protected values, such as
    /// serial numbers on Linux. A second, short-lived process reads them, and this one keeps the
    /// user's rights. If the user declines, or there is nobody to ask, the values are left out.
    /// Needs a call to <see cref="IMachineSnapshotCollector.TryRunHelperAsync"/>. Default: <c>false</c>.
    /// </summary>
    public bool RequestElevation { get; init; }
}
