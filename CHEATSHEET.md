# .NET Reflection & Source Generation Cheat Sheet

## Getting Type Information

```csharp
// Get Type at compile time
Type type = typeof(Person);

// Get Type at runtime
Type type = person.GetType();

// Get Type by name
Type type = Type.GetType("Namespace.Person");

// Get Type from assembly
Assembly assembly = Assembly.Load("MyAssembly");
Type type = assembly.GetType("Namespace.Person");
```

## Inspecting Types

```csharp
// Basic info
string name = type.Name;                    // "Person"
string fullName = type.FullName;            // "Namespace.Person"
string ns = type.Namespace;                 // "Namespace"
bool isClass = type.IsClass;                // true
bool isPublic = type.IsPublic;              // true
Type baseType = type.BaseType;              // typeof(object)

// Get members
PropertyInfo[] props = type.GetProperties();
MethodInfo[] methods = type.GetMethods();
FieldInfo[] fields = type.GetFields();
ConstructorInfo[] ctors = type.GetConstructors();

// Get specific member
PropertyInfo prop = type.GetProperty("Name");
MethodInfo method = type.GetMethod("ToString");

// Include private members
FieldInfo field = type.GetField("_name",
    BindingFlags.NonPublic | BindingFlags.Instance);
```

## Creating Instances

```csharp
// Parameterless constructor
var obj = Activator.CreateInstance(type);
var obj = Activator.CreateInstance<Person>();

// With parameters
var obj = Activator.CreateInstance(type, "John", "Doe", 30);

// Using ConstructorInfo
ConstructorInfo ctor = type.GetConstructor(new[] { typeof(string), typeof(int) });
var obj = ctor.Invoke(new object[] { "John", 30 });

// Generic types
Type genericType = typeof(List<>);
Type constructedType = genericType.MakeGenericType(typeof(int));
var list = Activator.CreateInstance(constructedType);  // new List<int>()
```

## Invoking Methods

```csharp
// Get method
MethodInfo method = type.GetMethod("Greet");

// Invoke instance method
method.Invoke(instance, new object[] { "Hello" });

// Invoke static method
MethodInfo staticMethod = type.GetMethod("Add");
var result = staticMethod.Invoke(null, new object[] { 5, 3 });

// With default parameters
method.Invoke(instance, new object[] { Type.Missing });

// Generic methods
MethodInfo genericMethod = type.GetMethod("Process");
MethodInfo constructed = genericMethod.MakeGenericMethod(typeof(int));
constructed.Invoke(instance, new object[] { 42 });
```

## Properties and Fields

```csharp
// Get property value
PropertyInfo prop = type.GetProperty("Name");
var value = prop.GetValue(instance);

// Set property value
prop.SetValue(instance, "John");

// Get field value (including private)
FieldInfo field = type.GetField("_name",
    BindingFlags.NonPublic | BindingFlags.Instance);
var value = field.GetValue(instance);

// Set field value
field.SetValue(instance, "John");

// Indexer property (always named "Item")
PropertyInfo indexer = type.GetProperty("Item");
var value = indexer.GetValue(dict, new object[] { "key" });
indexer.SetValue(dict, 99, new object[] { "key" });
```

## Working with Attributes

```csharp
// Check if attribute exists
bool hasAttr = type.IsDefined(typeof(SerializableAttribute), false);

// Get attribute
var attr = type.GetCustomAttribute<DescriptionAttribute>();
string description = attr?.Description;

// Get all attributes
var attrs = type.GetCustomAttributes();

// On properties
PropertyInfo prop = type.GetProperty("Age");
var required = prop.GetCustomAttribute<RequiredAttribute>();

// On methods
MethodInfo method = type.GetMethod("Process");
var obsolete = method.GetCustomAttribute<ObsoleteAttribute>();
```

## Assembly Operations

```csharp
// Current assembly
Assembly current = Assembly.GetExecutingAssembly();
Assembly entry = Assembly.GetEntryAssembly();

// Load assembly
Assembly asm = Assembly.Load("AssemblyName");
Assembly asm = Assembly.LoadFrom(@"C:\path\to\assembly.dll");

// Get all types
Type[] types = asm.GetTypes();

// Get specific type
Type type = asm.GetType("Namespace.TypeName");

// Find types
var classes = asm.GetTypes()
    .Where(t => t.IsClass && !t.IsAbstract)
    .ToList();
```

## BindingFlags

```csharp
// Common combinations
BindingFlags.Public | BindingFlags.Instance          // Public instance members
BindingFlags.NonPublic | BindingFlags.Instance       // Private instance members
BindingFlags.Public | BindingFlags.Static            // Public static members
BindingFlags.Public | BindingFlags.Instance |
    BindingFlags.DeclaredOnly                        // Only declared in this type

// All instance members (public and private)
BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
```

## Performance Optimization

```csharp
// 1. Cache reflection info
private static readonly PropertyInfo NameProperty = typeof(Person).GetProperty("Name");

// 2. Use compiled expressions
public static Func<T, TProperty> CreateGetter<T, TProperty>(string propertyName)
{
    var param = Expression.Parameter(typeof(T), "obj");
    var property = Expression.Property(param, propertyName);
    return Expression.Lambda<Func<T, TProperty>>(property, param).Compile();
}

var getter = CreateGetter<Person, string>("Name");
var name = getter(person);  // Fast!

// 3. Use generic methods when possible
void Process<T>(T value) { }  // Better than Process(object value)
```

