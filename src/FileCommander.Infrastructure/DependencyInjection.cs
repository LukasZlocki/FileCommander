using FileCommander.Application.Abstractions;
using FileCommander.Infrastructure.FileSystem;
using Microsoft.Extensions.DependencyInjection;

namespace FileCommander.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IFileSystemService, LocalFileSystemService>();
        return services;
    }
}
