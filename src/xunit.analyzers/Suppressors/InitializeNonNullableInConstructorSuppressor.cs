using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Xunit.Analyzers;

namespace Xunit.Suppressors;

[DiagnosticAnalyzer(LanguageNames.CSharp)]
public sealed class InitializeNonNullableInConstructorSuppressor : XunitDiagnosticSuppressor
{
	public InitializeNonNullableInConstructorSuppressor() :
		base(Descriptors.CS8618_Suppression)
	{ }

	protected override bool ShouldSuppress(
		Diagnostic diagnostic,
		SuppressionAnalysisContext context,
		XunitContext xunitContext)
	{
		if (diagnostic.Id != "CS8618")
			return false;

		var allLocations = new[] { diagnostic.Location }.Concat(diagnostic.AdditionalLocations);

		ISymbol? targetSymbol = null;
		foreach (var location in allLocations)
		{
			if (location.SourceTree is null)
				continue;

			var root = location.SourceTree.GetRoot(context.CancellationToken);
			var node = root.FindNode(location.SourceSpan);
			var semanticModel = context.GetSemanticModel(location.SourceTree);
			var symbol = semanticModel.GetDeclaredSymbol(node, context.CancellationToken);
			if (symbol is IFieldSymbol or IPropertySymbol)
			{
				targetSymbol = symbol;
				break;
			}
		}

		// fallback for when the test framework doesn't provide AdditionalLocations and the diagnostic is on the constructor itself instead of the member
		if (targetSymbol is null && diagnostic.Location.SourceTree is not null)
		{
			var root = diagnostic.Location.SourceTree.GetRoot(context.CancellationToken);
			var node = root.FindNode(diagnostic.Location.SourceSpan);
			var semanticModel = context.GetSemanticModel(diagnostic.Location.SourceTree);
			var primarySymbol = semanticModel.GetDeclaredSymbol(node, context.CancellationToken);

			if (primarySymbol is IMethodSymbol { MethodKind: MethodKind.Constructor } constructorSymbol)
			{
				var message = diagnostic.GetMessage(CultureInfo.InvariantCulture);

				// CS8618 wraps the variable name in single quotes: "Non-nullable field '_myField' must contain..."
				var match = Regex.Match(message, @"'(.*?)'");
				if (match.Success)
				{
					var memberName = match.Groups[1].Value;
					targetSymbol = constructorSymbol.ContainingType.GetMembers(memberName).FirstOrDefault(m => m is IFieldSymbol or IPropertySymbol);
				}
			}
		}

		if (targetSymbol is null)
			return false;

		var classSymbol = targetSymbol.ContainingType;
		if (classSymbol is null)
			return false;

		var asyncLifetimeInterface = TypeSymbolFactory.IAsyncLifetime(context.Compilation);
		if (asyncLifetimeInterface is null || !classSymbol.AllInterfaces.Contains(asyncLifetimeInterface, SymbolEqualityComparer.Default))
			return false;

		var initializeAsyncInterfaceMethod = asyncLifetimeInterface
			.GetMembers(Constants.MethodImplementations.InitializeAsync)
			.OfType<IMethodSymbol>()
			.FirstOrDefault();

		if (initializeAsyncInterfaceMethod is null)
			return false;

		if (classSymbol.FindImplementationForInterfaceMember(initializeAsyncInterfaceMethod) is not IMethodSymbol initializeAsyncImpl)
			return false;

		var visitedMethods = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
		return IsSymbolAssignedInMethod(initializeAsyncImpl, targetSymbol, context, visitedMethods, context.CancellationToken);
	}

	private static bool IsSymbolAssignedInMethod(
		IMethodSymbol methodSymbol,
		ISymbol targetSymbol,
		SuppressionAnalysisContext context,
		HashSet<IMethodSymbol> visitedMethods,
		CancellationToken cancellationToken)
	{
		// prevents infinite recursion
		if (!visitedMethods.Add(methodSymbol))
			return false;

		var syntaxRef = methodSymbol.DeclaringSyntaxReferences.FirstOrDefault();
		if (syntaxRef is null)
			return false;

		var methodSyntax = syntaxRef.GetSyntax(cancellationToken);
		var semanticModel = context.GetSemanticModel(methodSyntax.SyntaxTree);

		// direct assignments
		var assignments = methodSyntax.DescendantNodes().OfType<AssignmentExpressionSyntax>();
		foreach (var assignment in assignments)
		{
			var leftSideSymbol = semanticModel.GetSymbolInfo(assignment.Left, cancellationToken).Symbol;
			if (SymbolEqualityComparer.Default.Equals(leftSideSymbol, targetSymbol))
				return true;
		}

		// out parameter assignments 
		var outArguments = methodSyntax.DescendantNodes().OfType<ArgumentSyntax>()
			.Where(a => a.RefOrOutKeyword.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.OutKeyword));

		foreach (var outArg in outArguments)
		{
			var argSymbol = semanticModel.GetSymbolInfo(outArg.Expression, cancellationToken).Symbol;
			if (SymbolEqualityComparer.Default.Equals(argSymbol, targetSymbol))
				return true;
		}

		// helper methods within this method
		var invocations = methodSyntax.DescendantNodes().OfType<InvocationExpressionSyntax>();
		foreach (var invocation in invocations)
		{
			if (semanticModel.GetSymbolInfo(invocation, cancellationToken).Symbol is not IMethodSymbol invokedMethod)
				continue;

			if (!invokedMethod.DeclaringSyntaxReferences.Any())
				continue;

			if (IsSymbolAssignedInMethod(invokedMethod, targetSymbol, context, visitedMethods, cancellationToken))
				return true;
		}

		return false;
	}
}
