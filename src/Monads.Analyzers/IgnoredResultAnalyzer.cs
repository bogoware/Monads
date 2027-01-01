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
        context.RegisterOperationAction(AnalyzeReturn, OperationKind.Return);
        context.RegisterOperationAction(AnalyzeMethodGroup, OperationKind.DelegateCreation);
    }

    private static void AnalyzeStatement(OperationAnalysisContext context)
    {
        var operation = ((IExpressionStatementOperation)context.Operation).Operation;
        if (operation is IAssignmentOperation) return;
        Report(context, operation.Syntax, operation.Type);
    }

    // OnSuccess(order => SaveAsync(order)) takes a function that returns a Task, and loses the Result inside it. So does a
    // method that returns a Task
    private static void AnalyzeReturn(OperationAnalysisContext context)
    {
        if (((IReturnOperation)context.Operation).ReturnedValue is IConversionOperation { IsImplicit: true, Operand: var value } conversion
            && IsPlainTask(conversion.Type))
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
        // Task.WhenAll gives an array
        var content = type.Awaited.Awaited;
        if (!content.IsResult && !(content is IArrayTypeSymbol array && array.ElementType.IsResult)) return;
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
                case ConditionalAccessExpressionSyntax conditional:
                    expression = conditional.WhenNotNull;
                    continue;
                case InvocationExpressionSyntax call when call.Expression.Member is var (name, receiver):
                    var operation = model.GetSymbolInfo(call).Symbol as IMethodSymbol;
                    switch (name.Identifier.Text)
                    {
                        case "ConfigureAwait":
                            break;
                        case "OnFailure" when operation.IsFromLibrary:
                        case "OnEither" when operation.IsFromLibrary && TakesTheResult(operation!):
                            return true;
                        case "OnSuccess" or "OnEither" when operation.IsFromLibrary:
                            hasSideEffect = true;
                            break;
                        default:
                            return false;
                    }

                    expression = receiver;
                    continue;
                default:
                    return hasSideEffect && model.GetSymbolInfo(expression).Symbol
                        is ILocalSymbol or IParameterSymbol or IFieldSymbol or IPropertySymbol;
            }
        }
    }

    // OnEither(() => ...) does not know which case it is
    private static bool TakesTheResult(IMethodSymbol operation)
        => (operation.Parameters.LastOrDefault()?.Type as INamedTypeSymbol)?.DelegateInvokeMethod?.Parameters.Length > 0;
}
