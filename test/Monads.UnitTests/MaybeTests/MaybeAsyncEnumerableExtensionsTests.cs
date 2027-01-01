using System.Runtime.CompilerServices;

namespace Bogoware.Monads.UnitTests.MaybeTests;

using Stream = IAsyncEnumerable<Maybe<string>>;

public class MaybeAsyncEnumerableExtensionsTests
{
    private static readonly Maybe<string> _none = Maybe.None<string>();
    private static readonly Maybe<string>[] _mixed = [_none, "one", _none, "four"];

    /// <summary>Every operation in each of its forms, read to the end with the token given to the enumerator.</summary>
    private static readonly Dictionary<string, Func<Stream, CancellationToken, Task>> _operations = new()
    {
        ["SelectValues"] = (s, t) => Read(s.SelectValues(), t),
        ["MapEach"] = (s, t) => Read(s.MapEach(v => v + "!"), t),
        ["MapEach struct"] = (s, t) => Read(s.MapEach(v => (int?)v.Length), t),
        ["MapEach async"] = (s, t) => Read(s.MapEach(v => Task.FromResult<string?>(v)), t),
        ["MapEach async struct"] = (s, t) => Read(s.MapEach(v => Task.FromResult<int?>(v.Length)), t),
        ["MapEach token"] = (s, t) => Read(s.MapEach((v, _) => new ValueTask<string?>(v)), t),
        ["MapEach token struct"] = (s, t) => Read(s.MapEach((v, _) => new ValueTask<int?>(v.Length)), t),
        ["BindEach"] = (s, t) => Read(s.BindEach(v => Maybe.Some(v)), t),
        ["BindEach async"] = (s, t) => Read(s.BindEach(v => Task.FromResult(Maybe.Some(v))), t),
        ["BindEach token"] = (s, t) => Read(s.BindEach((v, _) => new ValueTask<Maybe<string>>(v)), t),
        ["MatchEach"] = (s, t) => Read(s.MatchEach(v => v.Length, 0), t),
        ["MatchEach async"] = (s, t) => Read(s.MatchEach(v => Task.FromResult(v.Length), 0), t),
        ["MatchEach token"] = (s, t) => Read(s.MatchEach((v, _) => new ValueTask<int>(v.Length), 0), t),
        ["Where"] = (s, t) => Read(s.Where(v => v.Length > 0), t),
        ["Where async"] = (s, t) => Read(s.Where(v => Task.FromResult(v.Length > 0)), t),
        ["Where token"] = (s, t) => Read(s.Where((v, _) => new ValueTask<bool>(v.Length > 0)), t),
        ["WhereNot"] = (s, t) => Read(s.WhereNot(v => v.Length == 0), t),
        ["WhereNot async"] = (s, t) => Read(s.WhereNot(v => Task.FromResult(v.Length == 0)), t),
        ["WhereNot token"] = (s, t) => Read(s.WhereNot((v, _) => new ValueTask<bool>(v.Length == 0)), t),
        ["AllSome"] = (s, t) => s.AllSome(t),
        ["AllNone"] = (s, t) => s.AllNone(t),
        ["AnySome"] = (s, t) => s.AnySome(t),
        ["AnyNone"] = (s, t) => s.AnyNone(t),
        ["AllSome interface"] = (s, t) => Interfaces(s).AllSome(t),
        ["AllNone interface"] = (s, t) => Interfaces(s).AllNone(t),
        ["AnySome interface"] = (s, t) => Interfaces(s).AnySome(t),
        ["AnyNone interface"] = (s, t) => Interfaces(s).AnyNone(t)
    };

    public static TheoryData<string> Operations => new(_operations.Keys);
    public static TheoryData<string> Transformations => new(_operations.Keys.Where(k => !k.StartsWith('A')));

    [Fact]
    public async Task SelectValues_discards_None()
        => (await ToList(Source(_mixed).SelectValues())).Should().Equal("one", "four");

