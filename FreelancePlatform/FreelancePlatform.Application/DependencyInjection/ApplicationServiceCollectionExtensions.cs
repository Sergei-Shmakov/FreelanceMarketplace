using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Application.Mappings;
using FreelancePlatform.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FreelancePlatform.Application.DependencyInjection;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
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
