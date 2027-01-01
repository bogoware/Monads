namespace Bogoware.Monads.UnitTests.MaybeTests;

public class MaybeExtensionsTests
{

    [Fact]
    public void NonEmptyEnumerable_produces_a_Some()
    {
        List<Value> values = new() { new(1), new(2) };
        var result = values.ToMaybe();
        result.IsSome.Should().BeTrue();
        result.GetValue(new Value(0)).Should().Be(new Value(1));
    }

    [Fact]
    public void EmptyEnumerable_produces_a_None()
    {
        // ReSharper disable once CollectionNeverUpdated.Local
        List<Value> values = new();
        var result = values.ToMaybe();
        result.IsNone.Should().BeTrue();
    }

    [Fact]
    public void SomeIf_satisfied_produces_a_Some()
    {
        var value = new Value(0);
        var outcome = value.SomeIf(v => v.Val == 0);
        outcome.Equals(Maybe.Some(new Value(0))).Should().BeTrue();
    }

    [Fact]
    public void SomeIf_notSatisfied_produces_a_None()
    {
        var value = new Value(0);
        var outcome = value.SomeIf(v => v.Val == 1);
        outcome.Equals(Maybe.None<Value>()).Should().BeTrue();
    }

    [Fact]
    public void SomeUnless_satisfied_produces_a_Some()
    {
        var value = new Value(0);
        var outcome = value.SomeUnless(v => v.Val == 1);
        outcome.Equals(Maybe.Some(new Value(0))).Should().BeTrue();
    }

    [Fact]
    public void SomeUnless_notSatisfied_produces_a_None()
    {
        var value = new Value(0);
        var outcome = value.SomeUnless(v => v.Val == 0);
        outcome.Equals(Maybe.None<Value>()).Should().BeTrue();
    }

    [Fact]
    public void ToMaybe_reads_the_sequence_once()
    {
        var reads = 0;
        IEnumerable<Value> Source()
        {
            reads++;
            yield return new(reads);
        }

        Source().ToMaybe().Should().Be(Maybe.Some(new Value(1)));
        reads.Should().Be(1);
    }

    [Fact]
    public void ToMaybe_of_a_sequence_that_starts_with_null_is_None()
        => new Value[] { null!, new(1) }.ToMaybe().IsNone.Should().BeTrue();
}
