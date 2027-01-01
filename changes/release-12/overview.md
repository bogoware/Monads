# Bogoware.Monads 12: design

Requirements: requirements.md. Code today: `src/Monads` on `rel/12.0.0-rc`. A small prototype of the types ran on .NET 10
and .NET 11: patterns work on both, allocate nothing, and a C# 14 project compiled `Map`, `foreach` and the conversions.
The rest of the API was not tried from C# 14 (plan, 1.1). Where this design says nothing, a signature stays as it is on
the branch.

## The two types
Both stay `readonly struct`s and become C# 15 *custom unions* (`[Union]` with a nested `IUnionMembers` that holds the
union members, so that no `Value` shows on the type itself).

| Type | Cases | `default` |
|---|---|---|
| `Result<T>` | `T`, `Error` | a failure: "The Result is not initialized" |
| `Maybe<T>` | `T`, `None` (a new empty struct) | `None` |

```csharp
string text = Load(1) switch { string title => title, Error e => e.Message };
string name = Find(1) switch { string n => n, None => "nobody" };
```

- The implicit conversions stay as operators, because C# 14 does not know those of a union.
- `Result.Success(null)`, `Result.Failure(null)` and a function that gives `null` to `Map` on a `Result` throw
  `ArgumentNullException`; so do `Result.From(null)` and the implicit conversion. In `Try`, a `null` is a failure. An
  optional success is a `Result<Maybe<T>>`. On a `Maybe`, `null` becomes `None`, in `Some` and `From` too.
- `Result<Error>` and `Maybe<None>` are documented as not supported: their two cases are the same type, and C# has no
  constraint that forbids them.
- On .NET 10 the attributes that the compiler needs are internal copies, in one file.
- `Result<T>.Error` goes too: it throws on a success, as `Value` did on a failure. `GetErrorOrThrow()` stays.
- Neither type implements `IEnumerable<T>`. `SelectValues` extracts the values from a sequence of them.
- `IMaybe<in T>` and `IResult<in T>` go: their variance points the wrong way and nothing uses them. The
  non-generic `IMaybe` and `IResult` stay.

## Errors
`Error` is `closed`: `LogicError` (the one that applications extend), `RuntimeError` (an exception) and `AggregateError`.
`AggregateError` is built with a collection expression, `[with("Invalid order"), first, second]`, and exposes its errors
as a read-only list. C# 14 uses `AggregateError.Create("Invalid order", [first, second])`. `ThrowIfFailure` passes the exception of a `RuntimeError` as the inner exception.

## Operations
One rule for functions: each operation on `X<T>` and on `Task<X<T>>` takes a synchronous function or one that returns a
`Task`. Sequences take synchronous functions; asynchronous streams of `Maybe` take both. `Where` and `WithDefault` on
`Maybe`, and `Ensure` and `RecoverWith` on `Result`, differ on purpose: absence and error are different ideas.

| Purpose | `Maybe` | `Result` |
|---|---|---|
| Create | `Some`, `None`, `From`, `SomeIf`, `SomeUnless` | `Success`, `Failure`, `From`, `Try` |
| Transform | `Map`, `Bind`, `Where`, `OfType` | `Map`, `Bind`, `MapError`, `Ensure` |
| Recover | `WithDefault` | `RecoverWith` |
| Side effect | `OnSome`, `OnNone`, `OnEither` | `OnSuccess`, `OnFailure`, `OnEither` |
| Leave | `switch`, `Match`, `GetValue`, `GetValueOrThrow`, `Satisfy` | the same, `GetErrorOrThrow`, `ThrowIfFailure` |
| Convert | `MapToResult` | `MapToUnit` |
| LINQ query | `from`, `select`, `where` | `from`, `select` |
| Sequences | `MapEach`, `BindEach`, `MatchEach`, `SelectValues`, `Where`, `WhereNot`, `AllSome`, `AllNone`, `AnySome`, `AnyNone`, `FirstOrNone` | the same with `Success` and `Failure`, no `FirstOrNone`, plus `AggregateResults` |
| `IAsyncEnumerable` | the same as sequences, except `FirstOrNone` | after 12 |

- `Try` catches exceptions. With a cancellation token, the cancellation of that token is thrown; any other exception,
  a timeout included, is a failure.
