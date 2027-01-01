namespace Bogoware.Monads.Analyzers.Tests;

public class RuleTests
{
    private static async Task<IEnumerable<string>> Rules(string statement)
    {
        var project = Code.Project(Code.WithStatement(statement));
        (await Code.Errors(project)).Should().BeEmpty("the code of the test has to compile");
        return (await Code.Diagnostics(project)).Select(d => d.Id);
    }

    [Theory]
    [InlineData("var x = results.MapEach(n => LoadAsync(n));")]
    [InlineData("var x = results.MapEach(async n => { await Task.Yield(); return n; });")]
    [InlineData("var x = maybes.MapEach(LoadAsync);")]
    [InlineData("var x = stream.MapEach(s => LoadValueAsync(s));")]
    [InlineData("var x = result.Map(LoadAsync(1));")]
    [InlineData("var x = maybeTask.Map(LoadAsync(1));")]
    [InlineData("var x = from s in maybe select LoadAsync(s);")]
    public async Task Task_inside_a_monad_is_reported(string statement) => (await Rules(statement)).Should().Equal(TaskNotAwaitedAnalyzer.ID);

    [Theory]
    [InlineData("var x = await result.Map(n => LoadAsync(n));")]
    [InlineData("var x = await result.Map(n => LoadValueAsync(n));")]
    [InlineData("var x = maybe.Map(LoadAsync);")]
    [InlineData("var x = results.MapEach(n => n + 1);")]
    [InlineData("var x = results.Select(n => LoadAsync(n));")]
    [InlineData("var x = Maybe.Some(LoadAsync(1)).Map(t => t.Id).Where(n => n > 0);")]
    [InlineData("var x = await Result.Try(() => LoadValueAsync(1));")]
    [InlineData("var x = stream.MapEach(s => LoadAsync(s));")]
    [InlineData("await Maybe.Some(LoadAsync(1)).OnSome(async t => Log(await t));")]
    [InlineData("var x = Maybe.Some(LoadAsync(1)).WithDefault(LoadAsync(2));")]
    public async Task Awaited_task_is_not_reported(string statement) => (await Rules(statement)).Should().BeEmpty();

    [Theory]
    [InlineData("Save();")]
    [InlineData("await SaveAsync();")]
    [InlineData("await SaveAsync().ConfigureAwait(false);")]
    [InlineData("await SaveValueAsync();")]
    [InlineData("result.Map(n => n + 1);")]
    [InlineData("Save().OnSuccess(n => Log(n));")]
    [InlineData("result.OnFailure(e => Log(e)).Bind(n => Save(n));")]
    [InlineData("maybe.OnSome(s => Save(s));")]
    [InlineData("maybe.OnSome(s => { Save(s); });")]
    [InlineData("var x = maybe.OnSome(s => SaveAsync(s));")]
    [InlineData("var x = maybe.OnSome(SaveAsync);")]
    [InlineData("var x = maybe.OnSome(async s => await SaveAsync(s));")]
    [InlineData("new List<int>().ForEach(n => Save(n));")]
    [InlineData("Task Handle(int n) => SaveAsync(n); await Handle(1);")]
    [InlineData("Func<int, Task> f = n => { if (n > 0) return SaveAsync(n); return Task.CompletedTask; };")]
    [InlineData("await Task.WhenAll(SaveAsync(1), SaveAsync(2));")]
    [InlineData("Save().OnEither(() => Log(1));")]
    [InlineData("new Service()?.Save(1);")]
    [InlineData("new Service()?.Save(1).OnSuccess(n => Log(n));")]
    [InlineData("""this?.ToString(); "a"?.Length.ToString(); Save(1);""")]
    public async Task Ignored_Result_is_reported(string statement) => (await Rules(statement)).Should().Equal(IgnoredResultAnalyzer.ID);

    [Theory]
    [InlineData("_ = Save();")]
    [InlineData("result = Save();")]
    [InlineData("var x = Save();")]
    [InlineData("Log(Save());")]
    [InlineData("Save().ThrowIfFailure();")]
    [InlineData("Save().Match(n => n, 0);")]
    [InlineData("Save().OnFailure(e => Log(e));")]
    [InlineData("Save().OnFailure(e => Log(e)).OnSuccess(n => Log(n));")]
    [InlineData("await SaveAsync().OnSuccess(n => Log(n)).OnFailure(e => Log(e)).ConfigureAwait(false);")]
    [InlineData("Save().OnEither(r => Log(r));")]
    [InlineData("result.OnSuccess(n => Log(n));")]
    [InlineData("new Service()?.Save(1).OnFailure(e => Log(e));")]
    [InlineData("new Service()?.Save(1).OnSuccess(n => Log(n)).OnFailure(e => Log(e));")]
    [InlineData("var x = await Task.WhenAll(SaveAsync(1), SaveAsync(2));")]
    [InlineData("Task<Result<int>> Handle(int n) => SaveAsync(n); _ = await Handle(1);")]
    [InlineData("Property.OnSuccess(n => Log(n));")]
    [InlineData("await resultTask.OnSuccess(n => Log(n));")]
    [InlineData("maybe.OnSome(s => Log(s));")]
    [InlineData("Func<Result<int>> f = () => Save(); Func<Task<Result<int>>> g = () => SaveAsync();")]
    public async Task Result_that_is_used_is_not_reported(string statement) => (await Rules(statement)).Should().BeEmpty();

