namespace Bogoware.Monads.UnitTests;

public class UnionTests
{
    private static string Describe(Result<int> result) => result switch
    {
        > 100 => "large",
        int value => $"value {value}",
        LogicError error => $"logic {error.Message}",
        RuntimeError error => $"runtime {error.Exception.Message}",
        AggregateError error => $"{error.Errors.Count} errors"
    };

    private static string Describe(Maybe<string> maybe) => maybe switch
    {
        string value => $"value {value.ToUpperInvariant()}",
        None => "none"
    };

    public static TheoryData<Result<int>, string> Results => new()
    {
        { 5, "value 5" },
        { 0, "value 0" },
        { 101, "large" },
        { new LogicError("no"), "logic no" },
        { new RuntimeError(new InvalidOperationException("down")), "runtime down" },
        { new AggregateError(new LogicError("a"), new LogicError("b")), "2 errors" },
        { default, "logic The Result is not initialized" }
    };

    [Theory]
    [MemberData(nameof(Results))]
    public void Result_matches_its_value_or_its_error(Result<int> result, string expected)
        => Describe(result).Should().Be(expected);

    [Fact]
    public void Maybe_matches_its_value_or_None()
    {
        Describe("a").Should().Be("value A");
        Describe(None.Instance).Should().Be("none");
        Describe(default(Maybe<string>)).Should().Be("none");
        Describe((string?)null).Should().Be("none");
    }

    [Fact]
    public void Matching_a_value_type_does_not_allocate()
    {
        Result<int> success = 5, failure = new LogicError("no");
        Maybe<int> some = 3, none = None.Instance;
        var sum = 0;

        Match();
        var before = GC.GetAllocatedBytesForCurrentThread();
        Match();
        var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        allocated.Should().Be(0);
        sum.Should().Be(2 * (5 + 100 + 3 + 1000));

        void Match()
        {
            sum += success switch { int value => value, Error => 0 };
            sum += failure switch { int value => value, Error => 100 };
            sum += some switch { int value => value, None => 0 };
            sum += none switch { int value => value, None => 1000 };
        }
    }

    [Fact]
    public void Success_is_never_null()
    {
        string? missing = null;

        FluentActions.Invoking(() => Result.Success(missing)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Result.From(missing)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => { Result<string?> _ = missing; }).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => Result.Success(1).Map(_ => missing)).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Failure_needs_an_error()
    {
        FluentActions.Invoking(() => Result.Failure<int>((Error)null!)).Should().Throw<ArgumentNullException>();
        FluentActions.Invoking(() => { Result<int> _ = (Error)null!; }).Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AggregateError_is_a_collection_expression()
    {
        Error first = new LogicError("a"), second = new LogicError("b");

        AggregateError named = [with("Invalid order"), first, second];
        AggregateError unnamed = [first, .. new[] { second }];

        named.Message.Should().Be("Invalid order");
        named.Errors.Should().Equal(first, second);
        unnamed.Message.Should().Be("Multiple errors occurred");
        unnamed.Errors.Should().Equal(first, second);
        AggregateError.Create("Invalid order", [first, second]).Errors.Should().Equal(first, second);
    }

    [Fact]
    public void AggregateError_inside_another_stays_one_error()
    {
        AggregateError inner = [new LogicError("a"), new LogicError("b")];

        new AggregateError(inner).Errors.Should().Equal(inner);
        new AggregateError("outer", inner).Errors.Should().Equal(inner);
    }

    [Fact]
    public async Task Null_from_an_executed_function_is_a_failure()
    {
        string? missing = null;

        Result.Try(() => missing).GetErrorOrThrow().Should().BeOfType<RuntimeError>();
        (await Result.Try(() => Task.FromResult(missing))).GetErrorOrThrow().Should().BeOfType<RuntimeError>();
        (await Result.Try(() => ValueTask.FromResult(missing))).GetErrorOrThrow().Should().BeOfType<RuntimeError>();
    }

    [Fact]
    public void Errors_of_an_AggregateError_cannot_be_changed()
    {
        AggregateError error = [new LogicError("a")];

        error.Errors.Should().NotBeAssignableTo<List<Error>>();
        error.Errors.Should().NotBeAssignableTo<Error[]>();
    }
}
