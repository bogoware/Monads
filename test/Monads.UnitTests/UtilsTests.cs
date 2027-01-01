namespace Bogoware.Monads.UnitTests;

public class UtilsTests
{
    private class Outer<T>
    {
        public class Inner;
        public class GenericInner<TInner>;
    }

    [Fact]
    public void Unit_differs_from_null()
    {
        Unit? none = null;
        (Unit.Instance == none).Should().BeFalse();
        (none == Unit.Instance).Should().BeFalse();
        (Unit.Instance != none).Should().BeTrue();
        (none == null).Should().BeTrue();
    }

    [Fact]
    public void ToString_supports_nested_types_and_arrays()
    {
        Maybe.None<Outer<int>.Inner>().ToString().Should().Be("None<Inner>()");
        Maybe.None<Outer<int>.GenericInner<string>>().ToString().Should().Be("None<GenericInner<String>>()");
        Maybe.None<List<int>[]>().ToString().Should().Be("None<List<Int32>[]>()");
        Maybe.None<List<int>[,]>().ToString().Should().Be("None<List<Int32>[,]>()");
        Maybe.None<string[][]>().ToString().Should().Be("None<String[][]>()");
        Result.Failure<Outer<int>.Inner>("x").ToString().Should().Be("Failure<Inner>(x)");
    }
}