- `Match`: the first function always takes the value; the second case accepts a value or a function.
- `MapError` takes `Func<Error, Error>`, so a `switch` that returns different errors compiles.
- A `ValueTask` is awaited where the call would otherwise compile and lose it: `Map`, the `On…` family and `Try`.
  The `Task` overloads have a higher `OverloadResolutionPriority`, so an `async` lambda is not ambiguous.
- An overload whose function receives the value is an instance method, and one whose function does not is an extension,
  except `GetValue`: this settles calls that would be ambiguous. The extensions are written as extension blocks.
- JSON (`System.Text.Json`): `Maybe<T>` is its value or `null`, in both directions. `Result<T>` refuses, in both directions, with a message that says to match it
  first: an error has no form that can be read back.

## Names of 11.5.2 that change
The source of `BMON003` and of the upgrade guide.

| 11.5.2 | 12 |
|---|---|
| `IfSuccess`, `IfFailure`, `IfSome`, `IfNone` | `OnSuccess`, `OnFailure`, `OnSome`, `OnNone` |
| `Result.Execute(…)` | `Result.Try(…)` |
| `result.Execute(…)`, `maybe.Execute(…)` | `OnEither(…)` |
| `values.ToMaybe()` | `values.FirstOrNone()` |
| `value.Where(…)`, `value.WhereNot(…)` on a single value | `SomeIf`, `SomeUnless` |
| `maybe.Value`, `result.Value`; `result.Error` | `GetValueOrThrow()`; `GetErrorOrThrow()` |
| `task.Map(() => error)`; `task.RecoverWith(predicate, error)` | `MapError`; `Ensure` |
| `Match(1, 2)`, `Match(() => 1, …)` | `Match(_ => 1, …)` |
| `class MyError : Error` | `class MyError : LogicError` |

## Performance
- `Result<T>` marks a success with a private `LogicError` instead of a flag: `Result<string>` goes from 24 to 16 bytes.
- Sequence operations filter the structs directly, without an enumerator for each element.
- `Map` on a task uses one state machine instead of two; `Bind` on a `None` does not allocate a new task.
- Equality uses the default comparer and does not box a type that implements `IEquatable<T>`. No `AggressiveInlining`.
- A BenchmarkDotNet project compares the branch with the 11.5.2 package; its figures are the ones published.

## Analyzer
A `netstandard2.0` project packed in the same package, `analyzers/dotnet/cs`.
- `BMON001`, error: an operation whose result is a `Maybe` or `Result` of a `Task` or `ValueTask`, so nobody awaits it. It
  covers the calls that the overloads do not, and it can be suppressed where it is deliberate.
- `BMON002`, warning: a `Result`, or a task of it, that is ignored.
- `BMON003`, error with an automatic fix: a name of version 11 that no longer exists.

## Tests
xunit v3 on Microsoft.Testing.Platform, AwesomeAssertions, no mocks.
- Each operation is tested once, with the forms it has (synchronous, `Task`, `ValueTask`) as cases of the same test.
- FsCheck checks the monad laws, and that a LINQ query equals the chain of `Bind` and `Map`.
- The binding matrix compiles the calls with C# 14 on .NET 10 and C# 15 on both.

## Repository
- `global.json` and the workflows use the .NET 11 SDK; `LangVersion` is 15, not `latest`.
- The public API is recorded in a file (`PublicApiAnalyzers`). The package is validated against 11.5.2: the intended breaks
  are in a suppression file, which is checked against the upgrade guide; anything else fails.
- The API pages are generated from the .NET 10 build by xmldoc2markdown 6.0.0, tried on 2027-01-01: it reads the build, and
  writes one page too many for each group of extension blocks, which the script removes with those of deleted types.
- The two files in `Polyfills/` go.

## Documentation
- The changelog, which the site publishes, is the one list of the improvements: each entry links to where it is explained.
- The README is a light introduction that points to the site. What only the README says today moves to the site.
- The pages are rewritten, not patched: they show the elegance of the types with C# 15 first, and then how the library
  works. Performance is a reason to upgrade, and the landing page, the Performance page and the README say so with figures.
- On those pages a badge says "New in 12" or "Improved in 12".
- A page "Performance" gives the figures before and after, and how to repeat them.
- "Upgrading to version 12" covers every break; the changelog lists them.
