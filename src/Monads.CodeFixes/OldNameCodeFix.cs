using System.Collections.Immutable;
using System.Composition;
using System.Linq;
using System.Threading.Tasks;
using Bogoware.Monads.Analyzers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static Microsoft.CodeAnalysis.CSharp.SyntaxFactory;

namespace Bogoware.Monads.CodeFixes;

/// <summary>Writes the name of version 12 in place of the one of version 11.</summary>
[ExportCodeFixProvider(LanguageNames.CSharp), Shared]
public sealed class OldNameCodeFix : CodeFixProvider
{
    // The same for every name, so that one "fix all" changes them all
    private const string ALL_NAMES = nameof(OldNameCodeFix);

    public override ImmutableArray<string> FixableDiagnosticIds => [OldNameAnalyzer.ID];

    public override FixAllProvider GetFixAllProvider() => WellKnownFixAllProviders.BatchFixer;

    public override async Task RegisterCodeFixesAsync(CodeFixContext context)
    {
        var root = await context.Document.GetSyntaxRootAsync(context.CancellationToken).ConfigureAwait(false);
        foreach (var diagnostic in context.Diagnostics)
        {
            if (root is null || !diagnostic.Properties.TryGetValue(OldNameAnalyzer.REPLACEMENT, out var replacement) || replacement is null) continue;
            if (root.FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true) is not SimpleNameSyntax name) continue;

            context.RegisterCodeFix(
                CodeAction.Create($"Use '{replacement}'", _ => Task.FromResult(context.Document.WithSyntaxRoot(Fix(root, name, replacement))), ALL_NAMES),
                diagnostic);
        }
    }

    private static SyntaxNode Fix(SyntaxNode root, SimpleNameSyntax name, string replacement)
    {
        if (replacement == OldNameAnalyzer.FIRST_FUNCTION)
        {
            var argument = name.FirstAncestorOrSelf<InvocationExpressionSyntax>()!.ArgumentList.Arguments[0].Expression;
            return root.ReplaceNode(argument, TakingTheValue(argument).WithTriviaFrom(argument));
        }

        if (name.FirstAncestorOrSelf<BaseTypeSyntax>() is { Parent.Parent: TypeDeclarationSyntax error } baseType)
            return root.ReplaceNode(error, ExtendingLogicError(error, baseType, name));

        if (!replacement.EndsWith("()"))
            return root.ReplaceToken(name.Identifier, Identifier(replacement).WithTriviaFrom(name.Identifier));

        // A property becomes a call: the name is the last part of 'result.Value' and of '.Value' in 'result?.Value'
        var member = (ExpressionSyntax)name.Parent!;
        var renamed = member.ReplaceNode(name, IdentifierName(replacement.Substring(0, replacement.Length - 2)));
        return root.ReplaceNode(member, InvocationExpression(renamed.WithoutTrailingTrivia()).WithTrailingTrivia(member.GetTrailingTrivia()));
    }

    /// <summary>LogicError takes the message, so a constructor that has one passes it.</summary>
    private static SyntaxNode ExtendingLogicError(TypeDeclarationSyntax error, BaseTypeSyntax baseType, SimpleNameSyntax name)
    {
        var type = baseType.Type.ReplaceNode(name, IdentifierName("LogicError"));
        BaseTypeSyntax renamed = HasMessage(error.ParameterList)
            ? PrimaryConstructorBaseType(type.WithoutTrailingTrivia(), Message()).WithTrailingTrivia(baseType.GetTrailingTrivia())
            : SimpleBaseType(type).WithTriviaFrom(baseType);
        var constructors = error.Members.OfType<ConstructorDeclarationSyntax>().Where(c => c.Initializer is null && HasMessage(c.ParameterList));

        return error.ReplaceNodes(constructors.Cast<SyntaxNode>().Append(baseType), (node, _) => node is ConstructorDeclarationSyntax constructor
            ? constructor
                .WithParameterList(constructor.ParameterList.WithoutTrailingTrivia())
                .WithInitializer(ConstructorInitializer(SyntaxKind.BaseConstructorInitializer, Message())
                    .WithColonToken(Token(SyntaxKind.ColonToken).WithLeadingTrivia(Space).WithTrailingTrivia(Space))
                    .WithTrailingTrivia(constructor.ParameterList.GetTrailingTrivia()))
            : renamed);

        static bool HasMessage(ParameterListSyntax? parameters) => parameters?.Parameters.Any(p => p.Identifier.Text == "message") == true;
        static ArgumentListSyntax Message() => ArgumentList(SingletonSeparatedList(Argument(IdentifierName("message"))));
    }

    private static ExpressionSyntax TakingTheValue(ExpressionSyntax argument)
    {
        var parameter = Parameter(Identifier("_").WithTrailingTrivia(Space));
        return argument is ParenthesizedLambdaExpressionSyntax lambda
            ? SimpleLambdaExpression(lambda.Modifiers, parameter, lambda.Block, lambda.ExpressionBody).WithArrowToken(lambda.ArrowToken)
            : SimpleLambdaExpression(parameter, argument.WithoutTrivia()).WithArrowToken(Token(SyntaxKind.EqualsGreaterThanToken).WithTrailingTrivia(Space));
    }
}
