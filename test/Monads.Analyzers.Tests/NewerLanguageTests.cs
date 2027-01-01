namespace Bogoware.Monads.Analyzers.Tests;

/// <summary>What C# 14 does with the forms of C# 15. The tests use the compiler of the .NET 10 SDK.</summary>
public class NewerLanguageTests
{
    private static async Task<IEnumerable<string>> Rules(string statement, bool compiles)
    {
        var project = Code.Project(Code.WithStatement(statement));
        (await Code.Errors(project)).Any().Should().Be(!compiles);
        return (await Code.Diagnostics(project)).Select(d => d.Id);
    }

    [Theory]
    // False in C# 14, and true in C# 15 when that is what the union holds
    [InlineData("var x = result is int;")]
    [InlineData("var x = result is Error;")]
    [InlineData("var x = result is LogicError;")]
    [InlineData("var x = maybe is string;")]
    [InlineData("var x = maybe is None;")]
    [InlineData("var x = !(maybe is None);")]
    [InlineData("var x = results.Count(r => r is Error);")]
    [InlineData("var x = results[0] is IDisposable;")]
    [InlineData("Result<int>? nullable = result; var x = nullable is int;")]
    [InlineData("Result<object> any = new object(); var x = any is string;")]
    [InlineData("Result<Maybe<int>> nested = Maybe.Some(1); var x = nested is Maybe<int>;")]
    [InlineData("System.Linq.Expressions.Expression<Func<Result<int>, bool>> x = r => r is Error;")]
    // The same with a type parameter, and without a warning of the compiler
    [InlineData("static bool Is<T>(Result<T> r) where T : notnull => r is T;")]
    [InlineData("static bool Is<T>(Result<T> r) where T : notnull => r is T value;")]
    [InlineData("static bool Is<T>(Result<T> r) where T : notnull => r is not T;")]
    [InlineData("static bool Is<T>(Maybe<T> r) where T : class => r is T { };")]
    [InlineData("static bool Is<T>(Result<T> r) where T : notnull => (r, 1) is (T value, 1);")]
    [InlineData("static int Is<T>(Result<T> r) where T : notnull => r switch { T => 1, _ => 2 };")]
    [InlineData("static int Is<T>(Result<T> r) where T : notnull { switch (r) { case T value: return 1; default: return 2; } }")]
    // True in C# 14, and false or an error in C# 15
    [InlineData("var x = result is IResult;")]
    [InlineData("var x = result is IResult r && r.IsSuccess;")]
    [InlineData("var x = result is IResult { IsSuccess: true };")]
    [InlineData("var x = maybe is ValueType;")]
    [InlineData("var x = result is IEquatable<Result<int>>;")]
    [InlineData("var x = result is Result<int>;")]
    [InlineData("var x = result is Result<int> r;")]
    public async Task Test_that_compiles_and_gives_another_answer_is_reported(string statement)
        => (await Rules(statement, compiles: true)).Should().Equal(NewerLanguageAnalyzer.ID);

    [Theory]
    [InlineData("var x = result switch { int value => 1, Error error => 2 };")]
    [InlineData("var x = maybe switch { string value => 1, None => 2 };")]
    [InlineData("switch (result) { case int value: break; case Error: break; }")]
    [InlineData("switch (result) { case 20: break; }")]
    [InlineData("var x = result is int value;")]
    [InlineData("var x = result is not Error;")]
    [InlineData("var x = result is int or Error;")]
    [InlineData("var x = result is 20;")]
    [InlineData("var x = result is > 5;")]
    [InlineData("var x = maybe is \"ada\";")]
    [InlineData("var x = maybe is null;")]
    [InlineData("var x = maybe is not null;")]
    [InlineData("var x = (result, maybe) is (int, string);")]
    [InlineData("var x = new { R = result } is { R: int };")]
    [InlineData("var x = new[] { result } is [int];")]
    [InlineData("AggregateError x = [with(\"message\"), new LogicError(\"a\")];")]
    public async Task Form_that_does_not_compile_is_explained(string statement)
        => (await Rules(statement, compiles: false)).Should().Equal(NewerLanguageAnalyzer.ID);

    [Theory]
    [InlineData("var x = result is { IsSuccess: true };")]
    [InlineData("var x = new { R = result, M = maybe } is { R: { IsFailure: true }, M: { IsNone: true } };")]
    [InlineData("var x = result switch { { IsSuccess: true } => 1, _ => 2 };")]
    [InlineData("switch (result) { case { IsSuccess: true }: break; default: break; }")]
    [InlineData("var x = result is var r && r.IsSuccess;")]
    [InlineData("var x = result is object;")]
    [InlineData("Result<int>? nullable = result; var x = nullable is { } r && r.IsSuccess;")]
    [InlineData("Result<int>? nullable = result; var x = nullable is null;")]
    [InlineData("Result<int>? nullable = result; var x = nullable is not null;")]
    [InlineData("Result<int>? nullable = result; var x = nullable switch { null => 1, { IsSuccess: true } => 2, _ => 3 };")]
    [InlineData("Result<int>? nullable = result; switch (nullable) { case null: break; default: break; }")]
    [InlineData("var x = new { M = (Maybe<string>?)maybe } is { M: null };")]
    [InlineData("var x = (object)result is int;")]
    [InlineData("var x = result.GetErrorOrThrow() is LogicError;")]
    [InlineData("var x = result.Match(value => (object)value, e => e) switch { int => 1, Error => 2, _ => 3 };")]
    [InlineData("var x = resultTask is Task<Result<int>>;")]
    [InlineData("var x = new { R = result } switch { { R: var r } when r.IsSuccess => 1, _ => result.Match(v => v, _ => 0) };")]
    [InlineData("AggregateError x = [new LogicError(\"a\")];")]
    [InlineData("AggregateError x = AggregateError.Create(\"message\", [new LogicError(\"a\")]);")]
    public async Task Form_that_is_the_same_in_both_is_not_reported(string statement)
        => (await Rules(statement, compiles: true)).Should().BeEmpty();

    [Theory]
    [InlineData("LogicError => 1, RuntimeError => 2, AggregateError => 3", true)]
    [InlineData("LogicError e => 1, RuntimeError { } => 2, AggregateError => 3", true)]
    [InlineData("LogicError { Message: \"a\" } => 0, LogicError or RuntimeError => 1, AggregateError => 3", true)]
    [InlineData("LogicError => 1, RuntimeError => 2", false)]
    [InlineData("LogicError { Message: \"a\" } => 1, RuntimeError => 2, AggregateError => 3", false)]
    [InlineData("LogicError e when e.Message == \"a\" => 1, RuntimeError => 2, AggregateError => 3", false)]
    public async Task Switch_on_the_three_kinds_of_error_needs_no_default(string arms, bool complete)
    {
        var project = Code.Project(Code.WithStatement($"var x = result.GetErrorOrThrow() switch {{ {arms} }};"));

        (await Code.IncompleteSwitches(project)).Should().Equal(complete ? [] : ["CS8509"]);
    }
}
