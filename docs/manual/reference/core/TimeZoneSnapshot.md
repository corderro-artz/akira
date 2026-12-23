---
hide:
  - toc
---

# TimeZoneSnapshot

Namespace `Vaporsoft.Akira` · [Source](https://github.com/corderro-artz/akira/blob/main/src/Akira/Snapshots/TimeZoneSnapshot.cs)

```csharp
public sealed class TimeZoneSnapshot
```

Snapshot of the time zone configuration. Maps to Win32_TimeZone.

## Properties

| Name | Type | Description |
| --- | --- | --- |
| `Bias` | `int?` | Current bias for local time translation in minutes (UTC = local time + bias). |
| `Caption` | `string?` | Short description of the time zone. |
| `DaylightBias` | `int?` | Bias value in minutes used during daylight saving time (UTC = local time + Bias + DaylightBias). |
| `DaylightDay` | `uint?` | DaylightDayOfWeek occurrence in DaylightMonth when the transition to daylight saving time occurs. |
| `DaylightDayOfWeek` | `DayOfWeek?` | Day of the week when daylight saving time starts. |
| `DaylightHour` | `uint?` | Hour of the day when the transition to daylight time occurs. |
| `DaylightMillisecond` | `uint?` | Millisecond of the DaylightSecond when the transition to daylight time occurs. |
| `DaylightMinute` | `uint?` | Minute of the DaylightHour when the transition to daylight time occurs. |
| `DaylightMonth` | `uint?` | Month when the transition to daylight saving time occurs (1 = January). |
| `DaylightName` | `string?` | Name of the time zone during daylight saving time. |
| `DaylightSecond` | `uint?` | Second of the DaylightMinute when the transition to daylight time occurs. |
| `DaylightYear` | `uint?` | Year when daylight saving time is in effect (0 means every year). |
| `Description` | `string?` | Description of the time zone. |
| `SettingId` | `string?` | Identifier of the time zone setting. |
| `StandardBias` | `uint?` | Bias value in minutes used during standard time. |
| `StandardDay` | `uint?` | StandardDayOfWeek occurrence in StandardMonth when the transition to standard time occurs. |
| `StandardDayOfWeek` | `DayOfWeek?` | Day of the week when standard time starts. |
| `StandardHour` | `uint?` | Hour of the day when the transition to standard time occurs. |
| `StandardMillisecond` | `uint?` | Millisecond of the StandardSecond when the transition to standard time occurs. |
| `StandardMinute` | `uint?` | Minute of the StandardHour when the transition to standard time occurs. |
| `StandardMonth` | `uint?` | Month when the transition to standard time occurs (1 = January). |
| `StandardName` | `string?` | Name of the time zone during standard time. |
| `StandardSecond` | `uint?` | Second of the StandardMinute when the transition to standard time occurs. |
| `StandardYear` | `uint?` | Year when standard time is in effect (0 means every year). |
