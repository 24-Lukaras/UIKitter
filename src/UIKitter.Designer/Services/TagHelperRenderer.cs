using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Razor.TagHelpers;
using UIKitter.Designer.Models;

namespace UIKitter.Designer.Services;

/// <summary>
/// Renders designer nodes to HTML by executing the real tag helpers directly,
/// without compiling Razor. Uses the same catalog metadata and value conversion as
/// <see cref="CshtmlGenerator"/>, so the preview matches the generated page.
/// </summary>
public sealed class TagHelperRenderer(ComponentCatalog catalog, IServiceProvider services)
{
    public async Task<IHtmlContent> RenderAsync(IEnumerable<ComponentNode> nodes)
    {
        var builder = new HtmlContentBuilder();
        foreach (var node in nodes)
        {
            builder.AppendHtml(await RenderAsync(node));
            builder.AppendHtmlLine("");
        }
        return builder;
    }

    public async Task<IHtmlContent> RenderAsync(ComponentNode node)
    {
        var component = catalog.Find(node.ComponentKey);
        if (component is null)
            return new HtmlString($"<!-- unknown component {HtmlEncoder.Default.Encode(node.ComponentKey)} -->");

        var tagHelper = (ITagHelper)ActivatorUtilities.CreateInstance(services, component.TagHelperType);
        foreach (var p in component.Parameters)
        {
            if (p.TryConvert(node.Values.GetValueOrDefault(p.PropertyName), out var value))
                p.Property.SetValue(tagHelper, value);
        }

        var context = new TagHelperContext(
            component.TagName,
            new TagHelperAttributeList(),
            new Dictionary<object, object>(),
            Guid.NewGuid().ToString("N"));

        var output = new TagHelperOutput(
            component.TagName,
            new TagHelperAttributeList(),
            (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()))
        {
            TagMode = TagMode.SelfClosing
        };

        tagHelper.Init(context);
        await tagHelper.ProcessAsync(context, output);

        await using var writer = new StringWriter(new StringBuilder());
        output.WriteTo(writer, HtmlEncoder.Default);
        return new HtmlString(writer.ToString());
    }
}
