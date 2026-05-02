using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;
using Reflection.Models;

namespace Reflection.Examples;

/// <summary>
/// Demonstrates performance considerations and optimizations for reflection
/// </summary>
public static class PerformanceExamples
{
    public static void RunExamples()
    {
        Console.WriteLine("--- Performance ---\n");

        CompareDirectVsReflection();
        CachingReflectionInfo();
        CompiledExpressions();
        EmitExample();
    }

    private static void CompareDirectVsReflection()
    {
        Console.WriteLine("--- Direct Access vs Reflection Performance ---");

        const int iterations = 100000;
        var person = new Person { FirstName = "John", LastName = "Doe", Age = 30 };

        // Direct access
        var sw1 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var name = person.FirstName;
        }
        sw1.Stop();
        Console.WriteLine($"Direct access: {sw1.ElapsedMilliseconds}ms");

        // Reflection access (uncached)
        var sw2 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var prop = typeof(Person).GetProperty("FirstName");
            var name = prop?.GetValue(person);
        }
        sw2.Stop();
        Console.WriteLine($"Reflection (uncached): {sw2.ElapsedMilliseconds}ms");

        // Reflection access (cached PropertyInfo)
        var firstNameProp = typeof(Person).GetProperty("FirstName")!;
        var sw3 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var name = firstNameProp.GetValue(person);
        }
        sw3.Stop();
        Console.WriteLine($"Reflection (cached): {sw3.ElapsedMilliseconds}ms");

        Console.WriteLine($"Slowdown: {sw2.ElapsedMilliseconds / (double)sw1.ElapsedMilliseconds:F1}x (uncached), " +
                         $"{sw3.ElapsedMilliseconds / (double)sw1.ElapsedMilliseconds:F1}x (cached)");
        Console.WriteLine();
    }

    private static void CachingReflectionInfo()
    {
        Console.WriteLine("--- Caching Reflection Information ---");

        // Example of a simple cache
        var cache = new PropertyCache<Person>();

        // First access - builds cache
        var sw1 = Stopwatch.StartNew();
        var props1 = cache.GetProperties();
        sw1.Stop();
        Console.WriteLine($"First access (building cache): {sw1.ElapsedTicks} ticks");

        // Second access - from cache
        var sw2 = Stopwatch.StartNew();
        var props2 = cache.GetProperties();
        sw2.Stop();
        Console.WriteLine($"Second access (from cache): {sw2.ElapsedTicks} ticks");
        Console.WriteLine($"Speedup: {sw1.ElapsedTicks / (double)sw2.ElapsedTicks:F1}x");
        Console.WriteLine();
    }

    private static void CompiledExpressions()
    {
        Console.WriteLine("--- Compiled Expressions (Fast Reflection) ---");

        const int iterations = 100000;
        var person = new Person { FirstName = "John", LastName = "Doe", Age = 30 };

        // Regular reflection
        var prop = typeof(Person).GetProperty("FirstName")!;
        var sw1 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var name = prop.GetValue(person);
        }
        sw1.Stop();
        Console.WriteLine($"Regular reflection: {sw1.ElapsedMilliseconds}ms");

        // Compiled expression
        var getter = CreateGetter<Person, string>("FirstName");
        var sw2 = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++)
        {
            var name = getter(person);
        }
        sw2.Stop();
        Console.WriteLine($"Compiled expression: {sw2.ElapsedMilliseconds}ms");
        Console.WriteLine($"Speedup: {sw1.ElapsedMilliseconds / (double)sw2.ElapsedMilliseconds:F1}x");
        Console.WriteLine();
    }

    private static void EmitExample()
    {
        Console.WriteLine("--- IL Emit (Most Advanced) ---");
        Console.WriteLine("Note: IL Emit provides the fastest reflection alternative");
        Console.WriteLine("but requires complex code. For most cases, compiled expressions suffice.");
        Console.WriteLine("See FastPropertyGetter<T> class for a simple emit example.");
        Console.WriteLine();
    }

    // Helper method to create compiled getter
    private static Func<T, TProperty> CreateGetter<T, TProperty>(string propertyName)
    {
        var param = Expression.Parameter(typeof(T), "obj");
        var property = Expression.Property(param, propertyName);
        return Expression.Lambda<Func<T, TProperty>>(property, param).Compile();
    }
}

// Simple property cache implementation
public class PropertyCache<T>
{
    private PropertyInfo[]? _cachedProperties;

    public PropertyInfo[] GetProperties()
    {
        return _cachedProperties ??= typeof(T).GetProperties();
    }
}

// Example of a fast property accessor using compiled expressions
public static class FastPropertyGetter<T>
{
    private static readonly Dictionary<string, Delegate> Cache = new();

    public static Func<T, TValue> Get<TValue>(string propertyName)
    {
        if (Cache.TryGetValue(propertyName, out var cached))
        {
            return (Func<T, TValue>)cached;
        }

        var param = Expression.Parameter(typeof(T), "obj");
        var property = Expression.Property(param, propertyName);
        var lambda = Expression.Lambda<Func<T, TValue>>(property, param);
        var compiled = lambda.Compile();

        Cache[propertyName] = compiled;
        return compiled;
    }
}
