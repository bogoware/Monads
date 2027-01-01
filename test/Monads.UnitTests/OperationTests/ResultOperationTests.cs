namespace Bogoware.Monads.UnitTests.OperationTests;

/// <summary>One test for each operation on a <see cref="Result{TValue}"/>, with all the forms it has.</summary>
public class ResultOperationTests
{
    private static readonly LogicError _error = new("first"), _other = new("second");
    private static readonly Result<string> _success = "abc";
    private static readonly Result<string> _failure = _error;

    private static Task<Result<string>> SuccessTask => Forms.Later(_success);
    private static Task<Result<string>> FailureTask => Forms.Later(_failure);

    [Fact]
    public async Task Map_changes_the_value()
    {
        await Forms.AllGive(Result.Success(3),
            _success.Map(s => s.Length), _success.Map(s => Forms.Later(s.Length)), _success.Map(s => Forms.LaterValue(s.Length)),
            _success.Map(() => 3), _success.Map(() => Forms.Later(3)), _success.Map(() => Forms.LaterValue(3)), _success.Map(3),
            SuccessTask.Map(s => s.Length), SuccessTask.Map(s => Forms.Later(s.Length)), SuccessTask.Map(s => Forms.LaterValue(s.Length)),
            SuccessTask.Map(() => 3), SuccessTask.Map(() => Forms.Later(3)), SuccessTask.Map(() => Forms.LaterValue(3)), SuccessTask.Map(3));
        await Forms.AllGive(Result.Failure<int>(_error),
            _failure.Map(_ => Forms.Never<int>()), _failure.Map(_ => Forms.Never<Task<int>>()), _failure.Map(_ => Forms.Never<ValueTask<int>>()),
            _failure.Map(() => Forms.Never<int>()), _failure.Map(() => Forms.Never<Task<int>>()), _failure.Map(() => Forms.Never<ValueTask<int>>()),
            _failure.Map(3),
            FailureTask.Map(_ => Forms.Never<int>()), FailureTask.Map(_ => Forms.Never<Task<int>>()), FailureTask.Map(_ => Forms.Never<ValueTask<int>>()),
            FailureTask.Map(() => Forms.Never<int>()), FailureTask.Map(() => Forms.Never<Task<int>>()), FailureTask.Map(() => Forms.Never<ValueTask<int>>()),
            FailureTask.Map(3));
    }

    [Fact]
    public async Task Map_with_an_action_runs_it_on_a_success_only()
    {
        foreach (var (result, expected, runs) in new[] { (_success, Result.Unit, 12), (_failure, Result.Failure<Unit>(_error), 0) })
        {
            var counter = new Counter("abc");
            var task = Forms.Later(result);
            await Forms.AllGive(expected,
                result.Map(x => { counter.Add(x); }), result.Map(x => counter.AddLater(x)), result.Map(x => counter.AddLaterValue(x)),
                result.Map(() => { counter.Add(); }), result.Map(() => counter.AddLater()), result.Map(() => counter.AddLaterValue()),
                task.Map(x => { counter.Add(x); }), task.Map(x => counter.AddLater(x)), task.Map(x => counter.AddLaterValue(x)),
                task.Map(() => { counter.Add(); }), task.Map(() => counter.AddLater()), task.Map(() => counter.AddLaterValue()),
                result.MapToUnit(), task.MapToUnit());
            counter.Count.Should().Be(runs);
        }
    }

