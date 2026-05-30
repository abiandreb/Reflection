using System.Diagnostics;
using System.Linq.Expressions;
using Reflection.Models;

namespace Reflection.Examples;

/// <summary>
/// Demonstrates performance considerations and optimizations for reflection
/// </summary>
public static class PerformanceExamples
{
    private const int Iterations = 100_000;

    public static void RunExamples()
    {
        Console.WriteLine("--- Performance ---\n");

        var person = new Person { FirstName = "John", LastName = "Doe", Age = 30 };

        CompareAccessMethods(person);
        CompiledExpressionDemo(person);
    }

    private static void CompareAccessMethods(Person person)
    {
        Console.WriteLine("--- Direct vs Reflection ---");

        // 1. Direct access (fastest)
        var direct = Measure(() => { _ = person.FirstName; });
        Console.WriteLine($"Direct access:          {direct.ElapsedMilliseconds}ms");

        // 2. Reflection — lookup PropertyInfo every time (slowest)
        var uncached = Measure(() =>
        {
            var prop = typeof(Person).GetProperty("FirstName");
            _ = prop?.GetValue(person);
        });
        Console.WriteLine($"Reflection (uncached):  {uncached.ElapsedMilliseconds}ms");

        // 3. Reflection — reuse the same PropertyInfo (faster)
        var cachedProp = typeof(Person).GetProperty("FirstName")!;
        var cached = Measure(() => { _ = cachedProp.GetValue(person); });
        Console.WriteLine($"Reflection (cached):    {cached.ElapsedMilliseconds}ms");

        Console.WriteLine();
    }

    private static void CompiledExpressionDemo(Person person)
    {
        Console.WriteLine("--- Compiled Expressions (Fast Reflection) ---");

        // Regular reflection with cached PropertyInfo
        var prop = typeof(Person).GetProperty("FirstName")!;
        var reflection = Measure(() => { _ = prop.GetValue(person); });
        Console.WriteLine($"Cached reflection:      {reflection.ElapsedMilliseconds}ms");

        // Compiled expression — builds a delegate once, then runs at near-direct speed
        var getter = BuildGetter<Person, string>("FirstName");
        var compiled = Measure(() => { _ = getter(person); });
        Console.WriteLine($"Compiled expression:    {compiled.ElapsedMilliseconds}ms");

        Console.WriteLine();
    }

    // Runs an action N times and returns the stopwatch
    private static Stopwatch Measure(Action action)
    {
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < Iterations; i++)
            action();
        sw.Stop();
        return sw;
    }

    // Builds a fast property getter using expression trees
    private static Func<T, TProperty> BuildGetter<T, TProperty>(string propertyName)
    {
        var param = Expression.Parameter(typeof(T), "obj");
        var property = Expression.Property(param, propertyName);
        return Expression.Lambda<Func<T, TProperty>>(property, param).Compile();
    }
}
