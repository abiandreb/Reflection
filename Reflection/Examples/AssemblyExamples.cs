using System.Reflection;

namespace Reflection.Examples;

/// <summary>
/// Demonstrates working with assemblies and loading types
/// </summary>
public static class AssemblyExamples
{
    public static void RunExamples()
    {
        Console.WriteLine("--- Assembly Operations ---\n");

        InspectCurrentAssembly();
        LoadAssemblies();
        FindTypesByCondition();
        GetAllTypesInNamespace();
    }

    private static void InspectCurrentAssembly()
    {
        Console.WriteLine("--- Current Assembly Information ---");

        Assembly currentAssembly = Assembly.GetExecutingAssembly();

        Console.WriteLine($"Full Name: {currentAssembly.FullName}");
        Console.WriteLine($"Location: {currentAssembly.Location}");
        Console.WriteLine($"Image Runtime Version: {currentAssembly.ImageRuntimeVersion}");

        var name = currentAssembly.GetName();
        Console.WriteLine($"Name: {name.Name}");
        Console.WriteLine($"Version: {name.Version}");
        Console.WriteLine();
    }

    private static void LoadAssemblies()
    {
        Console.WriteLine("--- Loading Assemblies ---");

        // Get all loaded assemblies
        var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
        Console.WriteLine($"Total loaded assemblies: {loadedAssemblies.Length}");

        // Show first 5
        Console.WriteLine("\nFirst 5 loaded assemblies:");
        foreach (var assembly in loadedAssemblies.Take(5))
        {
            Console.WriteLine($"  - {assembly.GetName().Name}");
        }

        // Load a specific assembly by name
        try
        {
            var systemAssembly = Assembly.Load("System.Runtime");
            Console.WriteLine($"\nLoaded System.Runtime: {systemAssembly.GetName().Version}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading assembly: {ex.Message}");
        }
        Console.WriteLine();
    }

    private static void FindTypesByCondition()
    {
        Console.WriteLine("--- Finding Types by Condition ---");

        Assembly currentAssembly = Assembly.GetExecutingAssembly();

        // Find all classes
        var classes = currentAssembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract)
            .ToList();
        Console.WriteLine($"Total classes: {classes.Count}");

        // Find all interfaces
        var interfaces = currentAssembly.GetTypes()
            .Where(t => t.IsInterface)
            .ToList();
        Console.WriteLine($"Total interfaces: {interfaces.Count}");

        // Find all static classes
        var staticClasses = currentAssembly.GetTypes()
            .Where(t => t.IsClass && t.IsAbstract && t.IsSealed)
            .ToList();
        Console.WriteLine($"Total static classes: {staticClasses.Count}");

        // Find types implementing a specific interface
        var enumerableTypes = currentAssembly.GetTypes()
            .Where(t => t.GetInterfaces().Any(i => i.Name.Contains("IEnumerable")))
            .Take(5)
            .ToList();

        if (enumerableTypes.Any())
        {
            Console.WriteLine("\nTypes implementing IEnumerable:");
            foreach (var type in enumerableTypes)
            {
                Console.WriteLine($"  - {type.Name}");
            }
        }
        Console.WriteLine();
    }

    private static void GetAllTypesInNamespace()
    {
        Console.WriteLine("--- Types in Specific Namespace ---");

        Assembly currentAssembly = Assembly.GetExecutingAssembly();
        string targetNamespace = "Reflection.Models";

        var typesInNamespace = currentAssembly.GetTypes()
            .Where(t => t.Namespace == targetNamespace)
            .ToList();

        Console.WriteLine($"Types in {targetNamespace}:");
        foreach (var type in typesInNamespace)
        {
            var kind = type.IsClass ? "class" :
                      type.IsInterface ? "interface" :
                      type.IsEnum ? "enum" : "other";
            Console.WriteLine($"  - {type.Name} ({kind})");
        }
        Console.WriteLine();
    }
}