    [Fact]
    public async Task Bind_goes_on_with_another_Result()
    {
        Result<int> three = 3;
        await Forms.AllGive(three,
            _success.Bind(s => Result.Success(s.Length)), _success.Bind(s => Forms.Later(Result.Success(s.Length))),
            _success.Bind(() => three), _success.Bind(() => Forms.Later(three)), _success.Bind(three),
            SuccessTask.Bind(s => Result.Success(s.Length)), SuccessTask.Bind(s => Forms.Later(Result.Success(s.Length))),
            SuccessTask.Bind(() => three), SuccessTask.Bind(() => Forms.Later(three)), SuccessTask.Bind(three),
            Result.Bind(() => three), Result.Bind(() => Forms.Later(three)));
        await Forms.AllGive(Result.Failure<int>(_error),
            _success.Bind(_ => Result.Failure<int>(_error)), SuccessTask.Bind(_ => Forms.Later(Result.Failure<int>(_error))),
            _failure.Bind(_ => Forms.Never<Result<int>>()), _failure.Bind(_ => Forms.Never<Task<Result<int>>>()),
            _failure.Bind(() => Forms.Never<Result<int>>()), _failure.Bind(() => Forms.Never<Task<Result<int>>>()), _failure.Bind(three),
            FailureTask.Bind(_ => Forms.Never<Result<int>>()), FailureTask.Bind(_ => Forms.Never<Task<Result<int>>>()),
            FailureTask.Bind(() => Forms.Never<Result<int>>()), FailureTask.Bind(() => Forms.Never<Task<Result<int>>>()), FailureTask.Bind(three));
    }

    [Fact]
    public async Task MapError_changes_the_error()
    {
        LogicError Wrap(Error error) => new(error.Message + "!");

        await Forms.AllGive(Result.Failure<string>("first!"),
            _failure.MapError(Wrap), _failure.MapError(e => Wrap(e)),
            _failure.MapError(e => Forms.Later(Wrap(e))), _failure.MapError(e => Forms.Later<Error>(Wrap(e))),
            FailureTask.MapError(e => Wrap(e)), FailureTask.MapError(e => Forms.Later(Wrap(e))), FailureTask.MapError(e => Forms.Later<Error>(Wrap(e))));
        await Forms.AllGive(Result.Failure<string>(_other),
            _failure.MapError(_other), _failure.MapError(() => _other), _failure.MapError(() => Forms.Later(_other)), _failure.MapError(() => Forms.Later<Error>(_other)),
            FailureTask.MapError(_other), FailureTask.MapError(() => _other), FailureTask.MapError(() => Forms.Later(_other)), FailureTask.MapError(() => Forms.Later<Error>(_other)));
        await Forms.AllGive(_success,
            _success.MapError(_other), _success.MapError(() => Forms.Never<Error>()), _success.MapError(_ => Forms.Never<Error>()),
            _success.MapError(() => Forms.Never<Task<Error>>()), _success.MapError(_ => Forms.Never<Task<Error>>()),
            _success.MapError(() => Forms.Never<Task<LogicError>>()), _success.MapError(_ => Forms.Never<Task<LogicError>>()),
            SuccessTask.MapError(_other), SuccessTask.MapError(() => Forms.Never<Error>()), SuccessTask.MapError(_ => Forms.Never<Error>()),
            SuccessTask.MapError(() => Forms.Never<Task<Error>>()), SuccessTask.MapError(_ => Forms.Never<Task<Error>>()),
            SuccessTask.MapError(() => Forms.Never<Task<LogicError>>()), SuccessTask.MapError(_ => Forms.Never<Task<LogicError>>()));
    }

