using Reflection.Examples;
using Reflection.SourceGenerated;

namespace Reflection;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Reflection & Source Generation Examples ===\n");

        TypeInspection.RunExamples();
        DynamicInvocation.RunExamples();
        AttributeExamples.RunExamples();
        AssemblyExamples.RunExamples();
        PerformanceExamples.RunExamples();
        GeneratedExamples.RunExamples();

        Console.WriteLine("\nDone!");
    }
}