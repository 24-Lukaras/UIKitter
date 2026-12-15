using System.Text.Json;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using UIKitter.Components.Layout;
using UIKitter.Designer.Models;
using UIKitter.Designer.Services;

namespace UIKitter.Designer.Pages;

/// <summary>
/// Shows the real visual of a design: every node is rendered by its actual tag helper
/// and placed into the matching region of the RCL's <c>_UiLayout</c>.
/// </summary>
public class RenderModel(TagHelperRenderer renderer) : PageModel
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public string Title { get; private set; } = "";

    /// <summary>Rendered HTML per non-empty region.</summary>
    public Dictionary<string, IHtmlContent> Regions { get; } = new(StringComparer.OrdinalIgnoreCase);

    public IActionResult OnGet() => RedirectToPage("/Index");

    public async Task<IActionResult> OnPostAsync([FromForm] string? design)
    {
        PageDesign? model;
        try
        {
            model = string.IsNullOrWhiteSpace(design) ? null : JsonSerializer.Deserialize<PageDesign>(design, Json);
        }
        catch (JsonException)
        {
            model = null;
        }

        if (model is null) return BadRequest("Invalid design JSON.");

        Title = model.Title;
        foreach (var region in UiRegions.All)
        {
            if (model.Regions.TryGetValue(region, out var nodes) && nodes.Count > 0)
                Regions[region] = await renderer.RenderAsync(nodes);
        }

        return Page();
    }
}
