namespace Reflection.SourceGenerators;

/// <summary>
/// Marker attribute for AutoNotifyGenerator
/// </summary>
[System.AttributeUsage(System.AttributeTargets.Field)]
public class AutoNotifyAttribute : System.Attribute
{
}

/// <summary>
/// Marker attribute for AutoConstructorGenerator
/// </summary>
[System.AttributeUsage(System.AttributeTargets.Class)]
public class AutoConstructorAttribute : System.Attribute
{
}
