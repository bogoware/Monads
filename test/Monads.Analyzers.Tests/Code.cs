using System.Collections.Immutable;
using Bogoware.Monads.CodeFixes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Bogoware.Monads.Analyzers.Tests;

/// <summary>Compiles code that uses the library, and runs the analyzers and the automatic fix on it.</summary>
internal static class Code
{
    private const string TEMPLATE =
        """
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Threading.Tasks;
        using Bogoware.Monads;

        class Snippet
        {
            Result<int> result;
            Maybe<string> maybe;
            Task<Result<int>> resultTask = null!;
            Task<Maybe<string>> maybeTask = null!;
            List<Result<int>> results = null!;
            List<Maybe<string>> maybes = null!;
            IAsyncEnumerable<Maybe<string>> stream = null!;
            Result<int> Property => result;

            static Result<int> Save(object? o = null) => 1;
            static Task<Result<int>> SaveAsync(object? o = null) => Task.FromResult(Save());
            static ValueTask<Result<int>> SaveValueAsync() => new(Save());
            static Task<int> LoadAsync(object o) => Task.FromResult(1);
            static ValueTask<int> LoadValueAsync(object o) => new(1);
            static int One() => 1;
            static void Log(object o) { }

            async Task Run()
            {
                await Task.Yield();
                STATEMENT
            }
        }
        """;

    private static readonly ImmutableArray<DiagnosticAnalyzer> _analyzers =
        [new TaskNotAwaitedAnalyzer(), new IgnoredResultAnalyzer(), new OldNameAnalyzer()];

    private static readonly MetadataReference[] _references =
        [.. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path))];

    /// <summary>A file with the statement inside a method, and values of each type to use in it.</summary>
    public static string WithStatement(string statement) => TEMPLATE.Replace("STATEMENT", statement);

    public static Project Project(params IEnumerable<string> files)
    {
        var project = new AdhocWorkspace().AddProject("Snippet", LanguageNames.CSharp)
            .WithParseOptions(new CSharpParseOptions(LanguageVersion.CSharp14))
            .WithCompilationOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable))
            .WithMetadataReferences(_references);
        foreach (var (i, file) in files.Index()) project = project.AddDocument($"{i}.cs", file).Project;
        return project;
    }

    /// <summary>The diagnostics of the three rules.</summary>
    public static async Task<ImmutableArray<Diagnostic>> Diagnostics(Project project)
    {
        var all = await (await project.GetCompilationAsync())!.WithAnalyzers(_analyzers).GetAnalyzerDiagnosticsAsync();
        all.Should().NotContain(d => d.Id == "AD0001", "an analyzer must not throw");
        return all;
    }

    /// <summary>The errors of the compiler.</summary>
    public static async Task<IEnumerable<Diagnostic>> Errors(Project project)
        => (await project.GetCompilationAsync())!.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error);

    /// <summary>Applies the automatic fixes, as "fix all in the project" does, until there is none left.</summary>
    public static async Task<Project> Fix(Project project)
    {
        var fix = new OldNameCodeFix();
        for (var i = 0; i < 200; i++)
        {
            var changed = false;
            foreach (var diagnostic in await Diagnostics(project))
            {
                if (!fix.FixableDiagnosticIds.Contains(diagnostic.Id)) continue;
                CodeAction? action = null;
                var document = project.GetDocument(diagnostic.Location.SourceTree)!;
                await fix.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (a, _) => action = a, CancellationToken.None));
                if (action is null) continue;
                var operation = (await action.GetOperationsAsync(CancellationToken.None)).OfType<ApplyChangesOperation>().Single();
                project = operation.ChangedSolution.GetProject(project.Id)!;
                changed = true;
                break;
            }

            if (!changed) return project;
        }

        throw new InvalidOperationException("The automatic fixes never end");
    }

    /// <summary>The statement after the automatic fixes.</summary>
    public static async Task<string> FixStatement(string statement)
    {
        var text = (await (await Fix(Project(WithStatement(statement)))).Documents.Single().GetTextAsync()).ToString();
        var (before, after) = (TEMPLATE[..TEMPLATE.IndexOf("STATEMENT")], TEMPLATE[(TEMPLATE.IndexOf("STATEMENT") + "STATEMENT".Length)..]);
        return text[before.Length..^after.Length];
    }
}
