namespace Vaporsoft.Akira;

/// <summary>
/// The error that a printer reports, in more detail. Up to 8, the numbers are those of
/// <see cref="PrinterErrorState"/>.
/// </summary>
public enum ExtendedPrinterErrorState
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

    /// <summary>The printer needs service.</summary>
    ServiceRequested = 9,

    /// <summary>The output bin is full.</summary>
    OutputBinFull = 10,

    /// <summary>There is a problem with the paper.</summary>
    PaperProblem = 11,

    /// <summary>A page cannot be printed.</summary>
    CannotPrintPage = 12,

    /// <summary>Somebody has to look at the printer.</summary>
    UserInterventionRequired = 13,

    /// <summary>The printer has too little memory.</summary>
    OutOfMemory = 14,

    /// <summary>The state of the print server is not known.</summary>
    ServerUnknown = 15,
}
