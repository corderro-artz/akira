namespace Vaporsoft.Akira;

/// <summary>What the accelerator of a video adapter can do.</summary>
public enum AcceleratorCapability
{
    /// <summary>The capabilities are not known.</summary>
    Unknown = 0,

    /// <summary>Another capability.</summary>
    Other = 1,

    /// <summary>Accelerates 2D graphics.</summary>
    GraphicsAccelerator = 2,

    /// <summary>Accelerates 3D graphics.</summary>
    ThreeDAccelerator = 3,
}
