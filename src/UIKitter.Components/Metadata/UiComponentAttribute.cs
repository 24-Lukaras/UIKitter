namespace UIKitter.Components.Metadata;

/// <summary>
/// Marks a tag helper as a designer-visible UI component.
/// </summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class UiComponentAttribute(string displayName) : Attribute
{
    public string DisplayName { get; } = displayName;
    public string Category { get; init; } = "General";
    public string? Description { get; init; }
}
