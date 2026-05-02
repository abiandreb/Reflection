# .NET Reflection & Source Generation Template

A comprehensive template project demonstrating all major aspects of .NET Reflection and Source Generation.

## Project Structure

```
Reflection/
├── Reflection/                          # Main console application
│   ├── Models/                          # Sample classes for reflection
│   │   ├── SampleClasses.cs            # Person, Employee, Calculator, etc.
│   │   └── CustomAttributes.cs         # Custom attribute definitions
│   ├── Examples/                        # Reflection examples
│   │   ├── TypeInspection.cs           # Type, property, method inspection
│   │   ├── DynamicInvocation.cs        # Dynamic instance creation & invocation
│   │   ├── AttributeExamples.cs        # Working with attributes
│   │   ├── AssemblyExamples.cs         # Assembly loading & type discovery
│   │   └── PerformanceExamples.cs      # Performance optimization techniques
│   ├── SourceGenerated/                 # Source generation usage examples
│   │   └── GeneratedExamples.cs        # Examples using generated code
│   └── Program.cs                       # Main entry point with menu
└── Reflection.SourceGenerators/         # Source generator project
    ├── AutoNotifyGenerator.cs           # INotifyPropertyChanged generator
    ├── EnumExtensionsGenerator.cs       # Enum extension methods generator
    ├── AutoConstructorGenerator.cs      # Constructor generator
    └── Attributes.cs                    # Attributes for generators

```

## Features

### Reflection Examples

#### 1. Type Inspection (`TypeInspection.cs`)
- Getting type information (FullName, Namespace, Assembly)
- Inspecting properties (Type, CanRead, CanWrite)
- Inspecting methods (Parameters, Return types)
- Inspecting fields (including private)
- Inspecting constructors
- Reading attributes
- Working with generic types
- Exploring inheritance hierarchies

#### 2. Dynamic Invocation (`DynamicInvocation.cs`)
- Creating instances with `Activator.CreateInstance`
- Creating instances with `ConstructorInfo`
- Invoking methods dynamically
- Getting/setting property values
- Accessing private members
- Invoking static methods
- Working with indexers

#### 3. Attribute Examples (`AttributeExamples.cs`)
- Reading class attributes
- Reading property attributes
- Validating with attributes
- Finding methods by attribute
- Checking obsolete members

#### 4. Assembly Examples (`AssemblyExamples.cs`)
- Inspecting current assembly
- Loading assemblies
- Finding types by condition
- Getting types in namespace

#### 5. Performance Examples (`PerformanceExamples.cs`)
- Direct access vs reflection comparison
- Caching reflection information
- Compiled expressions (fast reflection)
- IL Emit concepts

### Source Generation Examples

#### 1. AutoNotify Generator
Automatically generates `INotifyPropertyChanged` implementation for fields marked with `[AutoNotify]`.

**Usage:**
```csharp
public partial class PersonViewModel
{
    [AutoNotify]
    private string _name = string.Empty;

    // Property 'Name' with change notification is generated
}
```

#### 2. Enum Extensions Generator
Generates extension methods for enums:
- `ToStringFast()` - Faster string conversion
- `GetValues()` - Get all enum values
- `IsDefined()` - Check if value is defined

**Usage:**
```csharp
public enum OrderStatus { Pending, Shipped, Delivered }

var status = OrderStatus.Shipped;
Console.WriteLine(status.ToStringFast()); // Generated method
```

#### 3. Auto Constructor Generator
Generates constructors based on fields for classes marked with `[AutoConstructor]`.

**Usage:**
```csharp
[AutoConstructor]
public partial class Product
{
    private readonly string _name;
    private readonly decimal _price;

    // Constructor Product(string name, decimal price) is generated
}
```

## How to Run

1. **Build and run:**
   ```bash
   dotnet build
   dotnet run --project Reflection
   ```

The application will automatically run all examples and display the results.

## Key Concepts Demonstrated

### Reflection

