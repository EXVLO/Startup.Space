using Microsoft.Extensions.DependencyInjection.Extensions;
using StartupLab.Repositories.Bookings;
using StartupLab.Repositories.Bookings.Interfaces;
using StartupLab.Repositories.Categories;
using StartupLab.Repositories.Categories.Interfaces;
using StartupLab.Repositories.NewsItems;
using StartupLab.Repositories.NewsItems.Interfaces;
using StartupLab.Repositories.NewsPhotos;
using StartupLab.Repositories.NewsPhotos.Interfaces;
using StartupLab.Repositories.NewsVideos;
using StartupLab.Repositories.NewsVideos.Interfaces;
using StartupLab.Repositories.StartupChecklists;
using StartupLab.Repositories.StartupChecklists.Interfaces;
using StartupLab.Repositories.StartupDocuments;
using StartupLab.Repositories.StartupDocuments.Interfaces;
using StartupLab.Repositories.StartupLinks;
using StartupLab.Repositories.StartupLinks.Interfaces;
using StartupLab.Repositories.StartupPhotos;
using StartupLab.Repositories.StartupPhotos.Interfaces;
using StartupLab.Repositories.Startups;
using StartupLab.Repositories.Startups.Interfaces;
using StartupLab.Repositories.StartupVideos;
using StartupLab.Repositories.StartupVideos.Interfaces;
using StartupLab.Repositories.Tags;
using StartupLab.Repositories.Tags.Interfaces;
using StartupLab.Repositories.ToolkitChecklists;
using StartupLab.Repositories.ToolkitChecklists.Interfaces;
using StartupLab.Repositories.ToolkitDocuments;
using StartupLab.Repositories.ToolkitDocuments.Interfaces;
using StartupLab.Repositories.ToolkitGlossaries;
using StartupLab.Repositories.ToolkitGlossaries.Interfaces;
using StartupLab.Repositories.ToolkitVideos;
using StartupLab.Repositories.ToolkitVideos.Interfaces;
using StartupLab.Repositories.UserContacts;
using StartupLab.Repositories.UserContacts.Interfaces;
using StartupLab.Repositories.UserPhotos;
using StartupLab.Repositories.UserPhotos.Interfaces;
using StartupLab.Repositories.Users;
using StartupLab.Repositories.Users.Interfaces;
using StartupLab.Repositories.ResidencySteps;
using StartupLab.Repositories.ResidencySteps.Interfaces;
using StartupLab.Repositories.SitePages;
using StartupLab.Repositories.SitePages.Interfaces;
using StartupLab.Repositories.SiteTexts;
using StartupLab.Repositories.SiteTexts.Interfaces;
using StartupLab.Services.Account;
using StartupLab.Services.Account.Interfaces;
using StartupLab.Services.Admin;
using StartupLab.Services.Admin.Interfaces;
using StartupLab.Services.Archive;
using StartupLab.Services.Archive.Interfaces;
using StartupLab.Services.Bookings;
using StartupLab.Services.Bookings.Interfaces;
using StartupLab.Services.Categories;
using StartupLab.Services.Categories.Interfaces;
using StartupLab.Services.Community;
using StartupLab.Services.Community.Interfaces;
using StartupLab.Services.Email;
using StartupLab.Services.Email.Interfaces;
using StartupLab.Services.FileStorage;
using StartupLab.Services.FileStorage.Interfaces;
using StartupLab.Services.Founders;
using StartupLab.Services.Founders.Interfaces;
using StartupLab.Services.Markdown;
using StartupLab.Services.Markdown.Interfaces;
using StartupLab.Services.Landing;
using StartupLab.Services.Landing.Interfaces;
using StartupLab.Services.Mentors;
using StartupLab.Services.Mentors.Interfaces;
using StartupLab.Services.NewsItems;
using StartupLab.Services.NewsItems.Interfaces;
using StartupLab.Services.SitePages;
using StartupLab.Services.SitePages.Interfaces;
using StartupLab.Services.StartupChecklists;
using StartupLab.Services.StartupChecklists.Interfaces;
using StartupLab.Services.Startups;
using StartupLab.Services.Startups.Interfaces;
using StartupLab.Services.Toolkit;
using StartupLab.Services.Toolkit.Interfaces;
using StartupLab.Services.ToolkitChecklists;
using StartupLab.Services.ToolkitChecklists.Interfaces;
using StartupLab.Services.Users;
using StartupLab.Services.Users.Interfaces;

namespace StartupLab.Extensions;

