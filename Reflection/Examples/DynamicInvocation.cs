using System.Reflection;
using Reflection.Models;

namespace Reflection.Examples;

/// <summary>
/// Demonstrates dynamic instance creation and method invocation
/// </summary>
public static class DynamicInvocation
{
    public static void RunExamples()
    {
        Console.WriteLine("--- Dynamic Invocation ---\n");

        CreateInstancesWithActivator();
        CreateInstancesWithConstructorInfo();
        InvokeMethodsDynamically();
        AccessPropertiesDynamically();
        AccessPrivateMembers();
        InvokeStaticMethods();
        WorkWithIndexers();
    }

    private static void CreateInstancesWithActivator()
    {
        Console.WriteLine("--- Creating Instances with Activator ---");

        // Using Activator.CreateInstance
        var person1 = (Person)Activator.CreateInstance(typeof(Person))!;
        person1.FirstName = "John";
        person1.LastName = "Doe";
        Console.WriteLine($"Created: {person1.GetFullName()}");

        // With constructor parameters
        var person2 = (Person)Activator.CreateInstance(
            typeof(Person),
            "Jane", "Smith", 30)!;
        Console.WriteLine($"Created: {person2.GetFullName()}, Age: {person2.Age}");

        // Generic version
        var person3 = Activator.CreateInstance<Person>();
        person3.FirstName = "Bob";
        Console.WriteLine($"Created: {person3.FirstName}");
        Console.WriteLine();
    }

    private static void CreateInstancesWithConstructorInfo()
    {
        Console.WriteLine("--- Creating Instances with ConstructorInfo ---");

        Type personType = typeof(Person);

        // Get specific constructor
        ConstructorInfo? ctor = personType.GetConstructor(
            new[] { typeof(string), typeof(string), typeof(int) });

        if (ctor != null)
        {
            var person = (Person)ctor.Invoke(new object[] { "Alice", "Johnson", 25 });
            Console.WriteLine($"Created via ConstructorInfo: {person.GetFullName()}, Age: {person.Age}");
        }
        Console.WriteLine();
    }

    private static void InvokeMethodsDynamically()
    {
        Console.WriteLine("--- Invoking Methods Dynamically ---");

        var person = new Person { FirstName = "Tom", LastName = "Brown", Age = 35 };
        Type personType = typeof(Person);

        // Invoke method without parameters
        MethodInfo? getFullNameMethod = personType.GetMethod("GetFullName");
        var fullName = getFullNameMethod?.Invoke(person, null);
        Console.WriteLine($"GetFullName result: {fullName}");

        // Invoke method with parameters
        MethodInfo? greetMethod = personType.GetMethod("Greet");
        greetMethod?.Invoke(person, new object[] { "Hi" });

        // Invoke with default parameter
        greetMethod?.Invoke(person, new object[] { Type.Missing }); // Uses default "Hello"
        Console.WriteLine();
    }

    private static void AccessPropertiesDynamically()
    {
        Console.WriteLine("--- Accessing Properties Dynamically ---");

        var person = new Person();
        Type personType = typeof(Person);

        // Set property value
        PropertyInfo? firstNameProp = personType.GetProperty("FirstName");
        firstNameProp?.SetValue(person, "Dynamic");

        PropertyInfo? lastNameProp = personType.GetProperty("LastName");
        lastNameProp?.SetValue(person, "User");

        PropertyInfo? ageProp = personType.GetProperty("Age");
        ageProp?.SetValue(person, 40);

        // Get property values
        Console.WriteLine($"FirstName: {firstNameProp?.GetValue(person)}");
        Console.WriteLine($"LastName: {lastNameProp?.GetValue(person)}");
        Console.WriteLine($"Age: {ageProp?.GetValue(person)}");
        Console.WriteLine();
    }

    private static void AccessPrivateMembers()
    {
        Console.WriteLine("--- Accessing Private Members ---");

        var person = new Person();
        Type personType = typeof(Person);

        // Access private field
        FieldInfo? secretField = personType.GetField("_secret",
            BindingFlags.NonPublic | BindingFlags.Instance);

        if (secretField != null)
        {
            Console.WriteLine($"Private field value: {secretField.GetValue(person)}");
            secretField.SetValue(person, "Modified secret");
            Console.WriteLine($"Modified value: {secretField.GetValue(person)}");
        }

        // Invoke private method
        MethodInfo? secretMethod = personType.GetMethod("SecretMethod",
            BindingFlags.NonPublic | BindingFlags.Instance);

        secretMethod?.Invoke(person, null);
        Console.WriteLine();
    }

    private static void InvokeStaticMethods()
    {
        Console.WriteLine("--- Invoking Static Methods ---");

        Type calcType = typeof(Calculator);

        MethodInfo? addMethod = calcType.GetMethod("Add");
        var sum = addMethod?.Invoke(null, new object[] { 5, 3 }); // null for static
        Console.WriteLine($"Calculator.Add(5, 3) = {sum}");

        MethodInfo? multiplyMethod = calcType.GetMethod("Multiply");
        var product = multiplyMethod?.Invoke(null, new object[] { 4, 7 });
        Console.WriteLine($"Calculator.Multiply(4, 7) = {product}");
        Console.WriteLine();
    }

    private static void WorkWithIndexers()
    {
        Console.WriteLine("--- Working with Indexers ---");

        var dict = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2 };
        Type dictType = dict.GetType();

        // Get indexer property (named "Item" by convention)
        PropertyInfo? indexer = dictType.GetProperty("Item");

        if (indexer != null)
        {
            // Get value using indexer
            var value = indexer.GetValue(dict, new object[] { "one" });
            Console.WriteLine($"dict[\"one\"] = {value}");

            // Set value using indexer
            indexer.SetValue(dict, 99, new object[] { "one" });
            Console.WriteLine($"After setting: dict[\"one\"] = {dict["one"]}");
        }
        Console.WriteLine();
    }
}
