using Girup.Application.Common.Interfaces;
using Girup.Infrastructure.Persistence;
using Girup.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Minio;

namespace Girup.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // Banco de dados (SQL Server)
        services.AddDbContext<GirupDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Default")));

        // Armazenamento de arquivos (MinIO / S3)
        var minio = configuration.GetSection("Minio");
        var useSsl = bool.TryParse(minio["UseSSL"], out var ssl) && ssl;

        services.AddSingleton<IMinioClient>(_ => new MinioClient()
            .WithEndpoint(minio["Endpoint"])
            .WithCredentials(minio["AccessKey"], minio["SecretKey"])
            .WithSSL(useSsl)
            .Build());

        services.AddScoped<IFileStorage, MinioFileStorage>();

        return services;
    }
}
