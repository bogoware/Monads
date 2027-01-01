namespace Bogoware.Monads.UnitTests.ResultTests;

public class ResultMapActionTests
{
    [Fact]
    public async Task Actions_run_only_on_success()
    {
        List<string> log = [];
        foreach (var result in new[] { Result.Success(1), Result.Failure<int>("failed") })
        {
            var name = result.IsSuccess ? "ran" : "must not run";
            List<Result<Unit>> outcomes =
            [
                result.Map(() => { log.Add(name); }),
                await result.Map(async () => { await Task.Yield(); log.Add(name); }),
                await Task.FromResult(result).Map(() => { log.Add(name); }),
                await Task.FromResult(result).Map(async () => { await Task.Yield(); log.Add(name); })
            ];
            outcomes.Should().AllSatisfy(o => o.IsSuccess.Should().Be(result.IsSuccess));
        }

        log.Should().Equal("ran", "ran", "ran", "ran");
    }

    [Fact]
    public async Task Exception_of_an_asynchronous_action_is_not_lost()
        => await Result.Success(1).Awaiting(r => r.Map(async () =>
        {
            await Task.Yield();
            throw new InvalidOperationException();
        })).Should().ThrowAsync<InvalidOperationException>();

    [Fact]
    public async Task MapError_of_a_task_maps_the_error()
    {
        var task = Task.FromResult(Result.Failure<int>("failed"));

        (await task.MapError(e => new LogicError(e.Message + "!"))).GetErrorOrThrow().Message.Should().Be("failed!");
        (await task.MapError(() => new LogicError("new"))).GetErrorOrThrow().Message.Should().Be("new");
    }
}
