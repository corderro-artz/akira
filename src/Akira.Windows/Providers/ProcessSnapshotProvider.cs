namespace Vaporsoft.Akira.Windows;

/// <summary>
/// WMI provider for <see cref="ProcessSnapshot"/>. Queries Win32_Process.
/// </summary>
/// <param name="executor">Runs the WMI query, or <c>null</c> for WMI itself.</param>
/// <param name="includeCommandLine">Whether to include command lines, which can contain secrets.</param>
public sealed class ProcessSnapshotProvider(IWmiQueryExecutor? executor = null, bool includeCommandLine = false)
    : WmiCollectionSnapshotProvider<ProcessSnapshot>(executor)
{
    /// <inheritdoc />
    protected override string WmiClassName => "Win32_Process";

    /// <inheritdoc />
    protected override ProcessSnapshot Map(WmiRow row) => new()
    {
        Caption = row.GetString("Caption"),
        CommandLine = includeCommandLine ? row.GetString("CommandLine") : null,
        CreationClassName = row.GetString("CreationClassName"),
        CreationDate = row.GetDateTime("CreationDate"),
        CSName = row.GetString("CSName"),
        Description = row.GetString("Description"),
        ExecutablePath = row.GetString("ExecutablePath"),
        ExecutionState = row.GetUInt32("ExecutionState"),
        Handle = row.GetString("Handle"),
        HandleCount = row.GetUInt32("HandleCount"),
        InstallDate = row.GetDateTime("InstallDate"),
        KernelModeTime = row.GetUInt64("KernelModeTime"),
        MaximumWorkingSetSize = row.GetKilobytes("MaximumWorkingSetSize"),
        MinimumWorkingSetSize = row.GetKilobytes("MinimumWorkingSetSize"),
        Name = row.GetString("Name"),
        OSCreationClassName = row.GetString("OSCreationClassName"),
        OSName = row.GetString("OSName"),
        OtherOperationCount = row.GetUInt64("OtherOperationCount"),
        OtherTransferCount = row.GetUInt64("OtherTransferCount"),
        PageFaults = row.GetUInt32("PageFaults"),
        PageFileUsage = row.GetKilobytes("PageFileUsage"),
        ParentProcessId = row.GetUInt32("ParentProcessId"),
        PeakPageFileUsage = row.GetKilobytes("PeakPageFileUsage"),
        PeakVirtualSize = row.GetUInt64("PeakVirtualSize"),
        PeakWorkingSetSize = row.GetKilobytes("PeakWorkingSetSize"),
        Priority = row.GetUInt32("Priority"),
        PrivatePageCount = row.GetUInt64("PrivatePageCount"),
        ProcessId = row.GetUInt32("ProcessId"),
        QuotaNonPagedPoolUsage = row.GetUInt32("QuotaNonPagedPoolUsage"),
        QuotaPagedPoolUsage = row.GetUInt32("QuotaPagedPoolUsage"),
        QuotaPeakNonPagedPoolUsage = row.GetUInt32("QuotaPeakNonPagedPoolUsage"),
        QuotaPeakPagedPoolUsage = row.GetUInt32("QuotaPeakPagedPoolUsage"),
        ReadOperationCount = row.GetUInt64("ReadOperationCount"),
        ReadTransferCount = row.GetUInt64("ReadTransferCount"),
        SessionId = row.GetUInt32("SessionId"),
        Status = row.GetString("Status"),
        TerminationDate = row.GetDateTime("TerminationDate"),
        ThreadCount = row.GetUInt32("ThreadCount"),
        UserModeTime = row.GetUInt64("UserModeTime"),
        VirtualSize = row.GetUInt64("VirtualSize"),
        WindowsVersion = row.GetString("WindowsVersion"),
        WorkingSetSize = row.GetUInt64("WorkingSetSize"),
        WriteOperationCount = row.GetUInt64("WriteOperationCount"),
        WriteTransferCount = row.GetUInt64("WriteTransferCount"),
    };
}
