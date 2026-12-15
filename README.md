# UIKitter – proof of concept

| Project | Role |
|---|---|
| `src/UIKitter.Components` | Razor Class Library holding all UI: tag helpers (`ui-heading`, `ui-text`, `ui-button`, `ui-alert`, `ui-card`, `ui-input`, `ui-badge`), `ui-kit.css` and the `_UiLayout` layout with the regions Header, Main, Sidebar and Footer. |
| `src/UIKitter.Web` | The product app. It has no UI code of its own and uses only the RCL. |
| `src/UIKitter.Designer` | Discovers components in the RCL, places them into layout regions, shows the real rendering, and generates a `.cshtml` page. |

## Run

```
dotnet run --project src/UIKitter.Designer   # http://localhost:5247
dotnet run --project src/UIKitter.Web        # http://localhost:5202
```

## Designer workflow

1. Drag components from the palette into the Header, Main, Sidebar or Footer regions, or click one to add it to Main.
2. Select a component and edit its parameters in the property panel.
3. Click **Render ↗** to see the real visual. The tag helpers run directly and fill the RCL layout.
4. Click **Generate .cshtml**, then **Download**. Put the file in `src/UIKitter.Web/Pages/Generated/` and open `/Generated/{Name}` in the Web app.

Designs autosave in the browser. You can save one with **Export JSON** and load it with **Import JSON**. `samples/Demo.design.json` is an example design to import.

## Making a component designer-visible

```csharp
[UiComponent("Badge", Category = "Feedback")]
[HtmlTargetElement("ui-badge")]
public class BadgeTagHelper : TagHelper
{
    [UiParameter("Text", Default = "New")] public string? Text { get; set; }
    [UiParameter("Variant")] public BadgeVariant Variant { get; set; }   // enum -> dropdown
    [UiParameter("Pill")] public bool Pill { get; set; }                 // bool -> checkbox
}
```

Supported parameter types are `string` (text box, or textarea with `Multiline = true`), `int`, `bool` and enums.