    [Fact]
    public async Task Ensure_creates_the_error_only_when_the_predicate_fails()
    {
        LogicError About(string s) => new(s + " is wrong");

        await Forms.AllGive(Result.Failure<string>(_other),
            _success.Ensure(_ => false, _other), _success.Ensure(_ => Forms.Later(false), _other),
            _success.Ensure(_ => false, () => _other), _success.Ensure(_ => Forms.Later(false), () => _other),
            _success.Ensure(_ => false, () => Forms.Later(_other)), _success.Ensure(_ => Forms.Later(false), () => Forms.Later(_other)),
            SuccessTask.Ensure(_ => false, _other), SuccessTask.Ensure(_ => Forms.Later(false), _other),
            SuccessTask.Ensure(_ => false, () => _other), SuccessTask.Ensure(_ => Forms.Later(false), () => _other),
            SuccessTask.Ensure(_ => false, () => Forms.Later(_other)), SuccessTask.Ensure(_ => Forms.Later(false), () => Forms.Later(_other)));
        await Forms.AllGive(Result.Failure<string>("abc is wrong"),
            _success.Ensure(_ => false, s => About(s)), _success.Ensure(_ => Forms.Later(false), s => About(s)),
            _success.Ensure(_ => false, s => Forms.Later(About(s))), _success.Ensure(_ => Forms.Later(false), s => Forms.Later(About(s))),
            SuccessTask.Ensure(_ => false, s => About(s)), SuccessTask.Ensure(_ => Forms.Later(false), s => About(s)),
            SuccessTask.Ensure(_ => false, s => Forms.Later(About(s))), SuccessTask.Ensure(_ => Forms.Later(false), s => Forms.Later(About(s))));

        foreach (var (result, check) in new (Result<string>, Func<string, bool>)[] { (_success, _ => true), (_failure, _ => Forms.Never<bool>()) })
        {
            var task = Forms.Later(result);
            await Forms.AllGive(result,
                result.Ensure(check, _other), result.Ensure(s => Forms.Later(check(s)), _other),
                result.Ensure(check, () => Forms.Never<Error>()), result.Ensure(s => Forms.Later(check(s)), () => Forms.Never<Error>()),
                result.Ensure(check, () => Forms.Never<Task<Error>>()), result.Ensure(s => Forms.Later(check(s)), () => Forms.Never<Task<Error>>()),
                result.Ensure(check, _ => Forms.Never<Error>()), result.Ensure(s => Forms.Later(check(s)), _ => Forms.Never<Error>()),
                result.Ensure(check, _ => Forms.Never<Task<Error>>()), result.Ensure(s => Forms.Later(check(s)), _ => Forms.Never<Task<Error>>()),
                task.Ensure(check, _other), task.Ensure(s => Forms.Later(check(s)), _other),
                task.Ensure(check, () => Forms.Never<Error>()), task.Ensure(s => Forms.Later(check(s)), () => Forms.Never<Error>()),
                task.Ensure(check, () => Forms.Never<Task<Error>>()), task.Ensure(s => Forms.Later(check(s)), () => Forms.Never<Task<Error>>()),
                task.Ensure(check, _ => Forms.Never<Error>()), task.Ensure(s => Forms.Later(check(s)), _ => Forms.Never<Error>()),
                task.Ensure(check, _ => Forms.Never<Task<Error>>()), task.Ensure(s => Forms.Later(check(s)), _ => Forms.Never<Task<Error>>()));
        }
    }

    [Fact]
    public async Task Ensure_without_a_value_checks_a_condition()
    {
        await Forms.AllGive(Result.Unit,
            Result.Ensure(true, () => Forms.Never<Error>()), Result.Ensure(() => true, () => Forms.Never<Error>()),
            Result.Ensure(() => Forms.Later(true), () => Forms.Never<Error>()));
        await Forms.AllGive(Result.Failure<Unit>(_error),
            Result.Ensure(false, () => _error), Result.Ensure(() => false, () => _error), Result.Ensure(() => Forms.Later(false), () => _error));
    }

    [Fact]
    public async Task RecoverWith_turns_a_failure_into_a_success()
    {
        await Forms.AllGive(Result.Success("first"),
            _failure.RecoverWith("first"), _failure.RecoverWith(() => "first"), _failure.RecoverWith(() => Forms.Later("first")),
            _failure.RecoverWith(e => e.Message), _failure.RecoverWith(e => Forms.Later(e.Message)),
            FailureTask.RecoverWith("first"), FailureTask.RecoverWith(() => "first"), FailureTask.RecoverWith(() => Forms.Later("first")),
            FailureTask.RecoverWith(e => e.Message), FailureTask.RecoverWith(e => Forms.Later(e.Message)));
        await Forms.AllGive(_success,
            _success.RecoverWith("x"), _success.RecoverWith(() => Forms.Never<string>()), _success.RecoverWith(() => Forms.Never<Task<string>>()),
            _success.RecoverWith(_ => Forms.Never<string>()), _success.RecoverWith(_ => Forms.Never<Task<string>>()),
            SuccessTask.RecoverWith("x"), SuccessTask.RecoverWith(() => Forms.Never<string>()), SuccessTask.RecoverWith(() => Forms.Never<Task<string>>()),
            SuccessTask.RecoverWith(_ => Forms.Never<string>()), SuccessTask.RecoverWith(_ => Forms.Never<Task<string>>()));
    }

