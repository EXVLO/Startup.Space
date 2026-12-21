namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// A link tile in the home page's style: an icon from icons.svg, a title and one line of text.
/// </summary>
public sealed record LinkTileViewModel(string Href, string Icon, string Title, string Text);
