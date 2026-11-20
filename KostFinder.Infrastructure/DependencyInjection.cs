using System.Diagnostics.CodeAnalysis;
using KostFinder.Application.Configurations;
using KostFinder.Application.Interfaces.Jobs;
using KostFinder.Application.Interfaces.Repositories;
using KostFinder.Application.Interfaces.Services;
using KostFinder.Infrastructure.Jobs;
using KostFinder.Infrastructure.Repositories;
using KostFinder.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace KostFinder.Infrastructure;

public static class DependencyInjection
{
    [SuppressMessage("ReSharper", "UnusedMethodReturnValue.Global")]
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<FileStorageOptions>(
            configuration.GetSection(FileStorageOptions.SectionName)
        );
        services.Configure<SoftDeleteCleanupOptions>(
            configuration.GetSection(SoftDeleteCleanupOptions.SectionName)
        );

        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<ICleanupTemporaryStorageJob, CleanupTemporaryStorageJob>();
        services.AddScoped<IKostSoftDeleteCleanupJob, KostSoftDeleteCleanupJob>();
        services.AddScoped<IRoomSoftDeleteCleanupJob, RoomSoftDeleteCleanupJob>();
        services.AddScoped<IOfficeSoftDeleteCleanupJob, OfficeSoftDeleteCleanupJob>();
        services.AddScoped<IUserSoftDeleteCleanupJob, UserSoftDeleteCleanupJob>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IFacilityRepository, FacilityRepository>();
        services.AddScoped<IFacilityService, FacilityService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IReviewRepository, ReviewRepository>();

        return services;
    }
}
