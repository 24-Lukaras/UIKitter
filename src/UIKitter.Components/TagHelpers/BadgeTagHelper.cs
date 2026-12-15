using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Badge", Category = "Feedback", Description = "Small inline status label.")]
[HtmlTargetElement("ui-badge", TagStructure = TagStructure.NormalOrSelfClosing)]
public class BadgeTagHelper : TagHelper
{
    [UiParameter("Text", Default = "New", Order = 0)]
    public string? Text { get; set; }

    [UiParameter("Variant", Default = nameof(BadgeVariant.Neutral), Order = 1)]
    public BadgeVariant Variant { get; set; } = BadgeVariant.Neutral;

    [UiParameter("Pill (rounded)", Default = "false", Order = 2)]
    public bool Pill { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";
        output.TagMode = TagMode.StartTagAndEndTag;
        var css = $"ui-badge ui-badge--{Variant.ToString().ToLowerInvariant()}";
        if (Pill) css += " ui-badge--pill";
        output.Attributes.SetAttribute("class", css);
        output.Content.SetContent(Text);
    }
}
