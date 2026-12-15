using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Text", Category = "Typography", Description = "Paragraph of text.")]
[HtmlTargetElement("ui-text", TagStructure = TagStructure.NormalOrSelfClosing)]
public class TextTagHelper : TagHelper
{
    [UiParameter("Text", Default = "Lorem ipsum dolor sit amet.", Multiline = true)]
    public string? Text { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "p";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "ui-text");
        output.Content.SetContent(Text);
    }
}
