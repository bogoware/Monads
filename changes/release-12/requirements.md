# Requirements of release 12 (from the owner, 2027-01-01)

- R1. The API is functional, elegant and coherent: same names and same rules on `Maybe`, `Result`, their tasks and sequences.
- R2. It uses C# 15: union types, closed hierarchies, collection expression arguments; and it is well integrated with LINQ.
- R3. It is faster and allocates less than 11.5.2, with measured figures.
- R4. The implementation is simpler than today.
- R5. It targets .NET 10 and .NET 11. A project on .NET 10 with C# 14, its default, can use everything except the `switch` patterns.
- R6. No call that compiles gives a silently wrong result (function returned instead of its result, task not awaited, error lost).
- R7. `null` is never a success; `Result` and `Maybe` are not sequences; `Error` is closed; `Value` is gone.
- R8. Async streams of `Maybe` (issue #5) and LINQ queries (issue #3) are supported.
- R9. The test suite is simpler and runs on Microsoft.Testing.Platform.
- R10. An analyzer inside the package reports an operation never awaited (error) and a `Result` ignored (warning), and renames version 11 calls automatically (issue #4).
- R11. The repository uses static analysis to keep the public API and the package under control.
- R12. Every improvement, performance included, is documented on the site and signaled as new or improved in 12, with a detailed upgrade guide. The site is published with the release.
- R13. Everything is done on `rel/12.0.0-rc`; draft PR #95 is merged only when the owner approves.

Maintained by one person with coding agents. Public NuGet package, MIT, no runtime dependencies.
