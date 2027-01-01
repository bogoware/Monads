using Microsoft.CodeAnalysis.CSharp;

namespace Bogoware.Monads.UnitTests.ApiBindingTests;

/// <summary>
/// Pins what the calls of a user bind to: a wrong overload compiles and gives a wrong result with no error.
/// Every call is checked with the default C# of the running framework, and with the latest C#.
/// </summary>
public class ApiBindingTests
{
    private const string AMBIGUOUS = "CS0121";

    private static readonly LanguageVersion _defaultLanguageVersion =
        Environment.Version.Major >= 11 ? LanguageVersion.CSharp15 : LanguageVersion.CSharp14;

    [Theory]
    // LINQ on ordinary sequences is left alone
    [InlineData("list.Where(_ => true)", "IEnumerable<string>")]
    [InlineData("""list.Where(x => x.Equals("a"))""", "IEnumerable<string>")]
    [InlineData("""array.Where(x => x.Equals("a"))""", "IEnumerable<string>")]
    [InlineData("""sequence.Where(x => x.Equals("a"))""", "IEnumerable<string>")]
    [InlineData("maybes.WhereNot(x => x.Equals(\"a\"))", "IEnumerable<Maybe<string>>")]
    // Conditions on a single value
    [InlineData("nullableString.SomeIf(x => x.Length > 0)", "Maybe<string>")]
    [InlineData("nullableString.SomeUnless(x => x.Length > 0)", "Maybe<string>")]
    [InlineData("nullableInt.SomeIf(x => x > 0)", "Maybe<int>")]
    [InlineData("nullableInt.SomeUnless(x => x > 0)", "Maybe<int>")]
    [InlineData("42.SomeIf(x => x > 0)", "Maybe<int>")]
    [InlineData("42.SomeUnless(x => x > 0)", "Maybe<int>")]
    // Creation
    [InlineData("Maybe.From(5)", "Maybe<int>")]
    [InlineData("Maybe.From(nullableInt)", "Maybe<int>")]
    [InlineData("Maybe.From(nullableString)", "Maybe<string>")]
    [InlineData("Maybe.From(maybe)", "Maybe<string>")]
    [InlineData("Maybe.Some(5)", "Maybe<int>")]
    [InlineData("Maybe.Some(nullableInt)", "Maybe<int>")]
    [InlineData("Maybe.Some(maybe)", "Maybe<string>")]
    [InlineData("Maybe.Some<Animal>(new Dog())", "Maybe<Animal>")]
    [InlineData("ints.ToMaybe()", "Maybe<int>")]
    [InlineData("nullableInts.ToMaybe()", "Maybe<int>")]
    [InlineData("list.ToMaybe()", "Maybe<string>")]
    // Maybe.Map
    [InlineData("""maybe.Map(s => s + "!")""", "Maybe<string>")]
    [InlineData("maybe.Map(s => s.Length)", "Maybe<int>")]
    [InlineData("maybe.Map(s => (int?)s.Length)", "Maybe<int>")]
    [InlineData("maybe.Map((string s) => s.Length)", "Maybe<int>")]
    [InlineData("maybe.Map(Length)", "Maybe<int>")]
    [InlineData("maybe.Map(NullableLength)", "Maybe<int>")]
    [InlineData("maybe.Map(Overloaded)", "Maybe<string>")]
    [InlineData("maybe.Map(() => 5)", "Maybe<int>")]
    [InlineData("maybe.Map(() => (int?)5)", "Maybe<int>")]
    [InlineData("maybe.Map(5)", "Maybe<int>")]
    [InlineData("maybe.Map(nullableInt)", "Maybe<int>")]
    [InlineData("maybe.Map(\"x\")", "Maybe<string>")]
    [InlineData("maybe.Map(() => { })", "Maybe<Unit>")]
    [InlineData("maybe.Map(s => { })", "Maybe<Unit>")]
    [InlineData("maybe.Map(async () => { await Task.Yield(); })", "Task<Maybe<Unit>>")]
    [InlineData("maybe.Map(async s => { await Task.Yield(); })", "Task<Maybe<Unit>>")]
    [InlineData("maybe.Map(async s => { await Task.Yield(); return s; })", "Task<Maybe<string>>")]
    [InlineData("maybe.Map(async s => { await Task.Yield(); return s.Length; })", "Task<Maybe<int>>")]
    [InlineData("maybe.Map(async s => { await Task.Yield(); return (int?)s.Length; })", "Task<Maybe<int>>")]
    [InlineData("maybe.Map(async () => { await Task.Yield(); return 5; })", "Task<Maybe<int>>")]
    [InlineData("maybe.Map(async () => { await Task.Yield(); return (int?)5; })", "Task<Maybe<int>>")]
    [InlineData("maybeTask.Map(s => s.Length)", "Task<Maybe<int>>")]
    [InlineData("maybeTask.Map(s => (int?)s.Length)", "Task<Maybe<int>>")]
    [InlineData("maybeTask.Map(s => { })", "Task<Maybe<Unit>>")]
    [InlineData("maybeTask.Map(() => { })", "Task<Maybe<Unit>>")]
    [InlineData("maybeTask.Map(async s => { await Task.Yield(); return (int?)s.Length; })", "Task<Maybe<int>>")]
    [InlineData("maybes.MapEach(s => s.Length)", "IEnumerable<Maybe<int>>")]
    [InlineData("maybes.MapEach(s => (int?)s.Length)", "IEnumerable<Maybe<int>>")]
    // Other operations on value types
    [InlineData("new List<Maybe<int>>().Where((Maybe<int> m) => m == Maybe.Some(1))", "IEnumerable<Maybe<int>>")]
    [InlineData("maybe.Bind(s => Maybe.Some(s.Length))", "Maybe<int>")]
    [InlineData("maybeInt.OnSome(() => { })", "Maybe<int>")]
    [InlineData("maybeInt.OnNone(() => { })", "Maybe<int>")]
    [InlineData("maybeInt.WithDefault(3)", "Maybe<int>")]
    [InlineData("maybeInt.Satisfy(x => x > 0)", "bool")]
    [InlineData("maybeInt.MapToResult()", "Result<int>")]
    [InlineData("maybeInt.Match(x => x + 1, 0)", "int")]
    [InlineData("maybeDog.OfType<Animal>()", "Maybe<Animal>")]
    // Result.Map runs the functions it is given
    [InlineData("result.Map(() => { })", "Result<Unit>")]
    [InlineData("result.Map(() => 5)", "Result<int>")]
    [InlineData("""result.Map(() => Length("a"))""", "Result<int>")]
    [InlineData("result.Map(5)", "Result<int>")]
    [InlineData("result.Map(x => { })", "Result<Unit>")]
    [InlineData("result.Map(async () => { await Task.Yield(); })", "Task<Result<Unit>>")]
    [InlineData("result.Map(async () => { await Task.Yield(); return 5; })", "Task<Result<int>>")]
    [InlineData("resultTask.Map(() => { })", "Task<Result<Unit>>")]
    [InlineData("resultTask.Map(async () => { await Task.Yield(); })", "Task<Result<Unit>>")]
    [InlineData("resultTask.Map(x => x)", "Task<Result<int>>")]
    // Operations on Task<Result<T>> have the name of their synchronous version
    [InlineData("resultTask.MapError(NewError())", "Task<Result<int>>")]
    [InlineData("resultTask.MapError(() => NewError())", "Task<Result<int>>")]
    [InlineData("resultTask.MapError(e => new LogicError(e.Message))", "Task<Result<int>>")]
    [InlineData("resultTask.MapError(async () => { await Task.Yield(); return NewError(); })", "Task<Result<int>>")]
    [InlineData("resultTask.MapError(async e => { await Task.Yield(); return NewError(); })", "Task<Result<int>>")]
    [InlineData("resultTask.Ensure(async x => { await Task.Yield(); return true; }, NewError())", "Task<Result<int>>")]
    // Asynchronous streams
    [InlineData("stream.Where(s => s.Length > 0)", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.Where((string _) => true)", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.Where(async s => { await Task.Yield(); return s.Length > 0; })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.Where(async (s, token) => { await Task.Delay(1, token); return s.Length > 0; })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.WhereNot(_ => false)", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.WhereNot(s => s.Equals(\"a\"))", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.WhereNot(async s => { await Task.Yield(); return false; })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.WhereNot(async (s, token) => { await Task.Delay(1, token); return false; })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.SelectValues()", "IAsyncEnumerable<string>")]
    [InlineData("stream.MapEach(s => s + \"!\")", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.MapEach(s => s.Length)", "IAsyncEnumerable<Maybe<int>>")]
    [InlineData("stream.MapEach(s => (int?)s.Length)", "IAsyncEnumerable<Maybe<int>>")]
    [InlineData("stream.MapEach(Length)", "IAsyncEnumerable<Maybe<int>>")]
    [InlineData("stream.MapEach(async s => { await Task.Yield(); return s; })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.MapEach(async s => { await Task.Yield(); return (int?)s.Length; })", "IAsyncEnumerable<Maybe<int>>")]
    [InlineData("stream.MapEach(async (s, token) => { await Task.Delay(1, token); return s; })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.MapEach(async (s, token) => { await Task.Delay(1, token); return (int?)s.Length; })", "IAsyncEnumerable<Maybe<int>>")]
    [InlineData("stream.BindEach(s => Maybe.Some(s.Length))", "IAsyncEnumerable<Maybe<int>>")]
    [InlineData("stream.BindEach(async s => { await Task.Yield(); return Maybe.Some(s); })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.BindEach(async (s, token) => { await Task.Delay(1, token); return Maybe.Some(s); })", "IAsyncEnumerable<Maybe<string>>")]
    [InlineData("stream.MatchEach(s => s.Length, 0)", "IAsyncEnumerable<int>")]
    [InlineData("stream.MatchEach(async s => { await Task.Yield(); return s.Length; }, 0)", "IAsyncEnumerable<int>")]
    [InlineData("stream.MatchEach(async (s, token) => { await Task.Delay(1, token); return s.Length; }, 0)", "IAsyncEnumerable<int>")]
    [InlineData("stream.AllSome()", "Task<bool>")]
    [InlineData("stream.AllSome<string>()", "Task<bool>")]
    [InlineData("interfaceStream.AnyNone()", "Task<bool>")]
    public void Call_binds_to(string call, string type) => ShouldBind(call, type);

    [Theory]
    // LINQ matches these too: an error is better than a silent choice
    [InlineData("maybes.Where(_ => true)")]
    [InlineData("""maybes.Where(x => x != "a")""")]
    public void Call_is_ambiguous(string call) => ShouldBind(call, AMBIGUOUS);

    [Theory]
    [InlineData("stream.Where(_ => true)")]
    [InlineData("stream.Where(s => s != \"a\")")]
    public void Filter_of_a_stream_that_LINQ_matches_too_is_never_a_silent_choice(string call)
        => ShouldBind(call, AMBIGUOUS);

    [Fact]
    public void Maybe_does_not_expose_its_value_as_a_property() => ShouldBind("maybe.Value", "CS1061");

    [Theory]
    [InlineData("maybe.IfSome(() => { })")]
    [InlineData("maybe.IfNone(() => { })")]
    [InlineData("result.IfSuccess(() => { })")]
    [InlineData("result.IfFailure(() => { })")]
    public void Old_name_of_a_side_effect_is_gone(string call) => ShouldBind(call, "CS1061");

    [Theory]
    [InlineData("maybe.OnSome(() => { })", "Maybe<string>")]
    [InlineData("maybe.OnSome(s => { })", "Maybe<string>")]
    [InlineData("maybe.OnSome(async s => { await Task.Yield(); })", "Task<Maybe<string>>")]
    [InlineData("maybe.OnNone(() => { })", "Maybe<string>")]
    [InlineData("maybeTask.OnSome(s => { })", "Task<Maybe<string>>")]
    [InlineData("maybeTask.OnNone(() => { })", "Task<Maybe<string>>")]
    [InlineData("result.OnSuccess(x => { })", "Result<int>")]
    [InlineData("result.OnSuccess(() => { })", "Result<int>")]
    [InlineData("result.OnSuccess(async x => { await Task.Yield(); })", "Task<Result<int>>")]
    [InlineData("result.OnFailure(e => { })", "Result<int>")]
    [InlineData("result.OnFailure(() => { })", "Result<int>")]
    [InlineData("resultTask.OnSuccess(x => { })", "Task<Result<int>>")]
    [InlineData("resultTask.OnFailure(async e => { await Task.Yield(); })", "Task<Result<int>>")]
    public void Side_effect_binds_to(string call, string type) => ShouldBind(call, type);

    [Theory]
    // In 11 these changed the error; without an error they would change the value instead
    [InlineData("resultTask.Map(() => MakeError())")]
    [InlineData("resultTask.Map(MakeError)")]
    [InlineData("resultTask.Map(() => MakeErrorAsync())")]
    public void Old_name_of_MapError_is_refused(string call) => ShouldBind(call, "CS0619");

    [Theory]
    [InlineData("result.Map(x => Twice(x))", "Task<Result<int>>")]
    [InlineData("result.Map(Twice)", "Task<Result<int>>")]
    [InlineData("result.Map(() => Twice(1))", "Task<Result<int>>")]
    [InlineData("result.Map(x => Save(x))", "Task<Result<Unit>>")]
    [InlineData("result.Map(Save)", "Task<Result<Unit>>")]
    [InlineData("result.Map(() => Save(1))", "Task<Result<Unit>>")]
    [InlineData("resultTask.Map(x => Twice(x))", "Task<Result<int>>")]
    [InlineData("resultTask.Map(() => Twice(1))", "Task<Result<int>>")]
    [InlineData("resultTask.Map(x => Save(x))", "Task<Result<Unit>>")]
    [InlineData("resultTask.Map(() => Save(1))", "Task<Result<Unit>>")]
    [InlineData("Result.Execute(() => Twice(1))", "Task<Result<int>>")]
    [InlineData("Result.Execute(() => Save(1))", "Task<Result<Unit>>")]
    [InlineData("result.Execute(() => Save(1))", "Task<Result<int>>")]
    [InlineData("result.Execute(r => SaveResult(r))", "Task<Result<int>>")]
    public void Function_that_returns_a_ValueTask_is_awaited(string call, string type) => ShouldBind(call, type);

    [Theory]
    [InlineData("result.Map(x => Task.FromResult(x))", "Task<Result<int>>")]
    [InlineData("result.Map(async x => { await Task.Yield(); })", "Task<Result<Unit>>")]
    [InlineData("result.Map(async x => await Twice(x))", "Task<Result<int>>")]
    [InlineData("result.Map<string>(x => x.ToString())", "Result<string>")]
    [InlineData("result.Map<string>(async x => { await Task.Yield(); return x.ToString(); })", "Task<Result<string>>")]
    [InlineData("resultTask.Map(async x => { await Task.Yield(); return x; })", "Task<Result<int>>")]
    [InlineData("resultTask.Map(async x => { await Task.Yield(); })", "Task<Result<Unit>>")]
    [InlineData("Result.Execute(() => 5)", "Result<int>")]
    [InlineData("Result.Execute(() => { })", "Result<Unit>")]
    [InlineData("Result.Execute(() => Task.FromResult(5))", "Task<Result<int>>")]
    [InlineData("Result.Execute(async () => { await Task.Yield(); })", "Task<Result<Unit>>")]
    [InlineData("Result.Execute(async () => { await Task.Yield(); return 5; })", "Task<Result<int>>")]
    [InlineData("result.Execute(() => { })", "Result<int>")]
    [InlineData("result.Execute(r => { })", "Result<int>")]
    [InlineData("result.Execute(async () => { await Task.Yield(); })", "Task<Result<int>>")]
    [InlineData("result.Execute(async r => { await Task.Yield(); })", "Task<Result<int>>")]
    [InlineData("resultTask.Execute(() => { })", "Task<Result<int>>")]
    [InlineData("resultTask.Execute(async () => { await Task.Yield(); })", "Task<Result<int>>")]
    [InlineData("resultTask.Execute(async r => { await Task.Yield(); })", "Task<Result<int>>")]
    public void Overloads_for_ValueTask_take_no_other_call(string call, string type) => ShouldBind(call, type);

    [Theory]
    [InlineData("stream.MapEach(Load)")]
    [InlineData("stream.MapEach(s => Load(s))")]
    [InlineData("stream.MapEach(LoadWithToken)")]
    [InlineData("stream.MapEach((s, token) => LoadWithToken(s, token))")]
    public void Asynchronous_function_that_never_gives_null_has_no_nullability_warning(string call)
    {
        ShouldBind(call, "IAsyncEnumerable<Maybe<string>>");
        SnippetBinder.NullabilityWarnings(call).Should().BeEmpty();
    }

    [Theory]
    [InlineData("result switch { int value => 1, Error => 2 }", true)]
    [InlineData("result switch { int value => 1, LogicError => 2, RuntimeError => 3, AggregateError => 4 }", true)]
    [InlineData("maybe switch { string value => 1, None => 2 }", true)]
    [InlineData("maybeInt switch { int value => 1, None => 2 }", true)]
    [InlineData("result switch { int value => 1 }", false)]
    [InlineData("result switch { int value => 1, LogicError => 2, RuntimeError => 3 }", false)]
    [InlineData("maybe switch { string value => 1 }", false)]
    public void Switch_that_forgets_a_case_has_a_warning(string call, bool exhaustive)
    {
        SnippetBinder.Bind(call, LanguageVersion.CSharp15).Should().Be("int");
        SnippetBinder.ExhaustivenessWarnings(call).Any().Should().Be(!exhaustive);
    }

    [Fact]
    public void Errors_of_an_application_extend_LogicError()
    {
        SnippetBinder.DeclarationErrors("class Mine() : LogicError(\"mine\");").Should().BeEmpty();
        SnippetBinder.DeclarationErrors("class Mine : Error { public override string Message => \"\"; }").Should().NotBeEmpty();
    }

    [Theory]
    [InlineData("result.Value")]
    [InlineData("result.Error")]
    public void Result_does_not_expose_its_content_as_a_property(string call) => ShouldBind(call, "CS1061");

    [Theory]
    [InlineData("(IEnumerable<int>)result")]
    [InlineData("(IEnumerable<string>)maybe")]
    public void Maybe_and_Result_are_not_sequences(string call) => ShouldBind(call, "CS0030");

    private static void ShouldBind(string call, string expected)
    {
        SnippetBinder.Bind(call, _defaultLanguageVersion).Should().Be(expected, "of {0} in the default C#", call);
        SnippetBinder.Bind(call, LanguageVersion.CSharp15).Should().Be(expected, "of {0} in C# 15", call);
    }
}
