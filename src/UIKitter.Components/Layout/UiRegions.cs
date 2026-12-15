namespace UIKitter.Components.Layout;

/// <summary>
/// Fixed regions of <c>_UiLayout</c>. <see cref="Main"/> maps to the page body,
/// the others map to optional Razor sections of the same name.
/// </summary>
public static class UiRegions
{
    public const string Header = "Header";
    public const string Main = "Main";
    public const string Sidebar = "Sidebar";
    public const string Footer = "Footer";

    public static IReadOnlyList<string> All { get; } = [Header, Main, Sidebar, Footer];

    /// <summary>Name of the shared layout that defines these regions.</summary>
    public const string LayoutName = "_UiLayout";
}
