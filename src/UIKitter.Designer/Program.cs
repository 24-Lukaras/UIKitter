using UIKitter.Components.Layout;
using UIKitter.Designer.Models;
using UIKitter.Designer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<ComponentCatalog>();
builder.Services.AddSingleton<CshtmlGenerator>();
builder.Services.AddSingleton<TagHelperRenderer>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages().WithStaticAssets();

// Component discovery: everything the designer needs to build its palette and property panel.
app.MapGet("/api/components", (ComponentCatalog catalog) => new
{
    Regions = UiRegions.All,
    Components = catalog.Components
});

// Generates the .cshtml source for a design (download happens client-side).
app.MapPost("/api/generate", (PageDesign design, CshtmlGenerator generator) =>
    Results.Text(generator.Generate(design), "text/plain; charset=utf-8"));

app.Run();
