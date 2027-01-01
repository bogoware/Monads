using System.Linq;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Bogoware.Monads.Analyzers;

/// <summary>BMON002: a call gives a Result, and nobody looks at it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class IgnoredResultAnalyzer : DiagnosticAnalyzer
{
    public const string ID = "BMON002";

    private static readonly DiagnosticDescriptor _rule = new(
        ID,
        "A Result that is ignored",
        "The '{0}' is ignored, and so is its failure",
        "Usage",
        DiagnosticSeverity.Warning,
        isEnabledByDefault: true,
        description: "Handle the failure with a switch, Match, OnFailure or ThrowIfFailure, or assign the result to '_' to ignore it on purpose.",
        helpLinkUri: Library.HelpLink(ID));

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(AnalyzeStatement, OperationKind.ExpressionStatement);
        context.RegisterOperationAction(AnalyzeLambda, OperationKind.AnonymousFunction);
        context.RegisterOperationAction(AnalyzeMethodGroup, OperationKind.DelegateCreation);
    }

    private static void AnalyzeStatement(OperationAnalysisContext context)
    {
        var operation = ((IExpressionStatementOperation)context.Operation).Operation;
        if (operation is IAssignmentOperation) return;
        Report(context, operation.Syntax, operation.Type);
    }

    // OnSuccess(order => SaveAsync(order)) takes a function that returns a Task, and loses the Result inside it
    private static void AnalyzeLambda(OperationAnalysisContext context)
    {
        var lambda = (IAnonymousFunctionOperation)context.Operation;
        if (lambda.Symbol.IsAsync || !IsPlainTask(lambda.Symbol.ReturnType)) return;

        foreach (var returned in lambda.Body.Operations.OfType<IReturnOperation>())
            if (returned.ReturnedValue is IConversionOperation { Operand: var value })
                Report(context, value.Syntax, value.Type);
    }

    private static void AnalyzeMethodGroup(OperationAnalysisContext context)
    {
        var creation = (IDelegateCreationOperation)context.Operation;
        if (creation.Target is not IMethodReferenceOperation method) return;
        if (!IsPlainTask((creation.Type as INamedTypeSymbol)?.DelegateInvokeMethod?.ReturnType)) return;
        Report(context, method.Syntax, method.Method.ReturnType);
    }

    private static bool IsPlainTask(ITypeSymbol? type) => type.IsTask && ((INamedTypeSymbol)type!).Arity == 0;

    private static void Report(OperationAnalysisContext context, SyntaxNode syntax, ITypeSymbol? type)
    {
        if (!type.Awaited.Awaited.IsResult) return;
        var model = context.Operation.SemanticModel!;
        if (syntax is ExpressionSyntax expression && IsHandled(expression, model)) return;

        context.ReportDiagnostic(Diagnostic.Create(_rule, syntax.GetLocation(), type!.ToMinimalDisplayString(model, syntax.SpanStart)));
    }

    /// <summary>
    /// A chain that ends with side effects is handled if one of them is for the failure, or if it starts from a variable,
    /// which other code can look at.
    /// </summary>
    private static bool IsHandled(ExpressionSyntax expression, SemanticModel model)
    {
        var hasSideEffect = false;
        while (true)
        {
            expression = expression.WithoutParentheses;
            switch (expression)
            {
                case AwaitExpressionSyntax awaited:
                    expression = awaited.Expression;
                    continue;
                case InvocationExpressionSyntax { Expression: MemberAccessExpressionSyntax access }:
                    switch (access.Name.Identifier.Text)
                    {
                        case "ConfigureAwait":
                            break;
                        case "OnFailure" or "OnEither" when model.GetSymbolInfo(expression).Symbol.IsFromLibrary:
                            return true;
                        case "OnSuccess" when model.GetSymbolInfo(expression).Symbol.IsFromLibrary:
                            hasSideEffect = true;
                            break;
                        default:
                            return false;
                    }

                    expression = access.Expression;
                    continue;
                default:
                    return hasSideEffect && model.GetSymbolInfo(expression).Symbol
                        is ILocalSymbol or IParameterSymbol or IFieldSymbol or IPropertySymbol;
            }
        }
    }
}
