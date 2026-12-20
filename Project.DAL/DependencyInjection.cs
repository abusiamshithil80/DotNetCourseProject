using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CertVerify.DAL.EF;
using CertVerify.DAL.Repositories;

namespace CertVerify.DAL;

public static class DependencyInjection
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        return services;
    }
}
