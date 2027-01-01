namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeValueTests
{
    [Fact]
    public void Some_returns_itsValue()
        => Maybe.Some(new Value(666)).GetValueOrThrow().Should().Be(new Value(666));

    [Fact]
    public void None_throws()
        => Maybe.None<Value>().Invoking(m => m.GetValueOrThrow()).Should().Throw<MaybeNoneException>()
            .WithMessage("The Maybe is None");

    [Fact]
    public void None_of_a_value_type_throws()
        => Maybe.None<Guid>().Invoking(m => m.GetValueOrThrow()).Should().Throw<MaybeNoneException>();
}
