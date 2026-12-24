namespace Bogoware.Monads.UnitTests.ResultTests;

public class ResultToStringTests
{
    [Fact]
    public void Success_toString()
    {
        var value = Result.Success("Hello");
        value.ToString().Should().Be("Success(Hello)");
    }

    [Fact]
    public void Failure_toString()
    {
        var value = Result.Failure<string>("oops");
        value.ToString().Should().Be("Failure<String>(oops)");
    }

    [Fact]
    public void Failure_RuntimeError_toString()
    {
        var value = Result.Failure<string>(new RuntimeError(new InvalidOperationException("something broke")));
        value.ToString().Should().Be("Failure<String>(something broke)");
    }

    [Fact]
    public void Success_Unit_toString()
    {
        var value = Result.Unit;
        value.ToString().Should().Be("Success(Unit)");
    }

    [Fact]
    public void Uninitialized_toString()
    {
        var value = default(Result<string>);
        value.ToString().Should().Be("Uninitialized<String>()");
    }

    [Fact]
    public void Uninitialized_generic_type_toString()
    {
        var value = new Result<List<int>>[1];
        value[0].ToString().Should().Be("Uninitialized<List<Int32>>()");
    }

    [Fact]
    public void Uninitialized_in_interpolated_string()
    {
        var value = default(Result<Unit>);
        $"{value}".Should().Be("Uninitialized<Unit>()");
    }
}
