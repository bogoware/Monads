namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeLinqTests
{
    [Fact]
    public void Select_value_from_Some()
    {
        var sut = Maybe.Some(new Value(1));
        var values =
            from v in sut
            select v.Val;

        values.Should().Be(Maybe.Some(1));
    }

    [Fact]
    public void Select_value_from_None()
    {
        var sut = Maybe.None<Value>();
        var values =
            from v in sut
            select v.Val;

        values.Should().Be(Maybe.None<int>());
    }

    [Fact]
    public void Where_satisfied_returns_Some()
    {
        var sut = Maybe.Some(new Value(1));
        var values =
            from v in sut
            where v.Val == 1
            select v.Val;

        values.Should().Be(Maybe.Some(1));
    }

    [Fact]
    public void Where_notSatisfied_returns_None()
    {
        var sut = Maybe.Some(new Value(1));
        var values =
            from v in sut
            where v.Val == 0
            select v.Val;

        values.Should().Be(Maybe.None<int>());
    }

    [Fact]
    public void WhereNot_satisfied_returns_Some()
    {
        var sut = Maybe.Some(new Value(1));
        var values =
            from v in sut
            where v.Val != 0
            select v.Val;

        values.Should().Be(Maybe.Some(1));
    }

    [Fact]
    public void WhereNot_notSatisfied_returns_None()
    {
        var sut = Maybe.Some(new Value(1));
        var values =
            from v in sut
            where v.Val != 1
            select v.Val;

        values.Should().Be(Maybe.None<int>());
    }

    [Fact]
    public void Aggregate_values()
    {
        var maybes = new List<Maybe<Value>>
        {
            Maybe.Some(new Value(1)),
            Maybe.Some(new Value(2)),
            Maybe<Value>.None,
            Maybe.Some(new Value(3)),
            Maybe.Some(new Value(4)),
        };

        var values =
            from value in maybes.SelectValues()
            where value.Val % 2 == 0
            select value.Val;
        values.Sum().Should().Be(6);

        maybes.Where(v => v.Val % 2 == 0).SelectValues().Sum(v => v.Val).Should().Be(6);
    }

    [Fact]
    public void Two_sources_give_Some_only_when_both_are()
    {
        var sum = from a in Maybe.Some(1) from b in Maybe.Some(2) select a + b;
        var none = from a in Maybe.Some(1) from b in Maybe.None<int>() select a + b;

        sum.Should().Be(Maybe.Some(3));
        none.Should().Be(Maybe.None<int>());
    }
}
