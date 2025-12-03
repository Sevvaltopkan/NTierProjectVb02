using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Project.Dal.ContextClasses;

namespace Project.Bll.DependencyResolvers
{
    public static class DbContextResolver
    {
        public static void AddDbContextService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<MyContext>(opt =>
                opt.UseSqlServer(configuration.GetConnectionString("MyConnection"))
                   .UseLazyLoadingProxies()
            );
        }
    }
}
