namespace Bogoware.Monads.UnitTests.ResultTests;

public class ResultEqualityTests
{
    [Fact]
    public void Success_are_equals()
    {
        var success = Result.Success("Hello");
        var other = Result.Success("Hello");

        success.Equals(other).Should().BeTrue();
        success.GetHashCode().Should().Be(other.GetHashCode());
    }

    [Fact]
    public void Success_arent_equals()
    {
        var success = Result.Success("Hello");
        var other = Result.Success("World");

        success.Equals(other).Should().BeFalse();
    }

    [Fact]
    public void Failure_are_equals()
    {
        var failure = Result.Failure<Value>(new LogicError("Error"));
        Result<Value> other = new LogicError("Error");

        failure.Equals(other).Should().BeTrue();
        failure.GetHashCode().Should().Be(other.GetHashCode());
    }

    [Fact]
    public void Failure_arent_equals()
    {
        var failure = Result.Failure<Value>(new LogicError("Error"));
        Result<Value> other = new LogicError("Another error");

        failure.Equals(other).Should().BeFalse();
    }

    [Fact]
    public void Success_with_the_default_value_differs_from_an_uninitialized_result()
    {
        (Result.Success(0) == default).Should().BeFalse();
        (Result.Success<string>(null!) == default).Should().BeFalse();
        (default(Result<int>) == default).Should().BeTrue();
    }
}
