using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Vaporsoft.Akira;

/// <summary>
/// Runs the providers of a platform package and combines their results into one
/// <see cref="MachineSnapshot"/>.
/// </summary>
public abstract class MachineSnapshotCollectorBase : IMachineSnapshotCollector
{
    // The limits of PeriodicTimer.
    private static readonly TimeSpan ShortestInterval = TimeSpan.FromMilliseconds(1);
    private static readonly TimeSpan LongestInterval = TimeSpan.FromMilliseconds(uint.MaxValue - 1);

    private readonly MachineSnapshotOptions _options;
    private bool _helperChecked;

    /// <summary>Initializes a new collector.</summary>
    /// <param name="options">What to include, or <c>null</c> for the defaults.</param>
    protected MachineSnapshotCollectorBase(MachineSnapshotOptions? options)
    {
        _options = options ?? new MachineSnapshotOptions();
    }

    private bool NeedsElevation => _options.RequestElevation && !Environment.IsPrivilegedProcess;

    /// <summary>Creates the providers for a complete snapshot.</summary>
    /// <param name="options">What to include.</param>
    /// <returns>The providers. A type the platform does not have is <c>null</c>.</returns>
    protected abstract MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options);

    /// <summary>
    /// Creates only the providers that return more when they run as administrator or root.
    /// </summary>
    /// <param name="options">What to include.</param>
    /// <returns>The providers for the elevated helper. The others are <c>null</c>.</returns>
    protected abstract MachineSnapshotProviders CreateProtectedProviders(MachineSnapshotOptions options);

    /// <inheritdoc />
    public Task<bool> TryRunHelperAsync(CancellationToken cancellationToken = default) =>
        TryRunHelperAsync(Environment.GetCommandLineArgs(), cancellationToken);

    /// <inheritdoc />
    public async Task<MachineSnapshot> CollectAsync(CancellationToken cancellationToken = default)
    {
        MachineSnapshot? elevated = null;
        if (NeedsElevation)
        {
            if (!_helperChecked)
            {
                throw new InvalidOperationException(
                    $"{nameof(MachineSnapshotOptions.RequestElevation)} needs a call to {nameof(TryRunHelperAsync)} at the start of the application.");
            }

            if (CreateProtectedProviders(_options).Select(_options.Types) is not null)
            {
                // On another thread, because starting the helper blocks until the user answers.
                elevated = await Task.Run(
                    () => RequestHelperAsync(cancellationToken), cancellationToken).ConfigureAwait(false);
            }
        }

        return await CollectAsync(elevated, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public IAsyncEnumerable<MachineSnapshot> PollAsync(
        TimeSpan interval, CancellationToken cancellationToken = default)
    {
        // Checked here, because the iterator does not run until the caller asks for a snapshot.
        ArgumentOutOfRangeException.ThrowIfLessThan(interval, ShortestInterval);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(interval, LongestInterval);
        if (NeedsElevation)
        {
            throw new InvalidOperationException(
                $"Polling cannot use {nameof(MachineSnapshotOptions.RequestElevation)}, because it would ask the user again for every snapshot. Turn it off, or run the application as administrator or root.");
        }

        return PollAsync(interval, TimeProvider.System, cancellationToken);
    }

    internal async IAsyncEnumerable<MachineSnapshot> PollAsync(
        TimeSpan interval, TimeProvider time, [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        using var timer = new PeriodicTimer(interval, time);
        do
        {
            yield return await CollectAsync(cancellationToken).ConfigureAwait(false);
        }
        while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false));
    }

    internal async Task<bool> TryRunHelperAsync(string[] commandLine, CancellationToken cancellationToken)
    {
        _helperChecked = true;
        if (!ElevatedHelper.TryParse(commandLine, out var pipeName, out var options))
            return false;

        var snapshot = await RunAsync(
            CreateProtectedProviders(options), options.Types, null, cancellationToken).ConfigureAwait(false);
        await ElevatedHelper.SendAsync(snapshot, pipeName, cancellationToken).ConfigureAwait(false);
        return true;
    }

    /// <summary>Asks the user for elevated rights. Tests replace it, so that they never ask.</summary>
    internal virtual Task<MachineSnapshot?> RequestHelperAsync(CancellationToken cancellationToken) =>
        ElevatedHelper.RequestAsync(_options, cancellationToken);

    /// <summary>Collects everything that the elevated helper has not collected already.</summary>
    internal Task<MachineSnapshot> CollectAsync(MachineSnapshot? elevated, CancellationToken cancellationToken) =>
        RunAsync(CreateProviders(_options), _options.Types, elevated, cancellationToken);

    // Runs on a thread pool thread, and so do the providers, because they block while they read.
    // A read can block forever, so cancelling does not wait for it.
    private static Task<MachineSnapshot> RunAsync(
        MachineSnapshotProviders available, SnapshotTypes types, MachineSnapshot? collected,
        CancellationToken cancellationToken)
    {
        var providers = available.Select(types) ?? new MachineSnapshotProviders();
        return Task.Run(async () =>
        {
            var collectedAtUtc = DateTimeOffset.UtcNow;
            var bios = Start(providers.BIOS, collected?.BIOS);
            var baseBoard = Start(providers.BaseBoard, collected?.BaseBoard);
            var batteries = Start(providers.Batteries, collected?.Batteries);
            var computerSystem = Start(providers.ComputerSystem, collected?.ComputerSystem);
            var computerSystemProduct = Start(providers.ComputerSystemProduct, collected?.ComputerSystemProduct);
            var desktopMonitors = Start(providers.DesktopMonitors, collected?.DesktopMonitors);
            var diskDrives = Start(providers.DiskDrives, collected?.DiskDrives);
            var diskPartitions = Start(providers.DiskPartitions, collected?.DiskPartitions);
            var environmentVariables = Start(providers.EnvironmentVariables, collected?.EnvironmentVariables);
            var fans = Start(providers.Fans, collected?.Fans);
            var logicalDisks = Start(providers.LogicalDisks, collected?.LogicalDisks);
            var networkAdapters = Start(providers.NetworkAdapters, collected?.NetworkAdapters);
            var networkAdapterConfigurations = Start(providers.NetworkAdapterConfigurations, collected?.NetworkAdapterConfigurations);
            var operatingSystem = Start(providers.OperatingSystem, collected?.OperatingSystem);
            var physicalMemory = Start(providers.PhysicalMemory, collected?.PhysicalMemory);
            var printers = Start(providers.Printers, collected?.Printers);
            var processors = Start(providers.Processors, collected?.Processors);
            var processes = Start(providers.Processes, collected?.Processes);
            var services = Start(providers.Services, collected?.Services);
            var soundDevices = Start(providers.SoundDevices, collected?.SoundDevices);
            var startupCommands = Start(providers.StartupCommands, collected?.StartupCommands);
            var thermalZones = Start(providers.ThermalZones, collected?.ThermalZones);
            var timeZone = Start(providers.TimeZone, collected?.TimeZone);
            var userAccounts = Start(providers.UserAccounts, collected?.UserAccounts);
            var videoControllers = Start(providers.VideoControllers, collected?.VideoControllers);
            var volumes = Start(providers.Volumes, collected?.Volumes);

            return new MachineSnapshot
            {
                MachineName = Environment.MachineName,
                DnsHostName = Dns.GetHostName(),
                Domain = (await computerSystem)?.Data?.Domain,
                OsDescription = RuntimeInformation.OSDescription,
                OsVersion = Environment.OSVersion.VersionString,
                RuntimeDescription = RuntimeInformation.FrameworkDescription,
                CollectedAtUtc = collectedAtUtc,
                AkiraVersion = typeof(MachineSnapshot).Assembly
                    .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion,
                BIOS = await bios,
                BaseBoard = await baseBoard,
                Batteries = await batteries,
                ComputerSystem = await computerSystem,
                ComputerSystemProduct = await computerSystemProduct,
                DesktopMonitors = await desktopMonitors,
                DiskDrives = await diskDrives,
                DiskPartitions = await diskPartitions,
                EnvironmentVariables = await environmentVariables,
                Fans = await fans,
                LogicalDisks = await logicalDisks,
                NetworkAdapters = await networkAdapters,
                NetworkAdapterConfigurations = await networkAdapterConfigurations,
                OperatingSystem = await operatingSystem,
                PhysicalMemory = await physicalMemory,
                Printers = await printers,
                Processors = await processors,
                Processes = await processes,
                Services = await services,
                SoundDevices = await soundDevices,
                StartupCommands = await startupCommands,
                ThermalZones = await thermalZones,
                TimeZone = await timeZone,
                UserAccounts = await userAccounts,
                VideoControllers = await videoControllers,
                Volumes = await volumes,
            };
        }, cancellationToken).WaitAsync(cancellationToken);

        Task<SnapshotResult<T>?> Start<T>(ISnapshotProvider<T>? provider, SnapshotResult<T>? existing) =>
            provider is null || existing is { Success: true }
                ? Task.FromResult(existing)
                : Task.Run<SnapshotResult<T>?>(
                    async () => await provider.GetSnapshotAsync(cancellationToken), cancellationToken);
    }
}