    [Fact]
    public async Task MapEach_keeps_the_position_of_None()
    {
        Maybe<int>[] lengths = [Maybe.None<int>(), 3, Maybe.None<int>(), 4];
        Maybe<string>[] upper = [_none, "ONE", _none, "FOUR"];

        (await ToList(Source(_mixed).MapEach(s => s.ToUpperInvariant()))).Should().Equal(upper);
        (await ToList(Source(_mixed).MapEach(s => s.Length))).Should().Equal(lengths);
        (await ToList(Source(_mixed).MapEach(s => (int?)s.Length))).Should().Equal(lengths);
        (await ToList(Source(_mixed).MapEach(async s => { await Task.Yield(); return s.ToUpperInvariant(); }))).Should().Equal(upper);
        (await ToList(Source(_mixed).MapEach(async s => { await Task.Yield(); return (int?)s.Length; }))).Should().Equal(lengths);
        (await ToList(Source(_mixed).MapEach(async (s, t) => { await Task.Delay(1, t); return s.ToUpperInvariant(); }))).Should().Equal(upper);
        (await ToList(Source(_mixed).MapEach(async (s, t) => { await Task.Delay(1, t); return (int?)s.Length; }))).Should().Equal(lengths);
    }

    [Fact]
    public async Task MapEach_to_null_gives_None()
    {
        (await ToList(Source("one").MapEach(_ => (string?)null))).Should().Equal(_none);
        (await ToList(Source("one").MapEach(_ => (int?)null))).Should().Equal(Maybe.None<int>());
    }

    [Fact]
    public async Task BindEach_keeps_the_position_of_None()
    {
        static Maybe<string> Short(string s) => s.Length == 3 ? s : _none;
        Maybe<string>[] expected = [_none, "one", _none, _none];

        (await ToList(Source(_mixed).BindEach(Short))).Should().Equal(expected);
        (await ToList(Source(_mixed).BindEach(async s => { await Task.Yield(); return Short(s); }))).Should().Equal(expected);
        (await ToList(Source(_mixed).BindEach(async (s, t) => { await Task.Delay(1, t); return Short(s); }))).Should().Equal(expected);
    }

