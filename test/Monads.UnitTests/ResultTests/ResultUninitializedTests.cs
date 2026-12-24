namespace Bogoware.Monads.UnitTests.ResultTests;

/// <summary>
/// <c>default(Result&lt;T&gt;)</c> is a failure nobody gave an error to: every member treats it as a failure with an error
/// of its own, never with a <c>null</c>.
/// </summary>
public class ResultUninitializedTests
{
    private const string MESSAGE = "The Result is not initialized";
    private static readonly Result<string> _uninitialized = default;

    [Fact]
    public void Is_a_failure()
    {
        _uninitialized.IsFailure.Should().BeTrue();
        _uninitialized.IsSuccess.Should().BeFalse();
    }

    [Fact]
    public void Error_is_a_LogicError()
    {
        _uninitialized.Error.Should().BeOfType<LogicError>().Which.Message.Should().Be(MESSAGE);
        _uninitialized.GetErrorOrThrow().Message.Should().Be(MESSAGE);
    }

    [Fact]
    public void Value_throws_ResultFailedException()
    {
        _uninitialized.Invoking(r => r.Value).Should().Throw<ResultFailedException>().Which.Error.Message.Should().Be(MESSAGE);
        _uninitialized.Invoking(r => r.GetValueOrThrow()).Should().Throw<ResultFailedException>();
    }

    [Fact]
    public async Task ThrowIfFailure_throws_ResultFailedException()
    {
        _uninitialized.Invoking(r => r.ThrowIfFailure()).Should().Throw<ResultFailedException>();
        await Task.FromResult(_uninitialized).Invoking(t => t.ThrowIfFailure()).Should().ThrowAsync<ResultFailedException>();
    }

    [Fact]
    public async Task Map_carries_the_error()
    {
        _uninitialized.Map(1).Error!.Message.Should().Be(MESSAGE);
        _uninitialized.Map(() => 1).Error!.Message.Should().Be(MESSAGE);
        _uninitialized.Map(v => v.Length).Error!.Message.Should().Be(MESSAGE);
        _uninitialized.Map(_ => { }).ToString().Should().Be($"Failure<Unit>({MESSAGE})");
        (await _uninitialized.Map(() => Task.FromResult(1))).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
        (await _uninitialized.Map(v => Task.FromResult(v.Length))).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
        (await _uninitialized.Map((string _) => Task.CompletedTask)).ToString().Should().Be($"Failure<Unit>({MESSAGE})");
    }

    [Fact]
    public async Task Bind_carries_the_error()
    {
        _uninitialized.Bind(Result.Success(1)).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
        _uninitialized.Bind(() => Result.Success(1)).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
        _uninitialized.Bind(v => Result.Success(v.Length)).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
        (await _uninitialized.Bind(() => Task.FromResult(Result.Success(1)))).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
        (await _uninitialized.Bind(v => Task.FromResult(Result.Success(v.Length)))).ToString().Should().Be($"Failure<Int32>({MESSAGE})");
    }

    [Fact]
    public async Task Functions_of_the_error_receive_one()
    {
        _uninitialized.Match(v => v, e => e.Message).Should().Be(MESSAGE);
        (await _uninitialized.Match(Task.FromResult, e => e.Message)).Should().Be(MESSAGE);
        (await _uninitialized.Match(v => v, e => Task.FromResult(e.Message))).Should().Be(MESSAGE);
        (await _uninitialized.Match(Task.FromResult, e => Task.FromResult(e.Message))).Should().Be(MESSAGE);
        _uninitialized.RecoverWith(e => e.Message).Value.Should().Be(MESSAGE);
        (await _uninitialized.RecoverWith(e => Task.FromResult(e.Message))).Value.Should().Be(MESSAGE);
        _uninitialized.MapError(e => new LogicError(e.Message + "!")).Error!.Message.Should().Be(MESSAGE + "!");
        (await _uninitialized.MapError(e => Task.FromResult(new LogicError(e.Message + "!")))).Error!.Message.Should().Be(MESSAGE + "!");
    }

    [Fact]
    public async Task IfFailure_receives_the_error()
    {
        var received = new List<string>();
        _uninitialized.IfFailure(e => received.Add(e.Message));
        await _uninitialized.IfFailure(e =>
        {
            received.Add(e.Message);
            return Task.CompletedTask;
        });
        received.Should().Equal(MESSAGE, MESSAGE);
    }

    [Fact]
    public void AggregateResults_collects_the_error()
    {
        var aggregate = new[] { Result.Success("a"), _uninitialized }.AggregateResults();
        aggregate.Error.Should().BeOfType<AggregateError>().Which.Errors.Should().ContainSingle().Which.Message.Should().Be(MESSAGE);
    }

    [Fact]
    public void Equality_and_text_do_not_change()
    {
        _uninitialized.Equals(default).Should().BeTrue();
        _uninitialized.GetHashCode().Should().Be(default(Result<string>).GetHashCode());
        _uninitialized.ToString().Should().Be("Uninitialized<String>()");
    }
}
