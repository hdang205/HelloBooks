using System.Diagnostics;

namespace BookstoreManagementSystem.Services;

public static class StartupPerformance
{
    private static readonly object SyncRoot = new();
    private static readonly string SessionId = Guid.NewGuid().ToString("N");
    private static readonly string LogPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "DandBookstore",
        "startup-performance.log");

    public static T Measure<T>(string phase, Func<T> action)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            return action();
        }
        finally
        {
            Record(phase, timer.Elapsed);
        }
    }

    public static void Measure(string phase, Action action)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            action();
        }
        finally
        {
            Record(phase, timer.Elapsed);
        }
    }

    public static async Task<T> MeasureAsync<T>(string phase, Func<Task<T>> action)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            return await action();
        }
        finally
        {
            Record(phase, timer.Elapsed);
        }
    }

    public static async Task MeasureAsync(string phase, Func<Task> action)
    {
        var timer = Stopwatch.StartNew();
        try
        {
            await action();
        }
        finally
        {
            Record(phase, timer.Elapsed);
        }
    }

    public static void Record(string phase, TimeSpan elapsed)
    {
        string line = $"{DateTimeOffset.Now:O}\tPID={Environment.ProcessId}\tSession={SessionId}\t{phase}\t{elapsed.TotalMilliseconds:F0} ms";
        Trace.WriteLine(line);

        try
        {
            lock (SyncRoot)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Could not write startup performance log ({ex.GetType().Name}).");
        }
    }

    public static void RecordFailure(string phase, Exception exception)
    {
        string line = $"{DateTimeOffset.Now:O}\tPID={Environment.ProcessId}\tSession={SessionId}\t{phase}\tFAILED ({exception.GetType().Name})";
        Trace.TraceError(line);

        try
        {
            lock (SyncRoot)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(LogPath)!);
                File.AppendAllText(LogPath, line + Environment.NewLine);
            }
        }
        catch (Exception ex)
        {
            Trace.TraceError($"Could not write startup performance log ({ex.GetType().Name}).");
        }
    }
}
