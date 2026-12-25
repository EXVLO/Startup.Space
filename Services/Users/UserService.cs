using StartupLab.Models.Entities;
using StartupLab.Repositories.UserContacts.Interfaces;
using StartupLab.Repositories.UserPhotos.Interfaces;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Users.Interfaces;

namespace StartupLab.Services.Users;

/// <summary>
/// Implementation of <see cref="IUserService"/>.
/// </summary>
public class UserService(
    IUserReadRepository userReadRepository,
    IUserWriteRepository userWriteRepository,
    IUserPhotoWriteRepository userPhotoWriteRepository,
    IUserContactWriteRepository userContactWriteRepository,
    IFileStorageService fileStorage) : IUserService
{
    public async Task<User?> GetProfileAsync(int userId, CancellationToken cancellationToken) =>
        await userReadRepository.GetProfileAsync(userId, cancellationToken);

    public async Task<bool> UpdateProfileAsync(int userId, string name, string? surname, string? description, CancellationToken cancellationToken)
    {
        name = name.Trim();
        if (name.Length == 0)
        {
            return false;
        }

        var normalizedDescription = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        return await userWriteRepository.UpdateProfileAsync(userId, name, Normalize(surname), normalizedDescription, cancellationToken);
    }

    public async Task<PhotoChange> UploadPhotoAsync(int userId, FileUpload upload, ImageCrop? crop, ImageCrop? cardCrop, CancellationToken cancellationToken)
    {
        if (!UploadRules.IsAllowedCover(upload) || await userReadRepository.GetByIdAsync(userId, cancellationToken) is null)
        {
            return new PhotoChange(false, []);
        }

        byte[]? round;
        byte[]? card;
        using (var stream = upload.OpenReadStream())
        {
            round = PhotoImage.ToSquareJpeg(stream, crop);
        }

        using (var stream = upload.OpenReadStream())
        {
            card = PhotoImage.ToCardJpeg(stream, cardCrop);
        }

        if (round is null || card is null)
        {
            return new PhotoChange(false, []);
        }

        var addressKey = await fileStorage.SaveAsync(round, $"users/{userId}/photo", ".jpg", cancellationToken);
        string? cardAddressKey = null;
        IReadOnlyList<string> previousAddressKeys;
        try
        {
            cardAddressKey = await fileStorage.SaveAsync(card, $"users/{userId}/photo", ".jpg", cancellationToken);
            previousAddressKeys = await userPhotoWriteRepository.SetByUserIdAsync(userId, addressKey, cardAddressKey, cancellationToken);
        }
        catch
        {
            // Without a row pointing to them, the saved files would stay on disk for good.
            fileStorage.Delete(addressKey);
            if (cardAddressKey is not null)
            {
                fileStorage.Delete(cardAddressKey);
            }

            throw;
        }

        foreach (var previous in previousAddressKeys)
        {
            fileStorage.Delete(previous);
        }

        return new PhotoChange(true, previousAddressKeys);
    }

    public async Task<StoredFile?> OpenPhotoAsync(int userId, bool card, CancellationToken cancellationToken)
    {
        var photo = (await userReadRepository.GetProfileAsync(userId, cancellationToken))?.Photo;
        var addressKey = photo is null ? null : card ? photo.CardAddressKey ?? photo.AddressKey : photo.AddressKey;
        var content = addressKey is null ? null : fileStorage.OpenRead(addressKey);
        return content is null ? null : new StoredFile(content, UploadRules.ContentTypeFor(addressKey!), null);
    }

    public async Task<bool> DeletePhotoAsync(int userId, CancellationToken cancellationToken)
    {
        var addressKeys = await userPhotoWriteRepository.DeleteByUserIdAsync(userId, cancellationToken);
        foreach (var addressKey in addressKeys)
        {
            fileStorage.Delete(addressKey);
        }

        return addressKeys.Count > 0;
    }

    public async Task<UserContact?> AddContactAsync(int userId, string contactInfo, CancellationToken cancellationToken)
    {
        contactInfo = contactInfo.Trim();
        if (contactInfo.Length == 0 || await userReadRepository.GetByIdAsync(userId, cancellationToken) is null)
        {
            return null;
        }

        return await userContactWriteRepository.AddAsync(userId, contactInfo, cancellationToken);
    }

    public async Task<bool> UpdateContactAsync(int userId, int contactId, string contactInfo, CancellationToken cancellationToken)
    {
        contactInfo = contactInfo.Trim();
        if (contactInfo.Length == 0)
        {
            return false;
        }

        return await userContactWriteRepository.UpdateAsync(userId, contactId, contactInfo, cancellationToken);
    }

    public async Task<bool> DeleteContactAsync(int userId, int contactId, CancellationToken cancellationToken) =>
        await userContactWriteRepository.DeleteAsync(userId, contactId, cancellationToken);

    public async Task<UserExperience?> AddExperienceAsync(int userId, string? title, string? description, CancellationToken cancellationToken)
    {
        if (await userReadRepository.GetByIdAsync(userId, cancellationToken) is null)
        {
            return null;
        }

        return await userWriteRepository.AddExperienceAsync(userId, Normalize(title), Normalize(description), cancellationToken);
    }

    public async Task<bool> UpdateExperienceAsync(int userId, int experienceId, string? title, string? description, CancellationToken cancellationToken) =>
        await userWriteRepository.UpdateExperienceAsync(userId, experienceId, Normalize(title), Normalize(description), cancellationToken);

    public async Task<bool> DeleteExperienceAsync(int userId, int experienceId, CancellationToken cancellationToken) =>
        await userWriteRepository.DeleteExperienceAsync(userId, experienceId, cancellationToken);

    public async Task<bool> ActivateAsync(int userId, CancellationToken cancellationToken) =>
        await userWriteRepository.ActivateAsync(userId, cancellationToken);

    public async Task<bool> DeactivateAsync(int userId, CancellationToken cancellationToken) =>
        await userWriteRepository.DeactivateAsync(userId, cancellationToken);

    public async Task<IReadOnlyList<string>?> DeleteAsync(int userId, CancellationToken cancellationToken) =>
        await userWriteRepository.DeleteAsync(userId, cancellationToken);

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
