
namespace Reflection.SourceGenerated;

/// <summary>
/// Examples of using source-generated code
/// </summary>
public static class GeneratedExamples
{
    public static void RunExamples()
    {
        Console.WriteLine("--- Source Generation ---\n");

        AutoNotifyExample();
        EnumExtensionsExample();
        AutoConstructorExample();
    }

    private static void AutoNotifyExample()
    {
        Console.WriteLine("--- AutoNotify (INotifyPropertyChanged) ---");

        var viewModel = new PersonViewModel();

        // Subscribe to property changes
        viewModel.PropertyChanged += (sender, e) =>
        {
            Console.WriteLine($"Property changed: {e.PropertyName}");
        };

        // These will trigger notifications
        viewModel.Name = "John Doe";
        viewModel.Age = 30;
        viewModel.Email = "john@example.com";

        Console.WriteLine($"\nFinal state: {viewModel.Name}, {viewModel.Age}, {viewModel.Email}");
        Console.WriteLine();
    }

    private static void EnumExtensionsExample()
    {
        Console.WriteLine("--- Enum Extensions (Generated) ---");

        var status = OrderStatus.Shipped;

        // Generated ToStringFast method (faster than .ToString())
        Console.WriteLine($"Status (fast): {status.ToStringFast()}");

        // Generated GetValues method
        var allStatuses = OrderStatusExtensions.GetValues();
        Console.WriteLine($"All statuses: {string.Join(", ", allStatuses.Select(s => s.ToStringFast()))}");

        // Generated IsDefined method
        Console.WriteLine($"Is 'Shipped' defined: {status.IsDefined()}");

        var invalid = (OrderStatus)999;
        Console.WriteLine($"Is 999 defined: {invalid.IsDefined()}");
        Console.WriteLine();
    }

    private static void AutoConstructorExample()
    {
        Console.WriteLine("--- Auto-Generated Constructor ---");

        // Constructor is generated based on fields
        var product = new Product("Laptop", 999.99m, "TECH");

        Console.WriteLine($"Product: {product.GetName()}, ${product.GetPrice()}, Category: {product.GetCategory()}");
        Console.WriteLine();
    }
}

// Example 1: Using AutoNotify attribute
public partial class PersonViewModel
{
    [AutoNotify]
    private string _name = string.Empty;

    [AutoNotify]
    private int _age;

    [AutoNotify]
    private string _email = string.Empty;

    // Properties Name, Age, Email will be generated with INotifyPropertyChanged
}

// Example 2: Enum for extension generation
public enum OrderStatus
{
    Pending,
    Processing,
    Shipped,
    Delivered,
    Cancelled
}

// Example 3: Using AutoConstructor attribute
[AutoConstructor]
public partial class Product
{
    private readonly string _name;
    private readonly decimal _price;
    private readonly string _category;

    // Constructor will be generated: Product(string name, decimal price, string category)

    public string GetName() => _name;
    public decimal GetPrice() => _price;
    public string GetCategory() => _category;
}
