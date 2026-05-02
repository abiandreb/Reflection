namespace Reflection.Models;

/// <summary>
/// Custom attribute to mark required properties
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public class RequiredAttribute : Attribute
{
    public string? ErrorMessage { get; set; }
}

/// <summary>
/// Custom attribute to provide description metadata
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Method)]
public class DescriptionAttribute : Attribute
{
    public string Description { get; }

    public DescriptionAttribute(string description)
    {
        Description = description;
    }
}

/// <summary>
/// Attribute to mark methods for automatic registration
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public class AutoRegisterAttribute : Attribute
{
    public string Name { get; }

    public AutoRegisterAttribute(string name)
    {
        Name = name;
    }
}
