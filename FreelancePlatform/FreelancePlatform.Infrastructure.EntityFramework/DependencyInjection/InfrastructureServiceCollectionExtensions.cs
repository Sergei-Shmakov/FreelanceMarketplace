using FreelancePlatform.Domain.Repositories.Abstractions;
using FreelancePlatform.Infrastructure.EntityFramework.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreelancePlatform.Infrastructure.EntityFramework.DependencyInjection;

public static class InfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IUserRepository, EFUserRepository>();
        services.AddScoped<IIdGenerator, PostgreSqlIdGenerator>();
        services.AddScoped<IOrderRepository, EFOrderRepository>();
        services.AddScoped<IContractRepository, EFContractRepository>();

        return services;
    }
}
