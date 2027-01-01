namespace Bogoware.Monads.UnitTests.ResultTests;

public class ResultLinqTests
{
    [Fact]
    public void Select_value_from_Success()
    {
        var success1 = Result.Success(new Value(1));
        var success2 = Result.Success(new Value(1));
        var values =
            from value1 in success1
            from value2 in success2
            select value1.Val + value2.Val;

        values.Should().Be(Result.Success(2));
    }

    [Fact]
    public void Select_value_from_Failure()
    {
        var success = Result.Success(new Value(1));
        var failure = Result.Failure<Value>("something wet wrong");
        var values =
            from value1 in success
            from value2 in failure
            select value1.Val + value2.Val;

        values.GetErrorOrThrow().Message.Should().Be("something wet wrong");
    }

    [Fact]
    public void Aggregate_values()
    {
        var results = new List<Result<Value>>
        {
            Result.Success(new Value(1)),
            Result.Success(new Value(2)),
            Result.Failure<Value>("something went wrong"),
            Result.Success(new Value(3)),
            Result.Success(new Value(4)),
        };

        var values =
            from value in results.SelectValues()
            where value.Val % 2 == 0
            select value.Val;

        values.Sum().Should().Be(6);
    }
}
