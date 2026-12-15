using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Button", Category = "Actions", Description = "Button, or a link styled as a button.")]
[HtmlTargetElement("ui-button", TagStructure = TagStructure.NormalOrSelfClosing)]
public class ButtonTagHelper : TagHelper
{
    [UiParameter("Text", Default = "Click me", Order = 0)]
    public string? Text { get; set; }

    [UiParameter("Link (href)", Order = 1)]
    public string? Href { get; set; }

    [UiParameter("Variant", Default = nameof(ButtonVariant.Primary), Order = 2)]
    public ButtonVariant Variant { get; set; } = ButtonVariant.Primary;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var isLink = !string.IsNullOrWhiteSpace(Href);
        output.TagName = isLink ? "a" : "button";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", $"ui-btn ui-btn--{Variant.ToString().ToLowerInvariant()}");
        if (isLink)
            output.Attributes.SetAttribute("href", Href);
        else
            output.Attributes.SetAttribute("type", "button");
        output.Content.SetContent(Text);
    }
}