/// <summary>
/// Registers the app's repositories and services for dependency injection.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds every repository and service. Call it after the database is registered.
    /// Everything is scoped, because repositories use the scoped DbContext.
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IUserReadRepository, UserReadRepository>();
        services.AddScoped<IUserWriteRepository, UserWriteRepository>();

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IMentorService, MentorService>();

        services.AddScoped<IUserPhotoReadRepository, UserPhotoReadRepository>();
        services.AddScoped<IUserPhotoWriteRepository, UserPhotoWriteRepository>();

        services.AddScoped<IUserContactReadRepository, UserContactReadRepository>();
        services.AddScoped<IUserContactWriteRepository, UserContactWriteRepository>();

        services.AddScoped<IStartupReadRepository, StartupReadRepository>();
        services.AddScoped<IStartupWriteRepository, StartupWriteRepository>();

        services.AddScoped<IStartupPhotoReadRepository, StartupPhotoReadRepository>();
        services.AddScoped<IStartupPhotoWriteRepository, StartupPhotoWriteRepository>();

        services.AddScoped<IStartupVideoReadRepository, StartupVideoReadRepository>();
        services.AddScoped<IStartupVideoWriteRepository, StartupVideoWriteRepository>();

        services.AddScoped<IStartupDocumentReadRepository, StartupDocumentReadRepository>();
        services.AddScoped<IStartupDocumentWriteRepository, StartupDocumentWriteRepository>();

        services.AddScoped<IStartupLinkReadRepository, StartupLinkReadRepository>();
        services.AddScoped<IStartupLinkWriteRepository, StartupLinkWriteRepository>();

        services.AddScoped<IFileStorageService, FileStorageService>();
        services.AddScoped<IStartupService, StartupService>();

        services.AddScoped<IFounderService, FounderService>();
        services.AddScoped<IArchiveService, ArchiveService>();

        services.AddScoped<INewsReadRepository, NewsReadRepository>();
        services.AddScoped<INewsWriteRepository, NewsWriteRepository>();

        services.AddScoped<INewsPhotoReadRepository, NewsPhotoReadRepository>();
        services.AddScoped<INewsPhotoWriteRepository, NewsPhotoWriteRepository>();

        services.AddScoped<INewsVideoReadRepository, NewsVideoReadRepository>();
        services.AddScoped<INewsVideoWriteRepository, NewsVideoWriteRepository>();

        services.AddScoped<INewsService, NewsService>();

        services.AddScoped<ICategoryReadRepository, CategoryReadRepository>();
        services.AddScoped<ICategoryWriteRepository, CategoryWriteRepository>();

        services.AddScoped<ITagReadRepository, TagReadRepository>();
        services.AddScoped<ITagWriteRepository, TagWriteRepository>();

        services.AddScoped<ICategoryService, CategoryService>();

        services.AddScoped<IToolkitVideoReadRepository, ToolkitVideoReadRepository>();
        services.AddScoped<IToolkitVideoWriteRepository, ToolkitVideoWriteRepository>();

        services.AddScoped<IToolkitDocumentReadRepository, ToolkitDocumentReadRepository>();
        services.AddScoped<IToolkitDocumentWriteRepository, ToolkitDocumentWriteRepository>();

        services.AddScoped<IToolkitGlossaryReadRepository, ToolkitGlossaryReadRepository>();
        services.AddScoped<IToolkitGlossaryWriteRepository, ToolkitGlossaryWriteRepository>();

        services.AddScoped<IToolkitService, ToolkitService>();

        services.AddScoped<IToolkitChecklistReadRepository, ToolkitChecklistReadRepository>();
        services.AddScoped<IToolkitChecklistWriteRepository, ToolkitChecklistWriteRepository>();

        services.AddScoped<IToolkitChecklistService, ToolkitChecklistService>();

        services.AddScoped<IStartupChecklistReadRepository, StartupChecklistReadRepository>();
        services.AddScoped<IStartupChecklistWriteRepository, StartupChecklistWriteRepository>();

        services.AddScoped<IStartupChecklistService, StartupChecklistService>();

        services.AddScoped<ISitePageReadRepository, SitePageReadRepository>();
        services.AddScoped<ISitePageWriteRepository, SitePageWriteRepository>();
        services.AddScoped<ISitePageService, SitePageService>();
        services.AddScoped<ISiteTextReadRepository, SiteTextReadRepository>();
        services.AddScoped<IResidencyStepReadRepository, ResidencyStepReadRepository>();
        services.AddScoped<ILandingService, LandingService>();
        services.AddScoped<IMarkdownRenderer, MarkdownRenderer>();

        services.AddScoped<IBookingReadRepository, BookingReadRepository>();
        services.AddScoped<IBookingWriteRepository, BookingWriteRepository>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<IHeroService, HeroService>();

        return services;
    }

    /// <summary>
    /// Adds sending email: the "Email" settings (checked when the site starts), the SMTP sender, and the background queue.
    /// </summary>
    public static IServiceCollection AddEmail(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<EmailOptions>()
            .Bind(configuration.GetSection(EmailOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddSingleton<IEmailQueue, EmailQueue>();
        services.AddHostedService<EmailBackgroundService>();

        services.AddMemoryCache();
        services.TryAddSingleton(TimeProvider.System);

        return services;
    }
}
