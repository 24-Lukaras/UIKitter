using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Input", Category = "Forms", Description = "Labelled text input.")]
[HtmlTargetElement("ui-input", TagStructure = TagStructure.NormalOrSelfClosing)]
public class InputTagHelper : TagHelper
{
    [UiParameter("Label", Default = "Label", Order = 0)]
    public string? Label { get; set; }

    [UiParameter("Field name", Default = "field", Order = 1)]
    public string? Name { get; set; }

    [UiParameter("Placeholder", Order = 2)]
    public string? Placeholder { get; set; }

    [UiParameter("Input type", Default = nameof(TagHelpers.InputType.Text), Order = 3)]
    public InputType InputType { get; set; } = InputType.Text;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        var enc = HtmlEncoder.Default;
        var id = enc.Encode($"ui-input-{(string.IsNullOrEmpty(Name) ? context.UniqueId : Name)}");

        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", "ui-field");

        output.Content.Clear();
        output.Content.AppendHtml($"<label class=\"ui-field__label\" for=\"{id}\">");
        output.Content.Append(Label);
        output.Content.AppendHtml("</label>");
        output.Content.AppendHtml(
            $"<input class=\"ui-field__input\" id=\"{id}\" name=\"{enc.Encode(Name ?? "")}\" " +
            $"type=\"{InputType.ToString().ToLowerInvariant()}\" placeholder=\"{enc.Encode(Placeholder ?? "")}\" />");
    }
}
