namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeMapActionTests
{
    private static readonly Maybe<Unit> _done = Maybe.Some(Unit.Instance);

    [Fact]
    public async Task Actions_run_on_Some()
    {
        List<string> log = [];
        var some = Maybe.Some("a");
        var task = Task.FromResult(some);

        some.Map(() => { log.Add("1"); }).Should().Equal(_done);
        some.Map(v => { log.Add(v + "2"); }).Should().Equal(_done);
        (await some.Map(async () => { await Task.Yield(); log.Add("3"); })).Should().Equal(_done);
        (await some.Map(async v => { await Task.Yield(); log.Add(v + "4"); })).Should().Equal(_done);
        (await task.Map(() => { log.Add("5"); })).Should().Equal(_done);
        (await task.Map(v => { log.Add(v + "6"); })).Should().Equal(_done);
        (await task.Map(async () => { await Task.Yield(); log.Add("7"); })).Should().Equal(_done);
        (await task.Map(async v => { await Task.Yield(); log.Add(v + "8"); })).Should().Equal(_done);

        log.Should().Equal("1", "a2", "3", "a4", "5", "a6", "7", "a8");
    }

    [Fact]
    public async Task Actions_do_not_run_on_None()
    {
        var none = Maybe.None<string>();
        void Fail() => throw new InvalidOperationException();

        none.Map(() => { Fail(); }).IsNone.Should().BeTrue();
        none.Map(_ => { Fail(); }).IsNone.Should().BeTrue();
        (await none.Map(async () => { await Task.Yield(); Fail(); })).IsNone.Should().BeTrue();
        (await none.Map(async _ => { await Task.Yield(); Fail(); })).IsNone.Should().BeTrue();
    }

    [Fact]
    public async Task Null_of_a_nullable_value_type_becomes_None()
    {
        var some = Maybe.Some("a");

        some.Map(_ => (int?)null).IsNone.Should().BeTrue();
        some.Map(() => (int?)null).IsNone.Should().BeTrue();
        (await some.Map(_ => Task.FromResult((int?)null))).IsNone.Should().BeTrue();
        (await Task.FromResult(some).Map(_ => (int?)null)).IsNone.Should().BeTrue();
        Maybe.From((int?)null).IsNone.Should().BeTrue();
        new int?[] { null, 1 }.ToMaybe().IsNone.Should().BeTrue();
        new[] { some }.MapEach(_ => (int?)null).Should().Equal(Maybe.None<int>());
        FluentActions.Invoking(() => Maybe.Some((int?)null)).Should().Throw<ArgumentNullException>();
    }
}
