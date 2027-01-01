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

        class Service
        {
            public Result<int> Save(object? o = null) => 1;
        }

        /// <summary>A query builder, which is not a sequence and has a Where of its own.</summary>
        class Query
        {
            public Query Where(Func<string, bool> predicate) => this;
        }

        static class Extensions
        {
            public static bool IsEmpty(this string? s) => string.IsNullOrEmpty(s);
        }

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
        [new TaskNotAwaitedAnalyzer(), new IgnoredResultAnalyzer(), new OldNameAnalyzer(), new NewerLanguageAnalyzer()];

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

    /// <summary>The diagnostics of the rules.</summary>
    public static async Task<ImmutableArray<Diagnostic>> Diagnostics(Project project)
    {
        var all = await (await project.GetCompilationAsync())!.WithAnalyzers(_analyzers).GetAnalyzerDiagnosticsAsync();
        all.Should().NotContain(d => d.Id == "AD0001", "an analyzer must not throw");
        return all;
    }

    /// <summary>The warnings of the compiler on a switch that is not complete, after the suppressor.</summary>
    public static async Task<IEnumerable<string>> IncompleteSwitches(Project project)
        => (await (await project.GetCompilationAsync())!.WithAnalyzers([new CompleteErrorSwitchSuppressor()]).GetAllDiagnosticsAsync())
            .Where(d => d is { Id: "CS8509", IsSuppressed: false }).Select(d => d.Id);

    /// <summary>The errors of the compiler.</summary>
    public static async Task<IEnumerable<Diagnostic>> Errors(Project project)
        => (await project.GetCompilationAsync())!.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error);

    /// <summary>Runs "fix all in the project", as the editor and "dotnet format" do, until it changes nothing.</summary>
    public static async Task<Project> Fix(Project project)
    {
        var fix = new OldNameCodeFix();
        for (var i = 0; i < 10; i++)
        {
            var actions = new List<CodeAction>();
            foreach (var diagnostic in (await Diagnostics(project)).Where(d => fix.FixableDiagnosticIds.Contains(d.Id)))
            {
                var document = project.GetDocument(diagnostic.Location.SourceTree)!;
                await fix.RegisterCodeFixesAsync(new CodeFixContext(document, diagnostic, (a, _) => actions.Add(a), CancellationToken.None));
            }

            if (actions is []) return project;

            var all = await fix.GetFixAllProvider().GetFixAsync(new FixAllContext(project.Documents.First(), fix, FixAllScope.Project,
                actions[0].EquivalenceKey, fix.FixableDiagnosticIds, new AllDiagnostics(), CancellationToken.None));
            project = (await all!.GetOperationsAsync(CancellationToken.None)).OfType<ApplyChangesOperation>().Single().ChangedSolution.GetProject(project.Id)!;
        }

        throw new InvalidOperationException("The automatic fixes never end");
    }

    private sealed class AllDiagnostics : FixAllContext.DiagnosticProvider
    {
        public override async Task<IEnumerable<Diagnostic>> GetAllDiagnosticsAsync(Project project, CancellationToken cancellationToken) => await Diagnostics(project);

        public override async Task<IEnumerable<Diagnostic>> GetDocumentDiagnosticsAsync(Document document, CancellationToken cancellationToken)
        {
            var tree = await document.GetSyntaxTreeAsync(cancellationToken);
            return (await Diagnostics(document.Project)).Where(d => d.Location.SourceTree == tree);
        }

        public override Task<IEnumerable<Diagnostic>> GetProjectDiagnosticsAsync(Project project, CancellationToken cancellationToken)
            => Task.FromResult<IEnumerable<Diagnostic>>([]);
    }

    /// <summary>The statement after the automatic fixes.</summary>
    public static async Task<string> FixStatement(string statement)
    {
        var text = (await (await Fix(Project(WithStatement(statement)))).Documents.Single().GetTextAsync()).ToString();
        var (before, after) = (TEMPLATE[..TEMPLATE.IndexOf("STATEMENT")], TEMPLATE[(TEMPLATE.IndexOf("STATEMENT") + "STATEMENT".Length)..]);
        return text[before.Length..^after.Length];
    }
}
