using System;
using System.Linq;
using System.Threading;
using TabBlazor.Services;

namespace TabBlazor.Tests;

public class ToastServiceTests
{
    [Fact]
    public void ToastService_is_thread_safe()
    {
        var service = new ToastService();
        const int maxWorkers = 10;
        var remainingWorkers = maxWorkers;
        using var workCompletedEvent = new ManualResetEvent(false);

        for (var index = 0; index < maxWorkers; index++)
        {
            var workerNumber = index;
            ThreadPool.QueueUserWorkItem(async _ =>
            {
                await service.AddToastAsync(
                    $"title-{workerNumber}",
                    "subtitle",
                    new RenderComponent<TestModalContent>());

                if (Interlocked.Decrement(ref remainingWorkers) == 0)
                {
                    workCompletedEvent.Set();
                }
            });
        }

        Assert.True(workCompletedEvent.WaitOne(TimeSpan.FromSeconds(10)));
        var toastMessages = service.Toasts.ToList();

        for (var index = 0; index < maxWorkers; index++)
        {
            Assert.Contains(toastMessages, toast => toast.Title == $"title-{index}");
        }

        Assert.Equal(maxWorkers, toastMessages.Count);
    }
}
