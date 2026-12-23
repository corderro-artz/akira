using System.Net;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Vaporsoft.Akira;

/// <summary>
/// Runs the providers of a platform package and combines their results into one
/// <see cref="MachineSnapshot"/>.
/// </summary>
/// <param name="options">What to include, or <c>null</c> for the defaults.</param>
public abstract class MachineSnapshotCollectorBase(MachineSnapshotOptions? options) : IMachineSnapshotCollector
{
    /// <summary>The version of the library, for <see cref="MachineSnapshot.AkiraVersion"/>.</summary>
    private static readonly string? Version = typeof(MachineSnapshot).Assembly
        .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

    /// <summary>The shortest interval that <see cref="PeriodicTimer"/> accepts.</summary>
    private static readonly TimeSpan ShortestInterval = TimeSpan.FromMilliseconds(1);

    /// <summary>The longest interval that <see cref="PeriodicTimer"/> accepts.</summary>
    private static readonly TimeSpan LongestInterval = TimeSpan.FromMilliseconds(uint.MaxValue - 1);

    /// <summary>What to collect.</summary>
    private readonly MachineSnapshotOptions _options = options ?? new MachineSnapshotOptions();

    /// <summary>
    /// Whether the application called <c>TryRunHelperAsync</c>. Without that call, a helper
    /// would start the application again.
    /// </summary>
    private bool _helperChecked;

    /// <summary>
    /// The types that contain more when they are read as administrator or root. The elevated helper
    /// reads only these.
    /// </summary>
    protected abstract SnapshotTypes ProtectedTypes { get; }

    /// <summary>The providers, created once, because a poll needs them for every snapshot.</summary>
    private MachineSnapshotProviders Providers => field ??= CreateProviders(_options);

    /// <summary>Whether the user has to be asked for elevated rights.</summary>
    private bool NeedsElevation => _options.RequestElevation && !Environment.IsPrivilegedProcess;

