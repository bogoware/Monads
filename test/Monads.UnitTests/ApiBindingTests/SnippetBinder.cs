using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Bogoware.Monads.UnitTests.ApiBindingTests;

/// <summary>
/// Compiles a call as a user of the library would, and tells the type it binds to or the error it gives.
/// The references are those of the running framework, so the same call is checked against each target.
/// </summary>
internal static class SnippetBinder
{
    private const string TEMPLATE =
        """
        #nullable enable
        using System;
        using System.Collections.Generic;
        using System.Linq;
        using System.Threading;
        using System.Threading.Tasks;
        using Bogoware.Monads;

        class Animal { }
        class Dog : Animal { }

        class Snippet
        {
            static List<string> list = null!;
            static string[] array = null!;
            static IEnumerable<string> sequence = null!;
            static List<int> ints = null!;
            static List<int?> nullableInts = null!;
            static List<Maybe<string>> maybes = null!;
            static IAsyncEnumerable<Maybe<string>> stream = null!;
            static IAsyncEnumerable<IMaybe> interfaceStream = null!;
            static Maybe<string> maybe;
            static Maybe<int> maybeInt;
            static Maybe<Dog> maybeDog;
            static Task<Maybe<string>> maybeTask = null!;
            static Result<int> result;
            static Task<Result<int>> resultTask = null!;
            static Result<string> resultText;
            static List<Result<int>> results = null!;
            static int? nullableInt = null;
            static string? nullableString = null;

            static int Length(string s) => s.Length;
            static int? NullableLength(string s) => s.Length;
            static string Overloaded() => "";
            static string Overloaded(string s) => s;
            static Error MakeError() => new LogicError("error");
            static Task<Error> MakeErrorAsync() => Task.FromResult(MakeError());
            static Task<string> Load(string s) => Task.FromResult(s);
            static ValueTask<string> LoadWithToken(string s, CancellationToken token) => new(s);
            static ValueTask<int> Twice(int i) => new(i * 2);
            static ValueTask Save(int i) => default;
            static ValueTask SaveResult(Result<int> r) => default;
            static LogicError NewError() => new("error");

            static void Run()
            {
                var bound = EXPRESSION;
            }
        }
        """;

    private static readonly SymbolDisplayFormat _typeFormat = SymbolDisplayFormat.MinimallyQualifiedFormat
        .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.UseSpecialTypes);

    private static readonly MetadataReference[] _references =
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!)
        .Split(Path.PathSeparator)
        .Select(path => (MetadataReference)MetadataReference.CreateFromFile(path))
        .ToArray();

    /// <summary>Returns the type of the expression, or the ID of the first compilation error.</summary>
    public static string Bind(string expression, LanguageVersion languageVersion)
    {
        var compilation = Compile(expression, languageVersion);
        var tree = compilation.SyntaxTrees.Single();

        var error = compilation.GetDiagnostics().FirstOrDefault(d => d.Severity == DiagnosticSeverity.Error);
        if (error is not null) return error.Id;

        var bound = tree.GetRoot().DescendantNodes().OfType<VariableDeclaratorSyntax>()
            .Single(v => v.Identifier.Text == "bound");
        var symbol = (ILocalSymbol)compilation.GetSemanticModel(tree).GetDeclaredSymbol(bound)!;
        return symbol.Type.ToDisplayString(_typeFormat);
    }

    /// <summary>Returns the IDs of the warnings of the expression, without those of the unused fields of the template.</summary>
    public static IEnumerable<string> Warnings(string expression, LanguageVersion languageVersion)
        => Compile(expression, languageVersion).GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Warning && d.Id is not ("CS0169" or "CS0649" or "CS0414" or "CS0219"))
            .Select(d => d.Id);

    /// <summary>Returns the IDs of the nullability warnings of the expression.</summary>
    public static IEnumerable<string> NullabilityWarnings(string expression, LanguageVersion languageVersion)
        => Warnings(expression, languageVersion).Where(id => id.StartsWith("CS86"));

    /// <summary>Returns the IDs of the errors of a type declaration.</summary>
    public static IEnumerable<string> DeclarationErrors(string declaration, LanguageVersion languageVersion)
        => Compile($"1;}} }} {declaration} class Rest {{ void M() {{ int x = 1", languageVersion).GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.Id);

    private static CSharpCompilation Compile(string expression, LanguageVersion languageVersion)
    {
        var tree = CSharpSyntaxTree.ParseText(
            TEMPLATE.Replace("EXPRESSION", expression), new CSharpParseOptions(languageVersion));
        return CSharpCompilation.Create(
            "Snippet", [tree], _references, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
    }
}
