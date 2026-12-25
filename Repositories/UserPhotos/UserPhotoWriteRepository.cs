using Microsoft.EntityFrameworkCore;
using StartupLab.Data;
using StartupLab.Models.Entities;
using StartupLab.Repositories.UserPhotos.Interfaces;

namespace StartupLab.Repositories.UserPhotos;

/// <summary>
/// EF Core implementation of <see cref="IUserPhotoWriteRepository"/>.
/// </summary>
public class UserPhotoWriteRepository(ApplicationDbContext context) : IUserPhotoWriteRepository
{
    public async Task<IReadOnlyList<string>> SetByUserIdAsync(int userId, string addressKey, string cardAddressKey, CancellationToken cancellationToken)
    {
        var photo = await context.UserPhotos.SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        var previousAddressKeys = Keys(photo);

        if (photo is null)
        {
            photo = new UserPhoto { UserId = userId };
            context.UserPhotos.Add(photo);
        }

        photo.AddressKey = addressKey;
        photo.CardAddressKey = cardAddressKey;
        photo.DateCreated = DateTime.UtcNow;

        await context.SaveChangesAsync(cancellationToken);
        return previousAddressKeys;
    }

    public async Task<IReadOnlyList<string>> DeleteByUserIdAsync(int userId, CancellationToken cancellationToken)
    {
        var photo = await context.UserPhotos.SingleOrDefaultAsync(p => p.UserId == userId, cancellationToken);
        if (photo is null)
        {
            return [];
        }

        context.UserPhotos.Remove(photo);
        await context.SaveChangesAsync(cancellationToken);
        return Keys(photo);
    }

    private static List<string> Keys(UserPhoto? photo) =>
        photo is null ? [] : photo.CardAddressKey is null ? [photo.AddressKey] : [photo.AddressKey, photo.CardAddressKey];
}