    [Fact]
    public async Task MatchEach_replaces_None()
    {
        int[] expected = [-1, 3, -1, 4];

        (await ToList(Source(_mixed).MatchEach(s => s.Length, -1))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(async s => { await Task.Yield(); return s.Length; }, -1))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(async (s, t) => { await Task.Delay(1, t); return s.Length; }, -1))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(s => s.Length, () => -1))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(async s => { await Task.Yield(); return s.Length; }, () => -1))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(async (s, t) => { await Task.Delay(1, t); return s.Length; }, () => -1))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(async s => { await Task.Yield(); return s.Length; }, async () => { await Task.Yield(); return -1; }))).Should().Equal(expected);
        (await ToList(Source(_mixed).MatchEach(async (s, t) => { await Task.Delay(1, t); return s.Length; }, async () => { await Task.Yield(); return -1; }))).Should().Equal(expected);
    }

    [Fact]
    public async Task Filters_discard_None()
    {
        Maybe<string>[] three = ["one"];
        Maybe<string>[] others = ["four"];

        (await ToList(Source(_mixed).Where(s => s.Length == 3))).Should().Equal(three);
        (await ToList(Source(_mixed).Where(async s => { await Task.Yield(); return s.Length == 3; }))).Should().Equal(three);
        (await ToList(Source(_mixed).Where(async (s, t) => { await Task.Delay(1, t); return s.Length == 3; }))).Should().Equal(three);
        (await ToList(Source(_mixed).WhereNot(s => s.Length == 3))).Should().Equal(others);
        (await ToList(Source(_mixed).WhereNot(async s => { await Task.Yield(); return s.Length == 3; }))).Should().Equal(others);
        (await ToList(Source(_mixed).WhereNot(async (s, t) => { await Task.Delay(1, t); return s.Length == 3; }))).Should().Equal(others);
    }

    [Fact]
    public async Task Predicates_agree_with_the_synchronous_ones()
    {
        Maybe<string>[][] cases = [[], ["one"], [_none], ["one", _none], [_none, "one"], _mixed];
        foreach (var values in cases)
        {
            var stream = Source(values);
            (await stream.AllSome()).Should().Be(values.AllSome());
            (await stream.AllNone()).Should().Be(values.AllNone());
            (await stream.AnySome()).Should().Be(values.AnySome());
            (await stream.AnyNone()).Should().Be(values.AnyNone());
            (await Interfaces(stream).AllSome()).Should().Be(values.AllSome());
            (await Interfaces(stream).AllNone()).Should().Be(values.AllNone());
            (await Interfaces(stream).AnySome()).Should().Be(values.AnySome());
            (await Interfaces(stream).AnyNone()).Should().Be(values.AnyNone());
        }
    }

    [Fact]
    public async Task Predicates_stop_at_the_element_that_decides()
    {
        (await ThenThrow("one").AnySome()).Should().BeTrue();
        (await ThenThrow(_none).AnyNone()).Should().BeTrue();
        (await ThenThrow("one").AllNone()).Should().BeFalse();
        (await ThenThrow(_none).AllSome()).Should().BeFalse();
    }

    [Theory]
    [MemberData(nameof(Operations))]
    public async Task Cancellation_reaches_the_source(string operation)
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await FluentActions.Awaiting(() => _operations[operation](Source(_mixed), cancellation.Token))
            .Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task Functions_receive_the_token_of_the_enumeration()
    {
        using var cancellation = new CancellationTokenSource();
        List<CancellationToken> tokens = [];
        ValueTask<T> Seen<T>(CancellationToken token, T value) { tokens.Add(token); return new(value); }

        await Read(Source("one").MapEach((s, t) => Seen<string?>(t, s)), cancellation.Token);
        await Read(Source("one").MapEach((s, t) => Seen<int?>(t, s.Length)), cancellation.Token);
        await Read(Source("one").BindEach((s, t) => Seen(t, Maybe.Some(s))), cancellation.Token);
        await Read(Source("one").MatchEach((s, t) => Seen(t, s), ""), cancellation.Token);
        await Read(Source("one").Where((_, t) => Seen(t, true)), cancellation.Token);
        await Read(Source("one").WhereNot((_, t) => Seen(t, true)), cancellation.Token);

        tokens.Should().HaveCount(6).And.AllBeEquivalentTo(cancellation.Token);
    }

    [Theory]
    [MemberData(nameof(Transformations))]
    public async Task Transformation_reads_one_element_at_a_time(string operation)
    {
        // The source throws after its first element, so a transformation that buffers never gives it
        var given = 0;
        await FluentActions.Awaiting(() => _operations[operation](ThenThrow("one", () => given = _given), default))
            .Should().ThrowAsync<InvalidOperationException>();
        given.Should().Be(1);
    }

    [Fact]
    public async Task Leaving_the_loop_disposes_the_source()
    {
        var started = false;
        var disposed = false;
        async Stream Resource()
        {
            started = true;
            try
            {
                await Task.Yield();
                yield return "one";
                yield return "two";
            }
            finally
            {
                disposed = true;
            }
        }

        var values = Resource().MapEach(s => s + "!").Where(s => s.Length > 0).SelectValues();
        started.Should().BeFalse();
        await foreach (var _ in values) break;
        disposed.Should().BeTrue();
    }

    [Fact]
    public void Null_arguments_are_refused_at_the_call()
    {
        Stream missing = null!;
        var source = Source("one");
        Action[] calls =
        [
            () => missing.SelectValues(),
            () => missing.MapEach(s => s),
            () => missing.Where(s => s.Length > 0),
            () => missing.AllSome(),
            () => source.MapEach((Func<string, string>)null!),
            () => source.BindEach((Func<string, Maybe<string>>)null!),
            () => source.MatchEach((Func<string, int>)null!, 0),
            () => source.Where((Func<string, bool>)null!),
            () => source.WhereNot((Func<string, bool>)null!)
        ];

        calls.Should().AllSatisfy(call => call.Should().Throw<ArgumentNullException>());
    }

    /// <summary>The elements given to the reader since the last <see cref="ThenThrow"/> started.</summary>
    private static int _given;

    private static async Stream Source(
        Maybe<string>[] values, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var value in values)
        {
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            yield return value;
        }
    }

    private static Stream Source(Maybe<string> value) => Source([value]);

    private static async IAsyncEnumerable<IMaybe> Interfaces(
        Stream stream, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (var maybe in stream.WithCancellation(cancellationToken)) yield return maybe;
    }

    private static async Stream ThenThrow(Maybe<string> first, Action? afterFirst = null)
    {
        _given = 0;
        await Task.Yield();
        yield return first;
        afterFirst?.Invoke();
        throw new InvalidOperationException("Read past the first element");
    }

    private static async Task Read<T>(IAsyncEnumerable<T> stream, CancellationToken cancellationToken)
    {
        await foreach (var _ in stream.WithCancellation(cancellationToken)) _given++;
    }

    private static async Task<List<T>> ToList<T>(IAsyncEnumerable<T> stream)
    {
        List<T> values = [];
        await foreach (var value in stream) values.Add(value);
        return values;
    }
}