    [Theory]
    [InlineData("result.IfSuccess(n => Log(n)).IfFailure(e => Log(e));", "result.OnSuccess(n => Log(n)).OnFailure(e => Log(e));")]
    [InlineData("maybe.IfSome(s => Log(s)).IfNone(() => Log(1));", "maybe.OnSome(s => Log(s)).OnNone(() => Log(1));")]
    [InlineData("await maybeTask.IfNone(() => Log(1));", "await maybeTask.OnNone(() => Log(1));")]
    [InlineData("maybe.IfSome(s => maybe.IfSome(t => Log(s + t)));", "maybe.OnSome(s => maybe.OnSome(t => Log(s + t)));")]
    [InlineData("result.Execute(r => Log(r)).IfFailure(e => Log(e));", "result.OnEither(r => Log(r)).OnFailure(e => Log(e));")]
    [InlineData("var x = Result.Execute(() => One());", "var x = Result.Try(() => One());")]
    [InlineData("var x = Bogoware.Monads.Result.Execute(() => One());", "var x = Bogoware.Monads.Result.Try(() => One());")]
    [InlineData("var x = new[] { 1 }.ToMaybe();", "var x = new[] { 1 }.FirstOrNone();")]
    [InlineData("var x = new Snippet().Where(s => s.Property.IsSuccess);", "var x = new Snippet().SomeIf(s => s.Property.IsSuccess);")]
    [InlineData("""var x = "a".WhereNot(s => s == "");""", """var x = "a".SomeUnless(s => s == "");""")]
    [InlineData("var x = result.Value + 1;", "var x = result.GetValueOrThrow() + 1;")]
    [InlineData("var x = result.Error.Message;", "var x = result.GetErrorOrThrow().Message;")]
    [InlineData("var x = (await resultTask).Value;", "var x = (await resultTask).GetValueOrThrow();")]
    [InlineData("var x = maybe.Value.Length;", "var x = maybe.GetValueOrThrow().Length;")]
    [InlineData("var x = results.Select(r => r.Value);", "var x = results.Select(r => r.GetValueOrThrow());")]
    [InlineData("var x = resultTask.Map(() => new LogicError(\"x\") as Error);", "var x = resultTask.MapError(() => new LogicError(\"x\") as Error);")]
    [InlineData("var x = resultTask.Map((Error e) => e);", "var x = resultTask.MapError((Error e) => e);")]
    [InlineData("var x = resultTask.RecoverWith(n => n > 0, new LogicError(\"x\"));", "var x = resultTask.Ensure(n => n > 0, new LogicError(\"x\"));")]
    [InlineData("var x = result.Match(1, 2);", "var x = result.Match(_ => 1, 2);")]
    [InlineData("var x = result.Match(() => 1, () => 2);", "var x = result.Match(_ => 1, () => 2);")]
    [InlineData("var x = result.Match(async () => await LoadAsync(1), 2);", "var x = result.Match(async _ => await LoadAsync(1), 2);")]
    [InlineData("var x = maybeTask.Match(\"a\", () => \"b\");", "var x = maybeTask.Match(_ => \"a\", () => \"b\");")]
    [InlineData("Func<int> f = One, g = One; int x = result.Match(f, g);", "Func<int> f = One, g = One; int x = result.Match(_ => f(), g);")]
    [InlineData("int x = result.Match(One, () => 2);", "int x = result.Match(_ => One(), () => 2);")]
    [InlineData("Result<int>? r = result; var x = r?.Value;", "Result<int>? r = result; var x = r?.GetValueOrThrow();")]
    [InlineData("var x = new Snippet()?.Property.Error.Message;", "var x = new Snippet()?.Property.GetErrorOrThrow().Message;")]
    public async Task Old_name_is_fixed(string statement, string expected)
    {
        (await Code.Diagnostics(Code.Project(Code.WithStatement(statement)))).Should().Contain(d => d.Id == OldNameAnalyzer.ID);
        (await Code.FixStatement(statement)).Should().Be(expected);
        (await Code.Errors(Code.Project(Code.WithStatement(expected)))).Should().BeEmpty();
    }

