using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Bogoware.Monads.Analyzers;

/// <summary>
/// BMON004: a form that needs C# 15, in a project that is compiled with C# 14. A pattern on a Result or a Maybe then tests the
/// struct, and not the value or the error inside it: some patterns do not compile, others compile and give the wrong answer.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class NewerLanguageAnalyzer : DiagnosticAnalyzer
{
    public const string ID = "BMON004";

    private static readonly DiagnosticDescriptor _rule = new(
        ID,
        "A form that needs C# 15",
        "{0}: use {1}, or C# 15 with the .NET 11 SDK",
        "Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Result and Maybe are unions, and only C# 15 looks at what is inside a union. In C# 14 the same code does not compile, or gives another answer.",
        helpLinkUri: Library.HelpLink(ID));

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            if (start.Compilation is not CSharpCompilation compilation || compilation.LanguageVersion.HasUnions) return;
            start.RegisterOperationAction(AnalyzeTest, OperationKind.IsType, OperationKind.IsPattern, OperationKind.Switch, OperationKind.SwitchExpression);
            start.RegisterSyntaxNodeAction(AnalyzeCollection, SyntaxKind.CollectionExpression);
        });
    }

    // One report for each 'is' and for each 'switch', whatever the number of its cases
    private static void AnalyzeTest(OperationAnalysisContext context)
    {
        var union = context.Operation switch
        {
            IIsTypeOperation test when LooksInside(test.ValueOperand.Type, test.TypeOperand) => test.ValueOperand.Type,
            IIsPatternOperation test => UnionOf([test.Pattern]),
            ISwitchExpressionOperation test => UnionOf(test.Arms.Select(arm => arm.Pattern)),
            ISwitchOperation test => UnionOf(test.Cases.SelectMany(c => c.Clauses).OfType<IPatternCaseClauseOperation>().Select(c => c.Pattern))
                ?? (test.Cases.SelectMany(c => c.Clauses).OfType<ISingleValueCaseClauseOperation>().Any(c => !IsNullOfNullable(test.Value.Type, c.Value)) && IsUnion(test.Value.Type) ? test.Value.Type : null),
            _ => null
        };
        if (union is null) return;

        var syntax = context.Operation.Syntax;
        var location = syntax is SwitchStatementSyntax statement ? statement.Expression.GetLocation()
            : syntax is SwitchExpressionSyntax expression ? expression.GoverningExpression.GetLocation()
            : syntax.GetLocation();
        var name = union.ToMinimalDisplayString(context.Operation.SemanticModel!, syntax.SpanStart);
        context.ReportDiagnostic(Diagnostic.Create(_rule, location,
            $"Before C# 15 this tests the '{name}' itself, and not what is inside it",
            union.Awaited.IsResult ? "Match, IsSuccess or IsFailure" : "Match, IsSome or IsNone"));
    }

    private static ITypeSymbol? UnionOf(IEnumerable<IPatternOperation> patterns)
        => patterns.SelectMany(pattern => pattern.DescendantsAndSelf()).OfType<IPatternOperation>()
            .FirstOrDefault(pattern => pattern switch
            {
                // These ask the same question in both versions: 'var x', '_', '{ }', '{ IsSuccess: true }', 'not ...', '... or ...'
                IDiscardPatternOperation or INegatedPatternOperation or IBinaryPatternOperation => false,
                IDeclarationPatternOperation { MatchesNull: true } => false,
                IConstantPatternOperation constant when IsNullOfNullable(constant.InputType, constant.Value) => false,
                IRecursivePatternOperation recursive when !WritesType(recursive.Syntax) => false,
                IDeclarationPatternOperation declaration => LooksInside(declaration.InputType, declaration.MatchedType),
                IRecursivePatternOperation recursive => LooksInside(recursive.InputType, recursive.MatchedType),
                ITypePatternOperation type => LooksInside(type.InputType, type.MatchedType),
                _ => IsUnion(pattern.InputType)
            })?.InputType;

    /// <summary>A <c>Result&lt;T&gt;?</c> that is <c>null</c> has no union to look into.</summary>
    private static bool IsNullOfNullable(ITypeSymbol? input, IOperation value)
        => input?.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T && value.ConstantValue is { HasValue: true, Value: null };

    private static bool WritesType(SyntaxNode pattern) => pattern is RecursivePatternSyntax { Type: not null };

    /// <summary>A test for <c>object</c> is true in both versions.</summary>
    private static bool LooksInside(ITypeSymbol? input, ITypeSymbol? type) => IsUnion(input) && type?.SpecialType != SpecialType.System_Object;

    private static bool IsUnion(ITypeSymbol? type) => !type.IsTask && (type.Awaited.IsResult || type.Awaited.IsMaybe);

    private static void AnalyzeCollection(SyntaxNodeAnalysisContext context)
    {
        if (((CollectionExpressionSyntax)context.Node).Elements.FirstOrDefault() is not ExpressionElementSyntax
            {
                Expression: InvocationExpressionSyntax { Expression: IdentifierNameSyntax { Identifier.Text: "with" } } with
            }) return;
        if (context.SemanticModel.GetTypeInfo(context.Node).ConvertedType is not { Name: "AggregateError", IsFromLibrary: true }) return;
        context.ReportDiagnostic(Diagnostic.Create(_rule, with.GetLocation(),
            "'with(...)' in a collection expression is of C# 15", "AggregateError.Create(message, [...])"));
    }
}
