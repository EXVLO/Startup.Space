namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// One preview of a <see cref="PhotoCropViewModel"/>: its label, the prefix of its three form fields, and its shape.
/// </summary>
/// <param name="Aspect">Width divided by height, for example 1 for a circle and 4/3 for a card.</param>
/// <param name="IsRound">True to show the preview as a circle.</param>
public sealed record PhotoCropFrame(string Label, string FieldPrefix, double Aspect, bool IsRound)
{
    /// <summary>
    /// A round preview sent as <c>cropX</c>, <c>cropY</c> and <c>cropSize</c>.
    /// </summary>
    public static PhotoCropFrame Circle(string label) => new(label, "crop", 1, true);

    /// <summary>
    /// A 4:3 preview for person cards, sent as <c>cardX</c>, <c>cardY</c> and <c>cardSize</c>.
    /// </summary>
    public static PhotoCropFrame Card(string label) => new(label, "card", 4.0 / 3.0, false);
}
