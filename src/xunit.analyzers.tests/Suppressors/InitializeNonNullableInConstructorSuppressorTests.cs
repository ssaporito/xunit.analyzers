#if NET8_0_OR_GREATER
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Testing;
using Xunit;
using Verify = CSharpVerifier<Xunit.Suppressors.InitializeNonNullableInConstructorSuppressor>;

public sealed class InitializeNonNullableInConstructorSuppressorTests
{
	private const string CS8618 = "CS8618";
	// ----- v2 -----
	[Fact]
	public async Task FieldAssignedInInitializeAsync_V2_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string {|#0:_myField|};
                public Task InitializeAsync()
                {
                    _myField = "initialized";
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldNotAssignedInInitializeAsync_V2_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string {|#0:_myField|};
                public Task InitializeAsync()
                {
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(false);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldAssignedInInitializeAsyncWithConstructor_V2_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string _myField;
                public {|#0:TestClass|}() {}
                public Task InitializeAsync()
                {
                    _myField = "initialized";
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldNotAssignedInInitializeAsyncWithConstructor_V2_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string _myField;
                public {|#0:TestClass|}() {}
                public Task InitializeAsync()
                {
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(false);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task PropertyAssignedInInitializeAsync_V2_Suppresses()
	{
		var code = /* lang=c#-test */ """
            #nullable enable
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                public string MyProperty { get; set; }
                public {|#0:TestClass|}() {}
                public Task InitializeAsync()
                {
                    MyProperty = "initialized";
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;

		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("property", "MyProperty").WithIsSuppressed(true);
		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task PropertyNotAssignedInInitializeAsync_V2_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """
            #nullable enable
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                public string MyProperty { get; set; }
                public {|#0:TestClass|}() {}
                public Task InitializeAsync()
                {
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;

		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("property", "MyProperty").WithIsSuppressed(false);
		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task ClassDoesNotImplementIAsyncLifetime_V2_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass
            {
                private string {|#0:_myField|};
                public Task InitializeAsync()
                {
                    _myField = "initialized";
                    return Task.CompletedTask;
                }

                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(false);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldAssignedInInitializeAsyncInnerMethod_V2_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string {|#0:_myField|};
                public Task InitializeAsync()
                {
                    A();
                    return Task.CompletedTask;
                }

                private void A()
                {
                    B();
                }

                private void B()
                {
                    _myField = "initialized";
                }
                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task PropertyAssignedInInitializeAsyncInnerMethod_V2_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                public string {|#0:MyProperty|} { get; set; }
                public Task InitializeAsync()
                {
                    A();
                    return Task.CompletedTask;
                }

                private void A()
                {
                    B();
                }

                private void B()
                {
                    MyProperty = "initialized";
                }
                public Task DisposeAsync() => Task.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("property", "MyProperty").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV2(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	// ----- v3 -----
	[Fact]
	public async Task FieldAssignedInInitializeAsync_V3_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string {|#0:_myField|};
                public ValueTask InitializeAsync()
                {
                    _myField = "initialized";
                    return ValueTask.CompletedTask;
                }

                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldNotAssignedInInitializeAsync_V3_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string {|#0:_myField|};
                public ValueTask InitializeAsync() => ValueTask.CompletedTask;
                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(false);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldAssignedInInitializeAsyncWithConstructor_V3_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string _myField;
                public {|#0:TestClass|}() {}
                public ValueTask InitializeAsync()
                {
                    _myField = "initialized";
                    return ValueTask.CompletedTask;
                }

                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldNotAssignedInInitializeAsyncWithConstructor_V3_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string _myField;
                public {|#0:TestClass|}() {}
                public ValueTask InitializeAsync() => ValueTask.CompletedTask;
                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(false);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task PropertyAssignedInInitializeAsync_V3_Suppresses()
	{
		var code = /* lang=c#-test */ """
            #nullable enable
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                public string MyProperty { get; set; }
                public {|#0:TestClass|}() {}
                public ValueTask InitializeAsync()
                {
                    MyProperty = "initialized";
                    return ValueTask.CompletedTask;
                }

                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;

		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("property", "MyProperty").WithIsSuppressed(true);
		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task PropertyNotAssignedInInitializeAsync_V3_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """
            #nullable enable
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                public string MyProperty { get; set; }
                public {|#0:TestClass|}() {}
                public ValueTask InitializeAsync() => ValueTask.CompletedTask;
                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;

		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("property", "MyProperty").WithIsSuppressed(false);
		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task ClassDoesNotImplementIAsyncLifetime_V3_DoesNotSuppress()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass
            {
                private string {|#0:_myField|};
                public ValueTask InitializeAsync()
                {
                    _myField = "initialized";
                    return ValueTask.CompletedTask;
                }

                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(false);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task FieldAssignedInInitializeAsyncInnerMethod_V3_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                private string {|#0:_myField|};
                public ValueTask InitializeAsync()
                {
                    A();
                    return ValueTask.CompletedTask;
                }

                private void A()
                {
                    B();
                }

                private void B()
                {
                    _myField = "initialized";
                }
                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("field", "_myField").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}

	[Fact]
	public async Task PropertyAssignedInInitializeAsyncInnerMethod_V3_Suppresses()
	{
		var code = /* lang=c#-test */ """            
            #nullable enable			
            using System.Threading.Tasks;
            using Xunit;

            public class TestClass : IAsyncLifetime
            {
                public string {|#0:MyProperty|} { get; set; }
                public ValueTask InitializeAsync()
                {
                    A();
                    return ValueTask.CompletedTask;
                }

                private void A()
                {
                    B();
                }

                private void B()
                {
                    MyProperty = "initialized";
                }
                public ValueTask DisposeAsync() => ValueTask.CompletedTask;
            }
            """;
		var expected = DiagnosticResult.CompilerError(CS8618).WithLocation(0).WithOptions(DiagnosticOptions.IgnoreAdditionalLocations).WithArguments("property", "MyProperty").WithIsSuppressed(true);

		await Verify.VerifyWarningSuppressorV3(LanguageVersion.CSharp8, [code], [CS8618], expected);
	}
}
#endif
