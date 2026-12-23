# TimeZones

Namespace `Vaporsoft.Akira.Shared` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Shared/TimeZones.cs)

```csharp
internal static class TimeZones
```

Finds and describes the time zone of the system.

## Methods

### Current(string?, string?) { #current-string-string }

```csharp
public static TimeZoneInfo Current(string? link, string? variable)
```

Returns the zone that /etc/localtime links to now. `TimeZoneInfo.Local` stays the same while the application runs, and updating it can break conversions in the application.

**Parameters**

- `link` - Target of /etc/localtime, or `null` if it is not a link.
- `variable` - The TZ environment variable, which takes precedence if it is set.

**Returns**

The time zone.

### Day(TransitionTime?) { #day-transitiontime }

```csharp
private static uint? Day(TimeZoneInfo.TransitionTime? transition)
```

Returns the week of the month for a rule such as "second Sunday", or the day for a fixed date.

**Parameters**

- `transition` - When the clocks change, or `null` if they do not.

**Returns**

The number, or `null` if the clocks do not change.

### Describe(TimeZoneInfo) { #describe-timezoneinfo }

```csharp
public static TimeZoneSnapshot Describe(TimeZoneInfo zone)
```

Describes a time zone, with the rules for daylight saving time as Windows reports them.

**Parameters**

- `zone` - The time zone.

**Returns**

The description.
