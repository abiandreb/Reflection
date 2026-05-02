using System.Reflection;
using Reflection.Models;

namespace Reflection.Examples;

/// <summary>
/// Demonstrates working with attributes via reflection
/// </summary>
public static class AttributeExamples
{
    public static void RunExamples()
    {
        Console.WriteLine("--- Attributes ---\n");

        ReadClassAttributes();
        ReadPropertyAttributes();
        ValidateRequiredProperties();
        FindMethodsByAttribute();
        CheckObsoleteMembers();
    }

    private static void ReadClassAttributes()
    {
        Console.WriteLine("--- Reading Class Attributes ---");

        Type personType = typeof(Person);

        // Check if attribute exists
        bool hasDescription = personType.IsDefined(typeof(DescriptionAttribute), false);
        Console.WriteLine($"Has DescriptionAttribute: {hasDescription}");

        // Get specific attribute
        var descAttr = personType.GetCustomAttribute<DescriptionAttribute>();
        if (descAttr != null)
        {
            Console.WriteLine($"Description: {descAttr.Description}");
        }

        // Get all attributes
        var allAttrs = personType.GetCustomAttributes();
        Console.WriteLine($"All attributes: {string.Join(", ", allAttrs.Select(a => a.GetType().Name))}");
        Console.WriteLine();
    }

    private static void ReadPropertyAttributes()
    {
        Console.WriteLine("--- Reading Property Attributes ---");

        Type personType = typeof(Person);

        foreach (var prop in personType.GetProperties())
        {
            var attrs = prop.GetCustomAttributes().ToList();
            if (attrs.Any())
            {
                Console.WriteLine($"{prop.Name}:");
                foreach (var attr in attrs)
                {
                    Console.WriteLine($"  - {attr.GetType().Name}");

                    if (attr is RequiredAttribute reqAttr)
                    {
                        Console.WriteLine($"    ErrorMessage: {reqAttr.ErrorMessage ?? "N/A"}");
                    }
                    else if (attr is ObsoleteAttribute obsAttr)
                    {
                        Console.WriteLine($"    Message: {obsAttr.Message}");
                    }
                }
            }
        }
        Console.WriteLine();
    }

    private static void ValidateRequiredProperties()
    {
        Console.WriteLine("--- Validating Required Properties ---");

        var person = new Person { FirstName = "John", LastName = "Doe" }; // Missing Age

        Type personType = typeof(Person);
        var errors = new List<string>();

        foreach (var prop in personType.GetProperties())
        {
            var requiredAttr = prop.GetCustomAttribute<RequiredAttribute>();
            if (requiredAttr != null)
            {
                var value = prop.GetValue(person);

                // Check if value is default/null
                bool isInvalid = value == null ||
                                 (value.GetType().IsValueType && value.Equals(Activator.CreateInstance(value.GetType())));

                if (isInvalid)
                {
                    var error = requiredAttr.ErrorMessage ?? $"{prop.Name} is required";
                    errors.Add(error);
                    Console.WriteLine($"Validation error: {error}");
                }
            }
        }

        if (!errors.Any())
        {
            Console.WriteLine("All required properties are valid!");
        }
        Console.WriteLine();
    }

    private static void FindMethodsByAttribute()
    {
        Console.WriteLine("--- Finding Methods by Attribute ---");

        // Example class with AutoRegister attributes
        var testClass = new TestService();
        Type testType = typeof(TestService);

        var methodsToRegister = testType.GetMethods()
            .Where(m => m.IsDefined(typeof(AutoRegisterAttribute), false))
            .ToList();

        Console.WriteLine("Methods marked with [AutoRegister]:");
        foreach (var method in methodsToRegister)
        {
            var attr = method.GetCustomAttribute<AutoRegisterAttribute>()!;
            Console.WriteLine($"  {method.Name} -> registered as '{attr.Name}'");
        }
        Console.WriteLine();
    }

    private static void CheckObsoleteMembers()
    {
        Console.WriteLine("--- Checking Obsolete Members ---");

        Type personType = typeof(Person);

        // Find obsolete properties
        var obsoleteProps = personType.GetProperties()
            .Where(p => p.IsDefined(typeof(ObsoleteAttribute), false))
            .ToList();

        foreach (var prop in obsoleteProps)
        {
            var attr = prop.GetCustomAttribute<ObsoleteAttribute>()!;
            Console.WriteLine($"Property '{prop.Name}' is obsolete: {attr.Message}");
        }
        Console.WriteLine();
    }
}

// Example service class for attribute demonstration
public class TestService
{
    [AutoRegister("command1")]
    public void ProcessCommand1()
    {
        Console.WriteLine("Processing command 1");
    }

    [AutoRegister("command2")]
    public void ProcessCommand2()
    {
        Console.WriteLine("Processing command 2");
    }

    public void UnregisteredMethod()
    {
        Console.WriteLine("Not registered");
    }
}
