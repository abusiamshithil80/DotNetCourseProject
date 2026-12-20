using AutoMapper;
using Microsoft.Extensions.DependencyInjection;
using CertVerify.BLL.Mapper;
using CertVerify.BLL.Services;
using CertVerify.DAL;
using CertVerify.DAL.Repositories;

namespace CertVerify.BLL;

public static class DependencyInjection
{
    public static IServiceCollection AddBusinessLogic(
        this IServiceCollection services,
        string connectionString,
        string hmacSecret)
    {
        services.AddDataAccess(connectionString);
        services.AddAutoMapper(_ => { }, typeof(ProgramMapper).Assembly);
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IStudentService>(serviceProvider => new StudentService(
            serviceProvider.GetRequiredService<IStudentRepository>(),
            serviceProvider.GetRequiredService<IMapper>(),
            hmacSecret));
        return services;
    }
}
