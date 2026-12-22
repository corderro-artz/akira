namespace Vaporsoft.Akira.Tests;

public class PollingTests
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(2);
    private static readonly MachineSnapshotOptions Processes = new() { Types = SnapshotTypes.Processes };

    private readonly FakeTimeProvider _time = new();

    [Fact]
    public async Task First_snapshot_comes_at_once_and_the_next_after_the_interval()
    {
        var collector = new FakeCollector(Processes);
        await using var poll = Poll(collector);

        Assert.True(await Next(poll));

        var next = Next(poll);
        _time.Advance(Interval - TimeSpan.FromTicks(1));
        Assert.False(next.IsCompleted);
        _time.Advance(TimeSpan.FromTicks(1));
        Assert.True(await next);
        Assert.Equal(["Processes", "Processes"], collector.Reads);
    }

    [Fact]
    public async Task Failed_results_do_not_end_the_poll()
    {
        await using var poll = Poll(new FakeCollector(Processes));

        for (var i = 0; i < 3; i++)
        {
            Assert.True(await Next(poll));
            Assert.False(poll.Current.Processes!.Success);
            Assert.Null(poll.Current.BIOS);
            _time.Advance(Interval);
        }
    }

    [Fact]
    public async Task Ticks_missed_during_a_slow_read_become_one()
    {
        var slow = true;
        var collector = new FakeCollector(Processes, () => _time.Advance(slow ? Interval * 3.5 : TimeSpan.Zero));
        await using var poll = Poll(collector);
        Assert.True(await Next(poll));
        slow = false;

        Assert.True(await Next(poll));

        var next = Next(poll);
        Assert.False(next.IsCompleted);
        Assert.Equal(2, collector.Reads.Length);
        _time.Advance(Interval / 2);
        Assert.True(await next);
    }

    [Fact]
    public async Task Polls_run_side_by_side()
    {
        var storage = new FakeCollector(new MachineSnapshotOptions { Types = SnapshotTypes.DiskDrives });
        var processes = new FakeCollector(Processes);
        await using var slow = Poll(storage, Interval * 2);
        await using var fast = Poll(processes);
        Assert.True(await Next(slow));
        Assert.True(await Next(fast));

        var nextSlow = Next(slow);
        var nextFast = Next(fast);
        _time.Advance(Interval);

        Assert.True(await nextFast);
        Assert.False(nextSlow.IsCompleted);
        _time.Advance(Interval);
        Assert.True(await nextSlow);
        Assert.Equal(["DiskDrives", "DiskDrives"], storage.Reads);
        Assert.Equal(["Processes", "Processes"], processes.Reads);
    }

    [Fact]
    public async Task Reading_does_not_block_the_caller()
    {
        using var finish = new ManualResetEventSlim();
        await using var poll = Poll(new FakeCollector(Processes, () => finish.Wait(TimeSpan.FromSeconds(10))));

        var first = Next(poll);

        Assert.False(first.IsCompleted);
        finish.Set();
        Assert.True(await first);
    }

    [Fact]
    public async Task Cancelling_ends_the_poll_with_an_exception()
    {
        using var stop = new CancellationTokenSource();
        await using var poll = Poll(new FakeCollector(Processes), cancellationToken: stop.Token);
        Assert.True(await Next(poll));
        var next = Next(poll);

        await stop.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => next);
        Assert.Equal(0, _time.ActiveTimers);
    }

    [Fact]
    public async Task Cancelled_token_reads_nothing()
    {
        var collector = new FakeCollector(Processes);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () =>
        {
            await foreach (var _ in collector.PollAsync(Interval, new CancellationToken(canceled: true)))
            {
            }
        });

        Assert.Empty(collector.Reads);
    }

    [Fact]
    public async Task Leaving_the_loop_ends_the_poll()
    {
        var collector = new FakeCollector(Processes);

        await foreach (var _ in collector.PollAsync(Interval, _time, CancellationToken.None))
        {
            Assert.Equal(1, _time.ActiveTimers);
            break;
        }

        Assert.Equal(0, _time.ActiveTimers);
        Assert.Single(collector.Reads);
    }

    public static TheoryData<TimeSpan> InvalidIntervals() =>
        [TimeSpan.Zero, Timeout.InfiniteTimeSpan, TimeSpan.FromSeconds(-1), TimeSpan.FromTicks(1), TimeSpan.MaxValue];

    [Theory]
    [MemberData(nameof(InvalidIntervals))]
    public void Invalid_interval_is_reported_by_the_call(TimeSpan interval)
    {
        var error = Assert.Throws<ArgumentOutOfRangeException>(
            () => { new FakeCollector().PollAsync(interval); });

        Assert.Equal("interval", error.ParamName);
    }

    [Fact]
    public async Task Longest_interval_is_accepted()
    {
        await using var poll = Poll(new FakeCollector(Processes), TimeSpan.FromMilliseconds(uint.MaxValue - 1));

        Assert.True(await Next(poll));
    }

    /// <summary>Every snapshot would ask the user again.</summary>
    [Fact]
    public async Task Polling_refuses_to_ask_for_elevated_rights()
    {
        if (Environment.IsPrivilegedProcess)
            return; // Nothing to ask for.

        var collector = new FakeCollector(new MachineSnapshotOptions { RequestElevation = true });
        await collector.TryRunHelperAsync(["tool.dll"], CancellationToken.None);

        var error = Assert.Throws<InvalidOperationException>(() => { collector.PollAsync(Interval); });

        Assert.Contains(nameof(MachineSnapshotOptions.RequestElevation), error.Message);
        Assert.Equal(0, collector.Prompts);
    }

    [Fact]
    public void Collector_without_polling_says_so() =>
        Assert.Throws<NotSupportedException>(() => { ((IMachineSnapshotCollector)new OtherCollector()).PollAsync(Interval); });

    private IAsyncEnumerator<MachineSnapshot> Poll(
        FakeCollector collector, TimeSpan? interval = null, CancellationToken cancellationToken = default) =>
        collector.PollAsync(interval ?? Interval, _time, cancellationToken).GetAsyncEnumerator(CancellationToken.None);

    /// <summary>The limit only stops a broken poll from blocking the test run.</summary>
    private static Task<bool> Next(IAsyncEnumerator<MachineSnapshot> poll) =>
        poll.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(30));

    /// <summary>Implements only what the interface requires.</summary>
    private sealed class OtherCollector : IMachineSnapshotCollector
    {
        public Task<MachineSnapshot> CollectAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(new MachineSnapshot());

        public Task<bool> TryRunHelperAsync(CancellationToken cancellationToken = default) => Task.FromResult(false);
    }
}
