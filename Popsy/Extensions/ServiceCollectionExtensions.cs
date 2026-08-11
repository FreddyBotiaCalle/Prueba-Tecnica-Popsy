using Microsoft.EntityFrameworkCore;
using Popsy.Application.Interfaces;
using Popsy.Application.Services;
using Popsy.Infrastructure.Persistence;
using Popsy.Infrastructure.UnitOfWork;

namespace Popsy.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlite(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ITareaService, TareaService>();
        services.AddScoped<UsuarioService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddAutoMapper(typeof(Popsy.Application.Mapping.MappingProfile));

        return services;
    }
}

