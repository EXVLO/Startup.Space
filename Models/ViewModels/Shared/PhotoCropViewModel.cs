namespace StartupLab.Models.ViewModels.Shared;

/// <summary>
/// A picture upload with one preview per shape (for example a circle and a 4:3 card). In each preview the user drags
/// and zooms to choose the part shown; the choice is sent as <c>{prefix}X</c>, <c>{prefix}Y</c> and <c>{prefix}Size</c>
/// (see <c>ImageCrop</c>).
/// </summary>
/// <param name="InputName">The name of the file field, for example <c>photo</c>.</param>
/// <param name="IsRequired">True when the form can't be sent without a file.</param>
/// <param name="Hint">One line under the field, for example the allowed types and size.</param>
/// <param name="Frames">The previews, in the order they are shown.</param>
public sealed record PhotoCropViewModel(string InputName, bool IsRequired, string Hint, IReadOnlyList<PhotoCropFrame> Frames)
{
    /// <summary>
    /// One round preview, sent as <c>cropX</c>, <c>cropY</c> and <c>cropSize</c>.
    /// </summary>
    public static PhotoCropViewModel Round(string inputName, bool isRequired, string hint) =>
        new(inputName, isRequired, hint, [PhotoCropFrame.Circle("Circle")]);
}
