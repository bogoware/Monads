using BenchmarkDotNet.Attributes;

namespace Bogoware.Monads.Benchmarks;

/// <summary>Operations on a single value.</summary>
public class ValueBenchmarks
{
    private readonly Result<string> _success = "abc";
    private readonly Result<string> _failure = new LogicError("no");
    private readonly Maybe<int>[] _numbers = [.. Enumerable.Range(0, 100).Select(i => Maybe.Some(i))];
    private readonly Maybe<string>[] _texts = [.. Enumerable.Range(0, 100).Select(i => Maybe.Some($"{i}"))];

    [Benchmark]
    public int ResultMatch() => _success.Match(s => s.Length, e => e.Message.Length) + _failure.Match(s => s.Length, e => e.Message.Length);

    /// <summary>A <c>switch</c>, against the <c>Match</c> of version 11, where a <c>switch</c> is not possible.</summary>
    [Benchmark]
    public int ResultSwitch() => Length(_success) + Length(_failure);

    private static int Length(Result<string> result)
#if VERSION_11
        => result.Match(s => s.Length, e => e.Message.Length);
#else
        => result switch { string s => s.Length, Error e => e.Message.Length };
#endif

    [Benchmark]
    public Result<int> ResultChain()
        => _success.Map(s => s.Length).Ensure(n => n > 0, n => new LogicError("empty")).Bind(n => Result.Success(n * 2)).Map(n => n + 1);

    [Benchmark]
    public int ResultHashCode() => _success.GetHashCode();

    /// <summary>100 comparisons: one alone is too short to be measured.</summary>
    [Benchmark]
    public int MaybeEqualityOfNumbers() => EqualTo(_numbers, _numbers[50]);

    /// <inheritdoc cref="MaybeEqualityOfNumbers"/>
    [Benchmark]
    public int MaybeEqualityOfTexts() => EqualTo(_texts, _texts[50]);

    private static int EqualTo<T>(Maybe<T>[] maybes, Maybe<T> other)
    {
        var equal = 0;
        foreach (var maybe in maybes)
            if (maybe == other) equal++;
        return equal;
    }
}

/// <summary>Operations on a task that is already completed, so that the time of the library is what is measured.</summary>
public class TaskBenchmarks
{
    // Static, so that the lambdas capture nothing and do not add to the memory
    private static readonly Task<Result<string>> _success = Task.FromResult(Result.Success("abc"));
    private static readonly Task<Maybe<string>> _some = Task.FromResult(Maybe.Some("abc")), _none = Task.FromResult(Maybe.None<string>());
    private static readonly Task<string> _text = Task.FromResult("x");
    private static readonly Task<string?> _textOrNull = Task.FromResult<string?>("x");

    [Benchmark]
    public Task<Result<string>> ResultTaskMap() => _success.Map(_ => _text);

    [Benchmark]
    public Task<Maybe<string>> MaybeTaskMap() => _some.Map(_ => _textOrNull);

    [Benchmark]
    public Task<Maybe<string>> MaybeTaskBindOfNone() => _none.Bind(_ => _some);

    [Benchmark]
    public async Task<int> ResultTaskChain()
        => await _success.Map(s => s + "d").Bind(s => Result.Success(s.Length)).Match(n => n, _ => 0);
}

/// <summary>Operations on a sequence of 100 elements, one out of ten without a value.</summary>
public class SequenceBenchmarks
{
    private readonly Maybe<string>[] _maybes = [.. Enumerable.Range(0, 100).Select(i => i % 10 == 0 ? Maybe.None<string>() : Maybe.Some("abc"))];
    private readonly Result<string>[] _results = [.. Enumerable.Range(0, 100).Select(i => i % 10 == 0 ? Result.Failure<string>("no") : Result.Success("abc"))];
    private readonly Result<string>[] _successes = [.. Enumerable.Range(0, 100).Select(_ => Result.Success("abc"))];

    [Benchmark]
    public int MaybesSelectValues() => Sum(_maybes.SelectValues());

    [Benchmark]
    public int ResultsSelectValues() => Sum(_results.SelectValues());

    [Benchmark]
    public int MaybesWhereMapEach() => Sum(MaybeEnumerableExtensions.Where(_maybes, (string s) => s.Length == 3).MapEach(s => s + "d").SelectValues());

    [Benchmark]
    public int ResultsAggregate() => Sum(_successes.AggregateResults().GetValueOrThrow()!);

    [Benchmark]
    public bool ResultsAggregateOfFailures() => _results.AggregateResults().IsFailure;

    private static int Sum(IEnumerable<string?> values)
    {
        var sum = 0;
        foreach (var value in values) sum += value!.Length;
        return sum;
    }
}
