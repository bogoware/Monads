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
/// C# 14 does not know that Error is a closed class, and asks for a default case in a switch on its three kinds. This takes
/// the warning away where the three are there, so the same switch is complete in both versions.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class CompleteErrorSwitchSuppressor : DiagnosticSuppressor
{
    public const string ID = "BMON104";

    private static readonly string[] _kinds = ["LogicError", "RuntimeError", "AggregateError"];

    private static readonly SuppressionDescriptor _suppression = new(ID, "CS8509", "Error is a closed class: the switch covers its three kinds");

    public override ImmutableArray<SuppressionDescriptor> SupportedSuppressions => [_suppression];

    public override void ReportSuppressions(SuppressionAnalysisContext context)
    {
        if (context.Compilation is not CSharpCompilation compilation || compilation.LanguageVersion.HasUnions) return;

        foreach (var diagnostic in context.ReportedDiagnostics)
        {
            if (diagnostic.Location.SourceTree is not { } tree) continue;
            var node = tree.GetRoot(context.CancellationToken).FindNode(diagnostic.Location.SourceSpan, getInnermostNodeForTie: true)
                .FirstAncestorOrSelf<SwitchExpressionSyntax>();
            if (node is null || context.GetSemanticModel(tree).GetOperation(node, context.CancellationToken) is not ISwitchExpressionOperation operation) continue;
            if (operation.Value.Type is not { Name: "Error", IsFromLibrary: true }) continue;

            var covered = operation.Arms.Where(arm => arm.Guard is null).SelectMany(arm => Covered(arm.Pattern)).ToList();
            if (_kinds.All(kind => covered.Any(type => type is { IsFromLibrary: true } && type.Name == kind)))
                context.ReportSuppression(Suppression.Create(_suppression, diagnostic));
        }
    }

    /// <summary>The types that a pattern takes whole, without asking anything else of the error.</summary>
    private static IEnumerable<ITypeSymbol?> Covered(IPatternOperation pattern) => pattern switch
    {
        ITypePatternOperation type => [type.MatchedType],
        IDeclarationPatternOperation declaration => [declaration.MatchedType],
        IRecursivePatternOperation { PropertySubpatterns.IsEmpty: true, DeconstructionSubpatterns.IsEmpty: true } recursive => [recursive.MatchedType],
        IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } or => Covered(or.LeftPattern).Concat(Covered(or.RightPattern)),
        _ => []
    };
}