## Source Generators

### Basic Generator Structure (IIncrementalGenerator)

```csharp
using Microsoft.CodeAnalysis;

[Generator]
public class MyGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        // 1. Filter syntax nodes
        var candidates = context.SyntaxProvider
            .CreateSyntaxProvider(
                predicate: static (s, _) => IsCandidate(s),
                transform: static (ctx, _) => GetInfo(ctx))
            .Where(static m => m != null);

        // 2. Register output
        context.RegisterSourceOutput(candidates, Execute);
    }

    private void Execute(SourceProductionContext context, TypeInfo info)
    {
        // 3. Generate code
        var code = GenerateCode(info);
        context.AddSource($"{info.Name}.g.cs", code);
    }
}
```

### Legacy Generator (ISourceGenerator)

```csharp
[Generator]
public class LegacyGenerator : ISourceGenerator
{
    public void Initialize(GeneratorInitializationContext context)
    {
        context.RegisterForSyntaxNotifications(() => new SyntaxReceiver());
    }

    public void Execute(GeneratorExecutionContext context)
    {
        if (context.SyntaxReceiver is not SyntaxReceiver receiver)
            return;

        foreach (var candidate in receiver.Candidates)
        {
            var code = GenerateCode(candidate);
            context.AddSource("file.g.cs", code);
        }
    }

    class SyntaxReceiver : ISyntaxReceiver
    {
        public List<ClassDeclarationSyntax> Candidates { get; } = new();

        public void OnVisitSyntaxNode(SyntaxNode node)
        {
            if (node is ClassDeclarationSyntax cls)
                Candidates.Add(cls);
        }
    }
}
```

### Project Setup for Generators

```xml
<!-- Generator project (.csproj) -->
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <IsRoslynComponent>true</IsRoslynComponent>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.8.0" />
  </ItemGroup>
</Project>

<!-- Consumer project (.csproj) -->
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="..\MyGenerator\MyGenerator.csproj"
                      OutputItemType="Analyzer"
                      ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

## Common Patterns

### Factory Pattern with Reflection

```csharp
public interface IPlugin { void Execute(); }

public class PluginFactory
{
    private static readonly Dictionary<string, Type> _plugins = new();

    public static void RegisterPluginsFromAssembly(Assembly assembly)
    {
        var pluginTypes = assembly.GetTypes()
            .Where(t => typeof(IPlugin).IsAssignableFrom(t) && !t.IsAbstract);

        foreach (var type in pluginTypes)
        {
            _plugins[type.Name] = type;
        }
    }

    public static IPlugin CreatePlugin(string name)
    {
        if (_plugins.TryGetValue(name, out var type))
            return (IPlugin)Activator.CreateInstance(type);
        throw new ArgumentException($"Plugin '{name}' not found");
    }
}
```

### Simple Serializer with Reflection

```csharp
public static Dictionary<string, object> Serialize(object obj)
{
    var result = new Dictionary<string, object>();
    var properties = obj.GetType().GetProperties();

    foreach (var prop in properties)
    {
        if (prop.CanRead)
            result[prop.Name] = prop.GetValue(obj);
    }

    return result;
}
```

### Attribute-Based Validation

```csharp
public static List<string> Validate(object obj)
{
    var errors = new List<string>();
    var properties = obj.GetType().GetProperties();

    foreach (var prop in properties)
    {
        var required = prop.GetCustomAttribute<RequiredAttribute>();
        if (required != null)
        {
            var value = prop.GetValue(obj);
            if (value == null || (value is string s && string.IsNullOrEmpty(s)))
                errors.Add($"{prop.Name} is required");
        }
    }

    return errors;
}
```

## Quick Reference

| Task | Method |
|------|--------|
| Get type at compile time | `typeof(T)` |
| Get type at runtime | `obj.GetType()` |
| Create instance | `Activator.CreateInstance(type)` |
| Get property | `type.GetProperty("Name")` |
| Get method | `type.GetMethod("Execute")` |
| Invoke method | `method.Invoke(obj, args)` |
| Get/Set property | `prop.GetValue(obj)` / `prop.SetValue(obj, value)` |
| Check attribute | `type.IsDefined(typeof(Attr), false)` |
| Get attribute | `type.GetCustomAttribute<Attr>()` |
| Get all types | `assembly.GetTypes()` |
| Make generic type | `typeof(List<>).MakeGenericType(typeof(int))` |

## When to Use What

| Scenario | Solution |
|----------|----------|
| Plugin system | Reflection + Assembly loading |
| Configuration | Reflection + Attributes |
| Serialization (simple) | Reflection |
| Serialization (fast) | Source generation |
| Mapping objects | Source generation or compiled expressions |
| Validation | Attributes + Reflection |
| Dependency injection | Reflection + Caching |
| Hot path / tight loop | Source generation or direct code |
| One-time initialization | Reflection (caching optional) |
| Reducing boilerplate | Source generation |
