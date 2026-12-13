using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Application.Mappings;
using FreelancePlatform.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace FreelancePlatform.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // В WebHost будет использован ILoggerFactory хоста.
        // Для простого ConsoleDemo регистрируем безопасный fallback.
        services.TryAddSingleton<ILoggerFactory>(NullLoggerFactory.Instance);

        services.AddAutoMapper(
            configuration => { },
            typeof(FreelancePlatformMappingProfile).Assembly);

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IContractService, ContractService>();
        services.AddScoped<IReviewService, ReviewService>();

        return services;
    }
}
