using System.Runtime.CompilerServices;

namespace Bogoware.Monads.UnitTests;

/// <summary>The memory that the library promises not to use: the Performance page of the documentation gives these figures.</summary>
public class AllocationTests
{
#if DEBUG
    private const string? NOT_IN_DEBUG = "Only optimized code is measured: dotnet test -c Release";
#else
    private const string? NOT_IN_DEBUG = null;
#endif

    private static readonly Result<string> _success = "abc", _failure = new LogicError("no");
    private static readonly Maybe<string> _some = "abc", _sameSome = new string("abc"), _none = None.Instance;
    private static readonly Maybe<int> _five = 5, _otherFive = 5;
    private static readonly Result<int> _six = 6, _otherSix = 6;
    private static readonly Task<Result<string>> _successTask = Task.FromResult(_success);
    private static readonly Task<string> _text = Task.FromResult("x");
    private static readonly Func<Task<Maybe<string>>> _findAny = () => Task.FromResult(_some);
    private static readonly Func<string, Task<Maybe<string>>> _find = _ => Task.FromResult(_some);
    private static readonly Maybe<string>[] _maybes = [.. Enumerable.Repeat(_some, 100)];
    private static readonly Result<string>[] _results = [.. Enumerable.Repeat(_success, 100)];

    private static readonly Result<string>[] _failureFirst = [_failure, .. _results];

    // What is stored here cannot be left out by the compiler
    private static object? _sink;

    private static long AllocatedBy(Action action)
    {
        action();
        var before = GC.GetAllocatedBytesForCurrentThread();
        action();
        return GC.GetAllocatedBytesForCurrentThread() - before;
    }

    [Fact]
    public void Types_are_as_small_as_their_content_allows()
    {
        Unsafe.SizeOf<Result<string>>().Should().Be(16);
        Unsafe.SizeOf<Result<int>>().Should().Be(16);
        Unsafe.SizeOf<Maybe<string>>().Should().Be(16);
        Unsafe.SizeOf<Maybe<int>>().Should().Be(8);
    }

    [Fact(Skip = NOT_IN_DEBUG)]
    public void Chain_on_a_value_allocates_nothing() => AllocatedBy(() =>
    {
        _ = _success.Map(s => s.Length).Ensure(n => n > 0, _ => new LogicError("empty")).Map(n => n + 1).GetValue(0);
        _ = _failure.Map(s => s.Length).Map(n => n + 1).GetValue(0);
        _ = _some.Map(s => s.Length).Where(n => n > 0).GetValue(0);
        _ = _none.Map(s => s.Length).WithDefault(1).GetValue(0);
    }).Should().Be(0);

    [Fact(Skip = NOT_IN_DEBUG)]
    public void Equality_allocates_nothing()
        => AllocatedBy(() => _ = (_five == _otherFive, _six == _otherSix, _some == _sameSome)).Should().Be(0);

    [Fact(Skip = NOT_IN_DEBUG)]
    public void Bind_of_None_allocates_no_task() => AllocatedBy(() =>
    {
        _sink = _none.Bind(_find);
        _sink = _none.Bind(_findAny);
    }).Should().Be(0);

    [Fact(Skip = NOT_IN_DEBUG)]
    public void Map_on_a_task_allocates_one_task() => AllocatedBy(() => _sink = _successTask.Map(_ => _text)).Should().BeLessThan(100);

    [Fact(Skip = NOT_IN_DEBUG)]
    public void Sequence_operation_allocates_nothing_for_each_element()
    {
        AllocatedBy(() => { foreach (var _ in _maybes.SelectValues()) ; }).Should().BeLessThan(200);
        AllocatedBy(() => { foreach (var _ in _results.SelectValues()) ; }).Should().BeLessThan(200);
        AllocatedBy(() => { foreach (var _ in _results.MapEach(s => s.Length)) ; }).Should().BeLessThan(200);
        AllocatedBy(() => _ = _results.AggregateResults()).Should().BeLessThan(100 * 8 + 150);
        AllocatedBy(() => _ = _failureFirst.AggregateResults()).Should().BeLessThan(300);
    }
}
