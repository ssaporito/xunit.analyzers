using System.Linq;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;

public partial class CSharpVerifier<TAnalyzer>
{
	/// <summary>
	/// Verify that an analyzer was used to suppress one or more compiler warnings. Runs against
	/// xUnit.net v2 and v3, using the provided version of C#.
	/// </summary>
	/// <param name="languageVersion">The language version to compile with</param>
	/// <param name="sources">The code to verify</param>
	/// <param name="suppressedWarningIds">The identifier for the compiler warning (e.g. CS8618)</param>
	/// <param name="diagnostics">Any expected diagnostics that still exist after the suppression</param>
	public static async Task VerifyWarningSuppressor(
		LanguageVersion languageVersion,
		string[] sources,
		string[] suppressedWarningIds,
		params DiagnosticResult[] diagnostics)
	{
		await VerifyWarningSuppressorV2(languageVersion, sources, suppressedWarningIds, diagnostics);
		await VerifyWarningSuppressorV3(languageVersion, sources, suppressedWarningIds, diagnostics);
	}

	// ----- v2 -----

	/// <summary>
	/// Verify that an analyzer was used to suppress one or more compiler warnings. Runs against
	/// xUnit.net v2, using the provided version of C#.
	/// </summary>
	/// <param name="languageVersion">The language version to compile with</param>
	/// <param name="sources">The code to verify</param>
	/// <param name="suppressedWarningIds">The identifier for the compiler warning (e.g. CS8618)</param>
	/// <param name="diagnostics">Any expected diagnostics that still exist after the suppression</param>
	public static Task VerifyWarningSuppressorV2(
		LanguageVersion languageVersion,
		string[] sources,
		string[] suppressedWarningIds,
		params DiagnosticResult[] diagnostics)
	{
		var test = new TestV2(languageVersion);
		foreach (var source in sources)
			test.TestState.Sources.Add(source);

		test.SolutionTransforms.Add((solution, projectId) =>
		{
			var project = solution.GetProject(projectId);
			if (project is null)
				return solution;

			var compilationOptions = project.CompilationOptions;
			if (compilationOptions is null)
				return solution;

			var items = suppressedWarningIds
				.Select(w => new System.Collections.Generic.KeyValuePair<string, ReportDiagnostic>(w, ReportDiagnostic.Error));
			var specificDiagnosticOptions = compilationOptions.SpecificDiagnosticOptions
				.SetItems(items);

			var newCompilationOptions = compilationOptions.WithSpecificDiagnosticOptions(specificDiagnosticOptions);
			return solution.WithProjectCompilationOptions(projectId, newCompilationOptions);
		});
		test.TestState.ExpectedDiagnostics.AddRange(diagnostics);
		test.TestState.OutputKind = OutputKind.ConsoleApplication;
		test.TestState.Sources.Add("internal class Program { public static void Main() { } }");
		return test.RunAsync();
	}

	// ----- v3 -----
	/// <summary>
	/// Verify that an analyzer was used to suppress one or more compiler warnings. Runs against
	/// xUnit.net v3, using the provided version of C#.
	/// </summary>
	/// <param name="languageVersion">The language version to compile with</param>
	/// <param name="sources">The code to verify</param>
	/// <param name="suppressedWarningIds">The identifier for the compiler warning (e.g. CS8618)</param>
	/// <param name="diagnostics">Any expected diagnostics that still exist after the suppression</param>
	public static Task VerifyWarningSuppressorV3(
		LanguageVersion languageVersion,
		string[] sources,
		string[] suppressedWarningIds,
		params DiagnosticResult[] diagnostics)
	{
		var test = new TestV3(languageVersion);
		foreach (var source in sources)
			test.TestState.Sources.Add(source);

		test.SolutionTransforms.Add((solution, projectId) =>
		{
			var project = solution.GetProject(projectId);
			if (project is null)
				return solution;

			var compilationOptions = project.CompilationOptions;
			if (compilationOptions is null)
				return solution;

			var items = suppressedWarningIds
				.Select(w => new System.Collections.Generic.KeyValuePair<string, ReportDiagnostic>(w, ReportDiagnostic.Error));
			var specificDiagnosticOptions = compilationOptions.SpecificDiagnosticOptions
				.SetItems(items);

			var newCompilationOptions = compilationOptions.WithSpecificDiagnosticOptions(specificDiagnosticOptions);
			return solution.WithProjectCompilationOptions(projectId, newCompilationOptions);
		});
		test.TestState.ExpectedDiagnostics.AddRange(diagnostics);
		test.TestState.OutputKind = OutputKind.ConsoleApplication;
		test.TestState.Sources.Add("internal class Program { public static void Main() { } }");
		return test.RunAsync();
	}
}
