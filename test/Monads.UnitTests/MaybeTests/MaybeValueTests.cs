namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeValueTests
{
    [Fact]
    public void Some_returns_itsValue()
    {
        var some = Maybe.Some(new Value(666));
        var value = some.Value;

        value.Should().Be(new Value(666));
    }
    
    [Fact]
    public void None_throws()
        => Maybe.None<Value>().Invoking(m => m.Value).Should().Throw<MaybeNoneException>();

    [Fact]
    public void None_of_a_value_type_throws()
        => Maybe.None<Guid>().Invoking(m => m.Value).Should().Throw<MaybeNoneException>();

    [Fact]
    public void Exception_says_that_the_Maybe_is_None()
        => Maybe.None<Value>().Invoking(m => m.GetValueOrThrow()).Should().Throw<MaybeNoneException>()
            .WithMessage("The Maybe is None");
}
