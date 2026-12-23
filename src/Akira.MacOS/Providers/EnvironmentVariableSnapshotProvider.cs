namespace Vaporsoft.Akira.MacOS;

/// <summary>Reads <see cref="EnvironmentVariableSnapshot"/>: the variables of this process.</summary>
/// <param name="system">The system to read, or <c>null</c> for the running one.</param>
/// <param name="includeValues">Whether to include variable values, which can contain secrets.</param>
public sealed class EnvironmentVariableSnapshotProvider(IMacOSSystem? system = null, bool includeValues = false)
    : MacOSSnapshotProvider<EnvironmentVariableSnapshot[]>(system)
{
    /// <inheritdoc />
    protected override string SourceName => "environ";

    /// <inheritdoc />
    private protected override EnvironmentVariableSnapshot[] Read(MacOSReader reader)
    {
        var variables = reader.System.GetEnvironment();
        var user = variables.GetValueOrDefault("USER");
        return [.. variables.Select(variable => new EnvironmentVariableSnapshot
        {
            Caption = variable.Key,
            Name = variable.Key,
            UserName = user,
            VariableValue = includeValues ? variable.Value : null,
        })];
    }
}
