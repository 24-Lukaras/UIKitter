namespace UIKitter.Designer.Models;

/// <summary>A page being designed: fixed layout regions, each holding an ordered list of components.</summary>
public sealed class PageDesign
{
    /// <summary>Page name, used as the generated file name (e.g. "Demo" -> Demo.cshtml).</summary>
    public string Name { get; set; } = "Demo";

    public string Title { get; set; } = "Demo page";

    /// <summary>Region name (see <c>UiRegions</c>) -> components in display order.</summary>
    public Dictionary<string, List<ComponentNode>> Regions { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

/// <summary>One placed component instance.</summary>
public sealed class ComponentNode
{
    public string Id { get; set; } = "";

    /// <summary>Key of the component in the catalog (its tag name, e.g. "ui-button").</summary>
    public string ComponentKey { get; set; } = "";

    /// <summary>Property name -> raw value as edited in the designer.</summary>
    public Dictionary<string, string?> Values { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
