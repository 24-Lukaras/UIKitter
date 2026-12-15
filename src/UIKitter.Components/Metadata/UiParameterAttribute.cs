namespace UIKitter.Components.Metadata;

/// <summary>
/// Marks a tag helper property as an editable designer parameter.
/// The editor kind is inferred from the property type (string, int, bool, enum).
/// </summary>
[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public sealed class UiParameterAttribute(string displayName) : Attribute
{
    public string DisplayName { get; } = displayName;

    /// <summary>Default value as it would be written in markup (e.g. "Primary", "2", "true").</summary>
    public string? Default { get; init; }

    /// <summary>Render a multi-line editor for string parameters.</summary>
    public bool Multiline { get; init; }

    /// <summary>Ordering within the property panel.</summary>
    public int Order { get; init; }
}
