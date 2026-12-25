namespace StartupLab.Services.FileStorage;

/// <summary>
/// The part of a picture that the user chose, for a round photo (a square) or a card photo (4:3). Values are fractions
/// of the upright picture: <paramref name="X"/> and <paramref name="Size"/> (the part's width) of its width,
/// <paramref name="Y"/> of its height. The part's height follows from the shape.
/// </summary>
public sealed record ImageCrop(double X, double Y, double Size)
{
    /// <summary>
    /// Makes a crop from the form's values, or returns null when any is missing or out of range (the middle is used then).
    /// </summary>
    public static ImageCrop? From(double? x, double? y, double? size)
    {
        if (x is not double cropX || y is not double cropY || size is not double cropSize)
        {
            return null;
        }

        if (!double.IsFinite(cropX) || !double.IsFinite(cropY) || !double.IsFinite(cropSize) || cropSize <= 0 || cropSize > 1 || cropX < 0 || cropY < 0 || cropX >= 1 || cropY >= 1)
        {
            return null;
        }

        return new ImageCrop(cropX, cropY, cropSize);
    }
}
