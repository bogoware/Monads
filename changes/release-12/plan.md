# Plan: release 12
Approved: 2027-01-01

Design: overview.md. First the types: if C# 14 callers cannot use union-shaped structs, the whole API changes shape.

## Increments
1. **The new types**: `Result`, `Maybe` and `Error` work with `switch`. Done when a C# 15 project matches them without
   warnings, and a C# 14 project on .NET 10 uses everything else.
2. **The whole API**: names, `Match`, LINQ, missing forms, lost errors and tasks. Done when every call of the binding
   matrix gives the expected type, the site's examples compile, and one test covers all the forms of each operation.
3. **Performance**: done when the benchmarks show each gain of the design against 11.5.2, or the change is dropped.
4. **The analyzer**: done when a project written for 11.5.2 moves to 12 with the automatic fixes, and each rule reports
   its cases and nothing in this repository.
5. **The documentation and the package**: done when the site, built from the branch, signals every improvement, and the
   package passes validation with its public API on record. Then the owner reviews the whole and decides the merge.

The types come first because everything is written on them; the analyzer waits for the final names. Each increment also
updates the changelog and the upgrade guide.

## Increment 1
- 1.1 C# 14 callers keep working. Passes if every call of today's binding matrix that the design keeps binds to the same
  type on the new types. If not: the calls that fail go to the owner before anything else is written.
- 1.2 The repository builds with the .NET 11 SDK for .NET 10 and 11, in CI too. Proof: the PR checks pass.
- 1.3 The existing tests run on the new platform. Proof: the same 593 cases pass, before any of them is rewritten.
- 1.4 `Error` is closed and `AggregateError` is built with a collection expression. Proof: a `switch` on the three
  errors has no warning, and one that forgets a case has it.
- 1.5 `Result` and `Maybe` are unions, refuse a `null` success and are no longer sequences. Proof: tests of `switch`, of
  `default` and of `null`, and no bytes allocated by a match.
- 1.6 The monad laws hold. Proof: the property tests pass.

## Increment 2
- 2.1 Every operation has the names and the forms of the design, `Match` included. Proof: new calls of the binding matrix,
  the lost tasks among them, fail before and pass after, also with the C# 14 compiler.
- 2.2 `Try` lets the cancellation of its token through, and no error is lost (`ThrowIfFailure`, `Try` with `null`).
  Proof: a test for each.
- 2.3 A LINQ query works on tasks, and on a value together with a task. Proof: tests against the chain of `Bind`.
- 2.4 `Maybe` is read and written by `System.Text.Json`, `Result` is refused. Proof: tests on .NET 10 and .NET 11.
- 2.5 One test covers the forms of each operation. Proof: coverage is not lower than before, with fewer lines.

## Increment 3
- 3.1 One command measures version 11.5.2 and the branch on the same calls. Proof: a table with time and memory of both.
- 3.2 Each gain of the design is there, or the change is dropped. Proof: the table, before and after the change.
- 3.3 The figures do not get worse unseen. Proof: tests on the bytes allocated and on the size of the types.

## Increment 4
- 4.1 `BMON001` and `BMON002` report lost tasks and ignored results. Proof: tests of what they report and of what they
  leave alone, and no diagnostic in this repository.
- 4.2 `BMON003` and its fix write the new names. Proof: a project that compiles with 11.5.2 compiles with 12 after the fixes.
- 4.3 The package carries them. Proof: the same project upgraded with the real package and the .NET 10 SDK.

## Increment 5
- 5.1 The pages say how things are in 12, with C# 15 first, and signal what is new or improved. Proof: every C# example of
  the site and of the README compiles, in a test that runs with the others.
- 5.2 Performance has a page, with the figures of both versions. Proof: they are those of the table of increment 3, measured
  again on the final code.
- 5.3 The home, in both languages, and the README introduce 12 and lead to the site. Proof: the pages, looked at in a browser.
- 5.4 The API pages come from the .NET 10 build. Proof: no page of a type that is gone, and none without a description.
- 5.5 The public API is on record, and the package is compared with 11.5.2. Proof: a member removed makes the build fail, and
  each accepted break is in the upgrade guide.
- 5.6 The site passes its checks. Proof: the static ones, those in the browser and those on the documentation rules.

## Constraints
- Targets net10.0 and net11.0; C# 15 (owner, 2027-01-01).
- No runtime dependency (requirements.md).
- PR #95 stays a draft (owner).

## Out
- Streams of `Result` (issue #6) and asynchronous functions on `IEnumerable` (issues #8 and #9): after 12.
- Warning on eager arguments (issue #4, original request): after the three rules prove useful.
- A JSON form for `Result`.
- Publishing 12.0.0: the owner merges and releases, and the existing workflows publish the package and the site.
