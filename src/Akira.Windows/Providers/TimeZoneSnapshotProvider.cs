namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="TimeZoneSnapshot"/>. Queries Win32_TimeZone.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
public sealed class TimeZoneSnapshotProvider(IWmiQueryExecutor? executor = null)
    : WmiSnapshotProvider<TimeZoneSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_TimeZone";

    /// <inheritdoc />
    protected override TimeZoneSnapshot Map(WmiRow row) => new()
    {
        Bias = row.GetInt32("Bias"),
        Caption = row.GetString("Caption"),
        DaylightBias = row.GetInt32("DaylightBias"),
        DaylightDay = row.GetUInt32("DaylightDay"),
        DaylightDayOfWeek = row.GetEnum<DayOfWeek>("DaylightDayOfWeek"),
        DaylightHour = row.GetUInt32("DaylightHour"),
        DaylightMillisecond = row.GetUInt32("DaylightMillisecond"),
        DaylightMinute = row.GetUInt32("DaylightMinute"),
        DaylightMonth = row.GetUInt32("DaylightMonth"),
        DaylightName = row.GetString("DaylightName"),
        DaylightSecond = row.GetUInt32("DaylightSecond"),
        DaylightYear = row.GetUInt32("DaylightYear"),
        Description = row.GetString("Description"),
        SettingId = row.GetString("SettingID"),
        StandardBias = row.GetUInt32("StandardBias"),
        StandardDay = row.GetUInt32("StandardDay"),
        StandardDayOfWeek = row.GetEnum<DayOfWeek>("StandardDayOfWeek"),
        StandardHour = row.GetUInt32("StandardHour"),
        StandardMillisecond = row.GetUInt32("StandardMillisecond"),
        StandardMinute = row.GetUInt32("StandardMinute"),
        StandardMonth = row.GetUInt32("StandardMonth"),
        StandardName = row.GetString("StandardName"),
        StandardSecond = row.GetUInt32("StandardSecond"),
        StandardYear = row.GetUInt32("StandardYear"),
    };
}
