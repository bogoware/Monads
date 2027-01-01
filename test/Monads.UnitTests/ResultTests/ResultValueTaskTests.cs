#if NET9_0_OR_GREATER
namespace Bogoware.Monads.UnitTests.ResultTests;

public class ResultValueTaskTests
{
    private readonly List<string> _log = [];

    private async ValueTask Save(string name)
    {
        await Task.Yield();
        _log.Add(name);
    }

    private static async ValueTask<int> Twice(int value)
    {
        await Task.Yield();
        return value * 2;
    }

    private static async ValueTask Fail()
    {
        await Task.Yield();
        throw new InvalidOperationException("lost");
    }

    private static async ValueTask<int> FailWithValue()
    {
        await Fail();
        return 1;
    }

    [Fact]
    public async Task Map_awaits_the_function()
    {
        var result = Result.Success(2);

        (await result.Map(x => Twice(x))).GetValueOrThrow().Should().Be(4);
        (await result.Map(() => Twice(5))).GetValueOrThrow().Should().Be(10);
        (await Task.FromResult(result).Map(x => Twice(x))).GetValueOrThrow().Should().Be(4);
        (await Task.FromResult(result).Map(() => Twice(5))).GetValueOrThrow().Should().Be(10);
    }

    [Fact]
    public async Task Map_awaits_the_action_on_a_success_only()
    {
        foreach (var result in new[] { Result.Success("ran"), Result.Failure<string>("failed") })
        {
            Result<Unit>[] outcomes =
            [
                await result.Map(x => Save(x)),
                await result.Map(() => Save("ran")),
                await Task.FromResult(result).Map(x => Save(x)),
                await Task.FromResult(result).Map(() => Save("ran"))
            ];
            outcomes.Should().AllSatisfy(o => o.IsSuccess.Should().Be(result.IsSuccess));
        }

        _log.Should().Equal("ran", "ran", "ran", "ran");
    }

    [Fact]
    public async Task Execute_of_a_result_awaits_the_action_and_returns_the_result()
    {
        var result = Result.Failure<int>("failed");

        ((await result.Execute(() => Save("1"))) == result).Should().BeTrue();
        ((await result.Execute(_ => Save("2"))) == result).Should().BeTrue();
        ((await Task.FromResult(result).Execute(() => Save("3"))) == result).Should().BeTrue();
        ((await Task.FromResult(result).Execute(_ => Save("4"))) == result).Should().BeTrue();

        _log.Should().Equal("1", "2", "3", "4");
    }

    [Fact]
    public async Task Execute_turns_an_exception_of_the_function_into_a_failure()
    {
        (await Result.Execute(() => Twice(2))).GetValueOrThrow().Should().Be(4);
        ((await Result.Execute(() => Save("saved"))) == Result.Unit).Should().BeTrue();
        (await Result.Execute(() => Fail())).Error.Should().BeOfType<RuntimeError>();
        (await Result.Execute(() => FailWithValue())).Error.Should().BeOfType<RuntimeError>();
        (await Result.Execute(ValueTask () => throw new InvalidOperationException())).IsFailure.Should().BeTrue();

        _log.Should().Equal("saved");
    }
}
#endif
