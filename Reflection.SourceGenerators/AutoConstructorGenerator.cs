using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Linq;
using System.Text;

namespace Reflection.SourceGenerators;

/// <summary>
/// Example 3: Auto-constructor generator
/// Generates constructors for classes marked with [AutoConstructor]
/// </summary>
[Generator]
public class AutoConstructorGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var classDeclarations = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (s, _) => IsPartialClassWithAttribute(s),
                transform: static (ctx, _) => GetClassInfo(ctx))
            .Where(static m => m != null);

        context.RegisterSourceOutput(classDeclarations, Execute);
    }

    private static bool IsPartialClassWithAttribute(SyntaxNode node)
    {
        return node is ClassDeclarationSyntax classDecl &&
               classDecl.Modifiers.Any(m => m.ValueText == "partial") &&
               classDecl.AttributeLists.Count > 0;
    }

    private static ClassInfo GetClassInfo(GeneratorSyntaxContext context)
    {
        var classDeclaration = (ClassDeclarationSyntax)context.Node;
        var symbol = context.SemanticModel.GetDeclaredSymbol(classDeclaration) as INamedTypeSymbol;

        if (symbol == null)
            return null;

        var hasAttribute = symbol.GetAttributes()
            .Any(a => a.AttributeClass?.Name == "AutoConstructorAttribute");

        if (!hasAttribute)
            return null;

        var fields = symbol.GetMembers()
            .OfType<IFieldSymbol>()
            .Where(f => !f.IsStatic && !f.IsConst)
            .ToList();

        return new ClassInfo(symbol, fields);
    }

    private void Execute(SourceProductionContext context, ClassInfo classInfo)
    {
        if (classInfo == null)
            return;

        var namespaceName = classInfo.Symbol.ContainingNamespace.ToDisplayString();
        var className = classInfo.Symbol.Name;

        var sb = new StringBuilder();
        sb.AppendLine($"namespace {namespaceName}");
        sb.AppendLine("{");
        sb.AppendLine($"    partial class {className}");
        sb.AppendLine("    {");

        // Generate constructor
        var parameters = string.Join(", ",
            classInfo.Fields.Select(f => $"{f.Type.ToDisplayString()} {ToCamelCase(f.Name.TrimStart('_'))}"));

        sb.AppendLine($"        public {className}({parameters})");
        sb.AppendLine("        {");

        foreach (var field in classInfo.Fields)
        {
            var paramName = ToCamelCase(field.Name.TrimStart('_'));
            sb.AppendLine($"            {field.Name} = {paramName};");
        }

        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine("}");

        context.AddSource($"{className}.AutoConstructor.g.cs",
            SourceText.From(sb.ToString(), Encoding.UTF8));
    }

    private static string ToCamelCase(string name)
    {
        if (string.IsNullOrEmpty(name))
            return name;
        return char.ToLower(name[0]) + name.Substring(1);
    }

    private class ClassInfo
    {
        public INamedTypeSymbol Symbol { get; }
        public System.Collections.Generic.List<IFieldSymbol> Fields { get; }

        public ClassInfo(INamedTypeSymbol symbol, System.Collections.Generic.List<IFieldSymbol> fields)
        {
            Symbol = symbol;
            Fields = fields;
        }
    }
}
