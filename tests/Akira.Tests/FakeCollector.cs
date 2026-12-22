using System.Collections.Concurrent;

namespace Vaporsoft.Akira.Tests;

/// <summary>
/// A collector with a provider for every snapshot type. It records what is read, and how often the
/// user would be asked for elevated rights. Processes and thermal zones are protected.
/// </summary>
internal sealed class FakeCollector(MachineSnapshotOptions? options = null, Action? onRead = null)
    : MachineSnapshotCollectorBase(options)
{
    private readonly ConcurrentQueue<string> _reads = [];
    private int _prompts;

    /// <summary>The names of the types that were read, in alphabetical order.</summary>
    public string[] Reads => [.. _reads.Order()];

    public int Prompts => _prompts;

    protected override MachineSnapshotProviders CreateProviders(MachineSnapshotOptions options) =>
        Create(_ => true);

    protected override MachineSnapshotProviders CreateProtectedProviders(MachineSnapshotOptions options) =>
        Create(name => name is nameof(MachineSnapshot.Processes) or nameof(MachineSnapshot.ThermalZones));

    internal override Task<MachineSnapshot?> RequestHelperAsync(CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref _prompts);
        return Task.FromResult<MachineSnapshot?>(null);
    }

    private MachineSnapshotProviders Create(Func<string, bool> include)
    {
        var providers = new MachineSnapshotProviders();
        foreach (var property in typeof(MachineSnapshotProviders).GetProperties().Where(p => include(p.Name)))
        {
            var provider = typeof(Provider<>).MakeGenericType(property.PropertyType.GenericTypeArguments);
            property.SetValue(providers, Activator.CreateInstance(provider, () => Read(property.Name)));
        }

        return providers;
    }

    private void Read(string name)
    {
        _reads.Enqueue(name);
        onRead?.Invoke();
    }

    /// <summary>Fails, because failed results are collected and polled like any other.</summary>
    private sealed class Provider<T>(Action read) : ISnapshotProvider<T>
    {
        public Task<SnapshotResult<T>> GetSnapshotAsync(CancellationToken cancellationToken = default)
        {
            read();
            return Task.FromResult(SnapshotResult<T>.Fail("test", "failed", 0));
        }
    }
}
