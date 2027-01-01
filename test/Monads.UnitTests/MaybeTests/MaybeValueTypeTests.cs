namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeValueTypeTests
{
    [Fact]
    public void None_of_a_value_type_is_None()
    {
        Maybe.None<int>().IsNone.Should().BeTrue();
        Maybe.None<int>().IsSome.Should().BeFalse();
        default(Maybe<int>).IsNone.Should().BeTrue();
    }

    [Fact]
    public void Default_value_is_Some()
    {
        Maybe.Some(0).IsSome.Should().BeTrue();
        new Maybe<bool>(false).IsSome.Should().BeTrue();
    }

    [Fact]
    public void Default_value_differs_from_None()
    {
        (Maybe.Some(0) == Maybe.None<int>()).Should().BeFalse();
        (Maybe.None<int>() == Maybe.Some(0)).Should().BeFalse();
        (Maybe.None<int>() == default).Should().BeTrue();
    }

    [Fact]
    public async Task GetValue_of_None_returns_the_fallback()
    {
        Maybe.None<int>().GetValue(7).Should().Be(7);
        Maybe.None<int>().GetValue(() => 7).Should().Be(7);
        (await Maybe.None<int>().GetValue(() => Task.FromResult(7))).Should().Be(7);
        Maybe.Some(0).GetValue(7).Should().Be(0);
    }

    [Fact]
    public void GetValueOrThrow_of_None_throws()
        => Maybe.None<int>().Invoking(m => m.GetValueOrThrow()).Should().Throw<MaybeNoneException>();

    [Fact]
    public void Match_of_None_takes_the_none_branch()
        => Maybe.None<int>().Match(_ => "some", "none").Should().Be("none");

    [Fact]
    public void None_enumerates_nothing() => Maybe.None<int>().Should().BeEmpty();

    [Fact]
    public void None_ToString() => Maybe.None<int>().ToString().Should().Be("None<Int32>()");

    [Fact]
    public void Copy_keeps_the_state()
    {
        new Maybe<int>(Maybe.None<int>()).IsNone.Should().BeTrue();
        new Maybe<int>(Maybe.Some(0)).IsSome.Should().BeTrue();
    }
}
