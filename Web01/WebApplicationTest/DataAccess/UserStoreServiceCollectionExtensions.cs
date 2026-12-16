using Microsoft.EntityFrameworkCore;
using WebApplicationTest.DataAccess.Interface;

namespace WebApplicationTest.DataAccess;

public static class UserStoreServiceCollectionExtensions
{
    public static IServiceCollection AddUserRoleStore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var provider = configuration["DatabaseProvider"]?.Trim();

        if (string.IsNullOrWhiteSpace(provider) ||
            string.Equals(provider, "InMemory", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IUserRoleStore, InMemoryUserRoleStore>();
            return services;
        }

        if (string.Equals(provider, "Sqlite", StringComparison.OrdinalIgnoreCase))
        {
            var sqliteConn = configuration.GetConnectionString("SqliteConnection");
            if (string.IsNullOrWhiteSpace(sqliteConn))
            {
                services.AddScoped<IUserRoleStore, InMemoryUserRoleStore>();
                return services;
            }

            services.AddDbContext<SqliteAppDbContext>(options => options.UseSqlite(sqliteConn));
            services.AddScoped<AppDbContext>(sp => sp.GetRequiredService<SqliteAppDbContext>());
            services.AddScoped<IUserRoleStore, EfCoreUserRoleStore>();
            return services;
        }

        if (string.Equals(provider, "SqlServer", StringComparison.OrdinalIgnoreCase))
        {
            var sqlServerConn = configuration.GetConnectionString("SqlServerConnection");
            if (string.IsNullOrWhiteSpace(sqlServerConn))
            {
                services.AddScoped<IUserRoleStore, InMemoryUserRoleStore>();
                return services;
            }

            services.AddDbContext<SqlServerAppDbContext>(options =>
                options.UseSqlServer(sqlServerConn, sql => sql.EnableRetryOnFailure()));
            services.AddScoped<AppDbContext>(sp => sp.GetRequiredService<SqlServerAppDbContext>());
            services.AddScoped<IUserRoleStore, EfCoreUserRoleStore>();
            return services;
        }

        throw new InvalidOperationException($"Unsupported DatabaseProvider: '{provider}'.");
    }
}