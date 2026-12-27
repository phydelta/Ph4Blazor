namespace Phydelta.Ph4Blazor.Tests.Diffs;

/// <summary>
/// Classes with tests that measure elapsed time. They do not run in parallel with the rest of the suite: on a CI runner
/// with few cores, the other tests take the CPU and the stopwatch measures the wait instead of the code.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class TimedTests
{
    public const string Name = "Timed tests";
}
