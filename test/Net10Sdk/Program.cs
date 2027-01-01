using System.Text.Json;
using Bogoware.Monads;

#if CSHARP15_FORMS
// C# 14 compiles these with no more than a warning, or with none, and gives the wrong answer: BMON004 has to stop each one
Result<int> union = 20;
var isError = union is Error;
var isResult = union is IResult { IsSuccess: true };
static bool Holds<T>(Result<T> result) where T : notnull => result is T value;
#else
Console.WriteLine(System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription);
Result<int> r = 20; Maybe<string> m = "ada"; Maybe<string> none = None.Instance; Result<int> bad = new LogicError("bad");
var failures = 0;
void Is(object? actual, object? expected, string name)
{
    var right = Equals(actual, expected);
    if (!right) failures++;
    Console.WriteLine($"{(right ? "ok  " : "FAIL")} {name}: {actual}");
}

Is(r.Map(x => x + 1).Ensure(x => x > 5, new LogicError("small")).Bind(x => Result.Success(x * 2)).Match(x => x, _ => -1), 42, "chain");
Is(bad.Map(x => x + 1).Match(x => "v", e => e.Message), "bad", "failure");
Is(await r.Map(async x => { await Task.Yield(); return x + 1; }).Map(x => x * 2).GetValue(0), 42, "async chain");
Is(m.Map(x => x.Length).GetValue(0), 3, "maybe of a value type");
Is((from a in r from b in Result.Success(2) select a + b).GetValue(0), 22, "LINQ on Result");
Is((from a in m from b in none select a + b).IsNone, true, "LINQ on Maybe");
Is(new[] { r, bad, r }.SelectValues().Sum(), 40, "SelectValues");
Is(new[] { r, bad }.AggregateResults().IsFailure, true, "AggregateResults");
Is(AggregateError.Create("two", [new LogicError("a"), new LogicError("b")]).Errors.Count, 2, "AggregateError.Create");
AggregateError c = [new LogicError("a"), new LogicError("b")]; Is(c.Errors.Count, 2, "collection expression");
Is(JsonSerializer.Serialize(new { A = m, B = none }), "{\"A\":\"ada\",\"B\":null}", "JSON");
Is(Result.Try(() => int.Parse("x")).IsFailure, true, "Try");
var n = 0; await foreach (var x in new[] { m, none }.ToAsyncEnumerable().MapEach(s => s.Length).SelectValues()) n += x; Is(n, 3, "async stream");

// The switch has no default: the package takes away the warning of C# 14, which here is an error
Is(bad.GetErrorOrThrow() switch { LogicError => 400, RuntimeError => 500, AggregateError => 422 }, 400, "switch on the kinds of error");
return failures;
#endif
