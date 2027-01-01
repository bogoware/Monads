# Progress: release 12

| Task | State | Commit | Proof |
|---|---|---|---|
| 1.1 | done | 510fb3b | the 147 calls of the matrix that must bind give the same types when compiled by the .NET 10 SDK (C# 14) |
| 1.2 | done | 71ac52b | the checks of PR #95 pass |
| 1.3 | done | 71ac52b | 593 cases pass on .NET 10 and on .NET 11 |
| 1.4 | done | 510fb3b | a `switch` on the three errors has no warning, one without `AggregateError` has it |
| 1.5 | done | 510fb3b | tests of `switch`, `default` and `null`; 0 bytes allocated by eight matches |
| 1.6 | done | 3f936a2 | ten laws pass on 100 random cases each |

## Choices
- The LINQ operators on a value came with 1.5 instead of increment 2: without them the types could not stop being
  sequences and keep the query syntax. Those on tasks stay in increment 2.
- `AggregateError` has a `GetEnumerator`, which a collection expression needs, and does not implement
  `IEnumerable<Error>`: `new AggregateError(aggregate)` would have taken the inner errors instead of the error.
- The .NET 11 SDK is installed for the user in `~/.dotnet`, without administrator rights.
