using System.Linq;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;

namespace Bogoware.Monads.Analyzers;

/// <summary>BMON001: an operation puts a task inside a Maybe or a Result, where nobody awaits it.</summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class TaskNotAwaitedAnalyzer : DiagnosticAnalyzer
{
    public const string ID = "BMON001";

    private static readonly DiagnosticDescriptor _rule = new(
        ID,
        "A task that nobody awaits",
        "'{0}' gives a '{1}': nobody awaits the task inside it, and its exception is lost",
        "Usage",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "The function returns a task that this operation does not await. Use a function that returns a Task, or await it first.",
        helpLinkUri: Library.HelpLink(ID));

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterOperationAction(Analyze, OperationKind.Invocation);
    }

    private static void Analyze(OperationAnalysisContext context)
    {
        var call = (IInvocationOperation)context.Operation;
        // Some, From and Success are given a task by name: who writes them sees it
        if (!call.TargetMethod.IsFromLibrary || call.TargetMethod.Name is "Some" or "From" or "Success") return;

        if (!HoldsTask(call.Type)) return;
        // The task was already there: this call did not put it inside, and may be the one that takes care of it
        if ((call.Syntax as InvocationExpressionSyntax)?.Expression is MemberAccessExpressionSyntax { Expression: var receiver }
            && HoldsTask(call.SemanticModel!.GetTypeInfo(receiver).Type)) return;
        if (!call.Arguments.Any(argument => GivesTask(argument.Value))) return;

        context.ReportDiagnostic(Diagnostic.Create(_rule, call.Syntax.GetLocation(), call.TargetMethod.Name,
            call.Type!.ToMinimalDisplayString(call.SemanticModel!, call.Syntax.SpanStart)));
    }

    private static bool HoldsTask(ITypeSymbol? type)
        => type.Awaited.Element is INamedTypeSymbol monad && (monad.IsMaybe || monad.IsResult) && monad.TypeArguments[0].IsTask;

    private static bool GivesTask(IOperation argument)
        => argument.Type.IsTask || (argument.Type as INamedTypeSymbol)?.DelegateInvokeMethod?.ReturnType.IsTask == true;
}