    [Theory]
    [InlineData("""var x = maybe.Value ?? "a";""")]
    [InlineData("var x = maybe.Value?.Length;")]
    [InlineData("if (maybe.Value == null) Log(1);")]
    [InlineData("if (maybe.Value is { } s) Log(s);")]
    [InlineData("string? x = maybe.Value; if (x is null) Log(1);")]
    [InlineData("Log(string.IsNullOrEmpty(maybe.Value));")]
    [InlineData("switch (maybe.Value) { case null: Log(1); break; }")]
    [InlineData("var x = (string?)maybe.Value;")]
    [InlineData("Log(maybe.Value.IsEmpty());")]
    [InlineData("var x = Maybe.Some(1).Value + 1;")]
    [InlineData("var x = Maybe.Some(1).Value.ToString();")]
    public async Task Value_of_a_Maybe_that_did_not_throw_is_reported_and_left_to_the_reader(string statement)
    {
        (await Code.Diagnostics(Code.Project(Code.WithStatement(statement)))).Should().ContainSingle().Which.Id.Should().Be(OldNameAnalyzer.ID);
        (await Code.FixStatement(statement)).Should().Be(statement);
    }

    [Theory]
    [InlineData("int? n = 1; var x = n.Value;")]
    [InlineData("var x = new Dictionary<int, int>().First().Value;")]
    [InlineData("var x = maybes.Where(s => s.Length > 0);")]
    [InlineData("var x = new List<int>().Where(n => n > 0);")]
    [InlineData("dynamic d = 1; var x = new Query().Where(d);")]
    [InlineData("var x = result.Match(n => n, 0);")]
    [InlineData("var x = resultTask.Map(n => n + 1);")]
    public async Task Other_names_are_not_reported(string statement) => (await Rules(statement)).Should().BeEmpty();

    [Theory]
    [InlineData("var x = results.WhereNot(n => result.Value < 10);", "var x = results.WhereNot(n => result.GetValueOrThrow() < 10);")]
    [InlineData("var x = new Query().Where(s => s == result.Error.Message);", "var x = new Query().Where(s => s == result.GetErrorOrThrow().Message);")]
    [InlineData("var x = \"abc\".Where(c => c == result.Error.Message[0]);", "var x = \"abc\".Where(c => c == result.GetErrorOrThrow().Message[0]);")]
    public async Task Where_that_is_right_keeps_its_name(string statement, string expected)
        => (await Code.FixStatement(statement)).Should().Be(expected);

    [Theory]
    [InlineData("var x = result.Match(await LoadAsync(1), 2);")]
    public async Task Case_that_no_fix_can_write_is_reported_and_left_to_the_reader(string statement)
    {
        (await Code.Diagnostics(Code.Project(Code.WithStatement(statement)))).Should().ContainSingle().Which.Id.Should().Be(OldNameAnalyzer.ID);
        (await Code.FixStatement(statement)).Should().Be(statement);
    }

    [Theory]
    [InlineData("class E(string m) : Error { public override string Message => m; }", "class E(string m) : LogicError(m) { public override string Message => m; }")]
    [InlineData("class E : Error { public override string Message { get; } public E(int n, string text) { Message = text; } }",
        "class E : LogicError { public override string Message { get; } public E(int n, string text) : base(text) { Message = text; } }")]
    [InlineData("class E(string message, Result<int> r) : LogicError(message + r.Error.Message);", "class E(string message, Result<int> r) : LogicError(message + r.GetErrorOrThrow().Message);")]
    public async Task Error_class_is_fixed(string declaration, string expected)
    {
        var upgraded = await Code.Fix(Code.Project("using Bogoware.Monads; " + declaration));
        (await upgraded.Documents.Single().GetTextAsync(TestContext.Current.CancellationToken)).ToString().Should().Be("using Bogoware.Monads; " + expected);
        (await Code.Errors(upgraded)).Should().BeEmpty();
    }

    [Theory]
    [InlineData("class E : Error { public override string Message => \"Not found\"; }")]
    [InlineData("class E(int id) : Error { public override string Message => $\"{id} not found\"; }")]
    public async Task Error_class_without_a_message_to_pass_is_left_to_the_reader(string declaration)
    {
        var project = Code.Project("using Bogoware.Monads; " + declaration);
        (await Code.Diagnostics(project)).Should().ContainSingle();
        (await (await Code.Fix(project)).Documents.Single().GetTextAsync(TestContext.Current.CancellationToken)).ToString().Should().EndWith(declaration);
    }

    [Theory]
    [InlineData("class MyError(string m) : Error { public override string Message => m; }", 1)]
    [InlineData("class MyError(string m) : Bogoware.Monads.Error { public override string Message => m; }", 1)]
    [InlineData("class MyError(string m) : LogicError(m);", 0)]
    public async Task Class_that_extends_Error_is_reported(string declaration, int times)
    {
        var project = Code.Project("using Bogoware.Monads; " + declaration);
        (await Code.Diagnostics(project)).Should().HaveCount(times).And.OnlyContain(d => d.Id == OldNameAnalyzer.ID);
        (await (await Code.Fix(project)).Documents.Single().GetTextAsync(TestContext.Current.CancellationToken)).ToString().Should().Contain("LogicError");
    }
}
