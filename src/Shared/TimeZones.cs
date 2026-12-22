namespace Vaporsoft.Akira.Shared;

internal static class TimeZones
{
    /// <summary>Describes a time zone, with the rules for daylight saving time as Windows reports them.</summary>
    public static TimeZoneSnapshot Describe(TimeZoneInfo zone)
    {
        // Except on Windows, .NET lists each summer with its own dates, then the repeating rule for all later
        // years. Only that one can be described as "second Sunday of March".
        var rule = zone.GetAdjustmentRules()
            .LastOrDefault(r => r.DateEnd.Year == DateTime.MaxValue.Year && r.DaylightDelta != TimeSpan.Zero);
        var daylight = rule?.DaylightTransitionStart;
        var standard = rule?.DaylightTransitionEnd;
        return new TimeZoneSnapshot
        {
            Bias = (int)zone.BaseUtcOffset.TotalMinutes,
            Caption = zone.DisplayName,
            DaylightBias = rule is null ? 0 : -(int)rule.DaylightDelta.TotalMinutes,
            DaylightDay = Day(daylight),
            DaylightDayOfWeek = (byte?)daylight?.DayOfWeek,
            DaylightHour = (uint?)daylight?.TimeOfDay.Hour,
            DaylightMinute = (uint?)daylight?.TimeOfDay.Minute,
            DaylightMonth = (uint?)daylight?.Month,
            DaylightName = zone.DaylightName,
            DaylightSecond = (uint?)daylight?.TimeOfDay.Second,
            Description = zone.DisplayName,
            SettingID = zone.Id,
            StandardBias = 0,
            StandardDay = Day(standard),
            StandardDayOfWeek = (byte?)standard?.DayOfWeek,
            StandardHour = (uint?)standard?.TimeOfDay.Hour,
            StandardMinute = (uint?)standard?.TimeOfDay.Minute,
            StandardMonth = (uint?)standard?.Month,
            StandardName = zone.StandardName,
            StandardSecond = (uint?)standard?.TimeOfDay.Second,
        };
    }

    // The week of the month for a rule such as "second Sunday", or the day for a fixed date.
    private static uint? Day(TimeZoneInfo.TransitionTime? transition) =>
        transition is { } t ? (uint)(t.IsFixedDateRule ? t.Day : t.Week) : null;
}