    /// <summary>Creates the providers for a complete snapshot.</summary>
    /// <param name="options">What to include.</param>
    /// <returns>The providers. A type the platform does not have is <c>null</c>.</returns>
    protected abstract MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options);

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

            if ((_options.Types & ProtectedTypes) != SnapshotTypes.None)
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

    /// <summary>Collects a snapshot now and at each interval. Tests replace the clock.</summary>
    /// <param name="interval">The time between two snapshots.</param>
    /// <param name="time">The clock.</param>
    /// <param name="cancellationToken">Stops the poll.</param>
    /// <returns>The snapshots.</returns>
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

    /// <summary>Runs the helper if the command line asks for it. Tests give their own command line.</summary>
    /// <param name="commandLine">The command line, starting with the application itself.</param>
    /// <param name="cancellationToken">Cancels the helper.</param>
    /// <returns>Whether this process was the helper.</returns>
    internal async Task<bool> TryRunHelperAsync(string[] commandLine, CancellationToken cancellationToken)
    {
        _helperChecked = true;
        if (!ElevatedHelper.TryParse(commandLine, out var pipeName, out var options))
            return false;

        var snapshot = await RunAsync(
            CreateProviders(options), options.Types & ProtectedTypes, null, cancellationToken).ConfigureAwait(false);
        await ElevatedHelper.SendAsync(snapshot, pipeName, cancellationToken).ConfigureAwait(false);
        return true;
    }

    /// <summary>Asks the user for elevated rights. Tests replace it, so that they never ask.</summary>
    /// <param name="cancellationToken">Stops waiting for the helper.</param>
    /// <returns>The snapshot of the helper, or <c>null</c> if the user declined.</returns>
    internal virtual Task<MachineSnapshot?> RequestHelperAsync(CancellationToken cancellationToken) =>
        ElevatedHelper.RequestAsync(_options, cancellationToken);

    /// <summary>Collects everything that the elevated helper has not collected already.</summary>
    /// <param name="elevated">What the helper collected, or <c>null</c> if it did not run.</param>
    /// <param name="cancellationToken">Cancels the snapshot.</param>
    /// <returns>The complete snapshot.</returns>
    internal Task<MachineSnapshot> CollectAsync(MachineSnapshot? elevated, CancellationToken cancellationToken) =>
        RunAsync(Providers, _options.Types, elevated, cancellationToken);

    /// <summary>
    /// Runs the providers at the same time and combines their results. Everything runs on the thread
    /// pool, because providers block while they read. A read can block forever, so cancelling does not
    /// wait for it.
    /// </summary>
    /// <param name="providers">The providers.</param>
    /// <param name="types">The types to collect.</param>
    /// <param name="collected">Results that are used instead of reading again, or <c>null</c>.</param>
    /// <param name="cancellationToken">Cancels the snapshot.</param>
    /// <returns>The snapshot.</returns>
    private static Task<MachineSnapshot> RunAsync(
        MachineSnapshotProviders providers, SnapshotTypes types, MachineSnapshot? collected,
        CancellationToken cancellationToken)
    {
        return Task.Run(async () =>
        {
            var collectedAtUtc = DateTimeOffset.UtcNow;
            var bios = Start(SnapshotTypes.Bios, providers.Bios, collected?.Bios);
            var baseBoard = Start(SnapshotTypes.BaseBoard, providers.BaseBoard, collected?.BaseBoard);
            var batteries = Start(SnapshotTypes.Batteries, providers.Batteries, collected?.Batteries);
            var computerSystem = Start(SnapshotTypes.ComputerSystem, providers.ComputerSystem, collected?.ComputerSystem);
            var computerSystemProduct = Start(SnapshotTypes.ComputerSystemProduct, providers.ComputerSystemProduct, collected?.ComputerSystemProduct);
            var desktopMonitors = Start(SnapshotTypes.DesktopMonitors, providers.DesktopMonitors, collected?.DesktopMonitors);
            var diskDrives = Start(SnapshotTypes.DiskDrives, providers.DiskDrives, collected?.DiskDrives);
            var diskPartitions = Start(SnapshotTypes.DiskPartitions, providers.DiskPartitions, collected?.DiskPartitions);
            var environmentVariables = Start(SnapshotTypes.EnvironmentVariables, providers.EnvironmentVariables, collected?.EnvironmentVariables);
            var fans = Start(SnapshotTypes.Fans, providers.Fans, collected?.Fans);
            var logicalDisks = Start(SnapshotTypes.LogicalDisks, providers.LogicalDisks, collected?.LogicalDisks);
            var networkAdapters = Start(SnapshotTypes.NetworkAdapters, providers.NetworkAdapters, collected?.NetworkAdapters);
            var networkAdapterConfigurations = Start(SnapshotTypes.NetworkAdapterConfigurations, providers.NetworkAdapterConfigurations, collected?.NetworkAdapterConfigurations);
            var operatingSystem = Start(SnapshotTypes.OperatingSystem, providers.OperatingSystem, collected?.OperatingSystem);
            var physicalMemory = Start(SnapshotTypes.PhysicalMemory, providers.PhysicalMemory, collected?.PhysicalMemory);
            var printers = Start(SnapshotTypes.Printers, providers.Printers, collected?.Printers);
            var processors = Start(SnapshotTypes.Processors, providers.Processors, collected?.Processors);
            var processes = Start(SnapshotTypes.Processes, providers.Processes, collected?.Processes);
            var services = Start(SnapshotTypes.Services, providers.Services, collected?.Services);
            var soundDevices = Start(SnapshotTypes.SoundDevices, providers.SoundDevices, collected?.SoundDevices);
            var startupCommands = Start(SnapshotTypes.StartupCommands, providers.StartupCommands, collected?.StartupCommands);
            var thermalZones = Start(SnapshotTypes.ThermalZones, providers.ThermalZones, collected?.ThermalZones);
            var timeZone = Start(SnapshotTypes.TimeZone, providers.TimeZone, collected?.TimeZone);
            var userAccounts = Start(SnapshotTypes.UserAccounts, providers.UserAccounts, collected?.UserAccounts);
            var videoControllers = Start(SnapshotTypes.VideoControllers, providers.VideoControllers, collected?.VideoControllers);
            var volumes = Start(SnapshotTypes.Volumes, providers.Volumes, collected?.Volumes);

            return new MachineSnapshot
            {
                MachineName = Environment.MachineName,
                DnsHostName = Dns.GetHostName(),
                Domain = (await computerSystem)?.Data?.Domain,
                OSDescription = RuntimeInformation.OSDescription,
                OSVersion = Environment.OSVersion.VersionString,
                RuntimeDescription = RuntimeInformation.FrameworkDescription,
                CollectedAtUtc = collectedAtUtc,
                AkiraVersion = Version,
                Bios = await bios,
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

        ConfiguredTaskAwaitable<SnapshotResult<T>?> Start<T>(
            SnapshotTypes type, ISnapshotProvider<T>? provider, SnapshotResult<T>? existing)
        {
            var result = provider is null || !types.HasFlag(type) || existing is { Success: true }
                ? Task.FromResult(existing)
                : Task.Run<SnapshotResult<T>?>(
                    async () => await provider.GetSnapshotAsync(cancellationToken).ConfigureAwait(false), cancellationToken);
            return result.ConfigureAwait(false);
        }
    }
}
