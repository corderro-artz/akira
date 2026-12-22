using Vaporsoft.Akira;

namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="EnvironmentSnapshot"/>. Queries Win32_Environment.
/// </summary>
public sealed class EnvironmentSnapshotProvider : WmiCollectionSnapshotProvider<EnvironmentSnapshot>
{
    private readonly bool _includeValues;

    /// <summary>Initializes a new instance.</summary>
    /// <param name="executor">Runs the WMI query.</param>
    /// <param name="includeValues">Whether to include variable values, which can contain secrets.</param>
    public EnvironmentSnapshotProvider(IWmiQueryExecutor executor, bool includeValues = true) : base(executor)
    {
        _includeValues = includeValues;
    }

    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Environment";

    /// <inheritdoc />
    protected override EnvironmentSnapshot Map(IReadOnlyDictionary<string, object?> p) => new()
    {
        Caption = WmiValueConverter.AsString(p.GetValueOrDefault("Caption")),
        Description = WmiValueConverter.AsString(p.GetValueOrDefault("Description")),
        InstallDate = WmiValueConverter.AsDateTime(p.GetValueOrDefault("InstallDate")),
        Name = WmiValueConverter.AsString(p.GetValueOrDefault("Name")),
        Status = WmiValueConverter.AsString(p.GetValueOrDefault("Status")),
        SystemVariable = WmiValueConverter.AsBool(p.GetValueOrDefault("SystemVariable")),
        UserName = WmiValueConverter.AsString(p.GetValueOrDefault("UserName")),
        VariableValue = _includeValues ? WmiValueConverter.AsString(p.GetValueOrDefault("VariableValue")) : null,
    };
}
