namespace Reflection.Models;

/// <summary>
/// Sample class for reflection demonstrations
/// </summary>
[Description("A person entity")]
[Serializable]
public class Person
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    [Required]
    public int Age { get; set; }

    [Obsolete("Use Email instead")]
    public string? ContactInfo { get; set; }

    public string Email { get; set; } = string.Empty;

    private string _secret = "Hidden data";

    public Person() { }

    public Person(string firstName, string lastName, int age)
    {
        FirstName = firstName;
        LastName = lastName;
        Age = age;
    }

    public string GetFullName() => $"{FirstName} {LastName}";

    public void Greet(string greeting = "Hello")
    {
        Console.WriteLine($"{greeting}, I'm {GetFullName()}!");
    }

    private void SecretMethod()
    {
        Console.WriteLine($"Secret: {_secret}");
    }
}

public class Employee : Person
{
    public string Department { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    public Employee() { }

    public Employee(string firstName, string lastName, int age, string department)
        : base(firstName, lastName, age)
    {
        Department = department;
    }
}

public static class Calculator
{
    public static int Add(int a, int b) => a + b;
    public static int Multiply(int a, int b) => a * b;
}

public class GenericRepository<T> where T : class
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);
    public IEnumerable<T> GetAll() => _items;
    public Type GetItemType() => typeof(T);
}
