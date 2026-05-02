# Quick Start Guide

## Build and Run

```bash
# Build and run all examples
dotnet build
dotnet run --project Reflection
```

The application automatically runs through all reflection and source generation examples.

## Project Overview

This template demonstrates:
- **Reflection**: Runtime type inspection and dynamic code execution
- **Source Generation**: Compile-time code generation with zero runtime cost

## Quick Examples

### Reflection Example: Create Instance Dynamically

```csharp
using System;
using System.Reflection;

// Create instance without knowing the type at compile time
Type personType = typeof(Person);
var person = (Person)Activator.CreateInstance(personType, "John", "Doe", 30);

// Invoke method dynamically
MethodInfo method = personType.GetMethod("Greet");
method.Invoke(person, new object[] { "Hello" });
```

### Source Generation Example: Auto Properties

```csharp
using Reflection.SourceGenerated;

// This partial class...
public partial class PersonViewModel
{
    [AutoNotify]
    private string _name = string.Empty;
}

// Becomes this at compile time:
public partial class PersonViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public string Name
    {
        get => _name;
        set
        {
            if (!Equals(_name, value))
            {
                _name = value;
                OnPropertyChanged(nameof(Name));
            }
        }
    }
}
```

## What You'll See

The application runs through all examples automatically:
1. Type inspection
2. Dynamic method invocation
3. Attribute-based programming
4. Assembly exploration
5. Performance comparisons
6. Source-generated code

## Key Files to Study

### Reflection
- `Examples/TypeInspection.cs` - Start here
- `Examples/DynamicInvocation.cs` - Learn dynamic execution
- `Examples/PerformanceExamples.cs` - Understand the costs

### Source Generation
- `Reflection.SourceGenerators/AutoNotifyGenerator.cs` - ISourceGenerator pattern
- `Reflection.SourceGenerators/EnumExtensionsGenerator.cs` - IIncrementalGenerator pattern
- `SourceGenerated/GeneratedExamples.cs` - See usage

## Common Use Cases

### Reflection is great for:
- Plugins and extensibility
- Serialization/deserialization
- Dependency injection
- Testing and mocking
- Framework development

### Source Generation is great for:
- Performance-critical code
- Reducing boilerplate
- Serializers (JSON, XML, etc.)
- Object mappers
- Validators

## Performance Rule of Thumb

- Direct code: ~1ms
- Compiled expressions: ~5ms (5x slower)
- Cached reflection: ~100ms (100x slower)
- Uncached reflection: ~1000ms (1000x slower)

**Always cache** `Type`, `PropertyInfo`, `MethodInfo` objects!

## Next Steps

1. Run the examples: `dotnet run --project Reflection`
2. Read the code files to understand how each example works
3. Modify Program.cs to comment out examples you don't want to run
4. Experiment with the source generators
5. Build your own reflection-based or source-generated utility

## Tips

- Use reflection for **configuration**, not tight loops
- Use source generation when pattern is **predictable**
- Cache reflection info when you **can't avoid** using it
- Consider compiled expressions for **moderate performance** needs

Happy learning!