    [Fact]
    public async Task Match_takes_the_case_of_the_Result()
    {
        foreach (var (result, expected) in new[] { (_success, 3), (_failure, 5) })
        {
            var task = Forms.Later(result);
            await Forms.AllGive(expected,
                result.Match(s => s.Length, 5), result.Match(s => s.Length, () => 5), result.Match(s => s.Length, e => e.Message.Length),
                result.Match(s => s.Length, () => Forms.Later(5)), result.Match(s => s.Length, e => Forms.Later(e.Message.Length)),
                result.Match(s => Forms.Later(s.Length), 5), result.Match(s => Forms.Later(s.Length), () => 5),
                result.Match(s => Forms.Later(s.Length), e => e.Message.Length), result.Match(s => Forms.Later(s.Length), () => Forms.Later(5)),
                result.Match(s => Forms.Later(s.Length), e => Forms.Later(e.Message.Length)),
                task.Match(s => s.Length, 5), task.Match(s => s.Length, () => 5), task.Match(s => s.Length, e => e.Message.Length),
                task.Match(s => s.Length, () => Forms.Later(5)), task.Match(s => s.Length, e => Forms.Later(e.Message.Length)),
                task.Match(s => Forms.Later(s.Length), 5), task.Match(s => Forms.Later(s.Length), () => 5),
                task.Match(s => Forms.Later(s.Length), e => e.Message.Length), task.Match(s => Forms.Later(s.Length), () => Forms.Later(5)),
                task.Match(s => Forms.Later(s.Length), e => Forms.Later(e.Message.Length)));
        }
    }

    [Fact]
    public async Task GetValue_falls_back_on_a_failure()
    {
        await Forms.AllGive("abc",
            _success.GetValue("x"), _success.GetValue(() => Forms.Never<string>()), _success.GetValue(() => Forms.Never<Task<string>>()),
            SuccessTask.GetValue("x"), SuccessTask.GetValue(() => Forms.Never<string>()), SuccessTask.GetValue(() => Forms.Never<Task<string>>()));
        await Forms.AllGive("x",
            _failure.GetValue("x"), _failure.GetValue(() => "x"), _failure.GetValue(() => Forms.Later("x")),
            FailureTask.GetValue("x"), FailureTask.GetValue(() => "x"), FailureTask.GetValue(() => Forms.Later("x")));
    }

    [Fact]
    public async Task GetValueOrThrow_and_GetErrorOrThrow_throw_in_the_other_case()
    {
        await Forms.AllGive("abc", _success.GetValueOrThrow(), SuccessTask.GetValueOrThrow());
        await Forms.AllGive<Error>(_error, _failure.GetErrorOrThrow(), FailureTask.GetErrorOrThrow());
        await FailureTask.Invoking(r => r.GetValueOrThrow()).Should().ThrowAsync<ResultFailedException>();
        await SuccessTask.Invoking(r => r.GetErrorOrThrow()).Should().ThrowAsync<ResultSuccessException>();
    }

