using System.Runtime.CompilerServices;

namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeAsyncEnumerableExtensionsTests
{
    private static readonly Maybe<string>[] Mixed = [Maybe.Some("one"), Maybe.None<string>(), Maybe.Some("four")];

    [Fact]
    public async Task Projections_preserve_order_and_skip_functors_for_None()
    {
        var maybes = Stream(Mixed);

        (await Collect(maybes.SelectValues())).Should().Equal("one", "four");
        (await Collect(maybes.MapEach(s => s.ToUpperInvariant()))).Should()
            .Equal(Maybe.Some("ONE"), Maybe.None<string>(), Maybe.Some("FOUR"));
        (await Collect(maybes.BindEach(s => s.Length == 3 ? Maybe.Some(s) : Maybe.None<string>()))).Should()
            .Equal(Maybe.Some("one"), Maybe.None<string>(), Maybe.None<string>());
        (await Collect(maybes.MatchEach(s => s.Length, -1))).Should().Equal(3, -1, 4);
    }

    [Fact]
    public async Task Filters_discard_None_and_apply_the_predicate_to_the_value()
    {
        var maybes = Stream(Mixed);

        (await Collect(maybes.Where(s => s.Length == 3))).Should().Equal(Maybe.Some("one"));
        (await Collect(maybes.WhereNot(s => s.Length == 3))).Should().Equal(Maybe.Some("four"));
        (await Collect(maybes.Where((string _) => true))).Should().Equal(Mixed[0], Mixed[2]);
        (await Collect(maybes.WhereNot((string _) => false))).Should().Equal(Mixed[0], Mixed[2]);
    }

    [Fact]
    public async Task Predicates_match_the_synchronous_operations()
    {
        Maybe<string>[][] cases = [[], [Maybe.Some("one")], [Maybe.None<string>()], Mixed];
        foreach (var values in cases)
        {
            var maybes = Stream(values);
            (await maybes.AllSome()).Should().Be(values.AllSome());
            (await maybes.AllNone()).Should().Be(values.AllNone());
            (await maybes.AnySome()).Should().Be(values.AnySome());
            (await maybes.AnyNone()).Should().Be(values.AnyNone());
        }
    }

    [Fact]
    public async Task Predicates_short_circuit_on_interface_sequences()
    {
        (await FirstOnly(Maybe.Some("one")).AnySome()).Should().BeTrue();
        (await FirstOnly(Maybe.None<string>()).AnyNone()).Should().BeTrue();
        (await FirstOnly(Maybe.Some("one")).AllNone()).Should().BeFalse();
        (await FirstOnly(Maybe.None<string>()).AllSome()).Should().BeFalse();

        static async IAsyncEnumerable<IMaybe> FirstOnly(IMaybe first)
        {
            await Task.Yield();
            yield return first;
            throw new InvalidOperationException("Read past the first decisive element.");
        }
    }

    [Fact]
    public async Task Projections_are_lazy_and_dispose_the_source_on_early_exit()
    {
        var started = false;
        var disposed = false;
        var projected = Source().MapEach(s => s.ToUpperInvariant()).SelectValues();
        started.Should().BeFalse();

        await foreach (var value in projected)
        {
            value.Should().Be("ONE");
            break;
        }

        disposed.Should().BeTrue();

        async IAsyncEnumerable<Maybe<string>> Source()
        {
            started = true;
            try
            {
                await Task.Yield();
                yield return Maybe.Some("one");
                throw new InvalidOperationException("Read past the requested element.");
            }
            finally
            {
                disposed = true;
            }
        }
    }

    [Fact]
    public async Task Cancellation_reaches_the_source_through_the_pipeline()
    {
        using var cancellation = new CancellationTokenSource();
        var pipeline = Stream(Mixed).WhereNot(s => s.Length == 3).BindEach(s => Maybe.Some(s));
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pipeline.AnySome(cancellation.Token));
    }

    private static async IAsyncEnumerable<Maybe<string>> Stream(
        IEnumerable<Maybe<string>> values, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var value in values)
        {
            await Task.Yield();
            cancellationToken.ThrowIfCancellationRequested();
            yield return value;
        }
    }

    private static async Task<List<T>> Collect<T>(IAsyncEnumerable<T> source)
    {
        var values = new List<T>();
        await foreach (var value in source) values.Add(value);
        return values;
    }
}
