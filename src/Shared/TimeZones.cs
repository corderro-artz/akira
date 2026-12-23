namespace Vaporsoft.Akira.Shared;

/// <summary>Finds and describes the time zone of the system.</summary>
internal static class TimeZones
{
    /// <summary>
    /// Returns the zone that /etc/localtime links to now. <see cref="TimeZoneInfo.Local"/> stays the
    /// same while the application runs, and updating it can break conversions in the application.
    /// </summary>
    /// <param name="link">Target of /etc/localtime, or <c>null</c> if it is not a link.</param>
    /// <param name="variable">The TZ environment variable, which takes precedence if it is set.</param>
    /// <returns>The time zone.</returns>
    public static TimeZoneInfo Current(string? link, string? variable)
    {
        const string folder = "/zoneinfo/";
        return variable is null
            && link?.LastIndexOf(folder, StringComparison.Ordinal) is >= 0 and var start
            && TimeZoneInfo.TryFindSystemTimeZoneById(link[(start + folder.Length)..], out var zone)
                ? zone
                : TimeZoneInfo.Local;
    }

    /// <summary>Describes a time zone, with the rules for daylight saving time as Windows reports them.</summary>
    /// <param name="zone">The time zone.</param>
    /// <returns>The description.</returns>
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
            DaylightDayOfWeek = daylight?.DayOfWeek,
            DaylightHour = (uint?)daylight?.TimeOfDay.Hour,
            DaylightMinute = (uint?)daylight?.TimeOfDay.Minute,
            DaylightMonth = (uint?)daylight?.Month,
            DaylightName = zone.DaylightName,
            DaylightSecond = (uint?)daylight?.TimeOfDay.Second,
            Description = zone.DisplayName,
            SettingId = zone.Id,
            StandardBias = 0,
            StandardDay = Day(standard),
            StandardDayOfWeek = standard?.DayOfWeek,
            StandardHour = (uint?)standard?.TimeOfDay.Hour,
            StandardMinute = (uint?)standard?.TimeOfDay.Minute,
            StandardMonth = (uint?)standard?.Month,
            StandardName = zone.StandardName,
            StandardSecond = (uint?)standard?.TimeOfDay.Second,
        };
    }

    /// <summary>
    /// Returns the week of the month for a rule such as "second Sunday", or the day for a fixed date.
    /// </summary>
    /// <param name="transition">When the clocks change, or <c>null</c> if they do not.</param>
    /// <returns>The number, or <c>null</c> if the clocks do not change.</returns>
    private static uint? Day(TimeZoneInfo.TransitionTime? transition) =>
        transition is { } t ? (uint)(t.IsFixedDateRule ? t.Day : t.Week) : null;
}
