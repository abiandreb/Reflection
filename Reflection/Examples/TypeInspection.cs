using System.Reflection;
using Reflection.Models;

namespace Reflection.Examples;

/// <summary>
/// Demonstrates type inspection using reflection
/// </summary>
public static class TypeInspection
{
    public static void RunExamples()
    {
        Console.WriteLine("--- Type Inspection ---\n");

        InspectType();
        InspectProperties();
        InspectMethods();
        InspectFields();
        InspectConstructors();
        InspectAttributes();
        InspectGenericTypes();
        InspectInheritance();
    }

    private static void InspectType()
    {
        Console.WriteLine("--- Type Information ---");
        Type personType = typeof(Person);

        Console.WriteLine($"Full Name: {personType.FullName}");
        Console.WriteLine($"Namespace: {personType.Namespace}");
        Console.WriteLine($"Assembly: {personType.Assembly.GetName().Name}");
        Console.WriteLine($"Is Class: {personType.IsClass}");
        Console.WriteLine($"Is Public: {personType.IsPublic}");
        Console.WriteLine($"Is Abstract: {personType.IsAbstract}");
        Console.WriteLine($"Is Sealed: {personType.IsSealed}");
        Console.WriteLine();
    }

    private static void InspectProperties()
    {
        Console.WriteLine("--- Properties ---");
        Type personType = typeof(Person);

        // Get all public properties
        PropertyInfo[] properties = personType.GetProperties();
        foreach (var prop in properties)
        {
            Console.WriteLine($"  {prop.Name}:");
            Console.WriteLine($"    Type: {prop.PropertyType.Name}");
            Console.WriteLine($"    Can Read: {prop.CanRead}");
            Console.WriteLine($"    Can Write: {prop.CanWrite}");
            Console.WriteLine($"    Is Virtual: {prop.GetMethod?.IsVirtual}");
        }
        Console.WriteLine();
    }

    private static void InspectMethods()
    {
        Console.WriteLine("--- Methods ---");
        Type personType = typeof(Person);

        // Get public instance methods (excluding inherited)
        MethodInfo[] methods = personType.GetMethods(
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

        foreach (var method in methods.Where(m => !m.IsSpecialName)) // Exclude property getters/setters
        {
            Console.WriteLine($"  {method.Name}:");
            Console.WriteLine($"    Return Type: {method.ReturnType.Name}");

            var parameters = method.GetParameters();
            if (parameters.Length > 0)
            {
                Console.WriteLine($"    Parameters:");
                foreach (var param in parameters)
                {
                    var defaultValue = param.HasDefaultValue ? $" = {param.DefaultValue}" : "";
                    Console.WriteLine($"      {param.ParameterType.Name} {param.Name}{defaultValue}");
                }
            }
        }
        Console.WriteLine();
    }

    private static void InspectFields()
    {
        Console.WriteLine("--- Fields (including private) ---");
        Type personType = typeof(Person);

        FieldInfo[] fields = personType.GetFields(
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (var field in fields)
        {
            Console.WriteLine($"  {field.Name}:");
            Console.WriteLine($"    Type: {field.FieldType.Name}");
            Console.WriteLine($"    Is Private: {field.IsPrivate}");
            Console.WriteLine($"    Is Public: {field.IsPublic}");
        }
        Console.WriteLine();
    }

    private static void InspectConstructors()
    {
        Console.WriteLine("--- Constructors ---");
        Type personType = typeof(Person);

        ConstructorInfo[] constructors = personType.GetConstructors();
        foreach (var ctor in constructors)
        {
            var parameters = ctor.GetParameters();
            var paramStr = string.Join(", ", parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"));
            Console.WriteLine($"  Person({paramStr})");
        }
        Console.WriteLine();
    }

    private static void InspectAttributes()
    {
        Console.WriteLine("--- Attributes ---");
        Type personType = typeof(Person);

        // Class attributes
        var classAttrs = personType.GetCustomAttributes();
        Console.WriteLine($"Class attributes: {string.Join(", ", classAttrs.Select(a => a.GetType().Name))}");

        // Property attributes
        var ageProperty = personType.GetProperty("Age")!;
        var propAttrs = ageProperty.GetCustomAttributes();
        Console.WriteLine($"Age property attributes: {string.Join(", ", propAttrs.Select(a => a.GetType().Name))}");

        // Method attributes
        var contactProperty = personType.GetProperty("ContactInfo")!;
        var obsoleteAttr = contactProperty.GetCustomAttribute<ObsoleteAttribute>();
        if (obsoleteAttr != null)
        {
            Console.WriteLine($"ContactInfo is obsolete: {obsoleteAttr.Message}");
        }
        Console.WriteLine();
    }

    private static void InspectGenericTypes()
    {
        Console.WriteLine("--- Generic Types ---");
        Type repoType = typeof(GenericRepository<Person>);

        Console.WriteLine($"Is Generic Type: {repoType.IsGenericType}");
        Console.WriteLine($"Generic Type Definition: {repoType.GetGenericTypeDefinition().Name}");

        Type[] genericArgs = repoType.GetGenericArguments();
        Console.WriteLine($"Generic Arguments: {string.Join(", ", genericArgs.Select(t => t.Name))}");
        Console.WriteLine();
    }

    private static void InspectInheritance()
    {
        Console.WriteLine("--- Inheritance Hierarchy ---");
        Type employeeType = typeof(Employee);

        Console.WriteLine($"Base Type: {employeeType.BaseType?.Name}");
        Console.WriteLine($"Is Subclass of Person: {employeeType.IsSubclassOf(typeof(Person))}");
        Console.WriteLine($"Is Assignable From Person: {typeof(Person).IsAssignableFrom(employeeType)}");

        // Walk up the inheritance chain
        Console.WriteLine("\nInheritance chain:");
        Type? currentType = employeeType;
        while (currentType != null)
        {
            Console.WriteLine($"  -> {currentType.Name}");
            currentType = currentType.BaseType;
        }
        Console.WriteLine();
    }
}
