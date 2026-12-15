using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Heading", Category = "Typography", Description = "Section heading (h1–h4).")]
[HtmlTargetElement("ui-heading", TagStructure = TagStructure.NormalOrSelfClosing)]
public class HeadingTagHelper : TagHelper
{
    [UiParameter("Text", Default = "Heading", Order = 0)]
    public string? Text { get; set; }

    [UiParameter("Level (1–4)", Default = "2", Order = 1)]
    public int Level { get; set; } = 2;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var level = Math.Clamp(Level, 1, 4);
        output.TagName = $"h{level}";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", $"ui-heading ui-heading--{level}");
        output.Content.SetContent(Text);
    }
}