| Concept | Example Location | Description |
|---------|-----------------|-------------|
| `typeof()` operator | `TypeInspection.cs:18` | Get Type at compile time |
| `GetType()` method | Throughout | Get Type at runtime |
| `PropertyInfo` | `TypeInspection.cs:36` | Access property metadata |
| `MethodInfo` | `TypeInspection.cs:50` | Access method metadata |
| `FieldInfo` | `TypeInspection.cs:70` | Access field metadata (including private) |
| `ConstructorInfo` | `DynamicInvocation.cs:53` | Access constructor info |
| `Activator.CreateInstance` | `DynamicInvocation.cs:16` | Create instances dynamically |
| `MethodInfo.Invoke` | `DynamicInvocation.cs:81` | Invoke methods dynamically |
| `PropertyInfo.GetValue/SetValue` | `DynamicInvocation.cs:98` | Get/set properties dynamically |
| `BindingFlags` | `DynamicInvocation.cs:118` | Control member visibility in reflection |
| `GetCustomAttribute<T>` | `AttributeExamples.cs:24` | Read attributes |
| `IsDefined` | `AttributeExamples.cs:21` | Check if attribute exists |
| `Assembly.GetExecutingAssembly` | `AssemblyExamples.cs:18` | Get current assembly |
| Compiled Expressions | `PerformanceExamples.cs:52` | Fast reflection alternative |

### Source Generation

| Generator | Type | Description |
|-----------|------|-------------|
| AutoNotifyGenerator | `ISourceGenerator` | Legacy syntax receiver pattern |
| EnumExtensionsGenerator | `IIncrementalGenerator` | Modern incremental pattern |
| AutoConstructorGenerator | `IIncrementalGenerator` | Modern incremental pattern |

## Performance Notes

Reflection performance comparison (100,000 iterations):
- **Direct access**: ~0-1ms
- **Reflection (uncached)**: ~500-1000ms (500-1000x slower)
- **Reflection (cached)**: ~50-100ms (50-100x slower)
- **Compiled expressions**: ~1-5ms (near direct access speed)

**Best Practices:**
1. Cache `Type`, `PropertyInfo`, `MethodInfo` objects
2. Use compiled expressions for hot paths
3. Consider source generation for zero-cost abstractions
4. Use reflection for initialization/configuration, not tight loops

## When to Use What

### Use Reflection When:
- Loading plugins/assemblies dynamically
- Building frameworks and libraries
- Serialization/deserialization
- Dependency injection containers
- Attribute-based configuration
- Development/debugging tools

### Use Source Generation When:
- Performance is critical
- Code can be generated at compile time
- Want zero-runtime overhead
- Building serializers, mappers, validators
- Reducing boilerplate code

### Avoid Both When:
- Direct code access is possible
- Performance is critical and pattern is simple
- In tight loops (unless using compiled expressions)

## Learning Path

1. **Start with**: `TypeInspection.cs` - understand the basics
2. **Then**: `DynamicInvocation.cs` - learn to use reflection
3. **Next**: `AttributeExamples.cs` - metadata-driven programming
4. **Important**: `PerformanceExamples.cs` - understand the costs
5. **Finally**: `GeneratedExamples.cs` - see the modern alternative

## Source Generator Development

To create your own source generator:

1. Create a `netstandard2.0` class library
2. Add required packages:
   ```xml
   <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.8.0" />
   <PackageReference Include="Microsoft.CodeAnalysis.Analyzers" Version="3.3.4" />
   ```
3. Implement `IIncrementalGenerator` (preferred) or `ISourceGenerator`
4. Reference as analyzer in consuming project:
   ```xml
   <ProjectReference Include="..." OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
   ```

## Additional Resources

- [Reflection in .NET](https://learn.microsoft.com/en-us/dotnet/framework/reflection-and-codedom/reflection)
- [Source Generators](https://learn.microsoft.com/en-us/dotnet/csharp/roslyn-sdk/source-generators-overview)
- [Performance Considerations](https://learn.microsoft.com/en-us/dotnet/framework/reflection-and-codedom/security-considerations-for-reflection)

## License

This is a template project for educational purposes.
