# Progress: release 12

| Task | State | Commit | Proof |
|---|---|---|---|
| 1.1 | done | 510fb3b | the 147 calls of the matrix that must bind give the same types when compiled by the .NET 10 SDK (C# 14) |
| 1.2 | done | 71ac52b | the checks of PR #95 pass |
| 1.3 | done | 71ac52b | 593 cases pass on .NET 10 and on .NET 11 |
| 1.4 | done | 510fb3b | a `switch` on the three errors has no warning, one without `AggregateError` has it |
| 1.5 | done | 510fb3b | tests of `switch`, `default` and `null`; 0 bytes allocated by eight matches |
| 1.6 | done | 3f936a2 | ten laws pass on 100 random cases each |
| 2.1 | done | ec75368 | 343 calls give the expected type, also with the compiler of the .NET 10 SDK; 78 of the new ones failed before |
| 2.2 | done | ec75368 | tests of `Try` with a token, with `null`, and of the inner exception |
| 2.3 | done | ec75368 | queries on values, tasks and both equal the chain of `Bind` and `Map` |
| 2.4 | done | 1b3a36b | 9 JSON tests on .NET 10 and .NET 11, one with the source generator |
| 2.5 | done | ec75368 | lines covered from 81.7% to 97.0%, branches from 76.9% to 96.4%; test code from 4,093 to about 2,850 lines |
| 3.1 | done | 18ef059 | research-performance.md: time and memory of 13 operations in both versions, from one command |
| 3.2 | done | 18ef059 | every gain of the design is in the table; the comparison of texts and the chain on a task are the same as before |
| 3.3 | done | 18ef059 | 5 tests on sizes and bytes, 4 of which failed before; 1,294 tests pass in Release |
| 4.1 | done | ec2768f | 47 cases reported or left alone; no diagnostic in the samples and the tests, and one appears when a `Result` is ignored in a sample |
| 4.2 | done | ec2768f | a project that compiles with 11.5.2 has no error left after the fixes; 22 cases one by one |
| 4.3 | done | ec2768f | `dotnet format` of SDK 10.0.204 on that project, with the package: 0 errors after two runs |
| 5.1 | done | bb36ed6 | every C# example of the 12 pages and of the README compiles with C# 15, apart from two marked as version 11 |
| 5.2 | done | bb36ed6 | the figures measured again after the fixes: 16 operations in both versions |
| 5.3 | done | bb36ed6 | home in both languages and Performance looked at in a browser, at 1280 and 390 pixels |
| 5.4 | done | 168bb59 | 29 pages from the .NET 10 build; those of the 11 types that are gone are deleted |
| 5.5 | done | 395eb5e | a member taken out of the record gives an error; 86 accepted differences from 11.5.2 |
| 5.6 | done | 395eb5e | static and browser checks pass; the script of the documentation rules has no finding |
| review | done | bb79ead | findings corrected; 1,534 tests pass in Release and Debug, site and browser checks pass, GitHub build green |
| C# 14 | done | see git | 62 new tests of BMON004 and BMON104, 45 seen failing first; the package built and run with the .NET 10 SDK |

## Choices
- The LINQ operators on a value came with 1.5 instead of increment 2: without them the types could not stop being
  sequences and keep the query syntax. Those on tasks stay in increment 2.
- `AggregateError` has a `GetEnumerator`, which a collection expression needs, and does not implement
  `IEnumerable<Error>`: `new AggregateError(aggregate)` would have taken the inner errors instead of the error.
- The .NET 11 SDK is installed for the user in `~/.dotnet`, without administrator rights.
- Review of increment 1: no critical finding. Its serious one, the script of the API pages that reads the removed .NET 8
  build, is closed in increment 5; of the minor ones, the coverage collector has no version for the new test platform, and
  the coverage is measured with `coverlet.console`. The others are fixed.
- `Try` takes the token as an optional argument, `Try(() => LoadAsync(token), token)`, and not as an argument of the
  function: no new overload, and the lambda already has the token.
- `MapError` and the asynchronous error of `Ensure` also take a `Task` of a derived error: without it, calls that
  compiled in 11 would not. In `Ensure` an `async` lambda that returns two types of error has to declare `Error`.
- `GetValue` stays a member of the types, against the rule of the design: it has no form that could be ambiguous, and
  as an extension it broke files without `using Bogoware.Monads`.
- The check that the site's examples compile goes with the rewriting of the pages, in increment 5.
- A failure that goes through an asynchronous `Bind` still allocates its task, because the task carries the error: only
  the one of a `None` is shared. The design said both.
- `AggregateResults` gives a read-only list, already computed, instead of a query run again at each reading.
- The allocations are measured on optimized code: those tests are skipped in Debug, and the build of each push now tests
  Release, as the one that publishes does.
- `OfType` has no form on a task: C# asks for the type of the task too, `task.OfType<string, object>()`, which is worse than
  `(await task).OfType<object>()`.
- `Match(value => ..., () => ...)` is a member of `Result<T>`, as it is of `Maybe<T>`, against the rule of the design: as an
  extension it lost to the form with a value when the result was an `object`, and the function itself came back.
- Review of increment 2: no critical finding, three serious ones, closed: the `Match` above, the missing forms on a task,
  and JSON with the source generator, which needs the type of the value in its context (documented and tested). The minor
  ones are closed too: a counter of the tests that was not safe between threads, arguments of the actions that nobody
  checked, weak tests of `Try`, and the gaps of the upgrade guide.
- The automatic fix is an assembly of its own, beside the analyzers in the package: the command line compiler cannot load
  the libraries of the editor that it needs.
- `BMON002` also reports a `Result` lost by a function that should return a plain `Task`, as in `OnSuccess(o => SaveAsync(o))`,
  and leaves alone a chain that ends with side effects, if one of them is for the failure or it starts from a variable.
- `BMON003` fixes `maybe.Value` only where a `null` threw too, as in `maybe.Value.Length`: anywhere else 11 gave a `null` on
  a `None`, and `GetValueOrThrow()` would throw.
- Review of increment 3: no critical finding, four serious ones, closed: `MatchEach` on a stream with two asynchronous
  functions, `MatchEach` with a bare `null` (ambiguous, now in the upgrade guide), and two claims of the changelog that were
  too wide. Minor ones closed: the hash of a success, `AggregateResults` that reserved a list for a failure, weak tests, and
  `Match` and `switch` measured apart. Left: a library that copies private fields turns a success into a failure, because
  the mark is one object.
- Review of increment 4: three critical findings, all in the automatic fix, which compiled and did something else (`Match`
  with a function in a variable, an old name inside the arguments of a base class, `maybe.Value` checked for `null`
  elsewhere). Closed with the seven serious ones; the tests now run the real "fix all". Left: `{ Value: var v }` in a pattern
  is not reported by `BMON003`, the compiler reports it.
- The sub-nanosecond times of `Match` and `switch` are not published as a gain: the same code of 11, measured twice, gives 0.8
  and 1.5 ns. The page says that neither allocates memory.
- The API pages leave out what only the compiler or the serializer uses: the extension blocks, `IUnionMembers`, the converters.
- The package is compared with 11.5.2 in Release only: a Debug build has no real version.
- Review of increment 5: 0 critical, 6 serious, 7 minor, all confirmed (the calls were compiled) and corrected, apart from one left:
  the examples are compiled as C# 15 only and without the analyzers, so a comment such as `// BMON002` on a page is not checked.
- The operations on asynchronous streams still had the argument names of version 11 (`functor`, `mapSuccesses`): now `map` and `value`.
- The comparison with 11.5.2 failed on GitHub only: the package was not restored, and a shallow clone has no version. The workflows
  now read the whole history, and Debug ignores the version number instead of skipping the comparison.
- After increment 5 the owner asked that the analyzer find every subtle difference of C# 14. 97 snippets were compiled and run with the
  .NET 10 SDK, with the .NET 11 SDK set to C# 14, and with C# 15: the silent differences are all in a pattern, or an `is`, on a
  `Result` or a `Maybe`, and only with the .NET 10 SDK, because the other one refuses them (`CS9327`). `BMON004` reports them, and
  explains the patterns that do not compile. Lasts -> docs/language-versions.md
- The warning on a `switch` on the three kinds of `Error` was the one difference that the package could remove: `BMON104` suppresses it.
- The same in both versions, and so not in the rule: `OfType<Error>()` on a sequence of results, and a pattern on an `IResult`, an
  `object` or a type parameter that holds a `Result`. They look at a boxed struct, and find nothing in C# 15 either.
