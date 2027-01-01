---
title: Changelog of Bogoware.Monads
description: "All notable changes to Bogoware.Monads, following Keep a Changelog and Semantic Versioning."
sidebar:
  label: Changelog
  order: 2
---

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

To be released as 12.0.0. [Upgrading to version 12](https://bogoware.github.io/Monads/guides/upgrading-to-12/) says what to change, and which changes the compiler does not report. [Made for C# 15](https://bogoware.github.io/Monads/concepts/csharp-15/) shows the new features at work.

### Added
- `Result<T>` and `Maybe<T>` are C# 15 unions: a `switch` takes the value out, and the compiler reports a case you forgot. `result switch { int value => ..., Error error => ... }`, `maybe switch { string value => ..., None => ... }`. It allocates no memory, for a value type too. See [Made for C# 15](https://bogoware.github.io/Monads/concepts/csharp-15/)
- [Analyzer rules](https://bogoware.github.io/Monads/guides/analyzer-rules/), in the same package: `BMON001`, a task inside a `Maybe` or a `Result` that nobody awaits; `BMON002`, a `Result` that is ignored; `BMON003`, a name of version 11, with an automatic fix for a whole project; [`BMON004`](https://bogoware.github.io/Monads/guides/analyzer-rules/#bmon004), a form of C# 15 in a project that uses C# 14, where `result is Error` compiles and is always `false`
- A `switch` on the three kinds of `Error` needs no default in C# 14 either: the package suppresses the warning `CS8509` there
- `None`, a type of its own: `None.Instance` converts to every `Maybe<T>`
- `AggregateError` is built with a collection expression: `[with("Invalid order"), first, second]` in C# 15, `AggregateError.Create("Invalid order", [first, second])` in C# 14
- A [LINQ query](https://bogoware.github.io/Monads/guides/linq-queries/) on a `Maybe<T>` gives a `Maybe`, and one on a `Result<T>` gives a `Result` that keeps the error. The sources can be tasks, all of them or some: the result is a task of the same type
- `Maybe<T>` is read and written by [`System.Text.Json`](https://bogoware.github.io/Monads/concepts/maybe-monad/#json) as its value or `null`. With the source generator, list the type of the value too if nothing else uses it: `[JsonSerializable(typeof(int))]`. A `Result<T>` is refused, with a message that says to match it first
- `Result.Try` takes a [`CancellationToken`](https://bogoware.github.io/Monads/concepts/async-programming/#cancellation): its cancellation is thrown, and every other exception is a failure
- The operations have the [same forms on a value and on a task](https://bogoware.github.io/Monads/concepts/async-programming/) of it, except `OfType`. New on a task: `GetValue`, `GetValueOrThrow`, `GetErrorOrThrow`, `Map(value)`, and `Ensure` with an error made from the value; new on `Result<T>`: `Satisfy` on a value type; new on `Maybe<T>`: `OnEither(() => ...)` and an asynchronous `Where`; new on a sequence: a function for the other case in `MatchEach`
- Operations on [`IAsyncEnumerable<Maybe<T>>`](https://bogoware.github.io/Monads/guides/working-with-collections/#asynchronous-streams): `MapEach`, `BindEach`, `MatchEach`, `Where`, `WhereNot`, `SelectValues`, `AllSome`, `AllNone`, `AnySome` and `AnyNone`. Those that take a function also accept an asynchronous one, `async x => ...` or `async (x, token) => ...`
- `Maybe<T>` supports value types in every operation: `Maybe.Some("hello").Map(s => s.Length)` is a `Maybe<int>`
- `Maybe.From`, `Maybe.Some`, `Map`, `MapEach` and `FirstOrNone` turn a nullable value type into a `Maybe` of its value: an `int?` gives a `Maybe<int>`
- `Map` with an action on `Maybe<T>`, and with an action that takes no value on `Result<T>`, which give a `Unit`
- `Map`, `Result.Try` and the side effects (`OnSuccess`, `OnFailure`, `OnSome`, `OnNone`, `OnEither`) await a function that returns a `ValueTask`
- `SomeIf` and `SomeUnless`, which lift a value to a `Maybe` under a condition

### Changed
- **Breaking:** the library targets .NET 10 and .NET 11, and no longer .NET Standard 2.1, .NET 8 and .NET 9. C# 14 is enough, except for a `switch` on a `Result` or a `Maybe` and for `[with(...), ...]`, which need C# 15
- **Breaking:** `Error` is closed: `LogicError`, `RuntimeError` and `AggregateError` are its only direct subclasses, so a `switch` on the three is complete. Your errors extend `LogicError`
- **Breaking:** a success is never `null`: `Result.Success(null)`, the implicit conversion and a function that gives `null` to `Map` throw an `ArgumentNullException`, and in `Result.Try` it is a failure. An optional success is a `Result<Maybe<T>>`. `Result.Failure(null)` throws too
- **Breaking:** `Maybe.Some(null)` is a `None`, as with `Maybe.From(null)`; it used to throw
- **Breaking:** `Result.Execute` is now `Result.Try`, and `Execute` on a `Result` or a `Maybe`, which runs a side effect in both cases, is `OnEither`
- **Breaking:** `ToMaybe` on a sequence is now `FirstOrNone`
- **Breaking:** the first function of `Match` always takes the value: `Match(1, 2)` and `Match(() => 1, () => 2)` are `Match(_ => 1, 2)` and `Match(_ => 1, () => 2)`. The old forms made some calls on a task return the function instead of its result
- **Breaking:** `MapError` takes a function that returns an `Error`, so a `switch` that gives different errors compiles
- **Breaking:** `GetValue` of a `Result<T>` refuses a default value that is `null`, as the one of `Maybe<T>` does
- **Breaking:** `AggregateError` is sealed, and its `Errors` are a read-only list that nobody can change
- **Breaking:** `AggregateResults` gives a `Result<IEnumerable<T>>`, where the values are not nullable
- **Breaking:** `Where` and `WhereNot` on a single value are now `SomeIf` and `SomeUnless`. They applied to every class, so `list.Where(x => x.Equals("a"))` tested the list itself instead of calling LINQ
- **Breaking:** `IfSuccess`, `IfFailure`, `IfSome` and `IfNone` are now `OnSuccess`, `OnFailure`, `OnSome` and `OnNone`: they run a side effect and return the same value, and are not a condition to check
- **Breaking:** two `LogicError`s are equal only if they have the same type
- **Breaking:** on `Task<Result<T>>`, the overloads of `Map` that changed the error are now `MapError`, and the one of `RecoverWith` that took a predicate is now `Ensure`
- **Breaking:** the operations that do not take the value are extension methods in `MaybeExtensions` and `ResultExtensions`, and those on a task in `MaybeAsyncExtensions` and `ResultAsyncExtensions`: a file that calls them needs `using Bogoware.Monads;`, and a call that writes the type of the result, such as `Map<object>(() => ...)`, becomes `Map<object>(_ => ...)`
- **Breaking:** the arguments have one name for each idea, such as `success` instead of `successful` and `map` instead of `functor`: see the [upgrade guide](https://bogoware.github.io/Monads/guides/upgrading-to-12/#names-of-the-arguments)

### Performance
Measured against 11.5.2 on .NET 10, with the project in `benchmarks/`. All the figures are in [Performance](https://bogoware.github.io/Monads/guides/performance/):
- `SelectValues` on 100 elements takes a seventh of the time, and 112 bytes instead of 6,496 (`Maybe`) or 9,696 (`Result`); `Where`, `MapEach` and `SelectValues` in a row take a quarter of the time and a fifth of the memory
- `Map` with an asynchronous function takes half the time and half the memory on a task that is already completed
- Comparing two `Maybe<int>` takes a sixth of the time and allocates nothing; it used to allocate 24 bytes. The same goes for every value type that implements `IEquatable<T>`
- `AggregateResults` takes two thirds of the time and a third of the memory on 100 successes, and a fifth of the memory when some fail
- `Result<T>` of a reference type takes 16 bytes instead of 24
- `Bind` with an asynchronous function, called on a `None`, allocates no task

### Removed
- **Breaking:** `Result<T>.Value` and `Result<T>.Error`, which threw in the wrong case without saying so in their name. Use `switch`, `Match` or `GetValue`, or `GetValueOrThrow()` and `GetErrorOrThrow()`
- **Breaking:** `Result<T>` and `Maybe<T>` are no longer an `IEnumerable<T>`, which lost the error of a `Result`. `SelectValues()` takes the values out of a sequence of them
- **Breaking:** the interfaces `IMaybe<T>` and `IResult<T>`; `IMaybe` and `IResult` stay
- **Breaking:** `Maybe<T>.Value`, which returned `null` on a `None`. Use `Match`, `Map`, `OnSome` or `GetValue`, or `GetValueOrThrow()`, which throws
- **Breaking:** `RecoverWith<TValue, TError>` on `Result<T>`, which did the same as `RecoverWith` with a type argument that could not be inferred

### Fixed
- `Match(value => ..., () => ...)` on a `Result<T>` calls the second function when the result is an `object`, instead of returning it
- `Match` on a task awaits both functions: `task.Match(async value => ..., async () => ...)` gave a task inside a task
- `ThrowIfFailure` and `GetValueOrThrow` keep the exception of a `RuntimeError`, as the inner exception
- `Map(() => { ... })` runs the action, and `Map(async () => { ... })` is awaited; both used to wrap the function without running it or without waiting for it
- `None` of a value type is a `None`: `Maybe.None<int>().IsSome` used to be `true`
- A success with the default value, such as `Result.Success(0)`, no longer equals `default(Result<T>)`, which is a failure
- `Ensure` creates the error only when the predicate fails
- `FirstOrNone`, which was `ToMaybe`, reads the sequence once, and gives a `None` if the first element is `null` instead of throwing
- `OfType` gives a `Some` for a base type or an interface of the value
- `ToString()` on a `None` or a failure no longer throws for a class nested in a generic one
- `Unit.Instance == null` is `false`
- The message of `MaybeNoneException` is `The Maybe is None`

## [11.5.2] - 2026-12-24

### Fixed
- An uninitialized `default(Result<T>)` now behaves as a failure with an error of its own, a `LogicError` with the message `The Result is not initialized`:
  - `Value`, `GetValueOrThrow()` and `ThrowIfFailure()` throw a `ResultFailedException` instead of a `NullReferenceException`
  - `Error` and `GetErrorOrThrow()` return that error instead of `null`
  - `Map`, `Bind`, `MapError`, `Match`, `RecoverWith`, `IfFailure` and `AggregateResults` pass that error on instead of `null`

## [11.5.1] - 2026-12-24

### Fixed
- `ToString()` on an uninitialized `default(Result<T>)` no longer throws a `NullReferenceException`: it returns `Uninitialized<String>()`, with the name of the type

## [11.5.0] - 2026-04-16

### Added
- `Result<T>.ToString()` override, in the style of `Maybe<T>`: `Success(Hello)` for a success, `Failure<String>(error message)` for a failure

### Changed
- The text of a `Result<T>` in logs, string interpolation and `Console.WriteLine` is no longer the type name: it now contains the value, or the message of the error
- `ToString()` on an uninitialized `default(Result<T>)` throws a `NullReferenceException`; it used to return the type name
- NuGet package metadata: added the project URL, which points to the documentation site, and corrected the casing of the repository URL

## [11.4.1] - 2026-03-20

### Added
- Icon of the NuGet package
- Links to the documentation site in the README

## [11.4.0] - 2026-01-01

### Added
- Multi-target support: `netstandard2.1`, `net8.0`, `net9.0`, `net10.0`
- Guard polyfill for `ArgumentNullException.ThrowIfNull` compatibility

### Changed
- Updated SDK to .NET 10.0 with `rollForward: latestFeature`
- Updated CI workflow to test against all supported runtimes (.NET 8, 9, 10)
- Updated test dependencies
- Improved README with verified code examples and platform requirements

### Removed
- Dropped `net6.0` and `net7.0` targets (EOL)

## [11.3.2] - 2025-07-11

### Fixed
- Fixed typos in codebase and test method naming
- Comprehensive README improvements with better examples

### Changed
- Updated dependencies: FluentAssertions 7.0.0, xunit.runner.visualstudio 3.0.0, Microsoft.NET.Test.Sdk 17.12.0

## [11.3.0] - 2024-12-13

### Added
- `Result.From()` static factory method for creating results

## [11.2.0] - 2024-12-13

### Added
- `Result<T>.Value` property as alternative to `GetValueOrThrow()`
- `Result<T>.Error` property as alternative to `GetErrorOrThrow()`

## [11.1.0] - 2024-12-13

### Added
- `Result` now supports nullable `Value` and `Error` properties via extension methods

## [11.0.0] - 2024-12-13

### Changed
- **BREAKING**: `ExecuteIfSuccess` renamed to `IfSuccess`
- **BREAKING**: `ExecuteIfFailure` renamed to `IfFailure`
- **BREAKING**: `ExecuteIfSome` renamed to `IfSome`
- **BREAKING**: `ExecuteIfNone` renamed to `IfNone`

## [10.2.0] - 2024-12-09

### Added
- Additional async overloads for `MapToResult`

## [10.1.0] - 2024-12-09

### Added
- Async support for `MapToResult` method

## [10.0.0] - 2024-12-09

### Changed
- **BREAKING**: `ToResult` renamed to `MapToResult` for API consistency

## [9.3.0] - 2024-12-09

### Changed
- Reapplied `readonly` modifier to structs

## [9.2.0] - 2024-12-09

### Changed
- Reapplied `readonly` modifier to structs

## [9.1.0] - 2024-12-09

### Fixed
- Results now behave correctly with value types

### Changed
- Removed `readonly` modifier from structs to support serialization
- Updated dependencies (MinVer 6.0.0, xunit 2.9.2, FluentAssertions 6.12.2)

### Added
- Dependabot configuration for automated dependency updates

## [9.0.3] - 2024-02-12

### Added
- `MapEach` extension method on `IEnumerable<Maybe<T>>` - maps each Maybe, preserving None values
- `BindEach` extension method on `IEnumerable<Maybe<T>>` - binds each Maybe, preserving None values
- `MatchEach` extension method on `IEnumerable<Maybe<T>>` - matches each Maybe in sequence

### Changed
- **BREAKING**: `Map` on `IEnumerable<Maybe<T>>` removed - use `MapEach` instead
- **BREAKING**: `Bind` on `IEnumerable<Maybe<T>>` removed - use `BindEach` instead
- **BREAKING**: `Match` on `IEnumerable<Maybe<T>>` renamed to `MatchEach`

## [9.0.1] - 2024-02-12

### Added
- Multi-targeting support for `netstandard2.1`, `net6.0`, `net7.0`

## [9.0.0] - 2024-02-12

### Added
- `MapEach` extension method on `IEnumerable<Result<T>>` - maps each Result, preserving failures
- `BindEach` extension method on `IEnumerable<Result<T>>` - binds each Result, preserving failures
- `MatchEach` extension method on `IEnumerable<Result<T>>` - matches each Result in sequence
- `AggregateResults` extension method - transforms `IEnumerable<Result<T>>` into `Result<IEnumerable<T>>`, aggregating errors

### Changed
- **BREAKING**: `Map` on `IEnumerable<Result<T>>` removed - use `MapEach` instead
- **BREAKING**: `Bind` on `IEnumerable<Result<T>>` removed - use `BindEach` instead
- **BREAKING**: `Match` on `IEnumerable<Result<T>>` renamed to `MatchEach`

## [8.0.0] - 2023-12-12

### Changed
- Upgraded to .NET 8.0
- Version scheme now aligns with .NET version

## [0.2.0] - 2023-09-21

### Added
- `Map` now supports nullable types

## [0.1.0] - 2023-06-23

### Added
- Initial release of Bogoware.Monads library
- `Maybe<T>` monad for modeling optional values
- `Result<T>` monad for modeling operations that can fail
- `Error` abstract class with `LogicError` and `RuntimeError` hierarchy
- Async support for all monad operations
- LINQ query syntax support
- Implicit conversions for ergonomic API
- NuGet packaging and CI/CD pipeline

[Unreleased]: https://github.com/bogoware/Monads/compare/v11.5.1...HEAD
[11.5.1]: https://github.com/bogoware/Monads/compare/v11.5.0...v11.5.1
[11.5.0]: https://github.com/bogoware/Monads/compare/v11.4.1...v11.5.0
[11.4.1]: https://github.com/bogoware/Monads/compare/v11.4.0...v11.4.1
[11.4.0]: https://github.com/bogoware/Monads/compare/v11.3.2...v11.4.0
[11.3.2]: https://github.com/bogoware/Monads/compare/v11.3.0...v11.3.2
[11.3.0]: https://github.com/bogoware/Monads/compare/v11.2.0...v11.3.0
[11.2.0]: https://github.com/bogoware/Monads/compare/v11.1.0...v11.2.0
[11.1.0]: https://github.com/bogoware/Monads/compare/v11.0.0...v11.1.0
[11.0.0]: https://github.com/bogoware/Monads/compare/v10.2.0...v11.0.0
[10.2.0]: https://github.com/bogoware/Monads/compare/v10.1.0...v10.2.0
[10.1.0]: https://github.com/bogoware/Monads/compare/v10.0.0...v10.1.0
[10.0.0]: https://github.com/bogoware/Monads/compare/v9.3.0...v10.0.0
[9.3.0]: https://github.com/bogoware/Monads/compare/v9.2.0...v9.3.0
[9.2.0]: https://github.com/bogoware/Monads/compare/v9.1.0...v9.2.0
[9.1.0]: https://github.com/bogoware/Monads/compare/v9.0.3...v9.1.0
[9.0.3]: https://github.com/bogoware/Monads/compare/v9.0.0...v9.0.3
[9.0.1]: https://github.com/bogoware/Monads/compare/v9.0.0...v9.0.1
[9.0.0]: https://github.com/bogoware/Monads/compare/v8.0.0...v9.0.0
[8.0.0]: https://github.com/bogoware/Monads/compare/v0.2.0...v8.0.0
[0.2.0]: https://github.com/bogoware/Monads/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/bogoware/Monads/releases/tag/v0.1.0