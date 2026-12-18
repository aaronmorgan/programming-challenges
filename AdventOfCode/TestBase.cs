using Xunit.Abstractions;

namespace AdventOfCode;

public abstract class TestBase(ITestOutputHelper testOutputHelper)
{
    protected readonly ITestOutputHelper OutputHelper = testOutputHelper;
}
