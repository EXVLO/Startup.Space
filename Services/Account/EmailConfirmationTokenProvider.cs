using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using StartupLab.Models.Entities;

namespace StartupLab.Services.Account;

/// <summary>
/// Makes the links that confirm an email address. They work for 24 hours, while password reset links work for 10 minutes.
/// </summary>
public class EmailConfirmationTokenProvider(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<EmailConfirmationTokenProviderOptions> options,
    ILogger<DataProtectorTokenProvider<User>> logger)
    : DataProtectorTokenProvider<User>(dataProtectionProvider, options, logger)
{
    public const string ProviderName = "EmailConfirmation";
}

/// <summary>
/// Settings for <see cref="EmailConfirmationTokenProvider"/>.
/// </summary>
public class EmailConfirmationTokenProviderOptions : DataProtectionTokenProviderOptions
{
    public EmailConfirmationTokenProviderOptions()
    {
        Name = EmailConfirmationTokenProvider.ProviderName;
        TokenLifespan = TimeSpan.FromDays(1);
    }
}
