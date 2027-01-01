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
            if (Fix(root, name, replacement) is not { } fixedRoot) continue;

            context.RegisterCodeFix(
                CodeAction.Create($"Use '{replacement}'", _ => Task.FromResult(context.Document.WithSyntaxRoot(fixedRoot)), ALL_NAMES),
                diagnostic);
        }
    }

    /// <summary>The file after the fix, or <c>null</c> if the fix cannot write all that is needed.</summary>
    private static SyntaxNode? Fix(SyntaxNode root, SimpleNameSyntax name, string replacement)
    {
        if (replacement is OldNameAnalyzer.FIRST_FUNCTION or OldNameAnalyzer.FIRST_FUNCTION_CALL)
        {
            var argument = name.FirstAncestorOrSelf<InvocationExpressionSyntax>()!.ArgumentList.Arguments[0].Expression;
            return root.ReplaceNode(argument, TakingTheValue(argument, replacement == OldNameAnalyzer.FIRST_FUNCTION_CALL).WithTriviaFrom(argument));
        }

        if (name.FirstAncestorOrSelf<BaseTypeSyntax>() is { Parent.Parent: TypeDeclarationSyntax error } baseType && baseType.Type.Span.Contains(name.Span))
            return ExtendingLogicError(error, baseType, name) is { } extending ? root.ReplaceNode(error, extending) : null;

        if (!replacement.EndsWith("()"))
            return root.ReplaceToken(name.Identifier, Identifier(replacement).WithTriviaFrom(name.Identifier));

        // A property becomes a call: the name is the last part of 'result.Value' and of '.Value' in 'result?.Value'
        var member = (ExpressionSyntax)name.Parent!;
        var renamed = member.ReplaceNode(name, IdentifierName(replacement.Substring(0, replacement.Length - 2)));
        return root.ReplaceNode(member, InvocationExpression(renamed.WithoutTrailingTrivia()).WithTrailingTrivia(member.GetTrailingTrivia()));
    }

    /// <summary>LogicError takes the message: every constructor has to pass it, or the class does not compile.</summary>
    private static SyntaxNode? ExtendingLogicError(TypeDeclarationSyntax error, BaseTypeSyntax baseType, SimpleNameSyntax name)
    {
        var type = baseType.Type.ReplaceNode(name, IdentifierName("LogicError"));
        if (error.ParameterList is not null)
        {
            if (MessageOf(error.ParameterList) is not { } message) return null;
            return error.ReplaceNode(baseType,
                PrimaryConstructorBaseType(type.WithoutTrailingTrivia(), message).WithTrailingTrivia(baseType.GetTrailingTrivia()));
        }

        var constructors = error.Members.OfType<ConstructorDeclarationSyntax>()
            .Where(c => !c.Initializer.IsKind(SyntaxKind.ThisConstructorInitializer) && !c.Modifiers.Any(SyntaxKind.StaticKeyword)).ToList();
        if (constructors.Count == 0 || constructors.Any(c => c.Initializer is not null || MessageOf(c.ParameterList) is null)) return null;

        return error.ReplaceNodes(constructors.Cast<SyntaxNode>().Append(baseType), (node, _) => node is ConstructorDeclarationSyntax constructor
            ? constructor
                .WithParameterList(constructor.ParameterList.WithoutTrailingTrivia())
                .WithInitializer(ConstructorInitializer(SyntaxKind.BaseConstructorInitializer, MessageOf(constructor.ParameterList)!)
                    .WithColonToken(Token(SyntaxKind.ColonToken).WithLeadingTrivia(Space).WithTrailingTrivia(Space))
                    .WithTrailingTrivia(constructor.ParameterList.GetTrailingTrivia()))
            : SimpleBaseType(type).WithTriviaFrom(baseType));
    }

    /// <summary>The parameter to pass as the message: the one with that name, or the only text.</summary>
    private static ArgumentListSyntax? MessageOf(ParameterListSyntax parameters)
    {
        var texts = parameters.Parameters.Where(p => p.Type is PredefinedTypeSyntax { Keyword.RawKind: (int)SyntaxKind.StringKeyword }).ToList();
        var message = texts.FirstOrDefault(p => p.Identifier.Text == "message") ?? (texts.Count == 1 ? texts[0] : null);
        return message is null ? null : ArgumentList(SingletonSeparatedList(Argument(IdentifierName(message.Identifier.Text))));
    }

    private static ExpressionSyntax TakingTheValue(ExpressionSyntax argument, bool isFunction)
    {
        var parameter = Parameter(Identifier("_").WithTrailingTrivia(Space));
        if (argument is ParenthesizedLambdaExpressionSyntax lambda)
            return SimpleLambdaExpression(lambda.Modifiers, parameter, lambda.Block, lambda.ExpressionBody).WithArrowToken(lambda.ArrowToken);

        var body = argument.WithoutTrivia();
        if (isFunction) body = InvocationExpression(body is NameSyntax or MemberAccessExpressionSyntax ? body : ParenthesizedExpression(body));
        return SimpleLambdaExpression(parameter, body).WithArrowToken(Token(SyntaxKind.EqualsGreaterThanToken).WithTrailingTrivia(Space));
    }
}
