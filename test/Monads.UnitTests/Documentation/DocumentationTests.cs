using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace Bogoware.Monads.UnitTests.Documentation;

/// <summary>
/// The C# examples of the site and of the README compile. They can use the shop of the file Shop.cs, which the pages do not
/// show, and what the examples before them on the page declare. A page marks an example that is not meant to compile with a comment that contains "not compiled" on the line before, and one that is for C# 14 with a comment that says so.
/// </summary>
public partial class DocumentationTests
{
    private const string USINGS =
        """
        #nullable enable
        #pragma warning disable CS8321
        using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Net.Http;
        using System.Text.Json; using System.Text.Json.Serialization; using System.Threading; using System.Threading.Tasks;
        using Bogoware.Monads;

        """;

    private static readonly string _repository = Path.GetFullPath(Path.Combine(ThisFolder(), "..", "..", ".."));
    private static readonly string _shop = File.ReadAllText(Path.Combine(ThisFolder(), "Shop.cs"));

    private static readonly MetadataReference[] _references =
        [.. ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator).Select(path => MetadataReference.CreateFromFile(path))];

    public static TheoryData<string> Pages =>
    [
        "README.md",
        .. Directory.EnumerateFiles(Path.Combine(_repository, "website/src/content/docs"), "*.mdx", SearchOption.AllDirectories)
            .Select(path => Path.GetRelativePath(_repository, path).Replace('\\', '/')).Order()
    ];

    [Theory]
    [MemberData(nameof(Pages))]
    public void Examples_compile(string page)
    {
        var text = File.ReadAllText(Path.Combine(_repository, page)).ReplaceLineEndings("\n");
        var problems = new List<string>();
        var (members, types) = ("", "");
        foreach (var match in Example().Matches(text).Where(match => !match.Groups["before"].Value.Contains("not compiled")))
        {
            var code = Unindent(match).Replace("using Bogoware.Monads;", "");
            var errors = Errors(code, "", "");
            if (errors is not [] && members + types != "") errors = Errors(code, members, types);

            // An example for C# 14 uses nothing of the ones before, which can be of C# 15
            if (errors is [] && match.Groups["before"].Value.Contains("C# 14")) errors = Errors(code, "", "", LanguageVersion.CSharp14);

            if (errors is not []) problems.Add($"{page}:{text.AsSpan(0, match.Groups["code"].Index).Count('\n') + 1}: {string.Join("; ", errors)}");
            else if (Compile(AsTypes(code, members, types)) is []) types += code + "\n";
            else if (Compile(AsMembers(code, members, types)) is []) members += code + "\n";
        }

        string.Join("\n", problems).Should().BeEmpty();
    }

    [Fact]
    public void Examples_of_the_home_compile()
    {
        var text = File.ReadAllText(Path.Combine(_repository, "website/src/components/home/text.ts"));
        var examples = HomeExample().Matches(text).Select(match => Placeholder().Replace(match.Groups["code"].Value, "text")).ToArray();

        examples.Should().HaveCount(2);
        examples.SelectMany(code => Compile(AsProgram(code), OutputKind.ConsoleApplication)).Should().BeEmpty();
    }

    [Theory]
    [MemberData(nameof(Pages))]
    public void Examples_are_marked_as_csharp(string page)
        => OtherFence().IsMatch(File.ReadAllText(Path.Combine(_repository, page))).Should().BeFalse("the examples marked as cs or c# are not compiled");

    /// <summary>An example can be statements, members of a class or types: it is right if it compiles as one of them.</summary>
    private static string[] Errors(string code, string members, string types, LanguageVersion version = LanguageVersion.CSharp15)
        => new[] { AsStatements(code, members, types), AsMembers(code, members, types), AsTypes(code, members, types) }
            .Select(file => Compile(file, OutputKind.DynamicallyLinkedLibrary, version)).MinBy(errors => errors.Length)!;

    private static string AsStatements(string code, string members, string types)
        => $"{USINGS} partial class Shop {{ {members} async Task Example() {{ await Task.Yield();\n{code}\n}} }} {types}";

    private static string AsMembers(string code, string members, string types) => $"{USINGS} partial class Shop {{ {members}\n{code}\n}} {types}";

    private static string AsTypes(string code, string members, string types) => $"{USINGS} partial class Shop {{ {members} }} {types}\n{code}";

    /// <summary>The examples of the home hold statements and declarations together, as a file with top-level statements does.</summary>
    private static string AsProgram(string code)
        => USINGS + code.Replace("using Bogoware.Monads;", "").Replace("public Result<User>", "Result<User>") + (code.Contains("public record") ? "" : """

            Result<string> ValidateEmail(string email) => email;
            Result<string> ValidatePassword(string password) => password;
            public record User(string Email, string Password);
            """);

    private static string[] Compile(string file) => Compile(file, OutputKind.DynamicallyLinkedLibrary);

    private static string[] Compile(string file, OutputKind kind, LanguageVersion version = LanguageVersion.CSharp15)
    {
        var options = new CSharpParseOptions(version);
        var compilation = CSharpCompilation.Create("Example",
            [CSharpSyntaxTree.ParseText(file, options), CSharpSyntaxTree.ParseText(USINGS + _shop, options)],
            _references, new CSharpCompilationOptions(kind));
        // CS8509 is a switch that forgets a case
        return [.. compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error || d.Id is "CS8509" or "CS8524").Select(d => $"{d.Id} {d.GetMessage()}")];
    }

    private static string Unindent(Match match)
        => match.Groups["code"].Value.Replace("\n" + match.Groups["indent"].Value, "\n");

    private static string ThisFolder([CallerFilePath] string path = "") => Path.GetDirectoryName(path)!;

    [GeneratedRegex(@"const \w+Code = [^`]*=> `(?<code>[^`]*)`")]
    private static partial Regex HomeExample();

    [GeneratedRegex(@"\$\{\w+\}")]
    private static partial Regex Placeholder();

    [GeneratedRegex(@"```(cs|c#|C#)(?!\w)")]
    private static partial Regex OtherFence();

    [GeneratedRegex(@"(?<before>[^\n]*)\n(?<indent> *)```csharp[^\n]*\n(?<code>.*?)\n *```", RegexOptions.Singleline)]
    private static partial Regex Example();
}
