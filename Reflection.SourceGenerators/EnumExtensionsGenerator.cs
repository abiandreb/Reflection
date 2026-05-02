using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Linq;
using System.Text;

namespace Reflection.SourceGenerators;

/// <summary>
/// Example 2: Enum extensions generator
/// Generates extension methods for enums (ToStringFast, GetValues, etc.)
/// </summary>
[Generator]
public class EnumExtensionsGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // Find all enum declarations
        var enumDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (s, _) => s is Microsoft.CodeAnalysis.CSharp.Syntax.EnumDeclarationSyntax,
                transform: static (ctx, _) => GetEnumSymbol(ctx))
            .Where(static m => m != null);

        context.RegisterSourceOutput(enumDeclarations, Execute);
    }

    private static INamedTypeSymbol GetEnumSymbol(GeneratorSyntaxContext context)
    {
        var enumDeclaration = (Microsoft.CodeAnalysis.CSharp.Syntax.EnumDeclarationSyntax)context.Node;
        var symbol = context.SemanticModel.GetDeclaredSymbol(enumDeclaration) as INamedTypeSymbol;
        return symbol;
    }

    private void Execute(SourceProductionContext context, INamedTypeSymbol enumSymbol)
    {
        if (enumSymbol == null)
            return;

        var namespaceName = enumSymbol.ContainingNamespace.ToDisplayString();
        var enumName = enumSymbol.Name;

        var members = enumSymbol.GetMembers()
            .OfType<IFieldSymbol>()
            .Where(f => f.IsConst)
            .ToList();

        var sb = new StringBuilder();
        sb.AppendLine("using System;");
        sb.AppendLine();
        sb.AppendLine($"namespace {namespaceName}");
        sb.AppendLine("{");
        sb.AppendLine($"    public static class {enumName}Extensions");
        sb.AppendLine("    {");

        // ToStringFast method
        sb.AppendLine($"        public static string ToStringFast(this {enumName} value)");
        sb.AppendLine("        {");
        sb.AppendLine("            return value switch");
        sb.AppendLine("            {");
        foreach (var member in members)
        {
            sb.AppendLine($"                {enumName}.{member.Name} => nameof({enumName}.{member.Name}),");
        }
        sb.AppendLine("                _ => value.ToString()");
        sb.AppendLine("            };");
        sb.AppendLine("        }");
        sb.AppendLine();

        // GetValues method
        sb.AppendLine($"        public static {enumName}[] GetValues()");
        sb.AppendLine("        {");
        sb.Append("            return new[] { ");
        sb.Append(string.Join(", ", members.Select(m => $"{enumName}.{m.Name}")));
        sb.AppendLine(" };");
        sb.AppendLine("        }");
        sb.AppendLine();

        // IsDefined method
        sb.AppendLine($"        public static bool IsDefined(this {enumName} value)");
        sb.AppendLine("        {");
        sb.AppendLine("            return value switch");
        sb.AppendLine("            {");
        foreach (var member in members)
        {
            sb.AppendLine($"                {enumName}.{member.Name} => true,");
        }
        sb.AppendLine("                _ => false");
        sb.AppendLine("            };");
        sb.AppendLine("        }");

        sb.AppendLine("    }");
        sb.AppendLine("}");

        context.AddSource($"{enumName}Extensions.g.cs", SourceText.From(sb.ToString(), Encoding.UTF8));
    }
}
