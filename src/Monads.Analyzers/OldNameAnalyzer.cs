using System.Linq;
using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;

namespace Bogoware.Monads.Analyzers;

/// <summary>
/// BMON003: a name of version 11. The code does not compile, so the types are known only in part: a name that the compiler
/// resolves is never reported, apart from the ones that the library keeps only to report them.
/// </summary>
[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class OldNameAnalyzer : DiagnosticAnalyzer
{
    public const string ID = "BMON003";

    /// <summary>The property of the diagnostic that says what the automatic fix writes. Without it there is no fix.</summary>
    public const string REPLACEMENT = "Replacement";

    /// <summary>The value of <see cref="REPLACEMENT"/> for a <c>Match</c> whose first function takes no value.</summary>
    public const string FIRST_FUNCTION = "_ =>";

    /// <summary>As <see cref="FIRST_FUNCTION"/>, when the argument is a function to call and not a value.</summary>
    public const string FIRST_FUNCTION_CALL = "_ => ()";

    private static readonly string[] _names =
    [
        "IfSuccess", "IfFailure", "IfSome", "IfNone", "Execute", "ToMaybe", "Where", "WhereNot", "Value", "Error", "Map", "RecoverWith", "Match"
    ];

    private static readonly DiagnosticDescriptor _rule = new(
        ID,
        "A name of version 11",
        "{0} is of version 11: use {1}",
        "Upgrade",
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        description: "Version 12 has another name for this, or another way to say it.",
        helpLinkUri: Library.HelpLink(ID));

    public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics => [_rule];

    public override void Initialize(AnalysisContext context)
    {
        context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
        context.EnableConcurrentExecution();
        context.RegisterCompilationStartAction(start =>
        {
            if (start.Compilation.GetTypeByMetadataName("Bogoware.Monads.Result`1") is not { IsFromLibrary: true }) return;
            start.RegisterSyntaxNodeAction(AnalyzeMember, SyntaxKind.SimpleMemberAccessExpression, SyntaxKind.MemberBindingExpression);
            start.RegisterSyntaxNodeAction(AnalyzeBase, SyntaxKind.ClassDeclaration, SyntaxKind.RecordDeclaration);
        });
    }

    private static void AnalyzeBase(SyntaxNodeAnalysisContext context)
    {
        if (((TypeDeclarationSyntax)context.Node).BaseList?.Types.FirstOrDefault()?.Type is not { } type) return;
        if (context.SemanticModel.GetTypeInfo(type).Type is not { Name: "Error", IsFromLibrary: true }) return;
        if (context.Compilation.AssemblyName == "Bogoware.Monads") return;
        var name = type is QualifiedNameSyntax qualified ? qualified.Right : type;
        Report(context, name, "A class that extends Error", "LogicError", "LogicError");
    }

    private static void AnalyzeMember(SyntaxNodeAnalysisContext context)
    {
        var node = (ExpressionSyntax)context.Node;
        if (node.Member is not var (name, receiver)) return;
        var old = name.Identifier.Text;
        if (!_names.Contains(old)) return;

        var model = context.SemanticModel;
        var info = model.GetSymbolInfo(name);
        var symbol = info.Symbol;
        var arguments = (context.Node.Parent as InvocationExpressionSyntax)?.ArgumentList.Arguments;
        var type = TypeOf(receiver, model);
        if (!type.IsTask) type = type.Awaited; // The value of a nullable
        var value = type.Awaited;
        var isMonad = value.IsMaybe || value.IsResult;

        if (symbol is not null)
        {
            // The two calls that compile and would do something else. For the first one the library keeps the name as an error;
            // the second one takes the function itself as the new value
            if (old == "Map" && symbol.IsFromLibrary && value.IsResult
                && (symbol.GetAttributes().Any(a => a.AttributeClass?.Name == "ObsoleteAttribute")
                    || arguments?.Count == 1 && TakesAnError(arguments.Value[0].Expression, model)))
                Report(context, name, "'Map' that changes the error", "'MapError'", "MapError");
            return;
        }

        switch (old)
        {
            case "IfSuccess" or "IfFailure" or "IfSome" or "IfNone" when isMonad || type is null or IErrorTypeSymbol:
                Rename("On" + old.Substring(2));
                break;
            case "Execute" when isMonad:
                Rename("OnEither");
                break;
            case "Execute" when model.GetSymbolInfo(receiver).Symbol is INamedTypeSymbol { Name: "Result", Arity: 0, IsFromLibrary: true }:
                Rename("Try");
                break;
            case "ToMaybe" when type.IsSequence:
                Rename("FirstOrNone");
                break;
            // A call that is right is not resolved either, when its argument has an error: another old name, for example. The
            // next run looks at it again
            case "Where" or "WhereNot" when arguments?.Count == 1 && IsSingleValue(type, old)
                && (info.CandidateSymbols.IsEmpty || type!.SpecialType == SpecialType.System_String) && !HasOldNames(arguments.Value[0], model):
                Rename(old == "Where" ? "SomeIf" : "SomeUnless");
                break;
            case "Value" when type.IsResult:
                Report(context, name, "'Result<T>.Value'", "a switch, Match or GetValue, or GetValueOrThrow()", "GetValueOrThrow()");
                break;
            case "Value" when type.IsMaybe:
                // It gave null on a None, and the code around it may count on that: the fix is safe only where a null threw too
                Report(context, name, "'Maybe<T>.Value'", "Match, Map, OnSome or GetValue, or GetValueOrThrow()",
                    ThrewOnNull(node, ((INamedTypeSymbol)type!).TypeArguments[0]) ? "GetValueOrThrow()" : null);
                break;
            case "Error" when type.IsResult:
                Report(context, name, "'Result<T>.Error'", "a switch, Match or OnFailure, or GetErrorOrThrow()", "GetErrorOrThrow()");
                break;
            case "RecoverWith" when value.IsResult && arguments?.Count == 2:
                Report(context, name, "'RecoverWith' with a predicate", "'Ensure'", "Ensure");
                break;
            case "Match" when isMonad && arguments?.Count == 2 && TakesNoValue(arguments.Value[0].Expression, model, out var isFunction):
                // A lambda that is not async cannot await
                Report(context, name, "'Match' whose first argument does not take the value", "'_ => ...'",
                    arguments.Value[0].Expression.DescendantNodesAndSelf(n => n is not AnonymousFunctionExpressionSyntax).OfType<AwaitExpressionSyntax>().Any() ? null
                    : isFunction ? FIRST_FUNCTION_CALL : FIRST_FUNCTION);
                break;
        }

        void Rename(string replacement) => Report(context, name, $"'{old}'", $"'{replacement}'", replacement);
    }

    private static void Report(SyntaxNodeAnalysisContext context, SyntaxNode node, string old, string advice, string? replacement)
        => context.ReportDiagnostic(Diagnostic.Create(_rule, node.GetLocation(),
            replacement is null ? null : ImmutableDictionary<string, string?>.Empty.Add(REPLACEMENT, replacement), old, advice));

    /// <summary>The type of the expression. A side effect with its old name has no type, and it is the one of what it is called on.</summary>
    private static ITypeSymbol? TypeOf(ExpressionSyntax expression, SemanticModel model)
    {
        while (true)
        {
            expression = expression.WithoutParentheses;
            var type = model.GetTypeInfo(expression).Type;
            if (type is not (null or IErrorTypeSymbol)) return type;
            if (expression is not InvocationExpressionSyntax
                {
                    Expression: MemberAccessExpressionSyntax { Name.Identifier.Text: "IfSuccess" or "IfFailure" or "IfSome" or "IfNone" or "Execute" } access
                }) return type;
            expression = access.Expression;
        }
    }

    private static bool IsSingleValue(ITypeSymbol? type, string name)
        => type is not (null or IErrorTypeSymbol) && !type.IsTask && !type.IsMaybe && !type.IsResult && !type.IsAsyncSequence
           && (name == "WhereNot" && !HasMonads(type) || type.SpecialType == SpecialType.System_String || !type.IsSequence);

    /// <summary>The sequences that have a WhereNot in version 12 too.</summary>
    private static bool HasMonads(ITypeSymbol type)
        => type is IArrayTypeSymbol array && IsMonad(array.ElementType) || IsMonad(type.Element)
           || type.AllInterfaces.Any(i => i.MetadataName == "IEnumerable`1" && IsMonad(i.TypeArguments[0]));

    private static bool IsMonad(ITypeSymbol? type) => type.IsMaybe || type.IsResult;

    private static bool HasOldNames(ArgumentSyntax argument, SemanticModel model)
        => argument.DescendantNodes().OfType<ExpressionSyntax>()
            .Any(e => e.Member is var (name, _) && _names.Contains(name.Identifier.Text) && model.GetSymbolInfo(name).Symbol is null);

    /// <summary>Tells if the property is only used to reach a member of the value, which threw on a <c>null</c>.</summary>
    private static bool ThrewOnNull(ExpressionSyntax property, ITypeSymbol value)
    {
        // In 'maybe?.Value.Length' the property is a node of its own too
        while (property.Parent is ParenthesizedExpressionSyntax || property.Parent.IsKind(SyntaxKind.SuppressNullableWarningExpression))
            property = (ExpressionSyntax)property.Parent!;
        if (!value.IsReferenceType || property.Parent is not MemberAccessExpressionSyntax access || access.Expression != property) return false;

        // An extension method can take a null
        for (var type = value; type is not null; type = type.BaseType)
            if (!type.GetMembers(access.Name.Identifier.Text).IsEmpty) return true;
        return value.AllInterfaces.Any(i => !i.GetMembers(access.Name.Identifier.Text).IsEmpty);
    }

    private static bool TakesAnError(ExpressionSyntax argument, SemanticModel model)
        => argument is ParenthesizedLambdaExpressionSyntax { ParameterList.Parameters: { Count: 1 } parameters }
           && parameters[0].Type is { } type && model.GetTypeInfo(type).Type is { Name: "Error", IsFromLibrary: true };

    private static bool TakesNoValue(ExpressionSyntax argument, SemanticModel model, out bool isFunction)
    {
        isFunction = false;
        switch (argument)
        {
            case ParenthesizedLambdaExpressionSyntax lambda:
                return lambda.ParameterList.Parameters.Count == 0;
            case AnonymousFunctionExpressionSyntax:
                return false;
        }

        var info = model.GetSymbolInfo(argument);
        var methods = info.CandidateSymbols.Add(info.Symbol!).OfType<IMethodSymbol>().ToList();
        if (methods.Count > 0 && argument is not InvocationExpressionSyntax)
            return isFunction = methods.All(m => m.Parameters.IsEmpty);

        if (model.GetTypeInfo(argument).Type is not { } type || type is IErrorTypeSymbol) return false;
        if ((type as INamedTypeSymbol)?.DelegateInvokeMethod is not { } function) return true;
        return isFunction = function.Parameters.IsEmpty;
    }
}
