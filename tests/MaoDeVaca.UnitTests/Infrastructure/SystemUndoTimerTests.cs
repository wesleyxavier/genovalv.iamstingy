using MaoDeVaca.Application.Abstractions;
using MaoDeVaca.Infrastructure.Timers;

namespace MaoDeVaca.UnitTests.Infrastructure;

public class SystemUndoTimerTests
{
    [Fact]
    public async Task Schedule_ShouldInvokeCallbackAfterDelay()
    {
        using var timer = new SystemUndoTimer();
        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        timer.Schedule(TimeSpan.FromMilliseconds(40), () => tcs.TrySetResult());

        var completed = await Task.WhenAny(tcs.Task, Task.Delay(TimeSpan.FromSeconds(2)));
        Assert.Same(tcs.Task, completed);
    }

    [Fact]
    public async Task Cancel_BeforeDelay_ShouldPreventCallback()
    {
        using var timer = new SystemUndoTimer();
        var called = false;

        timer.Schedule(TimeSpan.FromMilliseconds(80), () => called = true);
        timer.Cancel();

        await Task.Delay(TimeSpan.FromMilliseconds(160));
        Assert.False(called);
    }

    [Fact]
    public async Task Schedule_CalledAgainBeforeDelay_ShouldCancelPreviousCallback()
    {
        using var timer = new SystemUndoTimer();
        var firstCalled = false;
        var secondTcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

        timer.Schedule(TimeSpan.FromMilliseconds(60), () => firstCalled = true);
        timer.Schedule(TimeSpan.FromMilliseconds(80), () => secondTcs.TrySetResult());

        var completed = await Task.WhenAny(secondTcs.Task, Task.Delay(TimeSpan.FromSeconds(2)));
        Assert.Same(secondTcs.Task, completed);
        await Task.Delay(TimeSpan.FromMilliseconds(50));
        Assert.False(firstCalled);
    }

    [Fact]
    public async Task Dispose_ShouldCancelPendingCallbackAndBeIdempotent()
    {
        var timer = new SystemUndoTimer();
        var called = false;

        timer.Schedule(TimeSpan.FromMilliseconds(80), () => called = true);
        timer.Dispose();
        timer.Dispose();
        timer.Cancel();

        await Task.Delay(TimeSpan.FromMilliseconds(160));
        Assert.False(called);
    }
}
