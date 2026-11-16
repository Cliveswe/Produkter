using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Produkter.Data;
using Produkter.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(connectionString);

            options.LogTo(
                Console.WriteLine,
                Microsoft.Extensions.Logging.LogLevel.Information);
        });

        services.AddScoped<KundService>();

        return services;
    }
}
