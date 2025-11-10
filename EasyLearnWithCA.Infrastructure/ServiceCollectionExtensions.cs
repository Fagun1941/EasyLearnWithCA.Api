
using EasyLearnWithCA.Application.Interfaces;
using EasyLearnWithCA.Infrastructure.Repository;
using EasyLearnWithCA.Repository.IRepository;
using EasyLearnWithCA.Repository.Repository;
using Microsoft.Extensions.DependencyInjection;

namespace EasyLearnWithCA.Infrastructure
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
        {
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IAdminRepository, AdminRepository>();

            return services;
        }
    }
}
