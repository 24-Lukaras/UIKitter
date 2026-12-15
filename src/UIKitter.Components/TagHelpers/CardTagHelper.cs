using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Card", Category = "Content", Description = "Boxed content with a title.")]
[HtmlTargetElement("ui-card", TagStructure = TagStructure.NormalOrSelfClosing)]
public class CardTagHelper : TagHelper
{
    [UiParameter("Title", Default = "Card title", Order = 0)]
    public string? Title { get; set; }

    [UiParameter("Body", Default = "Card body text.", Multiline = true, Order = 1)]
    public string? Body { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "section";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "ui-card");

        output.Content.Clear();
        if (!string.IsNullOrEmpty(Title))
        {
            output.Content.AppendHtml("<h3 class=\"ui-card__title\">");
            output.Content.Append(Title);
            output.Content.AppendHtml("</h3>");
        }
        output.Content.AppendHtml("<div class=\"ui-card__body\">");
        output.Content.Append(Body);
        output.Content.AppendHtml("</div>");
    }
}
