namespace Vaporsoft.Akira;

/// <summary>The error that a printer reports.</summary>
public enum PrinterErrorState
{
    /// <summary>The state is not known.</summary>
    Unknown = 0,

    /// <summary>Another error.</summary>
    Other = 1,

    /// <summary>There is no error.</summary>
    NoError = 2,

    /// <summary>There is little paper left.</summary>
    LowPaper = 3,

    /// <summary>There is no paper left.</summary>
    NoPaper = 4,

    /// <summary>There is little toner left.</summary>
    LowToner = 5,

    /// <summary>There is no toner left.</summary>
    NoToner = 6,

    /// <summary>A door is open.</summary>
    DoorOpen = 7,

    /// <summary>Paper is jammed.</summary>
    Jammed = 8,

    /// <summary>Not connected.</summary>
    Offline = 9,

    /// <summary>The printer needs service.</summary>
    ServiceRequested = 10,

    /// <summary>The output bin is full.</summary>
    OutputBinFull = 11,
}