    [Fact]
    public void GetValue_refuses_a_null_default()
    {
        _success.Invoking(r => r.GetValue((string)null!)).Should().Throw<ArgumentNullException>();
        _success.Invoking(r => r.GetValue((Func<string>)null!)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public async Task Function_for_a_failure_is_called_when_the_result_is_an_object()
    {
        await Forms.AllGive<object>("none",
            _failure.Match(s => (object)s, () => "none"), _failure.Match(s => (object)s, () => Forms.Later<object>("none")),
            _failure.Match(s => Forms.Later<object>(s), () => "none"), _failure.Match(s => Forms.Later<object>(s), () => Forms.Later<object>("none")),
            FailureTask.Match(s => (object)s, () => "none"));
        new[] { _success, _failure }.MatchEach(s => (object)s, () => "none").Should().Equal("abc", "none");
    }

    [Fact]
    public async Task Satisfy_is_false_on_a_failure()
    {
        await Forms.AllGive(true,
            _success.Satisfy(s => s == "abc"), _success.Satisfy(s => Forms.Later(s == "abc")), Result.Success(1).Satisfy(n => n == 1),
            SuccessTask.Satisfy(s => s == "abc"), SuccessTask.Satisfy(s => Forms.Later(s == "abc")));
        await Forms.AllGive(false,
            _success.Satisfy(s => s == ""), SuccessTask.Satisfy(s => Forms.Later(s == "")),
            _failure.Satisfy(_ => Forms.Never<bool>()), _failure.Satisfy(_ => Forms.Never<Task<bool>>()),
            FailureTask.Satisfy(_ => Forms.Never<bool>()), FailureTask.Satisfy(_ => Forms.Never<Task<bool>>()));
    }

    [Fact]
    public async Task Side_effects_run_on_their_case_and_return_the_same_Result()
    {
        foreach (var result in new[] { _success, _failure })
        {
            Counter success = new("abc"), failure = new(_error), either = new(result);
            var task = Forms.Later(result);
            await Forms.AllGive(result,
                result.OnSuccess(x => success.Add(x)), result.OnSuccess(x => success.AddLater(x)), result.OnSuccess(x => success.AddLaterValue(x)),
                result.OnSuccess(() => success.Add()), result.OnSuccess(() => success.AddLater()), result.OnSuccess(() => success.AddLaterValue()),
                task.OnSuccess(x => success.Add(x)), task.OnSuccess(x => success.AddLater(x)), task.OnSuccess(x => success.AddLaterValue(x)),
                task.OnSuccess(() => success.Add()), task.OnSuccess(() => success.AddLater()), task.OnSuccess(() => success.AddLaterValue()),
                result.OnFailure(x => failure.Add(x)), result.OnFailure(x => failure.AddLater(x)), result.OnFailure(x => failure.AddLaterValue(x)),
                result.OnFailure(() => failure.Add()), result.OnFailure(() => failure.AddLater()), result.OnFailure(() => failure.AddLaterValue()),
                task.OnFailure(x => failure.Add(x)), task.OnFailure(x => failure.AddLater(x)), task.OnFailure(x => failure.AddLaterValue(x)),
                task.OnFailure(() => failure.Add()), task.OnFailure(() => failure.AddLater()), task.OnFailure(() => failure.AddLaterValue()),
                result.OnEither(x => either.Add(x)), result.OnEither(x => either.AddLater(x)), result.OnEither(x => either.AddLaterValue(x)),
                result.OnEither(() => either.Add()), result.OnEither(() => either.AddLater()), result.OnEither(() => either.AddLaterValue()),
                task.OnEither(x => either.Add(x)), task.OnEither(x => either.AddLater(x)), task.OnEither(x => either.AddLaterValue(x)),
                task.OnEither(() => either.Add()), task.OnEither(() => either.AddLater()), task.OnEither(() => either.AddLaterValue()));
            (success.Count, failure.Count, either.Count).Should().Be(result.IsSuccess ? (12, 0, 12) : (0, 12, 12));
        }
    }

    [Fact]
    public async Task ThrowIfFailure_throws_the_error()
    {
        var cause = new TimeoutException("slow");

        _success.ThrowIfFailure();
        await SuccessTask.ThrowIfFailure();
        _failure.Invoking(r => r.ThrowIfFailure()).Should().Throw<ResultFailedException>().Which.Error.Should().Be(_error);
        (await FailureTask.Invoking(r => r.ThrowIfFailure()).Should().ThrowAsync<ResultFailedException>()).Which.InnerException.Should().BeNull();
        Result.Failure<int>(new RuntimeError(cause)).Invoking(r => r.ThrowIfFailure())
            .Should().Throw<ResultFailedException>().Which.InnerException.Should().BeSameAs(cause);
    }

    [Fact]
    public async Task Try_turns_an_exception_into_a_failure()
    {
        string? missing = null;
        var counter = new Counter();

        await Forms.AllGive(Result.Success(3), Result.Try(() => 3), Result.Try(() => Forms.Later(3)), Result.Try(() => Forms.LaterValue(3)));
        await Forms.AllGive(Result.Unit,
            Result.Try(() => { counter.Add(); }), Result.Try(() => counter.AddLater()), Result.Try(() => counter.AddLaterValue()));
        counter.Count.Should().Be(3);

        var exception = new TimeoutException("slow");
        void Fail() => throw exception;
        async Task FailLater() { await Task.Yield(); Fail(); }
        async ValueTask FailLaterValue() => await FailLater();
        Task FailNow() => throw exception;

        await Forms.AllGive<Exception?>(exception,
            Cause(Result.Try(() => { Fail(); return 3; })), Cause(await Result.Try(async () => { await FailLater(); return 3; })),
            Cause(await Result.Try(async ValueTask<int> () => { await FailLater(); return 3; })),
            Cause(Result.Try(Fail)), Cause(await Result.Try(FailLater)), Cause(await Result.Try(FailLaterValue)), Cause(await Result.Try(FailNow)));
        await Forms.AllGive(true,
            Result.Try(() => missing).IsFailure, (await Result.Try(() => Forms.Later(missing))).IsFailure,
            (await Result.Try(() => Forms.LaterValue(missing))).IsFailure);
    }

    private static Exception? Cause<T>(Result<T> result) => (result.GetErrorOrThrow() as RuntimeError)?.Exception;

    [Fact]
    public async Task Try_lets_the_cancellation_of_its_token_through()
    {
        using var source = new CancellationTokenSource();
        var token = source.Token;
        await source.CancelAsync();

        await FluentActions.Invoking(() => Result.Try(() => Task.Delay(1, token), token)).Should().ThrowAsync<OperationCanceledException>();
        await FluentActions.Invoking(() => Result.Try(async () => { await Task.Delay(1, token); return 1; }, token)).Should().ThrowAsync<OperationCanceledException>();
        await FluentActions.Invoking(() => Result.Try(async ValueTask () => await Task.Delay(1, token), token)).Should().ThrowAsync<OperationCanceledException>();
        await FluentActions.Invoking(() => Result.Try(async ValueTask<int> () => { await Task.Delay(1, token); return 1; }, token)).Should().ThrowAsync<OperationCanceledException>();
        FluentActions.Invoking(() => Result.Try(() => token.ThrowIfCancellationRequested(), token)).Should().Throw<OperationCanceledException>();
        FluentActions.Invoking(() => Result.Try(() => { token.ThrowIfCancellationRequested(); return 1; }, token)).Should().Throw<OperationCanceledException>();

        // Without the token, for another reason, or when it is not the token that was cancelled: a failure
        (await Result.Try(() => Task.Delay(1, token))).IsFailure.Should().BeTrue();
        Result.Try(() => Forms.Never<int>(), token).IsFailure.Should().BeTrue();
        using var open = new CancellationTokenSource();
        Result.Try(() => token.ThrowIfCancellationRequested(), open.Token).IsFailure.Should().BeTrue();
    }

    [Fact]
    public async Task Query_is_the_chain_of_Bind_and_Map()
    {
        Result<int> two = 2;
        var twoTask = Forms.Later(two);

        await Forms.AllGive(Result.Success("abc2"),
            from s in _success from n in two select s + n, from s in _success from n in twoTask select s + n,
            from s in SuccessTask from n in two select s + n, from s in SuccessTask from n in twoTask select s + n,
            from s in _success let t = s + 2 select t, from s in SuccessTask let t = s + 2 select t);
        await Forms.AllGive(Result.Failure<string>(_error),
            from n in two from s in _failure select s + n, from n in twoTask from s in FailureTask select s + n,
            from s in _failure from n in Forms.Never<Result<int>>() select s + n, from s in FailureTask from n in Forms.Never<Task<Result<int>>>() select s + n);
    }
}
