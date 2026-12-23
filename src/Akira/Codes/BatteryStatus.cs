namespace Vaporsoft.Akira;

/// <summary>What a battery is doing.</summary>
public enum BatteryStatus
{
    /// <summary>The battery powers the computer.</summary>
    Discharging = 1,

    /// <summary>The computer has external power, and the battery is not always charging.</summary>
    ExternalPower = 2,

    /// <summary>The battery is full.</summary>
    FullyCharged = 3,

    /// <summary>The charge is low.</summary>
    Low = 4,

    /// <summary>The charge is critically low.</summary>
    Critical = 5,

    /// <summary>The battery is charging.</summary>
    Charging = 6,

    /// <summary>The battery is charging, and the charge is high.</summary>
    ChargingAndHigh = 7,

    /// <summary>The battery is charging, and the charge is low.</summary>
    ChargingAndLow = 8,

    /// <summary>The battery is charging, and the charge is critically low.</summary>
    ChargingAndCritical = 9,

    /// <summary>The state is not defined.</summary>
    Undefined = 10,

    /// <summary>The battery is partially charged.</summary>
    PartiallyCharged = 11,
}
