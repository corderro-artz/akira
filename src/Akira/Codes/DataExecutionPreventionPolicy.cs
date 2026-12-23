namespace Vaporsoft.Akira;

/// <summary>Which programs Windows protects with Data Execution Prevention.</summary>
public enum DataExecutionPreventionPolicy
{
    /// <summary>None.</summary>
    AlwaysOff = 0,

    /// <summary>All.</summary>
    AlwaysOn = 1,

    /// <summary>Only Windows itself, and programs that ask for it.</summary>
    OptIn = 2,

    /// <summary>All, except those that an administrator excluded.</summary>
    OptOut = 3,
}
