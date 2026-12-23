namespace Vaporsoft.Akira;

/// <summary>
/// What a printer is doing. The values from <see cref="Paused"/> on are only in
/// <see cref="PrinterSnapshot.ExtendedPrinterStatus"/>.
/// </summary>
public enum PrinterStatus
{
    /// <summary>Another state.</summary>
    Other = 1,

    /// <summary>The state is not known.</summary>
    Unknown = 2,

    /// <summary>Ready to print.</summary>
    Idle = 3,

    /// <summary>Printing.</summary>
    Printing = 4,

    /// <summary>Warming up.</summary>
    WarmingUp = 5,

    /// <summary>Stopped during a job.</summary>
    StoppedPrinting = 6,

    /// <summary>Not connected.</summary>
    Offline = 7,

    /// <summary>Paused.</summary>
    Paused = 8,

    /// <summary>There is an error.</summary>
    Error = 9,

    /// <summary>Busy.</summary>
    Busy = 10,

    /// <summary>Not available.</summary>
    NotAvailable = 11,

    /// <summary>Waiting.</summary>
    Waiting = 12,

    /// <summary>Processing a job.</summary>
    Processing = 13,

    /// <summary>Starting.</summary>
    Initializing = 14,

    /// <summary>Saving power.</summary>
    PowerSave = 15,

    /// <summary>Being removed.</summary>
    PendingDeletion = 16,

    /// <summary>Receiving or sending data.</summary>
    IOActive = 17,

    /// <summary>Waiting for paper to be fed by hand.</summary>
    ManualFeed = 18,
}
