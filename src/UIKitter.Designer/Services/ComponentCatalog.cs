using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Designer.Services;

public enum EditorKind { Text, TextArea, Number, Checkbox, Select }

public sealed record ComponentDescriptor(
    string Key,
    string TagName,
    string DisplayName,
    string Category,
    string? Description,
    IReadOnlyList<ParameterDescriptor> Parameters)
{
    [JsonIgnore] public Type TagHelperType { get; init; } = null!;
}

public sealed record ParameterDescriptor(
    string PropertyName,
    string AttributeName,
    string DisplayName,
    [property: JsonConverter(typeof(JsonStringEnumConverter))] EditorKind Editor,
    IReadOnlyList<string>? Options,
    string? Default)
{
    [JsonIgnore] public PropertyInfo Property { get; init; } = null!;

    /// <summary>
    /// Converts a raw designer value to the property's CLR type.
    /// Returns false for empty or invalid values (the parameter is then left unset).
    /// </summary>
    public bool TryConvert(string? raw, out object? value)
    {
        value = null;
        if (string.IsNullOrEmpty(raw)) return false;

        var type = Nullable.GetUnderlyingType(Property.PropertyType) ?? Property.PropertyType;
        if (type == typeof(string)) { value = raw; return true; }
        if (type == typeof(int) && int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var i)) { value = i; return true; }
        if (type == typeof(bool) && bool.TryParse(raw, out var b)) { value = b; return true; }
        if (type.IsEnum && Enum.TryParse(type, raw, ignoreCase: true, out var e) && Enum.IsDefined(type, e!)) { value = e; return true; }
        return false;
    }
}

/// <summary>
/// Discovers designer components in the UIKitter.Components assembly:
/// every <see cref="ITagHelper"/> marked with <see cref="UiComponentAttribute"/>,
/// and its properties marked with <see cref="UiParameterAttribute"/>.
/// </summary>
public sealed class ComponentCatalog
{
    private readonly Dictionary<string, ComponentDescriptor> _byKey;

    public ComponentCatalog() : this(typeof(UiComponentAttribute).Assembly) { }

    public ComponentCatalog(params Assembly[] assemblies)
    {
        Components = assemblies
            .SelectMany(a => a.GetExportedTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false } && typeof(ITagHelper).IsAssignableFrom(t))
            .Select(Describe)
            .OfType<ComponentDescriptor>()
            .OrderBy(c => c.Category).ThenBy(c => c.DisplayName)
            .ToList();

        _byKey = Components.ToDictionary(c => c.Key, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<ComponentDescriptor> Components { get; }

    public ComponentDescriptor? Find(string key) => _byKey.GetValueOrDefault(key);

    private static ComponentDescriptor? Describe(Type type)
    {
        var meta = type.GetCustomAttribute<UiComponentAttribute>();
        var target = type.GetCustomAttributes<HtmlTargetElementAttribute>().FirstOrDefault();
        if (meta is null || target is null || target.Tag == "*") return null;

        var parameters = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .Select(p => (Property: p, Meta: p.GetCustomAttribute<UiParameterAttribute>()))
            .Where(x => x.Meta is not null)
            .OrderBy(x => x.Meta!.Order).ThenBy(x => x.Property.Name)
            .Select(x => DescribeParameter(x.Property, x.Meta!))
            .OfType<ParameterDescriptor>()
            .ToList();

        return new ComponentDescriptor(target.Tag, target.Tag, meta.DisplayName, meta.Category, meta.Description, parameters)
        {
            TagHelperType = type
        };
    }

    private static ParameterDescriptor? DescribeParameter(PropertyInfo property, UiParameterAttribute meta)
    {
        var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
        (EditorKind Editor, IReadOnlyList<string>? Options)? editor =
            type == typeof(string) ? (meta.Multiline ? EditorKind.TextArea : EditorKind.Text, null) :
            type == typeof(int) ? (EditorKind.Number, null) :
            type == typeof(bool) ? (EditorKind.Checkbox, null) :
            type.IsEnum ? (EditorKind.Select, Enum.GetNames(type)) :
            null;

        if (editor is null) return null; // unsupported property type – not editable in the designer

        var attributeName = property.GetCustomAttribute<HtmlAttributeNameAttribute>()?.Name ?? ToHtmlCase(property.Name);

        return new ParameterDescriptor(property.Name, attributeName, meta.DisplayName, editor.Value.Editor, editor.Value.Options, meta.Default)
        {
            Property = property
        };
    }

    /// <summary>Razor's default property -> attribute name convention ("InputType" -> "input-type").</summary>
    private static string ToHtmlCase(string name) =>
        Regex.Replace(name, "(?<=[a-z0-9])([A-Z])|(?<=[A-Z])([A-Z])(?=[a-z])", "-$1$2").ToLowerInvariant();
}
