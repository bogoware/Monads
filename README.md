# Bogoware Monads

[![Build](https://github.com/bogoware/Monads/actions/workflows/build.yml/badge.svg)](https://github.com/bogoware/Monads/actions/workflows/build.yml) ![Nuget](https://img.shields.io/nuget/v/Bogoware.Monads?style=plastic) ![Nuget](https://img.shields.io/nuget/dt/Bogoware.Monads?logo=nuget&style=plastic) [![License: MIT](https://img.shields.io/github/license/bogoware/Monads?style=plastic)](https://github.com/bogoware/Monads/blob/rel/prod/LICENSE) [![Documentation](https://img.shields.io/badge/docs-online-blue)](https://bogoware.github.io/Monads/)

_`Result<T>` and `Maybe<T>` for C#, written on the unions of C# 15._

**[Read the documentation](https://bogoware.github.io/Monads/)** · [Upgrade from version 11](https://bogoware.github.io/Monads/guides/upgrading-to-12/) · [Changelog](https://bogoware.github.io/Monads/changelog/)

An operation that can fail says so in its type. You write the steps, and the library takes care of the failure:

```csharp
using Bogoware.Monads;

var message = await FindOrderAsync(1)
    .Ensure(order => order.Total > 0, new LogicError("The order is empty"))
    .Bind(order => PayAsync(order))
    .OnSuccess(receipt => SendReceiptAsync(receipt)) switch
{
    Receipt receipt => $"Paid {receipt.Total}",
    OutOfStock { Title: var title } => $"'{title}' will be back soon",
    Error error => error.Message
};
```

The same goes for a value that can be missing:

```csharp
string greeting = FindCustomer(1) switch
{
    Customer { Name: var name } => $"Hello, {name}!",
    None => "Hello, stranger!"
};
```

There is no `null` to check, no exception to catch, and no default branch: if you forget a case, the compiler tells you.

## Install

```shell
dotnet add package Bogoware.Monads
```

It works on .NET 10 and .NET 11, and has no dependencies. We recommend C# 15, the default on .NET 11, for the `switch` and the other new
syntax; in C# 14 `Match` does the same, and the analyzer reports what needs C# 15. See
[Installation](https://bogoware.github.io/Monads/getting-started/installation/).

## Why version 12

- **[Made for C# 15](https://bogoware.github.io/Monads/concepts/csharp-15/)**: unions, a closed hierarchy of errors, collection expressions.
- **[Fast](https://bogoware.github.io/Monads/guides/performance/)**: up to eight times faster than version 11 on sequences, half the time and
  memory for an asynchronous `Map`, and nothing allocated by a `switch`.
- **[Asynchronous all the way](https://bogoware.github.io/Monads/concepts/async-programming/)**: one `await` for a chain of synchronous and asynchronous steps.
- **[At home with LINQ](https://bogoware.github.io/Monads/guides/linq-queries/)**: queries on a `Result`, a `Maybe` and their tasks, which keep the error.
- **[An analyzer in the package](https://bogoware.github.io/Monads/guides/analyzer-rules/)**: it reports lost tasks and ignored results, and upgrades your code.

## Learn more

| | |
|---|---|
| [`Result<T>`](https://bogoware.github.io/Monads/concepts/result-monad/) | Operations that can fail |
| [`Maybe<T>`](https://bogoware.github.io/Monads/concepts/maybe-monad/) | Values that can be missing |
| [Errors](https://bogoware.github.io/Monads/concepts/error-types/) | The three kinds, and your own |
| [Railway-oriented programming](https://bogoware.github.io/Monads/guides/railway-oriented-programming/) | How to design a chain of steps |
| [Collections](https://bogoware.github.io/Monads/guides/working-with-collections/) | Sequences and asynchronous streams |
| [API reference](https://bogoware.github.io/Monads/api/) | Every type and method |

The [`sample`](https://github.com/bogoware/Monads/tree/rel/prod/sample) folder has a console, a web and a validation application.

## License

[MIT](https://github.com/bogoware/Monads/blob/rel/prod/LICENSE)
