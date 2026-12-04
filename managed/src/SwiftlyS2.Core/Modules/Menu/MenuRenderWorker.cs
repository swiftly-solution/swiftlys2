using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using SwiftlyS2.Shared.Menu;

namespace SwiftlyS2.Core.Menu;

internal sealed class MenuRenderWorker( ILogger<MenuRenderWorker> logger ) : IDisposable
{
    private readonly BlockingCollection<Job> jobs = new();
    private readonly Lock startLock = new();

    private Thread? thread;
    private volatile bool disposed;

    public void Start()
    {
        EnsureStarted();
    }

    private void EnsureStarted()
    {
        if (Volatile.Read(ref thread) is not null || disposed)
        {
            return;
        }

        lock (startLock)
        {
            if (thread is not null || disposed)
            {
                return;
            }

            var worker = new Thread(Run) { IsBackground = true, Name = "SwiftlyS2 Menu Render" };
            Volatile.Write(ref thread, worker);
            worker.Start();
        }
    }

    public void Enqueue( MenuSession session, IMenuRenderer renderer, MenuRenderContext context )
    {
        if (disposed)
        {
            return;
        }

        EnsureStarted();
        jobs.Add(new Job(session, renderer, context));
    }

    private void Run()
    {
        foreach (var job in jobs.GetConsumingEnumerable())
        {
            if (!job.Session.IsOpen)
            {
                continue;
            }

            try
            {
                job.Renderer.Render(job.Context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to render menu '{MenuId}' for player {PlayerId}.", job.Session.Instance.Id, job.Session.Player.PlayerID);
            }
        }
    }

    public void Dispose()
    {
        Thread? worker;
        lock (startLock)
        {
            if (disposed)
            {
                return;
            }

            disposed = true;
            worker = thread;
        }

        jobs.CompleteAdding();
        _ = worker?.Join(TimeSpan.FromSeconds(2));
        jobs.Dispose();
    }

    private readonly record struct Job( MenuSession Session, IMenuRenderer Renderer, MenuRenderContext Context );
}
