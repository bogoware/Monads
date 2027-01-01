using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Bogoware.Monads.Analyzers;

/// <summary>Recognizes the types of the library and what they contain.</summary>
internal static class Library
{
    private const string NAME = "Bogoware.Monads";

    public static string HelpLink(string rule) => "https://bogoware.github.io/Monads/guides/analyzer-rules/#" + rule.ToLowerInvariant();

    extension(ISymbol? symbol)
    {
        public bool IsFromLibrary => symbol?.ContainingAssembly?.Name == NAME;
    }

    extension(ITypeSymbol? type)
    {
        public bool IsResult => type is INamedTypeSymbol { Name: "Result", Arity: 1, IsFromLibrary: true };

        public bool IsMaybe => type is INamedTypeSymbol { Name: "Maybe", Arity: 1, IsFromLibrary: true };

        public bool IsTask => type is INamedTypeSymbol { Name: "Task" or "ValueTask", Arity: 0 or 1 } task
            && task.ContainingNamespace.ToDisplayString() == "System.Threading.Tasks";

        public bool IsAsyncSequence => type is not null
            && (type.OriginalDefinition.MetadataName == "IAsyncEnumerable`1" || type.AllInterfaces.Any(i => i.MetadataName == "IAsyncEnumerable`1"));

        public bool IsSequence => type is IArrayTypeSymbol or { SpecialType: SpecialType.System_Collections_IEnumerable }
            || type?.AllInterfaces.Any(i => i.SpecialType == SpecialType.System_Collections_IEnumerable) == true;

        /// <summary>What a task, or a nullable, gives; any other type is itself.</summary>
        public ITypeSymbol? Awaited => type is INamedTypeSymbol { Arity: 1 } named && (type.IsTask || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T)
            ? named.TypeArguments[0]
            : type;

        /// <summary>The element of a sequence, ordinary or asynchronous; any other type is itself.</summary>
        public ITypeSymbol? Element => type is INamedTypeSymbol { Arity: 1, MetadataName: "IEnumerable`1" or "IAsyncEnumerable`1" } named
            ? named.TypeArguments[0]
            : type;
    }

    extension(ExpressionSyntax expression)
    {
        /// <summary>The name and what it is called on, for <c>a.Name</c> and for the <c>.Name</c> of <c>a?.Name</c>.</summary>
        public (SimpleNameSyntax Name, ExpressionSyntax Receiver)? Member => expression switch
        {
            MemberAccessExpressionSyntax access => (access.Name, access.Expression),
            MemberBindingExpressionSyntax binding => (binding.Name, binding.Ancestors().OfType<ConditionalAccessExpressionSyntax>()
                .First(conditional => conditional.WhenNotNull.Span.Contains(binding.Span)).Expression),
            _ => null
        };

        public ExpressionSyntax WithoutParentheses
        {
            get
            {
                while (expression is ParenthesizedExpressionSyntax parenthesized) expression = parenthesized.Expression;
                return expression;
            }
        }
    }
}
