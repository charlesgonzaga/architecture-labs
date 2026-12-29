using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyBank.Application.Abstractions;
using MyBank.Application.Accounts;
using MyBank.Application.Balances;
using MyBank.Application.DailyBalances;
using MyBank.Application.Entries;
using MyBank.Infrastructure.Persistence;
using MyBank.Infrastructure.Repositories;

namespace MyBank.Infrastructure;

public static class ServiceCollectionExtensions
{
    /// <summary>Liga cada porta da aplicação à sua implementação. Usado pela API e pelo Worker.</summary>
    public static IServiceCollection AddMyBank(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(MyBankDbContext.ConnectionStringName)
            ?? throw new InvalidOperationException($"Connection string '{MyBankDbContext.ConnectionStringName}' não configurada.");

        services.AddDbContext<MyBankDbContext>(options => options.UseNpgsql(connectionString));
        services.AddHealthChecks().AddDbContextCheck<MyBankDbContext>();

        services.AddSingleton<IUnavailabilityDetector, DatabaseUnavailabilityDetector>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IClock, DatabaseClock>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ILedgerEntryRepository, LedgerEntryRepository>();
        services.AddScoped<IDailyBalanceRepository, DailyBalanceRepository>();
        services.AddScoped<IOutbox, Outbox>();

        services.AddScoped<OpenAccountUseCase>();
        services.AddScoped<RegisterEntryUseCase>();
        services.AddScoped<GetEntryUseCase>();
        services.AddScoped<GetBalanceUseCase>();
        services.AddScoped<GetDailyBalancesUseCase>();
        services.AddScoped<ConsolidateDailyBalancesUseCase>();
        services.AddScoped<GetProjectionBacklogUseCase>();
        return services;
    }

    public static void MigrateDatabase(this IServiceProvider services)
    {
        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<MyBankDbContext>().Database.Migrate();
    }
}
