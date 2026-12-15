using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Components.Metadata;

namespace UIKitter.Components.TagHelpers;

[UiComponent("Alert", Category = "Feedback", Description = "Highlighted message box.")]
[HtmlTargetElement("ui-alert", TagStructure = TagStructure.NormalOrSelfClosing)]
public class AlertTagHelper : TagHelper
{
    [UiParameter("Message", Default = "Something worth noticing happened.", Multiline = true, Order = 0)]
    public string? Message { get; set; }

    [UiParameter("Type", Default = nameof(AlertType.Info), Order = 1)]
    public AlertType Type { get; set; } = AlertType.Info;

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "div";
        output.TagMode = TagMode.StartTagAndEndTag;
        output.Attributes.SetAttribute("class", $"ui-alert ui-alert--{Type.ToString().ToLowerInvariant()}");
        output.Attributes.SetAttribute("role", Type is AlertType.Error or AlertType.Warning ? "alert" : "status");
        output.Content.SetContent(Message);
    }
}
